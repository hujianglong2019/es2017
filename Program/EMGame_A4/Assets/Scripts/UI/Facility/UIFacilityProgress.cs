using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;

public class UIFacilityProgress : MonoBehaviour {

    public RectTransform _bg, _progress;
    public Text _progressText;

    public void Show(int cost)
    {
        int days = GameManager.Instance._game._roomBuildingDays;
        _progressText.text = days + Language.Instance.GetText(days == 1 ? "STRINGS.UI.BUSINESS.DAY" : "STRINGS.UI.BUSINESS.DAYS");
        Vector2 size = _progress.sizeDelta;
        size.x = (1 - GameManager.Instance._game._roomBuildingDays / (float)cost) * _bg.sizeDelta.x;
        _progress.sizeDelta = size;
        gameObject.SetActive(true);
    }

    public void Show(int current, int total, string text = "")
    {
        int days = total - current;
        _progressText.text = string.IsNullOrEmpty(text) ? days + Language.Instance.GetText(days == 1 ? "STRINGS.UI.BUSINESS.DAY" : "STRINGS.UI.BUSINESS.DAYS") : text;
        Vector2 size = _progress.sizeDelta;
        size.x = current/ (float)total * _bg.sizeDelta.x;
        _progress.sizeDelta = size;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
