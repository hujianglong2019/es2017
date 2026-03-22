using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamMemberInvestigate : MonoBehaviour
{
    public Button _btnInvestigate, _btnRelation;
    public RectTransform _progress;
    public Text _progressText, _btnText;

    private EMTeamMember _member;

	public void Show(EMTeamMember member)
    {
        _member = member;

        if (member.IsPlayerMember())
        {
            gameObject.SetActive(false);
        }
        else
        {
            gameObject.SetActive(true);
            float progress = member.Knowledge;
            _progress.localScale = new Vector3(progress, 1, 1);
            _progressText.text = ((int)(progress * 100)).ToString() + "%";
            if (progress == 1)
            {
                _btnInvestigate.interactable = false;
                _btnText.ShowText("STRINGS.UI.STAFF_DETAIL.INVESTIGATEFINISHED");
            }
            else
            {
                _btnInvestigate.interactable = true;
                _btnText.ShowText("STRINGS.UI.STAFF_DETAIL.INVESTIGATE");
            }

            _btnRelation.interactable = progress >= 0.5f;
            if(_btnRelation.interactable)
            {
                _btnRelation.GetComponentInChildren<Text>().ShowText("STRINGS.UI.STAFF_DETAIL.VIEW");
            }
            else
            {
                _btnRelation.GetComponentInChildren<Text>().ShowText("STRINGS.UI.STAFF_DETAIL.NEED50KNOWLEDGE");
            }
        }

        if(_btnInvestigate.interactable && GameManager.Instance._game._staffManager.MemberIsInvestigating(member._data.id)) //正在调查中 不能重复调查
        {
            _btnInvestigate.interactable = false;
            _btnText.ShowText("STRINGS.UI.STAFF_DETAIL.INVESTIGATING");
        }
    }

    public void ViewRelation()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.TeamRelationManager, UIManager.CanvasType.normal, GameManager.Instance._game.GetPlayerTeam()._data.id, _member);
    }

    public void InvestigatePlayer()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.ObserverTaskPanel, UIManager.CanvasType.normal, UIObserverTaskPanel.TaskType.Investigate, _member._data.id);
    }
}
