using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;
using System;

public class UIFacilityPeripheralAdd : UIBase {

    public UIScrollView2 _allPeripheralProduct;
    public Text _noBussnissPlan;
    public Toggle[] _typeFilters;
    public Toggle[] _levelFilters;
    public GameObject _playerObj;
    public UIFacilityPeripheralAddPlayerItem _player;
    public Text _warningText;

    public Button _btnCancel;
    public Button _btnConfirm;

    private int _typeFilterIndex;
    private int _levelFilterIndex;

    private List<LuaManager.CfgPeripheralProduct> _allLockProduct;
    private UICenter _center;
    private List<UIFacilityPeripheralAddPlayerItem> _players;
    [HideInInspector]
    public int _selectedPlayerIndex;

    private int _geziNumber;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;
        _center._close.gameObject.SetActive(false);
        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.BUSINESS.BUSINESSPLAN");
        _center.ShowTime(false);

        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnConfirm);


        _allPeripheralProduct.Init(new UIScrollView2.ItemUpdateDeleget(OnItemUpdate));

        foreach(var t in _typeFilters)
        {
            t.onValueChanged.AddListener(OnFilterChanged);
        }

        for (int i = 0; i < _levelFilters.Length; i++)
        {
            _levelFilters[i].onValueChanged.AddListener(OnFilterChanged);
            if(i>0)
            {
               string str =  Language.Instance.GetText("STRINGS.UI.BUSINESS.LEVEL") + i.ToString();
               _levelFilters[i].transform.GetChild(1).GetComponent<Text>().text = str;
            }
        }

        _players = new List<UIFacilityPeripheralAddPlayerItem>();
        _players.Add(_player);

        for(int i=1;i<10;i++)
        {
            UIFacilityPeripheralAddPlayerItem p = GameObject.Instantiate(_player);
            p.transform.SetParent(_player.transform.parent);
            p.transform.localPosition = _player.transform.localPosition;
            p.transform.localScale = _player.transform.localScale;
            p.transform.localRotation = _player.transform.localRotation;
            _players.Add(p);
        }


        foreach (var p in _players)
        {
            p.OnSelect = OnPlayerSelect;
        }
    }

    void OnPlayerSelect(int index)
    {
        _selectedPlayerIndex = index;

        for (int i = 0; i < GameManager.Instance._game.GetPlayerTeam()._data.members.Count; i++)
        {
            _players[i].Select(false);

            if(_selectedPlayerIndex==i)
                _players[i].Select(true);
        }

        _allPeripheralProduct.Refresh();
    }

    void OnFilterChanged(bool value)
    {
        for (int i=0;i<_typeFilters.Length;i++)
        {
            if(_typeFilters[i].isOn)
            {
                _typeFilterIndex = i;
            }
        }

        for (int i = 0; i < _levelFilters.Length; i++)
        {
            if (_levelFilters[i].isOn)
            {
                _levelFilterIndex = i;
            }
        }

        Show(_typeFilterIndex, _levelFilterIndex);
    }

    void Show(int tpye,int level)
    {
        _allLockProduct = new List<LuaManager.CfgPeripheralProduct>();
        Dictionary<int, LuaManager.CfgPeripheralProduct> allProduct = LuaManager.Instance.PeripheralProduct;
        foreach (var p in allProduct)
        {
            if (GameManager.Instance._game._peripheralProductManager.UnlockedPeripheralProductID.Contains(p.Key))
            {
                bool bAdd = true;
                if(level>0)
                {
                    if(p.Value.level != _levelFilterIndex)
                    {
                        bAdd = false;
                    }
                }

                if (tpye > 0)
                {
                    if (p.Value.type != _typeFilterIndex)
                    {
                        bAdd = false;
                    }
                }

                //is doning
                foreach (var doingBusiness in GameManager.Instance._game._peripheralProductManager.PeripheralProduct)
                {
                    if (doingBusiness.peripheralProductId == p.Key)
                    {
                        bAdd = false;
                        break;
                    }
                }

                if (bAdd)
                    _allLockProduct.Add(p.Value);
            }
        }
        _allPeripheralProduct.Reload(_allLockProduct.Count);
       
        if(_allLockProduct.Count<=0)
        {
            Utility.SetActive(_noBussnissPlan.gameObject, true);
        }
        else 
        {
            Utility.SetActive(_noBussnissPlan.gameObject, false);
        }

        Utility.SetActive(_playerObj, false);

    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.FacilityPeripheralAdd, UIManager.CanvasType.normal);
        (UIManager.Instance.GetUI(UIModelName.Business, UIManager.CanvasType.normal) as UIBusiness)._peripheral.Show();
    }

    void BtnConfirm()
    {
        if(_allPeripheralProduct.SelectedIndex>=0 && _allPeripheralProduct.SelectedIndex< _allLockProduct.Count)
        {
            LuaManager.CfgPeripheralProduct product = _allLockProduct[_allPeripheralProduct.SelectedIndex];
            if (product.type == 1 && _selectedPlayerIndex >= 0)
            {
                int memberId = GameManager.Instance._game.GetPlayerTeam()._data.members[_selectedPlayerIndex];
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(memberId);
                if (member == null)
                    return;

                GameManager.Instance._game._peripheralProductManager.PeripheralProduct[_geziNumber].Init(GameManager.Instance._game.CurrentDate, product.id, memberId);

                if (product.costType == EMPeripheralCostType.CostEndurance)
                {
                    member.AddEndurance(-(int)product.costValue);
                }
                else if (product.costType == EMPeripheralCostType.CostFans)
                {
                    member.Followers -=(int)product.costValue;
                }
                else if (product.costType == EMPeripheralCostType.CostLowEmotion)
                {
                    string emotions = Language.Instance.GetText("STRINGS.UI.BUSINESS." + EMPeripheralCostType.CostLowEmotion.ToString().ToUpper());
                    emotions = string.Format(emotions, ((int)(product.costValue)).ToString());
                    member.EmotionChange(EmotionType.Endorsement, EmotionState.Low, (int)(product.costValue),emotions);
                }
                else if (product.costType == EMPeripheralCostType.CostMoney)
                {
                    TransactionItem item = new TransactionItem();
                    item.title = Language.Instance.GetText("STRINGS.UI.BUSINESS." + EMPeripheralCostType.CostMoney.ToString().ToUpper());
                    item.cost = -(int)product.costValue;
                    GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, item.title, item.cost, TransactionItem.ExpensesType.MediaCosts);
                }
                else if (product.costType == EMPeripheralCostType.CostMoral)
                {
                    member.AddBaseMorale(-(int)product.costValue, "STRINGS.UI.BUSINESS.PRODUCTENDORSEMENT");
                }
            }
            else if(product.type == 2)
            {
                if (product.costType == EMPeripheralCostType.CostMoney)
                {
                    TransactionItem item = new TransactionItem();
                    item.title = Language.Instance.GetText("STRINGS.UI.BUSINESS." + EMPeripheralCostType.CostMoney.ToString().ToUpper().ToUpper());
                    item.cost = -(int)product.costValue;
                    GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, item.title, item.cost, TransactionItem.ExpensesType.MediaCosts);

                    //TransactionItem item = new TransactionItem();
                    //item.title = Language.Instance.GetText("word." + EMPeripheralCostType.CostMoney.ToString());
                    //item.cost = -(int)product.costValue;
                    //UIManager.Instance.Command(UIOperation.Show,UIModelName.FinanceExpense ,UIManager.CanvasType.top, item, new UIFinanceExpense.UIFinanceExpenseCallBack(OnCostMoney));
                }

                GameManager.Instance._game._peripheralProductManager.PeripheralProduct[_geziNumber].Init(GameManager.Instance._game.CurrentDate, product.id, 0);
            }
        }

        BtnClose();
    }

    void OnCostMoney(UIDialogBtnStat stat)
    {
        if(stat== UIDialogBtnStat.ok)
        {
            LuaManager.CfgPeripheralProduct product = _allLockProduct[_allPeripheralProduct.SelectedIndex];
            TransactionItem item = new TransactionItem();
            item.title = Language.Instance.GetText("STRINGS.UI.BUSINESS." + EMPeripheralCostType.CostMoney.ToString().ToUpper());
            item.cost = -(int)product.costValue;
            GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, item.title, item.cost, TransactionItem.ExpensesType.MediaCosts);
        }
    }

    bool OnItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (null == _allLockProduct || index >= _allLockProduct.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UIFacilityPeripheralAddItem>().OnSelected = OnItemSelected;
        item.GetComponent<UIFacilityPeripheralAddItem>().Show(_allLockProduct[index], index, this);
        return true;
    }

    void OnItemSelected()
    {
        LuaManager.CfgPeripheralProduct product = _allLockProduct[_allPeripheralProduct.SelectedIndex];
        if(product.type == 1)
        {
            Utility.SetActive(_playerObj, true);         
        }
        else
        {
            Utility.SetActive(_playerObj, false);
        }

        string noUseText = "";
        bool canUse = CanDo(product,ref noUseText);
        if (canUse)
        {
            Utility.SetActive(_warningText.gameObject, false);
            _btnConfirm.interactable = true;
        }
        else
        {
            Utility.SetActive(_warningText.gameObject, true);
            _btnConfirm.interactable = false;
            _warningText.text = noUseText;
        }
        
    }

    bool CanDo(LuaManager.CfgPeripheralProduct product,ref string noUseText)
    {
        if (product.type == 2)
        {
            if (product.costType == EMPeripheralCostType.CostMoney)
            {
                if (GameManager.Instance._game._finance.CirculatingFund < product.costValue)
                {
                    noUseText = Language.Instance.GetText("STRINGS.UI.BUSINESS." + product.costType.ToString() + "NoEnough");
                    return false;
                }
            }

            return true;
        }
        else if (product.type == 1)
        {
            if (_selectedPlayerIndex < 0)
            {
                noUseText = Language.Instance.GetText("STRINGS.UI.BUSINESS.CHOOSEENDORSEMENTPLAYER");
                return false;
            }

            int memberId = GameManager.Instance._game.GetPlayerTeam()._data.members[_selectedPlayerIndex];
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(memberId);

            bool IsClaimAchieve = true;
            LuaManager.CfgTeamMemberClaim claim = LuaManager.Instance.GetTeamMemberClaim(product.claimID);
            if (claim != null)
            {
                IsClaimAchieve = EMTeamMember.IsClaimAchieve(member, member.GetTeam(), product.claimID);
            }

            if (!IsClaimAchieve)
            {
                noUseText = claim.GetDesc();
                return false;
            }


            if (product.costType == EMPeripheralCostType.CostMoney)
            {
                if (GameManager.Instance._game._finance.CirculatingFund < product.costValue)
                {
                    noUseText = Language.Instance.GetText("STRINGS.UI.BUSINESS." + product.costType.ToString().ToUpper() + "NOENOUGH");
                    return false;
                }
            }
            else if (product.costType == EMPeripheralCostType.CostEndurance)
            {
                if (member.enduranceCurrent < product.costValue)
                {
                    noUseText = Language.Instance.GetText("STRINGS.UI.BUSINESS." + product.costType.ToString().ToUpper() + "NOENOUGH");
                    return false;
                }
            }
            else if (product.costType == EMPeripheralCostType.CostFans)
            {
                if (member.Followers < product.costValue)
                {
                    noUseText = Language.Instance.GetText("STRINGS.UI.BUSINESS." + product.costType.ToString().ToUpper() + "NOENOUGH");
                    return false;
                }
            }

            return true;
        }
        return true;
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _geziNumber = int.Parse(argument[0].ToString());

        _allLockProduct = new List<LuaManager.CfgPeripheralProduct>();
        Dictionary<int, LuaManager.CfgPeripheralProduct> allProduct = LuaManager.Instance.PeripheralProduct;
        foreach(var p in allProduct)
        {
            if(GameManager.Instance._game._peripheralProductManager.UnlockedPeripheralProductID.Contains(p.Key))
            {
                bool isDoing = false;
                foreach(var doingBusiness in GameManager.Instance._game._peripheralProductManager.PeripheralProduct)
                {
                    if(doingBusiness.peripheralProductId == p.Key)
                    {
                        isDoing = true;
                        break;
                    }
                }

                if(!isDoing)
                    _allLockProduct.Add(p.Value);
            }
        }
        _allPeripheralProduct.Reload(_allLockProduct.Count);

        _typeFilters[0].isOn = true;
        _levelFilters[0].isOn = true;

        if (_allLockProduct.Count <= 0)
        {
            Utility.SetActive(_noBussnissPlan.gameObject, true);
        }
        else
        {
            Utility.SetActive(_noBussnissPlan.gameObject, false);
        }

        Utility.SetActive(_playerObj, false);

        foreach (var p in _players)
        {
            Utility.SetActive(p.gameObject, false);
        }

        for (int i = 0; i < GameManager.Instance._game.GetPlayerTeam()._data.members.Count; i++)
        {
            int id = GameManager.Instance._game.GetPlayerTeam()._data.members[i];
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(id);
            Utility.SetActive(_players[i].gameObject, true);
            _players[i].Show(member, i);
        }

        _selectedPlayerIndex = -1;

        Utility.SetActive(_warningText.gameObject, false);
        _btnConfirm.interactable = false;
    }
}