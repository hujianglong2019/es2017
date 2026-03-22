using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UITeamBuildingPlayer : MonoBehaviour
{
    public UITeamBuilding _teamBuilding;
    public int _index;
    public int _row;
    public UITeamMemberHead _head;
    public GameObject _select;
    public GameObject _busy, _warning;
    public List<RectTransform> _other;

    [HideInInspector]
    public int _selectIndex;

    private EMTeamMember _member;
	
    public void Show(EMTeamMember m)
    {
        _member = m;

        bool busy = GameManager.Instance._game._staffManager.IsMemberInTeamBuilding(_member._data.id);
        //bool warning = false;

        foreach (var item in _other)
        {
            item.gameObject.SetActive(false);
        }

        _head.Show(_member);

        _busy.SetActive(busy);
        _warning.SetActive(false);

        ResetSelect();

        switch(_teamBuilding.currentCfgTeamBuilding.type)
        {
            case EMTeamBuildingType.Emotion:
                if(_row == 0) //调解人不能有任何情绪-观望或者情绪-不满、情绪-愤怒
                {
                    if (_member._eventEmotion.Count > 0)
                        _warning.SetActive(true);
                }
                else //被调解人情绪里必须有观望
                {
                    if (!_member.HaveWaitAndSee())
                        _warning.SetActive(true);
                }
                break;
        }
    }

    public void Select()
    {
        if (_row == 0)
        {
            if(_selectIndex < 0)
            {
                if(_teamBuilding._selectedFirst.Count > 0)
                {
                    foreach (var item in _teamBuilding._players[0])
                    {
                        if(_teamBuilding._selectedFirst.Count > 0 && item.gameObject.activeSelf && item._member._data.id == _teamBuilding._selectedFirst[0])
                        {
                            item.ResetSelect();
                        }
                    }
                    _teamBuilding._selectedFirst.Clear();
                }

                _selectIndex = _teamBuilding._selectedFirst.Count;
                _teamBuilding._selectedFirst.Add(_member._data.id);
                //_select.GetComponentInChildren<Text>().text = _selectIndex.ToString();
                _select.SetActive(true);
            }
            else
            {
                _teamBuilding._selectedFirst.Remove(_member._data.id);
                ResetSelect();
            }

            foreach (var item in _teamBuilding._players[1])
            {
                if (item.gameObject.activeSelf)
                {
                    item.ResetSelect();
                }
            }

            foreach (var item in _teamBuilding._players[1])
            {
                if (item.gameObject.activeSelf)
                {
                    item.ResetOther();
                }
            }
        }
        else
        {
            if (_selectIndex < 0)
            {
                if(_teamBuilding._selectedFirst.Count == 0)
                {
                    Debug.Log("必须有组织人!!");
                    return;
                }

                if(_teamBuilding._selected.Count + 1 >= _teamBuilding.currentCfgTeamBuilding.memberCount[1])
                {
                    Debug.Log("达到人数上限!!");
                    return;
                }

                _selectIndex = _teamBuilding._selected.Count;
                _teamBuilding._selected.Add(_member._data.id);
                //_select.GetComponentInChildren<Text>().text = _selectIndex.ToString();
                _select.SetActive(true);
            }
            else
            {
                //foreach (var item in _teamBuilding._players[_row])
                //{
                //    if (item.gameObject.activeSelf)
                //        item.ResetSelect();
                //}
                _teamBuilding._selected.Remove(_member._data.id);
                ResetSelect();
            }
        }

        _teamBuilding.OnPlayerClick();
    }

    public void ResetOther()
    {
        foreach (var item in _other)
        {
            item.gameObject.SetActive(false);
        }

        bool busy = _busy.activeSelf;
        bool warning = false;
        for (int i = 0; i < _teamBuilding._selectedFirst.Count; i++)
        {
            int id = _teamBuilding._selectedFirst[i];
            if (id != _member._data.id)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(id);
                if (null != member)
                {
                    RectTransform item = GetOtherItem();
                    RelationState relation = _member.GetTeamMemberRelationState(member);
                    //item.FindChild("name").GetComponent<Text>().text = member._data.nickName;
                    item.GetComponentInChildren<UITeamRelationText>().Show(relation);
                    item.gameObject.SetActive(true);

                    if (!busy && !warning)
                    {
                        bool needWarning = true;
                        foreach (var r in _teamBuilding.currentCfgTeamBuilding.scope)
                        {
                            if (r == (int)relation)
                            {
                                needWarning = false;
                                break;
                            }
                        }
                        warning = needWarning;
                    }
                }
            }
            else
            {
                warning = true;
            }
        }

        if (!busy)
        {
            switch (_teamBuilding.currentCfgTeamBuilding.type)
            {
                case EMTeamBuildingType.Emotion:
                    if (_row == 0) //调解人不能有任何情绪-观望或者情绪-不满、情绪-愤怒
                    {
                        if (_member._eventEmotion.Count > 0)
                            warning = true;
                    }
                    else //被调解人情绪里必须有观望
                    {
                        if (!_member.HaveWaitAndSee())
                            warning = true;
                    }
                    break;
            }

            _warning.SetActive(warning);
        }
        else
            _warning.SetActive(false);
    }

    public void ResetSelect()
    {
        _selectIndex = -1;
        _select.SetActive(false);

        if (_row == 1 && _teamBuilding._selected.Contains(_member._data.id))
            _teamBuilding._selected.Remove(_member._data.id);
        if (_row == 0 && _teamBuilding._selectedFirst.Contains(_member._data.id))
            _teamBuilding._selectedFirst.Remove(_member._data.id);
    }

    private void HideAllOther()
    {
        foreach (var item in _other)
        {
            item.gameObject.SetActive(false);
        }
    }

    private RectTransform GetOtherItem()
    {
        for (int i = 0; i < _other.Count; i++)
        {
            if (!_other[i].gameObject.activeSelf)
                return _other[i];
        }

        RectTransform item = Instantiate(_other[0]);
        item.SetParent(_other[0].parent);
        item.localScale = Vector3.one;
        item.localPosition = Vector3.zero;
        item.anchoredPosition = _other[0].anchoredPosition - new Vector2(0, _other[0].sizeDelta.y * _other.Count);
        _other.Add(item);
        return item;
    }
}
