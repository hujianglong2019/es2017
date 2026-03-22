using UnityEngine;
using System.Collections;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using System;
using System.Collections.Generic;

public class MOBADTTest : MonoBehaviour
{
    public int _teamIndexForEdit = 1;

    [System.Serializable]
    public class TestTeamSaveLoad
    {
        public bool _isLoadTatic = false;
        public string _loadTaticName;
        public bool _isSaveTatic = false;
        public string _saveTaticName;
    }

    public List<TestTeamSaveLoad> _testTeamSaveLoad;

    public static MOBADTTest Instance;

    private void Awake()
    {
        Instance = this;
    }

    // Use this for initialization
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyUp(KeyCode.O))
        {
            //open ui
            MobaCoreTeam team = MobaGame.Instance.GetTeam(_teamIndexForEdit);
            UITeamDetailsDynamicManager.Instance.ShowTactic(team,team._taskSequences, team._useIndex);
        }
        if (Input.GetKeyUp(KeyCode.S))
        {
            //save 
            for (int i = 0; i < 2; ++i)
            {
                if (true == _testTeamSaveLoad[i]._isSaveTatic)
                {
                    EMTacticManager.SaveTacticData(MobaGame.Instance.GetTeam(_teamIndexForEdit).TaskSequence, _testTeamSaveLoad[i]._saveTaticName);
                }
            }
        }
        if (Input.GetKeyUp(KeyCode.L))
        {
            AllTeamTaticInit();
        }
#endif
    }

    void AllTeamTaticInit()
    {
        for (int i = 0; i < 2; ++i)
        {
            if (true == _testTeamSaveLoad[i]._isLoadTatic)
            {
                //load
                MobaTaskSequence dmts = EMTacticManager.LoatTacticData(_testTeamSaveLoad[i]._loadTaticName);
                //
                MobaGame.Instance.GetTeam(i).SetTactic(dmts,0);
                //MobaGame.Instance.GetTeam(i).InitTaskSequence();
                //MobaGame.Instance._teams[i].GetComponent<MobaTaskSequence>().ResetDynamicMobaTask();
            }
        }
    }


}
