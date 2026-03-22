using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using XL.Game.Language;

public class EMCareerActionManager
{
    public static bool TakeAction(CfgCareerAction action, Action callback = null, float extraValue = 0)
    {
        switch (action._type)
        {
            case CareerActionType.ChangeScene:
                if(action._sceneEffect)
                    GameManager.Instance._careerGame.EnterScene(action._scene, true, false, callback);
                else
                    GameManager.Instance._careerGame.EnterScene(action._scene, true, true, callback);
                break;
            case CareerActionType.NPCGetItem:
                switch (action._npcItem._type)
                {
                    case CareerItemType.Exp_Battle:
                        GameManager.Instance._careerGame.GetNPC(action._npcGetItem).AddGameExp(action._npcItem._itemCount);
                        break;
                    case CareerItemType.Exp_Battle_BaseOnLevel:
                        GameManager.Instance._careerGame.GetNPC(action._npcGetItem).AddGameExp(action._npcItem._itemCount * GameManager.Instance._careerGame.GetNPC(action._npcGetItem).LEVELUP_EXP);
                        break;
                    case CareerItemType.Ability_Battle:
                        GameManager.Instance._careerGame.GetNPC(action._npcGetItem).LevelUp();
                        break;
                    case CareerItemType.Talent:
                        GameManager.Instance._careerGame.GetNPC(action._npcGetItem).AddTalent(action._npcItem._talent.ID);
                        break;
                    case CareerItemType.Stress:
                        GameManager.Instance._careerGame.GetNPC(action._npcGetItem).StressChange(action._npcItem._itemCount);
                        break;
                    case CareerItemType.Spirit:
                        GameManager.Instance._careerGame.GetNPC(action._npcGetItem).SpiritChange(action._npcItem._itemCount);
                        break;
                    case CareerItemType.Skill:   //英雄技巧
                        GameManager.Instance._careerGame.GetNPC(action._npcGetItem).AddSkill(action._npcItem._skill);
                        break;
                    case CareerItemType.Buff:
                        GameManager.Instance._careerGame.GetNPC(action._npcGetItem).AddBuff(action._npcItem._buff);
                        break;
                    default:
                        Debug.Log("TODO npc action " + action._npcItem._type);
                        break;
                }
                if (null != callback)
                    callback();
                break;
            case CareerActionType.TeamGetItem:
                foreach (var member in GameManager.Instance._careerGame._playerTeamMembers)
                {
                    if (member == 0)
                        TakeAction(new CfgCareerAction() { _type = CareerActionType.GetItem, _item = action._teamItem });
                    else
                        TakeAction(new CfgCareerAction() { _type = CareerActionType.NPCGetItem, _npcItem = action._teamItem, _npcGetItem = member });
                }
                if (null != callback)
                    callback();
                break;
            case CareerActionType.GetItem:

                float itemCount = action._item._itemCount;
                if (action._item._useLocalVariable && !string.IsNullOrEmpty(action._item._localVariable))
                    itemCount = extraValue;
                bool directCallback = true;
                switch (action._item._type)
                {
                    case CareerItemType.Exp_Battle:

                        if (action._showDialog)
                        {
                            ShowExpEffect((int)itemCount);
                        }

                        GameManager.Instance._careerGame._player.AddGameExp(itemCount);
                        break;

                    case CareerItemType.Exp_Battle_BaseOnLevel:
                        float levelExp = GameManager.Instance._careerGame._player.LEVELUP_EXP * itemCount;
                        if (action._showDialog)
                        {
                            ShowExpEffect((int)levelExp);
                        }
                        GameManager.Instance._careerGame._player.AddGameExp(levelExp);
                        break;

                    case CareerItemType.Ability_Battle:

                        if (action._showDialog)
                        {
                            string desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.ABILITY_BATTLE");
                            string title = string.Format(desc, Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + action._item._battleAbility.ToString()), "");

                            string value = itemCount.ToString();
                            if (itemCount > 0)
                            {
                                value = "+" + value;
                            }

                            UIManager.Instance.ShowValue(title, value, null);
                        }

                        //GameManager.Instance._careerGame._player.ChangeGamePoint((int)itemCount);
                        GameManager.Instance._careerGame._player.AddGameAbility(action._item._battleAbility, (int)itemCount);
                        break;
                    //case CareerItemType.Exp_Character:
                    //    GameManager.Instance._careerGame._player.AddCharacterExp(itemCount);
                    //    break;
                    case CareerItemType.Ability_Character:

                        int characterLevel = GameManager.Instance._careerGame._player.GetCharacterAbilityLevel(action._item._characterAbility);
                        int characterMaxLevel = GameManager.Instance._careerGame._player.GetCharacterAbilityMaxLevel(action._item._characterAbility);

                        if (characterLevel >= characterMaxLevel && GameManager.Instance._careerGame._player._characterAbility[(int)action._item._characterAbility] + itemCount >= EMCareerRole.CHARACTER_ABILITY_KEY[characterMaxLevel])
                        {
                            itemCount += EMCareerRole.CHARACTER_ABILITY_KEY[characterMaxLevel] - GameManager.Instance._careerGame._player._characterAbility[(int)action._item._characterAbility] - itemCount;
                        }

                        if (itemCount != 0)
                        {
                            if (action._showDialog)
                            {
                                UIManager.Instance.ShowAbility(action._item._characterAbility, itemCount,null);
                            }
                            GameManager.Instance._careerGame._player.ChangeCharacterPoint(action._item._characterAbility, (int)itemCount);
                        }
                        break;
                    case CareerItemType.Relation:   //关系值
                        if(action._item._relationEffect!= CareerItemRelationEffect.None)
                        {
                            UIManager.Instance.ShowRelationEffect(action._item._npc, itemCount, null);
                        }
                        GameManager.Instance._careerGame._player.AddRelation(action._item._npc, itemCount);
                        UIManager.Instance.ShowRelationEffect(action._item._relationEffect);
                        break;
                    case CareerItemType.RelationLevel:  //关系等级
                        for (int i = 0; i < itemCount; i++)
                            GameManager.Instance._careerGame._player.AddRelationLevel(action._item._npcRelationLevel);
                        break;
                    case CareerItemType.Skill:   //英雄技巧
                        GameManager.Instance._careerGame._player.AddSkill(action._item._skill);
                        break;
                    case CareerItemType.SkillEffect:   //英雄技巧效果
                        if(action._item._effect!=null)
                            GameManager.Instance._careerGame._player.AddSkillEffect(action._item._effect.ID);
                        break;
                    case CareerItemType.Unlock_SkillLevel:

                        GameManager.Instance._careerGame.AddAvaliableSkillLevel(action._item._skillCommon, action._item._skillType, action._item._skillLevel);

                        break;
                    case CareerItemType.SkillUpperLimit:
                        if (action._showDialog)
                        {
                            string desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.SKILL_UPPERLIMIT");
                            string title = string.Format(desc, "");

                            string value = itemCount.ToString();
                            if (itemCount > 0)
                            {
                                value = "+" + value;
                            }

                            UIManager.Instance.ShowValue(title, value, null);
                        }
                        GameManager.Instance._careerGame._player._skillLimit += (int)action._item._itemCount;

                        break;
                    case CareerItemType.HeroUnderstand:  //英雄理解
                        if (action._item._understand._isCommon)
                            GameManager.Instance._careerGame._player.ChangeHeorUnderstand(action._item._understand._character.ToString(), (int)itemCount);
                        else
                            GameManager.Instance._careerGame._player.ChangeHeorUnderstand(action._item._understand._hero.ToString(), (int)itemCount);
                        break;
                    case CareerItemType.Talent:   //天赋
                        GameManager.Instance._careerGame._player.AddTalent(action._item._talent.ID);
                        break;
                    //case CareerItemType.Item:   //道具
                    //    break;
                    case CareerItemType.Money:

                        if (itemCount < 0 && GameManager.Instance._careerGame._player.Money < -itemCount)
                            return false;

                        if (action._showDialog)
                        {
                            string desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.MONEY");
                            string value = itemCount.ToString()+"G";
                            if (itemCount > 0)
                            {
                                value = "+" + value;
                            }

                            UIManager.Instance.ShowValue(desc, value, null);
                        }

                        GameManager.Instance._careerGame._player.MoneyChange((int)itemCount);
                        break;
                    case CareerItemType.Stress:

                        if (action._showDialog)
                        {
                            string desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STRESSADD");
                            if (itemCount < 0)
                            {
                                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STRESSREDUCE");
                            }
                            string title = string.Format(desc, "");

                            string value = itemCount.ToString();
                            if(itemCount>0)
                            {
                                value = "+" + value;
                            }
                             
                            UIManager.Instance.ShowValue(title, value, null);
                        }
                        GameManager.Instance._careerGame._player.StressChange(itemCount);
                        break;
                    case CareerItemType.Spirit:

                        if (action._showDialog)
                        {
                            string desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.SPIRITADD");
                            if (itemCount < 0)
                            {
                                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.SPIRITREDUCE");
                            }
                            string title = string.Format(desc, "");

                            string value = itemCount.ToString();
                            if (itemCount > 0)
                            {
                                value = "+" + value;
                            }

                            UIManager.Instance.ShowValue(title, value, null);
                        }

                        GameManager.Instance._careerGame._player.SpiritChange(itemCount);
                        break;
                    case CareerItemType.Stamina:

                        if (action._showDialog)
                        {
                            string desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STAMINAADD");
                            if (itemCount < 0)
                            {
                                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STAMINAREDUCE");
                            }
                            string title = string.Format(desc, "");

                            string value = itemCount.ToString();
                            if (itemCount > 0)
                            {
                                value = "+" + value;
                            }

                            UIManager.Instance.ShowValue(title, value, null);
                        }

                        GameManager.Instance._careerGame._player.StaminaChange((int)itemCount);
                        break;
                    case CareerItemType.StressLimit:
                        if (action._showDialog)
                        {
                            string desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STRESS_UPPERLIMIT");
                            string title = string.Format(desc, "");

                            string value = itemCount.ToString();
                            if (itemCount > 0)
                            {
                                value = "+" + value;
                            }

                            UIManager.Instance.ShowValue(title, value, null);
                        }
                        GameManager.Instance._careerGame._player._stressLimit += itemCount;
                        break;
                    case CareerItemType.SpiritLimit:
                        if (action._showDialog)
                        {
                            string desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.SPIRIT_UPPERLIMIT");
                            string title = string.Format(desc, "");

                            string value = itemCount.ToString();
                            if (itemCount > 0)
                            {
                                value = "+" + value;
                            }

                            UIManager.Instance.ShowValue(title, value, null);
                        }
                        GameManager.Instance._careerGame._player._spiritLimit += itemCount;
                        break;
                    case CareerItemType.StaminaLimit:
                        if (action._showDialog)
                        {
                            string desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STAMINA_UPPERLIMIT");
                            string title = string.Format(desc, "");

                            string value = itemCount.ToString();
                            if (itemCount > 0)
                            {
                                value = "+" + value;
                            }

                            UIManager.Instance.ShowValue(title, value, null);
                        }
                        GameManager.Instance._careerGame._player._staminaLimit += (int)itemCount;
                        break;
                    case CareerItemType.Buff:
                        GameManager.Instance._careerGame._player.AddBuff(action._item._buff);
                        break;
                    case CareerItemType.PracticeTeam:
                        GameManager.Instance._careerGame.AddPracticeTeam(action._item._practiceTeam.ID);
                        break;
                    case CareerItemType.TrainPlan:
                        GameManager.Instance._careerGame.AddAvaliableTrainPlan(action._item._trainPlan.ID);
                        break;
                    case CareerItemType.Fans:
                        float fansCount = itemCount;
                        if(action._item._fansRandom)
                        {
                            fansCount *= Utility.Random(GameManager.Instance._random, 0.91f, 1.09f);
                        }
                        if (action._item._addSNSNotice)
                        {
                            GameManager.Instance._careerGame.AddSNSNotice(action._item._SNSNoticeText, (int)fansCount);
                        }
                        GameManager.Instance._careerGame._player.FansChange((int)fansCount);
                        break;
                    case CareerItemType.Salary:
                        GameManager.Instance._careerGame._player.Salary += (int)itemCount;
                        break;
                    case CareerItemType.Item:
                        GameManager.Instance._careerGame.AddGoods(action._item._item, (int)itemCount);
                        break;
                    default:
                        Debug.Log("TODO player action " + action._item._type);
                        break;
                }
                if (directCallback && null != callback)
                    callback();
                break;
            case CareerActionType.StartDialog:
                ModDialogManager.StartDialogue(action._dialog, callback);
                break;

            case CareerActionType.PaySalary:

                GameManager.Instance._careerGame._player.GetSalary();
                if (null != callback)
                {
                    callback();
                }

                break;

            case CareerActionType.Train:
                List<UICareerDialogueCustom.DialogData> trainData = new List<UICareerDialogueCustom.DialogData>();
                trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.DIALOG.START00") });
                trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.DIALOG.START01") });
                trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.OpenUITrainSelect });
                trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.DIALOG.START02") });
                trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = () => { UIManager.Instance.ShowBlackScreen(); } });
                trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.DIALOG.START03") });
                if (null != action._trainDialog)
                {
                    trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.StartDialog, _dialog = action._trainDialog });
                }
                trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.DIALOG.END01") });
                trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.DIALOG.END02") });
                trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.OpenUITrainResult });
                trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = () => { UIManager.Instance.HideBlackScreen(); } });
                trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.DIALOG.END03") });

                UICareerDialogueCustom.Show(trainData, new UICareerDialogueCustom.OnDialogComplete((b)=> { if (null != callback) callback(); }));

                break;
            case CareerActionType.PracticeMatch:
                GameManager.Instance._careerGame._practiceTime--;
                List<UICareerDialogueCustom.DialogData> practiceData = new List<UICareerDialogueCustom.DialogData>();
                practiceData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOG.START01") });
                practiceData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.OpenUIPractice });
                if (!action._practiceOnce)
                {
                    if(null != callback)
                    {
                        callback();
                    }

                    if (GameManager.Instance._careerGame._practiceTime <= 0)
                    {
                        practiceData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOG.END02") });
                        practiceData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = () => { GameManager.Instance._careerGame.Continue(); } });
                    }
                    else
                    {
                        practiceData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOG.END01") });
                        practiceData.Add(new UICareerDialogueCustom.DialogData()
                        {
                            _type = UICareerDialogueCustom.DialogDataType.MultipleChoice,
                            _choices = new List<string>() { Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOG.YES"), Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.DIALOG.NO") },
                            _choiceEffect = new List<UICareerDialogueCustom.DialogAction>() {
                                new UICareerDialogueCustom.DialogAction() { _type = UICareerDialogueCustom.DialogActionType.DoMethod, _method = (b)=> 
                                {
                                    TakeAction(action);
                                } } ,
                                new UICareerDialogueCustom.DialogAction() {  _type = UICareerDialogueCustom.DialogActionType.DoMethod, _method = (b)=>
                                {
                                    GameManager.Instance._careerGame.Continue();
                                } } }
                                });
                    }
                }
                UICareerDialogueCustom.Show(practiceData, new UICareerDialogueCustom.OnDialogComplete((b) => { if (null != callback) callback(); }));
                break;

            case CareerActionType.PlayMatch:

                CfgCareerTeam cfgTeam = GameManager.Instance._careerGame._teamManager.GetTeam(action._team.ID);

                if (cfgTeam._members.Length < 5)
                    Debug.LogError("Team members' count is not enough");

                if (!GameManager.Instance._careerGame._bUseMod)
                    UnityAnalytics.AnalyticsReport(AnalyticsType.Story1_Behavior, "StartMatch_" +LanguageManager.Instance.GetText(cfgTeam._name), 1);

                GameManager.Instance._careerGame._teams.Clear();
                GameManager.Instance._careerGame._clubs.Clear();

                EMTeam playerTeam = new EMTeam();
                playerTeam._data.members = new List<int>();
                foreach (var m in GameManager.Instance._careerGame._playerTeamMembers)
                {
                    playerTeam._data.members.Add((int)m);
                }
                playerTeam._data.mobaLineupData = new MobaLineupData();
                playerTeam._data.mobaLineupData.teamInstruction = GameManager.Instance._careerGame._teamInstruction;

                GameManager.Instance._careerGame._teams.Add(0, playerTeam);

                EMTeam team = new EMTeam();
                team._data.id = (int)action._team.ID;
                team._data.clubId = (int)action._team.ID;
                team._data.members = new List<int>() { -(int)cfgTeam._members[0].ID, -(int)cfgTeam._members[1].ID, -(int)cfgTeam._members[2].ID, -(int)cfgTeam._members[3].ID, -(int)cfgTeam._members[4].ID };
                team._data.mobaLineupData = new MobaLineupData();
                GameManager.Instance._careerGame._teams.Add((int)action._team.ID, team);

                EMClub club = new EMClub();
                club._data.name = Language.Instance.GetText(GameManager.Instance._careerGame._player._teamName);
                club._icon = GameManager.Instance._careerGame._player.GetTeamLogo();
                GameManager.Instance._careerGame._clubs.Add(0, club);
                EMClub opClub = new EMClub();
                opClub._data.name = Language.Instance.GetText(cfgTeam._name);
                opClub._icon = cfgTeam._imageIcon;
                GameManager.Instance._careerGame._clubs.Add((int)action._team.ID, opClub);

                int hero = 1;
                GameManager.Instance._careerGame._teammembers.Clear();
                //TODO 添加己方选手和对方选手到临时的teammember字典
                foreach (var m in GameManager.Instance._careerGame._playerTeamMembers)
                {
                    EMTeamMember member;
                    if (m > 0)
                        member = GameManager.Instance._careerGame.GetNPC((uint)m).GetTeamMember();
                    else
                        member = GameManager.Instance._careerGame._player.GetTeamMember();

                    member.mobaGameUseHero = hero++;

                    //GameManager.Instance._careerGame._teammembers.Add((int)m, member);
                    GameManager.Instance._careerGame._teammembers[(int)m] = member;
                }

                foreach (var m in cfgTeam._members)
                {
                    EMCareerOpponent op = new EMCareerOpponent();
                    op.Init(m);
                    EMTeamMember opMember = op.GetTeamMember();
                    opMember.mobaGameUseHero = hero++;
                    //GameManager.Instance._careerGame._teammembers.Add(opMember._data.id, opMember);
                    GameManager.Instance._careerGame._teammembers[(int)opMember._data.id] = opMember;
                }

                //e._team
                GameManager.Instance._careerGame._match = new EMMatch();
                EMMatch match = GameManager.Instance._careerGame._match;
                match._cupGameType = EMGameType.MOBA;
                match._gameSystem = action._bo;
                match._team1Id = 0;
                match._team2Id = (int)action._team.ID;
                match._onMatchEnd = delegate {
                    if (!GameManager.Instance._careerGame._bUseMod)
                        UnityAnalytics.AnalyticsReport(AnalyticsType.Story1_Behavior, "EndMatch_" + LanguageManager.Instance.GetText(cfgTeam._name), 1);
                    callback();
                };
                match._loseEndDialogue = action._loseEndDialogue;

                //UIManager.Instance.Command(UIOperation.Show, UIModelName.BanPicksiMulation, UIManager.CanvasType.top);
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerPreMatch, UIManager.CanvasType.top);

                EMCareerGameRender.Instance.Hide();

                break;

            case CareerActionType.StartQuestion:

                int maxIndex = 100;
                if(action._indexQuestion==1)
                {
                    GameManager.Instance._careerGame._questionAnswer = new List<bool>();
                    GameManager.Instance._careerGame._questionID = new List<int>();
                }
           
                List<UICareerDialogueCustom.DialogData> QuestionData = new List<UICareerDialogueCustom.DialogData>();

                int q1Index = UnityEngine.Random.Range(1, maxIndex+1);
                while (GameManager.Instance._careerGame._questionID.Contains(q1Index))
                    q1Index = UnityEngine.Random.Range(1, maxIndex + 1);

                string q1 = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.QUESTION.QUESTION_"+ q1Index.ToString());
                string q1RightText = UICareerDialogue.GetPatternTextPara(q1, "right");
                GameManager.Instance._careerGame._questionID.Add(q1Index);

                QuestionData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.QUESTION.QUESTION_" + q1Index.ToString()) });
                QuestionData.Add(new UICareerDialogueCustom.DialogData()
                {
                    _type = UICareerDialogueCustom.DialogDataType.MultipleChoice,
                    _choices = new List<string>() { Language.Instance.GetText("STRINGS.UI.CAREERUI.QUESTION.QUESTION_YES"), Language.Instance.GetText("STRINGS.UI.CAREERUI.QUESTION.QUESTION_NO") },
                    _choiceEffect = new List<UICareerDialogueCustom.DialogAction>() {
                                new UICareerDialogueCustom.DialogAction() { _type = UICareerDialogueCustom.DialogActionType.DoMethod, _method = (b)=>
                                {
                                    GameManager.Instance._careerGame._questionAnswer.Add(q1RightText=="yes");
                                } } ,
                                new UICareerDialogueCustom.DialogAction() {  _type = UICareerDialogueCustom.DialogActionType.DoMethod, _method = (b)=>
                                {
                                    GameManager.Instance._careerGame._questionAnswer.Add(q1RightText!="yes");
                                } } }
                });

                QuestionData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = LanguageManager.Instance.GetText(".........")});
                UICareerDialogueCustom.Show(QuestionData, new UICareerDialogueCustom.OnDialogComplete((b) => {
                    if (null != callback)
                        callback();
                }));

                break;

            case CareerActionType.EndQuestion:

                int count = 0;
                foreach (var item in GameManager.Instance._careerGame._questionAnswer)
                {
                    if (item == true)
                    {
                        count++;
                    }
                }

                float addExp = 0.25F * GameManager.Instance._careerGame._player.LEVELUP_EXP;
                float addStress = 0;
                if (count == 0)
                {
                    addExp *= 0F;
                    addStress = 30;
                }
                else if (count == 1)
                {
                    addExp *= 0.4F;
                    addStress = 10;
                }
                else if (count == 2)
                {
                    addExp *= 0.7F;
                }
                else if (count == 3)
                {
                    addExp *= 1F;
                }

                string descExp = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.EXP");
                string valueExp = ((int)addExp).ToString();
                if (addExp > 0)
                {
                    valueExp = "+" + valueExp;
                }
                descExp = string.Format(descExp, valueExp);

                string descStress = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STRESSREDUCE");
                string valueStress = ((int)addStress).ToString();
                if (addStress > 0)
                {
                    descStress = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STRESSADD");
                    valueStress = "+" + valueStress;
                }
                descStress = string.Format(descStress, valueStress);

                List<UICareerDialogueCustom.DialogData> DialogData = new List<UICareerDialogueCustom.DialogData>();


                bool levelUp = false;
                levelUp = GameManager.Instance._careerGame._player.AddGameExp((float)addExp);

                if (addExp > 0 && addStress>0)
                {
                    DialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = descExp });
                    DialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = delegate { ShowExpEffect((int)addExp); } });

                    DialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = descStress });
                    DialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = delegate { ShowStressEffect((int)addStress); } });
                    DialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = ".........." });

                    UICareerDialogueCustom.Show(DialogData, new UICareerDialogueCustom.OnDialogComplete((b) => {

                        if(levelUp)
                        {
                            List<UICareerDialogueCustom.DialogData> dialogData = new List<UICareerDialogueCustom.DialogData>();
                            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.LEVELUP") });
                            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.OpenAllocatePoints });
                            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = callback });
                            UICareerDialogueCustom.Show(dialogData, null);
                        }
                        else
                        {
                            if (null != callback)
                                callback();
                        }
                    }));

                }
                else if (addStress > 0)
                {
                    DialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = descStress });
                    DialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = delegate { ShowStressEffect((int)addStress); } });
                    DialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = ".........." });
                    UICareerDialogueCustom.Show(DialogData, new UICareerDialogueCustom.OnDialogComplete((b) => {
                        if (null != callback)
                            callback();
                    }));
                }
                else if (addExp > 0)
                {
                    DialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = descExp });
                    DialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = delegate { ShowExpEffect((int)addExp); } });
                    DialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = ".........." });

                    UICareerDialogueCustom.Show(DialogData, new UICareerDialogueCustom.OnDialogComplete((b) => {
                        if (levelUp)
                        {
                            List<UICareerDialogueCustom.DialogData> dialogData = new List<UICareerDialogueCustom.DialogData>();
                            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.LEVELUP") });
                            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.OpenAllocatePoints });
                            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.TakeAction, _action = callback });
                            UICareerDialogueCustom.Show(dialogData, null);
                        }
                        else
                        {
                            if (null != callback)
                                callback();
                        }
                    }));
                }

                break;

            case CareerActionType.NextTime:
                GameManager.Instance._careerGame.Continue();
                if (null != callback)
                    callback();
                break;
            case CareerActionType.NextDay:
                Debug.Log("TODO next day logic");
                GameManager.Instance._careerGame.Continue();
                if (null != callback)
                    callback();
                break;
            case CareerActionType.BlackScreenStart:
                UIManager.Instance.ShowBlackScreen();
                if (null != callback)
                    callback();
                break;
            case CareerActionType.BlackScreenEnd:
                UIManager.Instance.HideBlackScreen();
                if (null != callback)
                    callback();
                break;
            case CareerActionType.OpenUISell:
                CfgCareerStore cfgStore = GameManager.Instance._careerGame._storeManager.GetStore(action._store);
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerStore, UIManager.CanvasType.top, action._store, action._forceRefresh, false, callback);
         
                break;

            case CareerActionType.OpenStore:
                CfgCareerStore cfgStoreOpen = GameManager.Instance._careerGame._storeManager.GetStore(action._store);
                Dictionary<int,int> goods = GameManager.Instance._careerGame.GetStoreGood(action._store);
                if (goods.Count > 0)
                {
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerStore, UIManager.CanvasType.top, action._store, action._forceRefresh, true, callback);
                }
                else
                {
                    if (null != callback)
                        callback();
                }
        
                break;
            case CareerActionType.CustomEvent:
                if (null != action._customEvent)
                    action._customEvent();
                break;

            case CareerActionType.LoadLastSave:

                if (null != callback)
                    callback();

                GameManager.Instance._saveSystemCareer.Refresh();
                if (GameManager.Instance._saveSystemCareer._mostRecentSave !=null)
                {
                    EMCareerGameRender.Instance.Hide();
                    GameManager.Instance.ClearCareerGameData();
                    UIManager.Instance.ClearAllUI();
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerLoadingGame, UIManager.CanvasType.top, false);
                    UIManager.Instance.Command(UIOperation.Hide, UIModelName.Login, UIManager.CanvasType.normal);
                    UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerSaveLoad, UIManager.CanvasType.normal);
                    GameManager.Instance._saveSystemCareer.Load(GameManager.Instance._saveSystemCareer._mostRecentSave);
                }
                else
                {
                    GameManager.Instance.ClearCareerGameData();
                    EMCareerGameRender.Instance.Hide();
                    UIManager.Instance.ClearAllUI();
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.Login, UIManager.CanvasType.normal);
                }
             
                break;

            case CareerActionType.QuitGame:

                if (null != callback)
                    callback();

                GameManager.Instance.ClearCareerGameData();
                EMCareerGameRender.Instance.Hide();
                UIManager.Instance.ClearAllUI();
                UIManager.Instance.Command(UIOperation.Show, UIModelName.Login, UIManager.CanvasType.normal);
              
                break;

            case CareerActionType.RestartGame:

                if (null != callback)
                    callback();

                GameManager.Instance.ClearCareerGameData();
                EMCareerGameRender.Instance.Hide();
                UIManager.Instance.ClearAllUI();
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerLoadingGame, UIManager.CanvasType.top, true);
              
                break;

            case CareerActionType.OpenUIRelation:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerNavigationBar, UIManager.CanvasType.top, UICareerNavigationBar.ButtonType.Relation, callback);
                ((UICareerNavigationBar)UIManager.Instance.GetUI(UIModelName.CareerNavigationBar, UIManager.CanvasType.top)).OpenTargetReltaion(action._npcRelation);
                break;

            case CareerActionType.OpenUIResearch:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerResearch, UIManager.CanvasType.top, callback);
                break;

            case CareerActionType.OpenUIPhone:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerNPCAppointmentSingle, UIManager.CanvasType.normal,action._phoneNpcID,action._phoneDialog, callback);
                break;

            case CareerActionType.CloseUIPhone:
                UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerNPCAppointmentSingle, UIManager.CanvasType.normal, callback);
                break;

            case CareerActionType.OpenMap:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerMap, UIManager.CanvasType.top, action._openSceneID, callback);
                break;

            case CareerActionType.OpenUITeamMember:

                List<int> ids = new List<int>();
                for (int i = 0; i < action._showTeam._members.Length; i++)
                {
                    int id = -1 * (int)action._showTeam._members[i].ID;
                    ids.Add(id);
                }
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTeamMember, UIManager.CanvasType.top, ids[0],ids,null,false,callback);
                break;

            case CareerActionType.OpenUIAllocatePoints:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerAllocatePoints, UIManager.CanvasType.top, callback);;
                break;

            case CareerActionType.OpenUISkillManage:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerSkillManage, UIManager.CanvasType.top, UICareerSkillManage.ManageType.Forget, callback);
                break;

            case CareerActionType.OpenUISave:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerSaveLoad, UIManager.CanvasType.top,"Save", callback);
                break;

            case CareerActionType.OpenUICreatePlayer:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerCreatePlayer, UIManager.CanvasType.normal, callback);
                break;

            case CareerActionType.OpenUICreateTeam:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerCreateTeam, UIManager.CanvasType.normal, callback);
                break;

            case CareerActionType.OpenUIBag:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerBag, UIManager.CanvasType.top, callback);
                break;

            case CareerActionType.AddPracticeTeam:
                if(null != action._practiceTeam)
                {
                    GameManager.Instance._careerGame.AddPracticeTeam(action._practiceTeam.ID);
                }
                if (null != callback)
                    callback();
                break;

            case CareerActionType.OpenLadder:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerLadder, UIManager.CanvasType.top, callback);
                break;
            case CareerActionType.AddLadderGoal:
                if (null == GameManager.Instance._careerGame._player._ladderAvaliableGoalScores)
                    GameManager.Instance._careerGame._player._ladderAvaliableGoalScores = new List<int>();
                GameManager.Instance._careerGame._player._ladderAvaliableGoalScores.Add(action._ladderGoal._scoreRequire);
                if (null != callback)
                    callback();
                break;

            case CareerActionType.OpenSNSPhone:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerSNSPhone, UIManager.CanvasType.bottom, false);
                if (null != callback)
                    callback();
                break;
            case CareerActionType.CloseSNSPhone:
                UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerSNSPhone, UIManager.CanvasType.bottom);
                if (null != callback)
                    callback();
                break;
            case CareerActionType.TutorialSkillResearch:
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTutorialSkill, UIManager.CanvasType.normal);
                if (null != callback)
                    callback();
                break;
            default:
                Debug.Log("TODO take action : " + action._type.ToString());
                if (null != callback)
                    callback();
                break;
        }
        return true;
    }

    public static string GetActionDesc(CfgCareerAction action, bool keyWordCollor = true, float extraValue = 0)
    {
        string desc = "";

        switch (action._type)
        {
            case CareerActionType.GetItem:
                desc = GetItemActionDesc(action._item, keyWordCollor, extraValue);
                break;
            case CareerActionType.PracticeMatch:
            case CareerActionType.CustomEvent:
                break;
            case CareerActionType.NPCGetItem:
                uint id = action._npcGetItem;
                CfgCareerNPC npc = GameManager.Instance._careerGame._npcManager.GetNpc(id);
                if (npc != null)
                    desc += LanguageManager.Instance.GetText(npc._roleData._name);
                desc += GetItemActionDesc(action._npcItem, keyWordCollor, extraValue);
                break;
            case CareerActionType.TeamGetItem:
                desc = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.TEAM"), GetItemActionDesc(action._teamItem, keyWordCollor, extraValue));
                break;
            default:
                desc = ("TODO complete action desc of " + action._type.ToString());
                break;
        }

        return desc;
    }

    public static string GetActionFailDesc(CfgCareerAction action)
    {
        string desc = "";

        switch (action._type)
        {
            case CareerActionType.GetItem:
                switch (action._item._type)
                {
                    case CareerItemType.Money:
                        desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.MONEYNOTENOUGH");
                        break;
                    default:
                        desc = "TODO Get item failed " + action._item._type.ToString();
                        break;
                }
                break;
            default:
                desc = "TODO Take action failed " + action._type.ToString();
                break;
        }

        return desc;
    }

    public static string GetItemActionDesc(CfgCareerItem item, bool keyWordCollor = false, float extraValue = 0)
    {
        string desc = "";
        List<string> param = new List<string>();

        float itemCount = item._itemCount;
        if (item._useLocalVariable && !string.IsNullOrEmpty(item._localVariable))
            itemCount = extraValue;

        switch (item._type)
        {
            case CareerItemType.Relation:
                if (itemCount > 0)
                {
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.RELATIONADD");
                    param.Add(Language.Instance.GetText(GameManager.Instance._careerGame.GetNPC(item._npc)._nickName));
                    param.Add(itemCount.ToString());
                }
                else
                {
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.RELATIONREDUCE");
                    param.Add(Language.Instance.GetText(GameManager.Instance._careerGame.GetNPC(item._npc)._nickName));
                    param.Add((-itemCount).ToString());
                }
                break;

            case CareerItemType.RelationLevel:
                int relationLevel = GameManager.Instance._careerGame._player.GetRelationLevel(item._npcRelationLevel);
                if (relationLevel - itemCount == 0)
                {
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.RELATIONLEVELEARLY");
                    param.Add(Language.Instance.GetText(GameManager.Instance._careerGame.GetNPC(item._npcRelationLevel)._nickName));
                    param.Add(Language.Instance.GetText(GameManager.Instance._careerGame._npcManager.GetNpc(item._npcRelationLevel)._relationTag));
                }
                else
                {
                    if (relationLevel >= 10)
                    {
                        desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.RELATIONLEVELFINAL");
                        param.Add(Language.Instance.GetText(GameManager.Instance._careerGame.GetNPC(item._npcRelationLevel)._nickName));
                        param.Add(Language.Instance.GetText(GameManager.Instance._careerGame._npcManager.GetNpc(item._npcRelationLevel)._relationTag));
                    }
                    else
                    {
                        desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.RELATIONLEVELMIDDLE");
                        param.Add(Language.Instance.GetText(GameManager.Instance._careerGame.GetNPC(item._npcRelationLevel)._nickName));
                        param.Add(Language.Instance.GetText(GameManager.Instance._careerGame._npcManager.GetNpc(item._npcRelationLevel)._relationTag));
                        param.Add(relationLevel.ToString());
                    }
                }
                break;

            case CareerItemType.Money:
                if (itemCount > 0)
                {
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.MONEYADD");
                    param.Add(itemCount.ToString());
                }
                else
                {
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.MONEYREDUCE");
                    param.Add((-itemCount).ToString());
                }
                break;

            case CareerItemType.Ability_Character:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.CHARACTERABILITYADD");

                int characterLevel = GameManager.Instance._careerGame._player.GetCharacterAbilityLevel(item._characterAbility);
                int characterMaxLevel = GameManager.Instance._careerGame._player.GetCharacterAbilityMaxLevel(item._characterAbility);

                if (characterLevel >= characterMaxLevel && GameManager.Instance._careerGame._player._characterAbility[(int)item._characterAbility] + itemCount >= EMCareerRole.CHARACTER_ABILITY_KEY[characterMaxLevel])
                {
                    itemCount += EMCareerRole.CHARACTER_ABILITY_KEY[characterMaxLevel] - GameManager.Instance._careerGame._player._characterAbility[(int)item._characterAbility] - itemCount;
                }
                else
                {
                    int characterAbility = GameManager.Instance._careerGame._player._characterAbility[(int)item._characterAbility] + (int)itemCount;
                    for (int i = 0; i < EMCareerRole.CHARACTER_ABILITY_KEY.Length; i++)
                    {
                        if (EMCareerRole.CHARACTER_ABILITY_KEY[i] <= characterAbility && EMCareerRole.CHARACTER_ABILITY_KEY[i] > characterAbility - itemCount)
                        {
                            desc += string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.CHARACTERLEVELADD"),
                                                Language.Instance.GetText("STRINGS.CONFIG.CAREER_ABILITY." + item._characterAbility.ToString()),
                                                (i + 1).ToString());
                            break;
                        }
                    }
                }
                param.Add(Language.Instance.GetText("STRINGS.CONFIG.CAREER_ABILITY." + item._characterAbility.ToString()));
                param.Add(itemCount.ToString());

                break;

            case CareerItemType.Stress:
                if (itemCount > 0)
                {
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STRESSADD");
                    param.Add(itemCount.ToString());
                }
                else
                {
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STRESSREDUCE");
                    param.Add((-itemCount).ToString());
                }
                break;

            case CareerItemType.Spirit:
                if (itemCount > 0)
                {
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.SPIRITADD");
                    param.Add(itemCount.ToString());
                }
                else
                {
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.SPIRITREDUCE");
                    param.Add((-itemCount).ToString());
                }
                break;

            case CareerItemType.Stamina:
                if (itemCount > 0)
                {
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STAMINAADD");
                    param.Add(itemCount.ToString());
                }
                else
                {
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STAMINAREDUCE");
                    param.Add((-itemCount).ToString());
                }
                break;

            case CareerItemType.Skill:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.GETSKILL");
                if (null != item._skill._skillEffect)
                    param.Add(Language.Instance.GetText(item._skill._skillBase._name) + "·" + Language.Instance.GetText(item._skill._skillEffect._name));
                else
                    param.Add(Language.Instance.GetText(item._skill._skillBase._name));
                break;

            case CareerItemType.Talent:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.GETTALENT");
                param.Add(Language.Instance.GetText(item._talent._name));
                break;

            case CareerItemType.SkillEffect:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.UNLOCKEFFECT");
                param.Add(Language.Instance.GetText(item._effect._name));
                break;

            case CareerItemType.Unlock_SkillLevel:
                if(item._skillCommon)
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.UNLOCKLEVEL_COMMON");
                else
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.UNLOCKLEVEL_SPECIFIC");
                param.Add(Language.Instance.GetText("STRINGS.UI.MOBA_BP.MCM_" + item._skillType) + "·" + Language.Instance.GetText("STRINGS.UI.MOBA_BP.HEROLEVEL" + item._skillLevel));
                break;

            case CareerItemType.SkillUpperLimit:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.SKILL_UPPERLIMIT");
                param.Add(" + " + itemCount.ToString());
                break;

            case CareerItemType.PracticeTeam:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.UNLOCK_PRACTICETEAM");
                if(null != item._practiceTeam)
                    param.Add(Language.Instance.GetText(item._practiceTeam._name));
                break;

            case CareerItemType.TrainPlan:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.UNLOCK_TRAINPLAN");
                if (null != item._trainPlan)
                    param.Add(Language.Instance.GetText(item._trainPlan._name));
                break;

            case CareerItemType.SpiritLimit:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.SPIRIT_UPPERLIMIT");
                if (itemCount >= 0)
                    param.Add(" + " + itemCount);
                else
                    param.Add(" - " + -itemCount);
                break;

            case CareerItemType.StressLimit:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STRESS_UPPERLIMIT");
                if (itemCount >= 0)
                    param.Add(" + " + itemCount);
                else
                    param.Add(" - " + -itemCount);
                break;

            case CareerItemType.StaminaLimit:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STAMINA_UPPERLIMIT");
                if (itemCount >= 0)
                    param.Add(" + " + itemCount);
                else
                    param.Add(" - " + -itemCount);
                break;

            case CareerItemType.Fans:
                
                if (itemCount >= 0)
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.FANSADD");
                else
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.FANSREDUCE");
                break;

            case CareerItemType.Salary:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.SALARY");
                if (itemCount >= 0)
                    param.Add(" + " + itemCount);
                else
                    param.Add(" - " + -itemCount);
                break;

            case CareerItemType.Ability_Battle:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.ABILITY_BATTLE");
                param.Add(Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + item._battleAbility.ToString()));
                if (itemCount >= 0)
                    param.Add(" + " + itemCount);
                else
                    param.Add(" - " + -itemCount);
                break;
            case CareerItemType.Exp_Battle_BaseOnLevel:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.EXP");
                param.Add(((int)(GameManager.Instance._careerGame._player.LEVELUP_EXP * itemCount)).ToString());
                break;
            case CareerItemType.Exp_Battle:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.EXP");
                param.Add(itemCount.ToString());
                break;

            case CareerItemType.Buff:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.BUFF");
                param.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.BUFF_" + item._buff._type));
                break;

            case CareerItemType.Item:
                if(itemCount >= 0)
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.ITEMADD");
                else
                    desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.ITEMREDUCE");
                param.Add(Language.Instance.GetText(GameManager.Instance._careerGame._goodsManager.GetGoods(item._item)._name));
                param.Add(((int)itemCount).ToString());
                break;

            case CareerItemType.HeroUnderstand:
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.HERO_UNDERSTAND");
                if(item._understand._isCommon)
                {
                    param.Add(LanguageManager.Instance.GetText("STRINGS.UI.MOBA_BP.MCM_"+ item._understand._character.ToString().ToUpper()));
                }
                else
                {
                    CfgChampionNew champion = GameManager.Instance._careerGame._championManager.GetChampion(item._understand._hero);
                    param.Add(LanguageManager.Instance.GetText(champion._name));
                }
                param.Add(((int)itemCount).ToString());
                break;
            default:
                desc = "FixMe 获得 " + itemCount + " " + item._type.ToString();
                break;
        }

        if(keyWordCollor)
        {
            for (int i = 0; i < param.Count; i++)
            {
                param[i] = "<color=#FFCF39>" + param[i] + "</color>";
            }
        }

        desc = string.Format(desc, param.ToArray());

        return desc;
    }

    public static string GetActionDetailDesc(CfgCareerAction action)
    {
        string result = "";
        switch(action._type)
        {
            case CareerActionType.GetItem:
                switch(action._item._type)
                {
                    case CareerItemType.TrainPlan:
                        result = Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.PLAYER_EXP") + "    <color=green>+" + action._item._trainPlan._exp + "</color>\n";
                        result += Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.TRAIN_CHAMPION_AMOUNT") + "    " + action._item._trainPlan._heroCount + "\n";

                        if (action._item._trainPlan._isAll)
                        {
                            result += string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.TRAIN_UNDERSTAND"),
                                Language.Instance.GetText(action._item._trainPlan._isCommon ? "STRINGS.UI.CAREERUI.TRAIN.UNDERSTAND_COMMON" : "STRINGS.UI.CAREERUI.TRAIN.UNDERSTAND_SPECIFIC"), "");
                        }
                        else
                        {
                            result += string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.TRAIN_UNDERSTAND"),
                                Language.Instance.GetText(action._item._trainPlan._isCommon ? "STRINGS.UI.CAREERUI.TRAIN.UNDERSTAND_COMMON" : "STRINGS.UI.CAREERUI.TRAIN.UNDERSTAND_SPECIFIC"),
                                Language.Instance.GetText("STRINGS.UI.MOBA_BP.MCM_" + action._item._trainPlan._character));
                        }

                        result += "    <color=green>+" + action._item._trainPlan._understand + "</color>\n";

                        if (action._item._trainPlan._stamina > 0)
                            result += Language.Instance.GetText("STRINGS.UI.CAREERUI.STATUS.STAMINA") + "    <color=red>-" + action._item._trainPlan._stamina + "</color>\n";
                        if (action._item._trainPlan._fans > 0)
                            result += Language.Instance.GetText("STRINGS.UI.TEAM.FOLLOWERS") + "    <color=red>-" + action._item._trainPlan._fans + "</color>\n";
                        if (action._item._trainPlan._roleCharacterAbility > 0)
                            result += Language.Instance.GetText("STRINGS.CONFIG.CAREER_ABILITY." + action._item._trainPlan._roleCharacter) + "    <color=red>-" + action._item._trainPlan._roleCharacterAbility + "</color>\n";
                        if (action._item._trainPlan._stress > 0)
                            result += Language.Instance.GetText("STRINGS.UI.CAREERUI.STATUS.STRESS") + "    <color=red>+" + action._item._trainPlan._stress + "</color>";
                        break;

                    case CareerItemType.Buff:
                        switch (action._item._buff._type)
                        {
                            case CfgCareerItemBuff.Type.AbilityValue:
                                result = string.Format(Language.Instance.GetText("BUFF_ABILITYVALUE_DESC"), Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + action._item._buff._ability), (action._item._buff._param >= 0 ? "+" : "") + action._item._buff._param);
                                break;
                            case CfgCareerItemBuff.Type.AbilityPercent:
                                result = string.Format(Language.Instance.GetText("BUFF_ABILITYVALUE_DESC"), Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + action._item._buff._ability), (action._item._buff._param >= 0 ? "+" : "") + (action._item._buff._param * 100) + "%");
                                break;
                            case CfgCareerItemBuff.Type.ExpValue:
                                result = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.BUFF_EXP_DESC"), (action._item._buff._param >= 0 ? "+" : "") + action._item._buff._param);
                                break;
                            case CfgCareerItemBuff.Type.ExpPercent:
                                result = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.BUFF_EXP_DESC"), (action._item._buff._param >= 0 ? "+" : "") + (action._item._buff._param * 100) + "%");
                                break;
                            case CfgCareerItemBuff.Type.UnderstandValue:
                                result = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.BUFF_UNDERSTAND_DESC"), (action._item._buff._param >= 0 ? "+" : "") + action._item._buff._param);
                                break;
                            case CfgCareerItemBuff.Type.UnderstandPercent:
                                result = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.BUFF_UNDERSTAND_DESC"), (action._item._buff._param >= 0 ? "+" : "") + (action._item._buff._param * 100) + "%");
                                break;
                        }
                        break;
                }
                break;
        }

        return result;
    }


    public static void ShowStressEffect(int itemCount)
    {
        string desc = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STRESSADD");
        if (itemCount < 0)
        {
            desc = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STRESSREDUCE");
        }
        string title = string.Format(desc, "");

        string value = itemCount.ToString();
        if (itemCount > 0)
        {
            value = "+" + value;
        }
        UIManager.Instance.ShowValue(title, value, null);
    }

    public static void ShowStaminaEffect(int itemCount)
    {
        string desc = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STAMINAADD");
        if (itemCount < 0)
        {
            desc = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.STAMINAREDUCE");
        }
        string title = string.Format(desc, "");

        string value = itemCount.ToString();
        if (itemCount > 0)
        {
            value = "+" + value;
        }

        UIManager.Instance.ShowValue(title, value, null);
    }

    public static void ShowFansEffect(int itemCount)
    {
        string desc = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.FANSADD");
        if (itemCount < 0)
        {
            desc = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.FANSREDUCE");
        }
        string title = desc;

        string value = itemCount.ToString();
        if (itemCount > 0)
        {
            value = "+" + value;
        }

        UIManager.Instance.ShowValue(title, value, null);
    }

    public static void ShowExpEffect(int itemCount)
    {
        string desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.ATIONDESC.EXP");
        string value = itemCount.ToString();
        if (itemCount > 0)
        {
            value = "+" + value;
        }
        desc = string.Format(desc, "");
        UIManager.Instance.ShowValue(desc, value, null);
    }

    public static void ShowAbilityEffect(EMCareerCharacter c, int itemCount)
    {
        UIManager.Instance.ShowAbility(c, itemCount, null);
    }

}