using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using TMPro;
using XL.Game.Language;

public class UIEmailContentItemTutorialSearch : UIEmailContentItem
{
    public TextMeshProUGUI[] _content;
    public Image _gameType1, _gameType2;
    public UIStaffObserverAreaItem _item2_1, _item2_2, _item3_1, _item3_2, _item3_3;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent, data);

        for (int i = 0; i < _content.Length; i++)
            _content[i].text = Language.Instance.GetText(Language.Instance.GetText("email.tutorial_search_content_" + (i + 1).ToString()));

        Sprite gameTypeSp = ResourceManager.FindSprite("UI/common", GameManager.Instance._game.gameType.ToString());
        _gameType1.sprite = _gameType2.sprite = gameTypeSp;

        _item2_1.Show(2, EMDivision.EU, 2);
        _item2_2.Show(2, EMDivision.EU, 4);

        _item3_1.Show(1, EMDivision.EU, 4);
        _item3_2.Show(2, EMDivision.EU, 4);
        _item3_3.Show(3, EMDivision.EU, 4);

        //Button btnTutorial = baseContent.GetButton(1);
        //btnTutorial.transform.GetChild(0).GetComponent<Text>().ShowText(Language.Instance.GetText("word.morespecifictutorial"));
        //btnTutorial.onClick.RemoveAllListeners();
        //btnTutorial.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, DoTutorial);

        //btnTutorial.interactable = GameManager.Instance._game._tutorialManager.TutorialConditionCheck(TutorialType.Tutorial_Skill);
    }

    void DoTutorial()
    {
        TutorialManager.Instance.StartTutorial(TutorialType.Tutorial_SearchMember.ToString());
    }
}
