using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.UI;

public class UITeamEconomicDynamic : MonoBehaviour
{
    public UITeamMobaEventITEM _blueTeamEvent;
    public UITeamMobaEventITEM _redTeamEvent;
    public UITeamMobaEconomicItem _teamEconomic;

    public Button _closeBtn;

    [HideInInspector]
    public List<GameObject> Recycle;

    private void Awake()
    {
        _closeBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);
    }

    public void ActionListeners()
    {
        /*for (int i = 0; i < 5; i++)
        {
            MobaGame.Instance._teams[0]._players[i].KillAction += BlueKilled;
            MobaGame.Instance._teams[1]._players[i].KillAction += RedKilled;
        }
        for (int i = 0; i < 3; i++)
        {
            MobaGame.Instance._towerInner[0, i].TowerAcion += RedTowerDestoryed;
            MobaGame.Instance._towerInhib[0, i].TowerAcion += RedTowerDestoryed;
            MobaGame.Instance._towerOuter[0, i].TowerAcion += RedTowerDestoryed;
            MobaGame.Instance._towerInner[1, i].TowerAcion += BlueTowerDestoryed;
            MobaGame.Instance._towerInhib[1, i].TowerAcion += BlueTowerDestoryed;
            MobaGame.Instance._towerOuter[1, i].TowerAcion += BlueTowerDestoryed;
        }*/
    }

    public void Show()
    {
        MobaGame.Instance.ShowBlurEffect(true);
        Recycle = new List<GameObject>();
        _blueTeamEvent.ShowBlueKillEvent();
        _blueTeamEvent.ShowBlueTowerEvent();
        _redTeamEvent.ShowRedKillEvent();
        _redTeamEvent.ShowRedTowerEvent();
        _teamEconomic.ShowEconomic();
        _closeBtn.gameObject.SetActive(!MobaUIMain.Instance.End);
    }

    void Close()
    {
        for (int i = 0; i < Recycle.Count; i++)
        {
            Destroy(Recycle[i]);
        }

        UITeamDetailsDynamicManager.Instance.Close();
    }
}
