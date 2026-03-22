using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UITeamRelationActivityItem : MonoBehaviour
{
    public int _index;

    public GameObject _empty, _doing;
    public Button _emptyAdd;
    public Text _name, _desc;
    public Image _icon;
    public UITeamMemberHead[] _members;
    public RectTransform _progress;
    public Text _time;

    public UITeamRelationTeamBuildingPanel _detailPanel;
    public Vector2 _detailPos;

    public void Show(bool needLock)
    {
        if(needLock)
        {
            _emptyAdd.interactable = false;
            _emptyAdd.GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/common", "lock2");
        }
        else
        {
            _emptyAdd.interactable = true;
            _emptyAdd.GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/common", "add2");
        }

        if (_index >= GameManager.Instance._game._staffManager._teamBuildingPlan.Count)
        {
            _empty.SetActive(true);
            _doing.SetActive(false);
        }
        else
        {
            EMStaffManager.TeamBuildingPlan plan = GameManager.Instance._game._staffManager._teamBuildingPlan[_index];
            LuaManager.CfgTeamBuilding teamBuilding = LuaManager.Instance.GetCfgTeamBuilding(plan.id);

            _icon.sprite = ResourceManager.FindSprite("UI", teamBuilding.icon);
            _name.ShowText(teamBuilding.name);
            _desc.ShowText(teamBuilding.description);
            _progress.localScale = new Vector3((teamBuilding.time - plan.time) / (float)teamBuilding.time, 1, 1);
            _time.text = string.Format(Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.LEFTDAYS"), plan.time.ToString());

            for (int i = 0; i < _members.Length; i++)
            {
                if(i < plan.members.Count)
                {
                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(plan.members[i]);
                    if (null != member)
                    {
                        _members[i].Show(member);
                        _members[i].gameObject.SetActive(true);
                    }
                    else
                    {
                        _members[i].gameObject.SetActive(false);
                    }
                }
                else
                {
                    _members[i].gameObject.SetActive(false);
                }
            }

            _empty.SetActive(false);
            _doing.SetActive(true);
        }
    }

    public void ShowDetail()
    {
        _detailPanel.Show(_index, _detailPos);
    }

    public void HideDetail()
    {
        _detailPanel.Hide();
    }
}
