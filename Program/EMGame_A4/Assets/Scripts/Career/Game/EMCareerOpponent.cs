using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EMCareerOpponent : EMCareerRole
{
    public CfgCareerRole CfgNPC
    {
        get
        {
            return GameManager.Instance._careerGame._roleManager.GetRole(_id);
        }
    }

    public override void Init(CfgCareerRole cfg)
    {
        base.Init(cfg);

        //ResetSkills(cfg._skills);

    }

    public override EMTeamMember GetTeamMember()
    {
        EMTeamMember member = base.GetTeamMember();
        member._data.id = (int)_id * -1;
        return member;
    }

    #region Base Info
    public override Sprite GetRoleHalfImage()
    {
        return CfgNPC._imageHalf;
    }

    public override Sprite GetRoleHeadImage()
    {
        return CfgNPC._imageHead;
    }

    #endregion
}