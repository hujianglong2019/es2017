using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIFPSBanPickSelectItem : MonoBehaviour
{
    public UIClubIcon _team;
    public Image _random;
    public Image _bg;
    public Text _banOrPickText;
    public GameObject _inSelecting;

    public Color _normalTextColor;
    public Color _seletingTextColor;

    public Color _normalColor1;
    public Color _seletingColor1;
    public Color _normalColor2;
    public Color _seletingColor2;

    public void Init(UIFPSBanPick.FPSMapBanPick order)
    {
        if(order._team==null)
        {
            Utility.SetActive(_team.gameObject, false);
            Utility.SetActive(_random.gameObject, true);
        }
        else
        {
            Utility.SetActive(_random.gameObject, false);
            Utility.SetActive(_team.gameObject, true);
            _team.ShowIcon(order._team.GetClub());
        }
      
        _banOrPickText.color = _normalTextColor;
        _banOrPickText.transform.parent.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -17);

        if(order._pick)
        {
            _bg.color = _normalColor1;
        }

        if (order._ban)
        {
            _bg.color = _normalColor2;
        }

        if (order._ban)
        {
            _banOrPickText.ShowText("STRINGS.UI.FPS_BP.BAN");
        }
        else if(order._pick)
        {
            _banOrPickText.ShowText("STRINGS.UI.FPS_BP.PICK");
        }

        Utility.SetActive(_inSelecting.gameObject, false);
    }

    public void Show(UIFPSBanPick.FPSMapBanPick order)
    {
        _banOrPickText.color = _seletingTextColor;
        _banOrPickText.transform.parent.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);

        if (order._pick)
        {
            _bg.color = _seletingColor1;
        }

        if (order._ban)
        {
            _bg.color = _seletingColor2;
        }

        Utility.SetActive(_inSelecting.gameObject, true);
    }
}
