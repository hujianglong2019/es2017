using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections.Generic;
using XL.Game.Language;

public class UIBusinessPeripheral : MonoBehaviour
{
    public UIScrollView2 _scroll;

    public Button _buyEndorsementPlan;

    public Text _canUnlockNumber;

    private List<PeripheralProductData> _peripheralProduct;
    private List<int> _peripheralProductSlot;

    private bool _init = false;

    void Init()
    {
        _scroll.Init(OnItemUpdate);
        _buyEndorsementPlan.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickBuyEndorsementPlan);
        _init = true;
    }

    void OnClickBuyEndorsementPlan()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FacilityPeripheralBuy, UIManager.CanvasType.normal);
    }

    bool OnItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (null == _peripheralProductSlot || index >= _peripheralProductSlot.Count)
            return false;

        item.GetComponent<UIFacilityPeripheralItem>().Show(index, _peripheralProductSlot[index], _peripheralProduct[index]);

        return true;
    }

    public void Show()
    {
        if (!_init)
            Init();

        _peripheralProductSlot = GameManager.Instance._game._peripheralProductManager.UnlockedPeripheralProductSlot;
        _peripheralProduct = GameManager.Instance._game._peripheralProductManager.PeripheralProduct;
        _scroll.gameObject.SetActive(true);
        _scroll.Reload(_peripheralProduct.Count);

 
        Dictionary<int, LuaManager.CfgPeripheralProduct> allProduct = LuaManager.Instance.PeripheralProduct;
        int count = 0;
        foreach(var product in allProduct)
        {
            if (GameManager.Instance._game._peripheralProductManager.UnlockedPeripheralProductID.Contains(product.Value.id))
            {
                continue;
            }
            else if (GameManager.Instance._game._finance.Credit >= (int)(product.Value.costCredit))
            {
                count++;
            }
        }

        _canUnlockNumber.text = count.ToString();

        if (count == 0)
            _canUnlockNumber.transform.parent.gameObject.SetActive(false);
        else _canUnlockNumber.transform.parent.gameObject.SetActive(true);
    }
}
