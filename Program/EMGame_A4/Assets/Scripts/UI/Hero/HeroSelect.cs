using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class HeroSelect : UIBase
{
    protected List<int> Heros;
    protected List<int> UseHeros;
    [HideInInspector]
    public List<int> BanHeros = new List<int>();//内存中BAN的list
    [HideInInspector]
    public List<int> ThisPosPickHeros;//内存中Pick的list
    [HideInInspector]
    public bool IsBan;
    [HideInInspector]
    public int _currentPlayerIndex;

    public UIScrollView2 _HeroScroll;
    public UIHeroMember _heroMember;
    public ToggleGroup _toggle;
    public Button _confirmBtn;
    public Button _cancelBtn;
    public Transform _content;
    public Transform _select;
    public Text _banSelectTitel;

    private int SelectHeroID;
    private GameObject lastSelect;
    private int CurrentType;
    private string lastType;
    private bool fristOpen;

    protected override void Awake()
    {
        base.Awake();
        _HeroScroll.Init(new UIScrollView2.ItemUpdateDeleget(OnHeroItem));
        _cancelBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Cancel);
        _confirmBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Confirm);
        for (int i = 1; i < _toggle.transform.childCount; i++)
        {
            _toggle.transform.GetChild(i).GetComponent<Toggle>().onValueChanged.AddListener(ChangeType);
            _toggle.transform.GetChild(i).name = Enum.GetName(typeof(EMCharacter), i-1);
        }
        for (int i = 2; i < _toggle.transform.childCount; i++)
        {
            _toggle.transform.GetChild(i).GetChild(1).GetComponent<Text>().ShowText(LuaManager.Instance._contentTextData[Enum.GetName(typeof(EMCharacter), i - 1)].name);
        }
        for (int i = 0; i < _select.childCount; i++)
        {
            EventTriggerListener.Get(_select.GetChild(i).GetChild(1).gameObject).onClick = RemoveHero;
        }
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        IsBan = (bool)argument[0];
        _currentPlayerIndex = (int)argument[1];
        Heros = new List<int>();
        foreach (var item in LuaManager.Instance._champions)
        {
            Heros.Add(item.Key);
        }

        ThisPosPickHeros = new List<int>();
        BanHeros = new List<int>();
        for (int i = 0; i < GameManager.Instance._game.GetPlayerTeam()._data.banList.Length; i++)
        {
            if (!BanHeros.Contains(GameManager.Instance._game.GetPlayerTeam()._data.banList[i]) || GameManager.Instance._game.GetPlayerTeam()._data.banList[i] == 0)
                BanHeros.Add(GameManager.Instance._game.GetPlayerTeam()._data.banList[i]);
        }

        for (int i = 0; i < GameManager.Instance._game.GetPlayerTeam()._data.GetPosHerosPick(_currentPlayerIndex).Count; i++)
        {
            if (!ThisPosPickHeros.Contains(GameManager.Instance._game.GetPlayerTeam()._data.GetPosHerosPick(_currentPlayerIndex)[i]) || GameManager.Instance._game.GetPlayerTeam()._data.GetPosHerosPick(_currentPlayerIndex)[i] == 0)
                ThisPosPickHeros.Add(GameManager.Instance._game.GetPlayerTeam()._data.GetPosHerosPick(_currentPlayerIndex)[i]);
        }
        fristOpen = true;
        ShowList();
        fristOpen = false;

        if (IsBan)
            lastType = "BAN";
        else
            lastType = "PICK";
    }

    void ChangeType(bool value)
    {
        UseHeros = new List<int>();
        for (int i = 1; i < _toggle.transform.childCount; i++)
        {
            if (_toggle.transform.GetChild(i).GetComponent<Toggle>().isOn)
            {
                CurrentType = i-1;
                break;
            }
        }

        if (Heros == null)
            return;
        for (int i = 0; i < Heros.Count; i++)
        {
            LuaManager.CfgChampions Data = LuaManager.Instance._cfgGetHeroData(Heros[i]);
            for (int j = 0; j < Data.role.Length; j++)
            {
                if (Data.role[j] == Enum.GetName(typeof(EMCharacter),CurrentType))
                {
                    UseHeros.Add(Heros[i]);
                }
            }
        }
        if (CurrentType == 0)
            UseHeros = Heros;
        for (int i = 0; i < _content.childCount; i++)
        {
            for (int j = 0; j < _content.GetChild(i).childCount; j++)
            {
                _content.GetChild(i).GetChild(j).gameObject.SetActive(false);
            }
        }
        ShowList();
    }

    public void ShowList()
    {
        if (UseHeros == null)
            UseHeros = Heros;
        if (UseHeros.Count > 0)
        {
            int a = Mathf.FloorToInt(UseHeros.Count / 10);
            if (UseHeros.Count % 10 > 0)
                a += 1;
            _HeroScroll.Reload(a);
        }
        CheakTopPick();// cheak top selectHeros
        for (int i = 0; i < _content.childCount; i++)
        {
            for (int j = 0; j < _content.GetChild(i).childCount; j++)
            {
                if(_content.GetChild(i).GetChild(j).gameObject.activeSelf)
                    CheakHavePick(int.Parse(_content.GetChild(i).GetChild(j).name), _content.GetChild(i).GetChild(j));
            }
        }
        _HeroScroll.Refresh();
        
        SelectHeroID = 0;
    }

    bool OnHeroItem(bool init, int index, GameObject item)
    {
        if (init)
            return false;
        int a = Mathf.FloorToInt(UseHeros.Count / 10);
        if (UseHeros.Count % 10 > 0)
            a += 1;

        if (index >= a)
            return false;

        item.gameObject.name = index.ToString();

        if (index == 0)
        {
            for (int i = 0; i < 10; i++)
            {
                if (i < UseHeros.Count)
                {
                    Transform myItem = item.transform.GetChild(i);
                    myItem.gameObject.SetActive(true);
                    myItem.name = UseHeros[i].ToString();
                    myItem.GetComponent<HeroIcon>().Show(UseHeros[i]);
                    myItem.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate {
                        OnclickHero(myItem.gameObject);
                    });

                    if(i==0 && fristOpen == true)
                    {
                        OnclickHero(myItem.gameObject);
                    }

                    //if (myItem.GetComponent<HeroIcon>()._isSelected)
                    //{
                    //    OnclickHero(myItem.gameObject);
                    //}
                }
            }
        }
        else
        {
            int startIndex = 10 * index;
            int thisCount;
            if (index < a - 1)
                thisCount = 10 * (index+1);
            else
                thisCount = UseHeros.Count;
            for (int i = startIndex; i < thisCount; i++)
            {
                Transform myItem = item.transform.GetChild(i - startIndex);
                myItem.gameObject.SetActive(true);
                myItem.name = UseHeros[i].ToString();
                myItem.GetComponent<HeroIcon>().Show(UseHeros[i]);
                myItem.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnclickHero(myItem.gameObject); });
            }
        }
        return true;
    }

    void CheakTopPick()
    {
        for (int i = 0; i < _select.childCount; i++)
        {
            if (IsBan)
            {
                if (i < 6)//banlist show 6 icon
                {
                    _select.GetChild(i).gameObject.SetActive(true);
                    
                    _select.GetChild(i).GetChild(1).name = "HeroIcon";
                    _select.GetChild(i).GetChild(1).gameObject.SetActive(false);
                    if (i < BanHeros.Count)
                    {
                        if (BanHeros[i] == 0)
                            continue;
                        _select.GetChild(i).GetChild(1).name = BanHeros[i].ToString();
                        _select.GetChild(i).GetChild(1).GetComponent<HeroIcon>().Show(BanHeros[i]);
                        _select.GetChild(i).GetChild(1).gameObject.SetActive(true);
                    }
                }
                else
                    _select.GetChild(i).gameObject.SetActive(false);
            }
            else//pick list everyitem show 9 icon
            {
                _select.GetChild(i).gameObject.SetActive(true);

                _select.GetChild(i).GetChild(1).name = "HeroIcon";
                _select.GetChild(i).GetChild(1).gameObject.SetActive(false);
                if (i < ThisPosPickHeros.Count)
                {
                    if (ThisPosPickHeros[i] == 0)
                        continue;
                    _select.GetChild(i).GetChild(1).name = ThisPosPickHeros[i].ToString();
                    _select.GetChild(i).GetChild(1).gameObject.SetActive(true);
                    _select.GetChild(i).GetChild(1).GetComponent<HeroIcon>().Show(ThisPosPickHeros[i]);

                }
            }

        }
    }

    void CheakHavePick(int nameID,Transform item)//查看已选择的list里有没有这个ITEM,有就灰，没有就恢复。
    {
        if (IsBan)
        {
            for (int j = 0; j < BanHeros.Count; j++)
            {
                if (BanHeros[j] == nameID)
                {
                    item.GetComponent<HeroIcon>()._isSelected = true;
                    return;
                }
            }
        }
        else
        {
            if(ThisPosPickHeros.Contains(nameID))
            {
                item.GetComponent<HeroIcon>()._isSelected = true;
                return;
            }
        }
        item.GetComponent<HeroIcon>()._isSelected = false;

    }


    public void OnclickHero(GameObject go)
    {
        _heroMember.gameObject.SetActive(true);
        SelectHeroID = int.Parse(go.gameObject.name);
        if (lastSelect != null)
            lastSelect.transform.Find("select").gameObject.SetActive(false);
        go.transform.Find("select").gameObject.SetActive(true);
        lastSelect = go;
        _heroMember.ShowHero(SelectHeroID);
    }


    void RemoveHero(GameObject item)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        if(IsBan)
            for (int i = 0; i < BanHeros.Count; i++)
            {
                if (BanHeros[i] == int.Parse(item.name))
                    BanHeros[i] = 0;
            }
        else
            for (int i = 0; i < ThisPosPickHeros.Count; i++)
            {
                if (ThisPosPickHeros[i] == int.Parse(item.name))
                    ThisPosPickHeros[i] = 0;
            }
        ShowList();
    }

    void Cancel()
    {
        if(IsBan)
            BanHeros.Clear();
        else
            ThisPosPickHeros.Clear();
        for (int i = 0; i < _select.childCount; i++)
        {
            _select.GetChild(i).GetChild(1).name = "HeroIcon";
            _select.GetChild(i).GetChild(1).gameObject.SetActive(false);
        }
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.HeroSelect, UIManager.CanvasType.top);
    }
    void Confirm()
    {
        if (IsBan)
            GameManager.Instance._game.GetPlayerTeam()._data.RestBanList(BanHeros);
        else
        {
            GameManager.Instance._game.GetPlayerTeam()._data.ResrtPickDic(_currentPlayerIndex, ThisPosPickHeros);//GM有没有存进去？？？？
        }
        
        UIManager.Instance.RefreshActiveUI();
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.HeroSelect, UIManager.CanvasType.top);
    }
}
