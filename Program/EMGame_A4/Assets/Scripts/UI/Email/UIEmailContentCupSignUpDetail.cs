using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class UIEmailContentCupSignUpDetail : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IDragHandler
{
    private Transform _parent;
    private UICupIcon _cupDetail;
    private UIEmailContentCupSignUpItem _item;

    public void Init(Transform parent, UICupIcon cupDetail, UIEmailContentCupSignUpItem item)
    {
        _parent = parent;
        _cupDetail = cupDetail;
        _item = item;
    }

    public void OnPointerEnter(PointerEventData data)
    {
        int id = _item.cupID;

        RectTransform detailRect = _cupDetail.GetComponent<RectTransform>();
        detailRect.SetParent(transform);

        if (UIManager.Instance._uiCamera.WorldToScreenPoint(transform.position).y > Screen.height / 2)
        {
            detailRect.anchorMin = Vector2.one;
            detailRect.anchorMax = Vector2.one;
            detailRect.pivot = Vector2.up;
            detailRect.anchoredPosition = Vector2.zero;
        }
        else
        {
            detailRect.anchorMin = Vector2.right;
            detailRect.anchorMax = Vector2.right;
            detailRect.pivot = Vector2.zero;
            detailRect.anchoredPosition = Vector2.zero;
        }
        detailRect.SetParent(_parent);

        _cupDetail.Show(id);
    }

    public void OnDrag(PointerEventData data)
    {
        RectTransform detailRect = _cupDetail.GetComponent<RectTransform>();
        detailRect.SetParent(transform);
        if (UIManager.Instance._uiCamera.WorldToScreenPoint(transform.position).y > Screen.height / 2)
        {
            detailRect.anchorMin = Vector2.one;
            detailRect.anchorMax = Vector2.one;
            detailRect.pivot = Vector2.up;
            detailRect.anchoredPosition = Vector2.zero;
        }
        else
        {
            detailRect.anchorMin = Vector2.right;
            detailRect.anchorMax = Vector2.right;
            detailRect.pivot = Vector2.zero;
            detailRect.anchoredPosition = Vector2.zero;
        }
        detailRect.SetParent(_parent);
    }

    public void OnPointerExit(PointerEventData data)
    {
        _cupDetail.transform.SetParent(_parent);
        _cupDetail.gameObject.SetActive(false);
    }
}
