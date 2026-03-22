using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using XL.Game.Language;
 
public class UIFpsRoundTacticSetting : SingletonMonoBehaviour<UIFpsRoundTacticSetting>
{
    public Color _ctColor;
    public Color _tColor;
 
    public UIClubIcon _teamIcon1;
    public Text _teamSide1;
    public Text _teamScore1;

    public UIClubIcon _teamIcon2;
    public Text _teamSide2;
    public Text _teamScore2;
 

    public RectTransform _ablilityEco1;
    public RectTransform _ablilityEco2;
    public RectTransform _ablilityPlayer1;
    public RectTransform _ablilityPlayer2;
    public Text _ablilityValueEco1;
    public Text _ablilityValueEco2;
    public Text _ablilityValuePlayer1;
    public Text _ablilityValuePlayer2;


    public UIScrollViewLayoutGroup _myTactics;
    private List<FpsTacticDataPower> _myTacticsPower;
    public UIScrollViewLayoutGroup _aiTactics;
    private List<FpsTacticDataPower> _aiTacticsPower;

    public Button[] _ecoBtns;
    public List<List<CSUITacticSetting.BuyWeapon>> _ownWeaponList;
    public List<List<CSUITacticSetting.BuyWeapon>> _buyWeaponList;

    public Button _btnFinish;
    public Button _btnTacticVS;
    public Button _btnBack;

    protected override void Awake()
    {
        base.Awake();

        _btnFinish.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);
        _btnTacticVS.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnTacticVS);
        _btnBack.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnBack);
        Utility.SetActive(this.gameObject, false);
    }

    void OnBack()
    {
        for (int i = 0; i < _ecoBtns.Length; i++)
        {
            if (!_ecoBtns[i].interactable)
            {
                switch (i)
                {
                    case 0:         //默认自动
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.auto;
                        break;
                    case 1:         //ECO
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.eco;
                        break;
                    case 2:         //HalfForceBuy
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.halfForceBuy;
                        break;
                    case 3:         //ForceBuy
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.forceBuy;
                        break;
                    case 4:         //FullBuy
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.fullBuy;
                        break;
                    case 5:         //Custom
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.custom;
                        CSUIBuyWeapon.Instance.Apply(ref _ownWeaponList, ref _buyWeaponList);
                        break;
                }
                break;
            }
        }

        Utility.SetActive(this.gameObject, false);
        UIFpsRoundEnd.Instance.gameObject.SetActive(true);

        if (!MobaGame.Exists)
            CSUIFpsSimMain.Instance.UpdateCameraState();
    }

    void OnTacticVS()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.FpsTeamTacticVS, UIManager.CanvasType.fps_top,CSGameManager.Instance._teams[0]._teamData, CSGameManager.Instance._teams[1]._teamData, CSGameManager.Instance._teams[0]._fpsMapTacticDataPower, CSGameManager.Instance._teams[1]._fpsMapTacticDataPower,true, CSGameManager.Instance._teams[0]._side, CSGameManager.Instance._teams[1]._side);

        CSUIFpsSimMain.Instance.UpdateCameraState();
    }

    public void ShowTacticSetting(bool RoundEnd)
    {
        Utility.SetActive(this.gameObject, true);

        if (!MobaGame.Exists)
            CSUIFpsSimMain.Instance.UpdateCameraState();

        _btnBack.gameObject.SetActive(RoundEnd);

        _teamIcon1.ShowIcon(CSGameManager.Instance._teams[0]._teamData.GetClub());
        _teamIcon2.ShowIcon(CSGameManager.Instance._teams[1]._teamData.GetClub());

        _teamScore1.text = CSGameManager.Instance._teams[0]._gameStatistics._winRound.ToString();
        _teamScore2.text = CSGameManager.Instance._teams[1]._gameStatistics._winRound.ToString();

        if (CSGameManager.Instance._teams[0]._side == CSTeamSide.CT)
        {
            _teamSide1.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.CT");
            _teamSide2.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.T");

            _teamSide1.color = _ctColor;
            _teamSide2.color = _tColor;
            _teamScore1.color = _ctColor;
            _teamScore2.color = _tColor;
        }
        else
        {
            _teamSide1.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.T");
            _teamSide2.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.CT");

            _teamSide1.color = _tColor;
            _teamSide2.color = _ctColor;
            _teamScore1.color = _tColor;
            _teamScore2.color = _ctColor;
        }

        if (CSGameManager.Instance._teams[0]._side == CSTeamSide.T && CSGameManager.Instance._game._stat._currentRound == CSGameManager.Instance._game._stat._totalRoundCount/2)
        {
            _teamSide1.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.CT");
            _teamSide2.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.T");

            _teamSide1.color = _ctColor;
            _teamSide2.color = _tColor;
            _teamScore1.color = _ctColor;
            _teamScore2.color = _tColor;
        }
        else if (CSGameManager.Instance._teams[0]._side == CSTeamSide.CT && CSGameManager.Instance._game._stat._currentRound == CSGameManager.Instance._game._stat._totalRoundCount / 2)
        {
            _teamSide1.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.T");
            _teamSide2.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.COMMON.CT");

            _teamSide1.color = _tColor;
            _teamSide2.color = _ctColor;
            _teamScore1.color = _tColor;
            _teamScore2.color = _ctColor;
        }

        _ablilityEco1.localScale = new Vector3(CSGameManager.Instance._teams[0].GetNextRoundEco(), 1, 1);
        _ablilityEco2.localScale = new Vector3(CSGameManager.Instance._teams[1].GetNextRoundEco(), 1, 1);
        _ablilityPlayer1.localScale = new Vector3(CSGameManager.Instance._teams[0].GetAllPlayerAblility(), 1, 1);
        _ablilityPlayer2.localScale = new Vector3(CSGameManager.Instance._teams[1].GetAllPlayerAblility(), 1, 1);
        _ablilityValueEco1.text= (CSGameManager.Instance._teams[0].GetNextRoundEco() * 16000).ToString("F0");
        _ablilityValueEco2.text= (CSGameManager.Instance._teams[1].GetNextRoundEco() * 16000).ToString("F0");
        _ablilityValuePlayer1.text= (CSGameManager.Instance._teams[0].GetAllPlayerAblility() * 100).ToString("F0");
        _ablilityValuePlayer2.text= (CSGameManager.Instance._teams[1].GetAllPlayerAblility() * 100).ToString("F0");

        if(CSGameManager.Instance._teams[0]._playerEcoTypeSetting== CSRoundEcoType.auto)
            OnECOBtnClick(_ecoBtns[0]);
        else if (CSGameManager.Instance._teams[0]._playerEcoTypeSetting == CSRoundEcoType.eco)
            OnECOBtnClick(_ecoBtns[1]);
        else if (CSGameManager.Instance._teams[0]._playerEcoTypeSetting == CSRoundEcoType.halfForceBuy)
            OnECOBtnClick(_ecoBtns[2]);
        else if (CSGameManager.Instance._teams[0]._playerEcoTypeSetting == CSRoundEcoType.forceBuy)
            OnECOBtnClick(_ecoBtns[3]);
        else if (CSGameManager.Instance._teams[0]._playerEcoTypeSetting == CSRoundEcoType.fullBuy)
            OnECOBtnClick(_ecoBtns[4]);
        else if (CSGameManager.Instance._teams[0]._playerEcoTypeSetting == CSRoundEcoType.custom)
            OnECOBtnClick(_ecoBtns[5]);


        CSUIBuyWeapon.Instance._init = false;

        if ( CSGameManager.Instance._game._stat._currentRound == CSGameManager.Instance._game._stat._totalRoundCount / 2)
        {
            _myTacticsPower = CSGameManager.Instance._teams[0].GetAllFpsMapTacticDataPower(CSGameManager.Instance._game._map._id, CSGameManager.Instance._teams[1]._side);

            _myTactics.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTacticItemUpdate), _myTacticsPower.Count);
            _myTactics.SelectedIndex = 0;

            _aiTacticsPower = CSGameManager.Instance._teams[1].OrderTactic(CSGameManager.Instance._teams[0]._side);
            _aiTactics.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnAITacticItemUpdate), 3);
        }
        else
        {
            _myTacticsPower = CSGameManager.Instance._teams[0].GetAllFpsMapTacticDataPower(CSGameManager.Instance._game._map._id, CSGameManager.Instance._teams[0]._side);

            _myTactics.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTacticItemUpdate), _myTacticsPower.Count);
            _myTactics.SelectedIndex = 0;

            _aiTacticsPower = CSGameManager.Instance._teams[1].OrderTactic(CSGameManager.Instance._teams[1]._side);
            _aiTactics.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnAITacticItemUpdate), 3);
        }
    }


    #region My Tactic

    bool OnTacticItemUpdate(int index, GameObject item)
    {
        if (index >= _myTacticsPower.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<Button>().onClick.RemoveAllListeners();
        item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickTacticItem(item); });
        item.GetComponent<UIFPSTacticItem>().OnSelect = OnTacticSelect;
        item.GetComponent<UIFPSTacticItem>().Show(_myTacticsPower[index]);
        return true;
    }

    void OnClickTacticItem(GameObject item)
    {
        _myTactics.SelectedIndex = int.Parse(item.name);
    }

    void OnTacticSelect(int tacticID)
    {
        foreach(var item in _myTacticsPower)
        {
            if(item.tacticID == tacticID)
            {
                CSGameManager.Instance._teams[0]._tacticSelected = item;
                break;
            }
        }
    }

    bool OnAITacticItemUpdate(int index, GameObject item)
    {
        if (index >= 3)
            return false;

        item.name = index.ToString();
        item.GetComponent<UIFpsRoundTacticSettingAITacticItem>().Show(_aiTacticsPower[index], CSGameManager.Instance._teams[1]._roundEcoType);
        return true;
    }


    #endregion


    #region Eco
    public void OnECOBtnClick(Button b)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        foreach (var btn in _ecoBtns)
        {
            btn.interactable = true;
        }

        b.interactable = false;

        if (b == _ecoBtns[_ecoBtns.Length - 1])
        {
            OnECOCustomClick();
        }
    }

    public void OnECOCustomClick()
    {
        CSUIBuyWeapon.Instance.OnClose = OnWeaponBuyClose;
        CSUIBuyWeapon.Instance.Show();
    }
    #endregion

    void OnWeaponBuyClose()
    {
        CSUIBuyWeapon.Instance.Apply(ref _ownWeaponList, ref _buyWeaponList);
    }

    void Close()
    {
        for (int i = 0; i < _ecoBtns.Length; i++)
        {
            if (!_ecoBtns[i].interactable)
            {
                switch (i)
                {
                    case 0:         //默认自动
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.auto;
                        break;
                    case 1:         //ECO
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.eco;
                        break;
                    case 2:         //HalfForceBuy
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.halfForceBuy;
                        break;
                    case 3:         //ForceBuy
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.forceBuy;
                        break;
                    case 4:         //FullBuy
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.fullBuy;
                        break;
                    case 5:         //Custom
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.custom;
                        CSUIBuyWeapon.Instance.Apply(ref _ownWeaponList, ref _buyWeaponList);
                        break;
                }
                break;
            }
        }

        Utility.SetActive(this.gameObject, false);
        CSGameManager.Instance._preMatchSetting = false;
        CSGameManager.Instance._bRoundPause = false;

        if (!MobaGame.Exists)
            CSUIFpsSimMain.Instance.UpdateCameraState();
    }
 
}
