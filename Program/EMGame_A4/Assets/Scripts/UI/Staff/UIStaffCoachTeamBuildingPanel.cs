using UnityEngine;
using System.Collections;

public class UIStaffCoachTeamBuildingPanel : MonoBehaviour
{
    public RectTransform _rectTransform, _parent;

    public UITeamRelationActivity _detail;

	public void Show(RectTransform target, LuaManager.CfgTeamBuilding teamBuilding)
    {
        _rectTransform.SetParent(target);
        if (UIManager.Instance._uiCamera.WorldToScreenPoint(transform.position).y > Screen.height / 2)
        {
            _rectTransform.anchorMin = Vector2.one;
            _rectTransform.anchorMax = Vector2.one;
            _rectTransform.pivot = Vector2.one;
            _rectTransform.anchoredPosition = Vector2.zero;
        }
        else
        {
            _rectTransform.anchorMin = Vector2.right;
            _rectTransform.anchorMax = Vector2.right;
            _rectTransform.pivot = Vector2.right;
            _rectTransform.anchoredPosition = Vector2.zero;
        }

        _rectTransform.SetParent(_parent);

        _detail.Show(teamBuilding);
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        _rectTransform.SetParent(_parent);
        gameObject.SetActive(false);
    }
}
