using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;

public enum UIDialogBtnStat
{
    ok,
    cancel,
    ok_cancel,
}
    

public class UIDialog : UIBase {

    public delegate void UIDialogCallBack(UIDialogBtnStat stat);

    protected UIDialogCallBack _callback;

    public Text _title;
    public Text _content;
    public Button _btnCancel;
    public Button _btnConfirm;
    public GameObject _line;

    public float _dx;

    public Animation _animation;

    protected override void Awake()
    {
        base.Awake();

        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickCancel);
        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickConfirm);

        //GameObject bg = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UIBlack") as GameObject);
        //bg.GetComponent<RectTransform>().SetParent(GetComponent<RectTransform>());
        //bg.GetComponent<RectTransform>().SetAsFirstSibling();
        _dx = _btnCancel.GetComponent<RectTransform>().anchoredPosition.x;
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        string t1 = argument[0] as string;
        string t2 = argument[1] as string;
        UIDialogBtnStat t3 = (UIDialogBtnStat)Enum.Parse(typeof(UIDialogBtnStat), argument[2].ToString());
        UIDialogCallBack t4 = argument[3] as UIDialogCallBack;
        Show(t1,t2,t3,t4);
    }

    void Show(string title,string content, UIDialogBtnStat stat,UIDialogCallBack callBack)
    {
        if(null != _animation)
            _animation.Play();

        _callback = callBack;

        if(_title!=null)
            _title.ShowText(title);

        _line.SetActive(!string.IsNullOrEmpty(title));

        if(_content!=null)
            _content.ShowText(content);  
        
        if(stat== UIDialogBtnStat.ok_cancel)
        {
            _btnCancel.gameObject.SetActive(true);
            _btnConfirm.gameObject.SetActive(true);

            _btnCancel.GetComponent<RectTransform>().anchoredPosition = new Vector2(_dx, 0);
            _btnConfirm.GetComponent<RectTransform>().anchoredPosition = new Vector2(-_dx, 0);
        }  
        else if(stat == UIDialogBtnStat.ok)
        {
            _btnCancel.gameObject.SetActive(false);
            _btnConfirm.gameObject.SetActive(true);
            _btnConfirm.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
        }
        else if (stat == UIDialogBtnStat.cancel)
        {
            _btnCancel.gameObject.SetActive(true);
            _btnConfirm.gameObject.SetActive(false);
            _btnCancel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
        }
    }

    public void OnClickConfirm()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.Dialog, this._canvasType);

        if (_callback != null)
            _callback(UIDialogBtnStat.ok);
    }

    public void OnClickCancel()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.Dialog, this._canvasType);

        if (_callback != null)
            _callback(UIDialogBtnStat.cancel);
    }
}
