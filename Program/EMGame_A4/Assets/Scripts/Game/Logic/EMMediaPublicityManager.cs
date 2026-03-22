using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
[Serializable]
public class EMMediaPublicityManager
{
    [Serializable]
    public class MediaPublicityData
    {
        public DateTime _promotionStartTime;
        public DateTime _promotionEndTime;
        public int mediaId;
        public int contentId;
        public int[] _originalImpress = new int[4];
        public int[] _addImpression = new int[4];
    }
    [Serializable]
    public class SetMedaiData
    {
        public int mediaID;
        public DateTime startTime;
        public DateTime endTime;
        public int week;
        public float strength;
        public int[] _addImpression = new int[4];
    }
    [Serializable]
    public class LastMediaData
    {
        public int lastID;
        public int sameTimes;
    }

    //媒体好感度-50 到 125
    public int[] _mediaImpression = new int[4];//1.赞助商 2.选手 3.俱乐部 4.观众 
    public List<MediaPublicityData> _data = new List<MediaPublicityData>();
    public int[] EffectLevleId = new int[4];
    public int[] PreMinNum = new int[4];
    public EMMediaAudience[] Media = new EMMediaAudience[] { EMMediaAudience.Sponsor, EMMediaAudience.Player, EMMediaAudience.Club, EMMediaAudience.Audience };
    public SetMedaiData setData = new SetMedaiData();
    public LastMediaData lastData = new LastMediaData();
    public void NewGame()
    {
        List<int> _init = LuaManager.Instance.GetInitImpression();

        _mediaImpression[0] = Utility.Random(GameManager.Instance._random, _init[0], _init[1]);
        _mediaImpression[1] = Utility.Random(GameManager.Instance._random, _init[0], _init[1]);
        _mediaImpression[2] = Utility.Random(GameManager.Instance._random, _init[0], _init[1]);
        _mediaImpression[3] = Utility.Random(GameManager.Instance._random, _init[0], _init[1]);
    }

    public int GetImpression(EMMediaAudience type)
    {
        return _mediaImpression[(int)(type)-1];
    }

    public void SendPublicityEnd()
    {
        EmailData.PublicityData _data = new EmailData.PublicityData();
        _data._addImpression = new int[4];
        LuaManager.CfgMediaPublicity Data = LuaManager.Instance.GetPubulicityData(setData.mediaID);
        _data.mediaId = setData.mediaID;
        if (lastData != null)
        {
            if (lastData.lastID == setData.mediaID)
                lastData.sameTimes++;
            else
                lastData.sameTimes = 0;
        }
            
        lastData.lastID = setData.mediaID;
        _data.startTime = setData.startTime;
        float Debuff = 0.0f;
        if (lastData.sameTimes > 0)
        {
            if (lastData.sameTimes > LuaManager.Instance._mediaPorfitDebuff.Count)
                lastData.sameTimes = LuaManager.Instance._mediaPorfitDebuff.Count;
            Debuff = LuaManager.Instance.GetDebuffData(lastData.sameTimes).value;
        }
            
        for (int i = 0; i < Data.userFactor.Length; i++)
        {
            if(Debuff > 0)
                _data._addImpression[i] = (int)(Utility.Random(GameManager.Instance._random, Data.profit[0], Data.profit[1]) * Data.userFactor[i] * setData.strength *Debuff * setData.week);
            else
                _data._addImpression[i] = (int)(Utility.Random(GameManager.Instance._random, Data.profit[0], Data.profit[1]) * Data.userFactor[i] * setData.strength * setData.week);
        }
        _data._mediaImpression = new int[4];
        for (int i = 0; i < _mediaImpression.Length; i++)
        {
            _data._mediaImpression[i] = _mediaImpression[i];
            _mediaImpression[i] += _data._addImpression[i];
            if (_mediaImpression[i] > LuaManager.Instance._impressionLevel[7].value[1])
                _mediaImpression[i] = LuaManager.Instance._impressionLevel[7].value[1];
            else if (_mediaImpression[i] < LuaManager.Instance._impressionLevel[1].value[0])
                _mediaImpression[i] = LuaManager.Instance._impressionLevel[1].value[0];
        }

        GameManager.Instance._game._emailManager.SendPublicityEnd(_data);
    }

    public void Continue()
    {
        if (setData != null)
        {
            if (GameManager.Instance._game.CurrentDate >= setData.endTime && setData.mediaID != 0)
            {
                SendPublicityEnd();
                setData.mediaID = 0;
            }
        }
    }

    public string[] GetProfitDesc(int[] effectNum)
    {
        string[] desc = new string[4];
        foreach (var v in LuaManager.Instance._mediaProfit)
        {
            for (int i = 0; i < effectNum.Length; i++)
            {
                if (v.profitMin <= effectNum[i] && effectNum[i] <= v.profitMax)
                {
                    desc[i] = v.description;
                    EffectLevleId[i] = v.id;
                }

            }
        }
        return desc;
    }
}
