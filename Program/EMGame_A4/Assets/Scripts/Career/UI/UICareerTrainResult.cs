using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerTrainResult : UICareerBase
{
    public GameObject _moneyGO;
    public Text _money;
    public UIScrollViewLayoutGroup _players;
    public RectTransform _contentRect;

    protected Action _callback;

    protected int _moneyGet;
    protected List<float> _experienceGet, _expBuff;
    protected int _understandBuff;
    protected float _moneyShowDelay;
    protected CfgCareerTrainPlan _trainPlan;

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _callback = null;
        if (argument.Length > 0 && argument[0] != null && argument[0] is Action)
            _callback = argument[0] as Action;

        //*******************结算数据
        _moneyGet = EMCareerPlayer.MONEY_TRAIN;
        _experienceGet = new List<float>();
        _expBuff = new List<float>();

        _trainPlan = GameManager.Instance._careerGame._trainPlanManager.GetTrainPlan(GameManager.Instance._careerGame._currentTrainPlan);

        GameManager.Instance._careerGame._player.StaminaChange(-_trainPlan._stamina);
        GameManager.Instance._careerGame._player.StressChange(_trainPlan._stress);
        GameManager.Instance._careerGame._player.FansChange(-_trainPlan._fans);
        GameManager.Instance._careerGame._player.ChangeCharacterPoint(_trainPlan._roleCharacter, -_trainPlan._roleCharacterAbility);

        foreach (var item in GameManager.Instance._careerGame._playerTeamMembers)
        {
            EMCareerRole role = null;
            if (item == 0)
                role = GameManager.Instance._careerGame._player;
            else
                role = GameManager.Instance._careerGame.GetNPC(item);

            if (null != role)
            {
                float exp = _trainPlan._exp; //EMCareerPlayer.EXP_COEF_TRAIN * Mathf.Pow(role._level - 1, 2) + 10;
                _experienceGet.Add(exp);
                _expBuff.Add(role.GetBuff_Exp(exp));
            }
        }

        _understandBuff = (int)GameManager.Instance._careerGame._player.GetBuff_Understand(_trainPlan._understand);

        if (_moneyGet > 0)
        {
            _moneyGO.SetActive(true);
            _money.text = _moneyGet.ToString();

            CanvasGroup moneyCanvas = _moneyGO.GetComponent<CanvasGroup>();
            moneyCanvas.alpha = 0;
            moneyCanvas.DOFade(1, UICareerMatchResult.TIME_SHOW);
            RectTransform moneyRect = _moneyGO.transform.GetChild(0).GetComponent<RectTransform>();
            moneyRect.anchoredPosition = new Vector2(0, UICareerMatchResult.MOVE_POS);
            moneyRect.DOAnchorPos(Vector2.zero, UICareerMatchResult.TIME_SHOW);

            _moneyShowDelay = UICareerMatchResult.TIME_DELAY;
        }
        else
        {
            _moneyGO.SetActive(false);
            _moneyShowDelay = 0;
        }


        _players.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnPlayerItemUpdate), GameManager.Instance._careerGame._playerTeamMembers.Count);

        _contentRect.anchoredPosition = Vector2.zero;
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        List<UICareerDialogueCustom.DialogData> dialogData = new List<UICareerDialogueCustom.DialogData>();

        if(_trainPlan._stress!=0)
        {
            string stressText = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STRESSADD");
            if(_trainPlan._stress<0)
            {
                stressText = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STRESSREDUCE");
            }
            stressText = string.Format(stressText, ((int)_trainPlan._stress).ToString());
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = stressText });
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = delegate { EMCareerActionManager.ShowStressEffect(_trainPlan._stress); } });
        }
   
        if(_trainPlan._stamina != 0)
        {
            string staminaText = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STAMINAREDUCE");
            if(_trainPlan._stamina<0)
            {
                staminaText = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STAMINAADD");
            }
            staminaText = string.Format(staminaText, _trainPlan._stamina.ToString());
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = staminaText });
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = delegate { EMCareerActionManager.ShowStaminaEffect(-_trainPlan._stamina); } });
        }

        if (_trainPlan._fans != 0)
        {
            string text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.FANSADD");
            if(_trainPlan._fans>0)
            {
                text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.FANSREDUCE");
            }
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = text });
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = delegate { EMCareerActionManager.ShowFansEffect(-_trainPlan._fans); } });
        }

        if (_trainPlan._roleCharacterAbility != 0)
        {
            string text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.CHARACTERABILITYADD");
            if(_trainPlan._roleCharacterAbility>0)
                text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.CHARACTERABILITYREDUCE");
            string aName = LanguageManager.Instance.GetText("STRINGS.CONFIG.CAREER_ABILITY." + _trainPlan._roleCharacter.ToString().ToUpper());
            text = string.Format(text, aName, _trainPlan._roleCharacterAbility.ToString());
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = text });
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = delegate { EMCareerActionManager.ShowAbilityEffect(_trainPlan._roleCharacter, -_trainPlan._roleCharacterAbility); } });
        }

        dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = delegate { LeveUpAndCallback(); } });

        UICareerDialogueCustom.Show(dialogData, null);

    }

    void LeveUpAndCallback()
    {
        bool levelUp = false;

        for (int i = 0; i < GameManager.Instance._careerGame._playerTeamMembers.Count; i++)
        {
            if (GameManager.Instance._careerGame._playerTeamMembers[i] == 0)
            {
                levelUp = GameManager.Instance._careerGame._player.AddGameExp(_experienceGet[i] + _expBuff[i]);

                foreach (var hero in GameManager.Instance._careerGame._player._currentTrainHeroes)
                    GameManager.Instance._careerGame._player.ChangeHeorUnderstand(hero, _trainPlan._understand + _understandBuff);
            }
            else
            {
                GameManager.Instance._careerGame.GetNPC(GameManager.Instance._careerGame._playerTeamMembers[i]).AddGameExp(_experienceGet[i] + _expBuff[i]);
            }
        }

        GameManager.Instance._careerGame._player.MoneyChange(_moneyGet);

        if (levelUp)
        {
            List<UICareerDialogueCustom.DialogData> dialogData = new List<UICareerDialogueCustom.DialogData>();
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.LEVELUP") });
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.OpenAllocatePoints });
            if (null != _callback)
                dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = _callback });

            UICareerDialogueCustom.Show(dialogData, null);
        }
        else
        {
            if (null != _callback)
                _callback();
        }
    }

    bool OnPlayerItemUpdate(int index, GameObject item)
    {
        if (index >= _experienceGet.Count)
            return false;

        List<PlayerHeroAmountData> heroes = null;
        if(GameManager.Instance._careerGame._playerTeamMembers[index] == 0)
        {
            heroes = new List<PlayerHeroAmountData>();
            foreach (var train in GameManager.Instance._careerGame._player._currentTrainHeroes)
            {
                PlayerHeroAmountData data = new PlayerHeroAmountData()
                {
                    hero = train,
                    level = GameManager.Instance._careerGame._player.GetHeroSkillLevel(train),
                    amount = _trainPlan._understand + _understandBuff
                };
                heroes.Add(data);
            }
        }
        item.GetComponent<UICareerMatchResultItem>().Show(index, UICareerMatchResult.TIME_DELAY * index + _moneyShowDelay, _experienceGet[index] + _expBuff[index], 0, EMCharacter.Assassin, 0, heroes);

        return true;
    }
}
