using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamTacticFPSInstructionTeam : MonoBehaviour
{
    protected EMTeam _team;

    public Slider[] _teamInstructions;

    public void OnTeamInstructionValueChanged(Slider slider)
    {
        if (null != _team)
        {
            int i = int.Parse(slider.name);
            _team._data.fpsLineupData.teamInstruction[i] = (int)(slider.value * 5);
            if (_team._data.fpsLineupData.teamInstruction[i] > 4)
                _team._data.fpsLineupData.teamInstruction[i] = 4;
        }
    }


    public void OnTeamInstruction1ValueChanged(float value)
    {
        _team._data.fpsLineupData.teamInstruction[0] = (int)value * 5;
    }

    public void OnTeamInstruction2ValueChanged(float value)
    {
        _team._data.fpsLineupData.teamInstruction[1] = (int)value * 5;
    }

    public void OnTeamInstruction3ValueChanged(float value)
    {
        _team._data.fpsLineupData.teamInstruction[2] = (int)value * 5;
    }

    public void Show(EMTeam team)
    {
        _team = team;
        for (int i = 0; i < _team._data.fpsLineupData.teamInstruction.Length; i++)
        {
            _teamInstructions[i].value = (float)_team._data.fpsLineupData.teamInstruction[i] / 5;
        }
    }
}
