using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;

public class UICareerSNSInfo : MonoBehaviour
{
    public Image _icon;
    public Text _title;
    public Text _level;
    public Text _nextLevel;
    public Text _currentFans;
    public Text _nextLevelSimple;
    public Text _currentFansSimple;
    public Text _effect;
	
    public void Show()
    {
        if(null != _title)
            _title.text = GameManager.Instance._careerGame._player.SNSTitle;

        if(null != _level)
            _level.text = GameManager.Instance._careerGame._player.SNSLevel.ToString();

        if (null != _icon)
            _icon.sprite = GameManager.Instance._careerGame._player.GetRoleHeadImage();

        if(null != _nextLevel)
        {
            if (GameManager.Instance._careerGame._player.Fans >= EMCareerRole.SNS_LEVEL_FANS[EMCareerRole.SNS_LEVEL_FANS.Length - 1])
                _nextLevel.text = "-";
            else
                _nextLevel.text = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.SNS.FANSTEXT"), EMCareerRole.SNS_LEVEL_FANS[GameManager.Instance._careerGame._player.SNSLevel].ToString());
        }

        if(null != _currentFans)
        {
            _currentFans.text = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.SNS.FANSTEXT"), GameManager.Instance._careerGame._player.Fans.ToString());
        }

        if(null != _effect)
        {
            int extroSalary = EMCareerRole.SNS_LEVEL_SALARY[GameManager.Instance._careerGame._player.SNSLevel - 1];
            if (extroSalary > 0)
                _effect.text = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.SNS.BONUSSALARY"), extroSalary.ToString());
            else
                _effect.text = Language.Instance.GetText("STRINGS.WORD.EMPTY");
        }

        if(null != _nextLevelSimple)
        {
            if (GameManager.Instance._careerGame._player.Fans >= EMCareerRole.SNS_LEVEL_FANS[EMCareerRole.SNS_LEVEL_FANS.Length - 1])
                _nextLevelSimple.text = "-";
            else
                _nextLevelSimple.text = EMCareerRole.SNS_LEVEL_FANS[GameManager.Instance._careerGame._player.SNSLevel].ToString();
        }

        if(null != _currentFansSimple)
        {
            _currentFansSimple.text = GameManager.Instance._careerGame._player.Fans.ToString();
        }
    }
}
