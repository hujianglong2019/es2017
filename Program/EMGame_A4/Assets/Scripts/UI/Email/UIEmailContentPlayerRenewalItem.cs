using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIEmailContentPlayerRenewalItem : MonoBehaviour
{
    public UITeamMemberHead _icon;
    public Button _btnSelect;
    public Button _btnRenewal;
    public Text _btnRenewalText;
 
    private EMTeamMember _member;

    void Awake()
    {
        _btnRenewal.onClick.RemoveAllListeners();
        _btnRenewal.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Renewal);

        _btnSelect.onClick.RemoveAllListeners();
        _btnSelect.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Select);
    }

    public void Show(int memberId)
    {
        _member = GameManager.Instance._game.GetTeamMember(memberId);
        _icon.Show(_member);
        _btnRenewal.interactable = true;
        _btnRenewalText.ShowText("STRINGS.UI.EMAIL.CONTRACT.PLAYERRENEWCONTRACT");
    }

    void Renewal()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.ContractPlayer, UIManager.CanvasType.normal, _member, NegotatiationType.RenewPlayer);
    }

    void Select()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _member._data.id);
    }
}
