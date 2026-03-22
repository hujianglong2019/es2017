using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

using System.Collections;
using System.Collections.Generic;

public class UIBlackScreenSubtitle : UIBase {

    public Text _contentText;
    public Button _btnNext;
    public UnityAction OnClose;

    private List<string> _words;
    private int _showIndex;

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _words = argument[0] as List<string>;
        if (argument.Length >= 2)
            OnClose = argument[1] as UnityAction;

        _showIndex = 0;
        StartCoroutine("ShowWords");
    }

    IEnumerator ShowWords()
    {
        while(_showIndex < _words.Count)
        {
            _contentText.text = _words[_showIndex];
            yield return new WaitForSeconds(1);
        }

        ToClose();
    }

    void ToClose()
    {
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);

        if (OnClose != null)
            OnClose();
    }
}
