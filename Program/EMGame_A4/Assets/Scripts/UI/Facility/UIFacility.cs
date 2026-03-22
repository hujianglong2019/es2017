using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using XL.Game.Language;

public class UIFacility : UIBase
{
    public static int MaxLevel { get { return 5; } }
    public static int MaxHomeLevel { get { return 3; } }

    public UIFacilityNavBar _navBar;

    public List<UIFacilityInfoBase> _panelPrefabs;

    protected Dictionary<int, UIFacilityInfoBase> _infoPanels;

    protected UICenter _center;

    public UIFacilityInfoBase _activePanel { get; private set; }

    public UITutorialSequence _tutorialSequence;
    private bool _init = false;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
    }

    public void OpenRoomPanel(int roomId, bool resetSelect = false, int tabIndex = 0)
    {
        foreach (var item in _infoPanels)
        {
            if(item.Value.gameObject.activeSelf)
            {
                item.Value.gameObject.SetActive(false);
            }
        }

        if (_infoPanels.ContainsKey(roomId))
        {
            _activePanel = _infoPanels[roomId];
            _infoPanels[roomId].Show();
            if(tabIndex > 0 && _center._tabsName.Length >= tabIndex + 1)
            {
                _center.ShowView(tabIndex);
            }
            if (resetSelect)
            {
                for (int i = 0; i < _navBar._scroll._items.Count; i++)
                {
                    if (_navBar._scroll._items[i].name.Equals(roomId.ToString()))
                    {
                        _navBar._scroll._items[i].GetComponent<UIFacilityNavItem>().SetSelect(true);
                    }
                    else
                    {
                        _navBar._scroll._items[i].GetComponent<UIFacilityNavItem>().SetSelect(false);
                    }
                }
            }
        }
        else
            Utility.LogError("no availiable room panel !!!");
    }

    public void ResetCenter(string title, string[] tabsName, RectTransform[] tabsView, UnityAction[] events)
    {
        _center._title.ShowText(title);

        _center._tabsName = tabsName;
        _center._tabsView = tabsView;

        _center.ShowTime(false);

        for (int i = 0; i < events.Length; i++)
        {
            _center._tabs[i].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, events[i]);
        }
        for (int i = events.Length; i < _center._tabs.Count; i++)
        {
            _center._tabs[i].gameObject.SetActive(false);
        }

        if(events.Length > 0)
            _center.ShowView(0);
    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.Facility, UIManager.CanvasType.normal);
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if(_activePanel!=null)
            _activePanel.Close();
    }

    public override void Open(params object[] argument)
    {
        if(!_init)
        {
            _infoPanels = new Dictionary<int, UIFacilityInfoBase>();

            for (int i = 0; i < _panelPrefabs.Count; i++)
            {
                UIFacilityInfoBase panel = (Instantiate(_panelPrefabs[i].gameObject) as GameObject).GetComponent<UIFacilityInfoBase>();
                panel.transform.SetParent(transform);
                panel.transform.SetAsLastSibling();
                panel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -27.788f);
                panel.transform.localScale = Vector3.one;
                panel._facility = this;
                _infoPanels.Add((int)panel._type, panel);
            }

            //UIFacilityInfoBase[] panels = GetComponentsInChildren<UIFacilityInfoBase>();
            //for (int i = 0; i < panels.Length; i++)
            //{
            //    _infoPanels.Add((int)panels[i]._type, panels[i]);
            //}

            OpenRoomPanel((int)EMRoomType.Home, true); //打开home页
            _init = true;
        }

        if(argument.Length > 0)
        {
            if(argument[0] is bool && (bool)argument[0])
            {
                if (LuaManager.Instance.CanHomeLevelUp())
                    OpenRoomPanel((int)EMRoomType.Home, true);
                else
                {
                    foreach (var item in GameManager.Instance._game._roomLevel)
                    {
                        if (item.Key == (int)EMRoomType.Home)
                            continue;
                        if (LuaManager.Instance.GetRoomIsAvailable(item.Key) && item.Value < UIFacility.MaxLevel)
                        {
                            OpenRoomPanel(item.Key, true);
                            break;
                        }
                    }
                }
            }
        }

        _navBar.Show();
        _activePanel.Refresh();

        base.Open(argument);

        if (_tutorialSequence == null)
        {
            Transform tutorial = this.transform.Find("Tutorial");
            if (tutorial != null)
            {
                _tutorialSequence = tutorial.GetComponent<UITutorialSequence>();
            }
        }

        if (_tutorialSequence != null)
            _tutorialSequence.StartTutorial(this.gameObject, this._canvasType);
    }

    public override void Reopen()
    {
        base.Reopen();

        _navBar.Refresh();
        _activePanel.Refresh();
    }
}
