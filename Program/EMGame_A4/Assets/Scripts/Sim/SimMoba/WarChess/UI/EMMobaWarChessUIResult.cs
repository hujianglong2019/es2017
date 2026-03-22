using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class EMMobaWarChessUIResult : MonoBehaviour
{
    public UIClubIcon _clubBlue, _clubRed, _clubNotice;
    public UIScrollViewLayoutGroup _teamBlue, _teamRed;

    public GameObject _content, _bgBlue, _bgRed;
    public RectTransform _notice;
    public Text _noticeText;

    public Material _garyMat;

    public GameObject _quickPassTxt;

    protected List<EMMobaWarChessRole> _bluePlayers, _redPlayers;

    protected bool _inited;

    void Start()
    {
        if(MobaGame.Exists && null != MobaGame.Instance.GetCoreGame() && null != MobaGame.Instance.GetTeam(0) && null != MobaGame.Instance.GetTeam(0)._team && null != MobaGame.Instance.GetTeam(0)._team.GetClub())
        {
            _clubBlue.ShowIcon(MobaGame.Instance.GetTeam(0)._team.GetClub());
            _clubRed.ShowIcon(MobaGame.Instance.GetTeam(1)._team.GetClub());
        }
        else
        {
            Utility.SetActive(_clubBlue.gameObject, false);
            Utility.SetActive(_clubRed.gameObject, false);
        }
    }

    void Init()
    {
        if (_inited)
            return;

        if (MobaGame.Exists)
        {
            _clubBlue.ShowIcon(MobaGame.Instance.GetTeam(0)._team.GetClub());
            _clubRed.ShowIcon(MobaGame.Instance.GetTeam(1)._team.GetClub());
        }

        _inited = true;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            OnBackClick();
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        if (MobaGame.Exists)
        {
            Init();

            if (null != _quickPassTxt)
                Utility.SetActive(_quickPassTxt, EMMobaWarChessManager.Instance.QuickPass);
        }
        else
        {
            Utility.SetActive(_clubBlue.gameObject, false);
            Utility.SetActive(_clubRed.gameObject, false);
        }

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_BattleResult, false, 0);
        AudioManager.Instance.PlayAudioEffect(EMMobaWarChessManager.Instance._winTeam == 0 ? AudioNameEnum.Career_UI_BattleWin : AudioNameEnum.Career_UI_BattleLose, false, 0);

        gameObject.SetActive(true);

        _bluePlayers = new List<EMMobaWarChessRole>();
        _redPlayers = new List<EMMobaWarChessRole>();

        foreach (var role in EMMobaWarChessManager.Instance._roles)
        {
            if (role._player._side == 0)
                _bluePlayers.Add(role);
            else
                _redPlayers.Add(role);
        }

        _content.SetActive(false);

        //bool blueWin = EMMobaWarChessManager.Instance._winTeam == 0;
        //if (EMMobaWarChessManager.Instance.AttackerEscaped)
        //{
        //    _clubNotice.ShowIcon(MobaGame.Instance.GetTeam(1 - EMMobaWarChessManager.Instance._winTeam)._team.GetClub());
        //    _bgBlue.SetActive(!blueWin);
        //    _bgRed.SetActive(blueWin);
        //    _noticeText.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.RETREAT");
        //}
        //else
        //{
        //    _clubNotice.ShowIcon(MobaGame.Instance.GetTeam(EMMobaWarChessManager.Instance._winTeam)._team.GetClub());
        //    _bgBlue.SetActive(blueWin);
        //    _bgRed.SetActive(!blueWin);
        //    _noticeText.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.VICTORY");
        //}

        //_notice.anchoredPosition = new Vector2(-1920, 0);
        //_notice.DOAnchorPosX(0, 0.5f).OnComplete(() =>
        //{
            //_notice.DOAnchorPosX(1920, 0.5f).SetDelay(1.5f).OnComplete(() =>
            //{
                _content.SetActive(true);

                _teamBlue.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTeamBlueItemUpdate), _bluePlayers.Count);
                _teamRed.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTeamRedItemUpdate), _redPlayers.Count);
            //});
        //});
    }
	
    public void OnBackClick()
    {
        AudioManager.Instance.StopMusic(AudioNameEnum.Career_UI_BattleBg.ToString(),true);
        AudioManager.Instance.PlayMusic(AudioNameEnum.mobaBg, true, 0, 1);
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Click, false, 0);
        EMMobaWarChessManager.Instance.Show(false);
        EMMobaWarChessManager.Instance._render.ShowBlurEffect(false);
        EMMobaWarChessManager.Instance.EndBattle();
    }

    bool OnTeamBlueItemUpdate(int index, GameObject item)
    {
        if (index >= _bluePlayers.Count)
            return false;

        RectTransform content = item.transform.Find("Content").GetComponent<RectTransform>();
        DOTween.Kill(content);
        content.anchoredPosition = new Vector2(-700, 0);
        content.DOAnchorPosX(0, 0.2f).SetDelay(0.1f * index);

        MobaUIPlayerInfo player = item.GetComponentInChildren<MobaUIPlayerInfo>();
        player.GameInit(_bluePlayers[index]._player, true);
        content.Find("Exp").GetComponent<Text>().text = Mathf.FloorToInt(EMMobaWarChessManager.Instance.GetTargetPlayerExp(_bluePlayers[index])).ToString();
        content.Find("Eco").GetComponent<Text>().text = Mathf.FloorToInt(EMMobaWarChessManager.Instance.GetTargetPlayerEco(_bluePlayers[index])).ToString();
        int spiritChange = EMMobaWarChessManager.Instance.GetTargetPlayerSpiritChange(_bluePlayers[index]);
        content.Find("Spirit").GetComponent<Text>().text = spiritChange == 0 ? "" : (XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.STATUS.SPIRIT") + (spiritChange > 0 ? " <color=green>+" : " <color=red>") + spiritChange + "</color>");
        int stressChange = EMMobaWarChessManager.Instance.GetTargetPlayerStressChange(_bluePlayers[index]);
        content.Find("Stress").GetComponent<Text>().text = stressChange == 0 ? "" : (XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.STATUS.STRESS") + (stressChange > 0 ? " <color=red>+" : " <color=green>") + stressChange + "</color>");

        GameObject escape = content.Find("Escape").gameObject;
        Utility.SetActive(escape, EMMobaWarChessManager.Instance.AttackerEscaped && EMMobaWarChessManager.Instance.MobaEvent._team == _bluePlayers[index]._player._side);

        if (_bluePlayers[index]._player.IsDead())
        {
            Utility.SetActive(escape, false);
            foreach (var image in player.GetComponentsInChildren<Image>())
            {
                image.material = _garyMat;
            }
        }
        else
        {
            foreach (var image in player.GetComponentsInChildren<Image>())
            {
                image.material = null;
            }
        }

        return true;
    }

    bool OnTeamRedItemUpdate(int index, GameObject item)
    {
        if (index >= _redPlayers.Count)
            return false;

        RectTransform content = item.transform.Find("Content").GetComponent<RectTransform>();
        DOTween.Kill(content);
        content.anchoredPosition = new Vector2(700, 0);
        content.DOAnchorPosX(0, 0.2f).SetDelay(0.1f * index);

        MobaUIPlayerInfo player = item.GetComponentInChildren<MobaUIPlayerInfo>();
        player.GameInit(_redPlayers[index]._player, true);
        content.Find("Exp").GetComponent<Text>().text = Mathf.FloorToInt(EMMobaWarChessManager.Instance.GetTargetPlayerExp(_redPlayers[index])).ToString();
        content.Find("Eco").GetComponent<Text>().text = Mathf.FloorToInt(EMMobaWarChessManager.Instance.GetTargetPlayerEco(_redPlayers[index])).ToString();

        GameObject escape = content.Find("Escape").gameObject;
        Utility.SetActive(escape, EMMobaWarChessManager.Instance.AttackerEscaped && EMMobaWarChessManager.Instance.MobaEvent._team == _redPlayers[index]._player._side);

        if (_redPlayers[index]._player.IsDead())
        {
            Utility.SetActive(escape, false);
            foreach (var image in player.GetComponentsInChildren<Image>())
            {
                image.material = _garyMat;
            }
        }
        else
        {
            foreach (var image in player.GetComponentsInChildren<Image>())
            {
                image.material = null;
            }
        }

        return true;
    }
}
