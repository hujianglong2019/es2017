using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamRelationPlayer : MonoBehaviour
{
    public UITeamRelation _relation;
    public UITeamMemberHead _head;
    public bool _refreshRelation;

    //public Image _relationArrow;
    //public Text _relationText;

    private RectTransform _rectTransform;
    public RectTransform rectTransform { get { if (null == _rectTransform) _rectTransform = GetComponent<RectTransform>(); return _rectTransform; } }

    private EMTeamMember _member;

    public void Show(EMTeamMember member)
    {
        _member = member;
        _head.Show(member);

        //if(null != _relationArrow)
        //{
        //    RelationState state = member.GetTeamMemberRelationState(_relation.currentPlayer);
        //    _relationArrow.color = _relation._relationArrowColor[(int)state + 2];
        //    _relationText.ShowText("relation." + state.ToString().ToLower());
        //}
    }

    public void OnClick()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _member._data.id);
        if(_refreshRelation)
        {
            _relation.RefreshRelation(_member);
        }
    }

    public bool IsSelected(EMTeamMember member)
    {
        return _member == member;
    }
}
