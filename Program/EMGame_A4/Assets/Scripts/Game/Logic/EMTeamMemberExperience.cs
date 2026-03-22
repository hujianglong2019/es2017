using System;
using System.Collections.Generic;


/// <summary>
/// 经验
/// </summary>
public partial class EMTeamMember
{
    private float _experienceCurrent;
    public float experienceCurrent { get { return _experienceCurrent; } }

    public float AddExperience(float exp)
    {
        _experienceCurrent += exp;
        if (_experienceCurrent > _data.experienceMax)
        {
            _experienceCurrent = _data.experienceMax;
            exp -= _experienceCurrent - _data.experienceMax;
        }
        return exp;
    }

}