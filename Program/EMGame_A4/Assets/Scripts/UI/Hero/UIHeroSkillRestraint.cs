using UnityEngine;
using System.Collections;
using XL.Game.Language;
using TMPro;

public class UIHeroSkillRestraint : UIBase
{
    protected UICenter _center;
    public UIHeroSkillRestraintDetail _detail;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;
        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);
        _center._title.ShowText("STRINGS.UI.MOBA_SKILL_HELP.SKILLRESTRAINT");
        _center.ShowTime(false);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _detail.Show();
    }

    public void Close()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.HeroSkillRestraint, UIManager.CanvasType.top);
    }
}
