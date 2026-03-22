using UnityEngine;
using System.Collections.Generic;

public class UITeamTacticsDevelopInfoFps : MonoBehaviour
{
    public UITeamTacticsDevelopInfoFpsItem _totalLevelInfo;
    public List<UITeamTacticsDevelopInfoFpsItem> _mapLevelInfos;

    public void Show(EMTeam myTeam)
    {
        while(_mapLevelInfos.Count<GameManager.Instance._game.FpsMapDatas.Count)
        {
            UITeamTacticsDevelopInfoFpsItem item = GameObject.Instantiate(_mapLevelInfos[0]);
            item.transform.SetParent(_mapLevelInfos[0].transform.parent);
            item.transform.localPosition = _mapLevelInfos[0].transform.localPosition;
            item.transform.localScale = _mapLevelInfos[0].transform.localScale;
            item.transform.localRotation = _mapLevelInfos[0].transform.localRotation;
            _mapLevelInfos.Add(item);
        }

        foreach(var info in _mapLevelInfos)
        {
            Utility.SetActive(info.gameObject, false);
        }
        
        List<EMTeam> teams = new List<EMTeam>();
        foreach(var t in myTeam.GetCurrentLeague().GetCurrentSeason()._teams)
        {
            teams.Add(GameManager.Instance._game.GetTeam(t));
        }

        List<UIFpsMapEditorSelect.CfgFpsMap> map = GameManager.Instance._game.FpsMapDatasList;

        float allProficiency = 0;
        for (int i = 0; i < map.Count; i++)
        {
            UIFpsMapEditorSelect.CfgFpsMap mapdata = map[i];

            float allMapProficiency = 0;
            foreach(var t in teams)
            {
                float all = 0;
                foreach (var member in t.GetAllTeamMember())
                {
                    all += member.GetFpsMapProficiency(map[i].mapID).level;
                }

                allMapProficiency += all / t.GetAllTeamMember().Count;
            }

            float averageProficiency = (float)allMapProficiency / teams.Count;


            float myall = 0;
            foreach (var member in  myTeam.GetAllTeamMember())
            {
                myall += member.GetFpsMapProficiency(map[i].mapID).level;
            }

            allMapProficiency = myall / myTeam.GetAllTeamMember().Count;
            allProficiency += allMapProficiency;

            _mapLevelInfos[i].Show(mapdata, 5, averageProficiency, allMapProficiency);
        }


        _totalLevelInfo.Show(null, 5, allProficiency, allProficiency);


    }
}
