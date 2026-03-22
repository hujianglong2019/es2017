using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class UICareerSkillInfo : UICareerBase
{
    public TextMeshProUGUI _dartName, _meleeName, _pokeName, _supportName, _commonName;
    public TextMeshProUGUI _descBase, _descSupport, _descCommon;
    private Action _callback;

    public void Show()
    {
        _dartName.text = LanguageManager.Instance.GetText("STRINGS.UI.MOBA_BP.DART_MOBASKILL");
        _meleeName.text = LanguageManager.Instance.GetText("STRINGS.UI.MOBA_BP.MELEEATTACK_MOBASKILL");
        _pokeName.text = LanguageManager.Instance.GetText("STRINGS.UI.MOBA_BP.REMOTEPOKE_MOBASKILL");
        _supportName.text = LanguageManager.Instance.GetText("STRINGS.UI.MOBA_BP.PROTECT_MOBASKILL");
        _commonName.text = LanguageManager.Instance.GetText("STRINGS.UI.MOBA_BP.COMMON_MOBASKILL");

        _descBase.text = LanguageManager.Instance.GetText("STRINGS.UI.MOBA_SKILL_HELP.CARRER_RESTRAINT_DESC_BASE");
        _descSupport.text = LanguageManager.Instance.GetText("STRINGS.UI.MOBA_SKILL_HELP.CARRER_RESTRAINT_DESC_SUPPORT");
        _descCommon.text = LanguageManager.Instance.GetText("STRINGS.UI.MOBA_SKILL_HELP.CARRER_RESTRAINT_DESC_COMMON");
    }

    protected override void Awake()
    {
        base.Awake();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
        Show();

        if (argument.Length > 0)
            _callback = argument[0] as Action;
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if (_callback != null)
            _callback();
    }

    public override void Reopen()
    {
        base.Reopen();
        this.GetComponent<CanvasGroup>().alpha = 1F;
    }

    public override void Hide()
    {
        this.GetComponent<CanvasGroup>().alpha = 0F;
    }
}
