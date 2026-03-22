using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIFacilityPeripheralAddItem : UIScrollView2Item {

    public Button _btnSelected;
    public GameObject _selectedImage;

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

    protected LuaManager.CfgPeripheralProduct _product;
    protected UIFacilityPeripheralAdd _UIFacilityPeripheralAdd;
    protected int _index;

    private void Awake()
    {
        _btnSelected.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickSelect);
    }

    void OnClickSelect()
    {
        _UIFacilityPeripheralAdd._allPeripheralProduct.SelectedIndex = _index;
    }

    public override void Selected(bool value)
    {
        base.Selected(value);
        Utility.SetActive(_selectedImage, value);
    }

    public void Show(LuaManager.CfgPeripheralProduct productData,int index, UIFacilityPeripheralAdd facilityPeripheralAdd)
    {
        _index = index;
        _UIFacilityPeripheralAdd = facilityPeripheralAdd;
        _product = productData;

        if(_product.type == 1)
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

        Utility.SetActive(_costMoneyObj,false);
        Utility.SetActive(_costFansObj, false);
        Utility.SetActive(_costMoraleObj, false);
        Utility.SetActive(_costEnduranceObj, false);
        Utility.SetActive(_costLowEmotionObj, false);

        if (_product.costType == EMPeripheralCostType.CostMoney)
        {
            Utility.SetActive(_costMoneyObj, true);
            _costMoney.text = Utility.GetMoneyWithSymbol((long)_product.costValue, GameConst.CurrencyType(),false);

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
        if(require==null)
        {
            _require.text = "-";
        }
        else
        {
     
            _require.text = require.GetDesc();
        }

        _paybackTimes.text = ((int)(_product.paybackTimes)).ToString();
        _paybackDays.text = ((int)(_product.paybackDay)).ToString()+ Language.Instance.GetText("STRINGS.UI.BUSINESS.DAYS");
        _payback.text = Utility.GetMoneyWithSymbol((long)_product.backMoney, GameConst.CurrencyType());

    }
}
