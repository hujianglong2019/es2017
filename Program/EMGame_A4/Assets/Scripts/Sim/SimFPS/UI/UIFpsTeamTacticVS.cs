using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Linq;
using System.Collections.Generic;
using TMPro;
using XL.Game.Language;
using UnityEngine.Events;
 
public class UIFpsTeamTacticVS : UIBase
{
    public UIClubIcon _teamIcon1;
    public UIClubIcon _teamIcon2;

    public RectTransform _ablilityTacticOverall1;
    public RectTransform _ablilityTacticOverall2;
    public RectTransform _ablilityTacticOverall1_CT;
    public RectTransform _ablilityTacticOverall2_T;
    public RectTransform _ablilityTacticOverall1_T;
    public RectTransform _ablilityTacticOverall2_CT;

    public RectTransform _ablilityTacticOverall1_all;
    public RectTransform _ablilityTacticOverall2_all;
    public RectTransform _ablilityTacticOverall1_CT_all;
    public RectTransform _ablilityTacticOverall2_T_all;
    public RectTransform _ablilityTacticOverall1_T_all;
    public RectTransform _ablilityTacticOverall2_CT_all;

    public Text _ablilityTacticOverallValue1;
    public Text _ablilityTacticOverallValue2;
    public Text _ablilityTacticOverallValue1_CT;
    public Text _ablilityTacticOverallValue2_T;
    public Text _ablilityTacticOverallValue1_T;
    public Text _ablilityTacticOverallValue2_CT;

    public Button _btnTeam1CT;
    public Button _btnTeam1T;
    public Button _btnTeam2CT;
    public Button _btnTeam2T;

    public UIScrollViewLayoutGroup _team1Tactic;
    public UIScrollViewLayoutGroup _team2Tactic;

    public Button _btnFinished;


    protected EMTeam _team1;
    protected EMTeam _team2;

    protected List<FpsTacticDataPower> _tacticPower1;
    protected List<FpsTacticDataPower> _tacticPower1_CT;
    protected List<FpsTacticDataPower> _tacticPower1_T;
    protected List<FpsTacticDataPower> _tacticPower1_Current;

    protected List<FpsTacticDataPower> _tacticPower2;
    protected List<FpsTacticDataPower> _tacticPower2_CT;
    protected List<FpsTacticDataPower> _tacticPower2_T;
    protected List<FpsTacticDataPower> _tacticPower2_Current;

    public Action OnClose;

    protected bool _showCurrentPower;

    protected override void Awake()
    {
        base.Awake();

        _btnFinished.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Finished);

        _btnTeam1CT.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnTeam1CT);
        _btnTeam1T.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnTeam1T);
        _btnTeam2CT.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnTeam2CT);
        _btnTeam2T.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnTeam2T);
    }

    void Finished()
    {
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);

        if (OnClose != null)
            OnClose();

        if(CSUIFpsSimMain.Exists)
            CSUIFpsSimMain.Instance.UpdateCameraState();
    }

    void OnTeam1CT()
    {
        _btnTeam1CT.interactable = false;
        _btnTeam1T.interactable = true;
        _tacticPower1_Current = _tacticPower1_CT;
        _team1Tactic.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTacticItemUpdate1), _tacticPower1_CT.Count);
    }

    void OnTeam1T()
    {
        _btnTeam1CT.interactable = true;
        _btnTeam1T.interactable = false;
        _tacticPower1_Current = _tacticPower1_T;
        _team1Tactic.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTacticItemUpdate1), _tacticPower1_T.Count);
    }


    void OnTeam2CT()
    {
        _btnTeam2CT.interactable = false;
        _btnTeam2T.interactable = true;

        _tacticPower2_Current = _tacticPower2_CT;
        _team2Tactic.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTacticItemUpdate2), _tacticPower2_CT.Count);
    }

    void OnTeam2T()
    {
        _btnTeam2CT.interactable = true;
        _btnTeam2T.interactable = false;

        _tacticPower2_Current = _tacticPower2_T;
        _team2Tactic.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTacticItemUpdate2), _tacticPower2_T.Count);
    }

    bool OnTacticItemUpdate1(int index, GameObject item)
    {
        if (index >= _tacticPower1_Current.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UIFPSTacticItem>().Show(_tacticPower1_Current[index], _showCurrentPower);
        return true;
    }

    bool OnTacticItemUpdate2(int index, GameObject item)
    {
        if (index >= _tacticPower2_Current.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UIFPSTacticItem>().Show(_tacticPower2_Current[index], _showCurrentPower);
        return true;
    }


    public override void Open(params object[] argument)
    {
        base.Open(argument);

        EMTeam team1 = argument[0] as EMTeam;
        EMTeam team2 = argument[1] as EMTeam;
        List<FpsTacticDataPower> tacticPower1 = argument[2] as List<FpsTacticDataPower>;
        List<FpsTacticDataPower> tacticPower2 = argument[3] as List<FpsTacticDataPower>;

        bool currentPower = true;
        if (argument.Length >= 5 && argument[4] is bool)
            currentPower = (bool)argument[4];

        CSTeamSide team1Side = CSTeamSide.CT;
        if (argument.Length >= 6 && argument[5] is CSTeamSide)
            team1Side = (CSTeamSide)argument[5];

        CSTeamSide team2Side = CSTeamSide.T;
        if (argument.Length >= 7 && argument[6] is CSTeamSide)
            team2Side = (CSTeamSide)argument[6];

        Show(team1,team2, tacticPower1, tacticPower2, currentPower, team1Side, team2Side);
    }

    void Show(EMTeam  team1,EMTeam team2,List<FpsTacticDataPower> tacticPower1, List<FpsTacticDataPower> tacticPower2,bool currentPower = true,CSTeamSide team1Side = CSTeamSide.CT,CSTeamSide team2Side = CSTeamSide.T)
    {
        Utility.SetActive(this.gameObject, true);

        _showCurrentPower = currentPower;

        _team1 = team1;
        _team2 = team2;

        if (_teamIcon1!=null)
        {
            _teamIcon1.ShowIcon(team1.GetClub());
        }

        if (_teamIcon2 != null)
        {
            _teamIcon2.ShowIcon(team2.GetClub());
        }

        _tacticPower1 = tacticPower1;
        _tacticPower1_CT = tacticPower1.Where(x => x.tacticID >= 10000).ToList();
        _tacticPower1_T = tacticPower1.Where(x => x.tacticID < 10000).ToList();
        _tacticPower2 = tacticPower2;
        _tacticPower2_CT = tacticPower2.Where(x => x.tacticID >= 10000).ToList();
        _tacticPower2_T = tacticPower2.Where(x => x.tacticID < 10000).ToList();

        float team1Overall = 0;
        float team1Overall_current = 0;
        foreach (var item in _tacticPower1)
        {
            team1Overall += item.power;
            if (currentPower)
                team1Overall_current += item.currentPower;
            else team1Overall_current += item.power;
        }

        float team1Overall_CT = 0;
        float team1Overall_CT_current = 0;
        foreach (var item in _tacticPower1_CT)
        {
            team1Overall_CT += item.power;

            if (currentPower)
                team1Overall_CT_current += item.currentPower;
            else team1Overall_CT_current += item.power;
        }

        float team1Overall_T = 0;
        float team1Overall_T_current = 0;
        foreach (var item in _tacticPower1_T)
        {
            team1Overall_T += item.power;

            if (currentPower)
                team1Overall_T_current += item.currentPower;
            else team1Overall_T_current += item.power;
        }


        float team2Overall = 0;
        float team2Overall_current = 0;
        foreach (var item in _tacticPower2)
        {
            team2Overall += item.power;

            if (currentPower)
                team2Overall_current += item.currentPower;
            else team2Overall_current += item.power;
        }

        float team2Overall_CT = 0;
        float team2Overall_CT_current = 0;
        foreach (var item in _tacticPower2_CT)
        {
            team2Overall_CT += item.power;

            if (currentPower)
                team2Overall_CT_current += item.currentPower;
            else team2Overall_CT_current += item.power;
        }

        float team2Overall_T = 0;
        float team2Overall_T_current = 0;
        foreach (var item in _tacticPower2_T)
        {
            team2Overall_T += item.power;

            if (currentPower)
                team2Overall_T_current += item.currentPower;
            else team2Overall_T_current += item.power;
        }

        _ablilityTacticOverall1_all.transform.localScale = new Vector3(team1Overall / 10,1,1) ;
        _ablilityTacticOverall2_all.transform.localScale = new Vector3(team2Overall / 10, 1, 1);
        _ablilityTacticOverall1_CT_all.transform.localScale = new Vector3(team1Overall_CT / 10, 1, 1);
        _ablilityTacticOverall2_CT_all.transform.localScale = new Vector3(team2Overall_CT / 10, 1, 1);
        _ablilityTacticOverall1_T_all.transform.localScale = new Vector3(team1Overall_T / 10, 1, 1);
        _ablilityTacticOverall2_T_all.transform.localScale = new Vector3(team2Overall_T / 10, 1, 1);

        _ablilityTacticOverall1.transform.localScale = new Vector3(team1Overall_current / 10, 1, 1);
        _ablilityTacticOverall2.transform.localScale = new Vector3(team2Overall_current / 10, 1, 1);
        _ablilityTacticOverall1_CT.transform.localScale = new Vector3(team1Overall_CT_current / 10, 1, 1);
        _ablilityTacticOverall2_CT.transform.localScale = new Vector3(team2Overall_CT_current / 10, 1, 1);
        _ablilityTacticOverall1_T.transform.localScale = new Vector3(team1Overall_T_current / 10, 1, 1);
        _ablilityTacticOverall2_T.transform.localScale = new Vector3(team2Overall_T_current / 10, 1, 1);

        _ablilityTacticOverallValue1.text = ((int)(team1Overall_current*100)).ToString() ;
        _ablilityTacticOverallValue2.text = ((int)(team2Overall_current * 100)).ToString();
        _ablilityTacticOverallValue1_CT.text = ((int)(team1Overall_CT_current * 100)).ToString();
        _ablilityTacticOverallValue2_CT.text = ((int)(team2Overall_CT_current * 100)).ToString();
        _ablilityTacticOverallValue1_T.text = ((int)(team1Overall_T_current * 100)).ToString();
        _ablilityTacticOverallValue2_T.text = ((int)(team2Overall_T_current * 100)).ToString();

        if(team1Side == CSTeamSide.CT)
            OnTeam1CT();
        else if (team1Side == CSTeamSide.T)
            OnTeam1T();

        if (team2Side == CSTeamSide.CT)
            OnTeam2CT();
        else if (team2Side == CSTeamSide.T)
            OnTeam2T();

    }

}
