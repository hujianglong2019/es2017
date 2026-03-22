using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerNavTeam : MonoBehaviour
{
    public UIScrollViewLayoutGroup _members;
    protected List<int> _memberList;

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }

    public void ShowPlayerTeam()
    {
        List<int> members = new List<int>();
        foreach (var m in GameManager.Instance._careerGame._playerTeamMembers)
        {
            members.Add((int)m);
        }

        Show(members);
    }

    public void Show(List<int> members)
    {
        _memberList = members;
        _members.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnItemUpdate), _memberList.Count);

        _members.SelectedIndex = 0;

        Utility.SetActive(gameObject, true);

        transform.SetAsLastSibling();

        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
    }

    public void OnMemberSelect(GameObject item)
    {
        int index = int.Parse(item.name);
        if (_members.SelectedIndex == index)
        {
            OnBtnDetailClick();
        }
        else
        {
            _members.SelectedIndex = index;
        }
    }

    public void OnBtnDetailClick()
    {
        if (MobaGame.Exists)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTeamMember, UIManager.CanvasType.moba_warchess_top, _memberList[_members.SelectedIndex], _memberList, null, true, null);
            UIManager.Instance.GetUI(UIModelName.WarChessOverview).Hide();
            EMMobaWarChessManager.Instance._render.ShowBlurEffect(true);
        }
        else
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTeamMember, UIManager.CanvasType.top, _memberList[_members.SelectedIndex], _memberList,null,false,null);
        }
    }

    bool OnItemUpdate(int index, GameObject item)
    {
        if (index >= _memberList.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UICareerNavTeamItem>().Show(_memberList[index]);

        return true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnBtnDetailClick();
        }
    }
}
