using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UITeamRelationTeamBuildingPanel : MonoBehaviour
{
    public GameObject _row1, _row2;
    public UITeamRelationActivity _activity;
    public RectTransform _progress;
    public Text _time;
    public List<UITeamMemberHead> _members;

    private RectTransform _rectTransform;

    public void Show(int index, Vector2 pos)
    {
        if (null == _rectTransform)
            _rectTransform = GetComponent<RectTransform>();

        if (index >= GameManager.Instance._game._staffManager._teamBuildingPlan.Count)
            return;

        EMStaffManager.TeamBuildingPlan plan = GameManager.Instance._game._staffManager._teamBuildingPlan[index];
        LuaManager.CfgTeamBuilding teamBuilding = LuaManager.Instance.GetCfgTeamBuilding(plan.id);

        _activity.Show(plan.id);
        _progress.localScale = new Vector3((teamBuilding.time - plan.time) / (float)teamBuilding.time, 1, 1);
        _time.text = string.Format(Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.LEFTDAYS"), plan.time.ToString());

        _row1.SetActive(plan.members.Count > 0);
        _row2.SetActive(plan.members.Count > 5);

        for (int i = 0; i < _members.Count; i++)
        {
            if(i < plan.members.Count)
            {
                _members[i].Show(GameManager.Instance._game.GetTeamMember(plan.members[i]));
                _members[i].gameObject.SetActive(true);
            }
            else
            {
                _members[i].gameObject.SetActive(false);
            }
        }

        _rectTransform.anchoredPosition = pos;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
