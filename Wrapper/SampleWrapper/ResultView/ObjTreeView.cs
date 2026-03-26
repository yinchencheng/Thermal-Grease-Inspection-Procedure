using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AntdUI;
using Keyence.LjDevCommon;
using Keyence.LjDevMeasure;
using LjDevExt;
using System.Collections;

namespace LjdSampleWrapper
{
    public partial class ObjectTreeView : Tree
    {
        public delegate void SelectedObjectChangedEventHandler(ObjectTreeView sender);
        public ObjectTreeView()
        {
            InitializeComponent();
            Gap = 4;
            SelectChanged += ResultTree_SelectChanged;
            NodeMouseClick += ResultTree_NodeMouseClick;
            NodeMouseDoubleClick += ResultTree_NodeMouseDoubleClick;
        }
        private void ResultTree_NodeMouseDoubleClick(object sender, TreeSelectEventArgs e)
        {
            if(e != null && e.Item != null && e.Item.CanExpand)
            {
                e.Item.Expand = !e.Item.Expand;   
            }
        }
        private void ResultTree_NodeMouseClick(object sender, TreeSelectEventArgs e)
        {
            TreeItem targetItem = e.Item;
            if (targetItem != null)
            {
                if (!targetItem.Sub.Any())
                {
                    AppendSubItems(ref targetItem, true);
                }
                else
                {
                    for (int i = 0; i < targetItem.Sub.Count; i++)
                    {
                        TreeItem curSub = targetItem.Sub[i];
                        if(!curSub.Sub.Any() && AppendSubItems(ref curSub, false))
                        {
                            targetItem.Sub[i] = curSub;
                        }
                    }
                }
            }
        }
        public bool UseRawName { get; set; } = false;
        public object SelectedObject => GetItemObject(SelectedItem, out object obj) ? obj : null;
        public (int, string) SelectedItemCode =>
            GetItemCode(SelectedItem, out string code, out int parentIdx) ? (parentIdx, code) : (-1, "");
        private TreeItem SelectedItem { get; set; } = null;
        public event SelectedObjectChangedEventHandler SelectedObjectChanged;
        private void ResultTree_SelectChanged(object sender, TreeSelectEventArgs e)
        {
            SelectedItem = e == null ? null : e.Item;
            SelectedObjectChanged?.Invoke(this);
           
        }
        private bool GetItemCode(TreeItem item,out string code,out int parentIdx)
        {
            code = "";
            parentIdx = -1;
            if (item == null || item.Name == null) { return false; }
            if(item.PARENTITEM == null) 
            {
                parentIdx = int.TryParse(item.Name, out int oIdx) ? oIdx : parentIdx;
                return parentIdx > -1; 
            }
            bool isIdx = int.TryParse(item.Name,out int idx);
            if(!GetItemCode(item.PARENTITEM,out string pcode,out parentIdx))
            {
                return false;
            }
            code = string.Format("{0:S}{1:S}{2:S}",pcode,
                isIdx ? "" : ".", isIdx ? string.Format("[{0:D}]", idx) : item.Name);
            return !string.IsNullOrEmpty(code);
        }
        private bool GetItemObject(TreeItem item,out object obj)
        {
            obj = null;
            if(!GetItemCode(item,out string code,out int parentIdx) ||
                parentIdx >= (Objects == null ? 0 : Objects.Count)) { return false; }
            return Objects[parentIdx].Item1.GetItem(LItemInfo.Create(code), out obj);           
        }

        //需避免对象属性/成员中循环展开以避免栈溢出，此处未做对应代码防错
        private List<(object,string)> Objects = new List<(object,string)>();
        public void SetToolInfo(IList<ILToolInfo> toolInfos)
        {
            Objects.Clear();
            if(toolInfos != null)
            {
                for(int i = 0;i < toolInfos.Count;i++)
                {
                    Objects.Add((toolInfos[i], string.Format("{0:S} {1:S}ms {2:S}",
                        string.IsNullOrEmpty(toolInfos[i].Name) ? toolInfos[i].ToString() : toolInfos[i].Name,
                        toolInfos[i].Result.ProcessingTime.Milliseconds.ToString("f1"),
                        toolInfos[i].Result.ErrorCode.ToString())));
                }
            }
            ShowResultTree();
        }
        public void SetItems(IList<(object,string)> items)
        {
            Objects.Clear();
            if (items != null)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if(items[i].Item1 != null && !string.IsNullOrEmpty(items[i].Item2))
                    {
                        Objects.Add((items[i].Item1, items[i].Item2));
                    }
                }
            }
            ShowResultTree();
        }
        public void SetItems<T>(IList<T> items,Func<T,string> nameFunc = null)
        {
            Objects.Clear();
            if (items != null)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i] != null)
                    {
                        string name = nameFunc == null ? null : nameFunc.Invoke(items[i]);
                        name = string.IsNullOrEmpty(name) ? string.Format("[{0:D}] {1:S}", i, items[i].ToString()) : name;
                        Objects.Add((items[i], name));
                    }
                }
            }
            ShowResultTree();
        }
        public void SetItems<T>(IList<T> items, Func<T,(object,string)> objFunc = null)
        {
            Objects.Clear();
            if (items != null)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i] != null)
                    {
                        (object,string) obj = objFunc == null ? (items[i],null) : objFunc.Invoke(items[i]);
                        if(obj.Item1 != null)
                        {
                            string name = string.IsNullOrEmpty(obj.Item2) ? string.Format("[{0:D}] {1:S}", i, items[i].ToString()) : obj.Item2;
                            Objects.Add((obj.Item1, name));
                        }
                    }
                }
            }
            ShowResultTree();
        }
        public void ClearItems()
        {
            Objects.Clear();
            ShowResultTree();
        }
        private void ShowResultTree()
        {
            Items.Clear();
            if(Objects == null || !Objects.Any()) { return; }
            List<TreeItem> items = new List<TreeItem>();
            for(int i = 0;i < Objects.Count;i++)
            {
                object curObj = Objects[i].Item1;
                if (curObj != null)
                {
                    items.Add(AsTreeItem(curObj, Objects[i].Item2, i.ToString(),true));
                }
            }
            Items.AddRange(items);
        }
        //允许展开的最大数组长度
        private const int MaxShownListLength = 512;
        private bool AppendSubItems(ref TreeItem item,bool tryExpand)
        {
            if(!GetItemObject(item, out object obj)) { return false; }
            TreeItem newItem = AsTreeItem(obj, item.Text, item.Name, true);
            if (newItem.Sub.Any())
            {
                item.Text = newItem.Text;
                item.Sub.AddRange(newItem.Sub);
                if (tryExpand) { item.Expand = true; }
                return true;
            }
            return false;
        }
        private TreeItem AsTreeItem(object obj,string text,string name,bool addSubItem)
        {
            if(obj == null) { return null; }
            text = string.IsNullOrEmpty(text) ? obj.ToString() : text;
            if(LToolReflection.CreateLItemValue(obj,out LItemValue value))
            {
                return new TreeItem(string.Format("{0:S} : {1:S}", text, value.ToString())) { Name = name};
            }
            TreeItem treeItem = new TreeItem(text) { Name = name};
            if(addSubItem)
            {
                if (obj.GetLItemInfos(out LItemInfo[] subItems, out bool isList, out int ListCount))
                {
                    List<TreeItem> subTreeItems = new List<TreeItem>();
                    if (isList && ListCount > 0)
                    {
                        treeItem.Text = string.Format("{0:S}[]  {1:D}", text, ListCount);
                        IList objList = (IList)obj;
                        ListCount = Math.Min(objList.Count, ListCount);
                        if (ListCount <= MaxShownListLength)
                            for (int i = 0; i < ListCount; i++)
                            {
                                subTreeItems.Add(AsTreeItem(objList[i], 
                                    string.Format("{0:S}[{1:D}]", text, i), i.ToString(),false));
                            }
                    }
                    else
                    {
                        Type objType = obj.GetType();
                        foreach (LItemInfo item in subItems)
                        {
                            if (obj.GetItem(item, out object subObj))
                            {
                                subTreeItems.Add(AsTreeItem(subObj,
                                    UseRawName || !ResultTitleBuf.GetMemberTitle(objType, item.Name, out string title)
                                    ? item.Name : title, item.Name,false));
                            }
                        }
                    }
                    subTreeItems.RemoveAll(t => t == null);
                    if (subTreeItems.Any())
                    {
                        treeItem.Sub.AddRange(subTreeItems);
                        return treeItem;
                    }
                }
            }
            return treeItem;
        }

        public void ClearSelection()
        {
            if(SelectedItem != null)
            {
                SelectedItem.Select = false;
                SelectedItem = null;
                SelectedObjectChanged?.Invoke(this);
            }
        }
    }
}
