using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITransferObserverSeekItem : MonoBehaviour
{
    public enum Type
    {
        None,
        Seek,
        Investiage,
        Train,
    }

    public UIScrollView2 _scroll;
    public UIScrollView3 _scroll3;
    public UIStaffHead _staffInfo;
    public UITransferObserverRecruitItem _recruitInfo;

    public GameObject _locked;
    public Text _unlockText;
    public CanvasGroup _canvasGroup;

    public GameObject _busy;

    private int _index;

    public void Show(EMStaff staff, int index, Type type = Type.None)
    {
        _index = index;

        _staffInfo.Show(staff);
        if(null != _recruitInfo)
            _recruitInfo.gameObject.SetActive(false);

        if (null != _busy)
        {
            if (type == Type.Seek)
                _busy.SetActive(((EMStaffObserver)staff).IsSeeking);
            else if (type == Type.Investiage)
                _busy.SetActive(((EMStaffObserver)staff)._investigateTask.Count == 3);
        }
    }

    public void ShowCoach(EMStaff staff, int index, EMTeamMember member)
    {
        _index = index;

        _staffInfo.Show(staff);
        _staffInfo.ShowCoachEffect(member, staff._data.id);
        _staffInfo._icon.gameObject.SetActive(true);
        _staffInfo._noCoach.SetActive(false);
        if (null != _recruitInfo)
            _recruitInfo.gameObject.SetActive(false);
    }

    public void Show(LuaManager.CfgStaffRecruit recruit, int index)
    {
        _index = index;

        _recruitInfo.Show(recruit);
        if(null != _staffInfo)
            _staffInfo.gameObject.SetActive(false);

        if (EMTeamMember.IsClaimAchieve(null, GameManager.Instance._game.GetPlayerTeam(), recruit.unlockWay))
        {
            _locked.SetActive(false);
            _unlockText.ShowText("");
            if (null != _canvasGroup)
                _canvasGroup.alpha = 1;
        }
        else
        {
            _locked.SetActive(true);
            _unlockText.text = LuaManager.Instance.GetTeamMemberClaim(recruit.unlockWay).GetDesc();
            if (null != _canvasGroup)
                _canvasGroup.alpha = 0.5f;
        }
    }

    public void Select()
    {
        if(null != _scroll)
            _scroll.SelectedIndex = _index;
        if (null != _scroll3)
            _scroll3.SelectedIndex = _index;
    }
}
