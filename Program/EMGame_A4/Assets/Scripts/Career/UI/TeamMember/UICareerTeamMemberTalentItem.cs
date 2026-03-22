using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerTeamMemberTalentItem : MonoBehaviour
{
    public Text _name;
    public Text _desc;

    public void Show(uint talentID)
    {
        CfgCareerTalent cfgTalent = GameManager.Instance._careerGame._talentManager.GetTalent(talentID);
        if(null != cfgTalent)
        {
            _name.text = XL.Game.Language.Language.Instance.GetText(cfgTalent._name);
            _desc.text = EMCareerUtility.GetTalentDescription(cfgTalent);

            string require = "";
            foreach (var item in cfgTalent._heroRequire)
            {
                if(item != EMCharacter.NONE)
                {
                    require += "[" + XL.Game.Language.Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CHARACTER." + item.ToString()) + "] ";
                }
            }

            if(!string.IsNullOrEmpty(require))
            {
                _desc.text += "\n" + string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.TALENT_CHAMPION_REQUIRE"), " " + require);
            }
        }
    }
}
