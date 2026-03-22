using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerLadder : UICareerBase
{
    public Image _player;
    public Text _ladderScore;
    public Text _stressText, _staminaText;
    public Text _stressLimit, _stressCurrent, _staminaLimit, _staminaCurrent;
    public Text _goalText,_costText;
    public UIScrollViewLayoutGroup _rewards;
    public GameObject _rewardEmpty;

    protected CfgCareerLadderGoal _goal;

    private Action _callback;

    bool OnGoalRewardItemUpdate(int index, GameObject item)
    {
        if (null == _goal || index >= _goal._rewards.Count)
            return false;

        item.GetComponentInChildren<UICareerItemHint>().Show(_goal._rewards[index]);
        //item.GetComponentInChildren<Text>().text = EMCareerActionManager.GetItemActionDesc(_goal._rewards[index], true);

        return true;
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _callback = null;
        if(argument.Length > 0 && argument[0] != null && argument[0] is Action)
            _callback = argument[0] as Action;

        _player.sprite = GameManager.Instance._careerGame._player.GetRoleHalfImage();
        _ladderScore.text = GameManager.Instance._careerGame._player._ladderScore.ToString();
        _stressText.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.CURRENT") + "/" + LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.STRESSUPPERLIMIT");
        _staminaText.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.CURRENT") + "/" + LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.STAMINAUPPERLIMIT");
        _stressLimit.text = GameManager.Instance._careerGame._player._stressCurrent + "/";
        _stressCurrent.text = GameManager.Instance._careerGame._player._stressLimit.ToString();
        _staminaLimit.text = GameManager.Instance._careerGame._player._staminaCurrent + "/";
        _staminaCurrent.text = GameManager.Instance._careerGame._player._staminaLimit.ToString();

        string costText = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.LADDER_COST");
        _costText.text = string.Format(costText, GameManager.Instance._careerGame._playerManager._ladderBattleStamina.ToString(), GameManager.Instance._careerGame._playerManager._ladderBattleStress.ToString());

        _goal = GameManager.Instance._careerGame.GetNextLadderGoal();
        if(null != _goal)
        {
            _goalText.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.GOAL_REQUIRE"), _goal._scoreRequire.ToString());
            _rewards.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnGoalRewardItemUpdate), _goal._rewards.Count);
            Utility.SetActive(_rewardEmpty, false);
        }
        else
        {
            _goalText.text = XL.Game.Language.Language.Instance.GetText("STRINGS.WORD.EMPTY");
            _rewards.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnGoalRewardItemUpdate), 0);
            Utility.SetActive(_rewardEmpty, true);
        }

        //压力过大
        if (GameManager.Instance._careerGame._player._stressCurrent + GameManager.Instance._careerGame._playerManager._ladderBattleStress > GameManager.Instance._careerGame._player._stressLimit)
        {
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerLadder, UIManager.CanvasType.top);
            List<UICareerDialogueCustom.DialogData> dialogData = new List<UICareerDialogueCustom.DialogData>();
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.STRESS_WARNING") });
            UICareerDialogueCustom.Show(dialogData, null);
            return;
        }

        //行动力不足
        if (GameManager.Instance._careerGame._player._staminaCurrent < GameManager.Instance._careerGame._playerManager._ladderBattleStamina)
        {
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerLadder, UIManager.CanvasType.top);
            List<UICareerDialogueCustom.DialogData> dialogData = new List<UICareerDialogueCustom.DialogData>();
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.STAMINA_WARNING") });
            UICareerDialogueCustom.Show(dialogData, null);
            return;
        }
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if (_callback != null)
            _callback();
    }

    protected override void ShowBottomBar()
    {
    }

    protected override void ShowExtroBottomButtons()
    {
    }

    protected override bool UpdateHotKey()
    {
        if (!base.UpdateHotKey())
            return false;

        if (Input.GetKeyDown(KeyCode.Return))
            OnStartClick();

        return true;
    }


    public void OnStartClick()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerLadder, UIManager.CanvasType.top);

        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerHeroSelect, UIManager.CanvasType.top, GameManager.Instance._careerGame._player, UICareerHeroSelectPanel.SelectType.Ladder, new UICareerHeroSelect.HeroSelectDeleget((hero) =>
        {
            GameManager.Instance._careerGame._player._mobaGameUseHero = hero;
            StartLadderBattle();
        }));
    }

    public static void StartLadderBattle()
    {
        
        List<UICareerDialogueCustom.DialogData> dialogData = new List<UICareerDialogueCustom.DialogData>();

        dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOGLADDER.START01") });
        int battle = Utility.Random(GameManager.Instance._random, 1, 5);
        string battleText = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOGLADDER.START02_" + battle.ToString());
        dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = battleText });
        dialogData.Add(new UICareerDialogueCustom.DialogData()
        {
            _type = UICareerDialogueCustom.DialogDataType.MultipleChoice,
            _choices = new List<string>()
            {
                XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOGLADDER.CHOICE00"),
                XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOGLADDER.CHOICE01"),
                XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOGLADDER.CHOICE02"),
            },
            _choiceEffect = new List<UICareerDialogueCustom.DialogAction>()
            {
                 new UICareerDialogueCustom.DialogAction() { _type = UICareerDialogueCustom.DialogActionType.DoMethod,
                    _method = new UICareerDialogueCustom.OnDialogComplete((b)=>
                {
                    GameManager.Instance._careerGame._player._ladderPass = false;
                    GameManager.Instance._careerGame._player._ladderTeamControl = true;
                    GameManager.Instance._careerGame._player._ladderBattleType = battle;
                    UIManager.Instance._eventSystem.gameObject.SetActive(false);
                    UnityEngine.SceneManagement.SceneManager.LoadScene("SimMOBABattle", UnityEngine.SceneManagement.LoadSceneMode.Additive);
                } )},
                new UICareerDialogueCustom.DialogAction() { _type = UICareerDialogueCustom.DialogActionType.DoMethod,
                    _method = new UICareerDialogueCustom.OnDialogComplete((b)=>
                {
                    GameManager.Instance._careerGame._player._ladderPass = false;
                    GameManager.Instance._careerGame._player._ladderTeamControl = false;
                    GameManager.Instance._careerGame._player._ladderBattleType = battle;
                    UIManager.Instance._eventSystem.gameObject.SetActive(false);
                    UnityEngine.SceneManagement.SceneManager.LoadScene("SimMOBABattle", UnityEngine.SceneManagement.LoadSceneMode.Additive);
                } )},
                 new UICareerDialogueCustom.DialogAction() { _type = UICareerDialogueCustom.DialogActionType.DoMethod,
                     _method = new UICareerDialogueCustom.OnDialogComplete((b)=>
                {
                    GameManager.Instance._careerGame._player._ladderPass = true;
                    GameManager.Instance._careerGame._player._ladderTeamControl = false;
                    GameManager.Instance._careerGame._player._ladderBattleType = battle;
                    UIManager.Instance._eventSystem.gameObject.SetActive(false);
                    UnityEngine.SceneManagement.SceneManager.LoadScene("SimMOBABattle", UnityEngine.SceneManagement.LoadSceneMode.Additive);
                } )},
            }
        });

        //dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOG.END01") });
        //dialogData.Add(new UICareerDialogueCustom.DialogData()
        //{
        //    _type = UICareerDialogueCustom.DialogDataType.MultipleChoice,
        //    _choices = new List<string>() { XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOG.YES"), XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOG.NO") },
        //    _choiceEffect = new List<UICareerDialogueCustom.DialogAction>() {
        //                    new UICareerDialogueCustom.DialogAction() { _type = UICareerDialogueCustom.DialogActionType.DoMethod, _method = (b)=>
        //                    {
        //                        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerLadder, UIManager.CanvasType.top);
        //                    } } ,
        //                    new UICareerDialogueCustom.DialogAction() {  _type = UICareerDialogueCustom.DialogActionType.DoMethod, _method = (b)=>
        //                    {
        //                        GameManager.Instance._careerGame.Continue();
        //                    } } }
        //});

        UICareerDialogueCustom.Show(dialogData, null);

        UIManager.Instance.ResetCareerSkillWindow();
    }
}
