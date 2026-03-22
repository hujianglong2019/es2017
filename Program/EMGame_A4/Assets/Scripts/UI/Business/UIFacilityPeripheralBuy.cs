using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;
using System;

public class UIFacilityPeripheralBuy : UIBase {

    public UIScrollView2 _allPeripheralProduct;
    public Toggle[] _typeFilters;
    public Toggle[] _levelFilters;
    public Text _noBussnissPlan;
    public Button _btnConfirm;

    private int _typeFilterIndex;
    private int _levelFilterIndex;
    private List<LuaManager.CfgPeripheralProduct> _allLockProduct;
    private UICenter _center;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.gameObject.SetActive(false);
        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.BUSINESS.UNLOCKNEWBUSINESS");
        _center.ShowTime(false);

        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);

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
            //if (!GameManager.Instance._game._peripheralProductManager.UnlockedPeripheralProductID.Contains(p.Key))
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

                if(bAdd)
                    _allLockProduct.Add(p.Value);
            }
        }
        _allPeripheralProduct.Reload(_allLockProduct.Count);

        if (_allLockProduct.Count <= 0)
        {
            Utility.SetActive(_noBussnissPlan.gameObject, true);
        }
        else
        {
            Utility.SetActive(_noBussnissPlan.gameObject, false);
        }
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.FacilityPeripheralBuy, UIManager.CanvasType.normal);
    }

    bool OnItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (null == _allLockProduct || index >= _allLockProduct.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UIFacilityPeripheralBuyItem>().Show(_allLockProduct[index]);

        return true;
    }

    public override void Reopen()
    {
        base.Reopen();
        _allPeripheralProduct.Refresh();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _allLockProduct = new List<LuaManager.CfgPeripheralProduct>();
        Dictionary<int, LuaManager.CfgPeripheralProduct> allProduct = LuaManager.Instance.PeripheralProduct;
        foreach(var p in allProduct)
        {
            //if(!GameManager.Instance._game._peripheralProductManager.UnlockedPeripheralProductID.Contains(p.Key))
            {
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

    }
}