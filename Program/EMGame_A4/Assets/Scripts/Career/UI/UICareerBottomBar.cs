using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerBottomBar : MonoBehaviour
{
    public Text _money;
    public Text _date;
    public GameObject _backBtn;

    public void OnBtnBackClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Click, false, 0);
        if (UIManager.Instance._UIListTop.Count > 0)
        {
            UIManager.Instance.Command(UIOperation.Hide, UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1]._modleName, UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1]._canvasType);
        }
    }
	
    public void Show(bool showBack)
    {
        if (GameManager.Instance._careerGame==null)
        {
            Utility.SetActive(_money.gameObject, false);
            Utility.SetActive(_date.gameObject, false);
        }
        else
        {
            Utility.SetActive(_money.gameObject, true);
            Utility.SetActive(_date.gameObject, true);
            _money.text = GameManager.Instance._careerGame._player.Money.ToString("N0");
            _date.text = Utility.FormatDateTime(GameManager.Instance._careerGame.CurrentDate) + "    " + XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.COMMON.TIME" + GameManager.Instance._careerGame.DayScheduleIndex);
        }

        Utility.SetActive(_backBtn, showBack);
        Utility.SetActive(gameObject, true);
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }
}
