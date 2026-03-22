using System;
using System.Collections.Generic;


 
public partial class EMTeamMember
{

    [NonSerialized]
    public bool _todayMatch = false;
    [NonSerialized]
    public bool _todayTraining = false;

    public float mentalFitness;
    public float bodyFitness;//健康程度 => 对应耐力
    public int mentalInjuredId;//心理伤病ID
    public int bodyInjuredId;//生理伤病ID
    public float lastMental;//最新一�? 心理�?
    public float lastPhysical;//最新一�? 生理�?
    public bool beTreated;
    public float recoverValue = 0; //康复所需达到的状态值

    public float MentalFitness
    {
        get { return mentalFitness; }
        set
        {
            mentalFitness = value;

            if (mentalFitness > 100)
                mentalFitness = 100;

            if (mentalFitness < 0)
                mentalFitness = 0;
        }
    }

    public float BodyFitness
    {
        get { return bodyFitness; }
        set
        {
            bodyFitness = value;

            if (bodyFitness > 100)
                bodyFitness = 100;

            if (bodyFitness < 0)
                bodyFitness = 0;
        }
    }

    public float FinalBodyEndurance
    {
        get
        {
            float v = 1;
            if (Age < 24)
                v = 1f;
            else
                v = 1 - 0.2f * (Age - 23);

            if (v <= 0)
                return 0;

            return _data.bodyEndurance * v;
        }
    }

    public float FinalMentalEndurance
    {
        get
        {
            float v = 1;
            if (Age < 24)
                v = 1f;
            else
                v = 1 - 0.2f * (Age - 23);

            if (v <= 0)
                return 0;

            return _data.mentalEndurance * v;
        }
    }

    //当前状�? physical 状态的影响体现在选手的数值上，心理和生理只生效其中状态值最低的一�?,如果是伤病直接取最低档�?
    public LuaManager.CfgMentalPhysical Fitness
    {
        get
        {
            if (mentalInjuredId != 0)
            {
                return LuaManager.Instance.GetMentalCfg(0);
            }

            if (bodyInjuredId != 0)
            {
                return LuaManager.Instance.GetPhysicalCfg(0);
            }

            if (MentalFitness < BodyFitness)
            {
                return LuaManager.Instance.GetMentalCfg(MentalFitness);
            }
            else
            {
                return LuaManager.Instance.GetPhysicalCfg(BodyFitness);
            }
        }
    }

    public void RecoverFromMentalHurt()
    {
        if (MentalFitness >= recoverValue)
        {
            GameManager.Instance._game._emailManager.SendInjuryRecoverFromMentalHurt(this);
            mentalInjuredId = 0;
            beTreated = false;
            recoverValue = 100;
        }
    }

    public void RecoverFromPhysicalHurt()
    {
        if (BodyFitness >= recoverValue)
        {
            GameManager.Instance._game._emailManager.SendInjuryRecoverFromPhysicalHurt(this);
            bodyInjuredId = 0;
            beTreated = false;
            recoverValue = 100;
        }
    }


    private void ContinueInjury()
    {

        //1.受伤 每天的受伤概率，有训练或者参加了比赛
        if (_todayMatch || _todayTraining)
        {
            if (GameManager.Instance._playerCanHurt && mentalInjuredId == 0 && bodyInjuredId == 0)
            {
                LuaManager.CfgMentalPhysical m = LuaManager.Instance.GetMentalCfg(MentalFitness);
                float hurtFactor = UnityEngine.Random.Range(0f, 1f);
                if (hurtFactor < m.injureFactor)
                {
                    //�?	触发条件：俱乐部里每个选手的生理或心理产生疾病
                    mentalInjuredId = LuaManager.Instance.GetRandomMentalInjure().id;
                    MentalFitness = 0; //受伤后状态值归零
                    recoverValue = (100 - MentalFitness) + MentalFitness;

                    GameManager.Instance._game._emailManager.SendPlayerInjuryMental(this);
                }
            }

            if (GameManager.Instance._playerCanHurt && mentalInjuredId == 0 && bodyInjuredId == 0)
            {
                LuaManager.CfgMentalPhysical p = LuaManager.Instance.GetPhysicalCfg(BodyFitness);
                float hurtFactor = UnityEngine.Random.Range(0f, 1f);
                if (hurtFactor < p.injureFactor )
                {
                    //�?	触发条件：俱乐部里每个选手的生理或心理产生疾病
                    bodyInjuredId = LuaManager.Instance.GetRandomPhysicalInjure().id;
                    BodyFitness = 0; //受伤后状态值归零
                    recoverValue = (100 - BodyFitness)  + BodyFitness;
                    GameManager.Instance._game._emailManager.SendPlayerInjuryBody(this);
                }
            }
        }

        //no match can recover player stat.
        if (!_todayMatch)
        {
            //状态恢�?
            LuaManager.CfgTrainingRecoverData recoverData = LuaManager.Instance.GetTrainingRecoverData(GameManager.Instance._game._trainingManager._recoverLevel);

            float globalLevel = LuaManager.Instance.GetTrainingRecoveLevel(GameManager.Instance._game._newData.financeLevel);
            float r = recoverData.recoverBodyPerDay * globalLevel;
            float physicalAddValue = 1;

            //Debug.Log(member._data.nickName + " 生理�?:" + member.BodyFitness + " 生理恢复:" + r * _physiologicalRecoveryIntensity * physicalAddValue + " (" + physicalAddValue + ")");
            BodyFitness += r * GameManager.Instance._game._trainingManager.GetTraningData(_data.id)._physiologicalRecoveryIntensity * physicalAddValue;

            r = recoverData.recoverMentalPerDay * globalLevel;
            float mentalAddValue = 1;

            //Debug.Log(member._data.nickName + " 心理�?:" + member.MentalFitness + "  心理恢复:" + r * _psychologicalRecoveryIntensity * mentalAddValue + " (" + mentalAddValue + ")");
            MentalFitness += r * GameManager.Instance._game._trainingManager.GetTraningData(_data.id)._psychologicalRecoveryIntensity * mentalAddValue;

            //伤病恢复 �?	选手的伤病状态下通过恢复项目恢复，恢复到100则消除伤病状�?
            if (mentalInjuredId != 0)
            {
                RecoverFromMentalHurt();
            }

            if (bodyInjuredId != 0)
            {
                RecoverFromPhysicalHurt();
            }
        }


        //2.状态检�?
        //�?	触发条件：俱乐部里每个选手的生理到达（疲劳、衰落、伤病），心理达到（心神不定、忐忑、伤病），每个状态都只提醒一次，不会反复提醒

        bool sendStateEmail = false;

        LuaManager.CfgMentalPhysical m1 = LuaManager.Instance.GetMentalCfg(MentalFitness);
        if (m1.id == 1 || m1.id == 2)//1weak 2 tired
        {
            if (lastMental > 0)
            {
                GameManager.Instance._game._emailManager.SendPlayerBadMental(this);
                lastMental = 0;
                sendStateEmail = true;
            }
        }

        if (!sendStateEmail)
        {
            LuaManager.CfgMentalPhysical p1 = LuaManager.Instance.GetMentalCfg(BodyFitness);
            if (p1.id == 1 || p1.id == 2)//1weak 2 tired
            {
                if (lastPhysical > 0)
                {
                    GameManager.Instance._game._emailManager.SendPlayerBadBody(this);
                    lastPhysical = 0;
                }
            }
        }

        if (MentalFitness > 90)
            lastMental = 1;
        if (BodyFitness > 90)
            lastPhysical = 1;


        _todayMatch = false; //比赛标识清空
        _todayTraining = false;
    }

}