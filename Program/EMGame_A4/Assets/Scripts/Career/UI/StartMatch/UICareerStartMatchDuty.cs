using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerStartMatchDuty : MonoBehaviour
{
    public UIScrollViewLayoutGroup _players;
    public List<RectTransform> _dutys;
    public List<RectTransform> _positionAnim;

    protected bool _inited;

    public void Reset()
    {
        _inited = false;
    }

    void Init()
    {
        _inited = true;

        GameManager.Instance.GetTeamMember((int)GameManager.Instance._careerGame._playerTeamMembers[0]).mobaWarchessPosition = 2;
        GameManager.Instance.GetTeamMember((int)GameManager.Instance._careerGame._playerTeamMembers[1]).mobaWarchessPosition = 1;
        GameManager.Instance.GetTeamMember((int)GameManager.Instance._careerGame._playerTeamMembers[2]).mobaWarchessPosition = 0;
        GameManager.Instance.GetTeamMember((int)GameManager.Instance._careerGame._playerTeamMembers[3]).mobaWarchessPosition = 3;
        GameManager.Instance.GetTeamMember((int)GameManager.Instance._careerGame._playerTeamMembers[4]).mobaWarchessPosition = 4;
    }

    public void Show()
    {
        if (!_inited)
        {
            Init();
        }

        Utility.SetActive(gameObject, true);

        _players.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnPlayerUpdate), 5);

        ShowDuty();
        ShowDutyAnim(false);

        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }

    public void ShowDuty()
    {
        foreach (var duty in _dutys)
        {
            for (int i = 0; i < 5; i++)
            {
                GameObject obj = duty.Find("Positions").GetChild(i).gameObject;
                obj.SetActive(false);
                obj.GetComponent<Image>().enabled = false;
                obj.transform.GetChild(0).gameObject.SetActive(false);
            }
        }

        for (int i = 0; i < 5; i++)
        {
            uint id = GameManager.Instance._careerGame._playerTeamMembers[i];
            EMTeamMember member = GameManager.Instance.GetTeamMember((int)id);
            _dutys[member.mobaWarchessPosition].Find("Positions").GetChild((int)member.MobaPosition).gameObject.SetActive(true);
        }
    }

    public void ShowDutyAnim(bool anim = true)
    {
        StartCoroutine("move", anim);
    }

    IEnumerator move(bool anim)
    {
        yield return new WaitForSeconds(0.1F);

        Canvas canvas = this.GetComponentInParent<Canvas>();

        for (int playerIndex = 0; playerIndex < 5; playerIndex++)
        {
            uint id = GameManager.Instance._careerGame._playerTeamMembers[playerIndex];
            EMTeamMember member = GameManager.Instance.GetTeamMember((int)id);
            GameObject target = _dutys[member.mobaWarchessPosition].Find("Positions").GetChild((int)member.MobaPosition).gameObject;
            Vector3 ScreenPoint = canvas.worldCamera.WorldToScreenPoint(target.transform.position);
            Vector2 pos;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_positionAnim[0].parent.transform as RectTransform, ScreenPoint, canvas.worldCamera, out pos))
            {
                if (anim)
                    _positionAnim[(int)member.MobaPosition].DOAnchorPos(pos, 0.5F);
                else _positionAnim[(int)member.MobaPosition].anchoredPosition = pos;
            }
        }
    }
    public int GetDutyMemberCount(int duty)
    {
        int count = 0;
        Transform positions = _dutys[duty].Find("Positions");
        for (int i = 0; i < positions.childCount; i++)
        {
            if (positions.GetChild(i).gameObject.activeSelf)
                count++;
        }

        return count;
    }

    bool OnPlayerUpdate(int index, GameObject item)
    {
        if (index >= 5)
            return false;

        item.GetComponent<UICareerStartMatchDutyItem>().Show(index);

        return true;

    }
}
