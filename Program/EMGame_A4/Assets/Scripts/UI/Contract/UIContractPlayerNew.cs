using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIContractPlayerNew : UIBase
{
    protected UICenter _center;
    protected EMTeamMember _member;
    private ContractPlayerData _playerContractData;
    protected NegotatiationType _negotatiationType;
    protected List<LuaManager.CfgTeamMemberClaim> _cfgTeamMemberClaim;
    protected LuaManager.CfgTeamMemberContractAttitude _cfgTeamMemberContractAttitude;
    private LuaManager.CfgContractAttitude _attitude;

    protected int[] _seasonCount;
    protected long[] _salaryNum, _liquidatedDamage, _signingBonus, _singleGameVictoryBonus, _seasonPromotedBonus;
    protected float _salaryImpressionInfluence;

    private long _transferFee = 0;
    private long _addTransferFee = 0;
    private int _attitudeValue;
    private List<UIContractPlayerItem> _items = new List<UIContractPlayerItem>();

    private bool[] _isNegotiateList;
    private bool _isShowSmile = false;

    private List<UIContractPlayerSmileSelect> _smileList = new List<UIContractPlayerSmileSelect>();

    public UIContractPlayerSmileSelect imageSmile;
    public UITeamMemberHead _head;
    public UIClubIcon _club;
    public Text _value;
    public Text _salary;
    public UITextEffect _talkMessage;
    public Image _attitudeIcon;

    public Text _warning;

    public UIContractPlayerItem _playerRequire;
    public RectTransform _requireMask;
    public RectTransform _scrollView;
    public RectTransform _chancePosition;

    public GameObject _agreePanel, _refusePanel, _negotiatePanel;
    public Text _agreeText, _refuseText, _negotiateText;

    private bool _init;
    public Button _btnOffer;
    public Button _btnCancel;

    public UIScalePanel ui;

    public Dropdown[] _dropDown;//0:Localize 1:Salary 2:TheContractTime 3:LiquidatedDamage 4:SigningBonus 5:SingleGameVictoryBonus 6:SeasonPromotedBonus
    public Text[] _playerAttitude;
    public Image[] _nigotiatePatience;
    public RectTransform[] _smilePosition;
    public Image[] _smileSelect;

    public RectTransform _feeTrans;
    public Text _signFeeText, _transferFeeText, _totalFeeText;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.CONTRACTPLAYER.TITLE"); 
        _center.ShowTime(false);

        _btnOffer.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickOffer);
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickCancel);
        for (int i = 0; i < _smileSelect.Length; i++)
        {
            _smileSelect[i].gameObject.SetActive(false);
        }

        foreach (var item in _dropDown)
        {
            item.onValueChanged.AddListener(OnDropDownValueChange);
        }
    }

    protected override void Update()
    {
        base.Update();
        if (ui.GetComponent<UIScalePanel>()._target.sizeDelta.y == 0)
        {
            _scrollView.anchoredPosition = new Vector3(_scrollView.anchoredPosition.x, -295, 0);
            _scrollView.sizeDelta = new Vector2(_scrollView.sizeDelta.x, 515);
        }
        else if (ui.GetComponent<UIScalePanel>()._target.sizeDelta.y == 85)
        {
            _scrollView.anchoredPosition = new Vector3(_scrollView.anchoredPosition.x, -380, 0);
            _scrollView.sizeDelta = new Vector2(_scrollView.sizeDelta.x, 430);
        }
        else if (ui.GetComponent<UIScalePanel>()._target.sizeDelta.y == 140)
        {
            _scrollView.anchoredPosition = new Vector3(_scrollView.anchoredPosition.x, -445, 0);
            _scrollView.sizeDelta = new Vector2(_scrollView.sizeDelta.x, 365);
        }
        else if (ui.GetComponent<UIScalePanel>()._target.sizeDelta.y == 195)
        {
            _scrollView.anchoredPosition = new Vector3(_scrollView.anchoredPosition.x, -495, 0);
            _scrollView.sizeDelta = new Vector2(_scrollView.sizeDelta.x, 315);
        }
        ShowSmilePosition();
        UpdateShowSmile();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (argument.Length > 0 && argument[0] is EMTeamMember)
        {
            _member = argument[0] as EMTeamMember;
        }
        if (argument.Length > 1)
        {
            _negotatiationType = (NegotatiationType)Enum.Parse(typeof(NegotatiationType), argument[1].ToString());
        }
        else
        {
            _negotatiationType = NegotatiationType.NewPlayer;
        }
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _member._data.id);

        ResetFeeItemGroup();

        bool clear = _member.Knowledge == 1;
        if (_member.CurrentContract != null)
        {
            if (clear)
            {
                DateTime e = _member.CurrentContract.EndDate;
                string salaryAndLimit = Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.SALARYUNTIL");
                salaryAndLimit = string.Format(salaryAndLimit, Utility.GetMoneyWithSymbol(_member.CurrentContract.salary, GameConst.CurrencyType(), false), GameConst.CurrentTimeFormat(e));
                _salary.text = salaryAndLimit;
                _value.text = Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.PLAYERVALUE") + " " + Utility.GetMoneyWithSymbol(_member.PlayerValue, GameConst.CurrencyType(), false);
            }
            else
            {
                _salary.text = Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.UNKNOWNCONTRACT");
                _value.text = Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.PLAYERVALUE") + " " + Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.UNKNOWN");
            }
        }
        else
        {
            _salary.text = Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.FREEAGENT");
            if (clear)
            {
                _value.text = Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.PLAYERVALUE") + " " + Utility.GetMoneyWithSymbol(_member.PlayerValue, GameConst.CurrencyType(), false);
            }
            else
            {
                _salary.text = "";
                _value.text = Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.PLAYERVALUE") + " " + Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.UNKNOWN");
            }
        }

        _cfgTeamMemberClaim = new List<LuaManager.CfgTeamMemberClaim>();
        _cfgTeamMemberContractAttitude = LuaManager.Instance.GetTeamMemberContractClauseAttitude(_member._data.contractAttitude);

        for (int i = 0; i < _member._data.TeamClaim.Length; i++)
        {
            _cfgTeamMemberClaim.Add(LuaManager.Instance.GetTeamMemberClaim(_member._data.TeamClaim[i]));
        }

        for (int i = 0; i < _dropDown.Length; i++)
        {
            _playerAttitude[i].text = Language.Instance.GetText(_member.ContractClaimClear ? _cfgTeamMemberContractAttitude.attitude[i] : "STRINGS.UI.CONTRACTPLAYER.UNKNOWN");
        }

        //更新下拉按钮的数值
        for (int i = 0; i < _dropDown.Length; i++)
        {
            if (_member._attitudeValue[i].Count <= 0)
            {
                _dropDown[i].value = 0;
            }
            else
            {
                for (int j = 0; j < _member._attitudeValue[i].Count; j++)
                {
                    _dropDown[i].value = _member._attitudeValue[i][j];
                }
            }
        }

        _negotiatePanel.SetActive(false);
        _agreePanel.SetActive(false);
        _refusePanel.SetActive(false);

        ResetPanel();
        ChancePosition();

        Localize();
        Salary();
        TheContractTime();
        LiquidatedDamage();
        SigningBonus();
        SingleGameVictoryBonus();
        SeasonPromotedBonus();

        _head.Show(_member);
        _club.ShowIcon(_member.GetClub());

        _attitudeValue = 0;
        for (int i = 0; i < _nigotiatePatience.Length; i++)
        {
            _nigotiatePatience[i].color = new Vector4(134f / 255, 135f / 255, 142f / 255, 1);
        }
        for (int i = 0; i < _member._data.patience; i++)
        {
            if (_member.patienceCurrent == _member._data.patience)
            {
                _nigotiatePatience[i].color = new Vector4(134f / 255, 135f / 255, 142f / 255, 1);
            }
            if (_member.patienceCurrent < _member._data.patience)
            {
                for (int j = 0; j < _member._data.patience - _member.patienceCurrent; j++)
                {
                    _nigotiatePatience[j].color = new Vector4(216f / 255, 0, 0, 1);
                }
            }
        }
        IsNegotiate();
        CreatRequireItem();

        for (int i = 0; i < _smileSelect.Length; i++)
        {
            _smileSelect[i].gameObject.SetActive(false);
        }
        for (int i = 0; i < _dropDown.Length; i++)
        {
            if (_member._attitudeValue[i].Count > 0)
            {
                _isShowSmile = true;
            }
            else
            {
                _isShowSmile = false;
            }
        }

        if (_isShowSmile)
        {
            ShowSmile();
        }

        PayFeeWarning();
    }

    void SelectValue()
    {
        for (int i = 0; i < _dropDown.Length; i++)
        {
            _member._attitudeValue[i].Add(_dropDown[i].value);
        }
        ShowSmile();
        _isShowSmile = true;
    }

    void ShowSmile()
    {
        for (int i = 0; i < _smileSelect.Length; i++)
        {          
            if (_cfgTeamMemberContractAttitude.satisfaction[i][_member._attitudeValue[i].Count - 1] > 0)
            {
                _smileSelect[i].sprite = ResourceManager.FindSprite("UI/common", "face_1"); ;
            }
            else if (_cfgTeamMemberContractAttitude.satisfaction[i][_member._attitudeValue[i].Count - 1] < 0)
            {
                _smileSelect[i].sprite = ResourceManager.FindSprite("UI/common", "face_3");
            }
            else
            {
                _smileSelect[i].sprite = ResourceManager.FindSprite("UI/common", "face_2");
            }
        }
        for (int i = 0; i < _smileSelect.Length; i++)
        {
            _smileSelect[i].gameObject.SetActive(true);
        }
    }

   public void UpdateShowSmile()
    {
        if (_isShowSmile)
        {
            for (int i = 0; i < _dropDown.Length; i++)
            {
                for (int j = 0; j < _member._attitudeValue[i].Count; j++)
                {
                    if (_dropDown[i].value == _member._attitudeValue[i][j])
                    {
                        if (_cfgTeamMemberContractAttitude.satisfaction[i][_member._attitudeValue[i][j]] > 0)
                        {
                            _smileSelect[i].sprite = ResourceManager.FindSprite("UI/common", "face_1"); ;
                        }
                        else if (_cfgTeamMemberContractAttitude.satisfaction[i][_member._attitudeValue[i][j]] < 0)
                        {
                            _smileSelect[i].sprite = ResourceManager.FindSprite("UI/common", "face_3");
                        }
                        else
                        {
                            _smileSelect[i].sprite = ResourceManager.FindSprite("UI/common", "face_2");
                        }
                        _smileSelect[i].gameObject.SetActive(true);
                        break;
                    }
                    else
                    {
                        _smileSelect[i].gameObject.SetActive(false);
                    }
                }          
            }
        }
    }

    void ShowSmilePosition()
    {
        for (int i = 0; i < _smileList.Count; i++)
        {
            DestroyImmediate(_smileList[i].gameObject);
        }
        _smileList.Clear();

        for (int i = 0; i < _dropDown.Length; i++)
        {
            for (int j = 0; j < _member._attitudeValue[i].Count; j++)
            {
                UIContractPlayerSmileSelect go = Instantiate(imageSmile);
                go.transform.SetParent(_smilePosition[i].transform);
                go.transform.localPosition = new Vector3(230, -17 + _member._attitudeValue[i][j] * -32, 0);
                go.transform.localScale = Vector3.one;
                go.transform.gameObject.SetActive(true);
                _smileList.Add(go);
                go.Show(_cfgTeamMemberContractAttitude.satisfaction[i][_member._attitudeValue[i][j]]);
            }
        }
    }

    #region  ItemGroup

    void Localize()
    {
        Dropdown.OptionDataList dropDown = new Dropdown.OptionDataList();
        dropDown.options = new List<Dropdown.OptionData>();

        dropDown.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.MAINFORCE")));
        dropDown.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.SUBSTITUTION")));

        _dropDown[0].ClearOptions();
        _dropDown[0].AddOptions(dropDown.options);
    }
    void Salary()
    {
        Dropdown.OptionDataList dropDown = new Dropdown.OptionDataList();
        dropDown.options = new List<Dropdown.OptionData>();

        int playerImpression =  GameManager.Instance._game._mediaPublicityManager.GetImpression(EMMediaAudience.Player);
        LuaManager.CfgImpressionLevel im = LuaManager.Instance.GetImpressionLevelByValue(playerImpression);
        _salaryImpressionInfluence = (im.salaryAdd - 1f);

        for (int i = 0; i < _salaryNum.Length; i++)
        {
            string temp = Utility.GetMoneyWithSymbolNoFormat(Convert.ToInt64(_salaryNum[i]* im.salaryAdd));
            if(_salaryImpressionInfluence!=0)
            {
                temp += "(" + Utility.GetMoneyWithoutSymbol(Convert.ToInt64(_salaryNum[i]* _salaryImpressionInfluence)) + ")";
            }
            dropDown.options.Add(new Dropdown.OptionData(temp));
        }
        _dropDown[1].ClearOptions();
        _dropDown[1].AddOptions(dropDown.options);
    }
    void TheContractTime()
    {
        Dropdown.OptionDataList dropDown = new Dropdown.OptionDataList();
        dropDown.options = new List<Dropdown.OptionData>();
        for (int i = 0; i < _seasonCount.Length; i++)
        {
            string temp = _seasonCount[i].ToString() + " " + Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.SEASON");
            dropDown.options.Add(new Dropdown.OptionData(temp));
        }
        _dropDown[2].ClearOptions();
        _dropDown[2].AddOptions(dropDown.options);
    }
    void LiquidatedDamage()
    {
        Dropdown.OptionDataList dropDown = new Dropdown.OptionDataList();
        dropDown.options = new List<Dropdown.OptionData>();
        for (int i = 0; i < _liquidatedDamage.Length; i++)
        {
            string temp = Utility.GetMoneyWithSymbolNoFormat(_liquidatedDamage[i]);
            dropDown.options.Add(new Dropdown.OptionData(temp));
        }
        _dropDown[3].ClearOptions();
        _dropDown[3].AddOptions(dropDown.options);
    }
    void SigningBonus()
    {
        Dropdown.OptionDataList dropDown = new Dropdown.OptionDataList();
        dropDown.options = new List<Dropdown.OptionData>();
        for (int i = 0; i < _signingBonus.Length; i++)
        {
            string temp = Utility.GetMoneyWithSymbolNoFormat(_signingBonus[i]);
            dropDown.options.Add(new Dropdown.OptionData(temp));
        }
        _dropDown[4].ClearOptions();
        _dropDown[4].AddOptions(dropDown.options);
    }
    void SingleGameVictoryBonus()
    {
        Dropdown.OptionDataList dropDown = new Dropdown.OptionDataList();
        dropDown.options = new List<Dropdown.OptionData>();
        string s = Utility.GetMoneyWithSymbolNoFormat(_seasonPromotedBonus[0]);
        s = Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.NONEFEE");
        dropDown.options.Add(new Dropdown.OptionData(s));
        for (int i = 1; i < _singleGameVictoryBonus.Length; i++)
        {
            string temp = Utility.GetMoneyWithSymbolNoFormat(_singleGameVictoryBonus[i]);
            dropDown.options.Add(new Dropdown.OptionData(temp));
        }       
        _dropDown[5].ClearOptions();
        _dropDown[5].AddOptions(dropDown.options);
    }
    void SeasonPromotedBonus()
    {
        Dropdown.OptionDataList dropDown = new Dropdown.OptionDataList();
        dropDown.options = new List<Dropdown.OptionData>();

        string s = Utility.GetMoneyWithSymbolNoFormat(_seasonPromotedBonus[0]);
        s = Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.NONEFEE");
        dropDown.options.Add(new Dropdown.OptionData(s));
        for (int i = 1; i < _seasonPromotedBonus.Length; i++)
        {
            string temp = Utility.GetMoneyWithSymbolNoFormat(_seasonPromotedBonus[i]);
            dropDown.options.Add(new Dropdown.OptionData(temp));
        }
        _dropDown[6].ClearOptions();
        _dropDown[6].AddOptions(dropDown.options);
    }

    #endregion

    void ResetPanel()
    {
        if (_cfgTeamMemberClaim.Count > 3)
        {
            ui.GetComponent<UIScalePanel>()._heightShow = 140;
        }
        else if (_cfgTeamMemberClaim.Count > 6)
        {
            ui.GetComponent<UIScalePanel>()._heightShow = 195;
        }
        else
        {
            ui.GetComponent<UIScalePanel>()._heightShow = 85;
        }
        ui.ReSetPanel();
    }

    void CreatRequireItem()
    {
        for (int i = _items.Count - 1; i >= 0; i--)
        {
            DestroyImmediate(_items[i].gameObject);
        }
        _items.Clear();
        for (int i = 0; i < _cfgTeamMemberClaim.Count; i++)
        {
            UIContractPlayerItem go = Instantiate(_playerRequire);
            _items.Add(go);
            go.transform.SetParent(_requireMask.transform);
            go.transform.localPosition = Vector3.zero;
            go.transform.localScale = Vector3.one;
            go.gameObject.SetActive(true);
            go.Show(_cfgTeamMemberClaim[i].GetDesc(_member._data.game,_member._data.nation), _isNegotiateList[i]);//ToDo 一定参数拼出一句话
        }
    }

    void IsNegotiate(NegotiateContractResponseType type = NegotiateContractResponseType.NONE)
    {
        _isNegotiateList = new bool[_cfgTeamMemberClaim.Count];
        for (int i = 0; i < _cfgTeamMemberClaim.Count; i++)
        {
            _isNegotiateList[i] = EMTeamMember.IsClaimAchieve(_member, GameManager.Instance._game.GetPlayerTeam(), _cfgTeamMemberClaim[i]);
        }

        NegotiateContractResponseType responseType = type == NegotiateContractResponseType.NONE ? _member.GetContractResponse(_negotatiationType) : type;
        string[] attitude = LuaManager.Instance.GetContractResponseAttitude(responseType);

        if (!_member.IsContractInterested(responseType))
        {
            for (int i = 0; i < _dropDown.Length; i++)
            {
                _dropDown[i].GetComponent<Dropdown>().interactable = false;
            }
            _btnOffer.interactable = false;
        }
        else
        {
            for (int i = 0; i < _dropDown.Length; i++)
            {
                _dropDown[i].GetComponent<Dropdown>().interactable = true;
            }
            _btnOffer.interactable = true;
        }

        _btnOffer.GetComponentInChildren<Text>().ShowText("STRINGS.UI.CONTRACTPLAYER.OFFER");
        _attitudeIcon.sprite = ResourceManager.FindSprite("UI/common", attitude[1]);

        _talkMessage._textStr = Language.Instance.GetText(attitude[0]);
        _talkMessage.ShowTypingEffect();
    }

    void PayFeeWarning()
    {
        _warning.gameObject.SetActive(false);
        long totalFee = _salaryNum[_dropDown[1].value] * 6 + _singleGameVictoryBonus[_dropDown[5].value] + _seasonPromotedBonus[_dropDown[6].value];
        totalFee = totalFee / 6 * (7 - GameManager.Instance._game.CurrentDate.Month % 6);
        totalFee += _signingBonus[_dropDown[4].value] + _transferFee;
        foreach (var m in GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember())
        {
            totalFee += m.CurrentContract.GetMaxFeeForThisSeason();
        }
        if (totalFee > GameManager.Instance._game._finance.CirculatingFund)
        {
            _warning.gameObject.SetActive(true);
            _feeTrans.anchoredPosition = new Vector2(_feeTrans.anchoredPosition.x, -394);
        }
        else
        {
            _warning.gameObject.SetActive(false);
            _feeTrans.anchoredPosition = new Vector2(_feeTrans.anchoredPosition.x, -405.4f);
        }

        _transferFeeText.text = Utility.GetMoneyWithSymbol(_transferFee, GameConst.CurrencyType(), false);
        if(_addTransferFee!=0)
        {
            _transferFeeText.text += "(" + _addTransferFee.ToString() + ")";
            if (_transferFeeText.gameObject.GetComponent<UIHintCustom>() == null)
                _transferFeeText.gameObject.AddComponent<UIHintCustom>();

            _transferFeeText.gameObject.GetComponent<UIHintCustom>()._content = Language.Instance.GetText("STRINGS.UI.BUSINESS.INFLUENCE_PLAYER") + "(" + _addTransferFee.ToString() + ")";
        }
        else
        {
            if (_transferFeeText.gameObject.GetComponent<UIHintCustom>() != null)
                _transferFeeText.gameObject.GetComponent<UIHintCustom>()._content = "";
        }

        _signFeeText.text = Utility.GetMoneyWithSymbol(_signingBonus[_dropDown[4].value], GameConst.CurrencyType(), false);
        _totalFeeText.text = Utility.GetMoneyWithSymbol(_signingBonus[_dropDown[4].value] + _transferFee, GameConst.CurrencyType(), false);

        long fee = _signingBonus[_dropDown[4].value] + _transferFee;
        if (fee == 0 || fee <= GameManager.Instance._game._finance.CirculatingFund)
        {
            if (_dropDown[0].interactable)
                _btnOffer.interactable = true;
            _btnOffer.GetComponentInChildren<Text>().ShowText("STRINGS.UI.CONTRACTPLAYER.OFFER");
        }
        else
        {
            _btnOffer.interactable = false;
            _btnOffer.GetComponentInChildren<Text>().ShowText("STRINGS.UI.CONTRACTPLAYER.MONEYNOTENOUGHPAYSIGN");
        }

        if (_negotatiationType == NegotatiationType.NewPlayer && GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember().Count >= EMClub.GetPlayerNumber()) //已满员,只可查看
        {
            _btnOffer.interactable = false;
            _btnOffer.GetComponentInChildren<Text>().ShowText("STRINGS.UI.CONTRACTPLAYER.TEAMISFULL");
        }
    }

    void ResetFeeItemGroup()
    {
        long baseSalary = EMDataFunctionTeamMember.GetExpectSalary(_member);
        _salaryNum = new long[LuaManager.Instance.GetContractSelection(0).Length];
        for (int i = 0; i < _salaryNum.Length; i++)
        {
            _salaryNum[i] = Convert.ToInt64(LuaManager.Instance.GetContractSelection(0)[i] * baseSalary);
        }
        _seasonCount = new int[LuaManager.Instance.GetContractSelection(1).Length];
        for (int i = 0; i < _seasonCount.Length; i++)
        {
            _seasonCount[i] = (int)LuaManager.Instance.GetContractSelection(1)[i];
        }
        _liquidatedDamage = new long[LuaManager.Instance.GetContractSelection(2).Length];
        for (int i = 0; i < _liquidatedDamage.Length; i++)
        {
            _liquidatedDamage[i] = Convert.ToInt64(LuaManager.Instance.GetContractSelection(2)[i] * baseSalary);
        }
        _signingBonus = new long[LuaManager.Instance.GetContractSelection(3).Length];
        for (int i = 0; i < _signingBonus.Length; i++)
        {
            if (i == 0 && _member.IsSpecialFreeMember())
                _signingBonus[i] = 0;
            else
                _signingBonus[i] = Convert.ToInt64(LuaManager.Instance.GetContractSelection(3)[i] * baseSalary);
        }
        _singleGameVictoryBonus = new long[LuaManager.Instance.GetContractSelection(4).Length];
        for (int i = 0; i < _singleGameVictoryBonus.Length; i++)
        {
            _singleGameVictoryBonus[i] = Convert.ToInt64(LuaManager.Instance.GetContractSelection(4)[i] * baseSalary);
        }
        _seasonPromotedBonus = new long[LuaManager.Instance.GetContractSelection(5).Length];
        for (int i = 0; i < _seasonPromotedBonus.Length; i++)
        {
            _seasonPromotedBonus[i] = Convert.ToInt64(LuaManager.Instance.GetContractSelection(5)[i] * baseSalary);
        }
        if (!_member.IsFreeAgent() && _negotatiationType == NegotatiationType.NewPlayer) //非自由选手有转会费
        {
            _transferFee = (long)(_member.TransactionFee); //转会费
            int playerImpression = GameManager.Instance._game._mediaPublicityManager.GetImpression(EMMediaAudience.Player);
            LuaManager.CfgImpressionLevel im = LuaManager.Instance.GetImpressionLevelByValue(playerImpression);
            _addTransferFee =(long) (_transferFee * (im.transferAdd - 1f)); //转会费 好感度影响
            _transferFee += _addTransferFee;
        }
        else
        {
            _transferFee = 0;
            _addTransferFee = 0;
        }
    }

    void ChancePosition()
    {
        for (int i = 0; i < _chancePosition.transform.childCount; i++)
        {
            _chancePosition.transform.GetChild(i).gameObject.SetActive(false);
        }       
        for (int i = 0; i < _member._data.patience; i++)
        {
            _chancePosition.transform.GetChild(i).gameObject.SetActive(true);
        }
        if (_member._data.patience == 3)
        {
            _chancePosition.anchoredPosition = Vector3.zero;
        }
        else if (_member._data.patience == 2)
        {
            _chancePosition.anchoredPosition = new Vector3(23, 0, 0);
        }
        else
        {
            _chancePosition.anchoredPosition = new Vector3(50, 0, 0);
        }
    }

    void ChanceColor()
    {
        for (int i = 0; i <= _member._data.patience - _member.patienceCurrent; i++)
        {
            _nigotiatePatience[i].color = new Vector4(216f / 255, 0, 0, 1);          
        }
        _member.ConsumeContractPatience();
    }

    private float _deltaTime = 0.4f;

    IEnumerator Negotiate()
    {
        _negotiatePanel.SetActive(true);
        _negotiateText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.NEGOTIATING"), _member._data.nickName) + ".";
        yield return new WaitForSeconds(_deltaTime);
        _negotiateText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.NEGOTIATING"), _member._data.nickName) + "..";
        yield return new WaitForSeconds(_deltaTime);
        _negotiateText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.NEGOTIATING"), _member._data.nickName) + "...";
        yield return new WaitForSeconds(_deltaTime);
        _negotiateText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.NEGOTIATING"), _member._data.nickName) + "....";
        yield return new WaitForSeconds(_deltaTime);
        _negotiateText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.NEGOTIATING"), _member._data.nickName) + ".....";
        yield return new WaitForSeconds(_deltaTime);
        _negotiateText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.NEGOTIATING"), _member._data.nickName) + "......";
        yield return new WaitForSeconds(_deltaTime);

        _attitudeValue = 0;
        for (int i = 0; i < _dropDown.Length; i++)
        {
            _attitudeValue += _cfgTeamMemberContractAttitude.satisfaction[i][_dropDown[i].value];
        }

        _negotiatePanel.SetActive(false);

        if (_attitudeValue > 0)
        {
            _agreePanel.SetActive(true);
            _agreeText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.ACCEPTOFFER"), _member._data.nickName);
            IsNegotiate(NegotiateContractResponseType.Success);
        }
        else
        {
            _refusePanel.SetActive(true);
            _refuseText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.REFUSEOFFER"), _member._data.nickName);
            if (_member.patienceCurrent - 1 > 0)
                IsNegotiate(NegotiateContractResponseType.Failed);
            else
                IsNegotiate(NegotiateContractResponseType.NoPatience);
        }

    }

    public void ConfirmRefuse()
    {
        ChanceColor();
        SelectValue();
        _refusePanel.SetActive(false);
    }

    public void Transfer()
    {
        _agreePanel.SetActive(false);
        TransactionItem item = new TransactionItem();
        item.title = _member._data.nickName + "-" + Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.SIGNONFEE");
        item.cost = -_playerContractData.signOnFee;

        TransactionItem item2 = new TransactionItem();
        item2.title = _member._data.nickName + "-" + Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.TRANSFERFEE");
        item2.cost = -_transferFee;

        List<TransactionItem> items = new List<TransactionItem>();
        items.Add(item);
        items.Add(item2);

        UIManager.Instance.Command(UIOperation.Show, UIModelName.FinanceExpense, UIManager.CanvasType.top, items, new UIFinanceExpense.UIFinanceExpenseCallBack(SignPlayer));
    }

    private void SignPlayer(UIDialogBtnStat stat)
    {
        if (UIDialogBtnStat.ok == stat)
        {
            long totalFee = _playerContractData.signOnFee + _transferFee;
            if (_transferFee > 0)
            {
                GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, _member._data.nickName, -_transferFee, TransactionItem.ExpensesType.TransferExpenses);
            }
            if (_playerContractData.signOnFee != 0)
            {
                GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, _member._data.nickName, -_playerContractData.signOnFee, TransactionItem.ExpensesType.Contract);
            }

            if (_negotatiationType == NegotatiationType.NewPlayer)
            {
                if (_member.IsFreeAgent())
                {
                    GameManager.Instance._game._achivementManager.SignFreeMember();
                    GameManager.Instance._achivementManager_Wegame.AddAchievement("achivement006", 1);
                }
                _member.TransferToTeam(GameManager.Instance._game.GetPlayerTeam()._data.id, _playerContractData.seasons, true, Convert.ToInt32(totalFee), _playerContractData);
            }
            else
            {
                _member.NewContractPlayer(_playerContractData.seasons, _playerContractData);
            }
            UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _member._data.id);
            UIManager.Instance.RefreshActiveUI();
            BtnClose();
        }
        else
        {
            _member.CanceledNegotiation();
            ChanceColor();
            SelectValue();
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "STRINGS.UI.CONTRACTPLAYER.TRANSACTIONFAILED", "STRINGS.UI.CONTRACTPLAYER.FAILTOFULFILLOFFER", UIDialogBtnStat.ok, null);

        }

        (UIManager.Instance.GetUI(UIModelName.Transfer, UIManager.CanvasType.normal) as UITransfer)._market.ShowSearchResualt();
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.ContractPlayer, UIManager.CanvasType.normal);
    }

    void OnClickOffer()
    {
        StartCoroutine(Negotiate());
        _playerContractData = new ContractPlayerData();
        _playerContractData.teamId = GameManager.Instance._game.GetPlayerTeam()._data.id;
        _playerContractData.memberId = _member._data.id;

        _playerContractData.lineUpType = (TeamLineupType) _dropDown[0].value;
        _playerContractData.salary = Convert.ToInt64(_salaryNum[_dropDown[1].value]*(1f+ _salaryImpressionInfluence));
        _playerContractData.seasons = _seasonCount[_dropDown[2].value];
        _playerContractData.penalty = _liquidatedDamage[_dropDown[3].value];
        _playerContractData.signOnFee = _signingBonus[_dropDown[4].value];
        _playerContractData.matchBonus = _singleGameVictoryBonus[_dropDown[5].value];
        _playerContractData.seasonBonus = _seasonPromotedBonus[_dropDown[6].value];
    }

    void OnClickCancel()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.ContractPlayer, UIManager.CanvasType.normal);
    }

    void OnDropDownValueChange(int value)
    {
        PayFeeWarning();

        if(_dropDown[1].captionText.GetComponent<UIHintCustom>()==null)
        {
            _dropDown[1].captionText.gameObject.AddComponent<UIHintCustom>();
        }

        long money = _salaryNum[_dropDown[1].value]; 
        if (_salaryImpressionInfluence != 0)
        {
            string hint = "(" + Utility.GetMoneyWithoutSymbol(Convert.ToInt64(money * _salaryImpressionInfluence)) + ")";
            _dropDown[1].captionText.GetComponent<UIHintCustom>()._content = Language.Instance.GetText("STRINGS.UI.BUSINESS.INFLUENCE_PLAYER") + hint;
        }
        else
        {
            _dropDown[1].captionText.GetComponent<UIHintCustom>()._content = "";
        }
    }
}
