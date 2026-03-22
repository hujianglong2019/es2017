using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using System;

public class UITeamMemberFPSMapPool : MonoBehaviour
{
    public UIExpBar _depth;
    public List<UIFPSMapPoolItem> _maps;

    private EMTeamMember _member;

    void Awake()
    {
         
    }

    public void Show(EMTeamMember member)
    {
        _member = member;

        _depth.ShowBar(member.FpsSkillCost / 100f * 10, member._data.skillLimit / 100f * 10);
        _depth.SetHint((int)member.FpsSkillCost + " / " + member._data.skillLimit);

        for (int i=0;i< GameManager.Instance._game.FpsMapDatasList.Count;i++)
        {
            if(i>=_maps.Count)
            {
                UIFPSMapPoolItem mapItem = GameObject.Instantiate(_maps[0]);
                mapItem.transform.SetParent(_maps[0].transform.parent);
                mapItem.transform.localScale = _maps[0].transform.localScale;
                _maps.Add(mapItem);
            }
            _maps[i].Show(_member.GetFpsMapProficiency(GameManager.Instance._game.FpsMapDatasList[i].mapID));
        }

        for(int i = GameManager.Instance._game.FpsMapDatasList.Count;i< _maps.Count;i++)
        {
            Utility.SetActive(_maps[i].gameObject, false);
        }

    }

 

 

     
}
