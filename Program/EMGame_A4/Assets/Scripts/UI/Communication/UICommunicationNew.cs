using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UICommunicationNew : UIBase
{
    public GameObject _tradePanel, _trainPanel;
    public UIScrollView2 _scrollTrade;
    public UIContentResize _resizeTrain;
    public List<UICommunicationNewTrainItem> _trainItems;
    public GameObject _tradeEmpty, _trainDoingEmpty, _trainWaitingEmpty;

    protected UICenter _center;

    private List<EMCommunication.CommunicationTrade> _tradeData;

    protected override void Awake()
    {
        base.Awake();

        _scrollTrade.Init(new UIScrollView2.ItemUpdateDeleget(OnTradeScrollUpdate));

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.COMMUNICATION.COMMUNICATION");

        _center._tabsName = new string[2];
        _center._tabsName[0] = "STRINGS.UI.COMMUNICATION.TRADE";
        _center._tabsName[1] = "STRINGS.UI.COMMUNICATION.TRAIN";

        _center._tabsView = new RectTransform[2];
        _center._tabsView[0] = _tradePanel.GetComponent<RectTransform>();
        _center._tabsView[1] = _trainPanel.GetComponent<RectTransform>();

        _center.ShowTime(false);

        _center._tabs[0].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickTrade);
        _center._tabs[1].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickTrain);
    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.CommunicationNew, UIManager.CanvasType.normal);
    }

    public void OnClickTrade()
    {

    }

    public void OnClickTrain()
    {

    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        Show();
    }

    public override void Reopen()
    {
        base.Reopen();
        Show();
    }

    bool OnTradeScrollUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _tradeData.Count)
            return false;

        UICommunicationNewTradeItem tradeItem = item.GetComponent<UICommunicationNewTradeItem>();
        tradeItem.Show(_tradeData[index]);
        tradeItem.ShowRed(!_tradeData[index]._beRead);

        return true;
    }

    void Show()
    {
        //商谈
        _tradeData = new List<EMCommunication.CommunicationTrade>();
        for (int i = GameManager.Instance._game.Communication._trades.Count - 1; i >= 0; i--)
        {
            if (GameManager.Instance._game.Communication._trades[i]._state == EMCommunication.CommunicationTradeState.Waiting)
                _tradeData.Add(GameManager.Instance._game.Communication._trades[i]);
        }
        _scrollTrade.Reload(_tradeData.Count);

        Utility.SetActive(_tradeEmpty, _tradeData.Count <= 0);

        //集训
        List<EMCommunication.CommunicationTrain> trainData = new List<EMCommunication.CommunicationTrain>();
        List<EMCommunication.CommunicationTrain> doingTrain = new List<EMCommunication.CommunicationTrain>();
        for (int i = GameManager.Instance._game.Communication._trains.Count - 1; i >= 0; i --)
        {
            if (GameManager.Instance._game.Communication._trains[i]._state == EMCommunication.CommunicationTrainState.Doing)
                doingTrain.Add(GameManager.Instance._game.Communication._trains[i]);
            else if (GameManager.Instance._game.Communication._trains[i]._state == EMCommunication.CommunicationTrainState.Waiting)
                trainData.Add(GameManager.Instance._game.Communication._trains[i]);
        }

        Utility.SetActive(_trainDoingEmpty, doingTrain.Count <= 0);
        Utility.SetActive(_trainWaitingEmpty, trainData.Count <= 0);

        for (int i = 0; i < doingTrain.Count; i++)
        {
            if (i >= _trainItems.Count)
            {
                GetTrainItem();
            }

            _trainItems[i].transform.SetSiblingIndex(2 + i);

            _trainItems[i].gameObject.SetActive(true);
            _trainItems[i].Show(doingTrain[i]);
        }
        
        for (int i = 0; i < trainData.Count; i++)
        {
            int index = i + doingTrain.Count;
            if (index >= _trainItems.Count)
            {
                GetTrainItem();
            }

            _trainItems[index].transform.SetSiblingIndex(4 + index);

            _trainItems[index].gameObject.SetActive(true);
            _trainItems[index].Show(trainData[i]);
            _trainItems[index].ShowRed(!trainData[i]._beRead);
        }
        for (int i = trainData.Count + doingTrain.Count; i < _trainItems.Count; i++)
        {
            _trainItems[i].gameObject.SetActive(false);
        }

        _resizeTrain.Init();
    }

    UICommunicationNewTrainItem GetTrainItem()
    {
        RectTransform template = _trainItems[0].GetComponent<RectTransform>();
        UICommunicationNewTrainItem item = Instantiate(_trainItems[0]);
        item.transform.SetParent(template.parent);
        item.transform.localScale = Vector3.one;
        item.transform.localPosition = Vector3.zero;
        _trainItems.Add(item);

        return item;
    }
}
