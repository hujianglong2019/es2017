using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerScreenEffect : UICareerBase
{
    public enum EffectType
    {
        Out,
        In
    }

    public GameObject _in, _out;
    public RawImage _outImage;
    public Image _inImage;

    public float _fadeInTime = 0.8f;
    public float _fadeOutTime = 0.8f;

    public delegate void OnEffectEnd();
    protected OnEffectEnd _onEffectEnd;

    protected EffectType _type;
    protected float _timer;
    protected Material _outMat;
    protected RenderTexture rt;

    protected override void Awake()
    {
        base.Awake();

        _outMat = _outImage.material;

        rt = new RenderTexture(Screen.width, Screen.height, 0);
    }

    protected override void Update()
    {
        base.Update();

        _timer += Time.deltaTime;
        if (_type == EffectType.In)
        {
            _inImage.color = new Color(0, 0, 0, 1 - _timer / _fadeInTime);
            if(_timer >= _fadeInTime)
            {
                FinishEffect();
            }
        }
        else
        {
            _outMat.SetFloat("_Radius", 1 - _timer / _fadeOutTime);
            if (_timer >= _fadeOutTime)
            {
                FinishEffect();
            }
        }
    }

    void FinishEffect()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerScreeEffect, UIManager.CanvasType.normal);
        if (null != _onEffectEnd)
            _onEffectEnd();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _type = (EffectType)argument[0];

        if (argument.Length > 1)
            _onEffectEnd = (OnEffectEnd)argument[1];
        else
            _onEffectEnd = null;

        _timer = 0;

        if (_type == EffectType.In)
        {
            Utility.SetActive(_in, true);
            Utility.SetActive(_out, false);

            _inImage.color = Color.black;
        }
        else
        {
            Utility.SetActive(_in, false);
            Utility.SetActive(_out, true);

            EMCareerGameRender.Instance._camera.targetTexture = rt;//拿到目标渲染纹理
            EMCareerGameRender.Instance._camera.Render();
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(rt.width, rt.height);//新建纹理存储渲染纹理
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);//把渲染纹理的像素给Texture2D,才能在项目里面使用
            tex.Apply();//记得应用一下，不然很蛋疼
            EMCareerGameRender.Instance._camera.targetTexture = null;

            _outImage.texture = tex;
            _outMat.SetFloat("_Radius", 1);
        }
    }

    protected override void ShowBottomBar()
    {
    }

    protected override void HideBottomBar()
    {
    }
}
