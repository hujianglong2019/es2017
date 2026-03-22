using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIFinal : UIBase
{
    public Text _content;
    public Button _btnFinish, _btnContinue;

    protected override void Awake()
    {
        base.Awake();

        _btnFinish.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnFinish);
        _btnContinue.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnContinue);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        string[] league = new string[4] { "STRINGS.UI.LEAGUE.AMATEURLEAGUE", "STRINGS.UI.LEAGUE.CHALLENGERLEAGUE", "STRINGS.UI.LEAGUE.MAJORLEAGUE", "STRINGS.UI.LEAGUE.SUPERLEAGUE" };
        _content.text = string.Format(LanguageManager.Instance.GetText("STRINGS.UI.FINAL.FINAL_CONTENT"), LanguageManager.Instance.GetText(league[GameManager.Instance._game._newData.leagueLevel - 1]),
                                        (GameManager.Instance._game.CurrentDate - new System.DateTime(2017, 1, 19)).Days.ToString(), GameManager.Instance._game.GetPlayerClub()._data.name);
    }

    void OnFinish()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.SaveLoadProgress, UIManager.CanvasType.top, GameManager.Instance._saveSystem.FileNameFilter(System.DateTime.Now.ToString("yyyy-MM-dd") + " " + GameManager.Instance._game.GetPlayerClub()._data.name));
        (UIManager.Instance.GetUI(UIModelName.SaveLoadProgress, UIManager.CanvasType.top) as UISaveLoadProgress)._onSaveComplete += () =>
        {
            UIManager.Instance.ClearAllUI();
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Login, UIManager.CanvasType.normal);
        };
    }

    void OnContinue()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.Final, UIManager.CanvasType.top);
    }
}
