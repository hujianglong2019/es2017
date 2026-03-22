using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class UIChampionshipJourney : UIBase
{
    public Toggle _all, _mini, _area, _ic, _world;
    public UIScrollView3 _scroll;

    public Text _cupPoints;

    private bool _init;
    protected UICenter _center;

    private List<EMCup> _cupsShowed;
    private EMCupType _currentType;

    void Init()
    {
        if(!_init)
        {
            _scroll.Init(new UIScrollView3.ItemUpdateDeleget(OnScrollUpdate));

            GenerateMatchesShowed(EMCupType.NONE);

            _all.onValueChanged.AddListener(OnToggleAllChanged);
            _mini.onValueChanged.AddListener(OnToggleMiniChanged);
            _area.onValueChanged.AddListener(OnToggleAreaChanged);
            _ic.onValueChanged.AddListener(OnToggleICChanged);
            _world.onValueChanged.AddListener(OnToggleWorldChanged);

            _init = true;
        }
    }

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.CHAMPION.CHAMPIONSHIPJOURNEY");
        _center.ShowTime(false);
    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.ChampionshipJourney, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if(_init)
        {
            GenerateMatchesShowed(_currentType, false);
        }
        else
            Init();

        _cupPoints.text = GameManager.Instance._game._finance.CupPoints.ToString();
    }

    public override void Reopen()
    {
        base.Reopen();

        GenerateMatchesShowed(_currentType, false);

        _cupPoints.text = GameManager.Instance._game._finance.CupPoints.ToString();
    }

    void GenerateMatchesShowed(EMCupType type, bool reload = true)
    {
        _currentType = type;
        _cupsShowed = new List<EMCup>();

        EMGameType gameType = GameManager.Instance._game.GetPlayerTeam()._data.game;

        if(type == EMCupType.NONE)
        {
            foreach (var c in GameManager.Instance._game._cup)
            {
                if (c.Const.game == gameType)
                    _cupsShowed.Add(c);
            }
        }
        else
        {
            foreach (var c in GameManager.Instance._game._cup)
            {
                LuaManager.CfgCup cfgCup = c.Const;
                if (c.Const.game == gameType && cfgCup.type == type)
                    _cupsShowed.Add(c);
            }
        }

        _cupsShowed.Sort(new CupShowedSort());

        if (reload)
            _scroll.Reload(_cupsShowed.Count);
        else
            _scroll.Refresh();
    }

    bool OnScrollUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _cupsShowed.Count)
            return false;

        item.GetComponent<UIChampionshipJourneyItem>().Show(_cupsShowed[index]);

        return true;
    }

    void OnToggleAllChanged(bool value)
    {
        if(value)
        {
            GenerateMatchesShowed(EMCupType.NONE);
        }
    }

    void OnToggleMiniChanged(bool value)
    {
        if (value)
        {
            GenerateMatchesShowed(EMCupType.MINI);
        }
    }

    void OnToggleAreaChanged(bool value)
    {
        if (value)
        {
            GenerateMatchesShowed(EMCupType.AREA);
        }
    }

    void OnToggleICChanged(bool value)
    {
        if (value)
        {
            GenerateMatchesShowed(EMCupType.IC);
        }
    }

    void OnToggleWorldChanged(bool value)
    {
        if (value)
        {
            GenerateMatchesShowed(EMCupType.WORLD);
        }
    }
}


public class CupShowedSort : IComparer<EMCup>
{
    public int Compare(EMCup x, EMCup y)
    {
        EMCup.EMCupHistoryDetail bestX = x.PlayerHistory._bestRank;
        EMCup.EMCupHistoryDetail bestY = y.PlayerHistory._bestRank;

        if (bestX != null && bestY != null)
        {
            if(bestX._rank != bestY._rank)
                return bestX._rank.CompareTo(bestY._rank);
            else
                return x.day.CompareTo(y.day);
        }
        else if(bestX != null && bestY == null)
        {
            return -1;
        }
        else if(bestX == null && bestY != null)
        {
            return 1;
        }
        else
        {
            return x.day.CompareTo(y.day);
        }
    }
}