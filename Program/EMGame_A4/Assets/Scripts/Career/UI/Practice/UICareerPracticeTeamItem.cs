using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerPracticeTeamItem : MonoBehaviour
{
    public Text _name;
    public UIScrollViewLayoutGroup _members;
    public Text _rewardText;
    public GameObject _reward, _rewardGet;

    protected CfgCareerTeam _team;

    public void Show(uint teamID)
    {
        _team = GameManager.Instance._careerGame._teamManager.GetTeam(teamID);

        _name.text = XL.Game.Language.Language.Instance.GetText(_team._name);
        _members.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTeamMemberUpdate), 5);

        if(_team._rewards.Count > 0)
        {
            Utility.SetActive(_reward, true);

            string reward = "";
            for (int i = 0; i < _team._rewards.Count; i++)
            {
                reward += EMCareerActionManager.GetItemActionDesc(_team._rewards[i], true);
                if (i != _team._rewards.Count - 1)
                    reward += "\n";
            }

            _rewardText.text = reward;
            Utility.SetActive(_rewardGet, GameManager.Instance._careerGame._rewardedTeams.Contains(teamID));
        }
        else
        {
            //_rewardText.text = XL.Game.Language.Language.Instance.GetText("STRINGS.WORD.EMPTY");
            //Utility.SetActive(_rewardGet, false);
            Utility.SetActive(_reward, false);
        }
    }

    bool OnTeamMemberUpdate(int index, GameObject item)
    {
        if (index >= _team._members.Length)
            return false;

        item.name = index.ToString();
        item.GetComponent<UICareerPreMatchPlayerItem>().Show(_team._members[index]);

        return true;
    }

    public void OnMemberClick(GameObject item)
    {
        int index = int.Parse(item.name);
        List<int> members = new List<int>();
        for(int i = 0; i < _team._members.Length; i ++)
        {
            members.Add(-(int)_team._members[i].ID);
        }
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTeamMember, UIManager.CanvasType.top, members[index], members, null, false, null);
    }
}
