using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class HeroIconDetail2 : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Transform _dayDetail;
    public int _x = 0;
    public int _y = 0;
    private int id;

    public void OnPointerEnter(PointerEventData eventData)
    {
        id = int.Parse(transform.name);
        if (id == 0)
            return;

        _dayDetail.gameObject.SetActive(true);

        _dayDetail.GetComponent<UIHeroMember>().ShowHero(id);

        _dayDetail.GetComponent<RectTransform>().SetAsLastSibling();


        _dayDetail.GetComponent<RectTransform>().anchoredPosition = new Vector2(_x,_y);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _dayDetail.gameObject.SetActive(false);
    }
}
