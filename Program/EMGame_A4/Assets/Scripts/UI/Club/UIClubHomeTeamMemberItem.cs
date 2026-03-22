using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class UIClubHomeTeamMemberItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public UITeamMemberHead _head;
    public Image _bg;
    public Image _nation;
    public Text _age;
    public UIOverallStar _overRall;

    public Color[] _colors;

    private int _index = 0;
    private EMTeamMember _member;
    private UIScrollView2 _scroll;

    public void Init(UIScrollView2 scroll)
    {
        _scroll = scroll;
    }

    public void Show(EMTeamMember member, int index)
    {
        _index = index % 2;
        _bg.color = _colors[_index];
        _member = member;
        _head.Show(member);
        _nation.sprite = ResourceManager.FindSprite("UI/nation", member._data.nation.ToString());
        _age.text = member.Age.ToString();
        _overRall.Show(_member.Potential / 100, _member.Overall / 100);
    }

    public void OnClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        //iTween.ScaleFrom(gameObject, iTween.Hash("scale", new Vector3(0.9f, 0.9f, 0.9f), "time", 0.1f, "easetype", iTween.EaseType.easeInOutBack));
        _scroll.SelectedIndex = int.Parse(gameObject.name);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _member._data.id);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _bg.color = _colors[2];
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _bg.color = _colors[_index];
    }
}
