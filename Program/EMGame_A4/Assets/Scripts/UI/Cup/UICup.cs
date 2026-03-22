using UnityEngine;
using System.Collections;

public class UICup : UIBase
{
    public UICupOverView _overView;
    public UICupSchedule _schedule;

    protected int _id;
    public int id { get { return _id; } }

    protected UICenter _center;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.CHAMPION.CUP");

        _center._tabsName = new string[2];
        _center._tabsName[0] = "STRINGS.UI.CHAMPION.OVERVIEW";
        _center._tabsName[1] = "STRINGS.UI.CHAMPION.SCHEDULE";
        //_center._tabsName[2] = "word.rank";

        _center._tabsView = new RectTransform[2];
        _center._tabsView[0] = _overView.GetComponent<RectTransform>();
        _center._tabsView[1] = _schedule.GetComponent<RectTransform>();
        //_center._tabsView[2] = _rank.GetComponent<RectTransform>();

        _center.ShowTime(false);

        _center._tabs[0].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OverView);
        _center._tabs[1].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Schedule);
        //_center._tabs[2].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Rank);
    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.Cup, UIManager.CanvasType.normal);
    }

    void OverView()
    {
        _overView.Show();
    }

    void Schedule()
    {
        _schedule.Show();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _id = (int)argument[0];

        _center.ShowView(0);
        OverView();
    }

    public override void Reopen()
    {
        base.Reopen();
        if (_overView.gameObject.activeSelf)
        {
            OverView();
        }
        else if (_schedule.gameObject.activeSelf)
        {
            Schedule();
        }
    }
}
