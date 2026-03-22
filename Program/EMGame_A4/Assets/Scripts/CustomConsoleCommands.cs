using UnityEngine;
using System;
using Wenzil.Console;
using Wenzil.Console.Commands;
using System.Collections.Generic;
using XL.Game.Language;

/// <summary>
/// Two custom commands being registered with the console. Registered commands persist between scenes but don't persist between multiple application executions.
/// </summary>

namespace Wenzil.Console
{
    public class CustomConsoleCommands : MonoBehaviour
    {
        void Start()
        {

            #region Career
            ConsoleCommandsDatabase.RegisterCommand("ChangeDate", "改变日期 参数:year month day", "ChangeDate year month day", ChangeDate);
            ConsoleCommandsDatabase.RegisterCommand("ChangeCharacterPoint", "增加选手社会属性 参数:id count", "ChangeCharacterPoint id count", ChangeCharacterPoint);
            ConsoleCommandsDatabase.RegisterCommand("AddCareerBattleExp", "增加生涯选手经验 参数:id(player : 0) count", "ChangeCharacterPoint id(player : 0) count", AddCareerBattleExp);
            ConsoleCommandsDatabase.RegisterCommand("AddLadderBattleScore", "添加天梯积分 参数:积分count", "AddLadderBattleScore int", AddLadderBattleScore);
            ConsoleCommandsDatabase.RegisterCommand("AddTalent", "添加天赋 参数:天赋id，0为添加全部", "AddTalent ID", AddTalent);
            ConsoleCommandsDatabase.RegisterCommand("AddSkillEffect", "添加技巧效果 参数:技巧效果id，0为添加全部", "AddSkillEffect ID", AddSkillEffect);
            ConsoleCommandsDatabase.RegisterCommand("AddHeroUnderStand", "添加英雄理解 参数:英雄id，0为添加全部", "AddHeroUnderStand ID Count", AddHeroUnderStand);
            ConsoleCommandsDatabase.RegisterCommand("CareerResearch", "技巧合成", "CareerResearch", CareerResearch);
            ConsoleCommandsDatabase.RegisterCommand("CareerSaveLoad", "保存", "CareerSaveLoad", CareerSaveLoad);
            ConsoleCommandsDatabase.RegisterCommand("CareerAllocatePoints", "点数分配", "CareerAllocatePoints", CareerAllocatePoints);
            ConsoleCommandsDatabase.RegisterCommand("CareerBag", "技巧合成", "背包", CareerBag);
            ConsoleCommandsDatabase.RegisterCommand("CareerGetItem", "添加道具 参数 id count", "CareerGetItem", CareerGetItem);
            ConsoleCommandsDatabase.RegisterCommand("CareerTraining", "训练", "CareerTraining", CareerTraining);
            ConsoleCommandsDatabase.RegisterCommand("CareerCreatePlayer", "选手创建", "CareerCreatePlayer", CareerCreatePlayer);
            ConsoleCommandsDatabase.RegisterCommand("CareerCreateTeam", "战队创建", "CareerCreateTeam", CareerCreateTeam);
            ConsoleCommandsDatabase.RegisterCommand("CareerRelationLevelUp", "关系升级 npcID", "CareerRelationLevelUp npcID", CareerRelationLevelUp);
            ConsoleCommandsDatabase.RegisterCommand("CareerRelationAddValue", "增加关系值 npcID value", "CareerRelationAddValue npcID value", CareerRelationAddValue);
            ConsoleCommandsDatabase.RegisterCommand("CareerUnlockTeam", "解锁战队 teamID，0为全部", "CareerUnlockTeam teamID", CareerUnlockTeam);
            #endregion

            #region Manager
            ConsoleCommandsDatabase.RegisterCommand("Retire", "退休选手 参数:选手ID", "RetireTeamMemer TeamMemberID", RetireTeamMemer);
            ConsoleCommandsDatabase.RegisterCommand("Injury", "受伤选手 参数:选手ID", "InjuryTeamMemer TeamMemberID", InjuryTeamMemer);
            ConsoleCommandsDatabase.RegisterCommand("NewJoin", "新加入选手 参数:选手ID", "NewTeamMemer TeamMemberID", NewTeamMemer);
            ConsoleCommandsDatabase.RegisterCommand("AddCredit", "增加信用币 参数:信用币数量（负数为减少）", "AddCredit Amount", AddCredit);
            ConsoleCommandsDatabase.RegisterCommand("AddCupPoints", "增加杯赛积分 参数:积分数量（负数为减少）", "AddCupPoints Amount", AddCupPoints);
            ConsoleCommandsDatabase.RegisterCommand("AddFinance", "增加资金 参数:资金量（负数为减少）", "AddFinance Amount", AddFinance);
            ConsoleCommandsDatabase.RegisterCommand("SetFinance", "设置资金 参数:资金量", "SetFinance Amount", SetFinance);
            ConsoleCommandsDatabase.RegisterCommand("GetMemberDecay", "获取衰退选手名单 参数:选手数量(缺省为10) 参数:联赛id(缺省为当前联赛)", "GetMemberDecay Amount LeagueID", GetMemberDecay);
            ConsoleCommandsDatabase.RegisterCommand("GetMemberTrainAdd", "获取选手训练增强名单 参数:选手数量(缺省为10) 参数:联赛id(缺省为当前联赛)", "GetMemberTrainAdd Amount LeagueID", GetMemberTrainAdd);
            ConsoleCommandsDatabase.RegisterCommand("AddClubExperience", "增加俱乐部经验 参数:经验值", "AddClubExperience Amount", AddClubExperience);
            ConsoleCommandsDatabase.RegisterCommand("SetPublicity", "设置好感度 参数:类型id(0.赞助商 1.选手 2.俱乐部 3.观众 4.代言) 参数:好感度数值 无参时返回好感度信息", "SetPublicity Type Amount", SetPublicity);
            ConsoleCommandsDatabase.RegisterCommand("SetMemberInjury", "设置选手伤病 参数:选手ID(缺省为玩家队内随机选手) 参数:伤病状态(0.健康 1.心理伤病 2.生理疾病 缺省为1or2)", "SetMemberInjury TeamMemberID InjuryState", SetMemberInjury);
            ConsoleCommandsDatabase.RegisterCommand("SetAchivementStat", "设置成就数据 参数:成就名 数据值", "SetAchivementStat Name Value", SetAchivementStat);
            ConsoleCommandsDatabase.RegisterCommand("SetAchivementUnlock", "设置成就解锁 参数:成就名", "SetAchivementUnlock Name", SetAchivementUnlock);

            ConsoleCommandsDatabase.RegisterCommand("TriggleMemberEvent", "触发选手事件 参数:选手INDEX,事件ID", "TriggleMemberEvent Index EventID", TriggleMemberEvent);

            ConsoleCommandsDatabase.RegisterCommand("GetDiscontent", "获得一个不满 参数:选手index 参数:不满类型(可缺省)", "GetDiscontent Index Type", GetDiscontent);
            ConsoleCommandsDatabase.RegisterCommand("RemoveDiscontent", "尝试消除一个不满 参数:选手index", "RemoveDiscontent Index", RemoveDiscontent);
            ConsoleCommandsDatabase.RegisterCommand("ChangeToWaitAndSee", "尝试将一个不满转化为观望 参数:选手index", "ChangeToWaitAndSee Index", ChangeToWaitAndSee);
            ConsoleCommandsDatabase.RegisterCommand("ChangeMemberEndurance", "修改队员耐力 参数:选手index 参数:改变量 value", "ChangeMemberEndurance Index Value", ChangeMemberEndurance);
            ConsoleCommandsDatabase.RegisterCommand("ChangeMemberPotential", "修改队员潜力 参数:选手index 参数:改变量 value(缺省为改为当前能力值)", "ChangeMemberPotential Index Value", ChangeMemberPotential);
            ConsoleCommandsDatabase.RegisterCommand("ChangeMemberAbility", "修改队员能力 参数:选手index 参数:能力index 参数:改变量 value", "ChangeMemberPotential Index Index Value", ChangeMemberAbility);
            ConsoleCommandsDatabase.RegisterCommand("AddMemberUnderstanding", "(MOBA)增加队员的技巧理解 参数:选手index 参数:数量num 参数:理解类型 type(缺省为随机类型) 参数:等级 level(缺省为随机) 参数:param (技巧理解 无 特定英雄理解id 类别英雄理解EMCharacter, 缺省为按类型随机)", "ChangeMemberPotential Index Num Type Level Param", AddMemberUnderstanding);
            ConsoleCommandsDatabase.RegisterCommand("SetMemberUnderstandingPotential", "修改选手理解池上限 参数:选手index 参数:值value", "SetMemberUnderstandingPotential index value", SetMemberUnderstandingPotential);
            ConsoleCommandsDatabase.RegisterCommand("SetMemberCharacteristic", "修改选手特性 参数:选手index 参数:特性index 参数:特性id", "SetMemberUnderstandingPotential index index id", SetMemberCharacteristic);
            #endregion
        }

        #region Career

        private static string ChangeDate(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            if (args.Length < 3)
            {
                return HelpCommand.Execute("ChangeDate");
            }
            else
            {
                try
                {
                    int Y = int.Parse(args[0]);
                    int M = int.Parse(args[1]);
                    int D = int.Parse(args[2]);
                    DateTime time = new DateTime(Y, M, D);
                    GameManager.Instance._careerGame._currentDate = time;
                }
                catch
                {
                    return "<color=red>Invalid 类型(int Required) : " + args[0] + args[1] + args[2] + "</color>";
                }
            }

            return "ChangeDate OK!";
        }

        private static string ChangeCharacterPoint(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            if (args.Length < 2)
            {
                return HelpCommand.Execute("ChangeCharacterPoint");
            }
            else
            {
                try
                {
                    int id = int.Parse(args[0]);
                    int count = int.Parse(args[1]);
                    GameManager.Instance._careerGame._player.ChangeCharacterPoint((EMCareerCharacter)(id), count);
                }
                catch
                {
                    return "<color=red>Invalid id count 类型(int Required) : " + args[0] + "</color>";
                }
            }

            return "ChangeCharacterPoint OK!";
        }

        private static string AddCareerBattleExp(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            if (args.Length < 2)
            {
                return HelpCommand.Execute("AddCareerBattleExp");
            }
            else
            {
                try
                {
                    uint id = uint.Parse(args[0]);
                    float count = float.Parse(args[1]);
                    EMCareerRole role = null;
                    if (id == 0)
                        role = GameManager.Instance._careerGame._player;
                    else
                        role = GameManager.Instance._careerGame.GetNPC(id);
                    if(null == role)
                    {
                        return "<color=red>Invalid id. Cannot find target player :" + id + "</color>";
                    }
                    else
                    {
                        role.AddGameExp(count);
                    }
                }
                catch
                {
                    return "<color=red>Invalid id count 类型(uint Required) : " + args[0] + "</color>";
                }
            }

            return "AddCareerBattleExp OK!";
        }

        private static string AddLadderBattleScore(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            if (args.Length < 1)
            {
                return HelpCommand.Execute("AddLadderBattleScore");
            }
            else
            {
                try
                {
                    int count = int.Parse(args[0]);
                    GameManager.Instance._careerGame._player._ladderBattleScore += count;
                }
                catch
                {
                    return "<color=red>Invalid count 类型(int Required) : " + args[0] + "</color>";
                }
            }

            return "AddLadderBattleScore OK!";
        }

        private static string AddHeroUnderStand(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            if (args.Length < 2)
            {
                return HelpCommand.Execute("AddHeroUnderStand");
            }
            else
            {
                try
                {
                    uint heroID = uint.Parse(args[0]);
                    int count = int.Parse(args[1]);

                    if(heroID==0)
                    {
                        foreach(var c in  GameManager.Instance._careerGame._championManager._Champions)
                        {
                            GameManager.Instance._careerGame._player.ChangeHeorUnderstand(c.ID.ToString(), count);
                        }

                        for (int i = 1; i <= 6; i++)
                            GameManager.Instance._careerGame._player.ChangeHeorUnderstand(((EMCharacter)i).ToString(), count);
                    }
                    else  
                    {
                        CfgChampionNew champion =  GameManager.Instance._careerGame._championManager.GetChampion(heroID);
                        if(champion!=null)
                            GameManager.Instance._careerGame._player.ChangeHeorUnderstand(champion.ID.ToString(), count);
                    }
                }
                catch
                {
                    return "<color=red>Invalid heroID 类型(uint Required) : " + args[0] + "</color>";
                }
            }

            return "AddHeroUnderStand OK!";
        }

        private static string CareerRelationLevelUp(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            if (args.Length < 1)
            {
                return HelpCommand.Execute("CareerRelationLevelUp");
            }
            else
            {
                try
                {
                    uint ncpID = uint.Parse(args[0]);
                    GameManager.Instance._careerGame._player.AddRelationLevel(ncpID);
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerRelationLevelResult, UIManager.CanvasType.top, ncpID);
                }
                catch
                {
                    return "<color=red>Invalid npcID 类型(uint Required) : " + args[0] + "</color>";
                }
            }
              
            return "Open CareerRelationLevelUp OK!";
        }

        private static string CareerRelationAddValue(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            if (args.Length < 2)
            {
                return HelpCommand.Execute("CareerRelationLevelUp");
            }
            else
            {
                try
                {
                    uint ncpID = uint.Parse(args[0]);
                    int value = int.Parse(args[1]);
                    GameManager.Instance._careerGame._player.AddRelation(ncpID, value);
                }
                catch
                {
                    return "<color=red>Invalid npcID 类型(uint Required) : " + args[0] + "</color>";
                }
            }

            return "Open CareerRelationAddValue OK!";
        }

        private static string CareerUnlockTeam(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            if (args.Length < 1)
            {
                return HelpCommand.Execute("CareerUnlockTeam");
            }
            else
            {
                try
                {
                    uint team = uint.Parse(args[0]);
                    if(team == 0)
                    {
                        foreach (var t in GameManager.Instance._careerGame._teamManager._values)
                        {
                            GameManager.Instance._careerGame.AddPracticeTeam(t.ID);
                        }
                    }
                    else
                    {
                        GameManager.Instance._careerGame.AddPracticeTeam(team);
                    }
                }
                catch
                {
                    return "<color=red>Invalid teamID 类型(uint Required) : " + args[0] + "</color>";
                }
            }

            return "CareerUnlockTeam OK!";
        }

        private static string CareerResearch(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerResearch, UIManager.CanvasType.top);
            return "Open CareerResearch OK!";
        }

        private static string CareerCreatePlayer(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerCreatePlayer, UIManager.CanvasType.top);
            return "Open CareerResearch OK!";
        }

        private static string CareerCreateTeam(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerCreateTeam, UIManager.CanvasType.top);
            return "Open CareerResearch OK!";
        }

        private static string CareerSaveLoad(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerSaveLoad, UIManager.CanvasType.top, "Save");
            return "Open CareerResearch OK!";
        }

        private static string CareerAllocatePoints(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerAllocatePoints, UIManager.CanvasType.top);
            return "Open CareerResearch OK!";
        }

        private static string CareerBag(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerBag, UIManager.CanvasType.top);
            return "Open CareerResearch OK!";
        }

        private static string CareerGetItem(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            if (args.Length < 2)
            {
                return HelpCommand.Execute("CareerRelationLevelUp");
            }
            else
            {
                try
                {
                    int item = int.Parse(args[0]);
                    int value = int.Parse(args[1]);

                    if(null == GameManager.Instance._careerGame._goodsManager.GetGoods(item))
                    {
                        return "<color=red>Cannot Find Item : " + args[0] + " !</color>";
                    }

                    GameManager.Instance._careerGame.AddGoods(item, value);
                }
                catch
                {
                    return "<color=red>Invalid npcID 类型(int Required) : " + args[0] + "</color>";
                }
            }

            return "CareerGetItem OK!";
        }

        private static string CareerTraining(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }

            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerBag, UIManager.CanvasType.top);
          
            List<UICareerDialogueCustom.DialogData> trainData = new List<UICareerDialogueCustom.DialogData>();
            trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.DIALOG.START01") });
            trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.OpenUITrainSelect
            });
            trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.DIALOG.START02") });
            trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.DIALOG.END01") });
            trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.DIALOG.END02") });
            trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.OpenUITrainResult });
            trainData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.DIALOG.END03") });
            UICareerDialogueCustom.Show(trainData, null);
            return "Open CareerTraining OK!";
        }

        private static string AddTalent(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }


            if (args.Length < 1)
            {
                return HelpCommand.Execute("AddTalent");
            }
            else
            {
                try
                {
                    uint talentID = uint.Parse(args[0]);
                    if(talentID == 0)
                    {
                        foreach( var t in   GameManager.Instance._careerGame._talentManager.Values)
                        {
                            GameManager.Instance._careerGame._player.AddTalent(t.ID);
                        }
                    }
                    else
                    {
                       CfgCareerTalent talent =  GameManager.Instance._careerGame._talentManager.GetTalent(talentID);
                       if (talent!=null)
                            GameManager.Instance._careerGame._player.AddTalent(talentID);
                    }
                }
                catch
                {
                    return "<color=red>Invalid TalentID 类型(INT Required) : " + args[0] + "</color>";
                }
            }

            return "AddTalent done!";
        }

        private static string AddSkillEffect(params string[] args)
        {
            if (null == GameManager.Instance._careerGame)
            {
                return "<color=red>Error Not Fount Career Game!</color>";
            }


            if (args.Length < 1)
            {
                return HelpCommand.Execute("AddSkillEffect");
            }
            else
            {
                try
                {
                    uint skillEffect = uint.Parse(args[0]);
                    if (skillEffect == 0)
                    {
                        foreach (var t in GameManager.Instance._careerGame._talentSkillEffectManager.Values)
                        {
                            GameManager.Instance._careerGame._player.AddSkillEffect(t.ID);
                        }
                    }
                    else
                    {
                        CfgCareerTalentSkillEffect effect = GameManager.Instance._careerGame._talentSkillEffectManager.GetSkillEffect(skillEffect);
                        if (effect != null)
                            GameManager.Instance._careerGame._player.AddTalent(skillEffect);
                        else
                            return "<color=red>Cannot find SkillEffectID " + args[0] + "</color>";
                    }
                }
                catch
                {
                    return "<color=red>Invalid SkillEffectID 类型(INT Required) : " + args[0] + "</color>";
                }
            }

            return "AddSkillEffect done!";
        }

        #endregion

        /// <summary>
        /// Spawn a new game object from the given name and primitve type in front of the main camera. See PrimitiveType.
        /// </summary>
        private static string RetireTeamMemer(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            int teammemberid = 0;
            EMTeamMember teamMember;
            if (args.Length < 1)
            {
                return HelpCommand.Execute("Retire");
            }
            else
            {
                try
                {
                    teammemberid = int.Parse(args[0]);
                }
                catch
                {
                    return "<color=red>Invalid teammemberid 类型 int: " + args[0] + "</color>";
                }

                teamMember = GameManager.Instance._game.GetTeamMember(teammemberid);
                teamMember.Retire();
                return "Retire a TeamMemer " + teammemberid + " named " + teamMember._data.name + ".";
            }
        }

        private static string NewTeamMemer(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            int teammemberid = 0;
            EMTeamMember teamMember;
            if (args.Length < 1)
            {
                return HelpCommand.Execute("NewMember");
            }
            else
            {
                try
                {
                    teammemberid = int.Parse(args[0]);
                }
                catch
                {
                    return "<color=red>Invalid teammemberid 类型 int: " + args[0] + "</color>";
                }

                teamMember = GameManager.Instance._game.GetTeamMember(teammemberid);
                GameManager.Instance._game._emailManager.SendMemberJoined(teamMember);
                return "a TeamMemer Joined" + teammemberid + " named " + teamMember._data.name + ".";
            }
        }

        private static string InjuryTeamMemer(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            int teammemberid = 0;
            EMTeamMember teamMember;
            if (args.Length < 1)
            {
                return HelpCommand.Execute("Injury");
            }
            else
            {
                try
                {
                    teammemberid = int.Parse(args[0]);
                }
                catch
                {
                    return "<color=red>Invalid teammemberid 类型 int: " + args[0] + "</color>";
                }

                teamMember = GameManager.Instance._game.GetTeamMember(teammemberid);
                teamMember.mentalInjuredId = 1;
                teamMember.MentalFitness = 50;
                teamMember.Continue();
                return "a TeamMemer Injuried" + teammemberid + " named " + teamMember._data.name + ".";
            }
        }

        private static string AddCredit(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            int amount = 0;
            if (args.Length < 1)
            {
                return HelpCommand.Execute("AddCredit");
            }
            else
            {
                try
                {
                    amount = int.Parse(args[0]);
                }
                catch
                {
                    return "<color=red>Invalid amount 类型 int: " + args[0] + "</color>";
                }

                if (null != GameManager.Instance._game)
                    GameManager.Instance._game._finance.Credit += amount;
                return "Add Credit : " + amount + ".";
            }
        }

        private static string AddCupPoints(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            int amount = 0;
            if (args.Length < 1)
            {
                return HelpCommand.Execute("AddCupPints");
            }
            else
            {
                try
                {
                    amount = int.Parse(args[0]);
                }
                catch
                {
                    return "<color=red>Invalid amount 类型 int: " + args[0] + "</color>";
                }

                if (null != GameManager.Instance._game)
                    GameManager.Instance._game._finance.CupPoints += amount;
                return "Add CupPints : " + amount + ".";
            }
        }

        private static string AddFinance(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            long amount = 0;
            if (args.Length < 1)
            {
                return HelpCommand.Execute("AddFinance");
            }
            else
            {
                try
                {
                    amount = long.Parse(args[0]);
                }
                catch
                {
                    return "<color=red>Invalid amount 类型 long: " + args[0] + "</color>";
                }

                if (null != GameManager.Instance._game)
                    GameManager.Instance._game._finance.Income(GameManager.Instance._game.CurrentDate, "Console", amount, TransactionItem.IncomeType.OtherIn);
                return "Add Finance : " + amount + ".";
            }
        }

        private static string SetFinance(params string[] args)
        {
            long amount = 0;
            if (args.Length < 1)
            {
                return HelpCommand.Execute("SetFinance");
            }
            else
            {
                try
                {
                    amount = long.Parse(args[0]);
                }
                catch
                {
                    return "Invalid amount 类型 long: " + args[0];
                }

                if (null != GameManager.Instance._game)
                {
                    GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, "Console", amount - GameManager.Instance._game._finance._circulatingFund, TransactionItem.ExpensesType.PlayerWages);
                }
                return "Set Finance : " + amount + ".";
            }
        }

        private static string GetMemberDecay(params string[] args)
        {
            if(null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            string result = "";

            int amount = 10, leagueId = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().competitionId;

            if (args.Length >= 1)
            {
                if(!int.TryParse(args[0], out amount))
                {
                    return "<color=red>Invalid amount 类型 int: " + args[0] + "</color>";
                }
            }
            if (args.Length >= 2)
            {
                if(!int.TryParse(args[1], out leagueId))
                {
                    return "<color=red>Invalid leagueId 类型 int: " + args[1] + "</color>";
                }
            }

            List<int> teams = GameManager.Instance._game.GetCompetition(leagueId).GetCurrentSeason()._teams;
            List<EMTeamMember> memberDecay = new List<EMTeamMember>();

            for (int i = 0; i < teams.Count; i++)
            {
                List<EMTeamMember> members = GameManager.Instance._game.GetTeam(teams[i]).GetAllTeamMember();
                foreach (var item in members)
                {
                    float change = item.OverallAbility - item.OverallAbilityBase;
                    if (change < 0)
                    {
                        memberDecay.Add(item);
                    }
                }
            }

            memberDecay.Sort((left, right) => (left.OverallAbility - left.OverallAbilityBase).CompareTo(right.OverallAbility- right.OverallAbilityBase));

            if (amount > memberDecay.Count) amount = memberDecay.Count;

            for (int i = 0; i < amount; i++)
            {
                result += "id:" + memberDecay[i]._data.id + " name:" + memberDecay[i]._data.name + " team:" + GameManager.Instance._game.GetTeam(memberDecay[i]._data.teamId).GetClub()._data.name + 
                   "(" + memberDecay[i]._data.teamId + ") decayValue:" + (memberDecay[i].OverallAbility - memberDecay[i].OverallAbilityBase) + "\n";
            }

            return result + "Get Member Decay List Success.";
        }

        private static string GetMemberTrainAdd(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            string result = "";

            int amount = 10, leagueId = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().competitionId;

            if (args.Length >= 1)
            {
                if(!int.TryParse(args[0], out amount))
                {
                    return "<color=red>Invalid amount 类型 int: " + args[0] + "</color>";
                }
            }
            if (args.Length >= 2)
            {
                if(!int.TryParse(args[1], out leagueId))
                {
                    return "<color=red>Invalid leagueId 类型 int: " + args[1] + "</color>";
                }
            }

            List<int> teams = GameManager.Instance._game.GetCompetition(leagueId).GetCurrentSeason()._teams;
            List<EMTeamMember> memberDecay = new List<EMTeamMember>();

            for (int i = 0; i < teams.Count; i++)
            {
                List<EMTeamMember> members = GameManager.Instance._game.GetTeam(teams[i]).GetAllTeamMember();
                foreach (var item in members)
                {
                    float change = item.OverallAbility- item.OverallAbilityBase;
                    if (change > 0)
                    {
                        memberDecay.Add(item);
                    }
                }
            }

            memberDecay.Sort((left, right) => (right.OverallAbility - right.OverallAbilityBase).CompareTo(left.OverallAbility - left.OverallAbilityBase));

            if (amount > memberDecay.Count) amount = memberDecay.Count;

            for (int i = 0; i < amount; i++)
            {
                result += "id:" + memberDecay[i]._data.id + " name:" + memberDecay[i]._data.name + " age:" + memberDecay[i].Age + " team:" + GameManager.Instance._game.GetTeam(memberDecay[i]._data.teamId).GetClub()._data.name +
                   "(" + memberDecay[i]._data.teamId + ") addValue:" + (memberDecay[i].OverallAbility - memberDecay[i].OverallAbilityBase) + "\n";
            }

            return result + "Get Member TrainAdd List Success.";
        }

        private static string AddClubExperience(params string[] args)
        {
            if(null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            if (args.Length < 1)
            {
                return HelpCommand.Execute("AddClubExperience");
            }

            int amount = 0;
            if(int.TryParse(args[0], out amount))
            {
                if (amount < 0) amount = 0;
                GameManager.Instance._game.GetPlayerClub()._data.LevelValue += amount;
                return "Add Club Experience " + amount;
            }
            else
            {
                return "<color=red>Param Error! Requirs Number Value!</color>";
            }
        }

        private static string SetPublicity(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            if (args.Length < 2)
            {
                int[] target = GameManager.Instance._game._mediaPublicityManager._mediaImpression;
                string result = "获取受众好感度\n";
                result += "赞助商:" + target[0] + "\n";
                result += "选手:" + target[1] + "\n";
                result += "俱乐部:" + target[2] + "\n";
                result += "观众:" + target[3] + "\n";
                return result;
            }

            int type = 0, amount = 0;
            if (int.TryParse(args[0], out type) && int.TryParse(args[1], out amount))
            {
                int[] target = GameManager.Instance._game._mediaPublicityManager._mediaImpression;
                EMMediaPublicityManager.MediaPublicityData data = new EMMediaPublicityManager.MediaPublicityData();
                data._promotionEndTime = GameManager.Instance._game.CurrentDate;
                data._promotionStartTime = data._promotionEndTime;
                data.mediaId = 1;
                data.contentId = 1;
                data._originalImpress = new int[4] { target[0], target[1], target[2], target[3]};
                GameManager.Instance._game._mediaPublicityManager._mediaImpression[type] = amount;
                target = GameManager.Instance._game._mediaPublicityManager._mediaImpression;
                data._addImpression = new int[4] { target[0] - data._originalImpress[0], target[1] - data._originalImpress[1], target[2] - data._originalImpress[2], target[3] - data._originalImpress[3]};
                //GameManager.Instance._game._mediaPublicityManager.SendPublicityEnd(data);
                return "Set " + GameManager.Instance._game._mediaPublicityManager.Media[type].ToString() + " Publicity to " + amount;
            }
            else
            {
                return "<color=red>Param Error! Requirs Number Value!</color>";
            }
        }

        private static string SetMemberInjury(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            int id = 0, state = UnityEngine.Random.Range(1, 3);
            if (args.Length < 1)
            {
                EMTeam team = GameManager.Instance._game.GetPlayerTeam();
                id = team._data.members[UnityEngine.Random.Range(0, team._data.members.Count)];
            }
            else
            {
                if (int.TryParse(args[0], out id))
                {
                }
                else
                {
                    return "<color=red>Param Error! Requirs Number Value!</color>";
                }
            }

            if(args.Length == 2)
            {
                if (int.TryParse(args[1], out state))
                {
                }
                else
                {
                    return "<color=red>Param Error! Requirs Number Value!</color>";
                }
            }

            EMTeamMember member = GameManager.Instance._game.GetTeamMember(id);
            string result = "";

            if(member.mentalInjuredId != 0 || member.bodyInjuredId != 0)
            {
                return member._data.nickName + " already got a injury.";
            }

            string s = Language.Instance.GetText("sent.getinjured{0:S}{1:S}");
            string t = "sent.getinjuredtitle";
            if(state == 0)
            {
                member.BodyFitness = 100;
                member.MentalFitness = 100;
                member.mentalInjuredId = 0;
                member.bodyInjuredId = 0;
                result = member._data.nickName + " is healthy now.";
            }
            else if(state == 1)
            {
                member.MentalFitness = 0;
                member.mentalInjuredId = LuaManager.Instance.GetRandomMentalInjure().id;
                s = string.Format(s, member._data.nickName, Language.Instance.GetText(LuaManager.Instance.GetMentalInjure(member.mentalInjuredId).name));
                result = member._data.nickName + " gets a " + Language.Instance.GetText(LuaManager.Instance.GetMentalInjure(member.mentalInjuredId).name);
                GameManager.Instance._game._emailManager.SendPlayerInjuryMental(member);
            }
            else
            {
                member.BodyFitness = 0;
                member.bodyInjuredId = LuaManager.Instance.GetRandomPhysicalInjure().id;
                s = string.Format(s, member._data.nickName, Language.Instance.GetText(LuaManager.Instance.GetPhysicalInjure(member.bodyInjuredId).name));
                result = member._data.nickName + " gets a " + Language.Instance.GetText(LuaManager.Instance.GetPhysicalInjure(member.bodyInjuredId).name);
                GameManager.Instance._game._emailManager.SendPlayerInjuryBody(member);
            }

            UIManager.Instance.RefreshActiveUI();
            return result;
        }

        private static string SetAchivementStat(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            if (args.Length < 2)
            {
                return "<color=red>Error At least 2 arguments required!</color>";
            }

            string achive = args[0];
            int param = 0;
            if(!int.TryParse(args[1], out param))
            {
                return "<color=red>Param2 Error! Requirs Int Value!</color>";
            }

            GameManager.Instance._game._achivementManager.SetStat(achive, param);
            GameManager.Instance._achivementManager_Wegame.SetAchievement(achive, (uint)param);
            GameManager.Instance._achivementManager_Wegame.SaveAchivement();
            return "Done!";
        }

        private static string SetAchivementUnlock(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            if (args.Length < 1)
            {
                return "<color=red>Error At least 1 argument required!</color>";
            }

            string achive = args[0];

            GameManager.Instance._game._achivementManager.UnlockAchievement(achive);
            GameManager.Instance._achivementManager_Wegame.MakeAchievement(achive);
            GameManager.Instance._achivementManager_Wegame.SaveAchivement();
            return "Done!";
        }


        private static string TriggleMemberEvent(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            if (args.Length < 1)
            {
                return "<color=red>Error At least 1 argument required!</color>";
            }


            int index = int.Parse(args[0]);
            EMEventID eventID = EMEventID.NONE;
            if (args.Length > 1)
            {
                eventID = (EMEventID)Enum.Parse(typeof(EMEventID), args[1]); ;
            }
 
            EMTeam team = GameManager.Instance._game.GetPlayerTeam();
            if (index < team._data.members.Count)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[index]);
                if(eventID ==  EMEventID.NONE)
                    member._teamMemberEventManager.TriggleAllMemberEvent(member);
                else
                    member._teamMemberEventManager.TriggleMemberEvent(member, eventID);
            }
            else
            {
                return "<color=red>Error Not Fount Member!</color>";
            }

            return "TriggleMemberEvent " + eventID.ToString() +" Done";
 
        }

        private static string GetDiscontent(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            if (args.Length < 1)
            {
                return "<color=red>Error At least 1 argument required!</color>";
            }

            int index = int.Parse(args[0]);
            EventEmotionType type = EventEmotionType.MatchAmount;

            if (args.Length > 1)
            {
                type = (EventEmotionType)Enum.Parse(typeof(EventEmotionType), args[1]);
            }

            EMTeam team = GameManager.Instance._game.GetPlayerTeam();
            if (index < team._data.members.Count)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[index]);
                member.GetDiscontent(type, 0);
            }
            else
            {
                return "<color=red>Error Not Fount Member!</color>";
            }

            return "Done!";
        }

        private static string RemoveDiscontent(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            if (args.Length < 1)
            {
                return "<color=red>Error At least 1 argument required!</color>";
            }

            int index = int.Parse(args[0]);

            EMTeam team = GameManager.Instance._game.GetPlayerTeam();
            if (index < team._data.members.Count)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[index]);
                if(member._eventEmotion.Count > 0)
                    member.RemoveDiscontent(member._eventEmotion[0]);
            }
            else
            {
                return "<color=red>Error Not Fount Member!</color>";
            }

            return "Done!";
        }

        private static string ChangeToWaitAndSee(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            if (args.Length < 1)
            {
                return "<color=red>Error At least 1 argument required!</color>";
            }

            int index = int.Parse(args[0]);

            EMTeam team = GameManager.Instance._game.GetPlayerTeam();
            if (index < team._data.members.Count)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[index]);
                if (member._eventEmotion.Count > 0)
                    member.ChangeDiscontentToWaitAndSee(member._eventEmotion[0]);
            }
            else
            {
                return "<color=red>Error Not Fount Member!</color>";
            }

            return "Done!";
        }

        private static string ChangeMemberEndurance(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            if (args.Length < 1)
            {
                return "<color=red>Error At least 1 argument required!</color>";
            }

            int index = int.Parse(args[0]);

            if (args.Length < 2)
            {
                return "<color=red>Error At least 2 argument required!</color>";
            }

            int value = int.Parse(args[1]);

            EMTeam team = GameManager.Instance._game.GetPlayerTeam();
            if (index < team._data.members.Count)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[index]);
                member.AddEndurance(value);
            }
            else
            {
                return "<color=red>Error Not Fount Member!</color>";
            }

            return "Done!";
        }

        private static string ChangeMemberPotential(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            if (args.Length < 1)
            {
                return "<color=red>Error At least 1 argument required!</color>";
            }

            int index = int.Parse(args[0]);

            EMTeam team = GameManager.Instance._game.GetPlayerTeam();
            EMTeamMember member = null;
            if (index < team._data.members.Count)
            {
                member = GameManager.Instance._game.GetTeamMember(team._data.members[index]);              
            }

            if (null == member)
                return "<color=red>Error Not Fount Member!</color>";

            int potential = (int)member.OverallAbility;

            if (args.Length >= 2)
            {
                potential = int.Parse(args[1]) * member._data.abilityNew.Length;
            }

            member._data.potential = potential;

            return "Done!";
        }

        private static string ChangeMemberAbility(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            if (args.Length < 3)
            {
                return "<color=red>Error At least 3 argument required!</color>";
            }

            int index = int.Parse(args[0]);
            int ability = int.Parse(args[1]);
            int value = int.Parse(args[2]);

            EMTeam team = GameManager.Instance._game.GetPlayerTeam();
            EMTeamMember member = null;
            if (index < team._data.members.Count)
            {
                member = GameManager.Instance._game.GetTeamMember(team._data.members[index]);
            }

            if (null == member)
                return "<color=red>Error Not Fount Member!</color>";

            if (ability < 12)
                member._data.abilityNew[ability] = value;

            return "Done!";
        }

        private static string AddMemberUnderstanding(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            if (args.Length < 2)
            {
                return "<color=red>Error At least 3 argument required!</color>";
            }

            int index = int.Parse(args[0]);
            int num = int.Parse(args[1]);
            int level = 0;
            string param = null;

            if (args.Length > 3)
                level = int.Parse(args[3]);

            if (args.Length > 4)
                param = args[4];

            EMTeam team = GameManager.Instance._game.GetPlayerTeam();
            EMTeamMember member = null;
            if (index < team._data.members.Count)
            {
                member = GameManager.Instance._game.GetTeamMember(team._data.members[index]);
            }

            if (null == member)
                return "<color=red>Error Not Fount Member!</color>";

            if(args.Length > 2)
            {
                object obj = Enum.Parse(typeof(EMMobaUnderstandType), args[2].ToString());
                if(obj is EMMobaUnderstandType)
                {
                    EMMobaUnderstandType type = (EMMobaUnderstandType)obj;
                    if((int)type > 100)
                    {
                        if(type == EMMobaUnderstandType.HeroSpecified)
                        {
                            if(null == param || !LuaManager.Instance._champions.ContainsKey(int.Parse(param)))
                                param = LuaManager.Instance._champions[Utility.Random(GameManager.Instance._random, 0, LuaManager.Instance._champions.Count)].id.ToString();
                        }
                        else
                        {
                            if (null == param || !(Enum.Parse(typeof(EMCharacter), param) is EMCharacter))
                            {
                                string[] characterNames = Enum.GetNames(typeof(EMCharacter));
                                param = characterNames[Utility.Random(GameManager.Instance._random, 0, characterNames.Length)];
                            }
                        }
                    }
                    for (int i = 0; i < num; i++)
                    {
                        if(level > 0)
                        {
                            member.AddSkillUnderstanding(type, level, param);
                        }
                        else
                        {
                            int lv = Utility.Random(GameManager.Instance._random, 1, type == EMMobaUnderstandType.HeroSpecified ? 6 : 4);
                            member.AddSkillUnderstanding(type, lv);
                        }
                    }
                }
                else
                {
                    return "<color=red>Fail to change " + args[2].ToString() + " to EMMobaUnderstandType !</color>";
                }
            }
            else
            {
                string[] typeNames = Enum.GetNames(typeof(EMMobaUnderstandType));
                for (int i = 0; i < num; i++)
                {
                    EMMobaUnderstandType type = (EMMobaUnderstandType)Enum.Parse(typeof(EMMobaUnderstandType), typeNames[Utility.Random(GameManager.Instance._random, 1, typeNames.Length)]);
                    if ((int)type > 100)
                    {
                        if (type == EMMobaUnderstandType.HeroSpecified)
                        {
                            param = LuaManager.Instance._champions[Utility.Random(GameManager.Instance._random, 1, LuaManager.Instance._champions.Count + 1)].id.ToString();
                        }
                        else
                        {
                            string[] characterNames = Enum.GetNames(typeof(EMCharacter));
                            param = characterNames[Utility.Random(GameManager.Instance._random, 1, characterNames.Length)];
                        }
                    }
                    int lv = Utility.Random(GameManager.Instance._random, 1, type == EMMobaUnderstandType.HeroSpecified ? 6 : 4);
                    member.AddSkillUnderstanding(type, lv, param);
                }
            }

            return "Done!";
        }

        private static string SetMemberUnderstandingPotential(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            if (args.Length < 2)
            {
                return "<color=red>Error At least 2 argument required!</color>";
            }

            int index = int.Parse(args[0]);
            int value = int.Parse(args[1]);

            EMTeam team = GameManager.Instance._game.GetPlayerTeam();
            EMTeamMember member = null;
            if (index < team._data.members.Count)
            {
                member = GameManager.Instance._game.GetTeamMember(team._data.members[index]);
            }

            if (null == member)
                return "<color=red>Error Not Fount Member!</color>";

            member._data.skillLimit = value;

            return "Done!";
        }

        private static string SetMemberCharacteristic(params string[] args)
        {
            if (null == GameManager.Instance._game)
            {
                return "<color=red>Error Not Fount Game!</color>";
            }

            if (args.Length < 3)
            {
                return "<color=red>Error At least 3 argument required!</color>";
            }

            int index = int.Parse(args[0]);
            int characterIndex = int.Parse(args[1]);
            int characterId = int.Parse(args[2]);

            EMTeam team = GameManager.Instance._game.GetPlayerTeam();
            EMTeamMember member = null;
            if (index < team._data.members.Count)
            {
                member = GameManager.Instance._game.GetTeamMember(team._data.members[index]);
            }

            if (null == member)
                return "<color=red>Error Not Fount Member!</color>";

            if (null == LuaManager.Instance.GetTeamMemberCharacteristic(characterId))
                return "<color=red>Cann't Find id " + characterId + " characteristic!</color>";

            if (characterIndex < member._data.characteristic.Length)
            {
                member._data.characteristic[characterIndex] = characterId;
            }
            else
            {
                Array.Resize(ref member._data.characteristic, member._data.characteristic.Length + 1);
                member._data.characteristic[member._data.characteristic.Length - 1] = characterId;
            }

            UIManager.Instance.RefreshActiveUI();

            return "Done!";
        }
    }
}