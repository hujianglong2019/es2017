using UnityEngine;
using System.Collections;
using XL.Game.Language;
using TMPro;

public class UIHeroSkillRestraintDetail : MonoBehaviour
{
    public TextMeshProUGUI _dartName, _meleeName, _pokeName, _supportName, _commonName;
    public TextMeshProUGUI _descBase, _descSupport, _descCommon, _descHero;
    public UIHeroPoolItem _hero1, _hero2, _hero3;

    public void Show()
    {
        _dartName.text = Language.Instance.GetText("STRINGS.UI.MOBA_BP.DART_MOBASKILL");
        _meleeName.text = Language.Instance.GetText("STRINGS.UI.MOBA_BP.MELEEATTACK_MOBASKILL");
        _pokeName.text = Language.Instance.GetText("STRINGS.UI.MOBA_BP.REMOTEPOKE_MOBASKILL");
        _supportName.text = Language.Instance.GetText("STRINGS.UI.MOBA_BP.PROTECT_MOBASKILL");
        _commonName.text = Language.Instance.GetText("STRINGS.UI.MOBA_BP.COMMON_MOBASKILL");

        _descBase.text = Language.Instance.GetText("STRINGS.UI.MOBA_SKILL_HELP.RESTRAINT_DESC_BASE");
        _descSupport.text = Language.Instance.GetText("STRINGS.UI.MOBA_SKILL_HELP.RESTRAINT_DESC_SUPPORT");
        _descCommon.text = Language.Instance.GetText("STRINGS.UI.MOBA_SKILL_HELP.RESTRAINT_DESC_COMMON");
        _descHero.text = Language.Instance.GetText("STRINGS.UI.MOBA_SKILL_HELP.RESTRAINT_DESC_HERO");

        int id = 1;
        while (!LuaManager.Instance._champions.ContainsKey(id) && id < 100)
        {
            id++;
        }
        _hero1.Show(new EMTeamMember.MemberSkillData(id, 5));
        id++;
        while (!LuaManager.Instance._champions.ContainsKey(id) && id < 100)
        {
            id++;
        }
        _hero2.Show(new EMTeamMember.MemberSkillData(id, 4));
        id++;
        while (!LuaManager.Instance._champions.ContainsKey(id) && id < 100)
        {
            id++;
        }
        _hero3.Show(new EMTeamMember.MemberSkillData(id, 3));
    }
}
