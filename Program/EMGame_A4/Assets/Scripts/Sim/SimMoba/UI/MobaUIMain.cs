using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using XL.Game.Language;

public class MobaUIMain : SingletonMonoBehaviour<MobaUIMain> {

    public MobaUIPlayerInfo[] _uiPlayerInfo1;
    public MobaUIPlayerInfo[] _uiPlayerInfo2;
    //public MobaUIPlayerAlility _playerAblility;
    public MobaUIHeroAbility _heroAbility;
    public UITeamMemberItemAttribute _playerAttribute;

    public MobaUIProgress _recordProgress;

    public Text _miss;

    private bool _end;
    public bool End { get { return _end; } }

    RectTransform CanvasRect;

    protected override void Awake()
    {
        base.Awake();
    }

/**#if UNITY_EDITOR
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
            MobaGame.Instance.EventController.ChangePeriod(MobaEventController.Period.Late);

        if(Input.GetKeyDown(KeyCode.M))
        {
            MobaGame.Instance.EventController.ChangeStrategy();
            MobaGame.Instance.EventController.ChangePeriod(MobaEventController.Period.Middle);
        }
    }
#endif**/

    public void GameInit()
    {
        UITeamDetailsDynamicManager.Instance.Close();

        for (int i = 0; i < MobaGame.Instance.GetTeam(0)._players.Length; i++)
        {
            _uiPlayerInfo1[i]._team = 0;
            _uiPlayerInfo1[i]._playerIndex = i;
        }

        for (int i = 0; i < MobaGame.Instance.GetTeam(1)._players.Length; i++)
        {
            _uiPlayerInfo2[i]._team = 1;
            _uiPlayerInfo2[i]._playerIndex = i;
        }

        for (int j = 0; j < MobaGame.Instance.GetTeam(0)._players.Length; j++)
        {
            _uiPlayerInfo1[j].GameInit(MobaGame.Instance.GetTeam(0)._players[j]);
        }

        for (int j = 0; j < MobaGame.Instance.GetTeam(1)._players.Length; j++)
        {
            _uiPlayerInfo2[j].GameInit(MobaGame.Instance.GetTeam(1)._players[j]);
        }

        CanvasRect = gameObject.GetComponentInParent<Canvas>().GetComponent<RectTransform>();

        _uiPlayerInfo1[0].PlayerSeleted(_uiPlayerInfo1[0].gameObject);

        MobaUIController.Instance.UpdateStat();
        UITeamDetailsDynamicManager.Instance.Init();

        if (MobaGame.Instance._inReplay)
            _recordProgress.gameObject.SetActive(true);
    }

    public void GameEnd()
    {
        _end = true;

        _recordProgress.gameObject.SetActive(false);
        MobaUIController.Instance.GameEnd();
        UITeamDetailsDynamicManager.Instance._finishMatch.gameObject.SetActive(false);

        //_endBg.SetActive(true);
        //_ability.SetActive(false);
        //_logger.SetActive(false);
        //_stat.SetActive(false);
        //_vs.SetActive(false);

        //foreach (var item in _playerInfos)
        //{
        //    item.gameObject.SetActive(false);
        //}
        gameObject.SetActive(false);

        UITeamDetailsDynamicManager.Instance.HideAll();
        UITeamDetailsDynamicManager.Instance._gameResult.Show();
    }

    public void ShowAblility(int teamSide,MobaCorePlayer member)
    {
        //if (_playerAblility == null)
        //    return;

        //_playerAblility.Show(teamSide,member);
        _playerAttribute.Show(member._teamMember);
        _heroAbility.ShowHeroAbility(member);
    }

    public void ShowMissTextEffect(Vector3 worldPos,string str)
    {
        GameObject miss = GameObject.Instantiate(_miss.gameObject);
        miss.transform.SetParent(this.transform);

        Vector2 ViewportPosition = MobaGame.Instance._camera.WorldToViewportPoint(worldPos);
        Vector2 WorldObject_ScreenPosition = new Vector2(
        ((ViewportPosition.x * CanvasRect.sizeDelta.x) - (CanvasRect.sizeDelta.x * 0.5f)),
        ((ViewportPosition.y * CanvasRect.sizeDelta.y) - (CanvasRect.sizeDelta.y * 0.5f)));

        miss.GetComponent<Text>().text = str;
        miss.GetComponent<RectTransform>().anchoredPosition = WorldObject_ScreenPosition;
        miss.GetComponent<RectTransform>().localScale = Vector3.one;
        miss.SetActive(true);
        miss.GetComponent<TextMissEffect>().Show();
    }

}
