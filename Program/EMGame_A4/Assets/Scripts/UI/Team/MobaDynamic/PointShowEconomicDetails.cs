using UnityEngine;
using System;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using XL.Game.Language;

public class PointShowEconomicDetails : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public UITeamMobaEconomicItem _economicItem;
    public Transform _dayDetail;
    public Text _desc;
    public GameObject _hLine;

    private int id;

    public void OnPointerEnter(PointerEventData eventData)
    {
        id = int.Parse(transform.name);
        if (id < 0)
            return;

        _dayDetail.gameObject.SetActive(true);
        string s = "";
        if(_economicItem.NeedPoint[id] > 0)
            s = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.STATISTICS.GAPBLUELEADER");
        else
            s = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.STATISTICS.GAPREDLEADER");
        s = string.Format(s, id.ToString()+":00",Math.Abs(_economicItem.NeedPoint[id]));
        _desc.text = s;

        _dayDetail.GetComponent<RectTransform>().SetAsLastSibling();

        _dayDetail.GetComponent<RectTransform>().anchoredPosition = new Vector2(transform.GetComponent<RectTransform>().anchoredPosition.x, transform.GetComponent<RectTransform>().anchoredPosition.y);
        _hLine.SetActive(true);
        _hLine.transform.GetComponent<RectTransform>().anchoredPosition = new Vector2(transform.GetComponent<RectTransform>().anchoredPosition.x-2, 370f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _hLine.SetActive(false);
        _dayDetail.gameObject.SetActive(false);
    }
}
