using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;
using System;

public class UIFacilityPeripheral : UIFacilityInfoBase {

    public RectTransform _homePanel, _endorsementPanel;
    public TextScript _myFunc;
    public UIScrollView2 _scroll;

    public Button _buyEndorsementPlan;

    private List<PeripheralProductData> _peripheralProduct;
    private List<int> _peripheralProductSlot;

    protected override void Init()
    {
        base.Init();
        _scroll.Init(OnItemUpdate);
        _buyEndorsementPlan.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickBuyEndorsementPlan);
    }

    void OnClickBuyEndorsementPlan()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FacilityPeripheralBuy, UIManager.CanvasType.normal);
    }

    void HideAll()
    {
        Utility.SetActive(_homePanel.gameObject, false);
        Utility.SetActive(_endorsementPanel.gameObject, false);
    }

    void ShowInfo()
    {

    }

    void ShowEndorsement()
    {

    }

    bool OnItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (null == _peripheralProductSlot || index >= _peripheralProductSlot.Count)
            return false;

        item.GetComponent<UIFacilityPeripheralItem>().Show(index,_peripheralProductSlot[index],_peripheralProduct[index]);

        return true;
    }

    public override void Show()
    {
        base.Show();
        //_facility.ResetCenter(_data.name, new string[2] { "word.baseinfo", "word.endorsement" }, new RectTransform[2] { _homePanel, _endorsementPanel }, new UnityAction[2] { ShowInfo, ShowEndorsement });
    }

    public override void Refresh()
    {
        base.Refresh();

        //if(_level > 0)
        //{
        //    _myFunc.ShowText("word.peripheralsroomeffect");
        //}
        //else
        //{
        //    _myFunc.ShowText("-");
        //}

        //_peripheralProductSlot = GameManager.Instance._game._peripheralProductManager.UnlockedPeripheralProductSlot;
        //_peripheralProduct = GameManager.Instance._game._peripheralProductManager.PeripheralProduct;
        //_scroll.gameObject.SetActive(true);
        //_scroll.Reload(_peripheralProduct.Count);
    }
}