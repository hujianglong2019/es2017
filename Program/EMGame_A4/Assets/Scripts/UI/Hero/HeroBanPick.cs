using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class HeroBanPick : UIBase
{
    [HideInInspector]
    public List<int> TotleBan;
    [HideInInspector]
    public bool _isAIPick = false;
    [HideInInspector]
    public List<int> _bluePickList;
    [HideInInspector]
    public List<int> _redPickList;
    [HideInInspector]
    public bool _isHand = false;
    public UIClubIcon _blueTeam;
    public UIClubIcon _redTeam;
    public HeroBan _blueBan;
    public Transform _redBan;
    public Button _handBtn;
    public Button _autoBtn;
    public Button _passBtn;
    public HeroPick _bluePick;
    public Transform _redPick;
    public Transform _TipPanel;
    public GameObject _banText;
    public GameObject _pickText;
    public Image _blueBG;
    public Image _redBG;
    public Text _blueBanText;
    public Text _bluePickText;
    public Text _redBanText;
    public Text _redPickText;
    public GameObject _selectHeroTip;

    private EMTeam EnemyTeam;
    /// <summary>
    /// ban
    /// </summary>
    private List<int> AITeamBan;
    public Text _time;
    private int timePick = 5;
    private int BanNum = 3;
    private int LastBanNum = 0;
    private bool isAIBan = false;
    private List<int> PoolHeros;
    /// <summary>
    /// pick
    /// </summary>
    private Dictionary<int, List<int>> PickAITeam;
    private int PickTimePick = 5;
    private int PickNum = 3;
    private int PickLastBanNum = 0;
    private int[] Minus = new int[] { 2, 2, 1 };//blue pick num 1,2,2
    private int a = 0;
    private int b = 0;

    protected override void Awake()
    {
        base.Awake();
        _handBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Hand);
        _autoBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Auto);
        _passBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Pass);
        PoolHeros = new List<int>();
        foreach (var item in LuaManager.Instance._champions)
        {
            PoolHeros.Add(item.Key);
        }
        _blueBan.OnBanChanged -= BanChange;
        _blueBan.OnBanChanged += BanChange;
    }
    public void ResetData()
    {
        _blueBan.ResetData();
        _bluePick.ResetData();
        timePick = 5;
        BanNum = 3;
        LastBanNum = 0;
        isAIBan = false;
        PickTimePick = 5;
        PickNum = 3;
        PickLastBanNum = 0;
        a = 0;
        b = 0;
        for (int i = 0; i < 3; i++)
        {
            _blueBan.transform.GetChild(i).GetComponent<HeroBanItem>()._icon.gameObject.SetActive(false);
            _redBan.GetChild(i).GetComponent<HeroBanItem>()._icon.gameObject.gameObject.SetActive(false);
            _blueBan.transform.GetChild(i).GetComponent<HeroBanItem>()._icon.Icon.gameObject.SetActive(false);
            _redBan.GetChild(i).GetComponent<HeroBanItem>()._icon.Icon.gameObject.SetActive(false);
        }
        for (int i = 0; i < 5; i++)
        {
            _bluePick.transform.GetChild(i).GetComponent<HeroPickItem>()._icon.Icon.gameObject.SetActive(false);
            _redPick.GetChild(i).GetComponent<HeroPickItem>()._icon.Icon.gameObject.SetActive(false);
            _bluePick.transform.GetChild(i).GetComponent<HeroPickItem>()._icon.Name.gameObject.SetActive(false);
            _redPick.GetChild(i).GetComponent<HeroPickItem>()._icon.Name.gameObject.SetActive(false);
            _bluePick.transform.GetChild(i).GetComponent<HeroPickItem>()._change.SetActive(false);
        }
        _passBtn.transform.Find("Text").GetComponent<Text>().ShowText("word.pass");
    }

    IEnumerator StartBanPick()
    {   
        while (BanNum > 0 && timePick > 0)
        {
            if (LastBanNum != BanNum)
            {
                ShowSelect(3 - BanNum);
                LastBanNum = BanNum;
                ShowTip("word.redban");
                SideChangeColor(true, false);
                _time.text = "--";
                yield return new WaitForSeconds(2.0f);
            }
            _time.text = timePick.ToString();
            yield return new WaitForSeconds(1);

            timePick--;

        }
        if (timePick == 0)
        {
            timePick = 5;
            DoRedBan();
            if (TotleBan.Count < 6)
                _blueBan.start();//continue blue team ban
            else
                _bluePick.start();//start blue team pick
            StopBanRoutine();
        }
    }

    public void StartBanRoutine()
    {
        StartCoroutine("StartBanPick");
    }

    public void StopBanRoutine()
    {
        StopCoroutine("StartBanPick");
    }


    public void DoRedBan()
    {
        AIRedBan();
        BanNum--;
        BanChange();
    }

    IEnumerator StartPick()
    {
        while (PickNum > 0 && PickTimePick > 0)
        {
            if (PickLastBanNum != PickNum)
            {
                PickShowSelect(Minus[3 - PickNum]);
                PickLastBanNum = PickNum;
                ShowTip("word.redpick");
                SideChangeColor(false, false);
                _time.text = "--";
                yield return new WaitForSeconds(2.0f);
            }

            _time.text = PickTimePick.ToString();
            yield return new WaitForSeconds(1);
            PickTimePick--;

        }
        if (PickTimePick == 0)
        {
            PickTimePick = 5;
            DoRedPick();
            if (_bluePick.PickNum + PickNum > 0)
                _bluePick.start();
            StopPickRoutine();
        }
    }

    public void StartPickRoutine()
    {
        StartCoroutine("StartPick");
    }

    public void StopPickRoutine()
    {
        StopCoroutine("StartPick");
    }

    public void DoRedPick()
    {
        if (PickNum > 0)
        {
            if (Minus[3 - PickNum] == 1)
            {
                b += 1;
                AIRedPick(b-1);
            }
            else //2
            {
                b += 2;
                AIRedPick(b-2);//第1次2个 a=2 队伍里第1个跟第2个队员   第2次2个 a=4 队伍里第3个跟第4个队员
                AIRedPick(b-1);
            }
            PickNum--;
            if (_bluePick.PickNum + PickNum == 0)
            {
                _time.gameObject.SetActive(false);
                for (int i = 0; i < 5; i++)
                {
                    _redPick.GetChild(i).GetComponent<HeroPickItem>()._icon._select.SetActive(false);
                    _bluePick.transform.GetChild(i).GetComponent<HeroPickItem>()._icon._select.SetActive(false);
                    _bluePick.transform.GetChild(i).GetComponent<HeroPickItem>()._change.SetActive(true);
                }
                _passBtn.transform.Find("Text").GetComponent<Text>().ShowText("word.startmatch");
                ShowTip("word.changeheros");
            }
        }
        
    }

    void ShowSelect(int j)//ban 显示选择框
    {
        for (int i = 0; i < _redBan.childCount; i++)
        {
            _redBan.GetChild(i).GetComponent<HeroBanItem>()._icon._select.SetActive(false);
        }
        _redBan.GetChild(j).GetComponent<HeroBanItem>()._icon.gameObject.SetActive(true);
        _redBan.GetChild(j).GetComponent<HeroBanItem>()._icon._select.SetActive(true);
    }


    void PickShowSelect(int num)//pick显示选择框
    {
        for (int i = 0; i < _redPick.childCount; i++)
        {
            _redPick.GetChild(i).GetComponent<HeroPickItem>()._icon._select.SetActive(false);
            _bluePick.transform.GetChild(i).GetComponent<HeroPickItem>()._icon._select.SetActive(false);//隐藏所有
        }

        for (int i = a; i < a + num; i++)
        {
            _redPick.GetChild(i).GetComponent<HeroPickItem>()._icon.gameObject.SetActive(true);//显示即将要选择的
            _redPick.GetChild(i).GetComponent<HeroPickItem>()._icon._select.SetActive(true);
        }
        a += num;
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        EMMatch match = argument[0] as EMMatch;
        TotleBan = new List<int>();
        AITeamBan = new List<int>();
        _redPickList = new List<int>();
        _bluePickList = new List<int>();
        PickAITeam = new Dictionary<int, List<int>>();
        ResetData();
        if (GameManager.Instance.isHand)
            _isHand = true;
        else
            _isHand = false;
        EnemyTeam = new EMTeam();
        if (match.Team1.IsPlayerTeam())
        {
            EnemyTeam = match.Team2;
            Show(match.Team1, match.Team2);
        }
        else
        {
            EnemyTeam = match.Team1;
            Show(match.Team2, match.Team1);
        }
        for (int i = 0; i < EnemyTeam._data.getBanList.Length; i++)
        {
            AITeamBan.Add(EnemyTeam._data.getBanList[i]);
        }
        
        for (int i = 0; i < 5; i++)
        {
            List<int> tempList = new List<int>();
            switch ((EMGamePositionMoba)i)
            {
                case EMGamePositionMoba.Top:
                    for (int j = 0; j < EnemyTeam._data.getTopPickList.Length; j++)
                    {
                        tempList.Add(EnemyTeam._data.getTopPickList[j]);
                    }
                    break;
                case EMGamePositionMoba.Jungle:
                    for (int j = 0; j < EnemyTeam._data.getJunPickList.Length; j++)
                    {
                        tempList.Add(EnemyTeam._data.getJunPickList[j]);
                    }
                    break;
                case EMGamePositionMoba.Mid:
                    for (int j = 0; j < EnemyTeam._data.getMidPickList.Length; j++)
                    {
                        tempList.Add(EnemyTeam._data.getMidPickList[j]);
                    }
                    break;
                case EMGamePositionMoba.Adc:
                    for (int j = 0; j < EnemyTeam._data.getAdcPickList.Length; j++)
                    {
                        tempList.Add(EnemyTeam._data.getAdcPickList[j]);
                    }
                    break;
                case EMGamePositionMoba.Support:
                    for (int j = 0; j < EnemyTeam._data.getSupPickList.Length; j++)
                    {
                        tempList.Add(EnemyTeam._data.getSupPickList[j]);
                    }
                    break;
            }
            PickAITeam.Add(i, tempList);
        }
            _blueBan.start();
    }

    void Show(EMTeam myTeam,EMTeam EnemyTeam)
    {
        _blueTeam.ShowIcon(myTeam.GetClub());
        _redTeam.ShowIcon(EnemyTeam.GetClub());

        for (int i = 0; i < 5; i++)
        {
            _bluePick.transform.GetChild(i).name = myTeam.GetAllTeamMember()[i]._data.id.ToString();
            _bluePick.transform.GetChild(i).GetComponent<HeroSelectMemberItem>().Show(myTeam.GetAllTeamMember()[i],i);

            _redPick.GetChild(i).GetComponent<HeroSelectMemberItem>().Show(EnemyTeam.GetAllTeamMember()[i], i);
        }
    }

    public void BanChange()
    {
        int B = 0;
        int R = 0;
        for (int i = 0; i < TotleBan.Count; i++)
        {
            if (i % 2 == 0)
            {
                if (B < 3)
                {
                    _blueBan.transform.GetChild(B).GetComponent<HeroBanItem>()._icon.gameObject.SetActive(true);
                    _blueBan.transform.GetChild(B).GetComponent<HeroBanItem>()._icon._select.SetActive(false);
                    _blueBan.transform.GetChild(B).GetComponent<HeroBanItem>()._icon.Show(TotleBan[i]);
                    B++;
                }
            }
            else
            {
                if (R < 3)
                {
                    _redBan.transform.GetChild(R).GetComponent<HeroBanItem>()._icon.gameObject.SetActive(true);
                    _redBan.GetChild(R).GetComponent<HeroBanItem>()._icon._select.SetActive(false);
                    _redBan.GetChild(R).GetComponent<HeroBanItem>()._icon.Show(TotleBan[i]);
                    R++;
                }
            }
        }   
    }

    void AIRedBan()
    {
        if (AITeamBan.Count > 0)
        {
            for (int i = 0; i < AITeamBan.Count; i++)
            {
                if (TotleBan.Contains(AITeamBan[i]) || AITeamBan[i] == 0)
                    continue;
                else
                {
                    TotleBan.Add(AITeamBan[i]);
                    return;
                }

            }
        }
        TotleBan.Add(SelectFormPool());
    }

    void AIRedPick(int pos)
    {
        for (int i = 0; i < PickAITeam[pos].Count; i++)
        {

            if (TotleBan.Contains(PickAITeam[pos][i]) || HaveSelect(PickAITeam[pos][i]) || PickAITeam[pos][i] == 0)
                continue;
            else
            {
                _redPickList.Add(PickAITeam[pos][i]);
                _redPick.GetChild(pos).GetComponent<HeroPickItem>()._icon.Show(PickAITeam[pos][i]);
                _redPick.GetChild(pos).GetComponent<HeroPickItem>()._icon.Name.gameObject.SetActive(true);
                return;
            }
        }

        _redPickList.Add(PickSelectFormPool());
        _redPick.GetChild(pos).GetComponent<HeroPickItem>()._icon.Show(_redPickList[pos]);
        _redPick.GetChild(pos).GetComponent<HeroPickItem>()._icon.Name.gameObject.SetActive(true);
    }

    public int SelectFormPool()//ban的时候，不包括检查是否已有人pick
    {
        bool allZero = true;
        List<int> unBan = new List<int>();
        for (int i = 0; i < PoolHeros.Count; i++)
        {
            if (!TotleBan.Contains(PoolHeros[i]))
                unBan.Add(PoolHeros[i]);
        }
        for (int i = 0; i < unBan.Count; i++)
        {
            if (unBan[i] != 0)
                allZero = false;
        }
        if (allZero)
        {
            Debug.LogError("pool ia all zero");
            return 0;
        }
        
        int index = Utility.Random(GameManager.Instance._random, 0, unBan.Count-1);
        if (unBan[index] != 0)
            return unBan[index];
        else
            return SelectFormPool();
        
    }

    public int PickSelectFormPool()
    {
        bool allZero = true;
        List<int> unSelectOrBan = new List<int>();
        for (int i = 0; i < PoolHeros.Count; i++)
        {
            if (!TotleBan.Contains(PoolHeros[i]) && !HaveSelect(PoolHeros[i]))
                unSelectOrBan.Add(PoolHeros[i]);
        }
        for (int i = 0; i < unSelectOrBan.Count; i++)
        {
            if (unSelectOrBan[i] != 0)
                allZero = false;
        }
        if (allZero)
        {
            Debug.LogError("pool ia all zero");
            return 0;
        }

        int index = Utility.Random(GameManager.Instance._random, 0, unSelectOrBan.Count);
        if (unSelectOrBan[index] != 0)
            return unSelectOrBan[index];
        else
            return PickSelectFormPool();
    }

    public bool HaveSelect(int id)//被选了
    {
        if (_bluePickList.Contains(id))
            return true;
        if (_redPickList.Contains(id))
            return true;
        return false;
    }
    
    public void SideChangeColor(bool isBan,bool isBlue)
    {
        if (isBan)
        {
            _banText.SetActive(true);
            _pickText.SetActive(false);
            if (isBlue)
            {
                _blueBG.color = new Color(1, 1, 1, 1);
                _blueBanText.color = new Color(165f/255f, 239f/255f, 99f/255f, 1);
                _redBG.color = new Color(1, 1, 1, 50f / 255f);
                _redBanText.color = new Color(165f / 255f, 239f / 255f, 99f / 255f, 50f / 255f);
            }
            else
            {
                _redBG.color = new Color(1, 1, 1, 1);
                _redBanText.color = new Color(165f / 255f, 239f / 255f, 99f / 255f, 1);
                _blueBG.color = new Color(1, 1, 1, 50f / 255f);
                _blueBanText.color = new Color(165f / 255f, 239f / 255f, 99f / 255f, 50f / 255f);
            }
        }
        else
        {
            _banText.SetActive(false);
            _pickText.SetActive(true);
            if (isBlue)
            {
                _blueBG.color = new Color(1, 1, 1, 1);
                _bluePickText.color = new Color(165f / 255f, 239f / 255f, 99f / 255f, 1);
                _redBG.color = new Color(1, 1, 1, 50f / 255f);
                _redPickText.color = new Color(165f / 255f, 239f / 255f, 99f / 255f, 50f / 255f);
            }
            else
            {
                _redBG.color = new Color(1, 1, 1, 1);
                _redPickText.color = new Color(165f / 255f, 239f / 255f, 99f / 255f, 1);
                _blueBG.color = new Color(1, 1, 1, 50f / 255f);
                _bluePickText.color = new Color(165f / 255f, 239f / 255f, 99f / 255f, 50f / 255f);
            }
        }
    }

    public void Hand()
    {
        _isHand = true;
        _autoBtn.transform.GetChild(0).gameObject.SetActive(false);
        _handBtn.transform.GetChild(0).gameObject.SetActive(true);
        //_blueBan._time.gameObject.SetActive(false);
        if (TotleBan.Count < 6)//ban time
        {
            if (TotleBan.Count % 2 == 0)
            {
                _blueBan.ShowBtnTip();
            }
        }
        else
        {
            if (_bluePick.PickNum + PickNum > 0)  //还没有PICK结束
            {
                if (_bluePick.PickNum == PickNum)
                {
                    _bluePick.ShowBtnTip();
                }
            }
        }

    }

    public void DoHand()
    {
        if (UIManager.Instance.GetUI(UIModelName.HeroBanSelect, UIManager.CanvasType.top).gameObject.activeSelf)
            return;
        if (TotleBan.Count < 6)
        {
            //_blueBan.Stop();
            UIManager.Instance.Command(UIOperation.Show, UIModelName.HeroBanSelect, UIManager.CanvasType.top, true, 1);
        }

        else
        {
            if (_bluePick.PickNum > 0)
            {
                //_bluePick.stop();
                if (_bluePick.PickNum == 3)
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.HeroBanSelect, UIManager.CanvasType.top, false, 1, new int[] { int.Parse(_bluePick.transform.GetChild(0).name) });
                else if (_bluePick.PickNum == 2)
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.HeroBanSelect, UIManager.CanvasType.top, false, 2, new int[] { int.Parse(_bluePick.transform.GetChild(1).name), int.Parse(_bluePick.transform.GetChild(2).name) });
                else if (_bluePick.PickNum == 1)
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.HeroBanSelect, UIManager.CanvasType.top, false, 2, new int[] { int.Parse(_bluePick.transform.GetChild(3).name), int.Parse(_bluePick.transform.GetChild(4).name) });
            }
        }
    }

    public void Auto()
    {
        _isHand = false;
        _autoBtn.transform.GetChild(0).gameObject.SetActive(true);
        _handBtn.transform.GetChild(0).gameObject.SetActive(false);
        //_blueBan._time.gameObject.SetActive(true);
        if (TotleBan.Count < 6)//ban time
        {
            if (TotleBan.Count % 2 == 0)
            {
                _blueBan.HideBtnTip();
                _blueBan.start();
            }
        }
        else
        {
            if (_bluePick.PickNum + PickNum > 0)  //还没有PICK结束
            {
                if (_bluePick.PickNum == PickNum)
                {
                    _bluePick.HideBtnTip();
                    _bluePick.start();
                }
            }
        }
    }

    void Pass()
    {
        _blueBan.Stop();
        if (TotleBan.Count < 6)//ban time
        {
            for (int i = 0; i < 6; i++)
            {
                if (TotleBan.Count % 2 == 0)
                {
                    if (TotleBan.Count <= 4)
                        _blueBan.DoBlueBan();
                }
                else
                {
                    if(TotleBan.Count <= 5)
                        DoRedBan();
                }

            }
        }
        if (_bluePick.PickNum + PickNum > 0)  //还没有PICK结束
        {
            int count = _bluePick.PickNum + PickNum;
            for (int i = 0; i < count; i++)
            {
                if (_bluePick.PickNum == PickNum)
                    _bluePick.DoBluePick();
                else                                 //小于   blue先ban的情况，肯定是blue先ban所以没有大于的情况
                    DoRedPick();
            }
        }
        else
            AfterSelectCompelete();
    }

    public void ShowTip(string str)
    {
        _TipPanel.Find("tip").GetComponent<Text>().ShowText(str);
        _TipPanel.gameObject.SetActive(true);
    }

    void AfterSelectCompelete()
    {
        EMTeam myTeam = GameManager.Instance._game.GetPlayerTeam();
        for (int i = 0; i < _bluePickList.Count; i++)
        {
            myTeam.GetAllTeamMember()[i].mobaGameUseHero = _bluePickList[i];
        }
        for (int i = 0; i < _redPickList.Count; i++)
        {
            EnemyTeam.GetAllTeamMember()[i].mobaGameUseHero = _redPickList[i];
        }
        UIManager.Instance.GetUI(UIModelName.PerGame,UIManager.CanvasType.normal).GetComponent<UIPerGame>().StartTrueGame();
    }
}
