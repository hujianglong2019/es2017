using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIContractStaff : UIBase
{
    #region
    protected UICenter _center;
    protected EMStaff _staff;
    private ContractPlayerData _staffData;
    protected List<LuaManager.CfgTeamMemberClaim> _cfgTeamMemberClaim;
    protected LuaManager.CfgTeamMemberContractAttitude _cfgTeamMemberContractAttitude;

    protected int[] _seasonCount;
    protected long[] _salaryNum, _liquidatedDamage;

    private int _attitudeValue;
    private List<UIContractPlayerItem> _items = new List<UIContractPlayerItem>();
    private bool[] _isNegotiateList;
    private bool _isShowSmile = false;
    private List<UIContractPlayerSmileSelect> _smileList = new List<UIContractPlayerSmileSelect>();

    public UIContractPlayerSmileSelect imageSmile;
    public UIStaffHead _head;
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

    public Button _btnOffer;
    public Button _btnCancel;

    public UIScalePanel ui;

    public Dropdown[] _dropDown;//0:Salary 1:TheContractTime 2:LiquidatedDamage
    public Text[] _playerAttitude;
    public Image[] _nigotiatePatience;
    public RectTransform[] _smilePosition;
    public Image[] _smileSelect;

    private NegotatiationType _negotatiationType;
    #endregion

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
        if (argument.Length > 0)
        {
            _staff = GameManager.Instance._game.GetStaff(Convert.ToInt32(argument[0]));
        }
        if(argument.Length > 1)
        {
            _negotatiationType = (NegotatiationType)(Enum.Parse(typeof(NegotatiationType), argument[1].ToString()));
        }

        _cfgTeamMemberClaim = new List<LuaManager.CfgTeamMemberClaim>();
        _cfgTeamMemberContractAttitude = LuaManager.Instance.GetStaffContractClauseAttitude(_staff._data.contractAttitude);

        for (int i = 0; i < _staff._data.teamClaim.Length; i++)
        {
            _cfgTeamMemberClaim.Add(LuaManager.Instance.GetTeamMemberClaim(_staff._data.teamClaim[i]));
        }

        for (int i = 0; i < _dropDown.Length; i++)
        {
            _playerAttitude[i].text = Language.Instance.GetText(_cfgTeamMemberContractAttitude.attitude[i]);

        }

        for (int i = 0; i < _dropDown.Length; i++)
        {
            if (_staff._attitudeValue[i].Count <= 0)
            {
                _dropDown[i].value = 0;
            }
            else
            {
                for (int j = 0; j < _staff._attitudeValue[i].Count; j++)
                {
                    _dropDown[i].value = _staff._attitudeValue[i][j];
                }
            }
        }

        _negotiatePanel.SetActive(false);
        _agreePanel.SetActive(false);
        _refusePanel.SetActive(false);

        ResetFeeItemGroup();
        ResetPanel();
        ChancePosition();

        Salary();
        TheContractTime();
        LiquidatedDamage();

        PayFeeWarning();
        ContractItem();

        _attitudeValue = 0;
        for (int i = 0; i < _nigotiatePatience.Length; i++)
        {
            _nigotiatePatience[i].color = new Vector4(134f / 255, 135f / 255, 142f / 255, 1);
        }
        for (int i = 0; i < _staff._data.patience; i++)
        {
            if (_staff._data.patienceCurrent == _staff._data.patience)
            {
                _nigotiatePatience[i].color = new Vector4(134f / 255, 135f / 255, 142f / 255, 1);
            }
            if (_staff._data.patienceCurrent < _staff._data.patience)
            {
                for (int j = 0; j < _staff._data.patience - _staff._data.patienceCurrent; j++)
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
            if (_staff._attitudeValue[i].Count > 0)
            {
                _isShowSmile = true;
                ShowSmile();
            }
            else
            {
                _isShowSmile = false;
            }
        }
      
    }

    void SelectValue()
    {
        for (int i = 0; i < _dropDown.Length; i++)
        {
            _staff._attitudeValue[i].Add(_dropDown[i].value);
        }
        ShowSmile();
        _isShowSmile = true;
    }

    void ShowSmile()
    {
        for (int i = 0; i < _smileSelect.Length; i++)
        {
            if (_cfgTeamMemberContractAttitude.satisfaction[i][_staff._attitudeValue[i].Count - 1] > 0)
            {
                _smileSelect[i].sprite = ResourceManager.FindSprite("UI/common", "face_1"); ;
            }
            else if (_cfgTeamMemberContractAttitude.satisfaction[i][_staff._attitudeValue[i].Count - 1] < 0)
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
                for (int j = 0; j < _staff._attitudeValue[i].Count; j++)
                {
                    if (_dropDown[i].value == _staff._attitudeValue[i][j])
                    {
                        if (_cfgTeamMemberContractAttitude.satisfaction[i][_staff._attitudeValue[i][j]] > 0)
                        {
                            _smileSelect[i].sprite = ResourceManager.FindSprite("UI/common", "face_1"); ;
                        }
                        else if (_cfgTeamMemberContractAttitude.satisfaction[i][_staff._attitudeValue[i][j]] < 0)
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
            for (int j = 0; j < _staff._attitudeValue[i].Count; j++)
            {
                UIContractPlayerSmileSelect go = Instantiate(imageSmile);
                go.transform.SetParent(_smilePosition[i].transform);
                go.transform.localPosition = new Vector3(230, -17 + _staff._attitudeValue[i][j] * -32, 0);
                go.transform.localScale = Vector3.one;
                go.transform.gameObject.SetActive(true);
                _smileList.Add(go);
                go.Show(_cfgTeamMemberContractAttitude.satisfaction[i][_staff._attitudeValue[i][j]]);
            }
        }
    }

    #region  ItemGroup

    void Salary()
    {
        Dropdown.OptionDataList dropDown = new Dropdown.OptionDataList();
        dropDown.options = new List<Dropdown.OptionData>();
        for (int i = 0; i < _salaryNum.Length; i++)
        {
            string temp = Utility.GetMoneyWithSymbolNoFormat(_salaryNum[i]);
            dropDown.options.Add(new Dropdown.OptionData(temp));
        }
        _dropDown[0].ClearOptions();
        _dropDown[0].AddOptions(dropDown.options);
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
        _dropDown[1].ClearOptions();
        _dropDown[1].AddOptions(dropDown.options);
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
        _dropDown[2].ClearOptions();
        _dropDown[2].AddOptions(dropDown.options);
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
            go.Show(_cfgTeamMemberClaim[i].GetDesc(),_isNegotiateList[i]);//ToDo 一定参数拼出一句话
        }
    }

    void IsNegotiate(NegotiateContractResponseType type = NegotiateContractResponseType.NONE)
    {
        _isNegotiateList = new bool[_cfgTeamMemberClaim.Count];
        for (int i = 0; i < _cfgTeamMemberClaim.Count; i++)
        {
            _isNegotiateList[i] = EMTeamMember.IsClaimAchieve(null, GameManager.Instance._game.GetPlayerTeam(), _cfgTeamMemberClaim[i]);
        }

        NegotiateContractResponseType response = type == NegotiateContractResponseType.NONE ? _staff.GetContractResponse(_negotatiationType) : type;
        string[] attitude = LuaManager.Instance.GetContractResponseAttitude(response);

        if (!_staff.IsContractInterested(response))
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
        _attitudeIcon.sprite = ResourceManager.FindSprite("UI/common", attitude[1]);

        _talkMessage._textStr = Language.Instance.GetText(attitude[0]);
        _talkMessage.ShowTypingEffect();
    }

    void PayFeeWarning()
    {
        _warning.gameObject.SetActive(false);
        long totalFee = _salaryNum[_dropDown[1].value];
        totalFee = totalFee / 6 * (7 - GameManager.Instance._game.CurrentDate.Month % 6);

        foreach (var m in GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember())
        {
            totalFee += m.CurrentContract.GetMaxFeeForThisSeason();
        }
        if (totalFee > GameManager.Instance._game._finance.CirculatingFund)
        {
            _warning.gameObject.SetActive(true);
        }
        else
        {
            _warning.gameObject.SetActive(false);
        }
    }

    void ResetFeeItemGroup()
    {
        _salaryNum = new long[LuaManager.Instance.GetContractSelection(0).Length];
        for (int i = 0; i < _salaryNum.Length; i++)
        {
            _salaryNum[i] = Convert.ToInt64(LuaManager.Instance.GetContractSelection(0)[i] * _staff._data.salary);
        }
        _seasonCount = new int[LuaManager.Instance.GetContractSelection(1).Length];
        for (int i = 0; i < _seasonCount.Length; i++)
        {
            _seasonCount[i] = (int)LuaManager.Instance.GetContractSelection(1)[i];
        }
        _liquidatedDamage = new long[LuaManager.Instance.GetContractSelection(2).Length];
        for (int i = 0; i < _liquidatedDamage.Length; i++)
        {
            _liquidatedDamage[i] = Convert.ToInt64(LuaManager.Instance.GetContractSelection(2)[i] * _staff._data.salary);
        }     
    }

    void RefreshAttitude(bool agree)
    {
        //_attitude = _member.AttitudeToContract(_playerContractData, _member._data.IsSpecialFreeMember());

        //_attitudeIcon.sprite = ResourceManager.FindSprite("UI/Common", _attitude.icon);
        //_talkMessage._textStr = Language.Instance.GetText(_attitude.conversation[Utility.Random(GameManager.Instance._random, 0, _attitude.conversation.Length)]);
        //_talkMessage.ShowTypingEffect();
    }

    void ChancePosition()
    {
        for (int i = 0; i < _chancePosition.transform.childCount; i++)
        {
            _chancePosition.transform.GetChild(i).gameObject.SetActive(false);
        }       
        for (int i = 0; i < _staff._data.patience; i++)
        {
            _chancePosition.transform.GetChild(i).gameObject.SetActive(true);
        }
        if (_staff._data.patience == 3)
        {
            _chancePosition.anchoredPosition = Vector3.zero;
        }
        else if (_staff._data.patience == 2)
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
        for (int i = 0; i <= _staff._data.patience - _staff._data.patienceCurrent; i++)
        {
            _nigotiatePatience[i].color = new Vector4(216f / 255, 0, 0, 1);          
        }
        _staff._data.ConsumeContractPatience();
    }

    private float _deltaTime = 0.4f;

    IEnumerator Negotiate()
    {
        _negotiatePanel.SetActive(true);
        _negotiateText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.NEGOTIATING"), _staff._data.name) + ".";
        yield return new WaitForSeconds(_deltaTime);
        _negotiateText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.NEGOTIATING"), _staff._data.name) + "..";
        yield return new WaitForSeconds(_deltaTime);
        _negotiateText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.NEGOTIATING"), _staff._data.name) + "...";
        yield return new WaitForSeconds(_deltaTime);
        _negotiateText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.NEGOTIATING"), _staff._data.name) + "....";
        yield return new WaitForSeconds(_deltaTime);
        _negotiateText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.NEGOTIATING"), _staff._data.name) + ".....";
        yield return new WaitForSeconds(_deltaTime);
        _negotiateText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.NEGOTIATING"), _staff._data.name) + "......";
        yield return new WaitForSeconds(_deltaTime);

        _attitudeValue = 0;
        for (int i = 0; i < _dropDown.Length; i++)
        {
            _attitudeValue += _cfgTeamMemberContractAttitude.satisfaction[i][_dropDown[i].value];
        }

        RefreshAttitude(_attitudeValue > 0);
        _negotiatePanel.SetActive(false);

        if (_attitudeValue > 0)
        {
            _agreePanel.SetActive(true);
            _agreeText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.ACCEPTOFFER"), _staff._data.name);

            if(_negotatiationType == NegotatiationType.NewPlayer)
                GameManager.Instance._game._emailManager.SendStaffJoined(_staff);
            else
                GameManager.Instance._game._emailManager.SendStaffRenewed(_staff);
            _staff.SignUp(GameManager.Instance._game.GetPlayerTeam()._data.id, _staffData.seasons, _staffData);
            IsNegotiate(NegotiateContractResponseType.Success);
        }
        else
        {
            _refusePanel.SetActive(true);
            _refuseText.text = string.Format(Language.Instance.GetText("STRINGS.UI.CONTRACTPLAYER.REFUSEOFFER"), _staff._data.name);
            if(_staff._data.patienceCurrent - 1 > 0)
                IsNegotiate(NegotiateContractResponseType.Failed);
            else
                IsNegotiate(NegotiateContractResponseType.NoPatience);
        }
    }

    public void ContractItem()
    {
        _value.text = Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.PLAYERVALUE") + " " + Utility.GetMoneyWithSymbol(_staff._data.value, GameConst.CurrencyType(), false);
        if (!GameManager.Instance._game._staffManager.StaffIsRecruited(_staff._data.id)) //自由
        {
            _head.Show(this._staff);
            _club.gameObject.SetActive(false);
            _salary.gameObject.SetActive(false);
        }
        else //已签约
        {
            _head.Show(this._staff);
            _club.gameObject.SetActive(true);
            _salary.gameObject.SetActive(true);
            _salary.text = "";
            _club.ShowIcon(GameManager.Instance._game.GetClub(_staff._data.clubID));

            string salaryAndLimit = Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.SALARYUNTIL");
            salaryAndLimit = string.Format(salaryAndLimit, Utility.GetMoneyWithSymbol(_staff.CurrentContract.salary, GameConst.CurrencyType(), false), GameConst.CurrentTimeFormat(_staff.CurrentContract.EndDate));
            if (_staff.LastContract != _staff.CurrentContract) //已续约过
            {
                salaryAndLimit += " (" + Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.CONTRACTEXTENDED") + " " + GameConst.CurrentTimeFormat(_staff.LastContract.EndDate) + ")";
            }
            else //未续约过
            {
                if ((_staff.CurrentContract.EndDate - GameManager.Instance._game.CurrentDate).Days <= 90)
                {
                    _salary.gameObject.SetActive(true);
                }
            }
            _salary.text = salaryAndLimit;
        }
    }

    public void ConfirmRefuse()
    {
        ChanceColor();
        SelectValue();
        if (_staff._data.patienceCurrent == 0)
        {
            BtnClose();
        }
        _refusePanel.SetActive(false);
    }

    public void Transfer()
    {
        _agreePanel.SetActive(false);
        BtnClose();
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.StaffNegotiate, UIManager.CanvasType.normal);
    }

    void OnClickOffer()
    {
        _staffData = new ContractPlayerData();
        _staffData.teamId = GameManager.Instance._game.GetPlayerTeam()._data.id;
        _staffData.memberId = _staff._data.id;

        _staffData.salary = _salaryNum[_dropDown[0].value];
        _staffData.seasons = _seasonCount[_dropDown[1].value];
        _staffData.penalty = _liquidatedDamage[_dropDown[2].value];
        StartCoroutine(Negotiate());
    }
    
    void OnClickCancel()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.StaffNegotiate, UIManager.CanvasType.normal);
    }
}
