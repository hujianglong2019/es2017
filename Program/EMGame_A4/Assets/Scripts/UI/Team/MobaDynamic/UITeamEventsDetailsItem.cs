using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.UI;

public class UITeamEventsDetailsItem : MonoBehaviour
{
    public Image _knife;
    public HeroIcon _killer;
    public HeroIcon[] _beKilled;

    private Color Blue = new Color(41 / 255, 192 / 255f, 207 / 255f, 255 / 255f);
    private Color Red = new Color(203 / 255f, 48 / 255f, 79 / 255f, 255 / 255f);

    public void ShowItemTower(MobaGame.TowerEvent tower)
    {
        if (tower.IsBlueTeam)
            _knife.color = Blue;
        else
            _knife.color = Red;

        if(tower.AttackActor.ChessMode)
            _killer.Show(tower.AttackActor._mobaPlayerChampionNew._champion.ID);
        else
            _killer.Show(tower.AttackActor._mobaPlayerChampion._champion.id);

        for (int i = 0; i < tower.TowerNum; i++)
        {
            _beKilled[i].gameObject.SetActive(true);
            _beKilled[i].Icon.sprite = ResourceManager.FindSprite("UI/common", "tower");
            if (tower.IsBlueTeam)
                _beKilled[i].Icon.color = Blue;
            else
                _beKilled[i].Icon.color = Red;

        }
    }

    public void ShowItemKill(MobaGame.KillEvent kill)
    {
        if (kill.IsBlueTeam)
            _knife.color = Blue;
        else
            _knife.color = Red;

        if (GameManager.Instance._gameMode == GameMode.Club)
        {
            _killer.Show(kill.KillActor._mobaPlayerChampion._champion.id);

            for (int i = 0; i < kill.BeKillActor.Count; i++)
            {
                _beKilled[i].gameObject.SetActive(true);
                _beKilled[i].Show(kill.BeKillActor[i]._mobaPlayerChampion._champion.id);
            }
        }
        else
        {
            _killer.Show(kill.KillActor._mobaPlayerChampionNew._champion.ID);

            for (int i = 0; i < kill.BeKillActor.Count; i++)
            {
                _beKilled[i].gameObject.SetActive(true);
                _beKilled[i].Show(kill.BeKillActor[i]._mobaPlayerChampionNew._champion.ID);
            }
        }
    }
}
