using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using DG.Tweening;

public enum AudioNameEnum
{
    bg1,
    click1,
    craftsman,
    gamelogo,
    addFinance,
    reduceFinance,
    nextdaymove,

    c4_explode,
    reload1,
    reload2,
    reload3,
    TWin,
    CTWin,
    BombHasBeenPlanted,
    BombWarning,
    StartDefuse,
    DefuseSuccess,
    StartPlant,

    FPS_Bg1=100,
    AWP = 101,
    SSG = 102,
    G3SG1 = 103,
    SCAR20 = 104,
    M4A1 = 201,
    AK47 = 202,
    GALILAR = 203,
    FAMAS = 204,
    AUG = 205,
    SG553 = 206,
    UMP = 301,
    Mac10 = 302,
    PPBizon = 303,
    MP7 = 304,
    MP9 = 305,
    P90 = 306,
    DesertEagle = 401,
    P250 = 402,
    Tec9 = 403,
    FN57 = 404,
    Glock18 = 405,
    USP = 406,
    R8 = 407,
    DualBerettas = 408,
    P2000 = 409,
    CZ75Auto = 410,
    Mag7 = 501,
    Nova = 502,
    SawedOff = 503,
    XM1014 = 504,
    M249 = 601,
    Negev = 602,
    KevlarVest = 1001,
    KevlarVestHelmet = 1002,
    DefuseKit = 1003,
    Flashbang = 10001,
    HighExplosiveGrenade = 10002,
    SmokeGrenade = 10003,
    knife_hit1 = 20000,
    knife_hit2 = 20001,

    mobaBg = 30000,

    Career_UI_Click = 100001,          //点击
    Career_UI_Disable = 100002,        //无效点击
    Career_UI_MouseIn = 100003,        //鼠标悬浮
    Career_UI_DialogSound = 100004,    //对话框音效
    Career_UI_TimeIn = 100005,         //时间段动画显示
    Career_UI_TimeOut = 100006,        //时间段动画消失 
    Career_UI_Date = 100007,           //日期动画
    Career_UI_Scene = 100008,          //切换场景
    Career_UI_PreMatch = 100009,       //赛前准备
    Career_UI_StartMatch = 100010,     //开始比赛
    Career_UI_BattleHint = 100011,     //战斗提示
    Career_UI_BattlePanel = 100012,    //战斗面板出现
    Career_UI_BattleAttack = 100013,   //攻击
    Career_UI_BattleEscape = 100014,   //不攻击
    Career_UI_BattleResult = 100015,   //战斗结算界面出现
    Career_UI_BattleWin = 100016,      //战斗胜利
    Career_UI_BattleLose = 100017,     //战斗失败
    Career_UI_StartMatchBg = 100018,
    Career_UI_BattleBg = 100019,
    Career_UI_Scene_Exit = 100020,     //离开场景
    Career_UI_Ban = 100021,
    Career_UI_Clock = 100022,
    Career_UI_Pick = 100023,
    Career_UI_Show = 100024,
    Career_UI_HeroTypeClick = 100025,
    Career_UI_HeroClick = 100026,
    Career_UI_UpgradeProgress = 100027,
    Career_UI_Upgrade = 100028,

    Career_Battle_Move = 110001,       //移动
    Career_Battle_Die = 110002,        //死亡
    Career_Battle_TowerAttack = 110003,//防御塔攻击
    Career_Battle_TowerHit = 110004,   //防御塔受击
    Career_Battle_Skill = 110005,
    Career_Battle_Attack1,
    Career_Battle_Hit1,
    Career_Battle_Attack2,
    Career_Battle_Hit2,
    Career_Battle_Attack3,
    Career_Battle_Hit3,
    Career_Battle_Attack4,
    Career_Battle_Hit4,
    Career_Battle_Attack5,
    Career_Battle_Hit5,
    Career_Battle_Attack6,
    Career_Battle_Hit6,
}

[Serializable]
public class AudioNameToSourceEditor
{
    public string name;
    public List<AudioNameToSource> audioSources;
}

[Serializable]
public class AudioNameToSource
{
    public AudioNameEnum name;
    public AudioClip audioClip;
}

public class AudioManager : SingletonSpawningMonoBehaviour<AudioManager>
{

    public List<AudioNameToSourceEditor> _allAudioSource = new List<AudioNameToSourceEditor>();

    private Dictionary<string, AudioSource> _allAudioSourceDic = new Dictionary<string, AudioSource>();

    private Dictionary<AudioNameEnum, List<AudioSource>> _allAudioSourcePlayingPoolDic = new Dictionary<AudioNameEnum, List<AudioSource>>();

    private Dictionary<string, AudioSource> _allMusicSourcePlayingPoolDic = new Dictionary<string, AudioSource>();


    public float PlayMasterVolume
    {
        get
        {
            if (!PlayerPrefs.HasKey("MasterVolume"))
                PlayerPrefs.SetFloat("MasterVolume", 1f);
            return PlayerPrefs.GetFloat("MasterVolume");
        }

        set
        {
            PlayerPrefs.SetFloat("MasterVolume", value);
            UpdateMusicVolume();
            UpdateSoundVolume();
        }
    }

    public float PlayMusicVolume
    {
        get {
            if (!PlayerPrefs.HasKey("MusicVolume"))
                PlayerPrefs.SetFloat("MusicVolume", 0.5f);
            return PlayerPrefs.GetFloat("MusicVolume");
        }

        set {
            PlayerPrefs.SetFloat("MusicVolume", value);
            UpdateMusicVolume();
        }
    }

    public float PlaySoundVolume
    {
        get {
            if (!PlayerPrefs.HasKey("SoundVolume"))
                PlayerPrefs.SetFloat("SoundVolume", 0.5f);
            return PlayerPrefs.GetFloat("SoundVolume") ;
        }

        set
        {
            PlayerPrefs.SetFloat("SoundVolume", value);
            UpdateSoundVolume();
        }
    }


    protected override void Awake()
    {
        base.Awake();

        for(int i = 0;i<_allAudioSource.Count;i++)
        {
            List<AudioNameToSource> audios = _allAudioSource[i].audioSources;

            for (int j = 0; j < audios.Count;j++ )
            {
                if (_allAudioSourceDic.ContainsKey(audios[j].name.ToString()))
                {
                    GameObject obj = new GameObject();
                    obj.name = audios[j].audioClip.name;
                    obj.transform.SetParent(this.transform);
                    AudioSource source= obj.AddComponent<AudioSource>();
                    source.clip = audios[j].audioClip;
                    _allAudioSourceDic[audios[j].name.ToString()] = source;
                    DebugManager.DebugError("音效有重复:" + _allAudioSource[i].name);
                }
                else
                {
                    GameObject obj = new GameObject();
                    obj.transform.SetParent(this.transform);
                    obj.name = audios[j].audioClip.name;
                    AudioSource source = obj.AddComponent<AudioSource>();
                    source.clip = audios[j].audioClip;
                    _allAudioSourceDic.Add(audios[j].name.ToString(), source);
                }
            }

        }
    }

    public void PlayerMusicBg(bool random, AudioNameEnum name= AudioNameEnum.bg1,bool isloop = false)
    {
        StopAllMusic(true);
        StopAllAudioResource();

        if (random)
        {
            int index = UnityEngine.Random.Range(0, 3);
            if (index == 0)
                PlayMusic(AudioNameEnum.bg1, isloop, 0);
            else if (index == 1)
                PlayMusic(AudioNameEnum.mobaBg, isloop, 0);
            else PlayMusic(AudioNameEnum.FPS_Bg1, isloop, 0);
        }
        else
        {
            PlayMusic(name, isloop, 0);
        }

    }

    public void PlayAudioEffectButtonEvent(object name)
    {
        PlayAudioEffect((AudioNameEnum)name, false, 0);
    }

    public AudioSource PlayAudioEffect(AudioNameEnum name, bool isLoop ,float delayTime,float defaultVolume = 1f)
    {
 
        List<AudioSource> sources;
        AudioSource usableAudio = null;
        int sameTimeNum = 0; //同时播放的数量
        bool areadyPlaySame = false; //已有相同音效在播放

        if (_allAudioSourcePlayingPoolDic.TryGetValue(name, out sources))
        {
            for(int i=0; i< sources.Count;i++)
            {
                usableAudio = sources[i];
                break;

                if (!sources[i].isPlaying)
                {
                    usableAudio = sources[i];
                    break;
                }
                else
                {
                    areadyPlaySame = true;
                    if (sources[i].time <= 0.02f)
                        sameTimeNum++;
                }

                if (sameTimeNum >= 5) //同时只播放两个
                    return null;
            }

        }

        AudioSource sourcePerfab;

        if (usableAudio == null && _allAudioSourceDic.TryGetValue(name.ToString(), out sourcePerfab))
        {
            if (sourcePerfab!=null)
            {
                usableAudio = Instantiate(sourcePerfab);
                usableAudio.transform.parent = this.transform;

               if(_allAudioSourcePlayingPoolDic.ContainsKey(name))
               {
                   _allAudioSourcePlayingPoolDic[name].Add(usableAudio);
               }
               else
               {
                   List<AudioSource> l = new List<AudioSource>();
                   l.Add(usableAudio);
                   _allAudioSourcePlayingPoolDic.Add(name, l);
               }
            }
        }

        if (usableAudio != null)
        {
            usableAudio.loop = isLoop;
            SetDefaultVolume(usableAudio, defaultVolume);
            usableAudio.gameObject.SetActive(true);

            if (areadyPlaySame)
                usableAudio.volume = GetDefaultVolume(usableAudio) * PlaySoundVolume * PlayMasterVolume;
            else
                usableAudio.volume = GetDefaultVolume(usableAudio) * PlaySoundVolume * PlayMasterVolume;

            if (delayTime > 0)
                usableAudio.PlayDelayed(delayTime);
            else 
                usableAudio.Play();
        }

        return usableAudio;
    }

    public void StopAudioEffect(AudioNameEnum name)
    {
        List<AudioSource> sources;

        if (_allAudioSourcePlayingPoolDic.TryGetValue(name, out sources))
        {
            foreach (var item in sources)
            {
                item.Stop();
            }
        }
    }

    void UpdateMusicVolume()
    {
        foreach(var m in _allMusicSourcePlayingPoolDic)
        {
            m.Value.volume = GetDefaultVolume(m.Value) * PlayMusicVolume * PlayMasterVolume;
        }
    }

    float GetDefaultVolume(AudioSource soruce)
    {
        float defauleVolume = 1;
        float.TryParse(soruce.name, out defauleVolume);
        return defauleVolume;
    }

    void SetDefaultVolume(AudioSource soruce,float volume)
    {
        if (volume < 0)
            volume = 0;
        else if (volume > 1)
            volume = 1;

        soruce.name = volume.ToString();
    }

    void UpdateSoundVolume()
    {
        foreach (var m in _allAudioSourcePlayingPoolDic)
        {
            if(m.Value.Count > 0)
            {
                foreach (var s in m.Value)
                {
                    if(null != s)
                    {
                        s.volume = GetDefaultVolume(s) * PlaySoundVolume * PlayMasterVolume;
                    }
                }
            }
        }
    }

    public void PlayOutMusic(AudioClip audioClip, bool isLoop, float delayTime, float defaultVolume = 1f)
    {
        string keyName = "Out_" + audioClip.name;
        if(!_allAudioSourceDic.ContainsKey(keyName))
        {
            GameObject obj = new GameObject();
            obj.transform.SetParent(this.transform);
            obj.name = audioClip.name;
            AudioSource source = obj.AddComponent<AudioSource>();
            source.clip = audioClip;
            _allAudioSourceDic.Add(keyName, source);
        }
        PlayMusic(keyName, isLoop, delayTime, defaultVolume);
    }

    public bool IsOutMusicPlaying(AudioClip audioClip)
    {
        AudioSource usableAudio = null;
        string keyName = "Out_" + audioClip.name;
        if (_allMusicSourcePlayingPoolDic.TryGetValue(keyName, out usableAudio))
        {
            if (usableAudio.isPlaying)
            {
                return true;
            }
        }
        return false;
    }

    public bool IsMusicPlaying(string name)
    {
        AudioSource usableAudio = null;
        if (_allMusicSourcePlayingPoolDic.TryGetValue(name, out usableAudio))
        {
            if (usableAudio.isPlaying)
            {
                return true;
            }
        }
        return false;
    }

    public bool IsMusicPlaying()
    {
        foreach(var item in _allMusicSourcePlayingPoolDic)
        {
            if (item.Value.isPlaying)
            {
                return true;
            }
        }
        return false;
    }

    public void PlayMusic(string name, bool isLoop, float delayTime, float defaultVolume = 1f)
    {
        AudioSource usableAudio = null;

        if (_allMusicSourcePlayingPoolDic.TryGetValue(name, out usableAudio))
        {
            if (usableAudio.isPlaying)
            {
                usableAudio.loop = isLoop;
                SetDefaultVolume(usableAudio, defaultVolume);
                float targetVolume = GetDefaultVolume(usableAudio) * PlayMusicVolume * PlayMasterVolume;
                usableAudio.volume = 0;
                usableAudio.DOFade(targetVolume, 2);
                return;
            }
        }

        AudioSource sourcePerfab;
        if (usableAudio == null && _allAudioSourceDic.TryGetValue(name, out sourcePerfab))
        {
            if (sourcePerfab != null)
            {
                usableAudio = Instantiate(sourcePerfab);
                usableAudio.transform.parent = this.transform;

                if (_allMusicSourcePlayingPoolDic.ContainsKey(name))
                {
                    _allMusicSourcePlayingPoolDic[name] = usableAudio;
                }
                else
                {
                    _allMusicSourcePlayingPoolDic.Add(name, usableAudio);
                }
            }
        }

        if (usableAudio != null)
        {
            usableAudio.loop = isLoop;
            SetDefaultVolume(usableAudio, defaultVolume);
            float targetVolume = GetDefaultVolume(usableAudio) * PlayMusicVolume * PlayMasterVolume;
            usableAudio.volume = 0;
            usableAudio.DOFade(targetVolume,2);
            usableAudio.gameObject.SetActive(true);
            if (delayTime > 0)
                usableAudio.PlayDelayed(delayTime);
            else
                usableAudio.Play();
        }
    }

    public void PlayMusic(AudioNameEnum name, bool isLoop, float delayTime,float defaultVolume =1f)
    {
        PlayMusic(name.ToString(),isLoop,delayTime,defaultVolume);
    }

    public void StopAllMusic(bool immediate = false,string withOut = "")
    {
        foreach (var m in _allMusicSourcePlayingPoolDic)
        {
            if (withOut != "" && m.Key == withOut)
                continue;

            if(immediate)
            {
                m.Value.gameObject.SetActive(false);
                m.Value.Stop();
            }
            else
            {
                m.Value.DOFade(0, 1).OnComplete(delegate { m.Value.Stop(); m.Value.gameObject.SetActive(false); });
            }
        }
    }

    public void StopMusic(string name,bool immediate = false)
    {
        foreach (var m in _allMusicSourcePlayingPoolDic)
        {
            if (m.Key != name)
                continue;

            if (immediate)
                m.Value.Stop();
            else
                m.Value.DOFade(0, 1).OnComplete(delegate { m.Value.Stop(); });
        }
    }

    public void StopAllAudioResource()
    {
        foreach (var m in _allAudioSourcePlayingPoolDic)
        {
            if (m.Value.Count > 0)
            {
                foreach (var s in m.Value)
                {
                    if (null != s)
                    {
                        s.Stop();
                    }
                }
            }
        }
    }
}
