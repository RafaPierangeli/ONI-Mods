using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using System.Reflection;
using UtilLibs.BuildingPortUtils; // Biblioteca do Ronivan/Sgt-Imalas

namespace HighFridgeUpgrade
{
    public static class HighTechFridgeTags
    {
        // Cria a tag SterilizedGas que você solicitou
        public static readonly Tag SterilizedGas = TagManager.Create("SterilizedGas");
    }

    // 2. O PATCH NO ELEMENTLOADER: Alveja o fechamento da tabela de elementos
    [HarmonyPatch(typeof(ElementLoader), "FinaliseElementsTable")]
    public static class Patch_ElementLoader_InjectSterilizedGasTag
    {
        [HarmonyPostfix]
        public static void Postfix()
        {
            // Busca o Gás Cloro e o Dióxido de Carbono usando o método oficial que você enviou
            Element chlorine = ElementLoader.FindElementByHash(SimHashes.ChlorineGas);
            Element co2 = ElementLoader.FindElementByHash(SimHashes.CarbonDioxide);

            // Injeta a nossa tag SterilizedGas dentro do array oreTags de cada um
            if (chlorine != null)
            {
                chlorine.oreTags = InjetarTagNoArray(chlorine.oreTags, HighTechFridgeTags.SterilizedGas);
            }
            if (co2 != null)
            {
                co2.oreTags = InjetarTagNoArray(co2.oreTags, HighTechFridgeTags.SterilizedGas);
            }
        }

        // Função utilitária segura do C# para redimensionar o array nativo do jogo
        private static Tag[] InjetarTagNoArray(Tag[] arrayOriginal, Tag novaTag)
        {
            if (arrayOriginal == null)
            {
                return new Tag[] { novaTag };
            }

            // Se o elemento já tiver a tag (proteção contra recarregamentos), retorna o array intacto
            if (Array.IndexOf(arrayOriginal, novaTag) >= 0)
            {
                return arrayOriginal;
            }

            // Copia os dados, expande o tamanho e insere a nossa tag customizada
            List<Tag> listaTemporaria = new List<Tag>(arrayOriginal);
            listaTemporaria.Add(novaTag);
            return listaTemporaria.ToArray();
        }
    }

    
    [HarmonyPatch]
    public static class Patch_HightechSmallFridge_GasInput
    {
        public static Tag[] SterelizedGas = new Tag[]
	{
		SimHashes.CarbonDioxide.CreateTag(),
		SimHashes.ChlorineGas.CreateTag()
	};
        
        [HarmonyTargetMethod]
        public static MethodBase TargetMethod()
        {
            return AccessTools.Method("RonivansLegacy_ChemicalProcessing.Content.Defs.Buildings.DupesRefrigeration.HightechSmallFridgeConfig:DoPostConfigureComplete");
        }

        [HarmonyPostfix]
        public static void Postfix(GameObject go)
        {
            if (go == null) return;
            
            Storage gasStorage = BuildingTemplates.CreateDefaultStorage(go, true);
            gasStorage.capacityKg = 1f; 
            gasStorage.allowItemRemoval = true;
			gasStorage.showInUI = true;
            gasStorage.SetDefaultStoredItemModifiers(Storage.StandardSealedStorage);

            // Porta de visualização customizada na coordenada (0, 2)
            PortDisplayInput customGasPort = new PortDisplayInput(ConduitType.Gas, new CellOffset(0, 2));

            // Um único consumidor dinâmico configurado de forma idêntica à bica de água do Ronivan
            PortConduitConsumer gasConsumer = go.AddComponent<PortConduitConsumer>();
            gasConsumer.storage = gasStorage;
            gasConsumer.conduitType = ConduitType.Gas;
            gasConsumer.ignoreMinMassCheck = true;
            gasConsumer.forceAlwaysSatisfied = true;
            gasConsumer.SkipSetOperational = true;
            gasConsumer.capacityTag = HighTechFridgeTags.SterilizedGas; 
            gasConsumer.capacityKG = gasStorage.capacityKg;
            gasConsumer.wrongElementResult = ConduitConsumer.WrongElementResult.Destroy; // Joga no chão se for o gás errado
            gasConsumer.AssignPort(customGasPort);

            // Registra graficamente a porta no prédio finalizado
            PortDisplayController controller = go.AddOrGet<PortDisplayController>();
            if (controller != null)
            {
                controller.AssignPort(go, customGasPort);
            }

            // Injeta o nosso componente que vai gerenciar a queima
            go.AddComponent<HightechGasSterilizer>();
        }
    }

    // COMPONENTE LÓGICO ATUALIZADO: Consome o gás e mata germes se estiver queimando Cloro
    public class HightechGasSterilizer : KMonoBehaviour, ISim1000ms
    {
        private Storage[] allStorages;
        private Operational operational;
        public bool IsGasAtmosphereActive { get; private set; }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            this.operational = base.GetComponent<Operational>();
            
            // Captura absolutamente TODOS os Storages instalados na geladeira (comida, água e transporte)
            this.allStorages = base.GetComponents<Storage>();
        }

        public void Sim1000ms(float dt)
        {
            // Só queima gás se a geladeira tiver energia e estiver ligada
            if (this.operational == null || !this.operational.IsOperational || this.allStorages == null)
            {
                IsGasAtmosphereActive = false;
                return;
            }

            Tag co2Tag = GameTagExtensions.Create(SimHashes.CarbonDioxide);
            Tag chlorineTag = GameTagExtensions.Create(SimHashes.ChlorineGas);

            float totalCo2Found = 0f;
            float totalChlorineFound = 0f;
            Storage storageWithCo2 = null;
            Storage storageWithChlorine = null;

            // Varre cada gaveta de armazenamento da geladeira procurando onde o leitor guardou o gás
            foreach (Storage currentStorage in this.allStorages)
            {
                if (currentStorage == null) continue;

                float co2InStorage = currentStorage.GetAmountAvailable(co2Tag);
                float chlorineInStorage = currentStorage.GetAmountAvailable(chlorineTag);

                if (co2InStorage > 0f)
                {
                    totalCo2Found += co2InStorage;
                    storageWithCo2 = currentStorage;
                }
                if (chlorineInStorage > 0f)
                {
                    totalChlorineFound += chlorineInStorage;
                    storageWithChlorine = currentStorage;
                }
            }

            bool isBurningChlorine = false;

            // SE ENCONTROU GÁS EM QUALQUER UM DOS ARMAZENAMENTOS:
            if (totalChlorineFound > 0f || totalCo2Found > 0f)
            {
                IsGasAtmosphereActive = true;
                float amountToConsume = 0.0005f * dt; // Taxa exata de 5g/s configurada por você

                // PRIORIDADE: Queima o Cloro primeiro; se não houver, queima o CO2
                if (totalChlorineFound > 0f && storageWithChlorine != null)
                {
                    float finalConsume = Mathf.Min(amountToConsume, totalChlorineFound);
                    storageWithChlorine.ConsumeIgnoringDisease(chlorineTag, finalConsume);
                    
                    // Carimba que o cloro foi o gás escolhido para o consumo neste segundo!
                    isBurningChlorine = true; 
                }
                else if (totalCo2Found > 0f && storageWithCo2 != null)
                {
                    float finalConsume = Mathf.Min(amountToConsume, totalCo2Found);
                    storageWithCo2.ConsumeIgnoringDisease(co2Tag, finalConsume);
                }
            }
            else
            {
                IsGasAtmosphereActive = false;
            }

            if (isBurningChlorine)
            {
                // Define a taxa exata de germes para remover por segundo processado
                float taxaPorSegundo = 1000f;
                int germesParaRemover = Mathf.RoundToInt(taxaPorSegundo * dt);

                if (germesParaRemover > 0)
                {
                    // Varre todos os Storages para caçar onde estão os alimentos guardados
                    foreach (Storage currentStorage in this.allStorages)
                    {
                        if (currentStorage == null || currentStorage.items == null) continue;

                        foreach (GameObject item in currentStorage.items)
                        {
                            if (item == null) continue;

                            // Checa se o item guardado possui o componente de germes do jogo
                            PrimaryElement component = item.GetComponent<PrimaryElement>();
                            if (component != null && component.DiseaseCount > 0)
                            {
                                // Garante que não tentaremos remover mais germes do que a comida realmente possui
                                int finalRemocao = Mathf.Min(germesParaRemover, component.DiseaseCount);
                                
                                // Remove a quantidade exata calculada para este segundo
                                component.ModifyDiseaseCount(-finalRemocao, "HighTechFridgeChlorineSterilization");
                            }
                        }
                    }
                }
            }

            // === ADICIONADO: SISTEMA DE LIMPEZA DE GERMES COM 100% DE EFICÁCIA ===
            // Se a máquina estiver ligada e consumindo cloro ativamente, limpa os germes das comidas
            // if (isBurningChlorine)
            // {
            //     // Varre todos os Storages para caçar onde estão os alimentos guardados
            //     foreach (Storage currentStorage in this.allStorages)
            //     {
            //         if (currentStorage == null || currentStorage.items == null) continue;

            //         foreach (GameObject item in currentStorage.items)
            //         {
            //             if (item == null) continue;

            //             // Checa se o item guardado possui o componente de germes do jogo
            //             PrimaryElement component = item.GetComponent<PrimaryElement>();
            //             if (component != null && component.DiseaseCount > 0)
            //             {
            //                 // Taxa de 100% de eficácia: Remove absolutamente TODOS os germes de uma vez só!
            //                 // O método ModifyDiseaseCount aceita um valor negativo para deletar os germes da pilha.
            //                 component.ModifyDiseaseCount(-component.DiseaseCount, "HighTechFridgeChlorineSterilization");
            //             }
            //         }
            //     }
            // }
        }
    }

    // 4. PATCH GLOBAL DO APODRECIMENTO
    [HarmonyPatch(typeof(Rottable), "AtmosphereQuality")]
    public static class Patch_Rottable_Atmosphere
    {
        [HarmonyPostfix]
        public static void Postfix(IRottable rottable, ref Rottable.RotAtmosphereQuality __result)
        {
            if (rottable == null || rottable.gameObject == null) return;

            Pickupable component = rottable.gameObject.GetComponent<Pickupable>();
            if (component != null && component.storage != null)
            {
                HightechGasSterilizer sterilizer = component.storage.GetComponent<HightechGasSterilizer>();
                if (sterilizer != null && sterilizer.IsGasAtmosphereActive)
                {
                    __result = Rottable.RotAtmosphereQuality.Sterilizing;
                }
            }
        }
    }
}
