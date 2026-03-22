using UnityEngine;
using System.Collections;
using rail;
using UnityEngine.Analytics;
using mixpanel;
using System;
using System.IO;

public class WeGameManager : SingletonSpawningMonoBehaviour<WeGameManager>
{
    bool is_rail_initialed_ = false;

    private WeGameModManager _modManager;

    public WeGameModManager ModManager
    {
        get
        {
            return _modManager;
        }
    }

    public static ulong _wegameID = 2000240;
    public ulong _careerID = 2000707;

    public static bool Initialized
    {
        get
        {
            if(!WeGameManager.Exists)
                return false;
            if (null == Instance)
                return false;
            return Instance.is_rail_initialed_;
        }
    }

    protected override void Awake()
    {
        string bExist = Application.streamingAssetsPath + "/WeGame";
        if (!File.Exists(bExist))
            return;

        base.Awake();

        InitRail();

        if (Initialized)
        {
            _modManager = new WeGameModManager();
            _modManager.Init();
        }
            
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        UnInitRail();
    }

    void Update()
    {
        if(is_rail_initialed_)
            rail_api.RailFireEvents();
    }

    private void InitRail()
    {
        Debug.Log("InitRail...");
        if (is_rail_initialed_)
        {
            Debug.Log("rail is already initialized!");
            return;
        }

        RailGameID id = new RailGameID();
        id.id_ = _wegameID;
        string[] argv = new string[1];
#if UNITY_EDITOR
        argv[0] = "--rail_debug_mode";
#else
        argv[0] = "";
#endif
        bool need_restart = rail_api.RailNeedRestartAppForCheckingEnvironment(id, 1, argv);
        if (need_restart)
        {
            Debug.Log("CheckingEnvironment failed, please run in TGP");
            Application.Quit();
            return;
        }
        is_rail_initialed_ = rail_api.RailInitialize();
        if (is_rail_initialed_)
        {
            Debug.Log("RailInitialize success");
        }
        else
        {
            Debug.Log("RailInitialize failed");
            Application.Quit();
            return;
        }
        RailCallBackHelper.Instance.RegisterCallback(
            RAILEventID.kRailEventSystemStateChanged,
            OnRailEvent);
    }

    public void OnRailEvent(RAILEventID id, EventBase data) {
        if (RailResult.kSuccess != data.result) {
            return;
        }

        if (RAILEventID.kRailEventSystemStateChanged == id) {
            RailSystemStateChanged event_data = (RailSystemStateChanged)data;
            if (RailSystemState.kSystemStatePlatformOffline == event_data.state ||
                RailSystemState.kSystemStatePlatformExit == event_data.state) {
                // WeGame Client has been offline or exited
                // !!!Please show notice tip and exit your game
                Application.Quit();
            }

            if (RailSystemState.kSystemStateGameExitByAntiAddiction == event_data.state)
            {
                GameManager.Instance._saveSystem.AutoSave();
                Application.Quit();
            }
        }
    }
    
    private void UnInitRail()
    {
        Debug.Log("UnInitRail...");
        if (is_rail_initialed_)
        {
            RailCallBackHelper.Instance.UnregisterAllCallback();
            rail_api.RailFinalize();
            is_rail_initialed_ = false;
        }
        else
        {
            Debug.Log("rail is not initialized, uninit fail!");
        }
    }

    #region DLC

    public bool IsCareerDLCOwn()
    {
        if (!Initialized)
            return false;

        return rail_api.RailFactory().RailDlcHelper().IsOwnedDlc(new RailDlcID(_careerID));
    }

    public void JumpToCareerDLCStore()
    {
        if (!Initialized)
            return;

        RailResult result = rail_api.RailFactory().RailFloatingWindow().AsyncShowStoreWindow(_careerID, new RailStoreOptions() { store_type = EnumRailStoreType.kRailStoreTypeDlc, window_margin_left = 100, window_margin_top = 100 }, "");
        //RailResult result = rail_api.RailFactory().RailFloatingWindow().AsyncShowStoreWindow(_wegameID, new RailStoreOptions() { store_type = EnumRailStoreType.kRailStoreTypeGame, window_margin_left = 100, window_margin_top = 100 }, "");
        //RailResult result = rail_api.RailFactory().RailFloatingWindow().AsyncShowDefaultGameStoreWindow("");
        if (result == RailResult.kSuccess)
        {
            Debug.Log("ShowRailFloatingWindow success!");
        }
        else
        {
            Debug.Log("ShowRailFloatingWindow failed!");
        }
    }

    #endregion
}
