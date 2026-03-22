using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class UICommunicationMoneyItemSelect : UIBase
{
    public Text _moneyText;
    public Dropdown _dropdownAdd, _dropdownReduce;
    public long[] _addAmount, _reduceAmount;
    public Button _btnAdd, _btnReduce;
    private long _money;
    private long _clubMoney;
    public CanvasGroup _canvasGroup;

    public Text _warning;
    public UICommunicationTradeItemMoney _tradeMoney;
    public Button _btnConfirm;
    public Button _btnCancel;

    private int _team1Id;
    private int _team2Id;
    private List<UICommunicationTrade.TradeData> _tradeList;
    UICommunicationTrade.TradeData _data;

    protected override void Awake()
    {
        base.Awake();

        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Confirm);
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);

        _btnAdd.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, AddMoney);
        _btnReduce.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ReduceMoney);
    }
 
    void Confirm()
    {
        _data.money = _money;

        (UIManager.Instance.GetUI(UIModelName.CommunicationTrade) as UICommunicationTrade).AddToTradeList(_data);

        Close();
    }

    void Close()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.CommunicationMoneyItemSelect, UIManager.CanvasType.top);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _money = 0;
        _team1Id = int.Parse(argument[0].ToString());
        _team2Id = int.Parse(argument[1].ToString());
        _tradeList = argument[2] as List<UICommunicationTrade.TradeData>;

        _data = new UICommunicationTrade.TradeData();
        _data.type = CommunicationResourceType.Money;
        _data.money = (int)_money;
        _data.team1Id = _team1Id;
        _data.team2Id = _team2Id;
        _tradeMoney.Show(_data);


        EMTeam team1 = GameManager.Instance._game.GetTeam(_team1Id);
        if (team1.IsPlayerTeam())
            _clubMoney = GameManager.Instance._game._finance.CirculatingFund;
        else
            _clubMoney = team1.GetClub().communicationMoney;

        _moneyText.text = Utility.GetMoneyWithSymbol(_clubMoney, GameConst.CurrencyType(), false);

        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        foreach (var amount in _addAmount)
            dropData.options.Add(new Dropdown.OptionData(Utility.GetMoneyWithSymbol(amount, GameConst.CurrencyType(), false)));
        _dropdownAdd.ClearOptions();
        _dropdownAdd.AddOptions(dropData.options);

        dropData.options = new List<Dropdown.OptionData>();
        foreach (var amount in _reduceAmount)
            dropData.options.Add(new Dropdown.OptionData(Utility.GetMoneyWithSymbol(amount, GameConst.CurrencyType(), false)));
        _dropdownReduce.ClearOptions();
        _dropdownReduce.AddOptions(dropData.options);

        _dropdownAdd.value = _dropdownReduce.value = 1;

        _money = 0;
        foreach(var item in _tradeList)
        {
            if(item.team1Id == _team1Id && item.type == CommunicationResourceType.Money)
            {
                _money += item.money;
            }
        }
        _money = _money > _clubMoney ? _clubMoney : _money;
        ShowMoney(_money);

        if (_clubMoney <= 0)
        {
            _canvasGroup.alpha = 0.5f;
            Utility.SetActive(_warning.gameObject, true);
            EnabelControl(false);
        }
        else
        {
            _canvasGroup.alpha = 1f;
            Utility.SetActive(_warning.gameObject, false);
            EnabelControl(true);
        }
    }

    void EnabelControl(bool value)
    {
        _btnAdd.interactable = value;
        _dropdownAdd.interactable = value;
        _btnReduce.interactable = value;
        _dropdownReduce.interactable = value;
    }

    void AddMoney()
    {
        _money += _addAmount[_dropdownAdd.value];
        _money = _money > _clubMoney ? _clubMoney : _money;

        ShowMoney(_money);
    }

    void ReduceMoney()
    {
        _money -= _reduceAmount[_dropdownReduce.value];
        _money = _money < 0 ? 0 : _money;

        ShowMoney(_money);
    }

    void ShowMoney(long m)
    {
        _data.money = m;
        _tradeMoney.Show(_data);

        if(_data.money<=0)
        {
            _btnConfirm.interactable = false;
        }
        else
        {
            _btnConfirm.interactable = true;
        }
    }

}
