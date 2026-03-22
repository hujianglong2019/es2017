using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIFacilityPeripheralBuyItem : MonoBehaviour {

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

    public Text _costCredit;
    public Button _btnBuy;
    public GameObject _creditNoEnough;

    protected LuaManager.CfgPeripheralProduct _product;

    private void Awake()
    {
        _btnBuy.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickBuy);
    }

    void OnClickBuy()
    {
        TransactionItem item = new TransactionItem();
        item.title = Language.Instance.GetText("STRINGS.UI.BUSINESS.UNLOCKNEWBUSINESS");
        item.cost = -(long)_product.costCredit;
        UIManager.Instance.Command(UIOperation.Show, UIModelName.FinanceExpenseCredit, UIManager.CanvasType.top, item, new UIFinanceExpenseCredit.UIFinanceExpenseCallBack(OnUnlockItem));
    }

    private void OnUnlockItem(UIDialogBtnStat stat)
    {
        if (UIDialogBtnStat.ok == stat)
        {
            if (!GameManager.Instance._game._peripheralProductManager.UnlockedPeripheralProductID.Contains(_product.id))
            {
                GameManager.Instance._game._peripheralProductManager.UnlockedPeripheralProductID.Add(_product.id);
            }

            GameManager.Instance._game._finance.Credit -= (int)_product.costCredit;
            (UIManager.Instance.GetUI(UIModelName.Business, UIManager.CanvasType.normal) as UIBusiness)._peripheral.Show();
            UIManager.Instance.RefreshActiveUI();
        }
    }

    public void Show(LuaManager.CfgPeripheralProduct productData)
    {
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

        _costCredit.text = ((int)(_product.costCredit)).ToString();

        _btnBuy.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.BUSINESS.UNLOCK");
        if (GameManager.Instance._game._finance.Credit>= (int)(_product.costCredit))
        {
            _btnBuy.interactable = true;
            Utility.SetActive(_creditNoEnough, false);
        }
        else
        {
            _btnBuy.interactable = false;
            Utility.SetActive(_creditNoEnough,true);
        }

        if(GameManager.Instance._game._peripheralProductManager.UnlockedPeripheralProductID.Contains(_product.id))
        {
            _btnBuy.interactable = false;
            _btnBuy.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.BUSINESS.UNLOCKED");
            Utility.SetActive(_creditNoEnough, false);
        }
    }
}
