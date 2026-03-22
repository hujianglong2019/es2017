using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIMoraleDetail : UIAnchoredPanel
{
    public GameObject _selfPanel, _otherPanel;

    public Text _moraleState;
    public Text _moraleValue;
    public Text _fixed;
    public Text _change;

    public void Show(EMTeamMember member, RectTransform target)
    {
        if (null == _self)
            _self = GetComponent<RectTransform>();

        _target = target;

        if(member.IsPlayerMember())
        {
            Utility.SetActive(_selfPanel, true);
            Utility.SetActive(_otherPanel, false);
        }
        else
        {
            Utility.SetActive(_selfPanel, false);
            Utility.SetActive(_otherPanel, true);
        }

        switch (member.moraleState)
        {
            case MoraleState.High:
                _moraleState.text = Language.Instance.GetText("STRINGS.CONFIG.MORALE.HIGH");
                _moraleValue.color = new Color(0, 1, 0, 1);
                break;
            case MoraleState.Good:
                _moraleState.text = Language.Instance.GetText("STRINGS.CONFIG.MORALE.GOOD");
                _moraleValue.color = new Color(0.5f, 1, 0, 1);
                break;
            case MoraleState.Normal:
                _moraleState.text = Language.Instance.GetText("STRINGS.CONFIG.MORALE.NORMAL");
                _moraleValue.color = new Color(1, 1, 0, 1);
                break;
            case MoraleState.Bad:
                _moraleState.text = Language.Instance.GetText("STRINGS.CONFIG.MORALE.BAD");
                _moraleValue.color = new Color(1, 0.5f, 0, 1);
                break;
            case MoraleState.Poor:
                _moraleState.text = Language.Instance.GetText("STRINGS.CONFIG.MORALE.POOR");
                _moraleValue.color = new Color(1, 0, 0, 1);
                break;
        }

        _moraleValue.text = member.GetMorale().ToString("0.0");

        string fixedContent = "";
        if(member.GetMoraleEmotionEffect() != 0)
        {
            fixedContent += GetTargetString(Language.Instance.GetText("STRINGS.CONFIG.MORALE.MORALEACCOUNT"), member.GetMoraleEmotionEffect()) + "\n";
        }
        if(member.GetMoraleEnduranceEffect() != 0)
        {
            fixedContent += GetTargetString(Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.ENDURANCECOST"), member.GetMoraleEnduranceEffect()) + "\n";
        }

        if (fixedContent == "")
        {
            fixedContent = Language.Instance.GetText("STRINGS.CONFIG.LEAGUE.NONE");
        }

        _fixed.text = fixedContent;

        string changeContent = "";
        float other = member.GetMorale() - member.GetMoraleEmotionEffect() - member.GetMoraleEnduranceEffect();
        for (int i = member.moraleRecord.Count - 1; i >= 0; i--)
        {
            other -= member.moraleRecord[i].value;
            changeContent += GetTargetString(Language.Instance.GetText(member.moraleRecord[i].name) , member.moraleRecord[i].value) + "\n";
        }

        if (other >= 0.1f || other <= -0.1f)
            changeContent += GetTargetString(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.OTHER"), other);

        if(changeContent == "")
        {
            changeContent = Language.Instance.GetText("STRINGS.CONFIG.LEAGUE.NONE");
        }

        _change.text = changeContent;
    }

    string GetTargetString(string item, float value)
    {
        if(value < 0)
        {
            return item + "    <color=red>" + value.ToString("0.0") + "</color>";
        }
        else
        {
            return item + "    <color=#8fff00ff>+" + value.ToString("0.0") + "</color>";
        }
    }
}
