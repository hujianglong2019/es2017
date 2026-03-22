using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class HeroBanSelect : UIBase
{
    protected List<int> Heros;
    protected List<int> UseHeros;
    private HeroBanPick _banPick;
    [HideInInspector]
    public bool IsBan;
    [HideInInspector]
    public int chooseNum;
    [HideInInspector]
    public int[] _currentPlayerIndex;
    [HideInInspector]
    public List<int> thisTimeChoose;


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
        chooseNum = (int)argument[1];
        if (!IsBan)
        {
            _currentPlayerIndex = new int[chooseNum];
            _currentPlayerIndex = argument[2] as int[];
        }
        thisTimeChoose = new List<int>();
        Heros = new List<int>();
                if (IsBan)
            _banSelectTitel.ShowText("word.herobanlink");
        else
            _banSelectTitel.ShowText("word.heroselectlink");
        foreach (var item in LuaManager.Instance._champions)
        {
            Heros.Add(item.Key);
        }
        for (int i = 0; i < _select.childCount; i++)
        {
            _select.GetChild(i).gameObject.SetActive(false);
            _select.GetChild(i).GetChild(1).name = "HeroIcon";
            _select.GetChild(i).GetChild(1).gameObject.SetActive(false);
        }
        for (int i = 0; i < chooseNum; i++)
        {
            _select.GetChild(i).gameObject.SetActive(true);
        }
        _banPick = UIManager.Instance.GetUI(UIModelName.BanPicksiMulation,UIManager.CanvasType.normal).GetComponent<HeroBanPick>();

        fristOpen = true;
        ShowList();
        fristOpen = false;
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
        CheakTopHavePick();
        for (int i = 0; i < _content.childCount; i++)
        {
            for (int j = 0; j < _content.GetChild(i).childCount; j++)
            {
                if (_content.GetChild(i).GetChild(j).gameObject.activeSelf)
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

                    if(fristOpen && i==0)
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

    void CheakTopHavePick()
    {
        for (int i = 0; i < _select.childCount; i++)
        {
            _select.GetChild(i).GetChild(1).name = "HeroIcon";
            _select.GetChild(i).GetChild(1).gameObject.SetActive(false);
            if (i < thisTimeChoose.Count)
            {
                if (thisTimeChoose[i] == 0)
                    continue;
                _select.GetChild(i).GetChild(1).name = thisTimeChoose[i].ToString();
                _select.GetChild(i).GetChild(1).GetComponent<HeroIcon>().Show(thisTimeChoose[i]);
                _select.GetChild(i).GetChild(1).gameObject.SetActive(true);
            }
        }
    }

    void CheakHavePick(int nameID, Transform item)//查看已选择的list里有没有这个ITEM,有就灰，没有就恢复。
    {
        for (int j = 0; j < thisTimeChoose.Count; j++)
        {
            if (thisTimeChoose[j] == nameID)
            {
                item.GetComponent<HeroIcon>()._isSelected = true;
                return;
            }
        }
        if (_banPick.TotleBan.Contains(nameID) || _banPick.HaveSelect(nameID))
        {
            item.GetComponent<HeroIcon>()._isSelected = true;
            return;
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
        int id = int.Parse(item.name);
        for (int i = 0; i < thisTimeChoose.Count; i++)
        {
            if (thisTimeChoose[i] == id)
                thisTimeChoose[i] = 0;
        }
        ShowList();
    }

    void Cancel()
    {
        thisTimeChoose.Clear();
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.HeroBanSelect, UIManager.CanvasType.top);
    }

    void Confirm()
    {
        if (thisTimeChoose.Count < chooseNum || thisTimeChoose.Contains(0))
        {
            for (int i = 0; i < chooseNum; i++)
            {
                _select.GetChild(i).Find("tip").gameObject.SetActive(true);
            }
            _select.parent.Find("TipText").GetComponent<MyTween>().enabled = true;
            StartCoroutine("ShowTips");
            return;
        }
        if (IsBan)
        {
            _banPick.TotleBan.Add(thisTimeChoose[0]);// 每次只能BAN一个，所以list里只有第一个。
            _banPick.BanChange();
            _banPick._blueBan.HideBtnTip();
            _banPick._blueBan.BanNum--;
            _banPick._blueBan.timePick = 5;
            _banPick.StartBanRoutine();
        }

        else
        {
            for (int i = 0; i < _currentPlayerIndex.Length; i++)
            {
                _banPick._bluePick.b++;
                if (_banPick._bluePickList.Count > _banPick._bluePick.b - 1)
                    _banPick._bluePickList[_banPick._bluePick.b - 1] = thisTimeChoose[i];
                else
                    _banPick._bluePickList.Add(thisTimeChoose[i]);
                _banPick._bluePick.transform.Find(_currentPlayerIndex[i].ToString()).GetComponent<HeroPickItem>()._icon.Show(thisTimeChoose[i]);
                _banPick._bluePick.transform.Find(_currentPlayerIndex[i].ToString()).GetComponent<HeroPickItem>()._icon.Name.gameObject.SetActive(true);
            }
            _banPick._bluePick.HideBtnTip();
            _banPick._bluePick.PickNum--;
            _banPick._bluePick.timePick = 5;
            _banPick.StartPickRoutine();
        }
        
        thisTimeChoose.Clear();
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.HeroBanSelect, UIManager.CanvasType.top);

    }

    IEnumerator ShowTips()
    {
        yield return new  WaitForSeconds(2.0f);
        _select.parent.Find("TipText").GetComponent<MyTween>().enabled = false;
        for (int i = 0; i < chooseNum; i++)
        {
            _select.GetChild(i).Find("tip").gameObject.SetActive(false);
        }
    }
}
