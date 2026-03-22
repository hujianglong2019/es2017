using UnityEngine;
using UnityEngine.UI;
using System;

public class GameException : SingletonMonoBehaviour<GameException>
{
    public GameObject _exceptionDialog;
    [HideInInspector]
    public Text _title;
    [HideInInspector]
    public Text _content;

    [HideInInspector]
    public Button _btnOK;
    public Text _btnOK_Text;

    private Action _callback;

    protected override void Awake()
    {
        base.Awake();
        _title = _exceptionDialog.transform.Find("Msg/Text_Title").gameObject.GetComponent<Text>();
        _content = _exceptionDialog.transform.Find("Msg/Text_Content").gameObject.GetComponent<Text>();
        _btnOK  = _exceptionDialog.transform.Find("Msg/Btn_OK").gameObject.GetComponent<Button>();
        _btnOK_Text = _exceptionDialog.transform.Find("Msg/Btn_OK/Text").gameObject.GetComponent<Text>();
        _btnOK.onClick.AddListener(delegate() { OnClickOK(); });
        _exceptionDialog.SetActive(false);
    }

    public void ShowException(string title,string content, string btName,Action callback)
    {
        _title.text = title;
        _content.text = content;
        _callback = callback;
        _exceptionDialog.SetActive(true);
        _btnOK_Text.text = btName;
        this.transform.SetAsLastSibling();
    }

    void OnClickOK()
    {
        if (_callback!=null)
        {
            _callback();
        }
        _exceptionDialog.SetActive(false);

    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        _btnOK.onClick.RemoveAllListeners();
    }
}
