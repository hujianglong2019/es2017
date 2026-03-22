using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UICareerPlayerSelect : MonoBehaviour
{
    public UIScrollViewLayoutGroup _players;

    protected RectTransform _rect;
    protected List<int> _allPlayers;
    protected uint _targetMember;

    public void Show(RectTransform target, int memberID)
    {
        Transform parent = transform.parent;

        if (null == _rect)
            _rect = GetComponent<RectTransform>();

        Utility.SetParent(_rect, target);
        _rect.anchoredPosition = Vector2.zero;

        _targetMember = (uint)memberID;

        _allPlayers = new List<int>();
        for(int i = 0; i < GameManager.Instance._careerGame._playerTeamMembers.Count; i ++)
        {
            uint id = GameManager.Instance._careerGame._playerTeamMembers[i];
            if(id != _targetMember)
                _allPlayers.Add((int)id);
        }

        _players.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnPlayerUpdate), _allPlayers.Count);

        _rect.SetParent(parent);
        transform.SetAsLastSibling();

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void OnPlayerSelect(GameObject item)
    {
        int index = int.Parse(item.name);

        uint player = (uint)_allPlayers[index];
        EMTeam team = GameManager.Instance.GetTeam(0);
        for (int i = 0; i < GameManager.Instance._careerGame._playerTeamMembers.Count; i++)
        {
            if(GameManager.Instance._careerGame._playerTeamMembers[i] == player)
            {
                GameManager.Instance._careerGame._playerTeamMembers[i] = _targetMember;
                team._data.members[i] = (int)_targetMember;
            }
            else if(GameManager.Instance._careerGame._playerTeamMembers[i] == _targetMember)
            {
                GameManager.Instance._careerGame._playerTeamMembers[i] = player;
                team._data.members[i] = (int)player;
            }
        }

        Hide();

        UIManager.Instance.GetUI(UIModelName.CareerPreMatch, UIManager.CanvasType.top).Reopen();
    }

    bool OnPlayerUpdate(int index, GameObject item)
    {
        if (index >= _allPlayers.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UICareerPlayerSelectItem>().Show(_allPlayers[index]);

        return true;
    }
}
