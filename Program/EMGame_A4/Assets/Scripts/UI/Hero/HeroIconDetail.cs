using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class HeroIconDetail : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Transform _dayDetail;
    public int _x = 0;
    public int _y = 0;
    private int id;

    public void OnPointerEnter(PointerEventData eventData)
    {
        id = int.Parse(transform.parent.name);
        if (id == 0)
            return;

        _dayDetail.gameObject.SetActive(true);

        _dayDetail.GetComponent<UIHeroMember>().ShowHero(id);

        _dayDetail.GetComponent<RectTransform>().SetAsLastSibling();

        //Vector3 pos = this.GetComponent<RectTransform>().position;

        //Vector3 ScreenPos = UIManager.Instance._uiCamera.WorldToScreenPoint(pos);

        //CanvasScaler scaler = GetComponentInParent<CanvasScaler>();
        //Vector3 testPos = new Vector3(ScreenPos.x * scaler.referenceResolution.x / Screen.width, ScreenPos.y * scaler.referenceResolution.y / Screen.height, ScreenPos.z);
        //testPos.x += this.GetComponent<RectTransform>().sizeDelta.x + _x;

        ////if (testPos.y - _dayDetail.GetComponent<RectTransform>().sizeDelta.y < 0)
        ////{
        //    testPos.y += _dayDetail.GetComponent<RectTransform>().sizeDelta.y - testPos.y + _y;
        ////}

        //testPos = new Vector3(testPos.x * Screen.width / scaler.referenceResolution.x, testPos.y * Screen.height / scaler.referenceResolution.y, testPos.z);
        //Vector3 newPos = UIManager.Instance._uiCamera.ScreenToWorldPoint(testPos);

        _dayDetail.GetComponent<RectTransform>().anchoredPosition = new Vector2(_x > 0 ? 740 : -710, -42);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _dayDetail.gameObject.SetActive(false);
    }
}
