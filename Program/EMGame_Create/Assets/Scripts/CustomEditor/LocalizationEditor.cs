#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using XLua;
using System.Text;

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;

namespace LocalizationEditor
{
    public class LocalizationEditor : EditorWindow// OdinEditorWindow
    {
        //[MenuItem("Tools/Localization Editor")]
        public static LocalizationEditor AddWindow()
        {
            //创建窗口
            //Rect wr = new Rect(0, 100, 1000, 900);
            LocalizationEditor window = EditorWindow.GetWindow<LocalizationEditor>();//(LocalizationEditor)EditorWindow.GetWindowWithRect(typeof(LocalizationEditor), wr, true, "Localization Editor");

            window.Show();

            LoadString();

            return window;
        }

        public static void GetLuaTableContentKey(LuaTable table, string path, ref Dictionary<string,string> strings)
        {
            foreach (var key in table.GetKeys<string>())
            {
                string pathKey = path + "." + key;
                LuaTable t = _luaEnv.Global.GetInPath<LuaTable>(pathKey);
                if (t != null)
                {
                    GetLuaTableContentKey(t, pathKey, ref strings);
                }
                else
                {
                    string value = _luaEnv.Global.GetInPath<string>(pathKey);
                    value = value.Replace("\n", "\\n");
                    value = value.Replace("\"", "\\\"");
                    strings.Add(pathKey,value);
                }
            }
        }

        public static void LoadString()
        {
            if(_luaEnv==null)
            {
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
            }

             _stringsDic = new Dictionary<string, string>();
            string path = "STRINGS";
            LuaTable strings = _luaEnv.Global.GetInPath<LuaTable>(path);
            GetLuaTableContentKey(strings, path, ref _stringsDic);        
        }

        public static string GetString(string key)
        {
            if (_stringsDic == null)
                LoadString();

            if (key != null && _stringsDic != null && _stringsDic.ContainsKey(key))
                return _stringsDic[key];

            return "null";
        }

        private Dictionary<string, LocalizationNode> _localizationDic;
        private Dictionary<string, LocalizationContent> _contentDic;

        private LocalizationNode _localizationData;
        private LocalizationNode _detailLocalization;
        private LocalizationContent _detailContent;
        private static LuaEnv _luaEnv;
        private static Dictionary<string, string> _stringsDic;

        private TreeNode _root, _currentNode, _customRoot, _drawRoot;
        private int _treeIndex = 0;

        Vector2 _scrollPos, _detailNodeScrollPos, _detailContentScrollPos;
        Rect _searchRect, _scrollRectMin, _scrollRectMax, _treeRect, _detailLableRect, _detailNameTitleRect, _detailNameRect,
            _detailValueTitleRect, _detailValueContentRect, _detailLocalNodeTitleRect, _detailLocalContentTitleRect, _detailLocalScrollItemRect,
            _detailLocalNodeScrollRect, _detailLocalNodeScrollRectMax, _detailLocalContentScrollRect, _detailLocalContentScrollRectMax;
        GUIStyle _drawStyle;
        string _searchText, _detailTitle, _detailName, _detailContentText;
        StringBuilder _stringBuilder;

        Action<string> _callback;
        bool HaveSelect { get { return _callback != null; } }
        bool _changed, _selected;

        Color _colorGray = Color.black;

        public void Init(Action<string> callback)
        {
            _callback = callback;
        }

        void Awake()
        {
            _luaEnv = new LuaEnv();

            string path = Application.streamingAssetsPath+ "/Languages/strings.lua";
            if (File.Exists(path))
            {
                (new FileInfo(path)).IsReadOnly = false;
                FileStream stream = File.Open(path, FileMode.Open);
                using (StreamReader reader = new StreamReader(stream))
                {

                    string text = reader.ReadToEnd();
                    _luaEnv.DoString(System.Text.Encoding.UTF8.GetBytes(text));
                }
            }
            else
            {
                //读取不到时 新建strings
                _luaEnv.DoString(GenerateLuaStringsFile());
            }

            ////读取lua strings
            //TextAsset textAsset = Resources.Load<TextAsset>("Lua/strings.lua");
            //if (null == textAsset)
            //{
            //    //读取不到时 新建strings
            //    _luaEnv.DoString(GenerateLuaStringsFile());
            //}
            //else
            //    _luaEnv.DoString(textAsset.bytes);

            _searchRect = new Rect(0, 0, 300, 20);
            _scrollRectMin = new Rect(0, 20, 300, 900);
            _scrollRectMax = new Rect(0, 20, 300, 900);
            _treeRect = new Rect(0, 20, 0, 20);
            _detailLableRect = new Rect(310, 0, 600, 20);
            _detailNameTitleRect = new Rect(310, 20, 40, 20);
            _detailNameRect = new Rect(350, 20, 600, 20);
            _detailValueTitleRect = new Rect(310, 40, 40, 20);
            _detailValueContentRect = new Rect(350, 40, 600, 400);
            _detailLocalNodeTitleRect = new Rect(310, 60, 800, 20);
            _detailLocalNodeScrollRect = new Rect(310, 80, 800, 320);
            _detailLocalNodeScrollRectMax = new Rect(0, 0, 800, 320);
            _detailLocalContentTitleRect = new Rect(310, 400, 800, 20);
            _detailLocalContentScrollRect = new Rect(310, 420, 800, 320);
            _detailLocalContentScrollRectMax = new Rect(0, 0, 800, 320);
            _detailLocalScrollItemRect = new Rect(20, 0, 800, 20);

            _drawStyle = new GUIStyle();
            _drawStyle.normal.background = null;

            _searchText = "";
            _detailTitle = "";
            _detailName = "";
            _detailContentText = "";
            _stringBuilder = new StringBuilder();

            LoadData();

            GenerateTree();

            _drawRoot = _root;

            SelectNode(_root);
        }

        #region GUI
        //绘制窗口时调用

        //protected override void OnGUI()
        void OnGUI()
        {
            //base.OnGUI();
 
            //打开一个通知栏
            //this.ShowNotification(new GUIContent("This is a Notification"));

            _treeIndex = 0;
            //ShowFileTree(root, 0);

            //绘制搜索栏
            string searchText = EditorGUI.TextField(_searchRect, _searchText);
            if(_searchText != searchText)
            {
                _searchText = searchText;
                if(string.IsNullOrEmpty(_searchText))
                {
                    _drawRoot = _root;
                }
                else
                {
                    GenerateCustomTree(_searchText);
                    _drawRoot = _customRoot;
                }
            }

            //绘制左侧导航栏
            //_scrollPos = EditorGUILayout.BeginScrollView(_scrollPos, GUILayout.Width(300), GUILayout.Height(this.position.height));
            _scrollRectMin.height = this.position.height;
            _scrollRectMax.height = 25 + 20 * TreeTotalLevel(_drawRoot);
            _scrollPos = GUI.BeginScrollView(_scrollRectMin, _scrollPos, _scrollRectMax);
            DrawFileTree(_drawRoot, 0);
            //EditorGUILayout.EndScrollView();
            GUI.EndScrollView();

            //绘制右侧信息栏
            ///Title
            GUI.Label(_detailLableRect, _detailTitle);
            GUI.Label(_detailValueTitleRect, "Value");
            ///Operation
            float pos = this.position.width;
            if(_detailLocalization != null)
            {
                //删除节点
                if (_detailLocalization != _localizationData)
                {
                    pos -= 80;
                    if (GUI.Button(new Rect(pos, 0, 80, 20), "Delete"))
                    {
                        if(EditorUtility.DisplayDialog("Delete", "Are you sure to delete node " + _detailLocalization.key + " ?\n" + FindNodeReference(_detailLocalization), "Yes", "No"))
                        {
                            _changed = true;

                            //Delete
                            _localizationDic.Remove(_detailLocalization.key);
                            _detailLocalization.Delete();

                            //Refresh
                            Refresh(true);
                            return;
                        }
                    }
                    GUI.Label(_detailNameTitleRect, "Key");
                    string name = EditorGUI.TextField(_detailNameRect, _detailName);
                    if (name != _detailName)
                    {
                        _changed = true;

                        name = name.ToUpper().Replace(".", "");
                        //节点名字变化
                        string newKey = _detailLocalization.key.Substring(0, _detailLocalization.key.LastIndexOf(_detailLocalization.singleKey)) + name;
                        _detailLocalization.ChangeReferenceKey(newKey);
                        if (_localizationDic.ContainsKey(newKey) && null != _localizationDic[newKey])
                        {
                            ShowNotification(new GUIContent(newKey + " is already existed !!!"));
                        }
                        else
                        {
                            _detailName = name;
                            if (name != "")
                            {
                                string oldKey = _detailLocalization.key;
                                List<string> stringLocal = new List<string>();
                                List<string> stringContent = new List<string>();
                                foreach (var item in _localizationDic)
                                {
                                    if (item.Key.Contains(oldKey) && (item.Key == oldKey || item.Key.Substring(oldKey.Length, 1) == "."))
                                    {
                                        stringLocal.Add(item.Key);
                                    }
                                }
                                foreach (var item in _contentDic)
                                {
                                    if (item.Key.Contains(oldKey) && (item.Key == oldKey || item.Key.Substring(oldKey.Length, 1) == "."))
                                    {
                                        stringContent.Add(item.Key);
                                    }
                                }

                                _detailLocalization.ChangeName(name);

                                foreach (var item in stringLocal)
                                {
                                    _localizationDic.Add(_localizationDic[item].key, _localizationDic[item]);
                                    _localizationDic.Remove(item);
                                }
                                foreach (var item in stringContent)
                                {
                                    _contentDic.Add(_contentDic[item].key, _contentDic[item]);
                                    _contentDic.Remove(item);
                                }

                                _currentNode.name = name;
                                SelectNode(_currentNode);
                            }
                        }
                    }
                }

                //内容
                ///Node
                _detailLocalNodeScrollRect.width = _detailLocalNodeScrollRectMax.width = _detailLocalContentScrollRect.width = _detailLocalContentScrollRectMax.width = position.width - 312;
                _detailLocalScrollItemRect.width = _detailLocalNodeScrollRect.width - 20;
                GUI.Label(_detailLocalNodeTitleRect, "Node");
                if (GUI.Button(new Rect(position.width - 20, 60, 20, 20), "+"))
                {
                    _changed = true;

                    //Add new node
                    LocalizationNode local = _detailLocalization.AddNewCategory();
                    _localizationDic.Add(local.key, local);
                    Refresh(false);
                    TreeNode node = _detailLocalization == _localizationData ? _drawRoot : _drawRoot.GetPathChild(_detailLocalization.key);
                    SelectNode(node);
                    node.ForceOpen();
                    return;
                }
                _detailLocalNodeScrollRectMax.height = _detailLocalization.category.Count * 20;
                _detailNodeScrollPos = GUI.BeginScrollView(_detailLocalNodeScrollRect, _detailNodeScrollPos, _detailLocalNodeScrollRectMax);
                for (int i = 0; i < _detailLocalization.category.Count; i++)
                {
                    _detailLocalScrollItemRect.y = i * 20;
                    _drawStyle.normal.textColor = _colorGray;
                    if (GUI.Button(_detailLocalScrollItemRect, _detailLocalization.category[i].singleKey, _drawStyle))
                    {
                        //跳转
                        string path = _currentNode.GetPath() + "." + _detailLocalization.category[i].singleKey;
                        _searchText = "";
                        Refresh(false);
                        TreeNode node = _drawRoot.GetPathChild(path);
                        SelectNode(node);
                        node.ForceOpen();
                        DrawFileTree(_drawRoot, 0);
                        return;
                    }
                    if(GUI.Button(new Rect(0, _detailLocalScrollItemRect.y, 20, 20), "-"))
                    {
                        //Delete
                        if (EditorUtility.DisplayDialog("Delete", "Are you sure to delete node " + _detailLocalization.category[i].key + " ?\n" + FindNodeReference(_detailLocalization.category[i]), "Yes", "No"))
                        {
                            _changed = true;

                            //Delete
                            _localizationDic.Remove(_detailLocalization.category[i].key);
                            _detailLocalization.category[i].Delete();

                            //Refresh
                            Refresh(false);
                            return;
                        }
                    }
                }
                GUI.EndScrollView();

                ///Content
                GUI.Label(_detailLocalContentTitleRect, "Content");
                if (GUI.Button(new Rect(position.width - 20, 400, 20, 20), "+"))
                {
                    _changed = true;

                    //Add new content
                    LocalizationContent content = _detailLocalization.AddNewContent();
                    _contentDic.Add(content.key, content);
                    Refresh(false);
                    TreeNode node = _detailLocalization == _localizationData ? _drawRoot : _drawRoot.GetPathChild(_detailLocalization.key);
                    SelectNode(node);
                    node.ForceOpen();
                    return;
                }
                _detailLocalContentScrollRectMax.height = _detailLocalization.content.Count * 20;
                _detailContentScrollPos = GUI.BeginScrollView(_detailLocalContentScrollRect, _detailContentScrollPos, _detailLocalContentScrollRectMax);
                for (int i = 0; i < _detailLocalization.content.Count; i++)
                {
                    _detailLocalScrollItemRect.y = i * 20;
                    _drawStyle.normal.textColor = _colorGray;
                    if (GUI.Button(_detailLocalScrollItemRect, _detailLocalization.content[i].singleKey, _drawStyle))
                    {
                        //跳转
                        string path = _currentNode.GetPath() + "." + _detailLocalization.content[i].singleKey;
                        _searchText = "";
                        Refresh(false);
                        TreeNode node = _drawRoot.GetPathChild(path);
                        SelectNode(node);
                        node.ForceOpen();
                        DrawFileTree(_drawRoot, 0);
                        return;
                    }
                    if (GUI.Button(new Rect(0, _detailLocalScrollItemRect.y, 20, 20), "-"))
                    {
                        //Delete
                        if (EditorUtility.DisplayDialog("Delete", "Are you sure to delete content " + _detailLocalization.content[i].key + " ?\n" + FindContentReference(_detailLocalization.content[i].referenceKey), "Yes", "No"))
                        {
                            _changed = true;

                            _contentDic.Remove(_detailLocalization.content[i].key);
                            _detailLocalization.content[i].Delete();

                            Refresh(false);
                            return;
                        }
                    }
                }
                GUI.EndScrollView();
            }
            else if(_detailContent != null)
            {
                if(HaveSelect)
                {
                    pos -= 80;
                    if (GUI.Button(new Rect(pos, 0, 80, 20), "Select"))
                    {
                        if (EditorUtility.DisplayDialog("Select", "Are you sure to select content " + _detailContent.key + " ?", "Yes", "No"))
                        {
                            _selected = true;
                            Close();
                            return;
                        }
                    }
                }
                pos -= 80;
                if (GUI.Button(new Rect(pos, 0, 80, 20), "Delete"))
                {
                    if (EditorUtility.DisplayDialog("Delete", "Are you sure to delete content " + _detailContent.key + " ?\n" + FindContentReference(_detailContent.referenceKey), "Yes", "No"))
                    {
                        _changed = true;

                        //Delete
                        _contentDic.Remove(_detailContent.key);
                        _detailContent.Delete();

                        Refresh(true);
                        return;
                    }
                }
                GUI.Label(_detailNameTitleRect, "Key");
                string name = EditorGUI.TextField(_detailNameRect, _detailName);
                if (name != _detailName)
                {
                    _changed = true;

                    name = name.ToLower().Replace(".", "");
                    //叶子名字变化
                    string newKey = _detailContent.key.Substring(0, _detailContent.key.LastIndexOf(_detailContent.singleKey)) + name;
                    _detailContent.ChangeReferenceKey(newKey);
                    if (_contentDic.ContainsKey(newKey) && null != _contentDic[newKey])
                    {
                        ShowNotification(new GUIContent(newKey + " is already existed !!!"));
                    }
                    else
                    {
                        _detailName = name;
                        if (name != "")
                        {
                            _contentDic.Remove(_detailContent.key);
                            _detailContent.ChangeName(name);
                            _contentDic.Add(_detailContent.key, _detailContent);

                            _currentNode.name = name;
                            SelectNode(_currentNode);
                        }
                    }
                }

                string value = EditorGUI.TextArea(_detailValueContentRect, _detailContentText, EditorStyles.textArea);
                if(value != _detailContentText)
                {
                    _changed = true;

                    //叶子值变化
                    _detailContent.value = value;
                    _detailContentText = value;
                }
            }
        }

        void Refresh(bool reselect)
        {
            //Refresh
            if (string.IsNullOrEmpty(_searchText))
            {
                GenerateTree();
                _drawRoot = _root;
            }
            else
            {
                GenerateCustomTree(_searchText);
                _drawRoot = _customRoot;
            }

            if (reselect)
            {
                SelectNode(_drawRoot);
                DrawFileTree(_drawRoot, 0);
            }
        }

        void GenerateTree()
        {
            List<string> nodes = new List<string>();
            _localizationData.GenerateNodeTree(ref nodes);
            _root = (new TreeNode()).GenerateFileTree(nodes, false);
            _root.isOpen = true;
        }

        void GenerateCustomTree(string search)
        {
            List<string> nodes = new List<string>();
            foreach (var item in _localizationDic)
            {
                if(item.Value.singleKey.ToLower().Contains(search))
                {
                    nodes.Add(item.Key);
                }
            }

            foreach (var item in _contentDic)
            {
                if (item.Value.singleKey.ToLower().Contains(search))
                {
                    nodes.Add(item.Key);
                }
            }

            _customRoot = (new TreeNode()).GenerateFileTree(nodes, true);
            _customRoot.isOpen = true;
        }

        int TreeTotalLevel(TreeNode node)
        {
            int level = 1;
            if (node == null || node.children == null || !node.isOpen)
            {
                return 1;
            }

            for (int i = 0; i < node.children.Count; i++)
            {
                level += TreeTotalLevel(node.children[i]);
            }

            return level;
        }

        private void ShowFileTree(TreeNode node, int level)
        {
            string prefix = "";
            for (int i = 0; i < level; i++)
            {
                prefix += "~";
            }
            Debug.Log(prefix + node.name);
            if (node == null || node.children == null)
            {
                return;
            }
            for (int i = 0; i < node.children.Count; i++)
            {
                ShowFileTree(node.children[i], level + 1);
            }
        }

        void DrawFileTree(TreeNode node, int level)
        {
            if (node == null)
            {
                return;
            }

            if (node == _currentNode)
            {
                _drawStyle.normal.textColor = Color.red;
            }
            else
            {
                _drawStyle.normal.textColor = _colorGray;
            }

            _treeRect.x = 5 + 20 * level;
            _treeRect.y = 25 + 20 * _treeIndex;
            _treeRect.width = node.name.Length * 25;
            _treeIndex++;

            if (node.nodeType == TreeNode.TreeNodeType.Switch)
            {
                if(node.isOpen)
                {
                    _stringBuilder = new StringBuilder("-");
                }
                else
                {
                    _stringBuilder = new StringBuilder("+");
                }

                bool open = EditorGUI.Foldout(_treeRect, node.isOpen, _stringBuilder.Append(node.name).ToString(), true, _drawStyle);
                if (open != node.isOpen)
                {
                    node.isOpen = open;
                    SelectNode(node);
                }
            }
            else
            {
                if (GUI.Button(_treeRect, node.name, _drawStyle))
                {
                    SelectNode(node);
                    EditorUtility.FocusProjectWindow();
                }
            }

            if (node == null || !node.isOpen || node.children == null)
            {
                return;
            }
            for (int i = 0; i < node.children.Count; i++)
            {
                DrawFileTree(node.children[i], level + 1);
            }
        }

        void SelectNode(TreeNode node)
        {
            _currentNode = node;

            _detailTitle = "";
            _detailName = "";
            _detailContentText = "";
            _detailContent = null;
            _detailLocalization = null;

            TreeNode temp = node;
            string path = node.name;
            while (temp.parent != null)
            {
                temp = temp.parent;
                path = temp.name + "." + path;
            }

            if (!_localizationDic.TryGetValue(path, out _detailLocalization))
            {
                if (!_contentDic.TryGetValue(path, out _detailContent))
                    return;
                else
                {
                    _detailTitle = _detailContent.key;
                    _detailName = _detailContent.singleKey;
                    _detailContentText = _detailContent.value;
                }
            }
            else
            {
                _detailTitle = _detailLocalization.key;
                _detailName = _detailLocalization.singleKey;
            }
        }

        //protected override void OnDestroy()
        void OnDestroy()
        {
            //base.OnDestroy();

            if (_changed)
            {
                //if (EditorUtility.DisplayDialog("Save", "Do you want to save to lua ? ", "Yes", "No"))
                {
                    //Save To Lua
                    GenerateLuaStringsFile();

                    //Refresh POT
                    RefreshPOT();

                    //Refresh dictionary
                    if (null != _localizationData)
                    {
                        _stringsDic = new Dictionary<string, string>();
                        _localizationData.GenerateStringDic(ref _stringsDic);
                    }

                    //Save language file
                    //GenerateLuaLanguageFile();

                    //Generate keys
                    List<string> keys = new List<string>();
                    List<string> values = new List<string>();
                    _localizationData.GetKeys(ref keys);
                    _localizationData.GetValues(ref values);
                    //LanguageComponentTool.GenerateKeys(keys, values);

                    foreach(var content in _localizationData.GetAllChildContent())
                    {
                        if(content._keyReference != null)
                        {
                            ChangeReferenceKey(content._keyReference.key, content._keyReference.newKey);
                        }
                    }

                    AssetDatabase.Refresh();
                }
            }

            if (_selected)
                _callback(_detailContent.key);

            _luaEnv.Dispose();
        }
        #endregion

        #region Data

        string GenerateLuaStringsFile()
        {

            string path = Application.streamingAssetsPath + "/Languages/strings.lua";
            (new FileInfo(path)).IsReadOnly = false;

            FileStream stream = File.Create(path);
            using (StreamWriter writer = new StreamWriter(stream))
            {
                writer.WriteLine("--[[");
                writer.WriteLine("***********************************************************************");
                writer.WriteLine("*** NOTICE TO TRANSLATORS: DO NOT EDIT THIS FILE DIRECTLY! ***");
                writer.WriteLine("");
                writer.WriteLine("We have provided a standard PO file to translation in /StreamingAssets/Languages/PO/strings.po");
                writer.WriteLine("To add a new language:");
                writer.WriteLine("- Use a PO editor such as POEdit (http://www.poedit.net/) to translate strings.po");
                writer.WriteLine("- Load your own PO file under /StreamingAssets/Languages/language.lua.txt");
                writer.WriteLine("");
                writer.WriteLine("***********************************************************************");
                writer.WriteLine("]]");
                writer.WriteLine("");

                if (null != _localizationData)
                {
                    string content = "";
                    _localizationData.GenerateLuaString(ref content);
                    writer.Write(content.Substring(0, content.Length - 2));
                }
                else
                {
                    writer.WriteLine("STRINGS = {");
                    writer.WriteLine("}");
                }
            }

            return "STRINGS = {}";
        }

        void LoadData()
        {
            LuaTable dataTable = _luaEnv.Global.GetInPath<LuaTable>("STRINGS");
            _localizationData = new LocalizationNode("STRINGS", dataTable);

            _localizationDic = new Dictionary<string, LocalizationNode>();
            _contentDic = new Dictionary<string, LocalizationContent>();

            _localizationData.AddToDic(_localizationDic, _contentDic);

            //Debug.Log(localizationData.category.Count + "   " + localizationData.content.Count);
        }

        void RefreshPOT()
        {
            string path = Application.streamingAssetsPath + "/Languages/PO/strings.pot";
            //if (File.Exists(path))
            //    File.Delete(path);

            (new FileInfo(path)).IsReadOnly = false;

            FileStream stream = File.Create(path);
            StreamWriter writer = new StreamWriter(stream, Encoding.UTF8);
            
            writer.WriteLine("\"Application: MyGame\n\"");
            writer.WriteLine("\"POT Version: 2.0\n\"");
            writer.WriteLine("");

            if (null != _localizationData)
            {
                _localizationData.GeneratePOT(ref writer);
            }

            writer.Close();
            writer.Dispose();
        }

        void GenerateLuaLanguageFile()
        {
            //Defult EN
            File.Copy(Application.dataPath + "/Resources/Lua/strings.lua.txt", Application.streamingAssetsPath + "/Languages/Lua/language_en.lua.txt", true);

            // CN
            File.Copy(Application.dataPath + "/Resources/Lua/strings.lua.txt", Application.streamingAssetsPath + "/Languages/Lua/language_cn.lua.txt", true);
        }

        #endregion

        #region Language Text Reference
        string FindNodeReference(LocalizationNode nodeData)
        {
            string result = "";

            foreach (var item in nodeData.GetAllChildContent())
            {
                result += FindContentReference(item.referenceKey, false);
            }

            if (string.IsNullOrEmpty(result))
            {
                result = "References:\n" + result;
            }

            return result;
        }

        string FindContentReference(string key, bool showTitle = true)
        {
            string result = "";

            //UI引用
            LanguageTextComponent[] targets = Resources.FindObjectsOfTypeAll<LanguageTextComponent>();

            for (int i = 0; i < targets.Length; i++)
            {
                if(targets[i]._languageKey == key)
                {
                    string r = targets[i].name;
                    Transform t = targets[i].transform;
                    while (null != t.parent)
                    {
                        r += " from " + t.parent.name;
                        t = t.parent;
                    }
                    result += r + "\n";
                }
            }

            //配置引用
            object[] objs = Resources.LoadAll("Assets/Assets");
            List<string> pathes = new List<string>();
            GetAllAssetFile(Application.dataPath + "/Assets", ref pathes);
            foreach (var path in pathes)
            {
                using (StreamReader reader = new StreamReader(path))
                {
                    if(reader.ReadToEnd().Contains(key))
                    {
                        result += path + "\n";
                    }
                }
            }

           GC.Collect();

            if(showTitle && !string.IsNullOrEmpty(result))
            {
                result = "References:\n" + result;
            }

            return result;
        }

        void ChangeNodeReferenceKey(LocalizationNode nodeData, string key)
        {
            foreach (var item in nodeData.category)
            {
                ChangeNodeReferenceKey(item, key + "." + item.singleKey);
            }

            foreach (var item in nodeData.content)
            {
                ChangeReferenceKey(item.key, key + "." + item.singleKey);
            }
        }

        void ChangeReferenceKey(string key, string replace)
        {
            LanguageTextComponent[] targets = Resources.FindObjectsOfTypeAll<LanguageTextComponent>();

            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i]._languageKey == key)
                {
                    targets[i]._languageKey = replace;
                }
            }

            object[] objs = Resources.LoadAll("Assets/Assets");
            List<string> assetsPathes = new List<string>();
            Dictionary<string, string> changePathes = new Dictionary<string, string>();
            GetAllAssetFile(Application.dataPath + "/Assets", ref assetsPathes);
            
            foreach (var path in assetsPathes)
            {
                using (StreamReader reader = new StreamReader(path))
                {
                    string content = reader.ReadToEnd();
                    if (content.Contains(key))
                    {
                        changePathes.Add(path, content.Replace(key, replace));
                    }
                }
            }

            foreach (var item in changePathes)
            {
                (new FileInfo(item.Key)).IsReadOnly = false;
                using (StreamWriter writer = new StreamWriter(item.Key))
                {
                    writer.Write(item.Value);
                }
            }

            GC.Collect();
        }

        void GetAllAssetFile(string path, ref List<string> pathes)
        {
            foreach (var file in Directory.GetFiles(path))
            {
                if(file.EndsWith(".asset"))
                    pathes.Add(file);
            }

            foreach(var dir in Directory.GetDirectories(path))
            {
                GetAllAssetFile(dir, ref pathes);
            }
        }
        #endregion
    }

    public class LocalizationNode
    {
        public string key;
        public string singleKey;
        public List<LocalizationNode> category;
        public List<LocalizationContent> content;
        public LocalizationNode parent;

        public KeyReference _keyReference;
        public string referenceKey { get { return _keyReference == null ? key : _keyReference.key; } }

        public LocalizationNode(string key, LuaTable table)
        {
            this.key = key;

            if (key.Contains("."))
                singleKey = key.Substring(key.LastIndexOf('.') + 1);
            else
                singleKey = key;

            category = new List<LocalizationNode>();
            content = new List<LocalizationContent>();

            if (null != table)
            {
                foreach (var item in table.GetKeys<string>())
                {
                    object itemContent = table.GetInPath<object>(item);
                    if (itemContent is string)
                    {
                        LocalizationContent child = new LocalizationContent(key + "." + item, itemContent.ToString());
                        child.parent = this;
                        content.Add(child);
                    }
                    else if (itemContent is LuaTable)
                    {
                        LocalizationNode child = new LocalizationNode(key + "." + item, itemContent as LuaTable);
                        child.parent = this;
                        category.Add(child);
                    }
                }

                category.Sort((x, y) => (x.singleKey.CompareTo(y.singleKey)));
                content.Sort((x, y) => (x.singleKey.CompareTo(y.singleKey)));
            }
        }

        public LocalizationNode(string key, OdinMenuItem menuItem,bool newAdd )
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
                    if (menuItemChild.ChildMenuItems.Count==0)
                    {
                        Localization data = menuItemChild.ObjectInstance as Localization;
                        LocalizationContent child = new LocalizationContent(data.GetKey(), data._value);
                        child.parent = this;
                        content.Add(child);
                    }
                    else if (menuItemChild.ChildMenuItems.Count >0 )
                    {
                        LocalizationKey data = menuItemChild.ObjectInstance as LocalizationKey;
                        LocalizationNode child = new LocalizationNode(data.GetKey(), menuItemChild,true);
                        child.parent = this;
                        category.Add(child);
                    }
                }

                category.Sort((x, y) => (x.singleKey.CompareTo(y.singleKey)));
                content.Sort((x, y) => (x.singleKey.CompareTo(y.singleKey)));
            }
        }

        public void Delete()
        {
            if(null != parent)
            {
                parent.category.Remove(this);
            }
        }

        public void ChangeName(string name)
        {
            key = key.Substring(0, key.LastIndexOf(singleKey)) + name;
            singleKey = name;

            for (int i = 0; i < category.Count; i++)
            {
                category[i].ChangePath(key);
            }
            for (int i = 0; i < content.Count; i++)
            {
                content[i].ChangePath(key);
            }
        }

        public void ChangePath(string path)
        {
            key = path + "." + singleKey;
            for (int i = 0; i < category.Count; i++)
            {
                category[i].ChangePath(key);
            }
            for (int i = 0; i < content.Count; i++)
            {
                content[i].ChangePath(key);
            }
        }

        public void ChangeReferenceKey(string newKey)
        {
            if (null == _keyReference)
                _keyReference = new KeyReference(key, newKey);
            _keyReference.ChangeNewKey(newKey);

            foreach (var item in category)
            {
                item.ChangeReferenceKey(newKey + "." + item.singleKey);
            }

            foreach (var item in content)
            {
                item.ChangeReferenceKey(newKey + "." + item.singleKey);
            }
        }

        public void GetKeys(ref List<string> keys)
        {
            for (int i = 0; i < category.Count; i++)
            {
                category[i].GetKeys(ref keys);
            }
            for (int i = 0; i < content.Count; i++)
            {
                keys.Add(content[i].key);
            }
        }

        public void GetValues(ref List<string> values)
        {
            for (int i = 0; i < category.Count; i++)
            {
                category[i].GetValues(ref values);
            }
            for (int i = 0; i < content.Count; i++)
            {
                values.Add(content[i].value);
            }
        }

        public void GenerateNodeTree(ref List<string> list)
        {
            if(category.Count == 0 && content.Count == 0)
                list.Add(key);
            for(int i = 0; i < category.Count; i ++)
            {
                category[i].GenerateNodeTree(ref list);
            }
            for (int i = 0; i < content.Count; i++)
            {
                list.Add(content[i].key);
            }
        }
        
        public void GenerateCustomNodeTree(string search, ref List<string> list)
        {
            //list.Add(key);
            for (int i = 0; i < category.Count; i++)
            {
                if (category[i].key.ToLower().Contains(search))
                {
                    list.Add("STRINGS." + category[i].key.Substring(category[i].key.ToLower().IndexOf(search)));
                }
                category[i].GenerateCustomNodeTree(search, ref list);
            }
            for (int i = 0; i < content.Count; i++)
            {
                if (content[i].key.ToLower().Contains(search))
                {
                    list.Add("STRINGS." + content[i].key.Substring(content[i].key.ToLower().IndexOf(search)));
                }
            }
        }

        public LocalizationContent AddNewContent()
        {
            int index = content.Count;
            string contentKey = "new_content_" + index;
            while (null != content.Find((n) => (n.singleKey == contentKey)))
            {
                index++;
                contentKey = "new_content_" + index;
            }
            LocalizationContent newcontent = new LocalizationContent(key + "." + contentKey, "");
            newcontent.parent = this;
            content.Add(newcontent);

            return newcontent;
        }

        public LocalizationNode AddNewCategory()
        {
            int index = category.Count;
            string categoryKey = "NEW_CATEGORY_" + index;
            while (null != category.Find((n) => (n.singleKey == categoryKey)))
            {
                index++;
                categoryKey = "NEW_CATEGORY_" + index;
            }
            LocalizationNode newcategory = new LocalizationNode(key + "." + categoryKey, null);
            newcategory.parent = this;
            category.Add(newcategory);

            return newcategory;
        }

        public List<LocalizationContent> GetAllChildContent()
        {
            List<LocalizationContent> result = new List<LocalizationContent>();

            result.AddRange(content);

            for (int i = 0; i < category.Count; i++)
            {
                result.AddRange(category[i].GetAllChildContent());
            }

            return result;
        }

        //public Localization GetTargetCategory(string key)
        //{
        //    foreach (var item in category)
        //    {
        //        string[] param = item.key.Split('.');
        //        if (param[param.Length - 1] == key)
        //            return item;
        //    }

        //    Debug.LogError("Cannot find category " + key + " in " + this.key);
        //    return null;
        //}

        //public LocalizationContent GetTargetContent(string key)
        //{
        //    foreach (var item in content)
        //    {
        //        string[] param = item.key.Split('.');
        //        if (param[param.Length - 1] == key)
        //            return item;
        //    }

        //    Debug.LogError("Cannot find content " + key + " in " + this.key);
        //    return null;
        //}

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
                writer.WriteLine("#. " + key);
                writer.WriteLine("msgctxt \"" + key + "\"");
                writer.WriteLine("msgid \"" + content[i].singleKey + "\"");
                writer.WriteLine("msgstr \"\"");
                writer.WriteLine();
            }
        }

        public void GenerateStringDic(ref Dictionary<string, string> dic)
        {
            foreach (var item in category)
            {
                item.GenerateStringDic(ref dic);
            }

            foreach (var item in content)
            {
                dic.Add(item.key, item.value);
            }
        }

        public void AddToDic(Dictionary<string, LocalizationNode> dicLocal, Dictionary<string, LocalizationContent> dicContent)
        {
            if (!dicLocal.ContainsKey(key))
                dicLocal.Add(key, this);
            else
                dicLocal[key] = this;
            for (int i = 0; i < category.Count; i++)
            {
                category[i].AddToDic(dicLocal, dicContent);
            }
            for (int i = 0; i < content.Count; i++)
            {
                dicContent.Add(content[i].key, content[i]);
            }
        }
    }

    public class LocalizationContent
    {
        public string key;
        public string singleKey;
        public string value;
        public LocalizationNode parent;
        public KeyReference _keyReference;
        public string referenceKey { get { return _keyReference == null ? key : _keyReference.key; } }

        public LocalizationContent(string key, string value)
        {
            this.key = key;
            singleKey = key.Substring(key.LastIndexOf('.') + 1);
            this.value = value;
        }

        public void Delete()
        {
            if (null != parent)
            {
                parent.content.Remove(this);
            }
        }

        public void ChangeName(string name)
        {
            key = key.Substring(0, key.LastIndexOf(singleKey)) + name;
            singleKey = name;
        }

        public void ChangePath(string path)
        {
            key = path + "." + singleKey;
        }

        public void ChangeReferenceKey(string newKey)
        {
            if (null == _keyReference)
                _keyReference = new KeyReference(key, newKey);

            _keyReference.ChangeNewKey(newKey);
        }

        public void GenerateLuaString(ref string luaString)
        {
            int depth = 0;
            LocalizationNode p = parent;
            while(p != null)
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

    public class KeyReference
    {
        public string key;
        public string newKey;

        public KeyReference(string key, string newKey)
        {
            this.key = key;
            this.newKey = newKey;
        }

        public void ChangeNewKey(string newKey)
        {
            this.newKey = newKey;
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
            while(node.parent != null)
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
}

#endif