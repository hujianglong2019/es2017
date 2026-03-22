using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIGameAdvise : UIBase {

    public List<UIGameAdvisePlayer> _playerAdvises;
    public List<UIGameAdviseStaff> _staffAdvises;
    public List<UIGameAdviseClub> _clubAdvises;

    protected override void Awake()
    {
        base.Awake();
    }

    public override void Reopen()
    {
        base.Reopen();
        Open();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        GameManager.Instance._game.GameAdvise.UpdateGameAdvise();

        //teammember advise
        List<EMTeamMember> members = GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember();
        int index = 0;
        for (int i=0;i < members.Count;i++)
        {
            if (GameManager.Instance._game.GameAdvise._playerAdvises.ContainsKey(members[i]._data.id))
            {
                if(GameManager.Instance._game.GameAdvise._playerAdvises[members[i]._data.id].Count>0)
                {
                    if(index>= _playerAdvises.Count)
                    {
                        UIGameAdvisePlayer Item = GameObject.Instantiate(_playerAdvises[0]);
                        Item.transform.SetParent(_playerAdvises[0].transform.parent);
                        Item.transform.localScale = _playerAdvises[0].transform.localScale;
                        _playerAdvises.Add(Item);
                    }

                    _playerAdvises[index].Show(members[i],GameManager.Instance._game.GameAdvise._playerAdvises[members[i]._data.id]);
                    index++;
                }
            }
        }

        for (int i = index; i < _playerAdvises.Count; i++)
        {
            Utility.SetActive(_playerAdvises[i].gameObject, false);
        }

        if(index==0)
        {
            Utility.SetActive(_playerAdvises[0].transform.parent.parent.gameObject, false);
        }
        else
        {
            Utility.SetActive(_playerAdvises[0].transform.parent.parent.gameObject, true);
        }


        //staff advise
        List<int> observers = GameManager.Instance._game._staffManager.observers;
        index = 0;
        for (int i = 0; i < observers.Count; i++)
        {
            if (GameManager.Instance._game.GameAdvise._staffAdvises.ContainsKey(observers[i]))
            {
                if (GameManager.Instance._game.GameAdvise._staffAdvises[observers[i]].Count > 0)
                {
                    if (index >= _staffAdvises.Count)
                    {
                        UIGameAdviseStaff Item = GameObject.Instantiate(_staffAdvises[0]);
                        Item.transform.SetParent(_staffAdvises[0].transform.parent);
                        Item.transform.localScale = _staffAdvises[0].transform.localScale;
                        _staffAdvises.Add(Item);
                    }

                    _staffAdvises[index].Show(GameManager.Instance._game.GetStaff(observers[i]), GameManager.Instance._game.GameAdvise._staffAdvises[observers[i]]);
                    index++;
                }
            }
        }


        for (int i = index;i < _staffAdvises.Count;i++)
        {
            Utility.SetActive(_staffAdvises[i].gameObject, false);
        }

        if (index == 0)
        {
            Utility.SetActive(_staffAdvises[0].transform.parent.parent.gameObject, false);
        }
        else
        {
            Utility.SetActive(_staffAdvises[0].transform.parent.parent.gameObject, true);
        }

        //club advise
        for (int i=0;i< GameManager.Instance._game.GameAdvise._clubAdvises.Count;i++)
        {
            if (i >= _clubAdvises.Count)
            {
                UIGameAdviseClub Item = GameObject.Instantiate(_clubAdvises[0]);
                Item.transform.SetParent(_clubAdvises[0].transform.parent);
                Item.transform.localScale = _clubAdvises[0].transform.localScale;
                _clubAdvises.Add(Item);
            }
            _clubAdvises[i].Show(GameManager.Instance._game.GetPlayerClub(), GameManager.Instance._game.GameAdvise._clubAdvises[i]);
        }

        for (int i = GameManager.Instance._game.GameAdvise._clubAdvises.Count; i < _clubAdvises.Count; i++)
        {
            Utility.SetActive(_clubAdvises[i].gameObject, false);
        }

        if (GameManager.Instance._game.GameAdvise._clubAdvises.Count == 0)
        {
            Utility.SetActive(_clubAdvises[0].transform.parent.parent.gameObject, false);
        }
        else
        {
            Utility.SetActive(_clubAdvises[0].transform.parent.parent.gameObject, true);
        }

    }

}