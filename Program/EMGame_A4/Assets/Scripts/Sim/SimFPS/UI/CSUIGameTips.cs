using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

 
public class CSUIGameTips : MonoBehaviour  {

    public Animation _ani;
    public Text _text;

    void Awake()
    {
        _ani = GetComponent<Animation>();
        _text = GetComponent<Text>();
    }
  
    void OnEnable()
    {
        if(_ani!=null)
        {
            _ani.Rewind("fpsSimTip");
            _ani.Play("fpsSimTip");
        }
    }

    void Update()
    {
        _text.SetAllDirty();
        _text.color = _text.color;
    }

  
}
