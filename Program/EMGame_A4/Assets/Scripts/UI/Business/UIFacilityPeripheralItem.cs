using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIFacilityPeripheralItem : MonoBehaviour {

    public Button _btnAddNewPeripheral;

    public GameObject _lock;
    public Text _lockText;

    public Button _btnAdd;

    public GameObject _productObj;

    public Text _productType;
    public Text _productName;
    public Image _porductIcon;
    public Text _level;

    public GameObject _costMoneyObj;
    public GameObject _costFansObj;
    public GameObject _costMoraleObj;
    public GameObject _costEnduranceObj;
    public GameObject _costLowEmotionObj;

    public UIHintCustom _costMoneyHint;
    public UIHintCustom _costFansHint;
    public UIHintCustom _costMoraleHint;
    public UIHintCustom _costEnduranceHint;
    public UIHintCustom _costLowEmotionHint;

    public Text _costMoney;
    public Text _costFans;
    public Text _costMorale;
    public UIEnduranceBar _costEndurance;
    public Text _costLowEmotion;

    public Text _require;
    public Text _paybackTimes;
    public Text _paybackDaysTitle;
    public Text _paybackDays;
    public Text _payback;

    public UITeamMemberHead _head;
    public UIFacilityProgress _progress;

    protected PeripheralProductData _productData;
    protected int _index;

    private void Awake()
    {
        _btnAddNewPeripheral.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAddNew);
    }

    void OnClickAddNew()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FacilityPeripheralAdd, UIManager.CanvasType.normal, _index);
    }

    public void Show(int index,int slotLevel, PeripheralProductData productData)
    {
        _index = index;
        int level = GameManager.Instance._game.GetRoomLevel(EMRoomType.PeripheralProducts);

        _productData = productData;

        if(level< slotLevel)
        {
            Utility.SetActive(_productObj, false);
            Utility.SetActive(_btnAdd.gameObject, false);
            Utility.SetActive(_lock, true);
            string str = Language.Instance.GetText("STRINGS.UI.BUSINESS.NEEDROOMLEVEL");
            string roomName = Language.Instance.GetText(LuaManager.Instance._cfgRoomData[(int)EMRoomType.PeripheralProducts][1].name);
            str = string.Format(str, roomName, slotLevel.ToString());
            _lockText.text = str;
        }
        else if(_productData.teamMemberId == 0 && _productData.peripheralProductId == 0)
        {
            Utility.SetActive(_productObj, false);
            Utility.SetActive(_btnAdd.gameObject, true);
            Utility.SetActive(_lock, false);

            List<LuaManager.CfgPeripheralProduct> allLockProduct = new List<LuaManager.CfgPeripheralProduct>();
            Dictionary<int, LuaManager.CfgPeripheralProduct> allProduct = LuaManager.Instance.PeripheralProduct;
            foreach (var p in allProduct)
            {
                if (GameManager.Instance._game._peripheralProductManager.UnlockedPeripheralProductID.Contains(p.Key))
                {
                    bool bAdd = true;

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
                        allLockProduct.Add(p.Value);
                }
            }

            if(allLockProduct.Count<=0)
            {
                _btnAdd.interactable = false;
                Utility.SetActive(_btnAdd.transform.GetChild(0).gameObject, true);
            }
            else
            {
                _btnAdd.interactable = true;
                Utility.SetActive(_btnAdd.transform.GetChild(0).gameObject, false);
            }

        }
        else
        {
            Utility.SetActive(_productObj, true);
            Utility.SetActive(_btnAdd.gameObject, false);
            Utility.SetActive(_lock, false);

            LuaManager.CfgPeripheralProduct _product = LuaManager.Instance.GetPeripheralProduct(_productData.peripheralProductId);
            if (_product.type == 1)
            {
                _productType.ShowText("STRINGS.UI.BUSINESS.PRODUCTENDORSEMENT");
                _paybackDaysTitle.ShowText("STRINGS.UI.BUSINESS.ENDORSEMENTDAYS");
            }
            else
            {
                _productType.ShowText("STRINGS.UI.BUSINESS.INVESTMENT");
                _paybackDaysTitle.ShowText("STRINGS.UI.BUSINESS.INVESTMENTDAYS");
            }

            _productName.text = Language.Instance.GetText(_product.name);
            _porductIcon.sprite = ResourceManager.FindSprite("UI/UIPeripheralProduct/PeripheralProduct", _product.productType.ToString());

            string str = Language.Instance.GetText("STRINGS.UI.BUSINESS.LEVEL") + _product.level.ToString();
            _level.text = str;

            Utility.SetActive(_costMoneyObj, false);
            Utility.SetActive(_costFansObj, false);
            Utility.SetActive(_costMoraleObj, false);
            Utility.SetActive(_costEnduranceObj, false);
            Utility.SetActive(_costLowEmotionObj, false);

            int pastDays = (GameManager.Instance._game.CurrentDate - _productData.startPeripheralTime).Days;
            _progress.Show(pastDays, _product.paybackDay);

            if(_paybackDays.transform.parent.gameObject.activeSelf)
            {
                Utility.SetActive(_progress.gameObject, false);
            }

            if (_product.costType == EMPeripheralCostType.CostMoney)
            {
                Utility.SetActive(_costMoneyObj, true);
                _costMoney.text = Utility.GetMoneyWithSymbol((long)_product.costValue, GameConst.CurrencyType(), false);

                string costHint = Language.Instance.GetText("STRINGS.UI.BUSINESS." + EMPeripheralCostType.CostMoney.ToString().ToUpper());
                costHint = string.Format(costHint, Utility.GetMoneyWithSymbol((long)_product.costValue, GameConst.CurrencyType(), false));
                _costMoneyHint._content = costHint;
            }
            else if (_product.costType == EMPeripheralCostType.CostFans)
            {
                Utility.SetActive(_costFansObj, true);
                _costFans.text = ((int)(_product.costValue)).ToString();

                string costHint = Language.Instance.GetText("STRINGS.UI.BUSINESS." + EMPeripheralCostType.CostFans.ToString().ToUpper());
                costHint = string.Format(costHint, ((int)(_product.costValue)).ToString());
                _costFansHint._content = costHint;
            }
            else if (_product.costType == EMPeripheralCostType.CostMoral)
            {
                Utility.SetActive(_costMoraleObj, true);
                _costMorale.text = ((int)(_product.costValue)).ToString();

                string costHint = Language.Instance.GetText("STRINGS.UI.BUSINESS." + EMPeripheralCostType.CostMoral.ToString().ToUpper());
                costHint = string.Format(costHint, ((int)(_product.costValue)).ToString());
                _costMoraleHint._content = costHint;
            }
            else if (_product.costType == EMPeripheralCostType.CostEndurance)
            {
                Utility.SetActive(_costEnduranceObj, true);
                int count = (int)(_product.costValue);
                _costEndurance.ShowBar(count, count);

                string costHint = Language.Instance.GetText("STRINGS.UI.BUSINESS." + EMPeripheralCostType.CostEndurance.ToString().ToUpper());
                costHint = string.Format(costHint, ((int)(_product.costValue)).ToString());
                _costEnduranceHint._content = costHint;
            }
            else if (_product.costType == EMPeripheralCostType.CostLowEmotion)
            {
                Utility.SetActive(_costLowEmotionObj, true);
                string emotions = Language.Instance.GetText("STRINGS.UI.BUSINESS." + EMPeripheralCostType.CostLowEmotion.ToString().ToUpper());
                emotions = string.Format(emotions, ((int)(_product.costValue)).ToString());
                _costLowEmotion.text = emotions;

                string costHint = Language.Instance.GetText("STRINGS.UI.BUSINESS." + EMPeripheralCostType.CostLowEmotion.ToString().ToUpper());
                costHint = string.Format(costHint, ((int)(_product.costValue)).ToString());
                _costLowEmotionHint._content = costHint;
            }

            LuaManager.CfgTeamMemberClaim require = LuaManager.Instance.GetTeamMemberClaim(_product.claimID);
            if (require == null)
            {
                _require.text = "-";
            }
            else
            {

                _require.text = require.GetDesc();
            }

            _paybackTimes.text = ((int)(_product.paybackTimes)).ToString();
            _paybackDays.text = ((int)(_product.paybackDay)).ToString() + Language.Instance.GetText("STRINGS.UI.BUSINESS.DAYS");
            _payback.text = Utility.GetMoneyWithSymbol((long)_product.backMoney, GameConst.CurrencyType());

            if(_product.type == 1)
            {
                Utility.SetActive(_head.gameObject, true);
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(_productData.teamMemberId);
                _head.Show(member);
            }
            else
            {
                Utility.SetActive(_head.gameObject, false);
            }

        }

    }
}
