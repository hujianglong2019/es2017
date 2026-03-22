using UnityEngine;
using UnityEngine.EventSystems;

public class PointShowEventDetails : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    public Transform _dayDetail;
    public GameObject _hLine;
    public int _x = 0;
    public int _y = 0;
    private int id;

    public void OnPointerEnter(PointerEventData eventData)
    {
        id = int.Parse(transform.name);
        if (id < 0)
            return;

        _dayDetail.gameObject.SetActive(true);

        _dayDetail.GetComponent<UITeamKillEventDetails>().Show(id);

        _dayDetail.GetComponent<RectTransform>().SetAsLastSibling();

        _dayDetail.GetComponent<RectTransform>().anchoredPosition = new Vector2(transform.GetComponent<RectTransform>().anchoredPosition.x, 271);
        _hLine.SetActive(true);
        _hLine.transform.GetComponent<RectTransform>().anchoredPosition = new Vector2(transform.GetComponent<RectTransform>().anchoredPosition.x, 370f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        for (int i = 1; i < _dayDetail.transform.GetChild(0).childCount; i++)
        {
            Destroy(_dayDetail.transform.GetChild(0).GetChild(i).gameObject);
        }
        _hLine.SetActive(false);
        _dayDetail.gameObject.SetActive(false);
    }
}
