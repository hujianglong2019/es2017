using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;

public class UIClubHomeTeamItem : MonoBehaviour
{
    public Image _gameIcon;
    public Text _team;
    public TMPro.TextMeshProUGUI _league;
    public Button _createNewTeam;

    protected EMTeam _emTeam;

    void Awake()
    {
        _gameIcon.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClick);
        if(_createNewTeam!=null)
            _createNewTeam.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickCreateNewGame);
    }

    void OnClickCreateNewGame()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CreateTeam, UIManager.CanvasType.normal);
    }

    public void Show(EMTeam team)
    {
        _emTeam = team;
        _gameIcon.sprite = ResourceManager.FindSprite("UI/common", team._data.game.ToString());
        _team.text = team._data.game.ToString();
        _league.text = "<link=\"league:" + team.GetCurrentLeague().GetCurrentSeason().EMSeasonId.ToString() + "\">" + Language.Instance.GetText(team.GetCurrentLeague().Const.name) + "</link>";
        _league.gameObject.SetActive(true);

        if (_createNewTeam != null)
            _createNewTeam.gameObject.SetActive(false);
    }

    public void ShowEmpty(EMGameType gameType)
    {
        _gameIcon.sprite = ResourceManager.FindSprite("UI/common", gameType.ToString());
        _team.text = gameType.ToString();
        _league.gameObject.SetActive(false);

        if (_createNewTeam != null)
            _createNewTeam.gameObject.SetActive(true);
    }

    void OnClick()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.TeamAI, UIManager.CanvasType.normal, _emTeam._data.id);
    }
}
