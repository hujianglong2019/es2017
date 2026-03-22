using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SimUIMobaGameEndResultStatItem : MonoBehaviour
{
    public Image _heroIcon;
    public Text _heroName, _eco,_lastHit, _outPut, _suffer, _rating;
    public GameObject _mvpWin, _mvpLose;

    public void Show(MobaCorePlayer player, bool[] highLight, EMMatch.DMatchResultPerson[] team)
    {
        if (MobaUIController.Instance._careerMode)
        {
            CfgChampionNew champ = player._mobaPlayerChampionNew._champion;
            _heroIcon.sprite = champ._image;
            _heroName.ShowText(champ._name);
        }
        else
        {
            LuaManager.CfgChampions champ = LuaManager.Instance._champions[player._mobaPlayerChampion._champion.id];
            _heroIcon.sprite = ResourceManager.GetherosHeadDataTexture("HerosData", champ.image, Vector2.zero);
            _heroName.ShowText(champ.name);
        }
 
        _eco.text = ((int)player.GoldHave).ToString("N0");
        _lastHit.text = ((int)player._playerStatistics.killCreep).ToString("N0");
        _outPut.text = ((int)player.OutPut).ToString("N0");
        _suffer.text = ((int)player.SufferDamage).ToString("N0");

        _rating.text = team[(int)player._playerPosition].rating.ToString("0.00");

        _eco.color = highLight[0] ? Color.yellow : Color.white;
        _lastHit.color = highLight[1] ? Color.yellow : Color.white;
        _outPut.color = highLight[2] ? Color.yellow : Color.white;
        _suffer.color = highLight[3] ? Color.yellow : Color.white;
        _rating.color = highLight[4] ? Color.yellow : Color.white;

        if(null != _mvpWin)
        {
            Utility.SetActive(_mvpWin, MobaGame.Instance.GetTeam(player._side)._statistics._score > 0 && highLight[5]);
        }

        if(null != _mvpLose)
        {
            Utility.SetActive(_mvpLose, MobaGame.Instance.GetTeam(player._sideD)._statistics._score > 0 && highLight[5]);
        }
    }
}
