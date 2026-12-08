//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using KSerialization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;


namespace MoreResourceList
{
    //Primary object of this mod, is where date is saved
    [SerializationConfig(MemberSerialization.OptIn)]
    public class DazRscListSortData : KMonoBehaviour
    {
        [Serialize]
        public int CurrentHdrButton;
        //hardcode multiple lists for serialization simplicity, can a dictionary be serialized?
        //dictionary can not be serialized, make a "dictionary" for each page manually, List<Tag> is key, List<string> is value
        [Serialize]
        public List<Tag> Button1ListOverRide;
        [Serialize]
        public List<string> Button1ListOverRideSource;
        [Serialize]
        public List<Tag> Button2ListOverRide;
        [Serialize]
        public List<string> Button2ListOverRideSource;
        [Serialize]
        public List<Tag> Button3ListOverRide;
        [Serialize]
        public List<string> Button3ListOverRideSource;
        [Serialize]
        public List<Tag> Button4ListOverRide;
        [Serialize]
        public List<string> Button4ListOverRideSource;
        [Serialize]
        public List<Tag> Button5ListOverRide;
        [Serialize]
        public List<string> Button5ListOverRideSource;
        [Serialize]
        public List<Tag> Button1List;
        [Serialize]
        public List<string> Button1ListSource;
        [Serialize]
        public List<Tag> Button2List;
        [Serialize]
        public List<string> Button2ListSource;
        [Serialize]
        public List<Tag> Button3List;
        [Serialize]
        public List<string> Button3ListSource;
        [Serialize]
        public List<Tag> Button4List;
        [Serialize]
        public List<string> Button4ListSource;
        [Serialize]
        public List<Tag> Button5List;
        [Serialize]
        public List<string> Button5ListSource;
        [Serialize]
        public bool Button1OverRide = false;
        [Serialize]
        public bool Button2OverRide = false;
        [Serialize]
        public bool Button3OverRide = false;
        [Serialize]
        public bool Button4OverRide = false;
        [Serialize]
        public bool Button5OverRide = false;
        [Serialize]
        public bool init = false;
        //public static Dictionary<Tag, GameObject> DazRows = new Dictionary<Tag, GameObject>();
        //public static bool DazShowSortArrows = false;
        [Serialize]
        public int WorldID;


        // 5 abas x 3 tipos de criatura. Índice = (aba-1)*3 + tipo (0, 1, 2).
        [Serialize]
        public List<HashSet<Tag>> CritterPins = new List<HashSet<Tag>>();

        public HashSet<Tag> CritterPinSet(int tab, int critterType)
        {
            if (tab < 1) tab = 1;
            if (CritterPins == null) CritterPins = new List<HashSet<Tag>>();
            int idx = (tab - 1) * 3 + critterType;
            while (CritterPins.Count <= idx)
            {
                CritterPins.Add(new HashSet<Tag>());
            }
            return CritterPins[idx];
        }

        public void Initialise(int worldID)
        {
            WorldID = worldID;

            if (CurrentHdrButton < 1 || CurrentHdrButton > 5)
            {
                CurrentHdrButton = 1;
            }

            init = true;

            // Primeiro resolve baseDstore e currentDstore
            DazStatics.GameStartDataLoad();

            // Depois garante todas as listas, inclusive as de override do mundo 0
            EnsureAllLists();
            EnsureOverRideLists(this);
            if (DazStatics.baseDstore != null)
            {
                EnsureOverRideLists(DazStatics.baseDstore);
            }
        }

        private void EnsureAllLists()
        {
            Button1List = Button1List ?? new List<Tag>();
            Button1ListSource = EnsureSource(Button1List, Button1ListSource);
            Button2List = Button2List ?? new List<Tag>();
            Button2ListSource = EnsureSource(Button2List, Button2ListSource);
            Button3List = Button3List ?? new List<Tag>();
            Button3ListSource = EnsureSource(Button3List, Button3ListSource);
            Button4List = Button4List ?? new List<Tag>();
            Button4ListSource = EnsureSource(Button4List, Button4ListSource);
            Button5List = Button5List ?? new List<Tag>();
            Button5ListSource = EnsureSource(Button5List, Button5ListSource);
        }

        private static void EnsureOverRideLists(DazRscListSortData d)
        {
            d.Button1ListOverRide = d.Button1ListOverRide ?? new List<Tag>();
            d.Button1ListOverRideSource = EnsureSource(d.Button1ListOverRide, d.Button1ListOverRideSource);
            d.Button2ListOverRide = d.Button2ListOverRide ?? new List<Tag>();
            d.Button2ListOverRideSource = EnsureSource(d.Button2ListOverRide, d.Button2ListOverRideSource);
            d.Button3ListOverRide = d.Button3ListOverRide ?? new List<Tag>();
            d.Button3ListOverRideSource = EnsureSource(d.Button3ListOverRide, d.Button3ListOverRideSource);
            d.Button4ListOverRide = d.Button4ListOverRide ?? new List<Tag>();
            d.Button4ListOverRideSource = EnsureSource(d.Button4ListOverRide, d.Button4ListOverRideSource);
            d.Button5ListOverRide = d.Button5ListOverRide ?? new List<Tag>();
            d.Button5ListOverRideSource = EnsureSource(d.Button5ListOverRide, d.Button5ListOverRideSource);
        }

        // Save antigo sem a lista de origem: assume "base" para cada item existente
        private static List<string> EnsureSource(List<Tag> tags, List<string> src)
        {
            if (src != null)
            {
                return src;
            }
            src = new List<string>();
            if (tags != null)
            {
                foreach (Tag t in tags)
                {
                    src.Add("base");
                }
            }
            return src;
        }

        public void SanitizeList()
        {
            ClusterManager.Instance.GetWorld(WorldID).worldInventory.pinnedResources.Clear();
        }

        public void UpdatePinnedResources()
        {
            foreach (TagSourceItem tagSrc in GetCurrentList())
            {
                if (tagSrc.source == "base")
                {
                    ClusterManager.Instance.GetWorld(WorldID).worldInventory.pinnedResources.Add(tagSrc.tag);
                }
            }
        }

        public List<TagSourceItem> MakeList(List<Tag> tagList, List<string> sourceList)
        {
            if (tagList.Count != sourceList.Count)
            {
                //Debug.Log("Daz list make count mismatch! " + tagList.Count + "?" + sourceList.Count);
                if (tagList.Count > sourceList.Count)
                {
                    tagList.RemoveRange(sourceList.Count, tagList.Count - sourceList.Count);
                }
                else
                {
                    sourceList.RemoveRange(tagList.Count, sourceList.Count - tagList.Count);
                }
            }
            int itemCount = Math.Min(tagList.Count, sourceList.Count);
            List<TagSourceItem> retList = new List<TagSourceItem>();
            for (int i = 0; i < itemCount; i++)
            {
                retList.Add(new TagSourceItem(tagList[i], sourceList[i]));
            }
            return retList;
        }

        public List<TagSourceItem> GetList(int num)
        {
            if (num == 0)
            {
                CurrentHdrButton = 1;
                num = 1;
            }

            EnsureAllLists();
            if (DazStatics.baseDstore != null)
            {
                EnsureOverRideLists(DazStatics.baseDstore);
            }

            if (num == 1)
            {
                return GetList(1, DazStatics.baseDstore.Button1OverRide);
            }
            else if (num == 2)
            {
                return GetList(2, DazStatics.baseDstore.Button2OverRide);
            }
            else if (num == 3)
            {
                return GetList(3, DazStatics.baseDstore.Button3OverRide);
            }
            else if (num == 4)
            {
                return GetList(4, DazStatics.baseDstore.Button4OverRide);
            }
            else if (num == 5)
            {
                return GetList(5, DazStatics.baseDstore.Button5OverRide);
            }
            else
            {
                //Debug.Log("Daz getlist int failed");
                return new List<TagSourceItem>();
            }
        }
        public List<TagSourceItem> GetList(int num, bool overRide) //get List<Tag> associated with a button, specified by passed int.
        {
            if (num == 0)
            {
                //Debug.Log("Daz Pinned Resource List looking for list 0, reset to list 1");
                CurrentHdrButton = 1;
                num = 1;
            }
            if (num == 1)
            {
                if (overRide)
                {
                    if (DazStatics.baseDstore.Button1ListOverRide == null)
                    {
                        DazStatics.baseDstore.Button1ListOverRide = new List<Tag>();
                    }
                    return MakeList(DazStatics.baseDstore.Button1ListOverRide, DazStatics.baseDstore.Button1ListOverRideSource);
                }
                else
                {
                    if (Button1List == null)
                    {
                        Button1List = new List<Tag>();
                    }
                    return MakeList(Button1List, Button1ListSource);
                }
            }
            else if (num == 2)
            {
                if (overRide)
                {
                    if (DazStatics.baseDstore.Button2ListOverRide == null)
                    {
                        DazStatics.baseDstore.Button2ListOverRide = new List<Tag>();
                    }
                    return MakeList(DazStatics.baseDstore.Button2ListOverRide, DazStatics.baseDstore.Button2ListOverRideSource);
                }
                else
                {
                    if (Button2List == null)
                    {
                        Button2List = new List<Tag>();
                    }
                    return MakeList(Button2List, Button2ListSource);
                }
            }
            else if (num == 3)
            {
                if (overRide)
                {
                    if (DazStatics.baseDstore.Button3ListOverRide == null)
                    {
                        DazStatics.baseDstore.Button3ListOverRide = new List<Tag>();
                    }
                    return MakeList(DazStatics.baseDstore.Button3ListOverRide, DazStatics.baseDstore.Button3ListOverRideSource);
                }
                else
                {
                    if (Button3List == null)
                    {
                        Button3List = new List<Tag>();
                    }
                    return MakeList(Button3List, Button3ListSource);
                }
            }
            else if (num == 4)
            {
                if (overRide)
                {
                    if (DazStatics.baseDstore.Button4ListOverRide == null)
                    {
                        DazStatics.baseDstore.Button4ListOverRide = new List<Tag>();
                    }
                    return MakeList(DazStatics.baseDstore.Button4ListOverRide, DazStatics.baseDstore.Button4ListOverRideSource);
                }
                else
                {
                    if (Button4List == null)
                    {
                        Button4List = new List<Tag>();
                    }
                    return MakeList(Button4List, Button4ListSource);
                }
            }
            else if (num == 5)
            {
                if (overRide)
                {
                    if (DazStatics.baseDstore.Button5ListOverRide == null)
                    {
                        DazStatics.baseDstore.Button5ListOverRide = new List<Tag>();
                    }
                    return MakeList(DazStatics.baseDstore.Button5ListOverRide, DazStatics.baseDstore.Button5ListOverRideSource);
                }
                else
                {
                    if (Button5List == null)
                    {
                        Button5List = new List<Tag>();
                    }
                    return MakeList(Button5List, Button5ListSource);
                }
            }
            else
            {
                //Debug.Log("Daz Pinned Resource DataStore missing List<Tag> for " + num);
                return new List<TagSourceItem>();
            }
        }

        public void AddItemToCurList(TagSourceItem tgItem)
        {
            {
                AddItemToList(tgItem, CurrentHdrButton);
            }
        }
        public void AddItemToList(TagSourceItem tgItem, int pageNum)
        {
            if (pageNum == 1)
            {
                AddItemToList(tgItem, pageNum, DazStatics.baseDstore.Button1OverRide);
            }
            else if (pageNum == 2)
            {
                AddItemToList(tgItem, pageNum, DazStatics.baseDstore.Button2OverRide);
            }
            else if (pageNum == 3)
            {
                AddItemToList(tgItem, pageNum, DazStatics.baseDstore.Button3OverRide);
            }
            else if (pageNum == 4)
            {
                AddItemToList(tgItem, pageNum, DazStatics.baseDstore.Button4OverRide);
            }
            else if (pageNum == 5)
            {
                AddItemToList(tgItem, pageNum, DazStatics.baseDstore.Button5OverRide);
            }
        }
        public void AddItemToList(TagSourceItem tgItem, int pageNum, bool overRide)
        {
            if (pageNum == 1)
            {
                if (overRide)
                {
                    DazStatics.baseDstore.Button1ListOverRide.Add(tgItem.tag);
                    DazStatics.baseDstore.Button1ListOverRideSource.Add(tgItem.source);
                }
                else
                {
                    Button1List.Add(tgItem.tag);
                    Button1ListSource.Add(tgItem.source);
                }
            }
            else if (pageNum == 2)
            {
                if (overRide)
                {
                    DazStatics.baseDstore.Button2ListOverRide.Add(tgItem.tag);
                    DazStatics.baseDstore.Button2ListOverRideSource.Add(tgItem.source);
                }
                else
                {
                    Button2List.Add(tgItem.tag);
                    Button2ListSource.Add(tgItem.source);
                }
            }

            else if (pageNum == 3)
            {
                if (overRide)
                {
                    DazStatics.baseDstore.Button3ListOverRide.Add(tgItem.tag);
                    DazStatics.baseDstore.Button3ListOverRideSource.Add(tgItem.source);
                }
                else
                {
                    Button3List.Add(tgItem.tag);
                    Button3ListSource.Add(tgItem.source);
                }
            }

            else if (pageNum == 4)
            {
                if (overRide)
                {
                    DazStatics.baseDstore.Button4ListOverRide.Add(tgItem.tag);
                    DazStatics.baseDstore.Button4ListOverRideSource.Add(tgItem.source);
                }
                else
                {
                    Button4List.Add(tgItem.tag);
                    Button4ListSource.Add(tgItem.source);
                }
            }

            else if (pageNum == 5)
            {
                if (overRide)
                {
                    DazStatics.baseDstore.Button5ListOverRide.Add(tgItem.tag);
                    DazStatics.baseDstore.Button5ListOverRideSource.Add(tgItem.source);
                }
                else
                {
                    Button5List.Add(tgItem.tag);
                    Button5ListSource.Add(tgItem.source);
                }
            }
        }

        public void AddItemCurrentlist(TagSourceItem addItem, int idx) //add item to specific location in list at idx number
        {
            if (CurrentHdrButton == 1)
            {
                if (DazStatics.baseDstore.Button1OverRide)
                {
                    DazStatics.baseDstore.Button1ListOverRide.Insert(idx, addItem.tag);
                    DazStatics.baseDstore.Button1ListOverRideSource.Insert(idx, addItem.source);
                }
                else
                {
                    Button1List.Insert(idx, addItem.tag);
                    Button1ListSource.Insert(idx, addItem.source);
                }
            }
            else if (CurrentHdrButton == 2)
            {
                if (DazStatics.baseDstore.Button2OverRide)
                {
                    DazStatics.baseDstore.Button2ListOverRide.Insert(idx, addItem.tag);
                    DazStatics.baseDstore.Button2ListOverRideSource.Insert(idx, addItem.source);
                }
                else
                {
                    Button2List.Insert(idx, addItem.tag);
                    Button2ListSource.Insert(idx, addItem.source);
                }
            }
            else if (CurrentHdrButton == 3)
            {
                if (DazStatics.baseDstore.Button3OverRide)
                {
                    DazStatics.baseDstore.Button3ListOverRide.Insert(idx, addItem.tag);
                    DazStatics.baseDstore.Button3ListOverRideSource.Insert(idx, addItem.source);
                }
                else
                {
                    Button3List.Insert(idx, addItem.tag);
                    Button3ListSource.Insert(idx, addItem.source);
                }
            }
            else if (CurrentHdrButton == 4)
            {
                if (DazStatics.baseDstore.Button4OverRide)
                {
                    DazStatics.baseDstore.Button4ListOverRide.Insert(idx, addItem.tag);
                    DazStatics.baseDstore.Button4ListOverRideSource.Insert(idx, addItem.source);
                }
                else
                {
                    Button4List.Insert(idx, addItem.tag);
                    Button4ListSource.Insert(idx, addItem.source);
                }
            }
            else if (CurrentHdrButton == 5)
            {
                if (DazStatics.baseDstore.Button5OverRide)
                {
                    DazStatics.baseDstore.Button5ListOverRide.Insert(idx, addItem.tag);
                    DazStatics.baseDstore.Button5ListOverRideSource.Insert(idx, addItem.source);
                }
                else
                {
                    Button5List.Insert(idx, addItem.tag);
                    Button5ListSource.Insert(idx, addItem.source);
                }
            }
        }
        public void RemoveItem(TagSourceItem rmvItem)
        {
            if (CurrentHdrButton == 1)
            {
                RemoveItem(rmvItem, 1);
            }
            else if (CurrentHdrButton == 2)
            {
                RemoveItem(rmvItem, 2);
            }
            else if (CurrentHdrButton == 3)
            {
                RemoveItem(rmvItem, 3);
            }
            else if (CurrentHdrButton == 4)
            {
                RemoveItem(rmvItem, 4);
            }
            else if (CurrentHdrButton == 5)
            {
                RemoveItem(rmvItem, 5);
            }
        }
        public void RemoveItem(TagSourceItem rmvItem, int pageNum)
        {
            if (pageNum == 1)
            {
                RemoveItem(rmvItem, pageNum, DazStatics.baseDstore.Button1OverRide);
            }
            else if (pageNum == 2)
            {
                RemoveItem(rmvItem, pageNum, DazStatics.baseDstore.Button2OverRide);
            }
            else if (pageNum == 3)
            {
                RemoveItem(rmvItem, pageNum, DazStatics.baseDstore.Button3OverRide);
            }
            else if (pageNum == 4)
            {
                RemoveItem(rmvItem, pageNum, DazStatics.baseDstore.Button4OverRide);
            }
            else if (pageNum == 5)
            {
                RemoveItem(rmvItem, pageNum, DazStatics.baseDstore.Button5OverRide);
            }
        }
        public void RemoveItem(TagSourceItem rmvItem, int pageNum, bool overRide)
        {
            //Debug.Log("Daz remove trace" + rmvItem.tag + "?" + rmvItem.source + "?" + pageNum + "?" + overRide);
            if (pageNum == 1)
            {
                if (overRide)
                {
                    int rmvIdx = GetList(1, overRide).IndexOf(rmvItem);
                    DazStatics.baseDstore.Button1ListOverRide.RemoveAt(rmvIdx);
                    DazStatics.baseDstore.Button1ListOverRideSource.RemoveAt(rmvIdx);
                }
                else
                {
                    int rmvIdx = GetList(1, overRide).IndexOf(rmvItem);
                    Button1List.RemoveAt(rmvIdx);
                    Button1ListSource.RemoveAt(rmvIdx);
                }
            }
            else if (pageNum == 2)
            {
                if (overRide)
                {
                    int rmvIdx = GetList(2, overRide).IndexOf(rmvItem);
                    DazStatics.baseDstore.Button2ListOverRide.RemoveAt(rmvIdx);
                    DazStatics.baseDstore.Button2ListOverRideSource.RemoveAt(rmvIdx);
                }
                else
                {
                    int rmvIdx = GetList(2, overRide).IndexOf(rmvItem);
                    Button2List.RemoveAt(rmvIdx);
                    Button2ListSource.RemoveAt(rmvIdx);
                }
            }
            else if (pageNum == 3)
            {
                if (overRide)
                {
                    int rmvIdx = GetList(3, overRide).IndexOf(rmvItem);
                    DazStatics.baseDstore.Button3ListOverRide.RemoveAt(rmvIdx);
                    DazStatics.baseDstore.Button3ListOverRideSource.RemoveAt(rmvIdx);
                }
                else
                {

                    int rmvIdx = GetList(3, overRide).IndexOf(rmvItem);
                    Button3List.RemoveAt(rmvIdx);
                    Button3ListSource.RemoveAt(rmvIdx);
                }
            }
            else if (pageNum == 4)
            {
                if (overRide)
                {
                    int rmvIdx = GetList(4, overRide).IndexOf(rmvItem);
                    DazStatics.baseDstore.Button4ListOverRide.RemoveAt(rmvIdx);
                    DazStatics.baseDstore.Button4ListOverRideSource.RemoveAt(rmvIdx);
                }
                else
                {
                    int rmvIdx = GetList(4, overRide).IndexOf(rmvItem);
                    Button4List.RemoveAt(rmvIdx);
                    Button4ListSource.RemoveAt(rmvIdx);
                }
            }
            else if (pageNum == 5)
            {
                if (overRide)
                {
                    int rmvIdx = GetList(5, overRide).IndexOf(rmvItem);
                    DazStatics.baseDstore.Button5ListOverRide.RemoveAt(rmvIdx);
                    DazStatics.baseDstore.Button5ListOverRideSource.RemoveAt(rmvIdx);
                }
                else
                {
                    int rmvIdx = GetList(5, overRide).IndexOf(rmvItem);
                    Button5List.RemoveAt(rmvIdx);
                    Button5ListSource.RemoveAt(rmvIdx);
                }
            }
        }
        public void ResetData(List<TagSourceItem> newList)
        {
            if (CurrentHdrButton == 1)
            {
                if (DazStatics.baseDstore.Button1OverRide)
                {
                    DazStatics.baseDstore.Button1ListOverRide.Clear();
                    DazStatics.baseDstore.Button1ListOverRideSource.Clear();
                    foreach (TagSourceItem tgItem in newList)
                    {
                        DazStatics.baseDstore.Button1ListOverRide.Add(tgItem.tag);
                        DazStatics.baseDstore.Button1ListOverRideSource.Add(tgItem.source);
                    }
                }
                else
                {
                    Button1List.Clear();
                    Button1ListSource.Clear();
                    foreach (TagSourceItem tgItem in newList)
                    {
                        Button1List.Add(tgItem.tag);
                        Button1ListSource.Add(tgItem.source);
                    }
                }
            }
            else if (CurrentHdrButton == 2)
            {
                if (DazStatics.baseDstore.Button2OverRide)
                {
                    DazStatics.baseDstore.Button2ListOverRide.Clear();
                    DazStatics.baseDstore.Button2ListOverRideSource.Clear();
                    foreach (TagSourceItem tgItem in newList)
                    {
                        DazStatics.baseDstore.Button2ListOverRide.Add(tgItem.tag);
                        DazStatics.baseDstore.Button2ListOverRideSource.Add(tgItem.source);
                    }
                }
                else
                {
                    Button2List.Clear();
                    Button2ListSource.Clear();
                    foreach (TagSourceItem tgItem in newList)
                    {
                        Button2List.Add(tgItem.tag);
                        Button2ListSource.Add(tgItem.source);
                    }
                }
            }
            else if (CurrentHdrButton == 3)
            {
                if (DazStatics.baseDstore.Button3OverRide)
                {
                    DazStatics.baseDstore.Button3ListOverRide.Clear();
                    DazStatics.baseDstore.Button3ListOverRideSource.Clear();
                    foreach (TagSourceItem tgItem in newList)
                    {
                        DazStatics.baseDstore.Button3ListOverRide.Add(tgItem.tag);
                        DazStatics.baseDstore.Button3ListOverRideSource.Add(tgItem.source);
                    }
                }
                else
                {
                    Button3List.Clear();
                    Button3ListSource.Clear();
                    foreach (TagSourceItem tgItem in newList)
                    {
                        Button3List.Add(tgItem.tag);
                        Button3ListSource.Add(tgItem.source);
                    }
                }
            }
            else if (CurrentHdrButton == 4)
            {
                if (DazStatics.baseDstore.Button4OverRide)
                {
                    DazStatics.baseDstore.Button4ListOverRide.Clear();
                    DazStatics.baseDstore.Button4ListOverRideSource.Clear();
                    foreach (TagSourceItem tgItem in newList)
                    {
                        DazStatics.baseDstore.Button4ListOverRide.Add(tgItem.tag);
                        DazStatics.baseDstore.Button4ListOverRideSource.Add(tgItem.source);
                    }
                }
                else
                {
                    Button4List.Clear();
                    Button4ListSource.Clear();
                    foreach (TagSourceItem tgItem in newList)
                    {
                        Button4List.Add(tgItem.tag);
                        Button4ListSource.Add(tgItem.source);
                    }
                }
            }
            else if (CurrentHdrButton == 5)
            {
                if (DazStatics.baseDstore.Button5OverRide)
                {
                    DazStatics.baseDstore.Button5ListOverRide.Clear();
                    DazStatics.baseDstore.Button5ListOverRideSource.Clear();
                    foreach (TagSourceItem tgItem in newList)
                    {
                        DazStatics.baseDstore.Button5ListOverRide.Add(tgItem.tag);
                        DazStatics.baseDstore.Button5ListOverRideSource.Add(tgItem.source);
                    }
                }
                else
                {
                    Button5List.Clear();
                    Button5ListSource.Clear();
                    foreach (TagSourceItem tgItem in newList)
                    {
                        Button5List.Add(tgItem.tag);
                        Button5ListSource.Add(tgItem.source);
                    }
                }
            }
        }
        public List<TagSourceItem> GetCurrentList() //get List<Tag> of currently selected button
        {
            return GetList(CurrentHdrButton);
        }

        public void ReOrdertag(Tag tg, string source, bool Up)
        {
            //Debug.Log("Daz reorder tg=" + tg + " src=" + source + " up=" + Up + " tab=" + CurrentHdrButton + " count=" + GetCurrentList().Count);
            if (string.IsNullOrEmpty(source))
            {
                source = "base";
            }

            DazStatics.hdrButtonChangeInProgress = true;
            try
            {
                // Recurso novo (ainda não fixado) clicado: fixa na aba sem reordenar
                if (DiscoveredResources.Instance.newDiscoveries.ContainsKey(tg) && source == "base")
                {
                    DiscoveredResources.Instance.newDiscoveries.Remove(tg);
                    WorldInventory inv = ClusterManager.Instance.activeWorld.worldInventory;
                    if (!inv.pinnedResources.Contains(tg))
                    {
                        inv.pinnedResources.Add(tg);
                    }
                }
                else
                {
                    List<TagSourceItem> workingList = GetCurrentList();
                    //Debug.Log("Daz reorder tg=" + tg + " src=" + source + " up=" + Up + " tab=" + CurrentHdrButton + " count=" + workingList.Count + " idx=" + workingList.IndexOf(new TagSourceItem(tg, source)));
                    TagSourceItem target = new TagSourceItem(tg, source);
                    int oldIdx = workingList.IndexOf(target);
                    if (oldIdx >= 0)
                    {
                        int newIdx = Up ? oldIdx - 1 : oldIdx + 1;
                        if (newIdx >= 0 && newIdx < workingList.Count)
                        {
                            TagSourceItem other = workingList[newIdx];
                            workingList[newIdx] = target;
                            workingList[oldIdx] = other;
                            //Debug.Log("Daz reorder oldIdx=" + oldIdx + " newIdx=" + newIdx);
                            ResetData(workingList);
                        }
                    }
                }
            }
            finally
            {
                DazStatics.hdrButtonChangeInProgress = false;
            }

            DazStatics.ListRefreshRequired = true;
            DazStatics.RefreshAllPanels();

        }
    }

}