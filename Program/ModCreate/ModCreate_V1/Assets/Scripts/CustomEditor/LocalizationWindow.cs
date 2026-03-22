using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using Sirenix.OdinInspector.Editor;
using Sirenix.OdinInspector;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using XLua;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class LocalizationWindow : OdinMenuEditorWindow
{
    public class CopyItem
    {
        public bool _isCut;
        public OdinMenuItem _item;
        public CopyItem(OdinMenuItem item, bool isCut)
        {
            this._item = item;
            this._isCut = isCut;
        }
    }

    private static LuaEnv _luaEnv;
    public OdinMenuTree _tree;
    private static Dictionary<string, string> _stringsDic;
    public static LocalizationWindow _window;
    private static Action<string> _callback;
    private string _initKey;
    private CopyItem _copyDir, _copyWord;

    [MenuItem("Mod/Language", priority = 2)]
    public static LocalizationWindow OpenWindow()
    {
        return OpenWindow("");
    }

    public static LocalizationWindow OpenWindow(string key)
    {
        _window = GetWindow<LocalizationWindow>();
        LoadString();
        _window.position = GUIHelper.GetEditorWindowRect().AlignCenter(1024, 768);
        _window.MenuWidth = 700;
        _window._initKey = key;
        _callback = null;
        return _window;
    }

    public void Save()
    {
        GenerateLuaStringsFile();
        LoadString();

        _tree.MenuItems.Clear();
        ReBuildMenuTree(_tree);

        if (EditorUtility.DisplayDialog("Save.", "Save Sucessed...", "OK"))
        {

        }
    }

    public void Init(Action<string> callback)
    {
        _callback = callback;
    }

    public static string GetString(string key)
    {
        if (_stringsDic == null)
            LoadString();

        if (key != null && _stringsDic != null && _stringsDic.ContainsKey(key))
            return _stringsDic[key];

        return key;
    }

    public static string GetStringNull(string key)
    {
        if (_stringsDic == null)
            LoadString();

        if (key != null && _stringsDic != null && _stringsDic.ContainsKey(key))
            return _stringsDic[key];

        return "null";
    }

    public static void LoadString()
    {
        try
        {
            if (_luaEnv != null)
            {
                _luaEnv.Dispose();
                _luaEnv = null;
            }

            _luaEnv = new LuaEnv();

            string pathString = Application.streamingAssetsPath + "/Languages/strings.lua";
            if (File.Exists(pathString))
            {
                (new FileInfo(pathString)).IsReadOnly = false;
                FileStream stream = File.Open(pathString, FileMode.Open);
                using (StreamReader reader = new StreamReader(stream))
                {

                    string text = reader.ReadToEnd();
                    _luaEnv.DoString(System.Text.Encoding.UTF8.GetBytes(text));
                }
            }
            else
            {
                _luaEnv.DoString("STRINGS = { NEWDIR = \"\"}");
            }

            _stringsDic = new Dictionary<string, string>();
            string path = "STRINGS";
            LuaTable strings = _luaEnv.Global.GetInPath<LuaTable>(path);

            if (strings == null)
            {
                _luaEnv.DoString("STRINGS = { NEWDIR = \"\"}");
                strings = _luaEnv.Global.GetInPath<LuaTable>(path);
            }

            LanguageManager.GetLuaTableContentKey(_luaEnv, strings, path, ref _stringsDic);
        }
        catch (Exception ex)
        {
            _window.Close();
        }
    }

    protected override OdinMenuTree BuildMenuTree()
    {
        _tree = new OdinMenuTree(false);
        ReBuildMenuTree(_tree);
        JumpToTarget();
        return _tree;
    }

    protected void ReBuildMenuTree(OdinMenuTree tree)
    {
        foreach (var item in _stringsDic)
        {
            //if (!item.Key.Contains("INTERNET_TROLL"))
            //    continue;

            string path = item.Key.Replace('.', '/');
            tree.Add(path, new Localization(item.Key, item.Value), EditorIcons.Car);
            tree.GetMenuItem(path).OnRightClick += OnRightClick;
        }

        foreach (var item in _stringsDic)
        {
            //if (!item.Key.Contains("INTERNET_TROLL"))
            //    continue;

            string path = item.Key.Replace('.', '/');
            tree.GetMenuItem(path).Name += "       " + item.Value;
        }

        foreach (var item in _stringsDic)
        {
            string path = item.Key.Replace('.', '/');
            string[] paths = path.Split('/');

            //bool have = false;
            //for (int i = 0; i < paths.Length - 1; i++)
            //{
            //    string p = paths[i];
            //    if(p== "INTERNET_TROLL")
            //    {
            //        have = true;
            //        break;
            //    }
            //}

            //if (!have)
            //    continue;

            for (int i = 0; i < paths.Length - 1; i++)
            {
                string p = paths[0];
                for (int j = 1; j <= i; j++)
                    p += "/" + paths[j];

                tree.Add(p, new LocalizationKey(p));

                OdinMenuItem getMenuItem = _tree.GetMenuItem(p);
                if (getMenuItem != null)
                    getMenuItem.OnRightClick += OnRightClick;
            }
        }

        tree.Selection.OnSelectionChanged += OnSelectionChanged;
        tree.SortMenuItemsByName();
    }

    void JumpToTarget()
    {
        if(!string.IsNullOrEmpty(_initKey))
        {
            string[] strings = _initKey.Split('.');
            OdinMenuItem item = _tree.GetMenuItem(strings[0]);

            if (null == item)
                return;

            for (int i = 1; i < strings.Length - 1; i++)
            {
                OdinMenuItem find = item.ChildMenuItems.Find((n) => (n.Name == strings[i]));
                if (null != find)
                    item = find;
                else
                    break;
            }

            foreach (var i in item.ChildMenuItems)
            {
                if (i.ObjectInstance is Localization && ((Localization)i.ObjectInstance)._name == strings[strings.Length - 1])
                {
                    item = i;
                }
                else if (i.ObjectInstance is LocalizationKey && ((LocalizationKey)i.ObjectInstance)._name == strings[strings.Length - 1])
                {
                    item = i;
                }
            }

            item.Select(true);
        }
    }

    public void JumpToTarget(string key)
    {
        if (!string.IsNullOrEmpty(key))
        {
            string[] strings = key.Split('.');
            OdinMenuItem item = _tree.GetMenuItem(strings[0]);

            if (null == item)
                return;

            for (int i = 1; i < strings.Length - 1; i++)
            {
                OdinMenuItem find = item.ChildMenuItems.Find((n) => (n.Name == strings[i]));
                if (null != find)
                    item = find;
                else
                    break;
            }

            foreach (var i in item.ChildMenuItems)
            {
                if(i.ObjectInstance is Localization && ((Localization)i.ObjectInstance)._name == strings[strings.Length - 1])
                {
                    item = i;
                }
                else if (i.ObjectInstance is LocalizationKey && ((LocalizationKey)i.ObjectInstance)._name == strings[strings.Length - 1])
                {
                    item = i;
                }
            }

            item.Select(true);
        }
    }

    void OnRightClick(OdinMenuItem item)
    {
        if (item.Icon != null)
        {
            GenericMenu menu = new GenericMenu();
            menu.AddItem(new GUIContent("Delete Word"), false, DeleteWord, item);
            if (_callback != null)
                menu.AddItem(new GUIContent("Select Word"), false, SelectWord, item);
            menu.AddItem(new GUIContent("Copy Word"), false, CopyWord, item);
            menu.AddItem(new GUIContent("Cut Word"), false, CutWord, item);
            menu.ShowAsContext();
        }
        else
        {
            GenericMenu menu = new GenericMenu();
            menu.AddItem(new GUIContent("New Word"), false, AddWord, item);
            if (null != _copyWord)
                menu.AddItem(new GUIContent("Paste Word"), false, PasteWord, item);
            menu.AddItem(new GUIContent("Add Dir"), false, AddDir, item);
            menu.AddItem(new GUIContent("Delete Dir"), false, DeleteDir, item);
            menu.AddItem(new GUIContent("Copy Dir"), false, CopyDir, item);
            menu.AddItem(new GUIContent("Cut Dir"), false, CutDir, item);
            if (null != _copyDir)
                menu.AddItem(new GUIContent("Paste Dir"), false, PasteDir, item);
            menu.ShowAsContext();
        }
    }

    void CopyDir(object item)
    {
        _copyDir = new CopyItem((OdinMenuItem)item, false);
    }

    void CutDir(object item)
    {
        _copyDir = new CopyItem((OdinMenuItem)item, true);
    }

    void PasteDir(object item)
    {
        if (null != _copyDir)
        {
            if(_copyDir._isCut)
            {

                //修改dir和其下所有子节点路径,并修改所有节点引用
                RenameDirMenuItem((((OdinMenuItem)item).ObjectInstance as LocalizationKey).GetKey(), _copyDir._item);
                CopyDirMenuItem(item, _copyDir._item);
                DeleteDir(_copyDir._item, false);
            }
            else
            {
                //在新目录创建新dir并复制所有子节点
                CopyDirMenuItem(item, _copyDir._item);
            }

            Save();

            UnityEditor.AssetDatabase.SaveAssets();
            UnityEditor.AssetDatabase.Refresh();
        }
    }

    void AddDir(object item)
    {
        AddDir(item, null);
    }

    OdinMenuItem AddDir(object item, string childPath)
    {
        OdinMenuItem menu = (item as OdinMenuItem);
        string path = menu.GetFullPath() + "/" + (string.IsNullOrEmpty(childPath) ? "NEWDIR" : childPath);
        menu.MenuTree.Add(path, new LocalizationKey(path));

        OdinMenuItem getMenuItem = menu.MenuTree.GetMenuItem(path);
        if (getMenuItem != null)
            getMenuItem.OnRightClick += OnRightClick;

        return getMenuItem;
    }

    void DeleteDir(object item)
    {
        DeleteDir(item, true);
    }

    void DeleteDir(object item, bool showDialog)
    {
        OdinMenuItem menu = (item as OdinMenuItem);
        if (showDialog)
        {
            if (EditorUtility.DisplayDialog("Delete", "Are you sure to delete the dir \"" + menu.Name + "\".", "Yes", "No"))
            {
                menu.Parent.ChildMenuItems.Remove(menu);
            }
        }
        else
        {
            menu.Parent.ChildMenuItems.Remove(menu);
        }
    }

    void CopyWord(object item)
    {
        _copyWord = new CopyItem((OdinMenuItem)item, false);
    }

    void CutWord(object item)
    {
        _copyWord = new CopyItem((OdinMenuItem)item, true);
    }

    void PasteWord(object item)
    {
        if(null  != _copyWord)
        {
            if (_copyWord._isCut)
            {

                //rename word
                RenameWordMenuItem((((OdinMenuItem)item).ObjectInstance as LocalizationKey).GetKey(), _copyWord._item);
                CopyWordMenuItem(item, _copyWord._item);
                DeleteWord(_copyWord._item, false);
            }
            else
            {
                //在新目录创建新word
                CopyWordMenuItem(item, _copyWord._item);
            }

            Save();

            UnityEditor.AssetDatabase.SaveAssets();
            UnityEditor.AssetDatabase.Refresh();
        }
    }

    void AddWord(object item)
    {
        AddWord(item, null, null);
    }

    OdinMenuItem AddWord(object item, string childKey, string value)
    {
        OdinMenuItem menu = (item as OdinMenuItem);
        string path = menu.GetFullPath() + "/" + (string.IsNullOrEmpty(childKey) ? "NewString" : childKey);
        menu.MenuTree.Add(path, new Localization(path.Replace('/', '.'), string.IsNullOrEmpty(value) ? "NewStringValue" : value), EditorIcons.Car);

        OdinMenuItem getMenuItem = menu.MenuTree.GetMenuItem(path);
        if (getMenuItem != null)
            getMenuItem.OnRightClick += OnRightClick;

        return getMenuItem;
    }

    void DeleteWord(object item)
    {
        DeleteWord(item, true);
    }

    void DeleteWord(object item, bool showDialog)
    {
        OdinMenuItem menu = (item as OdinMenuItem);
        if (showDialog)
        {
            if (EditorUtility.DisplayDialog("Delete", "Are you sure to delete the word \"" + menu.Name + "\".", "Yes", "No"))
            {
                menu.Parent.ChildMenuItems.Remove(menu);
            }
        }
        else
        {
            menu.Parent.ChildMenuItems.Remove(menu);
        }
    }

    void SelectWord(object item)
    {
        OdinMenuItem menu = (item as OdinMenuItem);
        if (EditorUtility.DisplayDialog("Delete", "Are you sure to select the word \"" + menu.Name + "\".", "Yes", "No"))
        {
            if (_callback != null)
            {
                Localization l = menu.ObjectInstance as Localization;
                if (l != null)
                    _callback(l.GetKey());
            }
            //this.Close();
        }
    }

    void CopyDirMenuItem(object targetParent, OdinMenuItem source)
    {
        OdinMenuItem newItem = AddDir(targetParent, ((LocalizationKey)source.ObjectInstance)._name);
        for (int i = 0; i < source.ChildMenuItems.Count; i++)
        {
            if (source.ChildMenuItems[i].ObjectInstance is LocalizationKey)
            {
                CopyDirMenuItem(newItem, source.ChildMenuItems[i]);
            }
            else if (source.ChildMenuItems[i].ObjectInstance is Localization)
            {
                CopyWordMenuItem(newItem, source.ChildMenuItems[i]);
            }
        }
    }

    void RenameDirMenuItem(string parentPath, OdinMenuItem source)
    {
        LocalizationKey key = source.ObjectInstance as LocalizationKey;
        string oldKey = key.GetKey();
        string newKey = parentPath + "." + key._name;
        ReplaceContentKey(oldKey, newKey.ToUpper());

        for (int i = 0; i < source.ChildMenuItems.Count; i++)
        {
            if (source.ChildMenuItems[i].ObjectInstance is LocalizationKey)
            {
                RenameDirMenuItem(newKey, source.ChildMenuItems[i]);
            }
            else if (source.ChildMenuItems[i].ObjectInstance is Localization)
            {
                RenameWordMenuItem(newKey, source.ChildMenuItems[i]);
            }
        }
    }

    void CopyWordMenuItem(object targetParent, OdinMenuItem source)
    {
        OdinMenuItem newItem = AddWord(targetParent, ((Localization)source.ObjectInstance)._name, ((Localization)source.ObjectInstance)._value); 
    }

    void RenameWordMenuItem(string parentPath, OdinMenuItem source)
    {
        Localization key = source.ObjectInstance as Localization;
        string oldKey = key.GetKey();
        string newKey = parentPath + "." + key._name;
        ReplaceContentKey(oldKey, newKey.ToUpper());
    }

    protected override void OnDestroy()
    {
        //if (EditorUtility.DisplayDialog("Save", "Are you sure to save the lacalization.", "Save", "Cancel"))
        //{
        //    GenerateLuaStringsFile();
        //}

        //_luaEnv.Dispose();
        //_luaEnv = null;
        //_stringsDic = null;
    }

    protected void OnSelectionChanged()
    {

    }

    void GenerateLuaStringsFile()
    {
        string content = "--[[ \n";
        content += "***********************************************************************\n";
        content += "*** NOTICE TO TRANSLATORS: DO NOT EDIT THIS FILE DIRECTLY! ***\n\n";
        content += "We have provided a standard PO file to translation in /StreamingAssets/Languages/PO/strings.po\n";
        content += "To add a new language:\n";
        content += "- Use a PO editor such as POEdit (http://www.poedit.net/) to translate strings.po\n";
        content += "- Load your own PO file under /StreamingAssets/Languages/language.lua.txt\n\n";
        content += "***********************************************************************\n";
        content += "]]\n\n";

        if (null != _tree)
        {
            LocalizationNode localizationData = new LocalizationNode("STRINGS", _tree.GetMenuItem("STRINGS"), true);
            string stirngLocalization = "";
            localizationData.GenerateLuaString(ref stirngLocalization);
            content += stirngLocalization.Substring(0, stirngLocalization.Length - 2);

            string path = Application.streamingAssetsPath + "/Languages/strings.lua";
            (new FileInfo(path)).IsReadOnly = false;

            FileStream stream = File.Create(path);
            using (StreamWriter writer = new StreamWriter(stream))
            {
                writer.Write(content);
                writer.Close();
                writer.Dispose();
            }

            SavePOT(localizationData);
        }
    }

    void SavePOT(LocalizationNode localizationData)
    {
        string path = Application.streamingAssetsPath + "/Languages/PO/strings.pot";
        //if (File.Exists(path))
        //    File.Delete(path);

        (new FileInfo(path)).IsReadOnly = false;

        FileStream stream = File.Create(path);
        StreamWriter writer = new StreamWriter(stream, Encoding.UTF8);

        //#, fuzzy
        //msgid ""
        //msgstr ""
        //"Project-Id-Version: ESportsClub\n"
        //"POT-Creation-Date: \n"
        //"PO-Revision-Date: \n"
        //"Last-Translator: \n"
        //"Language-Team: CraftsmanGames\n"
        //"MIME-Version: 1.0\n"
        //"Content-Type: text/plain; charset=UTF-8\n"
        //"Content-Transfer-Encoding: 8bit\n"
        //"X-Generator: Poedit 2.0.6\n"

        writer.WriteLine("#, fuzzy");
        writer.WriteLine("msgid \"\"");
        writer.WriteLine("msgstr \"\"");
        writer.WriteLine("\"Project-Id-Version: ESportsClub \\n\"");
        writer.WriteLine("\"POT-Creation-Date: \\n\"");
        writer.WriteLine("\"PO-Revision-Date: \\n\"");
        writer.WriteLine("\"Last-Translator: \\n\"");
        writer.WriteLine("\"Language-Team: CraftsmanGames \\n\"");
        writer.WriteLine("\"Content-Type: text/plain; \"");
        writer.WriteLine("\"charset=UTF-8 \\n\"");
        writer.WriteLine("\"Content-Transfer-Encoding: 8bit \\n\"");
        writer.WriteLine("\"X-Generator: Poedit 2.0.6 \\n\"");
        writer.WriteLine("");

        if (null != localizationData)
        {
            localizationData.GeneratePOT(ref writer);
        }

        writer.Close();
        writer.Dispose();
    }

    public void ReplaceContentKey(string key, string newKey)
    {
        //配置引用
        List<string> pathes = new List<string>();
        Dictionary<string, string> modify = new Dictionary<string, string>();
        GetAllAssetFile(Application.dataPath + "/Resources/Config", ref pathes);

        string n_key = key + "\n", n_newKey = newKey + "\n";
        string s_key = key + "\"", s_newKey = newKey + "\"";

        foreach (var path in pathes)
        {
            using (StreamReader reader = new StreamReader(path))
            {
                string content = reader.ReadToEnd();
                if (content.Contains(n_key))
                {
                    modify.Add(path, content.Replace(n_key, n_newKey));
                }
                else if(content.Contains(s_key))
                {
                    modify.Add(path, content.Replace(s_key, s_newKey));
                }
            }
        }

        if (modify.Count > 0)
        {
            //if (null != ModWindow._instance)
            //{
            //    ModWindow._instance.Close();
            //    //ModWindow.OpenWindow();
            //}

            foreach (var path in modify)
            {
                (new FileInfo(path.Key)).IsReadOnly = false;
                using (StreamWriter writer = new StreamWriter(path.Key))
                {
                    writer.Write(path.Value);
                    writer.Close();
                    writer.Dispose();
                }

                //EditorUtility.SetDirty(Resources.Load("Assets/Assets" + path.Key));
            }

            //AssetDatabase.SaveAssets();
            //AssetDatabase.Refresh();
        }

        GC.Collect();
    }

    void GetAllAssetFile(string path, ref List<string> pathes)
    {
        foreach (var file in Directory.GetFiles(path))
        {
            if (file.EndsWith(".asset"))
                pathes.Add(file);
        }

        foreach (var dir in Directory.GetDirectories(path))
        {
            GetAllAssetFile(dir, ref pathes);
        }
    }
}

public class LocalizationNode
{
    public string key;
    public string singleKey;
    public List<LocalizationNode> category;
    public List<LocalizationContent> content;
    public LocalizationNode parent;

    public LocalizationNode(string key, OdinMenuItem menuItem, bool newAdd)
    {
        this.key = key;

        if (key.Contains("."))
            singleKey = key.Substring(key.LastIndexOf('.') + 1);
        else
            singleKey = key;

        category = new List<LocalizationNode>();
        content = new List<LocalizationContent>();

        if (null != menuItem)
        {
            foreach (OdinMenuItem menuItemChild in menuItem.ChildMenuItems)
            {
                if (menuItemChild.ChildMenuItems.Count == 0)
                {
                    Localization data = menuItemChild.ObjectInstance as Localization;
                    if (data != null)
                    {
                        LocalizationContent child = new LocalizationContent(data.GetKey(), data._value);
                        child.parent = this;
                        content.Add(child);
                    }
                }
                else if (menuItemChild.ChildMenuItems.Count > 0)
                {
                    LocalizationKey data = menuItemChild.ObjectInstance as LocalizationKey;
                    LocalizationNode child = new LocalizationNode(data.GetKey(), menuItemChild, true);
                    child.parent = this;
                    category.Add(child);
                }
            }

            category.Sort((x, y) => (x.singleKey.CompareTo(y.singleKey)));
            content.Sort((x, y) => (x.singleKey.CompareTo(y.singleKey)));
        }
    }

    public void GenerateLuaString(ref string luaString)
    {
        int depth = 0;
        LocalizationNode p = parent;
        while (p != null)
        {
            depth++;
            p = p.parent;
        }
        string space = "";
        for (int i = 0; i < depth; i++)
        {
            space += "    ";
        }

        category.Sort((x, y) => (x.singleKey.CompareTo(y.singleKey)));
        content.Sort((x, y) => (x.singleKey.CompareTo(y.singleKey)));

        luaString += space + singleKey + " = {\n";

        for (int i = 0; i < category.Count; i++)
        {
            category[i].GenerateLuaString(ref luaString);
        }

        for (int i = 0; i < content.Count; i++)
        {
            content[i].GenerateLuaString(ref luaString);
        }

        luaString += space + "},\n";
    }

    public void GeneratePOT(ref StreamWriter writer)
    {
        for (int i = 0; i < category.Count; i++)
        {
            category[i].GeneratePOT(ref writer);
        }

        for (int i = 0; i < content.Count; i++)
        {
            writer.WriteLine("#. " + content[i].key);
            writer.WriteLine("msgctxt \"" + content[i].key + "\"");
            writer.WriteLine("msgid \"" + content[i].value + "\"");
            writer.WriteLine("msgstr \"\"");
            writer.WriteLine();
        }
    }

}

public class LocalizationContent
{
    public string key;
    public string singleKey;
    public string value;
    public LocalizationNode parent;

    public LocalizationContent(string key, string value)
    {
        this.key = key;
        singleKey = key.Substring(key.LastIndexOf('.') + 1);
        this.value = value;
    }

    public void GenerateLuaString(ref string luaString)
    {
        int depth = 0;
        LocalizationNode p = parent;
        while (p != null)
        {
            depth++;
            p = p.parent;
        }

        string space = "";
        for (int i = 0; i < depth; i++)
        {
            space += "    ";
        }

        string content = value.Replace("\n", "\\n");
        content = content.Replace("\"", "\\\"");
        luaString += space + singleKey + " = \"" + content + "\",\n";
    }
}

public class TreeNode
{
    public enum TreeNodeType
    {
        Item,
        Switch
    }

    public string name;
    public TreeNodeType nodeType = TreeNodeType.Item;
    public TreeNode parent;
    public List<TreeNode> children = null;
    public bool isOpen = false;
    public static TreeNode _instance = null;

    public static TreeNode Get()
    {
        if (_instance == null)
        {
            _instance = new TreeNode();
        }
        return _instance;
    }

    public void InsertNode(TreeNode node)
    {
        if (this.children == null)
        {
            this.children = new List<TreeNode>();
        }
        children.Add(node);
        node.parent = this;
    }

    public void OpenAllNode(TreeNode node, bool open)
    {
        node.isOpen = open;
        if (node.children != null && node.children.Count > 0)
        {
            for (int i = 0; i < node.children.Count; i++)
            {
                OpenAllNode(node.children[i], open);
            }
        }
    }

    public void ForceOpen()
    {
        TreeNode node = this;
        node.isOpen = true;
        while (node.parent != null)
        {
            node = node.parent;
            node.isOpen = true;
        }
    }

    public TreeNode GetChild(string name)
    {
        if (children != null && children.Count > 0)
        {
            for (int i = 0; i < children.Count; i++)
            {
                if (children[i].name == name)
                    return children[i];
            }
        }

        return null;
    }

    /// <summary>
    /// Root Node Only
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    public TreeNode GetPathChild(string path)
    {
        string[] param = path.Split('.');
        TreeNode node = null;
        if (param.Length > 1)
        {
            node = GetChild(param[1]);
            if (null != node)
            {
                for (int i = 2; i < param.Length; i++)
                {
                    node = node.GetChild(param[i]);
                    if (null == node)
                        break;
                }
            }
        }
        return node;
    }

    public string GetPath()
    {
        string path = name;
        TreeNode node = this;
        while (node.parent != null)
        {
            node = node.parent;
            path = node.name + "." + path;
        }
        return path;
    }

    public TreeNode GenerateFileTree(List<string> list, bool openAllNode = true)
    {
        TreeNode root = new TreeNode();
        root = GenerateFileNode("", "STRINGS.", list);
        OpenAllNode(root, openAllNode);
        return root;
    }

    public TreeNode GenerateFileNode(string parentFullPath, string path, List<string> list)
    {
        TreeNode node = new TreeNode();
        string[] segment = path.Split('.');
        if (segment.Length > 1)
        {
            string name = segment[0];
            node.name = name;
            node.nodeType = TreeNodeType.Switch;
            string fullPath = parentFullPath + name + ".";
            List<string> allChildrenPath = list.FindAll(s =>
            {
                if (s.StartsWith(fullPath) && s != fullPath)
                {
                    return true;
                }
                return false;
            }
            );
            List<string> dirList = new List<string>();
            for (int i = 0; i < allChildrenPath.Count; i++)
            {
                string childPath = allChildrenPath[i].Remove(0, fullPath.Length);
                string[] childPathSegment = childPath.Split('.');
                if (childPathSegment.Length > 1)
                {
                    string childDirPath = childPathSegment[0];
                    if (!dirList.Contains(childDirPath))
                    {
                        dirList.Add(childDirPath);
                        TreeNode childNode = GenerateFileNode(fullPath, childDirPath + ".", list);
                        node.InsertNode(childNode);
                    }
                }
                else
                {
                    TreeNode childNode = GenerateFileNode(fullPath, childPath, list);
                    node.InsertNode(childNode);
                }
            }
        }
        else
        {
            node.name = path;
            node.nodeType = TreeNodeType.Item;
            list.Remove(path);
        }
        return node;
    }

}
#endif