using System;
using System.Collections.Generic;


/// <summary>
/// 耐力
/// </summary>
public partial class EMTeamMember
{
    private int _enduranceCurrent;
    public int enduranceCurrent { get { return _enduranceCurrent; } }

    private float _addRoomEndurance;

    public float AddRoomEndurance
    {
        get
        {
            return _addRoomEndurance;
        }

        set
        {
            _addRoomEndurance = value;
            if(_addRoomEndurance>1)
            {
                AddEndurance(1);
                _addRoomEndurance -= 1;
            }
        }

    }

    public void AddEndurance(int value)
    {
        _enduranceCurrent += value;

        if (_enduranceCurrent > _data.endurance) _enduranceCurrent = _data.endurance;
        if (_enduranceCurrent < 0) _enduranceCurrent = 0;
    }



    public void ResetEndurance()
    {
        _enduranceCurrent = _data.endurance;
    }
}