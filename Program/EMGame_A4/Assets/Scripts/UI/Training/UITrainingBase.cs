using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UITrainingBase : MonoBehaviour
{
    public UIScrollViewLayoutGroup _trainingItems;
    public UITrainingChange _abilityChange;

    private EMTeam _team;

    public void Show()
    {
        _team = GameManager.Instance._game.GetPlayerTeam();
        _trainingItems.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTrainingItem), _team._data.members.Count);
        _trainingItems.SelectedIndex = 0;
        ClickPerson(0);
    }

    public void Refresh()
    {
        _trainingItems.Refresh();
    }

    bool OnTrainingItem(int index, GameObject item)
    {       
        if (index >= _team._data.members.Count)
            return false;
        item.gameObject.name = index.ToString();
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(_team._data.members[index]);
        item.GetComponent<UITrainingMemberItem>().OnClicked = ClickPerson;
        item.GetComponent<UITrainingMemberItem>().ShowItem(index,member);
        return true;
    }

    void ClickPerson(int index)
    {
        if (_team._data.members.Count > index)
        { 
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(_team._data.members[index]);
            _abilityChange.ShowChange(member);
            UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, member._data.id);
            _trainingItems.SelectedIndex = index;
            _trainingItems.Refresh();
        }
    }
}
