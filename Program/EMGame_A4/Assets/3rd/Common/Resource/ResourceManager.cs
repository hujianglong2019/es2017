//#define HOT_UPDATE

// 开启此宏定义时更新资源会从自定义目录取, 当前是与 Application.productName 变量
//, 只需要将 PlayerSettings 界面上方�? ProductName 改为自定义名称就可以使用自己目录, 
//#define USE_SELF_FTP_FOLDER


using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;



public class ResourceManager : SingletonSpawningMonoBehaviour<ResourceManager>
{
	//---SEVER SET
	public static string sServerURL
	{
		get
		{
			return GameVersions.Instance.serverUrl;
		}
	}

	public const string cFolderNameInServer = "DynamicContent_NinjaMustDie3";

	public static string FolderInServer
	{
		get
		{
#if USE_SELF_FTP_FOLDER
			return GameVersions.Instance.folderNameInServer + "/" + Application.productName;
#else
			return GameVersions.Instance.folderNameInServer;
#endif
		}
	}

	const string ManifestFile = "manifest";


	//---PATH----
	public static string LocalStreamingAssetsPath
	{
		get
		{
			string pathStr = "";

			RuntimePlatform platform = Application.platform;

			string folder = "";
			switch (platform)
			{
				case RuntimePlatform.IPhonePlayer:
					pathStr = Application.streamingAssetsPath + "/iOS";
					break;
                case RuntimePlatform.Android:
					pathStr = "jar:file://" + Application.dataPath + "!/assets" + "/Android";
					break;
				default:
					pathStr = "file://" + Application.streamingAssetsPath;
					break;
			}

			return pathStr;
		}
	}
	public static string DynamicContentLocalPath
	{
		get
		{
			return Path.Combine(Application.persistentDataPath, "DynamicContent").Replace('/'
				, Path.DirectorySeparatorChar);
		}
	}
	public static string DynamicContentWWWURL
	{
		get
		{
			RuntimePlatform platform = Application.platform;
			switch (platform)
			{
				case RuntimePlatform.Android:
					return WWWCombine(sServerURL, FolderInServer, "Android");
				case RuntimePlatform.IPhonePlayer:
					return WWWCombine(sServerURL, FolderInServer, "iOS");
				default:
#if UNITY_IPHONE
					return WWWCombine(sServerURL, FolderInServer, "iOS");
#else
					return WWWCombine(sServerURL, FolderInServer, "Android");
#endif
			}
		}
	}
	public static string WWWCombine(string _firstParam, params string[] _params)
	{
		StringBuilder sb = new StringBuilder(_firstParam);
		foreach (var param in _params)
		{
			sb.Append('/');
			sb.Append(param);
		}

		return sb.ToString();
	}


	//-----Manifeset
	public static bool IsInitialized
	{
		get;
		private set;
	}
	public static MasterManifest MasterManifest
	{
		get;
		private set;
	}
	public static string MasterManifestWWWURL
	{
		get
		{
			if (!GameConst.bNetWork)
			{
				if (Application.platform == RuntimePlatform.Android)
					return WWWCombine(LocalStreamingAssetsPath, ManifestFile);
				else
					return "file://" + WWWCombine(LocalStreamingAssetsPath, ManifestFile);
			}

			return WWWCombine(DynamicContentWWWURL, ManifestFile);
		}
	}
	public static bool AreAssetsOutOfDate
	{
		get
		{
			return assetsToUpdate != null && assetsToUpdate.Count > 0;
		}
	}
	private static List<ResourceAssetBase> assetsToUpdate;
	private static Action onInitComplete;
	public static long AssetUpdateTotalSize
	{
		get;
		private set;
	}

	private Func<Action, IEnumerator> Initor;

    //ab 内资源加载完�?
    public static bool IsAssetLoaded
    {
        get;
        private set;
    }

	public enum eContentMode
	{
		Unknown,
		Local,
		Dynamic
	}
	public static eContentMode contentMode = eContentMode.Dynamic;

	//-----Update Resource State--
	public enum eUpdateState
	{
        None,
		CheckUpdate,
		Updating,
		Updated,
		NeedForceUpdateClient,
		DuringMaintaining,
		DownloadError,
	}
	public static eUpdateState UpdateState
	{
		get;
		set;
	}

	//-----Load Resource State--
	public enum eAssetLoadState
	{
		None,
		Loading,
		Loaded,
	};

    public static eAssetLoadState AssetLoadState
	{
		get;
		set;
	}

	public static string downloadResourceErrorReason
	{
		get;
		private set;
	}


	private static Dictionary<string, string> FileNameToPath = new Dictionary<string, string>();


	#region download ab
	protected override void Awake()
	{
		base.Awake();
#if  HOT_UPDATE
		Initor = Init;
#else
		Initor = Init_Editor;
#endif
	}

	void Start()
	{
        InitSpriteCache();
    }

    public void Setup()
    {
        StartCoroutine(Initor(OnInitComplete));
    }

    public void ReSetup()
    {
        DeleteAllAssetBundleFiles();
        StopAllCoroutines();
        StartCoroutine(Initor(OnInitComplete));
    }

	void OnInitComplete()
	{
		StartCoroutine(UpdateAssets());
	}


	/// <summary>
	/// 下载完配置文件之后需要处理顺�?
	/// 1. 判断版本�?, 使客户端升级
	/// 2. 判断服务器是否处于维�?
	/// 3. 判断版本�?, 去审核服
	/// 4. 下载要更新的资源
	/// 5. 进入游戏
	/// </summary>
	/// <param name="onComplete"></param>
	/// <returns></returns>
	IEnumerator Init(Action onComplete)
	{
		if (contentMode == eContentMode.Local)
		{
			IsInitialized = true;
		}
		else
		{
			IsInitialized = false;
		}

        IsAssetLoaded = false;
        AssetLoadState = eAssetLoadState.None;

		if (IsInitialized)
		{
			if (onComplete != null)
			{
				onComplete();
			}
			yield break;
		}

        UpdateState = eUpdateState.CheckUpdate;

		MasterManifest = new MasterManifest();

		//down load the manifest file
		WWW download = new WWW(MasterManifestWWWURL);
		yield return download;

		if (download.error != null)
		{
			// 下载资源失败处理
            DebugManager.DebugError(download.error);
			download.Dispose();

            DebugManager.DebugError("下载配置文件失败");
			downloadResourceErrorReason = "下载配置文件失败,需要重新下�?.";
			UpdateState = eUpdateState.DownloadError;
			yield break;
		}

		if (!Directory.Exists(DynamicContentLocalPath))
			RecursivelyCreateDirectory(DynamicContentLocalPath);

		if (!SaveToFile(MasterManifest.PersistentDataPath, download.bytes))
		{
			download.Dispose();
			download = null;
			yield break;
		}

		download.Dispose();
		download = null;

		string manifastPath = MasterManifest.PersistentDataPath;
		ProcessManifest(manifastPath);
		if (null == MasterManifest)
		{
			// manifest 文件解析失败处理
            DebugManager.DebugError("manifest 文件解析失败");
            downloadResourceErrorReason = "配置文件解析失败,需要重新下�?.";
			UpdateState = eUpdateState.DownloadError;
			yield break;
		}

		if (GameVersions.Instance.needForceUpdateClient(MasterManifest.majorVersion
			, MasterManifest.minorVersion))
		{
			// 弹出窗口显示客户端版本过低需要更�? apk/ipa
            DebugManager.Debug("客户端版本过�?, 请升级客户端版本");
			UpdateState = eUpdateState.NeedForceUpdateClient;
			yield break;
		}

		if (MasterManifest.needPostAnnouncement)
		{
			// 弹出系统维护�?
            DebugManager.Debug("游戏维护�?...");
			UpdateState = eUpdateState.DuringMaintaining;
			yield break;
		}

		if (GameVersions.Instance.needConnect2CheckServer(MasterManifest.majorVersion
			, MasterManifest.minorVersion) 
			&& !GameVersions.Instance.isAlreadyConnect2CheckServer())
		{
			// 自动切换到审核服, 用户 apple/android 审核
            DebugManager.Debug("客户端版本过�?, 连接到审核服");
			GameVersions.Instance.serverType = ServerType.Check;
			Start();
			yield break;
		}

        // debug 时候把这个注掉，因为平时会忘了修改版本号，导致没去更新数据�?
        //if (MasterManifest.fixVersion > 0 || MasterManifest.updateVersion > 0)
		    BuildAssetUpdateList();

		IsInitialized = true;
		onInitComplete = onComplete;
		if (onInitComplete != null)
		{
			onInitComplete();
		}
	}

	IEnumerator Init_Editor(Action onComplete)
	{
		if (onComplete != null)
		{
			onComplete();
		}
		yield break;
	}

	void ProcessManifest(string path)
	{
		MasterManifest = MasterManifest.Deserialize(path);
	}

	//get the assets needed update..
	void BuildAssetUpdateList()
	{
		assetsToUpdate = new List<ResourceAssetBase>();
		AssetUpdateTotalSize = 0L;
		if (contentMode != eContentMode.Dynamic)
		{
			return;
		}
		foreach (ResourceAssetBase current in MasterManifest.AllMissingMandatoryAssets)
		{
			if (!assetsToUpdate.Contains(current))
			{
				assetsToUpdate.Add(current);
				AssetUpdateTotalSize += current.DownloadSize;
			}
		}
	}

	//update the assets from local or www.
	IEnumerator UpdateAssets()
	{
		if (!IsInitialized || !AreAssetsOutOfDate)
		{
			UpdateState = eUpdateState.Updated;
			yield break;
		}

		UpdateState = eUpdateState.Updating;

		int count = assetsToUpdate.Count;
		List<ResourceAssetBase> list = new List<ResourceAssetBase>();
		for (int i = 0; i < count; i++)
		{
			list.Add(assetsToUpdate[i]);
		}

		for (int j = 0; j < count; j++)
		{
			ResourceAssetBase asset = list[j];
			asset.DownloadWWW = null;
			//down form the streaingassst local path, or the www path..
			asset.DownloadWWW = new WWW(asset.WWWUrl);
			yield return asset.DownloadWWW;

			if (asset.DownloadWWW.error != null)
			{
                DebugManager.DebugError(asset.DownloadWWW.error);
				asset.DownloadWWW.Dispose();

                DebugManager.DebugError(string.Format("资源包（{0}�? 下载失败", asset.Name));
                downloadResourceErrorReason = "资源包下载异�?,需要重新下�?.";
				UpdateState = eUpdateState.DownloadError;
				yield break;
			}

			string dirPath = Path.Combine(DynamicContentLocalPath, asset.ContentType.ToString()).Replace('/', Path.DirectorySeparatorChar);
			if (!Directory.Exists(dirPath))
			{
				RecursivelyCreateDirectory(dirPath);
			}

			if (!SaveToFile(asset.PersistentDataPath, asset.DownloadWWW.bytes))
			{
				asset.DownloadWWW.Dispose();
				asset.DownloadWWW = null;

                DebugManager.DebugError(string.Format("资源包（{0}�? 写入失败", asset.Name));
                downloadResourceErrorReason = "资源包保存失�?,需要重新下�?.";
				UpdateState = eUpdateState.DownloadError;
				yield break;
			}


			asset.DownloadWWW.Dispose();
			asset.DownloadWWW = null;

			//assetsToUpdate.RemoveAll ((ResourceAssetBase checkAsset) => checkAsset == assetName);
            DebugManager.Debug(asset.Name + " is downloaded.");
			//UnityEngine.Debug.Log(asset.FullName + " is downloaded.");
            DebugManager.Debug("asset url: " + asset.WWWUrl);

			// 删除旧资�?
			DirectoryInfo di = new DirectoryInfo(dirPath);
			FileInfo[] fis = di.GetFiles();
			//Debug.Log(Time.realtimeSinceStartup);
			foreach(var file in fis)
			{
				if (file.NameWithoutExtension() == asset.Name && file.Name != asset.FullName)
					file.Delete();
			}
			//Debug.Log(Time.realtimeSinceStartup);
		}

		UpdateState = eUpdateState.Updated;
	}

	bool SaveToFile(string fileName, byte[] byteArray)
	{
		try
		{
			FileStream fileStream = new FileStream(fileName, FileMode.Create, FileAccess.Write);
			fileStream.Write(byteArray, 0, byteArray.Length);
			fileStream.Close();
			return true;
		}
		catch (Exception e)
		{
            DebugManager.DebugError(e.ToString());
		}

		return false;
	}


	public class UpdateReourcesProgressData
	{
		public long ResourceDataDowned;
		public long ResourceDataNeedDown;
		public string ResourceDowning_Name;

		public int ResourceDownedCount;
		public int ResourceNeedDownCount;
	};

	public static bool GetUpdateProgress(UpdateReourcesProgressData _progressData)
	{

		if (!IsInitialized || !AreAssetsOutOfDate)
		{
			return false;
		}

		int count = assetsToUpdate.Count;

		if (count <= 0)
		{
			return false;
		}

		_progressData.ResourceDataDowned = 0;
		_progressData.ResourceDataNeedDown = 0;
		_progressData.ResourceDowning_Name = string.Empty;
		_progressData.ResourceDownedCount = 0;
		_progressData.ResourceNeedDownCount = count;

		for (int j = 0; j < count; j++)
		{
			ResourceAssetBase asset = assetsToUpdate[j];
			if (asset.IsDownloaded)
			{
				_progressData.ResourceDataDowned += asset.DownloadSize;
				_progressData.ResourceDownedCount++;
			}
			else if (asset.DownloadWWW != null)
			{
				_progressData.ResourceDowning_Name = asset.FullName;
				_progressData.ResourceDataDowned += (long)(asset.DownloadWWW.progress * asset.DownloadSize);
			}

			_progressData.ResourceDataNeedDown += asset.DownloadSize;
		}

		return true;
	}

    public static int GetLoadProgress()
    {
        if (ResourceManager.MasterManifest == null)
            return 0;

        List<ResourceAssetBase> assetBundleList = ResourceManager.MasterManifest.GetAssetList(eContentType.AssetBundles);

        float allSize = 0;
        float loadSize = 0;
        for(int i=0;i<assetBundleList.Count;i++)
        {
            allSize += assetBundleList[i].DownloadSize;

            if (assetBundleList[i].LoadedObject!=null)
                loadSize += assetBundleList[i].DownloadSize;
        }

        return (int)(100 * loadSize / allSize);
    }

	//static method create the Directory
	public static void RecursivelyCreateDirectory(string fullDirectoryPath)
	{
		string text = string.Empty;
		string text2 = fullDirectoryPath;
		List<string> list = new List<string>();
		while (!Directory.Exists(text2))
		{
			if (text2.LastIndexOf(Path.DirectorySeparatorChar) == text2.Length - 1)
			{
				text2 = text2.Substring(0, text2.Length - 1);
			}
			int num = text2.LastIndexOf(Path.DirectorySeparatorChar);
			text = text2.Substring(num + 1, text2.Length - (num + 1));
			list.Add(text);
			text2 = text2.Substring(0, num);
		}
		while (list.Count > 0)
		{
			int num = list.Count - 1;
			text = list[num];
			list.RemoveAt(num);
			text2 = text2 + Path.DirectorySeparatorChar + text;
			Directory.CreateDirectory(text2);
		}
	}

    public static void DeleteAllAssetBundleFiles()
    {
        if (Directory.Exists(DynamicContentLocalPath))
            Directory.Delete(DynamicContentLocalPath,true);
    }


	#region load ab and cache

	public void LoadAllAssetBundles(eContentType _type, Action _callback = null)
	{
#if HOT_UPDATE
        StartCoroutine(LoadAllAssetBundles_Coroutine(_type, _callback));
#else
		LoadAssetBundles_Editor(_callback);
#endif

	}

	public void LoadAllAssetBundles_Lua(eContentType _type, Action _callback = null)
	{
#if HOT_UPDATE
        StartCoroutine(LoadAllAssetBundles_Lua_Coroutine(_type, _callback));
#else
        LoadAssetBundles_Editor(null);
		LoadAssetBundles_Editor_Lua(_callback);
#endif

	}



	private AssetBundleManifest unity5_mainfest = null;

	IEnumerator LoadAllAssetBundles_Coroutine(eContentType _type, Action _callback = null, bool _needUnload = true)
	{

        AssetLoadState = eAssetLoadState.Loading;

        //先载入ab 依赖关系�? AssetBundleManifest
		List<ResourceAssetBase> assetBundleList = ResourceManager.MasterManifest.GetAssetList(_type);
		ResourceAssetBase mainfest = ResourceManager.MasterManifest.GetABManifest();
		if (mainfest != null)
			assetBundleList.Insert(0, ResourceManager.MasterManifest.GetABManifest());

        if (null == assetBundleList || IsAssetLoaded)
		{
			if (_callback != null)
				_callback();
            AssetLoadState = eAssetLoadState.Loaded;
			yield break;
		}

		//www load ab mainfest
		ResourceAssetBase abmainfest = assetBundleList[0];
		unity5_mainfest = null;

		if (ResourceManager.MasterManifest.IsManifest(abmainfest))
		{
			yield return StartCoroutine(LoadAssetBundle_Coroutine(abmainfest));
			unity5_mainfest = (AssetBundleManifest)(abmainfest.LoadedObject as AssetBundle).LoadAsset("AssetBundleManifest");
			abmainfest.Unload();
		}

		if (unity5_mainfest == null)
		{
            DebugManager.DebugError("can't load unity5_mainfest File: AssetBundleManifest ");
			yield break;
		}

		//www load ab
		List<ResourceAssetBase> assetBundleListClone = new List<ResourceAssetBase>();
		for (int i = 1; i < assetBundleList.Count; i++)
		{
			if (ResourceManager.MasterManifest.IsManifest(assetBundleList[i]))
				continue;

			assetBundleListClone.Add(assetBundleList[i]);
		}

		int abIndex = 0;
		while (assetBundleListClone.Count > 0)
		{
            if (abIndex >= assetBundleListClone.Count)
                abIndex = 0;

			ResourceAssetBase _rab = assetBundleListClone[abIndex];

			bool isTop = true;

			for (int j = 0; j < assetBundleListClone.Count; j++)
			{
				ResourceAssetBase _rabDependencies = assetBundleListClone[j];
                string[] dependecies = unity5_mainfest.GetAllDependencies(_rabDependencies.FullName);
				List<string> dependeciesList = new List<string>(dependecies);
                if (dependeciesList.Contains(_rab.FullName))
					isTop = false;
			}


            if (isTop && _rab.LoadedObject==null)
			{
				yield return StartCoroutine(LoadAssetBundle_Coroutine(_rab));
				assetBundleListClone.Remove(_rab);
				_rab.CacheAssetObjects();
				_rab.Unload();
			}
            else if (isTop && _rab.LoadedObject != null)
            {
                assetBundleListClone.Remove(_rab);
                _rab.CacheAssetObjects();
                _rab.Unload();
            }
			else
			{
                abIndex=(abIndex+1) % assetBundleListClone.Count;
			}

		}

		if (_callback != null)
        {
            _callback();
        }

        IsAssetLoaded = true;

        LoadLocalResource();

        AssetLoadState = eAssetLoadState.Loaded;
		
        
	}

    static void LoadLocalResource()
    {

#if UNITY_EDITOR

        //string resourcePath = Application.dataPath + "/Resources/AssetBundles";

        //FileNameToPath = GetAllFiles(resourcePath);

        string resourcePath_Local = Application.dataPath + "/Resources/AssetBundles_Local";

        Dictionary<string, string> items = GetAllFiles(resourcePath_Local);

        foreach (KeyValuePair<string, string> itemfile in items)
        {
            if (FileNameToPath.ContainsKey(itemfile.Key))
            {
                DebugManager.DebugError("资源重名�?" + itemfile.Key + itemfile.Value);
                DebugManager.DebugError("资源重名 冲突源：" + FileNameToPath[itemfile.Key]);
            }
            FileNameToPath.Add(itemfile.Key, itemfile.Value);
        }

        string resourceManifestPath = Application.dataPath + "/Resources/ResourceManifest.bytes";
        using (BinaryWriter bw = new BinaryWriter(new FileStream(resourceManifestPath, FileMode.Create, FileAccess.Write)))
        {
            bw.Write(FileNameToPath.Count);

            foreach (KeyValuePair<string, string> itemfile in FileNameToPath)
            {
                bw.Write(itemfile.Key);
                bw.Write(itemfile.Value);
            }
        }
#endif
        FileNameToPath.Clear();
        TextAsset text = Resources.Load("ResourceManifest") as TextAsset;

        Stream stream = new MemoryStream(text.bytes);
        using (BinaryReader bw = new BinaryReader(stream))
        {

            int count = bw.ReadInt32();
            while (count > 0)
            {
                count--;
                string name = bw.ReadString();
                string path = bw.ReadString();
                if (FileNameToPath.ContainsKey(name))
                {
                    DebugManager.DebugError("资源重名�?" + name + path);
                }
                FileNameToPath.Add(name, path);
            }
        }
    }

	IEnumerator LoadAllAssetBundles_Lua_Coroutine(eContentType _type, Action _callback = null)
	{
		ResourceAssetBase luaAb = ResourceManager.MasterManifest.GetABLua();
        if (luaAb != null && luaAb.LoadedObject == null)
		{
			yield return StartCoroutine(LoadAssetBundle_Coroutine(luaAb));
			luaAb.CacheAssetObjects();
			luaAb.Unload();
		}

		if (_callback != null)
			_callback();

		yield return null;
	}


	IEnumerator LoadAssetBundle_Coroutine(ResourceAssetBase loadAssetBundle)
	{
        if (loadAssetBundle == null)
        {
            DebugManager.DebugError("LoadAssetBundle_Coroutine loadAssetBundle is null.");
            yield return null;
        }


        if (loadAssetBundle.IsLoaded || loadAssetBundle._assetLoaded)
        {
            DebugManager.DebugWarning("LoadAssetBundle_Coroutine loadAssetBundle has loaded.");
            yield return null;
        }
            

		//dependencies assetbundle
		if (unity5_mainfest != null)
		{
			string[] dependecies = unity5_mainfest.GetAllDependencies(loadAssetBundle.FullName);
			for (int i = 0; i < dependecies.Length; i++)
			{
				Dictionary<string, ResourceAssetBase> assetsDic = ResourceManager.MasterManifest.GetAssetByNameList(loadAssetBundle.ContentType);

				if (assetsDic != null)
				{
					ResourceAssetBase rabDependencies = assetsDic[dependecies[i]];
                    if (!rabDependencies.IsLoaded && !rabDependencies._assetLoaded)
					    yield return StartCoroutine(LoadAssetBundle_Coroutine(rabDependencies));
				}

			}
		}

		//load assetbundle
        string path = GetResourceAssetPath(loadAssetBundle);

		WWW w = new WWW(path);

		yield return w;

		if (null != w.error)
		{
            DebugManager.DebugError("can't load File: " + loadAssetBundle.FullName);
			yield break;
		}
		else
		{
			loadAssetBundle.LoadedObject = w.assetBundle;
		}

		w.Dispose();

		yield return null;

	}


    string GetResourceAssetPath(ResourceAssetBase ab)
	{
		StringBuilder sb = new StringBuilder("file://");

		if (ab.LocalStreamingAsset)
		{
			if (Application.platform == RuntimePlatform.Android)
				sb = new StringBuilder();
			sb.Append(ab.StreamingAssetsPath);
		}
		else
			sb.Append(ab.PersistentDataPath);


#if UNITY_EDITOR
        DebugManager.Debug("www load url: " + sb.ToString());
#endif

		return sb.ToString();
	}


#if !HOT_UPDATE
	public void LoadAssetBundles_Editor(Action _callback = null)
	{

        AssetLoadState = eAssetLoadState.Loading;

#if UNITY_EDITOR

        if (!IsAssetLoaded)
        {
            string resourcePath = Application.dataPath + "/Resources/AssetBundles";

            FileNameToPath = GetAllFiles(resourcePath);

            string resourcePath_Local = Application.dataPath + "/Resources/AssetBundles_Local";

            Dictionary<string, string> items = GetAllFiles(resourcePath_Local);

            foreach (KeyValuePair<string, string> itemfile in items)
            {
                if(FileNameToPath.ContainsKey(itemfile.Key))
                {
                    Debug.LogError("文件重复�?" + itemfile.Key);
                    continue;
                }
                FileNameToPath.Add(itemfile.Key, itemfile.Value);
            }

            AssetLoadState = eAssetLoadState.Loaded;

            string resourceManifestPath = Application.dataPath + "/Resources/ResourceManifest.bytes";
            using (BinaryWriter bw = new BinaryWriter(new FileStream(resourceManifestPath, FileMode.Create, FileAccess.Write)))
            {
                bw.Write(FileNameToPath.Count);

                foreach (KeyValuePair<string, string> itemfile in FileNameToPath)
                {
                    bw.Write(itemfile.Key);
                    bw.Write(itemfile.Value);
                }
            }
       
        }

        IsAssetLoaded = true;
        AssetLoadState = eAssetLoadState.Loaded;
	

#else 
        if (!IsAssetLoaded)
        {
            TextAsset text = Resources.Load("ResourceManifest") as TextAsset;

            Stream stream = new MemoryStream(text.bytes);
            using (BinaryReader bw = new BinaryReader(stream))
            {
           
                int count =  bw.ReadInt32();
                while(count>0)
                {
                    count--;
                    string name = bw.ReadString();
                    string path = bw.ReadString();
                    FileNameToPath.Add(name, path);
                }
            }
        }

        IsAssetLoaded = true;
        AssetLoadState = eAssetLoadState.Loaded;
   

#endif

        if (_callback != null)
			_callback();
	}

	public void LoadAssetBundles_Editor_Lua(Action _callback = null)
	{
        AssetLoadState = eAssetLoadState.Loading;

#if UNITY_EDITOR

        if (!IsAssetLoaded)
        {
            string resourcePath = Application.dataPath + "/Resources/AssetBundles";

            FileNameToPath = GetAllFiles_Lua(resourcePath);

            AssetLoadState = eAssetLoadState.Loaded;

            string resourceManifestPath = Application.dataPath + "/Resources/ResourceManifest.bytes";
            using (BinaryWriter bw = new BinaryWriter(new FileStream(resourceManifestPath, FileMode.Create, FileAccess.Write)))
            {
                bw.Write(FileNameToPath.Count);

                foreach (KeyValuePair<string, string> itemfile in FileNameToPath)
                {
                    bw.Write(itemfile.Key);
                    bw.Write(itemfile.Value);
                }
            }

        }

        IsAssetLoaded = true;
        AssetLoadState = eAssetLoadState.Loaded;


#else 
        if (!IsAssetLoaded)
        {
            TextAsset text = Resources.Load("ResourceManifest") as TextAsset;

            Stream stream = new MemoryStream(text.bytes);
            using (BinaryReader bw = new BinaryReader(stream))
            {
           
                int count =  bw.ReadInt32();
                while(count>0)
                {
                    count--;
                    string name = bw.ReadString();
                    string path = bw.ReadString();
                    FileNameToPath.Add(name, path);
                }
            }
        }

        IsAssetLoaded = true;
        AssetLoadState = eAssetLoadState.Loaded;
   

#endif

		if (_callback != null)
			_callback();
	}
#endif

    #endregion


    #region find asset

    public static void CopyFile(string sourceFile,string destFile)
    {
        string fileName = "file://" + sourceFile;

        WWW www = new WWW(fileName);
        while (!www.isDone)
        {

        }

        if(www.error == null)
        {
            File.WriteAllBytes(destFile, www.bytes);
            www.Dispose();
            www = null;
        }
       
    }

    static Dictionary<string, Sprite> _customPlayerSpriteCache;
    public static Sprite GetCustomPlayerIcon(string name)
    {
        if (null == _customPlayerSpriteCache)
            _customPlayerSpriteCache = new Dictionary<string, Sprite>();

        Sprite sp;
        if (_customPlayerSpriteCache.TryGetValue(name, out sp))
        {
            return sp;
        }

        string dataPath = Application.streamingAssetsPath + "/CustomPlayerIcon";

        //if (!Directory.Exists(dataPath))
        //RecursivelyCreateDirectory(dataPath);

        string path = Path.Combine(dataPath, name).Replace('/'
               , Path.DirectorySeparatorChar);
        string fileName = "file://" + path;

        WWW www = new WWW(fileName);
        while (!www.isDone)
        {

        }

        if (www.error != null)
            return null;

        if (null != www.texture)
        {
            sp = Sprite.Create(www.texture, new Rect(0, 0, www.texture.width-1, www.texture.height-1), Vector2.zero);
            _customPlayerSpriteCache.Add(name, sp);
            return sp;
        }

        return null;
    }

    static Dictionary<string, Sprite> _persistentSpriteCache;
    public static Sprite GetPersistentDataTexture(string dir,string name)
    {
        if (null == _persistentSpriteCache)
            _persistentSpriteCache = new Dictionary<string, Sprite>();

        Sprite sp;
        if(_persistentSpriteCache.TryGetValue(dir+name, out sp))
        {
            return sp;
        }

        string dataPath = Application.persistentDataPath + "/GameSaveData/" + dir;

        //if (!Directory.Exists(dataPath))
            //RecursivelyCreateDirectory(dataPath);

        string path = Path.Combine(dataPath, name).Replace('/'
               , Path.DirectorySeparatorChar);
        string fileName = "file://" + path;

        WWW www = new WWW(fileName);
        while (!www.isDone)
        {

        }

        if (www.error != null)
            return null;

        if(null != www.texture)
        {
            sp = Sprite.Create(www.texture, new Rect(0, 0, www.texture.width-1, www.texture.height-1), Vector2.zero);
            _persistentSpriteCache.Add(dir + name, sp);
            return sp;
        }

        return null;
    }

    static Dictionary<string, Sprite> _herosHeadSpriteCache;
    public static Sprite GetherosHeadDataTexture(string dir, string name,Vector2 pivot)
    {
        Sprite sp;
        if (null == _herosHeadSpriteCache)
            _herosHeadSpriteCache = new Dictionary<string, Sprite>();

        if (_herosHeadSpriteCache.TryGetValue(dir + name, out sp))
        {
            return sp;
        }

        if (name.Contains(".png"))
        {
            if (SteamManager.Initialized)
            {
                Texture texture = null;
                SteamManager.Instance.ModManager.ModLoader.GetTexture(ModImageFileInfo.ImageType.ChampionLogos, name.Replace(".png", ""), "", out texture);
                if (texture != null)
                {
                    Texture2D texture2d = texture as Texture2D;
                    sp = Sprite.Create(texture2d, new Rect(0f, 0f, (float)texture2d.width-1, (float)texture2d.height - 1), pivot);
                    if(null != sp)
                    {
                        if(!_herosHeadSpriteCache.ContainsKey(dir + name))
                            _herosHeadSpriteCache.Add(dir + name, sp);
                        return sp;
                    }
                }
            }
            else if (WeGameManager.Initialized)
            {
                Texture texture = null;
                WeGameManager.Instance.ModManager.ModLoader.GetTexture(ModImageFileInfo.ImageType.ChampionLogos, name.Replace(".png", ""), "", out texture);
                if (texture != null)
                {
                    Texture2D texture2d = texture as Texture2D;
                    sp = Sprite.Create(texture2d, new Rect(0f, 0f, (float)texture2d.width - 1, (float)texture2d.height - 1), pivot);
                    if (null != sp)
                    {
                        if (!_herosHeadSpriteCache.ContainsKey(dir + name))
                            _herosHeadSpriteCache.Add(dir + name, sp);
                        return sp;
                    }
                }
            }
        }

        string dataPath = Application.streamingAssetsPath + "/" + dir;

        //if (!Directory.Exists(dataPath))
        //RecursivelyCreateDirectory(dataPath);

        string path = Path.Combine(dataPath, name).Replace('/'
               , Path.DirectorySeparatorChar);
        string fileName = "file://" + path;

        WWW www = new WWW(fileName);
        while (!www.isDone)
        {

        }

        if (www.error != null)
            return null;

        if (null != www.texture)
        {
            sp = Sprite.Create(www.texture, new Rect(0, 0, www.texture.width - 1, www.texture.height - 1), new Vector2(0.5f,0.5f));
            _herosHeadSpriteCache.Add(dir + name, sp);
            return sp;
        }

        return null;
    }

    static Dictionary<string, Sprite> _competitionSpriteCache;
    public static Sprite GetCompetitionIcon(string icon)
    {
        Sprite sp = null;

        if (icon.Contains(".png"))
        {
            if (null == _competitionSpriteCache)
                _competitionSpriteCache = new Dictionary<string, Sprite>();

            if (_competitionSpriteCache.TryGetValue(icon, out sp))
            {
                return sp;
            }

            if (SteamManager.Initialized)
            {
                Texture texture = null;
                SteamManager.Instance.ModManager.ModLoader.GetTexture(ModImageFileInfo.ImageType.LeagueLogos, icon.Replace(".png", ""), "", out texture);

                if (texture != null)
                {
                    Texture2D texture2d = texture as Texture2D;
                    sp = Sprite.Create(texture2d, new Rect(0f, 0f, (float)texture2d.width - 1, (float)texture2d.height - 1), Vector2.zero);
                    _competitionSpriteCache[icon] = sp;
                }
            }
            else if (WeGameManager.Initialized)
            {
                Texture texture = null;
                WeGameManager.Instance.ModManager.ModLoader.GetTexture(ModImageFileInfo.ImageType.LeagueLogos, icon.Replace(".png", ""), "", out texture);

                if (texture != null)
                {
                    Texture2D texture2d = texture as Texture2D;
                    sp = Sprite.Create(texture2d, new Rect(0f, 0f, (float)texture2d.width - 1, (float)texture2d.height - 1), Vector2.zero);
                    _competitionSpriteCache[icon] = sp;
                }
            }
        }

        if (sp == null )
            sp = ResourceManager.FindSprite("UI/UICompetitionLogo/leaguelogo", icon);

        return sp;
    }

    static Dictionary<string, Sprite> _clubSpriteCache;
    public static Sprite GetClubLogo(string name)
    {
        Sprite sp = null;

        if (name.Contains(".png"))
        {
            if (null == _clubSpriteCache)
                _clubSpriteCache = new Dictionary<string, Sprite>();

            if (_clubSpriteCache.TryGetValue(name, out sp))
            {
                return sp;
            }

            if (SteamManager.Initialized)
            {
                Texture texture = null;
                SteamManager.Instance.ModManager.ModLoader.GetTexture(ModImageFileInfo.ImageType.TeamLogos, name.Replace(".png", ""), "", out texture);
                if (texture != null)
                {
                    Texture2D texture2d = texture as Texture2D;
                    sp = Sprite.Create(texture2d, new Rect(0f, 0f, (float)texture2d.width - 1, (float)texture2d.height - 1), Vector2.zero);
                    _clubSpriteCache[name] = sp;
                }
            }
            else if (WeGameManager.Initialized)
            {
                Texture texture = null;
                WeGameManager.Instance.ModManager.ModLoader.GetTexture(ModImageFileInfo.ImageType.TeamLogos, name.Replace(".png", ""), "", out texture);
                if (texture != null)
                {
                    Texture2D texture2d = texture as Texture2D;
                    sp = Sprite.Create(texture2d, new Rect(0f, 0f, (float)texture2d.width - 1, (float)texture2d.height - 1), Vector2.zero);
                    _clubSpriteCache[name] = sp;
                }
            }
        }

        if (sp == null)
            sp = ResourceManager.GetPersistentDataTexture("ClubData", name);

        return sp;
    }

    static Dictionary<string, Sprite> _playerSpriteCache;
    public static Sprite GetPlayerLogo(string tpye,string icon)
    {
        Sprite sp = null;

        if (icon.Contains(".png"))
        {
            if (null == _playerSpriteCache)
                _playerSpriteCache = new Dictionary<string, Sprite>();

            if (_playerSpriteCache.TryGetValue(icon, out sp))
            {
                return sp;
            }

            if (SteamManager.Initialized)
            {
                Texture texture = null;
                SteamManager.Instance.ModManager.ModLoader.GetTexture(ModImageFileInfo.ImageType.MemberLogos, icon.Replace(".png", ""), "", out texture);

                if (texture != null)
                {
                    Texture2D texture2d = texture as Texture2D;
                    sp = Sprite.Create(texture2d, new Rect(0f, 0f, (float)texture2d.width - 1, (float)texture2d.height - 1), Vector2.zero);
                    _playerSpriteCache[icon] = sp;
                }
            }
            else if (WeGameManager.Initialized)
            {
                Texture texture = null;
                WeGameManager.Instance.ModManager.ModLoader.GetTexture(ModImageFileInfo.ImageType.MemberLogos, icon.Replace(".png", ""), "", out texture);

                if (texture != null)
                {
                    Texture2D texture2d = texture as Texture2D;
                    sp = Sprite.Create(texture2d, new Rect(0f, 0f, (float)texture2d.width - 1, (float)texture2d.height - 1), Vector2.zero);
                    _playerSpriteCache[icon] = sp;
                }
            }
        }
        if (sp == null)
            sp = ResourceManager.GetPersistentDataTexture(tpye, icon);

        return sp;
    }

    public static ResourceAssetBase FindAsset(string assetName, eContentType contentType)
	{
		Dictionary<string, ResourceAssetBase> assetByNameList = ResourceManager.MasterManifest.GetAssetByNameList(contentType);
		if (assetByNameList != null && assetByNameList.ContainsKey(assetName))
		{
			//assetByNameList[assetName].Load(null);
			return assetByNameList[assetName];
		}
		return null;
	}

	/// <summary>
	/// AssetBundle 中的资源都是会变成小�?, 但是 Multiple-Sprite 模式下的 Sprite 的名称还是原先的, 所以这里查找资源使用忽略大小写的方式进�?
	/// </summary>
	public static T FindObject<T>(eContentType contentType, string _assetName) where T : UnityEngine.Object
	{

#if HOT_UPDATE

        if(contentType == eContentType.AssetBundles)
        {
            List<ResourceAssetBase> assetBundles = ResourceManager.MasterManifest.GetAssetList(contentType);
            for (int i = 0; i < assetBundles.Count; i++)
            {
                ResourceAssetBundle ab = assetBundles[i] as ResourceAssetBundle;
                if (typeof(T) == typeof(TextAsset))
                {
                    if (ab._assetObjects_text.ContainsKey(_assetName))
                        return ab._assetObjects_text[_assetName] as T;
                }
                else if (typeof(T) == typeof(Sprite))
                {
                    if (ab._assetObjects_sprite.ContainsKey(_assetName))
                        return ab._assetObjects_sprite[_assetName] as T;
                }
                else if (typeof(T) == typeof(Texture2D))
                {
                    if (ab._assetObjects_texture.ContainsKey(_assetName))
                        return ab._assetObjects_texture[_assetName] as T;
                }
                else
                {
                    if (ab._assetObjects.ContainsKey(_assetName))
                        return ab._assetObjects[_assetName] as T;
                }
            }
        }
        else if (contentType == eContentType.BinaryDatas)
        {
            List<ResourceAssetBase> binaryDatas = ResourceManager.MasterManifest.GetAssetList(contentType);
            for (int i = 0; i < binaryDatas.Count; i++)
             {
                 if (binaryDatas[i].Name == _assetName)
                     return binaryDatas[i] as T;
             }
        }

#endif
		if (typeof(T) == typeof(TextAsset))
		{
			string fileName = _assetName.Substring(0, _assetName.LastIndexOf('.'));
			if (FileNameToPath.ContainsKey(fileName))
			{
				//UnityEngine.Debug.Log("filename: " + fileName + ", path: " + FileNameToPath[fileName]);
				UnityEngine.Object obj = Resources.Load(FileNameToPath[fileName]);
				return obj as T;
			}
		}
		else if (typeof(T) == typeof(Sprite))
		{
			string fileName = _assetName;
			if (FileNameToPath.ContainsKey(fileName))
			{
				UnityEngine.Object[] obj = Resources.LoadAll(FileNameToPath[fileName]);

				for (int i = 0; i < obj.Length; i++)
				{
                    if (obj[i].name == fileName && obj[i] is T)
						return obj[i] as T;
				}

			}
		}
		else if (typeof(T) == typeof(Texture2D))
		{
			string fileName = _assetName.Substring(0, _assetName.LastIndexOf('.'));
			if (FileNameToPath.ContainsKey(fileName))
			{
				UnityEngine.Object obj = Resources.Load(FileNameToPath[fileName]);
				return obj as T;
			}
		}
        else if (typeof(T) == typeof(Material))
        {
            string fileName = _assetName.Substring(0, _assetName.LastIndexOf('.'));
            if (FileNameToPath.ContainsKey(fileName))
            {
                UnityEngine.Object obj = Resources.Load(FileNameToPath[fileName]);
                return obj as T;
            }
        }
		else
		{
			string fileName = _assetName;
			if (FileNameToPath.ContainsKey(fileName))
			{
				UnityEngine.Object obj = Resources.Load<T>(FileNameToPath[fileName]);
				return obj as T;
			}
		}

		return null;
	}



    public static T FindResourceAsset<T>(eContentType contentType, string _assetName) where T : ResourceAssetBase
    {

#if HOT_UPDATE

        if (contentType == eContentType.BinaryDatas)
        {
            List<ResourceAssetBase> binaryDatas = ResourceManager.MasterManifest.GetAssetList(contentType);
            for (int i = 0; i < binaryDatas.Count; i++)
            {
                if (binaryDatas[i].Name == _assetName)
                    return binaryDatas[i] as T;
            }
        }

#endif

        return null;
       
    }




	public static Dictionary<string, string> GetAllFiles_Lua(string path)
	{
        string sResourcePathPrefix = Application.dataPath + "/Resources/";
        Dictionary<string, string> allNameTofilePath = new Dictionary<string, string>();

		string[] files_tex = Directory.GetFiles(path, "*.lua.txt");
		for (int i = 0; i < files_tex.Length; i++)
		{
			//            string filePath = files_tex[i].Substring(files_tex[i].LastIndexOf("/") + 1);
			//            filePath = filePath.Replace("\\", "/");
			string filePath = files_tex[i].Replace("\\", "/");
			filePath = filePath.Replace(sResourcePathPrefix, "");
			filePath = filePath.Substring(0, filePath.LastIndexOf("."));
			string fileName = filePath.Substring(filePath.LastIndexOf('/') + 1);


			if (allNameTofilePath.ContainsKey(fileName))
                DebugManager.DebugError(fileName);

			allNameTofilePath.Add(fileName, filePath);


		}

		string[] allPaths = Directory.GetDirectories(path);

		for (int i = 0; i < allPaths.Length; i++)
		{
			Dictionary<string, string> allNameTofilePathSub = GetAllFiles(allPaths[i]);
			foreach (KeyValuePair<string, string> item in allNameTofilePathSub)
			{
				if (allNameTofilePath.ContainsKey(item.Key))
                    DebugManager.DebugError(item.Key + "--------" + item.Value);
				allNameTofilePath.Add(item.Key, item.Value);
			}


		}

		return allNameTofilePath;
	}

	
	public static Dictionary<string, string> GetAllFiles(string path)
	{
        string sResourcePathPrefix = Application.dataPath + "/Resources/";
        Dictionary<string, string> allNameTofilePath = new Dictionary<string, string>();

		string[] files_png = Directory.GetFiles(path, "*.png");

		for (int i = 0; i < files_png.Length; i++)
		{

			//            string filePath = files_png[i].Substring(files_png[i].LastIndexOf("/") + 1);
			//            filePath = filePath.Replace("\\", "/");

			string filePath = files_png[i].Replace("\\", "/");
			filePath = filePath.Replace(sResourcePathPrefix, "");
			filePath = filePath.Substring(0, filePath.LastIndexOf("."));
			string fileName = filePath.Substring(filePath.LastIndexOf('/') + 1);

			UnityEngine.Object[] img = Resources.LoadAll(filePath);

			for (int j = 0; j < img.Length; j++)
			{
                if (img[j] is Sprite)
                {
                    if (allNameTofilePath.ContainsKey(img[j].name))
                        DebugManager.DebugError(img[j].name);

                    allNameTofilePath.Add(img[j].name, filePath);
                    //UnityEngine.Debug.Log(fileName + "-------" + img[j].name);
                }
			
			}
		}


		string[] files_jpg = Directory.GetFiles(path, "*.jpg");

		for (int i = 0; i < files_jpg.Length; i++)
		{
			//            string filePath = files_jpg[i].Substring(files_jpg[i].LastIndexOf("/") + 1);
			//            filePath = filePath.Replace("\\", "/");
			string filePath = files_jpg[i].Replace("\\", "/");
			filePath = filePath.Replace(sResourcePathPrefix, "");
			filePath = filePath.Substring(0, filePath.LastIndexOf("."));
			string fileName = filePath.Substring(filePath.LastIndexOf('/') + 1);

			UnityEngine.Object[] img = Resources.LoadAll(filePath);
			for (int j = 0; j < img.Length; j++)
			{
                if (img[j] is Sprite)
                {
                    if (allNameTofilePath.ContainsKey(img[j].name))
                    {
                        DebugManager.DebugError(img[j].name + ", " + filePath);
                    }

                    allNameTofilePath.Add(img[j].name, filePath);
                    //UnityEngine.Debug.Log(fileName + "-------" + img[j].name);
                }


			}
		}

		string[] files_tex = Directory.GetFiles(path, "*.lua.txt");
		for (int i = 0; i < files_tex.Length; i++)
		{
			//            string filePath = files_tex[i].Substring(files_tex[i].LastIndexOf("/") + 1);
			//            filePath = filePath.Replace("\\", "/");
			//            filePath = filePath.Substring(0, filePath.LastIndexOf("."));
			string filePath = files_tex[i].Replace("\\", "/");
			filePath = filePath.Replace(sResourcePathPrefix, "");
			filePath = filePath.Substring(0, filePath.LastIndexOf("."));
			string fileName = filePath.Substring(filePath.LastIndexOf('/') + 1);


			if (allNameTofilePath.ContainsKey(fileName))
                DebugManager.DebugError(fileName);

			allNameTofilePath.Add(fileName, filePath);


		}

		string[] files_prefab = Directory.GetFiles(path, "*.prefab");
		for (int i = 0; i < files_prefab.Length; i++)
		{
			//            string filePath = files_prefab[i].Substring(files_prefab[i].LastIndexOf("/") + 1);
			//            filePath = filePath.Replace("\\", "/");

			string filePath = files_prefab[i].Replace("\\", "/");
			filePath = filePath.Replace(sResourcePathPrefix, "");
			string fileName = filePath.Substring(filePath.LastIndexOf('/') + 1);
			filePath = filePath.Substring(0, filePath.LastIndexOf("."));

			if (allNameTofilePath.ContainsKey(fileName))
                DebugManager.DebugError(fileName);

			allNameTofilePath.Add(fileName, filePath);



		}

        string[] files_mat = Directory.GetFiles(path);
        for (int i = 0; i < files_mat.Length; i++)
		{
            if (files_mat[i].IndexOf(".meta") > -1 )
            {
                continue;
            }

            string filePath = files_mat[i].Replace("\\", "/");
			filePath = filePath.Replace(sResourcePathPrefix, "");
			string fileName = filePath.Substring(filePath.LastIndexOf('/') + 1);
			filePath = filePath.Substring(0, filePath.LastIndexOf("."));


            UnityEngine.Object[] mat = Resources.LoadAll(filePath);
            if (mat.Length>0 && mat[0] is Material)
            {
                if (allNameTofilePath.ContainsKey(fileName))
                    DebugManager.DebugError(fileName);

                allNameTofilePath.Add(mat[0].name, filePath);
            }

		}

		if(!path.StartsWith("."))
		{
			string[] allPaths = Directory.GetDirectories(path);
			
			for (int i = 0; i < allPaths.Length; i++)
			{
				if(allPaths[i].Contains(".svn"))
					continue;

				Dictionary<string, string> allNameTofilePathSub = GetAllFiles(allPaths[i]);
				foreach (KeyValuePair<string, string> item in allNameTofilePathSub)
				{
					if (allNameTofilePath.ContainsKey(item.Key))
						DebugManager.DebugError(item.Key + "--------" + item.Value);
					allNameTofilePath.Add(item.Key, item.Value);
				}
			}
		}

		return allNameTofilePath;
	}

	public static string RemoveFileExt(string _fileName)
	{
		int lastDotIndex = _fileName.LastIndexOf('.');
		if (0 > lastDotIndex)
			return _fileName;
		return _fileName.Substring(0, lastDotIndex);
	}

    #endregion


    #region Load Resource File

    static Dictionary<string, Sprite> _spriteCache;

    public static Sprite FindSprite(string fileName,string spriteName) 
    {
        Sprite sp;
        if(null != _spriteCache && _spriteCache.TryGetValue(spriteName, out sp))
        {
            return sp;
        }

        UnityEngine.Object[] obj = Resources.LoadAll(fileName);

        for (int i = 0; i < obj.Length; i++)
        {
            if (obj[i].name.ToLower() == spriteName.ToLower() && obj[i] is Sprite)
                return obj[i] as Sprite;
        }

        //obj = Resources.LoadAll("UI/common");
        //for (int i = 0; i < obj.Length; i++)
        //{
        //    if (obj[i].name.ToLower() == "question" && obj[i] is Sprite)
        //        return obj[i] as Sprite;
        //}

        return null;
    }

    static void InitSpriteCache()
    {
        _spriteCache = new Dictionary<string, Sprite>();

        //缓存club icon
        UnityEngine.Object[] obj = Resources.LoadAll("UI/UIClubLogo");

        for (int i = 0; i < obj.Length; i++)
        {
            if (obj[i] is Sprite)
            {
                _spriteCache.Add(obj[i].ToString().Split(' ')[0], obj[i] as Sprite);
            }
        }

        //缓存nation icon
        obj = Resources.LoadAll("UI/nation");

        for (int i = 0; i < obj.Length; i++)
        {
            if (obj[i] is Sprite)
                _spriteCache.Add(obj[i].ToString().Split(' ')[0], obj[i] as Sprite);
        }

        //Cache skill icon
        obj = Resources.LoadAll("UI/skill");
        for (int i = 0; i < obj.Length; i++)
        {
            if (obj[i] is Sprite)
                _spriteCache.Add(obj[i].ToString().Split(' ')[0], obj[i] as Sprite);
        }
    }

    #endregion
}

#endregion