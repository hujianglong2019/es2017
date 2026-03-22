using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

public class UICareerStoreItem : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Image _icon;
    public Text _name,_cost;
    public GameObject _select;

    public CfgCareerGoods _good;
    private UICareerStorePanel _parentUI;
    private CanvasGroup _canvasGroup;
    private bool _bSelect;
    private int _index;
    public int _currentCount;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _currentCount = 1;
    }

    public void Show(int index, CfgCareerGoods goods,int count, bool isBuy, UICareerStorePanel parentUI)
    {
        _index = index;
        _good = goods;
        _parentUI = parentUI;
        _icon.sprite = goods._icon;
        _name.ShowText(goods._name);

        if(isBuy)
        {
            if (goods._costType == EMCareerGoodsCostType.Money)
                _cost.text = goods._cost.ToString() + "G";
            else if (goods._costType == EMCareerGoodsCostType.Fans)
                _cost.text = string.Format(LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.SNS.FANSTEXT"), goods._cost.ToString().ToString());
        }
        else
        {
            if (goods._costType == EMCareerGoodsCostType.Money)
                _cost.text = ((int)(goods._cost * 0.5F)).ToString() + "G";
            else if (goods._costType == EMCareerGoodsCostType.Fans)
                _cost.text = string.Format(LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.SNS.FANSTEXT"), ((int)(goods._cost * 0.5F)).ToString().ToString());
        }
      
        Select(false);
    }

    public void Select(bool value)
    {
        _bSelect = value;
        Utility.SetActive(_select, value);
        _canvasGroup.DOFade(1, 0.3F);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(!_bSelect)
        {
            _canvasGroup.DOFade(1, 0.3F);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!_bSelect)
        {
            _canvasGroup.DOFade(0.8F, 0.3F);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Click, false, 0);
        _parentUI.SelectIndex(_index);
    } 
}
