using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

public class UICareerBagItem : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Image _icon;
    public Text _name;
    public GameObject _select;
    public Text _count;

    public CfgCareerGoods _good;
    private UICareerBagPanel _parentUI;
    private CanvasGroup _canvasGroup;

    private bool _bSelect;
    private int _index;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Show(int index, CfgCareerGoods goods, UICareerBagPanel parentUI)
    {
        _index = index;
        _good = goods;
        _parentUI = parentUI;
        _icon.sprite = goods._icon;
        _name.ShowText(goods._name);
        _count.text = "X" + GameManager.Instance._careerGame._bagItems[goods._id].ToString();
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
        _parentUI.SelectIndex(_index);
    } 
}
