// The SteamManager is designed to work with Steamworks.NET
// This file is released into the public domain.
// Where that dedication is not recognized you are granted a perpetual,
// irrevokable license to copy and modify this file as you see fit.
//
// Version: 1.0.5

using UnityEngine;
using System;
using System.IO;
using System.Collections;
using Steamworks;

//
// The SteamManager provides a base implementation of Steamworks.NET on which you can build upon.
// It handles the basics of starting up and shutting down the SteamAPI for use.
//
[DisallowMultipleComponent]
public class SteamManager : SingletonMonoBehaviour<SteamManager> {

    public uint _appId = 656200;
    public AppId_t AppId
    {
        get
        {
           return new AppId_t(_appId);
        }
    }

    public uint _careerAppId = 1010440;
    public AppId_t CareerAppId
    {
        get
        {
            return new AppId_t(_careerAppId);
        }
    }

    public bool _playWithoutSteamRestart = false;
    public bool _testForRemoteStorage = false;

    public ulong _userId;
    public string _userName;
    public Texture2D _userIcon;

	private static bool s_EverInialized;

	private bool m_bInitialized;
	public static bool Initialized {
		get
        {
            if (null == Instance)
                return false;
			return Instance.m_bInitialized;
		}
	}

	private SteamAPIWarningMessageHook_t m_SteamAPIWarningMessageHook;
	private static void SteamAPIDebugTextHook(int nSeverity, System.Text.StringBuilder pchDebugText) {
        Utility.LogError(pchDebugText.ToString());
	}

    SteamRemoteStorageTest _steamRemoteStorageTest;

    private ModManager _modManager;

    public ModManager ModManager
    {
        get
        {
            if(_modManager == null)
            {
                _modManager = new ModManager();
                _modManager.Start();
            }

            return _modManager;
        }
    }

    protected override void Awake()
    {
        string bExist = Application.streamingAssetsPath + "/Steam";
        if (!File.Exists(bExist))
            return;

        base.Awake();

        //#if UNITY_EDITOR
        //        Destroy(gameObject); //UnityEditor 环境下不启用steam api
        //        return;
        //#endif

        if (s_EverInialized) {
			// This is almost always an error.
			// The most common case where this happens is when SteamManager gets destroyed because of Application.Quit(),
			// and then some Steamworks code in some other OnDestroy gets called afterwards, creating a new SteamManager.
			// You should never call Steamworks functions in OnDestroy, always prefer OnDisable if possible.
			throw new System.Exception("Tried to Initialize the SteamAPI twice in one session!");
		}

		// We want our SteamManager Instance to persist across scenes.
		DontDestroyOnLoad(gameObject);

		if (!Packsize.Test()) {
			Debug.LogError("[Steamworks.NET] Packsize Test returned false, the wrong version of Steamworks.NET is being run in this platform.", this);
		}

		if (!DllCheck.Test()) {
			Debug.LogError("[Steamworks.NET] DllCheck Test returned false, One or more of the Steamworks binaries seems to be the wrong version.", this);
		}

        if (!_playWithoutSteamRestart)
        {
            try
            {
                // If Steam is not running or the game wasn't started through Steam, SteamAPI_RestartAppIfNecessary starts the
                // Steam client and also launches this game again if the User owns it. This can act as a rudimentary form of DRM.

                // Once you get a Steam AppID assigned by Valve, you need to replace AppId_t.Invalid with it and
                // remove steam_appid.txt from the game depot. eg: "(AppId_t)480" or "new AppId_t(480)".
                // See the Valve documentation for more information: https://partner.steamgames.com/documentation/drm#FAQ
                if (SteamAPI.RestartAppIfNecessary(new AppId_t(_appId)))
                {
                    Application.Quit();
                    return;
                }
            }
            catch (System.DllNotFoundException e)
            { // We catch this exception here, as it will be the first occurence of it.
                Debug.LogError("[Steamworks.NET] Could not load [lib]steam_api.dll/so/dylib. It's likely not in the correct location. Refer to the README for more details.\n" + e, this);

                //Application.Quit();
                return;
            }
        }

		// Initialize the SteamAPI, if Init() returns false this can happen for many reasons.
		// Some examples include:
		// Steam Client is not running.
		// Launching from outside of steam without a steam_appid.txt file in place.
		// Running under a different OS User or Access level (for example running "as administrator")
		// Ensure that you own a license for the AppId on your active Steam account
		// If your AppId is not completely set up. Either in Release State: Unavailable, or if it's missing default packages.
		// Valve's documentation for this is located here:
		// https://partner.steamgames.com/documentation/getting_started
		// https://partner.steamgames.com/documentation/example // Under: Common Build Problems
		// https://partner.steamgames.com/documentation/bootstrap_stats // At the very bottom

		// If you're running into Init issues try running DbgView prior to launching to get the internal output from Steam.
		// http://technet.microsoft.com/en-us/sysinternals/bb896647.aspx
		m_bInitialized = SteamAPI.Init();
		if (!m_bInitialized) {
			Debug.LogError("[Steamworks.NET] SteamAPI_Init() failed. Refer to Valve's documentation or the comment above this line for more information.", this);
            //SteamAPI.RestartAppIfNecessary(new AppId_t(_appId));
            //Application.Quit();
            return;
		}

		s_EverInialized = true;

        //Debug.LogError("App ID : " + SteamUtils.GetAppID().m_AppId);
        _userId = SteamUser.GetSteamID().m_SteamID;
        _userName =  SteamFriends.GetPersonaName();
        StartCoroutine("FetchAvatar", SteamUser.GetSteamID());

        if (_testForRemoteStorage)
        {
            _steamRemoteStorageTest = gameObject.AddComponent<SteamRemoteStorageTest>();
        }

        CheckCloudStatus();

        _modManager = new ModManager();
        _modManager.Start();
    }


    IEnumerator FetchAvatar(CSteamID id)
    {
        //获取中等图片，如果获取的是大图片的话，可能获取不到
        var AvatarInt = SteamFriends.GetMediumFriendAvatar(id);
        while (AvatarInt == -1)
        {
            yield return null;
        }
        if (AvatarInt > 0)
        {
            UInt32 width, height;
            SteamUtils.GetImageSize(AvatarInt, out width, out height);
            if (width > 0 && height > 0)
            {
                byte[] avatarStream = new byte[4 * (int)width * (int)height];
                SteamUtils.GetImageRGBA(AvatarInt, avatarStream, 4 * (int)width * (int)height);
                _userIcon = new Texture2D((int)width, (int)height, TextureFormat.RGBA32, false);
                _userIcon.LoadRawTextureData(avatarStream);
                _userIcon.Apply();
            }
        }
    }

    // This should only ever get called on first load and after an Assembly reload, You should never Disable the Steamworks Manager yourself.
    private void OnEnable() {

		if (!m_bInitialized) {
			return;
		}

		if (m_SteamAPIWarningMessageHook == null) {
			// Set up our callback to recieve warning messages from Steam.
			// You must launch with "-debug_steamapi" in the launch args to recieve warnings.
			m_SteamAPIWarningMessageHook = new SteamAPIWarningMessageHook_t(SteamAPIDebugTextHook);
			SteamClient.SetWarningMessageHook(m_SteamAPIWarningMessageHook);
		}
	}


    // OnApplicationQuit gets called too early to shutdown the SteamAPI.
    // Because the SteamManager should be persistent and never disabled or destroyed we can shutdown the SteamAPI here.
    // Thus it is not recommended to perform any Steamworks work in other OnDestroy functions as the order of execution can not be garenteed upon Shutdown. Prefer OnDisable().
    protected override void OnDestroy()
    {
        base.OnDestroy();

		if (!m_bInitialized) {
			return;
		}

		SteamAPI.Shutdown();
	}

	private void Update() {
		if (!m_bInitialized) {
			return;
		}

		// Run Steam client callbacks
		SteamAPI.RunCallbacks();

        if(_testForRemoteStorage)
        {
            if(Input.GetKeyDown(KeyCode.T))
            {
                _steamRemoteStorageTest.enabled = !_steamRemoteStorageTest.enabled;
            }
        }
	}

    public void ShutDown()
    {
        if (!m_bInitialized)
        {
            return;
        }

        SteamAPI.Shutdown();
    }


    public static bool IsSteamOnline()
    {
        return SteamManager.Initialized && SteamAPI.IsSteamRunning();
    }

    //public SteamHTMLSurfaceBehaviour _htmlSurface;
    public void CreateBrowser(string url, uint width, uint height)
    {
        if (!m_bInitialized)
        {
            return;
        }

        //_htmlSurface.Show(url, width, height);
        SteamFriends.ActivateGameOverlayToWebPage(url);
    }

    #region DLC

    public bool IsCareerDLCOwn()
    {
        if (!Initialized)
            return false;

        return SteamApps.BIsDlcInstalled(CareerAppId);
    }

    public void JumpToCareerDLCStore()
    {
        if (!Initialized)
            return;

        SteamFriends.ActivateGameOverlayToStore(CareerAppId, EOverlayToStoreFlag.k_EOverlayToStoreFlag_None);
    }

    #endregion

    #region File Cloud

    Callback<RemoteStorageFileReadAsyncComplete_t> m_RemoteStorageFileReadAsyncComplete;

    public ulong[] CheckCloudStatus()
    {
        if (!Initialized)
            return null;

        ulong total, avaliable;
        SteamRemoteStorage.GetQuota(out total, out avaliable);
#if UNITY_EDITOR
        Debug.Log("User's Remote Storage : " + avaliable + " / " + total);
#endif

        //m_RemoteStorageFileReadAsyncComplete = Callback<RemoteStorageFileReadAsyncComplete_t>.Create(new Callback<RemoteStorageFileReadAsyncComplete_t>.DispatchDelegate(OnRemoteStorageFileReadAsyncComplete));

        //int count = SteamRemoteStorage.GetFileCount();
        //Debug.LogError("GetFileCount : " + count);
        //for (int i = 0; i < count; i++)
        //{
        //    int size = 0;
        //    Debug.LogError("name : " + SteamRemoteStorage.GetFileNameAndSize(i, out size) + ",  size : " + size);
        //}

        return new ulong[2] { total, avaliable };
    }

    //public bool CheckFileListExists()
    //{
    //    if (!Initialized)
    //        return false;

    //    bool exists = SteamRemoteStorage.FileExists(SaveSystem._fileListPath);

    //    Debug.LogError("CheckFileListExists : " + exists);

    //    int size = SteamRemoteStorage.GetFileSize(SaveSystem._fileListPath);
    //    Debug.LogError("CheckFileList size : " + size);

    //    if(exists)
    //    {
    //        SteamRemoteStorage.FileReadAsync(SaveSystem._fileListPath, 0, Convert.ToUInt32(SteamRemoteStorage.GetFileSize(SaveSystem._fileListPath)));
    //    }

    //    return exists;
    //}

    void OnRemoteStorageFileReadAsyncComplete(RemoteStorageFileReadAsyncComplete_t callback)
    {
        byte[] content = new byte[] { };
        SteamRemoteStorage.FileReadAsyncComplete(callback.m_hFileReadAsync, content, callback.m_nOffset);
        Debug.LogError("Get File From Steam... Size : " + content.Length);

        //GameManager.Instance._saveSystem.

    }

    public bool DeleteFileOnCloud(string fileName)
    {
        Debug.LogError("Try to delete " + fileName + " on steam cloud.");
        return SteamRemoteStorage.FileDelete(fileName);
    }

    public void UploadFileToCloud(string fileName, byte[] content)
    {
        Debug.LogError("Try to upload " + fileName + " (" + content.Length + ") to steam cloud.");
        SteamRemoteStorage.FileWriteAsync(fileName, content, Convert.ToUInt32(content.Length));
    }

    public void DownloadFileToDisc()
    {
        int count = SteamRemoteStorage.GetFileCount();
        for (int i = 0; i < count; i++)
        {
            int size = 0;
            SteamRemoteStorage.FileReadAsync(SteamRemoteStorage.GetFileNameAndSize(i, out size), 0, Convert.ToUInt32(size));
            //SteamRemoteStorage.FileReadAsyncComplete(new SteamAPICall_t)
        }

    }
    #endregion
}
