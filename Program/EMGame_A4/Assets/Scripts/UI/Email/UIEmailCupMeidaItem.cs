using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;
using System.Collections.Generic;
using System;

public class UIEmailCupMeidaItem : MonoBehaviour
{
    public Image _icon;
    public Text _dialog;
    public Text _zanNum;
    public Text _caiNum;
    // Use this for initialization
    public void ShowMediaSpeak(int mediaID,EMCup cup,int like,int hate,EmailType type,string dialog,System.Random random)
    {
        LuaManager.CfgMediaPublicity media = LuaManager.Instance.GetPubulicityData(mediaID);
        _icon.sprite = ResourceManager.FindSprite("UI/UIMediaLogo/UIMediaLogo", media.icon);
        
        _zanNum.text = like.ToString();

        _caiNum.text = hate.ToString();

        string content = Language.Instance.GetText(dialog);

        List<int> teams = cup.GetCupTeamRanks();
        if (teams.Contains(GameManager.Instance._game.GetPlayerTeam()._data.id))
        {
            teams.Remove(GameManager.Instance._game.GetPlayerTeam()._data.id);
        }

        int index1 = Utility.Random(random, 0, teams.Count);
        string enemyTeam1 = GameManager.Instance._game.GetTeam(teams[index1]).GetClub()._data.name;

        if (teams.Contains(teams[index1]))
        {
            teams.Remove(teams[index1]);
        }

        int index2 = Utility.Random(random, 0, teams.Count);
        string enemyTeam2 = GameManager.Instance._game.GetTeam(teams[index2]).GetClub()._data.name;

        if (type == EmailType.CupOfficialBegin)//有参数：杯赛名称、等级、玩家战队名称、除玩家外随机1个战队的名称
        {
            try
            {
                if(cup.playerJoin)
                    content = string.Format(content,
                    Language.Instance.GetText(cup.Const.name),
                    cup.Const.type.ToString(),
                    GameManager.Instance._game.GetPlayerClub()._data.name,
                    enemyTeam1);
                else
                    content = string.Format(content,
                    Language.Instance.GetText(cup.Const.name),
                    cup.Const.type.ToString(),
                    enemyTeam1,
                    enemyTeam2);
            }
            catch(Exception ex)
            {
                Utility.LogError(content + ex.Message);
            }
        }
        else//杯赛名称、等级、第一名战队、第二名战队、第三名战队、5位最佳的依次ID
        {
            try
            {
               List<int> TeamRanks = cup.GetCupTeamRanks();
               List<int> BestFive = cup.GetCupFinalBestFive();

               content = string.Format(content,
               Language.Instance.GetText(cup.Const.name),
               cup.Const.type.ToString(),
               GameManager.Instance._game.GetTeam(TeamRanks[0]).GetClub()._data.name,
               GameManager.Instance._game.GetTeam(TeamRanks[1]).GetClub()._data.name,
               GameManager.Instance._game.GetTeam(TeamRanks[2]).GetClub()._data.name,
               GameManager.Instance._game.GetTeamMember(BestFive[0])._data.nickName,
               GameManager.Instance._game.GetTeamMember(BestFive[1])._data.nickName,
               GameManager.Instance._game.GetTeamMember(BestFive[2])._data.nickName,
               GameManager.Instance._game.GetTeamMember(BestFive[3])._data.nickName,
               GameManager.Instance._game.GetTeamMember(BestFive[4])._data.nickName);
            }
            catch (Exception ex)
            {
                Utility.LogError(content + ex.Message);
            }
        }
        _dialog.ShowText(content);
    }
}
