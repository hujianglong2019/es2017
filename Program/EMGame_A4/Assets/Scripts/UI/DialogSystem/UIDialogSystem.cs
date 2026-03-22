using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

 
public class UIDialogSystem : UIBase {

    public Button _btnConfirm;
    public UIDialogSystemSentItem _sentItem;

    private List<UIDialogSystemSentItem> _sentItems;
    private List<UIDialogSystemSentItem> _sentItemsShow;
    private EMDialogData _dialogData;
    private EMDialogEvent _dialogEvent;

    protected override void Awake()
    {
        base.Awake();
        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickConfirm);

        //GameObject bg = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UIBlack") as GameObject);
        //bg.GetComponent<RectTransform>().SetParent(GetComponent<RectTransform>());
        //bg.GetComponent<RectTransform>().SetAsFirstSibling();

        _sentItem.gameObject.SetActive(false);
        _sentItems = new List<UIDialogSystemSentItem>();

        _btnConfirm.gameObject.SetActive(false);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _btnConfirm.gameObject.SetActive(false);

        foreach (var sent in _sentItems)
        {
            Utility.SetActive(sent.gameObject, false);
        }
        _sentItemsShow = new List<UIDialogSystemSentItem>();

        _dialogEvent = (EMDialogEvent)argument[0];

        _dialogData = GameManager.Instance._dialogSystem.GetDialog(_dialogEvent.type);

        if (_dialogData == null)
            return;

        _dialogData.personId = _dialogEvent.senderID;

        _dialogData.Init(_dialogEvent.emotionEventID);

        foreach (var t in _dialogData.allSents)
        {
            if (t.Value.personId != 0)
            {
                t.Value.personId = _dialogEvent.senderID;
            }

            t.Value.Init(_dialogData);
        }
   
        StartDialog();
    }

    public void OnClickConfirm()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.DialogSystem, this._canvasType);
        UIManager.Instance.RefreshActiveUI();
    }

    void StartDialog()
    {
        EMDialogSent sent = _dialogData.allSents[_dialogData.startSentsId[0]];
        UIDialogSystemSentItem sentItem = GetSentItem();
        sentItem.ShowSent(sent);
        sentItem.OnShowMsgEnd = OnShowMsgEnd;
    }

    void OnShowMsgEnd(EMDialogSent sent)
    {
        if (sent.nextSent == null || sent.nextSent.Count <= 0)
        {
            OnDialogEnd();
            return;
        }

        EMDialogSent sent2 = _dialogData.allSents[sent.nextSent[sent.selectOption]];
        UIDialogSystemSentItem sentItem = GetSentItem();
        sentItem.ShowSent(sent2);
        sentItem.OnShowMsgEnd = OnShowMsgEnd;
    }

    /// <summary>
    /// 对话结束
    /// </summary>
    /// <returns> </returns>
    void OnDialogEnd()
    {
        _dialogEvent.EndDialog(_dialogData);
        _btnConfirm.gameObject.SetActive(true);
        GameManager.Instance._game._dialogEventManager.RemoveDialogEvent(_dialogEvent);
    }

    UIDialogSystemSentItem GetSentItem()
    {
        UIDialogSystemSentItem item = null;
        for (int i=0;i< _sentItems.Count;i++)
        {
            if(!_sentItems[i].gameObject.activeSelf)
            {
                item = _sentItems[i];
                break;
            }
        }

        if(item==null)
        {
            item = GameObject.Instantiate(_sentItem);
            item.transform.SetParent(_sentItem.transform.parent);
            item.transform.localScale = _sentItem.transform.localScale;
            item.GetComponent<RectTransform>().anchoredPosition = _sentItem.GetComponent<RectTransform>().anchoredPosition;

            if(_sentItemsShow.Count>0)
            {
                Vector2 anchored = _sentItemsShow[_sentItemsShow.Count - 1].GetComponent<RectTransform>().anchoredPosition;
                Vector2 rect = _sentItemsShow[_sentItemsShow.Count - 1].GetComponent<RectTransform>().sizeDelta;
                item.GetComponent<RectTransform>().anchoredPosition = new Vector2(anchored.x, anchored.y - rect.y);
            }
        }

        _sentItems.Add(item);
        _sentItemsShow.Add(item);
        return item;
    }

}
