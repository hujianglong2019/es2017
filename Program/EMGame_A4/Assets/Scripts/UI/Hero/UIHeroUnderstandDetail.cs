using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIHeroUnderstandDetail : UIHeroDetail
{
    public Text _title;
    public HeroIcon _icon;

    public override void Show(EMTeamMember member, int hero, RectTransform target)
    {
        base.Show(member, hero, target);

        LuaManager.CfgChampions cfg = LuaManager.Instance._cfgGetHeroData(hero);
        _title.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.HEROSIMPLEDETAIL.TITLE"), XL.Game.Language.Language.Instance.GetText(cfg.name));
        _icon.Show(hero);
    }
}
