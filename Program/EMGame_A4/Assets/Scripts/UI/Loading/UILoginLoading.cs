using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using XL.Game.Language;
using System.Collections.Generic;


public class UILoginLoading : UIBase
{
    public Text _tip;
    public RectTransform _process;
    public RectTransform _wait;
    public Text _waitValue;

    private int _tipNum;

    private float _processTotalWidth;
    private bool _newGame, _finish;

    protected override void Update()
    {
        _wait.Rotate(new Vector3(0, 0, 1), -10f);
        float currentProcess = 0;

        if (_finish)
            currentProcess = 100;
        else
        {
            if (_newGame)
            {
                currentProcess = GameManager.Instance._newGameProcess;
                if (currentProcess == 100)
                {
                    GameManager.Instance._newGameProcess = 0;
                    _finish = true;
                    StartCoroutine("Loading");
                }
            }
            else
            {
                currentProcess = GameManager.Instance._saveSystem.CurrentOperationProgress * 100;
                if (currentProcess == 100 && GameManager.Instance.IsGameActive())
                {
                    StartCoroutine("Loading");
                }
            }
        }
        _process.sizeDelta = Vector2.MoveTowards(_process.sizeDelta, new Vector2(_processTotalWidth * currentProcess / 100, _process.sizeDelta.y), 10);
        _waitValue.text = (int)(_process.sizeDelta.x / _processTotalWidth * 100) + "%";

    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        _newGame = (bool)argument[0];
        _processTotalWidth = this.GetComponent<RectTransform>().rect.width;
        _process.sizeDelta = new Vector2(0, _process.sizeDelta.y);
        _finish = false;

        RenderSettings.ambientSkyColor = new Color(0.2F, 0.2F, 0.2F, 0.2F);

        //load game
        if (!_newGame)
        {
            GameManager.Instance._saveSystem.OnLoadComplete = (Action)Action.Combine(GameManager.Instance._saveSystem.OnLoadComplete, new Action(OnLoadComplete));
        }

        _tip.ShowText("STRINGS.CONFIG.LOGIN_TIP.TIPS" + UnityEngine.Random.Range(1,34));

    }

    void OnLoadComplete()
    {
        if (null == GameManager.Instance._game)
        {
            GameManager.Instance._game = GameManager.Instance._saveSystem._loadGame;
            GameManager.Instance._game._regenManager = new EMRegenManager();
            GameManager.Instance._game._regenManager.Start();

            GameManager.Instance._game._achivementManager.Init();
      
        }
        else
        {
            GameManager.Instance._saveSystem._loadGame._regenManager = new EMRegenManager();
            GameManager.Instance._saveSystem._loadGame._regenManager.Start(GameManager.Instance._game._regenManager);

            GameManager.Instance._saveSystem._loadGame._achivementManager.Init(GameManager.Instance._game._achivementManager);

            GameManager.Instance._game = GameManager.Instance._saveSystem._loadGame;
        }

        //load fps map data
        GameManager.Instance._game.InitGameMapData(GameManager.Instance._game.gameType);

        if (null == GameManager.Instance._game._tacticManager)
        {
            GameManager.Instance._game._tacticManager = new EMTacticManager();
        }
        GameManager.Instance._game._tacticManager.Init();

        if (null == GameManager.Instance._game._heroManager)
        {
            GameManager.Instance._game._heroManager = new HeroManager();
            GameManager.Instance._game._heroManager.Init();
        }

        if(null == GameManager.Instance._game._staffManager)
        {
            GameManager.Instance._game._staffManager = new EMStaffManager();
            GameManager.Instance._game._staffManager.Init();
        }
        GameManager.Instance._game._staffManager.RefreshNameList();

        if (null == GameManager.Instance._game._cup || GameManager.Instance._game._cup.Count == 0)
        {
            GameManager.Instance._game._cup = EMCup.GenerateCup(GameManager.Instance._game.GetPlayerTeam()._data.game);
        }

        GameManager.Instance._game._sponsorManager.Init();

        if (GameManager.Instance._game._trainingManager._quickTrainingPlanData == null)
        {
            GameManager.Instance._game._trainingManager._quickTrainingPlanData = new Dictionary<int, QuickTrainingData>();
            GameManager.Instance._game.ResetCommunicationTradeTimes();
            foreach (var member in GameManager.Instance._game._teamMember)
            {
                TeamMemberRandomTemplate template = null;
                if(GameManager.Instance._game._regenManager._teamMemberTemplate.TryGetValue(member.Value._data.dataRandomId, out template))
                {
                    int position = 0;
                    if (template.position.Length > 1)
                    {
                        if (member.Value._data.game == EMGameType.MOBA)
                        {
                            position = (int)member.Value.MobaPosition;
                        }
                    }
                    template.SetMemberSkill(position, member.Value);
                }
            }
        }

        GameManager.Instance._saveSystem.OnLoadComplete = (Action)Action.Remove(GameManager.Instance._saveSystem.OnLoadComplete, new Action(OnLoadComplete));
        if (GameManager.Instance._saveSystem.CurrentOperationProgress == 1)
        {
            StartCoroutine("Loading");
        }
    }

    //异步加载场景的方法
    IEnumerator Loading()
    {
        yield return new WaitForSeconds(2f);

        FacilityManager3D.Instance.ShowBuild();

        if (!_newGame)
        {
            if (GameManager.Instance._build3D)
            {
                
            }
            else
            {
                //FacilityManager.Instance.ShowBuild(GameManager.Instance._game._facilityLevel);
            }

            UIManager.Instance.Command(UIOperation.Show, UIModelName.GameMain, UIManager.CanvasType.normal, true);
        }
        else
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.LeagueSelect, UIManager.CanvasType.normal);
        }
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.LoginLoading, UIManager.CanvasType.normal);
    }
}
