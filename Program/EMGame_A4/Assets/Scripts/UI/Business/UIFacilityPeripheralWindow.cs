using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIFacilityPeripheralWindow : MonoBehaviour {

    public List<Button> _members;
    public List<UITeamMemberHead> _memberHeads;

    private UIFacilityPeripheralItem _item;

    public void Click(GameObject g)
    {
        if(null != _item)
        {
            int memberId = int.Parse(g.name);
            PeripheralProductData data = GameManager.Instance._game._peripheralProductManager.GetEndsoringProductByMember(memberId);
            if (null != data)
            {
                UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"", "word.memberhasbeenselected", UIDialogBtnStat.ok, null);
                g.GetComponent<Button>().interactable = false;
                return;
            }

            UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, memberId);
            Close();
        }
    }

	public void Show(UIFacilityPeripheralItem item)
    {
        _item = item;

        EMTeam team = GameManager.Instance._game.GetPlayerTeam();
        int count = team._data.members.Count;
        for (int i = 0; i < count; i++)
        {
            if (i >= 10)
                return;

            EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[i]);

            _memberHeads[i].Show(member);

            PeripheralProductData data = GameManager.Instance._game._peripheralProductManager.GetEndsoringProductByMember(team._data.members[i]);
            if(null != data)
            {
                _members[i].interactable = false;
            }
            else
            {
                _members[i].interactable = true;
            }

            _members[i].gameObject.name = member._data.id.ToString();
            _members[i].gameObject.SetActive(true);
        }

        for (int i = count; i < _members.Count; i++)
        {
            _members[i].gameObject.SetActive(false);
        }

        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
