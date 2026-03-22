using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;
using System.Collections.Generic;

public class UITransferHistory : MonoBehaviour
{
    public Dropdown _selectSeason;
    public UIScrollView2 _inScrollView;
    public UIScrollView2 _outScrollView;
    public Text _totalExpand;
    public Text _totalIncome;

    public GameObject _emptyIn, _emptyOut;

    protected List<TransferHistoryData> _transferInData;
    protected List<TransferHistoryData> _transferOutData;

    private bool _init;

    void Init()
    {
        if (!_init)
        {
            _inScrollView.Init(new UIScrollView2.ItemUpdateDeleget(OnInMemberItemUpdate));
            _outScrollView.Init(new UIScrollView2.ItemUpdateDeleget(OnOutMemberItemUpdate));
            _init = true;
        }
    }

    bool OnInMemberItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (_transferInData == null || index >= _transferInData.Count)
            return false;

        item.GetComponent<UITransferHistoryItem>().Show(_transferInData[index],true);
        return true;
    }

    bool OnOutMemberItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (_transferOutData == null || index >= _transferOutData.Count)
            return false;

        item.GetComponent<UITransferHistoryItem>().Show(_transferOutData[index],false);
        return true;
    }

    public void Show()
    {
        Init();

        List<EMSeason> _last3season = GameManager.Instance._game._last3CompetionData;

        List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();
        if(_last3season.Count>0)
        {
            for (int i = 0; i < _last3season.Count; i++)
            {
                string txt = _last3season[i].StartEndDate;
                options.Add(new Dropdown.OptionData(txt));
            }
        }
        else
        {
            string txt = Language.Instance.GetText("STRINGS.UI.TRANSFER.TRANSFER_MARKET_HISTORY.NORECORD");
            options.Add(new Dropdown.OptionData(txt));
        }

        _selectSeason.ClearOptions();
        _selectSeason.AddOptions(options);
        _selectSeason.onValueChanged.AddListener(OnSelectSeason);
        _selectSeason.value = 0;
        OnSelectSeason(0);
    }

    void OnSelectSeason(int value)
    {
        List<EMSeason> _last3season = GameManager.Instance._game._last3CompetionData;

        if (_last3season.Count <= 0 || value >= _last3season.Count)
        {
            return;
        }

        EMSeason cpData = _last3season[value];

        Dictionary<int,List<TransferHistoryData>> transferIn =  GameManager.Instance._game._transferManager.GetPlayerAllInTransfer();
        if(transferIn.ContainsKey(cpData.EMSeasonId))
        {
            _transferInData = transferIn[cpData.EMSeasonId];
            _inScrollView.Reload(transferIn[cpData.EMSeasonId].Count);

            long t = 0;
            foreach (var d in _transferInData)
            {
                t += d.price;
            }
            _totalExpand.text = Utility.GetMoneyWithSymbol(t, GameConst.CurrencyType());
            _emptyIn.SetActive(false);
        }
        else
        {
            _transferInData = null;
            _inScrollView.Reload(0);
            _totalExpand.text = "0";
            _emptyIn.SetActive(true);
        }

        Dictionary<int, List<TransferHistoryData>> transferOut = GameManager.Instance._game._transferManager.GetPlayerAllOutTransfer();
        if (transferOut.ContainsKey(cpData.EMSeasonId))
        {
            _transferOutData = transferOut[cpData.EMSeasonId];
            _outScrollView.Reload(transferOut[cpData.EMSeasonId].Count);

            long t = 0;
            foreach(var d in _transferOutData)
            {
                t += d.price;
            }
            _totalIncome.text = Utility.GetMoneyWithSymbol(t, GameConst.CurrencyType());
            _emptyOut.SetActive(false);
        }
        else
        {
            _transferOutData = null;
            _outScrollView.Reload(0);
            _totalIncome.text = "0";
            _emptyOut.SetActive(true);
        }
    }
}
