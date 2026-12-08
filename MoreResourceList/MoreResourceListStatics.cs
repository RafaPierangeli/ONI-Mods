using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KMod;
using KSerialization;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using HarmonyLib;
using System.Reflection;

namespace MoreResourceList
{
    public static class DazStatics
    {
        //static methods for ease of programming, these could probably be moved into DazRscSortList data storage object as non-static without issues?
        public static Dictionary<int, HdrBtn> hdrButtons = new Dictionary<int, HdrBtn>(); //Save our header button objects for easy reference
        public static bool hdrButtonChangeInProgress = false;//apparently ONI is multithreaded and the PinnedResourcesWindow can try to update in teh middle of a button change, if TRUE, PinnedResourcePanel.SortRows is locked out and will by bypassed to avoid conflicts
        public static bool init = false;
        public static DazRscListSortData currentDstore; //current focus world
        public static DazRscListSortData baseDstore; //always World 0 for override lists

        public static bool ShowSortArrows = false; //show sort arrows? reset this to false on world change
        public static Dictionary<Tag, PinnedResourcesPanel.PinnedResourceRow> MiddleManRows; //middleman object to access private list in PinnedResourcesWindow class
        public static bool ListRefreshRequired = false; //force manual list update after sort button clicked 1/2
        public static bool ListRefreshComplete = false; //force manual list update after sort button clicked 2/2
        public static bool PinnedResourceWindowOnSpawnComplete = false;
        //begin other mod checks, true if that mod found on game load
        public static bool CritterInventoryInstalled = false;
        //end other mods check

        //If CritterInventory present, populate following for reflection:
        public static Assembly CritInvAssembly;
        //public static Type CritInvCritterTypeEnum;
        public static object CritInvCritterEnumValueWild;
        public static object CritInvCritterEnumValueTame;
        public static object CritInvCritterEnumValueArtificial;
        public static Component CritInvPinnedCritterManager;
        public static FieldInfo CritInvPinnedObjectsField;
        public static IDictionary CritInvCurrentPinnedObject;
        public static IDictionary CritInvCurrentListWild;
        public static IDictionary CritInvCurrentListTame;
        public static IDictionary CritInvCurrentListArtificial;

        public static Type CritInvCritterInventoryType;
        public static MethodInfo CritInvGetPinnedMethod;

        public static void CritInvInitReflection()
        {
            CritInvCritterInventoryType = AccessTools.TypeByName("PeterHan.CritterInventory.CritterInventory");
            CritInvGetPinnedMethod = CritInvCritterInventoryType == null ? null : AccessTools.Method(CritInvCritterInventoryType, "GetPinnedSpecies");
            Type enumType = AccessTools.TypeByName("PeterHan.CritterInventory.CritterType");
            if (enumType != null)
            {
                Array vals = Enum.GetValues(enumType);
                CritInvCritterEnumValueWild = vals.GetValue(0);
                CritInvCritterEnumValueTame = vals.GetValue(1);
                CritInvCritterEnumValueArtificial = vals.GetValue(2);
            }
        }

        public static bool GetOverRideButtonState(int btnNum)
        {
            if (btnNum < 1 || btnNum > 5)
            {
                btnNum = 1;
                //Debug.Log("Daz GetOverRideButtonState out of range, button set to 1");
            }
            if (btnNum == 1)
            {
                return baseDstore.Button1OverRide;
            }
            else if (btnNum == 2)
            {
                return baseDstore.Button2OverRide;
            }
            else if (btnNum == 3)
            {
                return baseDstore.Button3OverRide;
            }
            else if (btnNum == 4)
            {
                return baseDstore.Button4OverRide;
            }
            else if (btnNum == 5)
            {
                return baseDstore.Button5OverRide;
            }
            else
            {
                //Debug.Log("Daz GetOverRideButtonState hit error catch ELSE");
                return false;
            }
        }

        public static void SetOverRideButtonState(int btnNum)
        {
            if (btnNum < 1 || btnNum > 5)
            {
                btnNum = 1;
                //Debug.Log("Daz SetOverRideButtonState out of range, button set to 1");
            }
            if (btnNum == 1)
            {
                baseDstore.Button1OverRide = !baseDstore.Button1OverRide;
            }
            else if (btnNum == 2)
            {
                baseDstore.Button2OverRide = !baseDstore.Button2OverRide;
            }
            else if (btnNum == 3)
            {
                baseDstore.Button3OverRide = !baseDstore.Button3OverRide;
            }
            else if (btnNum == 4)
            {
                baseDstore.Button4OverRide = !baseDstore.Button4OverRide;
            }
            else if (btnNum == 5)
            {
                baseDstore.Button5OverRide = !baseDstore.Button5OverRide;
            }
            else
            {
                //Debug.Log("Daz SetOverRideButtonState hit error catch ELSE");
            }
        }
        public static void ShowSortArrowsMethod() //hide value list, show sort arrows
        {
            //DazShowSortArrows = true;
            foreach (KeyValuePair<Tag, PinnedResourcesPanel.PinnedResourceRow> kvp in DazStatics.MiddleManRows)
            {
                GameObject rowGo = kvp.Value.gameObject;
                Transform tfr = rowGo.transform.Find("UpArrow"); //find UpArrow game obect and show it
                if (tfr == null)
                {
                    //Debug.Log("Daz trf null");
                    SetupUpArrowButton(rowGo, kvp.Key, "base"); //version 1.1 - 1.2 upgrade can hit this, should never hit otherwise
                    //Debug.Log("Daz trf null2");
                    tfr = rowGo.transform.Find("UpArrow");
                    //Debug.Log("Daz trf null2a" + (tfr == null));
                }
                //GameObject go4 = tfr.gameObject;
                tfr.gameObject.SetActive(true);
                //Debug.Log("Daz trf null3");
                tfr = rowGo.transform.Find("DownArrow");//find DownArrow game obect and show it
                if (tfr == null)
                {
                    SetupDownArrowButton(rowGo, kvp.Key, "base");
                    tfr = rowGo.transform.Find("DownArrow");
                }
                //GameObject go4 = tfr.gameObject;
                tfr.gameObject.SetActive(true);
                //Debug.Log("Daz trf null4");
                tfr = rowGo.transform.Find("ValueLabel");//find ValueLabel game obect and hide it, not this is a Klei default UI object
                if (tfr != null)
                {
                    //GameObject go4 = tfr.gameObject;
                    tfr.gameObject.SetActive(false);
                }
            }
            //Debug.Log("Daz trf null5");
            if (CritterInventoryInstalled)
            {
                foreach (HierarchyReferences href in CritInvCurrentListWild.Values)
                {
                    Transform tfr = href.gameObject.transform.Find("UpArrow"); //find UpArrow game obect and show it
                    if (tfr != null)
                    {
                        //GameObject go4 = tfr.gameObject;
                        tfr.gameObject.SetActive(true);
                    }
                    tfr = href.gameObject.transform.Find("DownArrow");//find DownArrow game obect and show it
                    if (tfr != null)
                    {
                        //GameObject go4 = tfr.gameObject;
                        tfr.gameObject.SetActive(true);
                    }
                    tfr = href.gameObject.transform.Find("ValueLabel");//find ValueLabel game obect and hide it, not this is a Klei default UI object
                    if (tfr != null)
                    {
                        //GameObject go4 = tfr.gameObject;
                        tfr.gameObject.SetActive(false);
                    }
                }
            }
        }
        public static void HideSortArrowsMethod() //hide value list, show sort arrows
        {
            //DazShowSortArrows = false;
            foreach (KeyValuePair<Tag, PinnedResourcesPanel.PinnedResourceRow> kvp in DazStatics.MiddleManRows)
            {
                GameObject rowGo = kvp.Value.gameObject;
                Transform tfr = rowGo.transform.Find("UpArrow"); //find UpArrow game obect and show it
                if (tfr != null)
                {
                    //GameObject go4 = tfr.gameObject;
                    tfr.gameObject.SetActive(false);
                }
                tfr = rowGo.transform.Find("DownArrow");//find DownArrow game obect and show it
                if (tfr != null)
                {
                    //GameObject go4 = tfr.gameObject;
                    tfr.gameObject.SetActive(false);
                }
                tfr = rowGo.transform.Find("ValueLabel");//find ValueLabel game obect and hide it, not this is a Klei default UI object
                if (tfr != null)
                {
                    //GameObject go4 = tfr.gameObject;
                    tfr.gameObject.SetActive(true);
                }
            }
            if (CritterInventoryInstalled)
            {
                foreach (HierarchyReferences href in CritInvCurrentListWild.Values)
                {
                    Transform tfr = href.gameObject.transform.Find("UpArrow"); //find UpArrow game obect and show it
                    if (tfr != null)
                    {
                        //GameObject go4 = tfr.gameObject;
                        tfr.gameObject.SetActive(false);
                    }
                    tfr = href.gameObject.transform.Find("DownArrow");//find DownArrow game obect and show it
                    if (tfr != null)
                    {
                        //GameObject go4 = tfr.gameObject;
                        tfr.gameObject.SetActive(false);
                    }
                    tfr = href.gameObject.transform.Find("ValueLabel");//find ValueLabel game obect and hide it, not this is a Klei default UI object
                    if (tfr != null)
                    {
                        //GameObject go4 = tfr.gameObject;
                        tfr.gameObject.SetActive(true);
                    }
                }
            }
        }


        public static void SyncRows(Dictionary<Tag, PinnedResourcesPanel.PinnedResourceRow> KlieRows)
        {
            MiddleManRows = KlieRows;
        }
        public static void GameStartDataLoad()
        {
            WorldContainer w0 = ClusterManager.Instance.GetWorld(0);
            WorldContainer cw = ClusterManager.Instance.GetWorld(ClusterManager.Instance.activeWorldId);
            if (w0 == null || cw == null)
            {
                return;
            }
            baseDstore = w0.FindOrAddComponent<MoreResourceList.DazRscListSortData>();
            currentDstore = cw.FindOrAddComponent<MoreResourceList.DazRscListSortData>();
            ShowSortArrows = false;

            if (CritterInventoryInstalled && PinnedResourcesPanel.Instance != null)
            {
                CritInvPinnedCritterManager = PinnedResourcesPanel.Instance.GetComponent("PinnedCritterManager");
                if (CritInvPinnedCritterManager != null)
                {
                    CritInvPinnedObjectsField = CritInvPinnedCritterManager.GetType().GetField("pinnedObjects", BindingFlags.Instance | BindingFlags.NonPublic);
                    if (CritInvPinnedObjectsField != null && CritInvCritterEnumValueWild != null)
                    {
                        CritInvCurrentPinnedObject = (IDictionary)CritInvPinnedObjectsField.GetValue(CritInvPinnedCritterManager);
                        CritInvCurrentListWild = (IDictionary)CritInvCurrentPinnedObject[CritInvCritterEnumValueWild];
                        CritInvCurrentListTame = (IDictionary)CritInvCurrentPinnedObject[CritInvCritterEnumValueTame];
                        CritInvCurrentListArtificial = (IDictionary)CritInvCurrentPinnedObject[CritInvCritterEnumValueArtificial];
                    }
                }
            }
        }
        public static void OnGameSpawn()
        {
            Game.Instance.Subscribe((int)GameHashes.ActiveWorldChanged, OnWorldChanged);
            //Debug.Log("Daz gamespawn");

        }

        public static void OnGameDeSpawn()
        {
            Game.Instance.Unsubscribe((int)GameHashes.ActiveWorldChanged);
            //Debug.Log("Daz gamedespawn");
            CritInvPinnedObjectsField = null;
            CritInvCurrentPinnedObject = null;
            CritInvCurrentListWild = null;
            CritInvCurrentListTame = null;
            CritInvCurrentListArtificial = null;
            PinnedResourceWindowOnSpawnComplete = false;
        }
        public static void OnWorldChanged(object obj) //think obj is a tuple with old and new worldIDs?
        {
            DazStatics.hdrButtonChangeInProgress = true;
            currentDstore.SanitizeList(); //still old world's dstore
            //Debug.Log("Daz dstore check " + (ClusterManager.Instance.activeWorld.GetComponent<DazRscListSortData>() == null));
            currentDstore = ClusterManager.Instance.activeWorld.FindOrAddComponent<MoreResourceList.DazRscListSortData>();
            currentDstore.Initialise(ClusterManager.Instance.activeWorldId); //needed if first time we've visited this world, check for this inside method
            DazStatics.currentDstore.UpdatePinnedResources(); //add resources to list for new page
            DazStatics.RscListRefreshHeader(); //updated header icons for new current list
            DazStatics.hdrButtonChangeInProgress = false; //reenabled PinnedResourcePanel.SortRows
        }

        public static void RefreshAllPanels()
        {
            PinnedResourcesPanel panel = PinnedResourcesPanel.Instance;
            if (panel == null)
            {
                return;
            }
            panel.Populate(null);
            panel.Refresh();
            AllResourcesScreen all = AllResourcesScreen.Instance;
            if (all != null)
            {
                all.RefreshRows();
            }
        }


        public static void RscListRefreshHeader() //refresh header button colors after page change
        {
            foreach (int i in DazStatics.hdrButtons.Keys)
            {
                if (DazStatics.hdrButtons[i].BtnNum == currentDstore.CurrentHdrButton)
                {
                    if (GetOverRideButtonState(i))
                    {
                        Image btnImg = DazStatics.hdrButtons[i].GetComponent<Image>();//set color cyan
                        btnImg.color = Color.magenta;
                    }
                    else
                    {
                        Image btnImg = DazStatics.hdrButtons[i].GetComponent<Image>();//set color green
                        btnImg.color = Color.green;
                    }
                }
                else
                {
                    Image btnImg = DazStatics.hdrButtons[i].GetComponent<Image>(); //set color gray
                    btnImg.color = Color.gray;
                }
            }
        }

        // Garante as setas de uma linha (base ou criatura) e aplica o estado atual do modo de reordenação
        public static void EnsureSortArrows(GameObject go, Tag tg, string source)
        {
            if (go == null)
            {
                return;
            }
            SetupUpArrowButton(go, tg, source);   // cria só se não existir
            SetupDownArrowButton(go, tg, source); // cria só se não existir

            Transform up = go.transform.Find("UpArrow");
            Transform down = go.transform.Find("DownArrow");
            Transform val = go.transform.Find("ValueLabel");
            if (up != null)
            {
                up.gameObject.SetActive(ShowSortArrows);
            }
            if (down != null)
            {
                down.gameObject.SetActive(ShowSortArrows);
            }
            if (val != null)
            {
                val.gameObject.SetActive(!ShowSortArrows);
            }
        }

        public static void SortRscList(Dictionary<Tag, PinnedResourcesPanel.PinnedResourceRow> rows)
        {
            if (rows == null || currentDstore == null || PinnedResourcesPanel.Instance == null)
            {
                return;
            }
            if (!hdrButtons.ContainsKey(1) || hdrButtonChangeInProgress || !PinnedResourceWindowOnSpawnComplete)
            {
                return;
            }

            WorldInventory worldInv = ClusterManager.Instance.activeWorld.worldInventory;

            // 1. Monta a lista dos itens realmente visíveis agora
            List<TagSourceItem> oldListActive = new List<TagSourceItem>();
            foreach (KeyValuePair<Tag, PinnedResourcesPanel.PinnedResourceRow> rowKvp in rows)
            {
                if (worldInv.pinnedResources.Contains(rowKvp.Key) && rowKvp.Value.gameObject.activeSelf)
                {
                    oldListActive.Add(new TagSourceItem(rowKvp.Key, "base"));
                }
            }
            if (CritterInventoryInstalled && currentDstore != null)
            {
                // Fonte da verdade: os fixados da aba ativa, não o activeSelf (que muda depois do Critter)
                int tab = currentDstore.CurrentHdrButton;
                foreach (Tag tg in currentDstore.CritterPinSet(tab, 0))
                {
                    oldListActive.Add(new TagSourceItem(tg, "ciwild"));
                }
                foreach (Tag tg in currentDstore.CritterPinSet(tab, 1))
                {
                    oldListActive.Add(new TagSourceItem(tg, "citame"));
                }
                foreach (Tag tg in currentDstore.CritterPinSet(tab, 2))
                {
                    oldListActive.Add(new TagSourceItem(tg, "ciart"));
                }
            }


            // 2. Remove da página salva o que o jogo não está mais mostrando
            List<TagSourceItem> currentList = currentDstore.GetCurrentList();
            List<TagSourceItem> toRemove = new List<TagSourceItem>();
            foreach (TagSourceItem tagSrc in currentList)
            {
                if (!oldListActive.Contains(tagSrc))
                {
                    toRemove.Add(tagSrc);
                }
            }
            foreach (TagSourceItem tg in toRemove)
            {
                currentDstore.RemoveItem(tg);
            }

            // 3. Adiciona ao fim da página o que é novo na tela e ainda não está salvo
            currentList = currentDstore.GetCurrentList();
            foreach (TagSourceItem tg in oldListActive)
            {
                if (!currentList.Contains(tg))
                {
                    currentDstore.AddItemToCurList(tg);
                    GameObject newGo = GetItemGameObject(tg, rows);
                    if (newGo != null)
                    {
                        SetupUpArrowButton(newGo, tg.tag, tg.source);
                        SetupDownArrowButton(newGo, tg.tag, tg.source);
                    }
                }
            }



            // 4. Ordena conforme a página salva e garante as setas de cada linha (base e criaturas)
            foreach (TagSourceItem tgItem in currentDstore.GetCurrentList())
            {
                GameObject go = GetItemGameObject(tgItem, rows);
                if (go != null)
                {
                    go.transform.SetAsLastSibling();
                    EnsureSortArrows(go, tgItem.tag, tgItem.source);
                }
            }

            // 5. Recursos novos (não pinados) ficam no fim
            foreach (Tag newTag in DiscoveredResources.Instance.newDiscoveries.Keys)
            {
                if (rows.TryGetValue(newTag, out PinnedResourcesPanel.PinnedResourceRow newRow) && newRow.gameObject.activeSelf)
                {
                    newRow.gameObject.transform.SetAsLastSibling();
                    SetupUpArrowButton(newRow.gameObject, newTag, "base");
                    SetupDownArrowButton(newRow.gameObject, newTag, "base");
                }
            }

            PinnedResourcesPanel.Instance.clearNewButton.transform.SetAsLastSibling();
            PinnedResourcesPanel.Instance.seeAllButton.transform.SetAsLastSibling();

            // 6. Forçar atualização de layout (mantém o truque original)
            if (ListRefreshRequired && !ListRefreshComplete)
            {
                Transform placeHolder = PinnedResourcesPanel.Instance.seeAllButton.transform.parent.Find("DazPlaceHolder");
                GameObject placeHoldergo;
                if (placeHolder == null)
                {
                    placeHoldergo = new GameObject("DazPlaceHolder", typeof(RectTransform), typeof(KLayoutElement));
                    placeHoldergo.transform.SetParent(PinnedResourcesPanel.Instance.seeAllButton.transform.parent, false);
                }
                else
                {
                    placeHoldergo = placeHolder.gameObject;
                }
                placeHoldergo.SetActive(true);
                placeHoldergo.transform.SetAsLastSibling();
                ListRefreshComplete = true;
            }
            else if (ListRefreshComplete)
            {
                Transform placeHolder = PinnedResourcesPanel.Instance.seeAllButton.transform.parent.Find("DazPlaceHolder");
                if (placeHolder != null)
                {
                    placeHolder.gameObject.SetActive(false);
                }
                ListRefreshComplete = false;
                ListRefreshRequired = false;
            }
        }

        // Helper novo: devolve o GameObject de um item, seja ele da base ou do Critter Inventory
        private static GameObject GetItemGameObject(TagSourceItem item, Dictionary<Tag, PinnedResourcesPanel.PinnedResourceRow> rows)
        {
            IDictionary dict;
            switch (item.source)
            {
                case "base":
                    return rows.TryGetValue(item.tag, out PinnedResourcesPanel.PinnedResourceRow baseRow) ? baseRow.gameObject : null;
                case "ciwild":
                    dict = CritInvCurrentListWild;
                    break;
                case "citame":
                    dict = CritInvCurrentListTame;
                    break;
                case "ciart":
                    dict = CritInvCurrentListArtificial;
                    break;
                default:
                    return null;
            }
            if (dict == null || !dict.Contains(item.tag))
            {
                return null;
            }
            return ((HierarchyReferences)dict[item.tag]).gameObject;
        }
        public static void SetupButton(GameObject parent, int btnnum, int posOffset) //create header buttons for page switching
        {
            if (!DazStatics.hdrButtons.ContainsKey(btnnum) || DazStatics.hdrButtons.ContainsKey(btnnum) && DazStatics.hdrButtons[btnnum] == null) //error check, this should always return TRUE as it runs in PinnedResrouceWindow.OnSpawn
            {
                GameObject btn = new GameObject("RscList" + btnnum, typeof(RectTransform), typeof(KLayoutElement), typeof(HdrBtn), typeof(Image)); //make base gameobject
                RectTransform btnTfrm = btn.GetComponent<RectTransform>(); //rectTransform for UI layer
                btnTfrm.SetParent(parent.transform, false); //set parent, false to use localspace
                btn.GetComponent<KLayoutElement>().ignoreLayout = true; //not part of layout group
                HdrBtn btnImg = btn.GetComponent<HdrBtn>(); //setup the button
                btnImg.Setup(btnnum, btn); //call Setup in button class, pass this button's number and the HdrBtn object
                btnTfrm.sizeDelta = new Vector2(12, 12); //resize
                btnTfrm.SetAsLastSibling(); //not 100% this is required
                btnTfrm.Translate(new Vector3(posOffset, 0, 0)); //move button into place
                if (!DazStatics.hdrButtons.ContainsKey(btnnum)) //error check, this should alwasy return true and run first statement
                {
                    DazStatics.hdrButtons.Add(btnnum, btnImg);
                }
                else if (DazStatics.hdrButtons.ContainsKey(btnnum) && DazStatics.hdrButtons[btnnum] == null) //might run on game reload?
                {
                    DazStatics.hdrButtons[btnnum] = btnImg;
                }
                else //also might hit this on game reload, but button still exists so no problem
                {
                }
            }
        }
        public static void SetupSortButton(GameObject parent, int posOffset) //create header buttons for page switching
        {
            if (parent.FindComponent<SortBtn>() == null)
            {
                GameObject btn = new GameObject("SortListBtn", typeof(RectTransform), typeof(KLayoutElement), typeof(SortBtn), typeof(Image)); //make base gameobject
                RectTransform btnTfrm = btn.GetComponent<RectTransform>(); //rectTransform for UI layer
                btnTfrm.SetParent(parent.transform, false); //set parent, false to use localspace
                btn.GetComponent<KLayoutElement>().ignoreLayout = true; //not part of layout group
                SortBtn btnImg = btn.GetComponent<SortBtn>(); //setup the button
                btnTfrm.sizeDelta = new Vector2(12, 12); //resize
                btnTfrm.SetAsLastSibling(); //not 100% this is required
                btnTfrm.Translate(new Vector3(posOffset, 0, 0)); //move button into place
                Image img = btn.GetComponent<Image>();
                img.sprite = Assets.GetSprite("OverviewUI_priority_icon");
                //img.transform.rotation = Quaternion.Euler(Vector3.forward * 90);
                img.color = Color.white;
            }

        }
        public static void SetupUpArrowButton(GameObject parent, Tag tg, string source) //create Up arrow button on each resource item in list
        {
            if (parent.transform.Find("UpArrow") == null) //this will be FALSE most of the time, this button creation method is called every second, only need to create button if it does not exist
            {
                GameObject btn = new GameObject("UpArrow", typeof(RectTransform), typeof(KLayoutElement), typeof(UpBtn), typeof(Image)); //make base gameobject
                RectTransform btnTfrm = btn.GetComponent<RectTransform>(); //rectTransform for UI layer
                btnTfrm.SetParent(parent.transform, false); //set parent, false to use localspace
                btn.GetComponent<KLayoutElement>().ignoreLayout = true; //not part of layout group
                UpBtn btnImg = btn.GetComponent<UpBtn>(); //setup the button
                btnImg.Setup(tg, source); //pass TAG of resource this UpArrow is attached to
                btnTfrm.sizeDelta = new Vector2(14, 14); //resize
                btnTfrm.SetAsLastSibling(); //not 100% this is required
                btnTfrm.Translate(new Vector3(70, 0, 0)); //move button into place
                Image img = btn.GetComponent<Image>();
                img.sprite = Assets.GetSprite("arrow_forward");
                img.transform.rotation = Quaternion.Euler(Vector3.forward * 90);
                img.color = Color.white;
                if (!DazStatics.ShowSortArrows)
                {
                    btn.SetActive(false);
                }
            }
        }
        public static void SetupDownArrowButton(GameObject parent, Tag tg, string source)//create Down arrow button on each resource item in list
        {
            if (parent.transform.Find("DownArrow") == null)//this will be FALSE most of the time, this button creation method is called every second, only need to create button if it does not exist
            {
                GameObject btn = new GameObject("DownArrow", typeof(RectTransform), typeof(KLayoutElement), typeof(DownBtn), typeof(Image)); //make base gameobject
                RectTransform btnTfrm = btn.GetComponent<RectTransform>(); //rectTransform for UI layer
                btnTfrm.SetParent(parent.transform, false); //set parent, false to use localspace
                btn.GetComponent<KLayoutElement>().ignoreLayout = true; //not part of layout group
                DownBtn btnImg = btn.GetComponent<DownBtn>(); //setup the button
                btnImg.Setup(tg, source); //pass TAG of this resource list item
                btnTfrm.sizeDelta = new Vector2(14, 14); //resize
                btnTfrm.SetAsLastSibling(); //not 100% this is required
                btnTfrm.Translate(new Vector3(90, 0, 0)); //move button into place
                Image img = btn.GetComponent<Image>();
                img.sprite = Assets.GetSprite("arrow_forward");
                img.transform.rotation = Quaternion.Euler(Vector3.forward * -90);
                img.color = Color.white;
                if (!DazStatics.ShowSortArrows)
                {
                    btn.SetActive(false);
                }
            }
        }
    }
}