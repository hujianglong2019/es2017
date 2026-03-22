using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;

public class UICareerResultValue : MonoBehaviour
{
    public Text _title, _value;
    private Tweener _hideTween;
    private Action _callback;

    public void Show(string title, string value, Action callback)
    {
        _callback = callback;
        _title.text = title;
        _value.text = value;
        Utility.SetActive(this.gameObject, true);
        _hideTween = this.GetComponent<CanvasGroup>().DOFade(1, 0.5F).SetDelay(1F).OnComplete(
                delegate {
                    Utility.SetActive(this.gameObject, false);
                    Utility.SetActive(this.transform.parent.gameObject, false);
                    if (_callback != null)
                    _callback();
                }
            );
    }
}
