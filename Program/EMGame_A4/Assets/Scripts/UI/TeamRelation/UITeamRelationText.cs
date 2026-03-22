using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamRelationText : MonoBehaviour
{
    private UITeamRelation _relation;
    public RectTransform _transform;
    public Text _text;
    public Image _bg;

    public void Show(RelationState state)
    {
        _text.ShowText("STRINGS.CONFIG.TEAM_RELATION." + state.ToString().ToUpper());

        if (null == _relation)
            _relation = (UIManager.Instance.GetUI(UIModelName.TeamRelationManager, UIManager.CanvasType.normal) as UITeamRelationManager)._relation;
        _bg.color = _relation._relationArrowColor[(int)state + 2];
    }
	
    public void Show(RelationState state, Vector2 pos)
    {
        Show(state);
        _transform.anchoredPosition = pos;
        gameObject.SetActive(true);
    }
}
