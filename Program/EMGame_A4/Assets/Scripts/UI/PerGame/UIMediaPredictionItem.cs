using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIMediaPredictionItem : MonoBehaviour
{
    public Text _team1Name;
    public Text _score;
    public Text _team2Name;
    public Text _mediaName;
    public Text _medisContent;

    public void Show(EMMediaPredictionData data)
    {
        _mediaName.ShowText(data.mediaName);
        _medisContent.ShowText(data.descriptionStr);
        _team1Name.text = GameManager.Instance._game.GetTeam(data.team1Id).GetName();
        _team2Name.text = GameManager.Instance._game.GetTeam(data.team2Id).GetName();
    }
}
