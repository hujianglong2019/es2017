using System;
using System.Collections.Generic;

public enum MoraleState
{
    High = 2,
    Good = 1,
    Normal = 0,
    Bad = -1,
    Poor = -2,
}


/// <summary>
/// 选手士气相关
/// </summary>
public partial class EMTeamMember
{
    /// <summary>
    /// 基础士气值
    /// </summary>
    private float _moraleBase;

    /// <summary>
    /// 士气
    /// </summary>
    public MoraleState moraleState
    {
        get
        {
            float morale = GetMorale();

            if (morale >= 7) //高昂
            {
                return MoraleState.High;
            }
            else if (morale >= 3) //良好
            {
                return MoraleState.Good;
            }
            else if (morale > -3) //普通
            {
                return MoraleState.Normal;
            }
            else if (morale > -5) //较差
            {
                return MoraleState.Bad;
            }
            else //很差
            {
                return MoraleState.Poor;
            }
        }
    }

    /// <summary>
    /// 初始化
    /// </summary>
    public void ResetMorale()
    {
        _moraleBase = 0;
    }

    /// <summary>
    /// 情绪对士气的影响
    /// </summary>
    /// <returns></returns>
    public float GetMoraleEmotionEffect()
    {
        float moraleEmotion = 0;

        if (_eventEmotion!=null  && _eventEmotion.Count > 0 && null != _eventEmotion.Find((n) => (!n.waitAndSee))) //处于不满或愤怒状态时，士气减10
        {
            moraleEmotion = -10;
        }
        else
        {
            switch (this.emotion)
            {
                case EmotionState.Calm:
                    moraleEmotion = 0;
                    break;
                case EmotionState.Excited:
                    moraleEmotion = 1;
                    break;
                case EmotionState.Low:
                    moraleEmotion = -1;
                    break;
                case EmotionState.Sad:
                    moraleEmotion = -4;
                    break;
            }
        }

        return moraleEmotion;
    }

    /// <summary>
    /// 耐力对士气的影响
    /// </summary>
    /// <returns></returns>
    public float GetMoraleEnduranceEffect()
    {
        return LuaManager.Instance.GetEnduranceMorale(_enduranceCurrent);
    }

    /// <summary>
    /// 当前士气值
    /// </summary>
    /// <returns></returns>
    public float GetMorale()
    {
        float morale = _moraleBase + GetMoraleEmotionEffect() + GetMoraleEnduranceEffect();
        return morale;
    }

    /// <summary>
    /// 士气对属性的影响
    /// </summary>
    /// <returns></returns>
    public Dictionary<int, float> GetMoraleAblilityBuffer()
    {
        Dictionary<int, float> AblilityBuffe = new Dictionary<int, float>();

        //System.Random random = new Random(_data.id + GameManager.Instance._game.CurrentDate.Month);

        switch (moraleState)
        {
            case MoraleState.High:
                //超过90的加3，不超的加5
                for (int i = 0; i < 5; i++)
                {
                    AblilityBuffe.Add(i, _data.abilityNew[i] >= 90 ? 3 : 5);
                }
                break;
            case MoraleState.Good:
                //超过90的加1，不超的加3
                //AblilityBuffe = new Dictionary<int, float>();
                for (int i = 0; i < 5; i++)
                {
                    AblilityBuffe.Add(i, _data.abilityNew[i] >= 90 ? 1 : 3);
                }
                break;
            case MoraleState.Bad:
                //减5
                for (int i = 0; i < 5; i++)
                {
                    if (_data.abilityNew[i] > 5)
                        AblilityBuffe.Add(i, -5);
                }
                //List<int> sort = GetTopAbilityIndex(3);
                //foreach (var item in sort)
                //{
                //    if (_data.abilityNew[item] > 10)
                //        AblilityBuffe.Add(item, -5);
                //    else if (_data.abilityNew[item] > 5)
                //        AblilityBuffe.Add(item, -(_data.abilityNew[item] - 5));
                //    else
                //        AblilityBuffe.Add(item, 0);
                //}

                //for (int i = 0; i < 2; i++)
                //{
                //    int index = Utility.Random(random, 0, _data.abilityNew.Length);
                //    while (AblilityBuffe.ContainsKey(index))
                //    {
                //        index = Utility.Random(random, 0, _data.abilityNew.Length);
                //    }

                //    if (_data.abilityNew[index] > 10)
                //        AblilityBuffe.Add(index, -5);
                //    else if (_data.abilityNew[index] > 5)
                //        AblilityBuffe.Add(index, -(_data.abilityNew[index] - 5));
                //    else
                //        AblilityBuffe.Add(index, 0);
                //}
                break;


            case MoraleState.Poor:
                //全部减10
                for (int index = 0; index < _data.abilityNew.Length; index++)
                {
                    if (_data.abilityNew[index] > 15)
                        AblilityBuffe.Add(index, -10);
                    else if (_data.abilityNew[index] > 5)
                        AblilityBuffe.Add(index, -(_data.abilityNew[index] - 5));
                }
                break;
        }

        return AblilityBuffe;
    }


    /// <summary>
    /// 士气的加减
    /// </summary>
    /// <param name="value"></param>
    public void AddBaseMorale(float value, string from)
    {
        if (!this.IsPlayerMember())
        {
            UnityEngine.Debug.Log("Is not PlayerMember AddBaseMoraleForMatch");
        }
        else
        {
            AddMoraleRecord(from, value);
        }
        _moraleBase += value;
    }

    /// <summary>
    /// 士气的加减 比赛结束
    /// </summary>
    /// <param name="value"></param>
    public void AddBaseMoraleForMatch(float value, string from)
    {
        if(!this.IsPlayerMember())
        {
            UnityEngine.Debug.Log("Is not PlayerMember AddBaseMoraleForMatch");
        }
        else
        {
            AddMoraleRecord(from, value);
        }

        //加的上限为5，减的下限为-5
        if (value > 0)
            _moraleBase += _moraleBase >= 5 ? 0 : value;
        else
            _moraleBase += _moraleBase <= -5 ? 0 : value;
    }

    #region Morale Record

    [Serializable]
    public class MoraleRecord
    {
        public string name;
        public float value;

        public MoraleRecord(string name, float value)
        {
            this.name = name;
            this.value = value;
        }
    }

    private List<MoraleRecord> _moraleRecord;
    public List<MoraleRecord> moraleRecord
    {
        get
        {
            if (null == _moraleRecord)
                _moraleRecord = new List<MoraleRecord>(4);
            return _moraleRecord;
        }
    }

    void AddMoraleRecord(string name, float value)
    {
        if(moraleRecord.Count >= 4)
        {
            moraleRecord.RemoveAt(0);
        }

        moraleRecord.Add(new MoraleRecord(name, value));
    }

    #endregion
}