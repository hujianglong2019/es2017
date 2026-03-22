using System;
using UnityEngine;
using System.Collections.Generic;

[Serializable]
public class EMGameSetting
{
    /// <summary>
    /// 可选邮件的开启关闭设置
    /// </summary>
    private Dictionary<EmailType, bool> _emailEnable = new Dictionary<EmailType, bool>();

    /// <summary>
    /// 可选邮件的自动回复设置
    /// </summary>
    private Dictionary<EmailType, bool> _emailAuto = new Dictionary<EmailType, bool>();

    public EMGameSetting()
    {
        SetEmailAuto(EmailType.TeamBuildResult_Character, true);
        SetEmailAuto(EmailType.TeamBuildResult_Mood, true);
        SetEmailAuto(EmailType.TeamBuildResult_Morale, true);

        SetEmailAuto(EmailType.ClubFacilityRomeLevelUp, true);
        SetEmailAuto(EmailType.ClubPublicityResult, true);
        SetEmailAuto(EmailType.ClubEndorsementResult, true);

        SetEmailAuto(EmailType.CupSecretaryEnd, true);

        SetEmailAuto(EmailType.StaffPositionUnlock, true);
        SetEmailAuto(EmailType.StaffRecruitStyleUnlock, true);
    }


    public void SetEmailEnable(EmailType emailTpye,bool value)
    {
        if (_emailEnable == null)
            _emailEnable = new Dictionary<EmailType, bool>();

        if (!_emailEnable.ContainsKey(emailTpye))
            _emailEnable.Add(emailTpye,true);

        _emailEnable[emailTpye] = value;
    }

    public bool GetEmailEnable(EmailType emailTpye)
    {
        if (_emailEnable == null)
            _emailEnable = new Dictionary<EmailType, bool>();

        if (!_emailEnable.ContainsKey(emailTpye))
           return true;

        return _emailEnable[emailTpye];
    }

    public void SetEmailAuto(EmailType emailTpye, bool value)
    {
        if (_emailAuto == null)
            _emailAuto = new Dictionary<EmailType, bool>();

        if (!_emailAuto.ContainsKey(emailTpye))
            _emailAuto.Add(emailTpye, false);

        _emailAuto[emailTpye] = value;
    }

    public bool GetEmailAuto(EmailType emailTpye)
    {
        if (_emailAuto == null)
            _emailAuto = new Dictionary<EmailType, bool>();

        if (!_emailAuto.ContainsKey(emailTpye))
            return false;

        return _emailAuto[emailTpye];
    }
}
