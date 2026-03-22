// Copyright (C) 2020, Entropy Game Global Limited.
// All rights reserved.

#if !DISABLERAILAPI && (UNITY_EDITOR || UNITY_STANDALONE_WIN)

using UnityEngine;
using rail;

[DisallowMultipleComponent]
public class RailManager : MonoBehaviour {
    private static RailManager instance_;
    private static RailManager Instance {
        get {
            if (instance_ == null) {
                return new GameObject("RailManager").AddComponent<RailManager>();
            } else {
                return instance_;
            }
        }
    }

    private static bool ever_initialize_;

    private bool initialized_;
    public static bool Initialized {
        get {
            return Instance.initialized_;
        }
    }

    private void Awake() {
        if (instance_ != null) {
            Destroy(gameObject);
            return;
        }
        instance_ = this;

        if(ever_initialize_) {
            Debug.LogError("Tried to Initialize the RailSDK twice in one session!");
            return;
        }
        DontDestroyOnLoad(gameObject);

        // !!!Please change 2000005 to the real gameid!!!
        RailGameID id = new RailGameID(2000005);
        string[] argv = new string[1];
#if UNITY_EDITOR
        argv[0] = "--rail_debug_mode";
#else
        argv[0] = "";
#endif
        if (rail_api.RailNeedRestartAppForCheckingEnvironment(id, 1, argv)) {
            Debug.LogError("RailNeedRestartAppForCheckingEnvironment return true!");
            Application.Quit();
            return;
        }

        initialized_ = rail_api.RailInitialize();
        if (!initialized_) {
            Debug.LogError("RailInitialize failed!");
            Application.Quit();
            return;
        }

        // !!!Please listen event "kRailEventSystemStateChanged" at least
        RailCallBackHelper.Instance.RegisterCallback(
            RAILEventID.kRailEventSystemStateChanged,
            OnRailEvent);
        ever_initialize_ = true;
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
        }
    }

    private void OnEnable() {
        if (instance_ == null) {
            instance_ = this;
        }
    }

    private void OnDestroy() {
        if (instance_ != this) {
            return;
        }
        instance_ = null;
        if (!initialized_) {
            return;
        }
        RailCallBackHelper.Instance.UnregisterAllCallback();
        rail_api.RailFinalize();
    }

    private void Update() {
        if (!initialized_) {
            return;
        }
        rail_api.RailFireEvents();
    }
}
#endif