using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerSNSNotice : MonoBehaviour
{
    public Text _time;
    public GameObject _notice, _levelChange;
    public Text _noticeText, _noticeFans, _levelChangeText, _levelText, _levelTitle;
	
    public void Show(EMCareerSNSNotice notice)
    {
        _time.text = GameConst.CurrentTimeFormatCareer(notice._date) + " " + notice._date.ToShortTimeString();

        if (notice._type == EMCareerSNSNotice.Type.Notice)
        {
            Utility.SetActive(_notice, true);
            Utility.SetActive(_levelChange, false);

            _noticeText.text = XL.Game.Language.Language.Instance.GetText(notice._content);
            if (notice._fansChange != 0)
                _noticeFans.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.SNS.FANSTEXT"), (notice._fansChange > 0 ? "+" : "") + notice._fansChange);
            else
                _noticeFans.text = "";
        }
        else
        {
            Utility.SetActive(_notice, false);
            Utility.SetActive(_levelChange, true);

            _levelChangeText.text = XL.Game.Language.Language.Instance.GetText(notice._type == EMCareerSNSNotice.Type.LevelUp ? "STRINGS.UI.CAREERUI.SNS.LEVELUPTO" : "STRINGS.UI.CAREERUI.SNS.LEVELDOWNTO");
            _levelText.text = notice._level.ToString();
            _levelTitle.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.SNS." + EMCareerRole.SNS_LEVEL_TITLE[notice._level - 1]);
        }
    }
}
