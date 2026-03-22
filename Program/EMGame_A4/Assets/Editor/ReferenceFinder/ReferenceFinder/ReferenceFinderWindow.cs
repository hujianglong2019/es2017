using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEditor.IMGUI.Controls;
using System.Linq;



public class ReferenceInfo : EditorWindow
{
	//依赖模式的key
	const string isDependPrefKey = "ReferenceFinderData_IsDepend";

	public static ReferenceFinderData data = new ReferenceFinderData();
	private static bool initializedData = false;

    private bool isDepend = false;
	public bool needUpdateState = true;

	public bool needUpdateAssetTree = false;
	private bool initializedGUIStyle = false;
	//工具栏按钮样式
	private GUIStyle toolbarButtonGUIStyle;
	//工具栏样式
	private GUIStyle toolbarGUIStyle;
    //选中资源列表
    public List<string> selectedAssetGuid = new List<string>();

	public AssetTreeView m_AssetTreeView;

    public AssetSearchField AssetSearch;

    [SerializeField]
	private TreeViewState m_TreeViewState;


    private string docUrl = "https://confluence.leihuo.netease.com/pages/viewpage.action?pageId=21214849";

    //查找资源引用信息
    [MenuItem("Assets/查找资源引用",false,400)]
	static void FindRef()
	{
		InitDataIfNeeded();
		OpenWindow();
		ReferenceInfo window = GetWindow<ReferenceInfo>();
		window.UpdateSelectedAssets();
	}

	//打开窗口
	[MenuItem("LX/查找资源引用",false,90000)]
	static void OpenWindow()
	{
		ReferenceInfo window = GetWindow<ReferenceInfo>();
		window.wantsMouseMove = false;
		window.titleContent = new GUIContent("查找引用");
        window.Show();
		window.Focus();
        SortHelper.Init();
	}

	//初始化数据
	static void InitDataIfNeeded()
	{
        if (!initializedData)
		{
			//初始化数据
			if(!data.ReadFromCache())
			{
				data.CollectDependenciesInfo();
			}
			initializedData = true;
		}
	}

    private void Update()
    {
        if (AssetSearch != null)
        {
            AssetSearch.Tick();
        }
    }

    //初始化GUIStyle
    void InitGUIStyleIfNeeded()
	{
		if (!initializedGUIStyle)
		{
			toolbarButtonGUIStyle = new GUIStyle("ToolbarButton");
			toolbarGUIStyle = new GUIStyle("Toolbar");
            initializedGUIStyle = true;
		}
	}

	//更新选中资源列表
	private void UpdateSelectedAssets()
	{
		selectedAssetGuid.Clear();
		foreach(var obj in Selection.objects)
		{
			string path = AssetDatabase.GetAssetPath(obj);
			//如果是文件夹
			if (Directory.Exists(path))
			{
				string[] folder = new string[] { path };
				//将文件夹下所有资源作为选择资源
				string[] guids = AssetDatabase.FindAssets(null, folder);
				foreach(var guid in guids)
				{
					if (!selectedAssetGuid.Contains(guid) &&
							!Directory.Exists(AssetDatabase.GUIDToAssetPath(guid)))
					{
						selectedAssetGuid.Add(guid);
					}
				}
			}
			//如果是文件资源
			else
			{
				string guid = AssetDatabase.AssetPathToGUID(path);
				selectedAssetGuid.Add(guid);
			}
		}
		needUpdateAssetTree = true;
	}

	private void UpdateDragAssets()
	{
		if (EditorWindow.mouseOverWindow)
		{
			var tempObj = DragAreaGetObject.GetOjbects();
			if (tempObj != null)
			{
				InitDataIfNeeded();
				selectedAssetGuid.Clear();
				foreach(var obj in tempObj)
				{
					string path = AssetDatabase.GetAssetPath(obj);
					//如果是文件夹
					if (Directory.Exists(path))
					{
						string[] folder = new string[] { path };
						//将文件夹下所有资源作为选择资源
						string[] guids = AssetDatabase.FindAssets(null, folder);
						foreach(var guid in guids)
						{
							if (!selectedAssetGuid.Contains(guid) &&
									!Directory.Exists(AssetDatabase.GUIDToAssetPath(guid)))
							{
								selectedAssetGuid.Add(guid);
							}
						}
					}
					//如果是文件资源
					else
					{
						string guid = AssetDatabase.AssetPathToGUID(path);
						selectedAssetGuid.Add(guid);
					}
				}
				needUpdateAssetTree = true;
			}
		}
		
	}

	//通过选中资源列表更新TreeView
	private void UpdateAssetTree()
	{
		if (needUpdateAssetTree && selectedAssetGuid.Count != 0)
		{
			var root = SelectedAssetGuidToRootItem(selectedAssetGuid);
			if(m_AssetTreeView == null)
			{
				//初始化TreeView
				if (m_TreeViewState == null)
					m_TreeViewState = new TreeViewState();
				var headerState = AssetTreeView.CreateDefaultMultiColumnHeaderState(position.width);
                //var multiColumnHeader = new MultiColumnHeader(headerState);
                var multiColumnHeader = new ClickColumn(headerState);
                m_AssetTreeView = new AssetTreeView(m_TreeViewState, multiColumnHeader);
			}
			m_AssetTreeView.assetRoot = root;
			//m_AssetTreeView.CollapseAll();
			m_AssetTreeView.Reload();
			needUpdateAssetTree = false;
		}
	}

	private void OnEnable()
	{
		isDepend = PlayerPrefs.GetInt(isDependPrefKey, 0) == 1;
	}

	private void OnGUI()
	{
		UpdateDragAssets();
		InitGUIStyleIfNeeded();
		DrawOptionBar();
		UpdateAssetTree();
		if (m_AssetTreeView != null)
		{
			//绘制Treeview
            
			m_AssetTreeView.OnGUI(new Rect(0, toolbarGUIStyle.fixedHeight, position.width, position.height - toolbarGUIStyle.fixedHeight));
		}
        
	}

    private void OnDestroy()
    {
        if (AssetSearch != null)
        {
            AssetSearch.RemoveListener();
        }
    }

    public void DrawSearchField()
    {
        if (AssetSearch == null)
        {
            AssetSearch = new AssetSearchField();
            AssetSearch.AddListenerOnValueChanged(OnSearchStringChanged);
        }
        AssetSearch.Draw();
    }

    private void OnSearchStringChanged(string searchString)
    {
        filterString = searchString;
        needUpdateAssetTree = true;
        Repaint();
    }

    //绘制上条
    public void DrawOptionBar()
	{
		EditorGUILayout.BeginHorizontal(toolbarGUIStyle);
		//刷新数据
		if (GUILayout.Button("点击更新本地库", toolbarButtonGUIStyle))
		{
			data.CollectDependenciesInfo();
			needUpdateAssetTree = true;
			EditorGUIUtility.ExitGUI();
		}
		//修改模式
		bool PreIsDepend = isDepend;
		isDepend = GUILayout.Toggle(isDepend, isDepend ? "依赖模式" : "引用模式", toolbarButtonGUIStyle, GUILayout.Width(100));
		if(PreIsDepend != isDepend)
		{
			OnModelSelect();
		}
		GUILayout.FlexibleSpace();
        DrawSearchField();
        //文档
        if (GUILayout.Button("使用说明", toolbarButtonGUIStyle))
        {
            Application.OpenURL(docUrl);
        }
        //扩展
        if (GUILayout.Button("展开", toolbarButtonGUIStyle))
		{
			if (m_AssetTreeView != null) m_AssetTreeView.ExpandAll();
		}
		//折叠
		if (GUILayout.Button("折叠", toolbarButtonGUIStyle))
		{
			if (m_AssetTreeView != null) m_AssetTreeView.CollapseAll();
		}
		EditorGUILayout.EndHorizontal();
	}

	private void OnModelSelect()
	{
		needUpdateAssetTree = true;
		PlayerPrefs.SetInt(isDependPrefKey, isDepend ? 1 : 0);
	}


	//生成root相关
	private HashSet<string> updatedAssetSet = new HashSet<string>();
    private HashSet<string> ParentAssetIsAdd = new HashSet<string>();
    private HashSet<string> BrotherAssetIsAdd = new HashSet<string>();
    private string filterString = string.Empty;
    //通过选择资源列表生成TreeView的根节点
    private  AssetViewItem SelectedAssetGuidToRootItem(List<string> selectedAssetGuid)
	{
		updatedAssetSet.Clear();
        ParentAssetIsAdd.Clear();
        BrotherAssetIsAdd.Clear();

        int elementCount = 0;
		var root = new AssetViewItem { id = elementCount, depth = -1, displayName = "Root", data = null };
		int depth = 0;
		foreach (var childGuid in selectedAssetGuid)
		{
			AssetViewItem rs = null;
			rs = CreateTree(childGuid, ref elementCount, depth, string.IsNullOrEmpty(filterString));
			root.AddChild(rs);
		}
		updatedAssetSet.Clear();
		return root;
	}
	//通过每个节点的数据生成子节点
	private AssetViewItem CreateTree(string guid, ref int elementCount, int _depth, bool parentInSearchField)
	{
        
        if (ParentAssetIsAdd.Contains(guid))
        {
            return null;
        }
		if (needUpdateState && !updatedAssetSet.Contains(guid))
		{
			data.UpdateAssetState(guid);
			updatedAssetSet.Add(guid);
		}
        
		++elementCount;
		var referenceData = data.assetDict[guid];
		var root = new AssetViewItem { id = elementCount, displayName = referenceData.name, data = referenceData, depth = _depth };
		var childGuids = isDepend ? referenceData.dependencies : referenceData.references;
        ParentAssetIsAdd.Add(guid);

        bool curInSearchField = parentInSearchField || root.displayName.Contains(filterString);
        foreach (var childGuid in childGuids)
		{
            
            if (BrotherAssetIsAdd.Contains(childGuid))
            {
                continue;
            }
            BrotherAssetIsAdd.Add(childGuid);

            
			AssetViewItem rs = null;
            

            rs = CreateTree(childGuid, ref elementCount, _depth + 1, curInSearchField);
			if (rs != null)
			{
                root.AddChild(rs);
			}
			
		}

        
        foreach (var childGuid in childGuids)
        {
            if (BrotherAssetIsAdd.Contains(childGuid))
            {
                BrotherAssetIsAdd.Remove(childGuid);
            }
        }
        ParentAssetIsAdd.Remove(guid);

        if (!root.hasChildren && !curInSearchField)
        {
            return null;
        }
        
        return root;
	}
}

public sealed class DragAreaGetObject
{
	public static UnityEngine.Object[] GetOjbects(string meg = null)
	{
		Event aEvent;
		aEvent = Event.current;
		GUI.contentColor = Color.white;
		if (aEvent.type == EventType.DragUpdated || aEvent.type == EventType.DragPerform)
		{
			DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
			bool needReturn = false;
			if (aEvent.type == EventType.DragPerform)
			{
				DragAndDrop.AcceptDrag();
				needReturn = true;
			}
			Event.current.Use();
			if (needReturn)
			{
				return DragAndDrop.objectReferences;
			}
		}
		return null;
	}
}



public sealed class ClickColumn : MultiColumnHeader
{
    public delegate void SortInColumn();

    public static Dictionary<int, SortInColumn> SortWithIndex = new Dictionary<int, SortInColumn>()
    {
        {0, SortByName },
        {1, SortByPath },
    };

    public ClickColumn(MultiColumnHeaderState state) : base(state)
    {
        canSort = true;

    }

    
    protected override void ColumnHeaderClicked(MultiColumnHeaderState.Column column, int columnIndex)
    {
        
        base.ColumnHeaderClicked(column, columnIndex);
        if (SortWithIndex.ContainsKey(columnIndex))
        {
            SortWithIndex[columnIndex].Invoke();
			ReferenceInfo curWindow = EditorWindow.GetWindow<ReferenceInfo>();
            curWindow.m_AssetTreeView.SortExpandItem();
        }
        



    }

    public static void SortByName()
    {
        SortHelper.SortByName();
    }

    public static void SortByPath()
    {
        SortHelper.SortByPath();
    }


}





public enum SortType
{
    None,
    AscByName,
    DescByName,
    AscByPath,
    DescByPath
}

public class SortConfig
{
    public static Dictionary<SortType, SortType> SortTypeChangeByNameHandler = new Dictionary<SortType, SortType>()
    {
        {SortType.None, SortType.AscByName },
        {SortType.AscByName, SortType.DescByName },
        {SortType.DescByName, SortType.AscByName },
    };

    public static Dictionary<SortType, SortType> SortTypeChangeByPathHandler = new Dictionary<SortType, SortType>()
    {
        {SortType.None, SortType.AscByPath },
        {SortType.AscByPath, SortType.DescByPath },
        {SortType.DescByPath, SortType.AscByPath },
    };

    public static Dictionary<SortType, short> SortTypeGroup = new Dictionary<SortType, short>()
    {
        {SortType.None, 0 },
        {SortType.AscByPath, 1 },
        {SortType.DescByPath, 1 },
        {SortType.AscByName, 2 },
        {SortType.DescByName, 2 },
    };

   
    public static short TypeByNameGroup = 2;
    public static short TypeByPathGroup = 1;
}




public class SortHelper
{
    public static HashSet<string> sortedGuid = new HashSet<string>();

    public static Dictionary<string, SortType> sortedAsset = new Dictionary<string, SortType>();

    public static SortType curSortType = SortType.None;

    public static SortType PathType = SortType.None;
    public static SortType NameType = SortType.None;

    public delegate int SortCompare(string lString, string rString);
    public static Dictionary<SortType, SortCompare> CompareFunction = new Dictionary<SortType, SortCompare>()
    {
        {SortType.AscByPath,  CompaerWithPath},
        {SortType.DescByPath,  CompaerWithPathDesc},
        {SortType.AscByName,  CompaerWithName},
        {SortType.DescByName,  CompaerWithNameDesc},
    };

    public static void Init()
    {
        sortedGuid.Clear();
        sortedAsset.Clear();
    }

    public static void ChangeSortType(short sortGroup, Dictionary<SortType, SortType> handler, ref SortType recoverType)
    {
        if (SortConfig.SortTypeGroup[curSortType] == sortGroup)
        {
            curSortType = handler[curSortType];
        }
        else
        {
            curSortType = recoverType;
            if (curSortType == SortType.None)
            {
                curSortType = handler[curSortType];
            }
        }
        recoverType = curSortType;
    }

    public static void SortByName()
    {
        ChangeSortType(SortConfig.TypeByNameGroup, SortConfig.SortTypeChangeByNameHandler, ref NameType);
    }

    public static void SortByPath()
    {
        ChangeSortType(SortConfig.TypeByPathGroup, SortConfig.SortTypeChangeByPathHandler, ref PathType);
    }

    public static void SortChild(ReferenceFinderData.AssetDescription data)
    {
        //Debug.Log(curSortType);
        if (data == null)
        {
            return;
        }
        if (sortedAsset.ContainsKey(data.path))
        {
            if (sortedAsset[data.path] == curSortType)
            {
                return;
            }
            else
            {
                SortType oldSortType = sortedAsset[data.path];
                if (SortConfig.SortTypeGroup[oldSortType] == SortConfig.SortTypeGroup[curSortType])
                {
                    FastSort(data.dependencies);
                    FastSort(data.references);
                }
                else
                {
                    NormalSort(data.dependencies);
                    NormalSort(data.references);
                }
                
                sortedAsset[data.path] = curSortType;
            }
        }
        else
        {
            NormalSort(data.dependencies);
            NormalSort(data.references);
            sortedAsset.Add(data.path, curSortType);
        }
        
    }

    public static void NormalSort(List<string> strList)
    {
        SortCompare curCompare = CompareFunction[curSortType];
        strList.Sort((l, r) => { return curCompare(l, r); });
    }

    public static void FastSort(List<string> strList)
    {
        int i = 0;
        int j = strList.Count - 1;
        while (i < j)
        {
            string tmp = strList[i];
            strList[i] = strList[j];
            strList[j] = tmp;
            i++;
            j--;
        }
    }

    public static int CompaerWithName(string lString, string rString)
    {

        var asset = ReferenceInfo.data.assetDict;

        return asset[lString].name.CompareTo(asset[rString].name);
    }

    public static int CompaerWithNameDesc(string lString, string rString)
    {

        return 0 - CompaerWithName(lString, rString);
    }

    public static int CompaerWithPath(string lString, string rString)
    {

        var asset = ReferenceInfo.data.assetDict;

        return asset[lString].path.CompareTo(asset[rString].path);
    }

    public static int CompaerWithPathDesc(string lString, string rString)
    {

        return 0 - CompaerWithPath(lString, rString);
    }
}

public class AssetSearchField
{
    private SearchField assetSearch;

    private bool startInputSearch;
    private const float SearchInputTimeInterval = 0.5f;
    private double SearchInputLastTime;

    private string searchString;
    //private string lastModifyString;

    private OnSearchValueChanged callback;

    public delegate void OnSearchValueChanged(string searchString);

    public void Init()
    {
        if (assetSearch == null)
        {
            assetSearch = new SearchField();
            startInputSearch = false;
            searchString = string.Empty;
            SearchInputLastTime = 0f;
            //lastModifyString = string.Empty;
        }
    }

    public AssetSearchField()
    {
        Init();
    }

    public void AddListenerOnValueChanged(OnSearchValueChanged function)
    {
        callback = function;
    }

    public void RemoveListener()
    {
        callback = null;
    }

    public void Draw()
    {
        EditorGUI.BeginChangeCheck();
        //var lastString = searchString;
        searchString = assetSearch.OnToolbarGUI(searchString);
        if (EditorGUI.EndChangeCheck())
        {
            CheckInputEnd();
        }
    }

    private void CheckInputEnd()
    {
        if (!startInputSearch)
        {
            startInputSearch = true;
        }
        SearchInputLastTime = EditorApplication.timeSinceStartup;
    }

    private void SearchInputEnd()
    {
        startInputSearch = false;
        OnSearchStringChanged();
    }

    private void OnSearchStringChanged()
    {
	    if(callback!=null)
			callback.Invoke(searchString);
    }

    public void Tick()
    {
        if (!startInputSearch)
        {
            return;
        }
        if (EditorApplication.timeSinceStartup - SearchInputLastTime > SearchInputTimeInterval)
        {
            SearchInputEnd();
        }
    }
}

