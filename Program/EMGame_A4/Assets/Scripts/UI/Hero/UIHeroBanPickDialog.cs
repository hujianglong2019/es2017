using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIHeroBanPickDialog : MonoBehaviour
{
    public UIHeroBanPickMemberDialog _dialog;

    public Text _suggestion;

    public UIHeroBanPickSelect _select;

    public Button _detailBtn;

    public Animator _anim;

    public UIHeroBanPickMember targetBPMember { get; private set; }

    public void Show(UIHeroBanPickMember bpMember)
    {
        targetBPMember = bpMember;
        Utility.SetActive(gameObject, true);

        UIHeroBanPick.BPState state = UIHeroBanPick.BPManagerInstance.state;

        if(state == UIHeroBanPick.BPState.Ban)
        {
            _suggestion.ShowText("STRINGS.UI.MOBA_BP.SUGGESTION_BAN");
            _select.Show(bpMember.bpData, UIHeroBanPick.BPManagerInstance._bpDataRed[bpMember._index].member, true);
        }
        else if(state == UIHeroBanPick.BPState.Pick)
        {
            _suggestion.ShowText("STRINGS.UI.MOBA_BP.SUGGESTION_PICK");
            _select.Show(bpMember.bpData, bpMember.bpData.member, true);
        }
        else
        {
            _suggestion.ShowText("STRINGS.UI.MOBA_BP.SUGGESTION_SKILL");
            _select.Show(bpMember.bpData, bpMember.bpData.member, false);
        }

        _dialog.Show(bpMember);

        if (state == UIHeroBanPick.BPState.Finish)
            _detailBtn.interactable = true;
        else if (UIHeroBanPick.BPManagerInstance.isAutoBP)
            _detailBtn.interactable = false;
        else if (state == UIHeroBanPick.BPState.Ban && UIHeroBanPick.BPManagerInstance.currentBanIsBlue)
            _detailBtn.interactable = true;
        else if (state == UIHeroBanPick.BPState.Pick && UIHeroBanPick.BPManagerInstance.currentMemberIsBlue)
            _detailBtn.interactable = true;
        else
            _detailBtn.interactable = false;

        if (UIHeroBanPick.BPManagerInstance._deltaTime > 0)
        {
            _anim.Rebind();
            _anim.Play("BPDialog_Show");
        }
    }

    public void Refresh()
    {
        if (null != targetBPMember)
            Show(targetBPMember);
    }
	
    public void Hide(bool immediately = false)
    {
        targetBPMember = null;
        if (immediately || UIHeroBanPick.BPManagerInstance._deltaTime == 0)
        {
            HideImmediately();
        }
        else
        {
            _anim.Play("BPDialog_Hide");
        }
    }

    public void HideImmediately()
    {
        gameObject.SetActive(false);
    }
}
