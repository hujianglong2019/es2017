using UnityEngine;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using XL.Game.Language;

/// <summary>
/// 右上角对话事件
/// </summary>
[Serializable]
public class EMDialogEvent
{
    public EMDialogDataType type;
    public int seed;
    public int senderID;
    public int emotionEventID;
    public string title;
    public string description;

    public void EndDialog(EMDialogData dialogData)
    {
        switch (type)
        {
            case EMDialogDataType.PotentialCome:
                EndDialogPotentialCome(dialogData);
                break;
            case EMDialogDataType.PotentialComeEnd:
                EndDialogPotentialComeEnd(dialogData);
                break;
            case EMDialogDataType.LowSalary:
                EndDialogLowSalary(dialogData);
                break;
            case EMDialogDataType.LowAppearance:
                EndDialogLowAppearance(dialogData);
                break;
            case EMDialogDataType.SellPlayer:
                EndDialogSellPlayer(dialogData);
                break;
        }
    }

    void EndDialogPotentialCome(EMDialogData dialogData)
    {
        List<int> select = new List<int>();

        EMDialogSent sent = dialogData.GetStartSent();
        if (sent.option.Count>0)
            select.Add(sent.selectOption);

        while (sent.nextSent != null && sent.nextSent.Count > 0)
        {
            sent = dialogData.allSents[sent.nextSent[sent.selectOption]];
            if (sent.option.Count > 0)
                select.Add(sent.selectOption);
        }

        EMTeamMember member = GameManager.Instance._game.GetTeamMember(this.senderID);
        if (select[0] == 0)
        {
            //member.StartPlayerPotentialUpgrade();
            member.StartUpgrade();
        }
        else if (select[0] == 1)
        {
            member.AddPlayerPotentialUpgradeFixed();
            member.FailToUpgrade(false);
        }
        else if(select[0] == 2)
        {
            member.FailToUpgrade(false);
        }
    }

    void EndDialogPotentialComeEnd(EMDialogData dialogData)
    {
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(this.senderID);
        //member.FinishPlayerPotentialUpgrade();
        member.SucceedToUpgrade();
    }

    void EndDialogLowSalary(EMDialogData dialogData)
    {
        List<EMDialogSent> select = new List<EMDialogSent>();

        EMDialogSent sent = dialogData.GetStartSent();
        if (sent.option.Count > 0)
            select.Add(sent);

        while (sent.nextSent != null && sent.nextSent.Count > 0)
        {
            sent = dialogData.allSents[sent.nextSent[sent.selectOption]];
            if (sent.option.Count > 0)
                select.Add(sent);
        }

        
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(this.senderID);

        EMTeamMember.EventEmotion eventEmotion =  member.GetEventEmotion(emotionEventID);
        if (select[0].selectOption == 0)
        {
            //调整合同工资
            member.CurrentContract.salary = (long)eventEmotion.param;
            //消除不满
            member.RemoveDiscontent(eventEmotion);
            //获得一个兴奋
            member.EmotionChange(EmotionType.Salary, EmotionState.Excited, 30, "STRINGS.CONFIG.EMOTION.EXCITED_SALARY");
        }
        else if (select[0].selectOption == 1)
        {
            eventEmotion.waitEventHint = select[0].GetMsg();
            if (!eventEmotion.waitAndSee)
            {
                member.ChangeDiscontentToWaitAndSee(eventEmotion);
            }
        }
    }

    void EndDialogLowAppearance(EMDialogData dialogData)
    {
        List<EMDialogSent> select = new List<EMDialogSent>();

        EMDialogSent sent = dialogData.GetStartSent();
        if (sent.option.Count > 0)
            select.Add(sent);

        while (sent.nextSent != null && sent.nextSent.Count > 0)
        {
            sent = dialogData.allSents[sent.nextSent[sent.selectOption]];
            if (sent.option.Count > 0)
                select.Add(sent);
        }

        EMTeamMember member = GameManager.Instance._game.GetTeamMember(this.senderID);

        EMTeamMember.EventEmotion eventEmotion = member.GetEventEmotion(emotionEventID);
        if (null != eventEmotion)
        {
            if (select[0].selectOption == 0)
            {
                eventEmotion.waitAndSeeEvent = EventEmotionHandleType.GetExpectAppearanceRate;
                eventEmotion.waitEventHint = select[0].GetMsg();
                if (!eventEmotion.waitAndSee)
                    member.ChangeDiscontentToWaitAndSee(eventEmotion);
            }
        }
    }

    void EndDialogSellPlayer(EMDialogData dialogData)
    {
        List<EMDialogSent> select = new List<EMDialogSent>();

        EMDialogSent sent = dialogData.GetStartSent();
        if (sent.option.Count > 0)
            select.Add(sent);

        while (sent.nextSent != null && sent.nextSent.Count > 0)
        {
            sent = dialogData.allSents[sent.nextSent[sent.selectOption]];
            if (sent.option.Count > 0)
                select.Add(sent);
        }

        EMTeamMember member = GameManager.Instance._game.GetTeamMember(this.senderID);

        EMTeamMember.EventEmotion eventEmotion = member.GetEventEmotion(emotionEventID);
        if (select[0].selectOption == 0)
        {
            eventEmotion.waitAndSeeEvent = EventEmotionHandleType.GetTeamMemberClaim;
            eventEmotion.waitAndSeeEventParam = new List<string>();
            if(dialogData.param.Count > 0 && eventEmotion.waitAndSeeEventParam.Count == 0)
                eventEmotion.waitAndSeeEventParam.Add(dialogData.param[0]);
            eventEmotion.waitEventHint = select[0].GetMsg();
            if (!eventEmotion.waitAndSee)
                member.ChangeDiscontentToWaitAndSee(eventEmotion);
        }
        else if (select[0].selectOption == 1)
        {
            eventEmotion.waitAndSeeEvent = EventEmotionHandleType.GetCupChampion;
            eventEmotion.waitAndSeeEventParam = new List<string>();
            if (dialogData.param.Count > 1 && eventEmotion.waitAndSeeEventParam.Count == 0)
                eventEmotion.waitAndSeeEventParam.Add(dialogData.param[1]);
            eventEmotion.waitEventHint = select[0].GetMsg();
            if (!eventEmotion.waitAndSee)
                member.ChangeDiscontentToWaitAndSee(eventEmotion);
        }
    }
}

[Serializable]
public class EMDialogEventManager
{
    [NonSerialized]
    public static Action OnDialogEventChange;

    public List<EMDialogEvent> _dialogEvents= new List<EMDialogEvent>();

    public void SendPotentialCome(EMTeamMember member, LuaManager.CfgTeamMemberClaim UpgradeClaim)
    {
        EMDialogEvent dialogEvent = new EMDialogEvent();
        dialogEvent.senderID = member._data.id;
        dialogEvent.type = EMDialogDataType.PotentialCome;
        dialogEvent.title ="dialog.potentialcometitle";
        //dialogEvent.description = UpgradeClaim.desc;

        Add(dialogEvent);
    }

    public void SendPotentialComeEnd(EMTeamMember member, LuaManager.CfgTeamMemberClaim UpgradeClaim)
    {
        EMDialogEvent dialogEvent = new EMDialogEvent();
        dialogEvent.senderID = member._data.id;
        dialogEvent.type = EMDialogDataType.PotentialComeEnd;
        dialogEvent.title ="dialog.potentialendtitle";
        dialogEvent.description = UpgradeClaim.GetDesc(member._data.game, member._data.nation);

        Add(dialogEvent);
    }

    public void SendEventEmotion(int memberId, EMTeamMember.EventEmotion emotion)
    {
        EMDialogEvent dialogEvent = new EMDialogEvent();
        dialogEvent.senderID = memberId;
        dialogEvent.type = emotion.dialogType;
        dialogEvent.emotionEventID = emotion.id;
        dialogEvent.title = "dialog.discontenttitle";
        dialogEvent.description ="emotion."+emotion.type.ToString().ToLower();

        Add(dialogEvent);
    }

    public void SendPotentialBreakFail(int memberID, int claimID)
    {
        EMDialogEvent dialogEvent = new EMDialogEvent();
        dialogEvent.senderID = memberID;
        dialogEvent.type = EMDialogDataType.PotentialBreakFail;
        dialogEvent.emotionEventID = claimID;
        dialogEvent.title = "dialog.potentialbreakfailtitle";
        dialogEvent.description = "";

        Add(dialogEvent);
    }

    public void SendEliminateDiscontent(int memberId, int emotionType)
    {
        EMDialogEvent dialogEvent = new EMDialogEvent();
        dialogEvent.senderID = memberId;
        dialogEvent.type = EMDialogDataType.EliminateDiscontent;
        dialogEvent.emotionEventID = emotionType;
        dialogEvent.title = "dialog.eliminatediscontenttitle";
        dialogEvent.description = "";

        Add(dialogEvent);
    }

    public void SendWaitAndSeeToAngry(int memberId, int emotionType)
    {
        EMDialogEvent dialogEvent = new EMDialogEvent();
        dialogEvent.senderID = memberId;
        dialogEvent.type = EMDialogDataType.WaitAndSeeToAngry;
        dialogEvent.emotionEventID = emotionType;
        dialogEvent.title = "dialog.waitandseetoangrytitle";
        dialogEvent.description = "";

        Add(dialogEvent);
    }

    public void SendDiscontentToAngry(int memberId, int emotionType)
    {
        EMDialogEvent dialogEvent = new EMDialogEvent();
        dialogEvent.senderID = memberId;
        dialogEvent.type = EMDialogDataType.DiscontentToAngry;
        dialogEvent.emotionEventID = emotionType;
        dialogEvent.title = "dialog.discontenttoangrytitle";
        dialogEvent.description = "";

        Add(dialogEvent);
    }

    void Add(EMDialogEvent eventData)
    {
        _dialogEvents.Insert(0, eventData);
        if (OnDialogEventChange != null)
            OnDialogEventChange();
    }

    public void RemoveDialogEvent(EMDialogEvent eventData)
    {
        if (_dialogEvents.Contains(eventData))
            _dialogEvents.Remove(eventData);
    }

    public void RemoveForEmotion(EMTeamMember member, int emotionID)
    {
        for (int i = 0; i < _dialogEvents.Count; i++)
        {
            if(_dialogEvents[i].senderID == member._data.id && _dialogEvents[i].emotionEventID == emotionID)
            {
                _dialogEvents.RemoveAt(i);
                break;
            }
        }
    }
}


public enum EMDialogDataType
{
    PotentialCome,//遇到潜力瓶颈
    PotentialComeEnd,//达成潜力突破
    LowSalary,
    LowAppearance,
    SellPlayer,
    PotentialBreakFail,//突破失败
    EliminateDiscontent,//消除不满
    WaitAndSeeToAngry,//观望转化为愤怒
    DiscontentToAngry,//不满转化为愤怒
}

/// <summary>
/// 对话内容
/// </summary>
[Serializable]
public class EMDialogData
{
    public EMDialogDataType type;
    [NonSerialized]
    public int personId = 0;
    [NonSerialized]
    private int selectMsg = 0;
    public List<int> startSentsId;
    public Dictionary<int, EMDialogSent> allSents;

    public List<string> param;

    [NonSerialized]
    public List<string> stringParam;

    public void Init(int dataParam)
    {
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(personId);

        param = new List<string>();
        stringParam = new List<string>();

        try
        {
            switch (type)
            {
                case EMDialogDataType.PotentialCome:
                    stringParam.Add(((float)member.GetFixedPotentialAdd() / member._data.abilityNew.Length / 100 * 5).ToString("0.0"));
                    if (member.GetUpgradeClaim() != null)
                        stringParam.Add(member.GetUpgradeClaim().GetDesc(member._data.game, member._data.nation));
                    break;

                case EMDialogDataType.PotentialComeEnd:
                    stringParam.Add(((float)member.GetUpgradePotentialAdd() / member._data.abilityNew.Length / 100 * 5).ToString("0.0"));
                    if (member.GetUpgradeClaim() != null)
                        stringParam.Add((member.GetUpgradeClaim().GetDesc(member._data.game, member._data.nation)));
                    break;

                case EMDialogDataType.LowSalary:
                    stringParam.Add(Utility.GetMoneyWithSymbolNoFormat(member.CurrentContract.salary));
                    stringParam.Add(Utility.GetMoneyWithSymbolNoFormat(member.EmotionSalary));
                    break;

                case EMDialogDataType.SellPlayer:
                    LuaManager.CfgTeamMemberClaim request = LuaManager.Instance.GetTeamMemberClaim((int)member.GetEventEmotion(dataParam).param);

                    if (null != request && request.IDType == EMTeamMemberClaimID.MemberAbility)
                    {
                        int playerCount, positionIndex = 0;
                        float overall = 0;

                        if (!int.TryParse(request.param[0], out playerCount) || !int.TryParse(request.param[2], out positionIndex)
                        || !float.TryParse(request.param[1], out overall))
                        {
                            Utility.LogError("TeamMemberClaim  param type error ID:" + request.id.ToString());
                        }

                        EMTeam team = GameManager.Instance._game.GetPlayerTeam();

                        string position = "";
                        if (team._data.game == EMGameType.MOBA)
                        {
                            EMGamePositionMoba mp = (EMGamePositionMoba)(positionIndex);
                            position = mp.ToString();
                        }
                        else if (team._data.game == EMGameType.FPS)
                        {
                            EMGamePositionFPS mp = (EMGamePositionFPS)(positionIndex);
                            position = mp.ToString();
                        }

                        for (int i = team.teammemberHistory.Count - 1; i >= 0; i--)
                        {
                            EMTeamMember m = GameManager.Instance._game.GetTeamMember(team.teammemberHistory[i].id);
                            if (m._data.position[0].Equals(position) && m.Overall >= overall)
                            {
                                stringParam.Add(m._data.nickName);
                                break;
                            }
                        }

                        if (stringParam.Count == 0)
                            stringParam.Add("");

                        stringParam.Add(request.GetDesc());

                        int level = 1;
                        if (member.OverallAbility / member._data.abilityNew.Length < 40)
                        {
                            stringParam.Add(Language.Instance.GetText("STRINGS.UI.CHAMPION." + EMCupType.MINI.ToString().ToUpper()));
                        }
                        else if (member.OverallAbility / member._data.abilityNew.Length < 60)
                        {
                            stringParam.Add(Language.Instance.GetText("STRINGS.UI.CHAMPION." + EMCupType.AREA.ToString().ToUpper()));
                            level = 2;
                        }
                        else if (member.OverallAbility / member._data.abilityNew.Length < 80)
                        {
                            stringParam.Add(Language.Instance.GetText("STRINGS.UI.CHAMPION." + EMCupType.IC.ToString().ToUpper()));
                            level = 3;
                        }
                        else
                        {
                            stringParam.Add(Language.Instance.GetText("STRINGS.UI.CHAMPION." + EMCupType.WORLD.ToString().ToUpper()));
                            level = 4;
                        }

                        param.Add(request.id.ToString());
                        param.Add(level.ToString());
                    }
                    break;
                case EMDialogDataType.EliminateDiscontent:
                    stringParam.Add(Language.Instance.GetText("STRINGS.CONFIG.EMOTION." + ((EventEmotionType)dataParam).ToString().ToUpper()));
                    break;
                case EMDialogDataType.WaitAndSeeToAngry:
                case EMDialogDataType.DiscontentToAngry:
                    stringParam.Add(member._data.nickName);
                    stringParam.Add(Language.Instance.GetText("STRINGS.CONFIG.EMOTION." + ((EventEmotionType)dataParam).ToString().ToUpper()));
                    break;
            }
        }
        catch(Exception ex)
        {
            Utility.LogError("EMDialogData Init Error type =" + type.ToString() + ex.Message);
        }

    }

    public EMDialogSent GetStartSent()
    {
        return allSents[startSentsId[selectMsg]];
    }
}

[Serializable]
public class EMDialogSent
{
    /// <summary>
    /// 句子ID
    /// </summary>
    public int id;

    /// <summary>
    /// 0为玩家，1为其他
    /// </summary>
    public int personId;

    /// <summary>
    /// 最后的提示信息
    /// </summary>
    public bool isHint;

    /// <summary>
    /// 对话内容 多条可以随机选择
    /// </summary>
    public List<string> msg;

    /// <summary>
    /// 对话选择内容
    /// </summary>
    public List<string> option;

    /// <summary>
    /// 下一句,如果有option selectOption 选择
    /// </summary>
    public List<int> nextSent;

    /// <summary>
    /// 选择哪一句
    /// </summary>
    [NonSerialized]
    public int selectOption = 0;

    /// <summary>
    /// 选择哪一句
    /// </summary>
    [NonSerialized]
    public EMDialogData dialog;

    public void Init(EMDialogData d)
    {
        dialog = d;
    }

    public string GetMsg()
    {
        string str = "";
        if (this.option.Count > 0)
            str = Language.Instance.GetText(this.option[selectOption]);
        else if(this.msg!=null && this.msg.Count>0)
        {
            str = Language.Instance.GetText(this.msg[UnityEngine.Random.Range(0,this.msg.Count)]);
        }

        if (dialog.stringParam.Count > 0)
            str = string.Format(str, dialog.stringParam.ToArray());

        return str;
    }
}

[Serializable]
public class EMDialogSystem
{
    public Dictionary<EMDialogDataType, EMDialogData> dialogs = new Dictionary<EMDialogDataType, EMDialogData>();


    public EMDialogData GetDialog(EMDialogDataType dialogType)
    {
        return dialogs[dialogType];
    }


    /// <summary>
    /// 载入对话数据
    /// </summary>
    /// <returns></returns>
    public static EMDialogSystem Load()
    {
        string dataPath = Application.streamingAssetsPath + "/DialogDataFile/";
        string fileName = "file://" + Path.Combine(dataPath, "DialogData").Replace('/'
               , Path.DirectorySeparatorChar);

        WWW www = new WWW(fileName);
        while (!www.isDone)
        {

        }

        MemoryStream fStream = null;
        fStream = new MemoryStream(www.bytes);

        EMDialogSystem data = new EMDialogSystem();
        try
        {
            if (fStream.Length > 0)
            {
                BinaryFormatter binFormat = new BinaryFormatter();//创建二进制序列化器
                data = (EMDialogSystem)binFormat.Deserialize(fStream);//反序列化对象
            }

        }
        catch (SerializationException e)
        {
            Debug.LogError("Failed to deserialize. Reason: " + e.Message);
            throw;
        }
        finally
        {
            fStream.Close();
        }

        return data;
    }


    /// <summary>
    /// 保存对话数据
    /// </summary>
    /// <returns></returns>
    public static void Save(EMDialogSystem dialogData)
    {
        string dataPath = Application.streamingAssetsPath + "/DialogDataFile/";
        string dataPath2 = dataPath.Replace('/'
        , Path.DirectorySeparatorChar);

        if (!Directory.Exists(dataPath2))
        {
            Extension.RecursivelyCreateDirectory(dataPath2);
        }

        //使用二进制序列化对象
        string fileName = Path.Combine(dataPath2, "DialogData").Replace('/'
                , Path.DirectorySeparatorChar);

        Stream fStream = new FileStream(fileName, FileMode.Create, FileAccess.ReadWrite);

        try
        {
            BinaryFormatter binFormat = new BinaryFormatter();//创建二进制序列化器
            binFormat.Serialize(fStream, dialogData);

            ////使用二进制反序列化对象 测试
            fStream.Position = 0;//重置流位置
            EMDialogSystem data = (EMDialogSystem)binFormat.Deserialize(fStream);//反序列化对象
            fStream.Position = 0;//重置流位置
        }
        catch (SerializationException e)
        {
            Console.WriteLine("Failed to serialize. Reason: " + e.Message);
            throw;
        }
        finally
        {
            fStream.Close();
        }
    }
}
