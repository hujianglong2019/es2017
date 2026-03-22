using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIEmailContentItemEndorsementItem : UIScrollView2Item
{
    public Text _productName;
    public Image _porductIcon;

    public Text _paybackValue;
    public Text _weekValue;
    public Text _followerDislikeValue;
    public Text _psychologicalConsumptionValue;

    public Image _pacbackSlider;
    public Image _followSlider;
    public Image _psychologicalSlider;

    public UIMultilayerTag _paybackTag;
    public UIMultilayerTag _followTag;
    public UIMultilayerTag _psychologicalTag;

    public Image _signedKuang;

    protected LuaManager.CfgPeripheralProduct _product;

    public void Show(PeripheralProductData productData)
    {
        _product = LuaManager.Instance.GetPeripheralProduct(productData.peripheralProductId);

        //int paybackValue = productData.GetPayback();
        //_paybackValue.transform.parent.GetComponent<Text>().text = Language.Instance.GetText("word.incomereturn");
        //_paybackValue.ShowText(Language.Instance.GetText(LuaManager.Instance.GetPaybackName(paybackValue)));
        //_pacbackSlider.transform.localScale = new Vector3(LuaManager.Instance.GetPaybacSlider(paybackValue),1,1);
        //_followerDislikeValue.transform.parent.GetComponent<Text>().text = Language.Instance.GetText("word.thedegreeofexclusionoffans");
        //_followerDislikeValue.ShowText(Language.Instance.GetText(LuaManager.Instance.GetFollowerDislikeName(_product.followerDislike)));
        //_followSlider.transform.localScale = new Vector3( LuaManager.Instance.GetFollowerDislikeSlider(_product.followerDislike),1,1);
        //_psychologicalConsumptionValue.transform.parent.GetComponent<Text>().text = Language.Instance.GetText("word.playersheartconsumption");
        //_psychologicalConsumptionValue.ShowText(Language.Instance.GetText(LuaManager.Instance.GetPsychologicalConsumptionName(_product.psychologicalConsumption)));
        //_psychologicalSlider.transform.localScale = new Vector3(LuaManager.Instance.GetPsychologicalConsumptionSlider(_product.psychologicalConsumption),1,1);

        //_paybackTag.hint[0] = _paybackValue.text;
        //_followTag.hint[0] = _followerDislikeValue.text;
        //_psychologicalTag.hint[0] = _psychologicalConsumptionValue.text;

        //_weekValue.transform.parent.GetComponent<Text>().text = Language.Instance.GetText("word.returncycle");
        //string week = Language.Instance.GetText("word.week");
        //_weekValue.ShowText(_product.paybackWeek.ToString() + week);

        //_productName.text = Language.Instance.GetText(_product.name);
        //_porductIcon.sprite = ResourceManager.FindSprite("UI/UIPeripheralProduct/PeripheralProduct", _product.type.ToString());
        //if (productData.selected)
        //{
        //    _signedKuang.gameObject.SetActive(true);
        //}
        //else
        //{
        //    _signedKuang.gameObject.SetActive(false);
        //}

    }
}
