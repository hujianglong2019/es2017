using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;

public class UICreateClubIcon : MonoBehaviour {

    public Button _btnRandom;
    public UIClubIcon _clubIcon;

    public Toggle _shape;
    [HideInInspector]
    public Toggle[] _shapes;

    public Toggle _texture;
    [HideInInspector]
    public Toggle[] _textures;

    public Toggle _icon;
    [HideInInspector]
    public Toggle[] _icons;
    public Button _btnLastIcons;
    public Button _btnNextIcons;

    public int _shapeCount;
    public int _textureCount;
    public int _logoCount;
    public int _logoCurrentGroup;


    public RectTransform _color1Group;
    [HideInInspector]
    public List<Toggle> _color1Toggle;

    public RectTransform _color2Group;
    [HideInInspector]
    public List<Toggle> _color2Toggle;

    public RectTransform _color3Group;
    [HideInInspector]
    public List<Toggle> _color3Toggle;

    [HideInInspector]
    public List<Color> _colors;

    protected int _kIndex;
    protected int _di2Index;
    protected int _logoIndex;

    protected int _diColor;
    protected int _di2Color;
    protected int _logoColor;

    void Awake()
    {
        //队徽随机
        _btnRandom.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, RandomCreateClubIcon);

        _shapeCount = LuaManager.Instance._clubIconShapeCount;
        _textureCount = LuaManager.Instance._clubIconTextureCount;
        _logoCount = LuaManager.Instance._clubIconLogoCount;


        //收集颜色
        _colors = LuaManager.Instance._clubIconColors;
       
        //color1
        BuildColor1(_color1Group, ref _color1Toggle, OnColor1);
        //color2
        BuildColor1(_color2Group, ref _color2Toggle, OnColor2);
        //color3
        BuildColor1(_color3Group, ref _color3Toggle, OnColor3);


        //外框
        RectTransform panel = _shape.GetComponent<RectTransform>();
        float w = panel.sizeDelta.x;
        float h = panel.sizeDelta.y;
        _shapes = new Toggle[_shapeCount];
        for (int i = 0; i < _shapeCount; i++)
        {
            Toggle t = Instantiate(_shape);
            RectTransform tt = t.GetComponent<RectTransform>();
            tt.SetParent(_shape.transform.parent, false);
            tt.localScale = Vector3.one;
            tt.sizeDelta = new Vector2(w, h);
            tt.anchoredPosition = new Vector2(panel.anchoredPosition.x + (w+5) * i, panel.anchoredPosition.y);
            _shapes[i] = t;

            _shapes[i].transform.GetChild(1).GetComponent<UIClubIcon>().ShowIconKuang(i+1);
            _shapes[i].gameObject.SetActive(true);
            _shapes[i].isOn = false;
            _shapes[i].onValueChanged.AddListener(OnShape);

        }


        //纹理
        panel = _texture.GetComponent<RectTransform>();
        w = panel.sizeDelta.x;
        h = panel.sizeDelta.y;
        _textures = new Toggle[10];
        for (int i=0;i<10;i++)
        {
            Toggle t = Instantiate(_texture);
            RectTransform tt = t.GetComponent<RectTransform>();
            tt.SetParent(_texture.transform.parent, false);
            tt.localScale = Vector3.one;
            tt.sizeDelta = new Vector2(w, h);
            tt.anchoredPosition = new Vector2(panel.anchoredPosition.x + w * i, panel.anchoredPosition.y);
            _textures[i] = t;

            if(i<_textureCount)
            {
                _textures[i].transform.GetChild(0).GetComponent<UIClubIcon>().ShowIconDi2(_kIndex,i + 1);
                _textures[i].gameObject.SetActive(true);
            }
            else
            {
                _textures[i].gameObject.SetActive(false);
            }

            t.isOn = false;
            t.onValueChanged.AddListener(OnTexture);
            
        }
        _texture.gameObject.SetActive(false);

        //icon
        panel = _icon.GetComponent<RectTransform>();
        w = panel.sizeDelta.x;
        h = panel.sizeDelta.y;
        _icons = new Toggle[10];
        for (int i = 0; i < 10; i++)
        {
            Toggle t = Instantiate(_icon);
            RectTransform tt = t.GetComponent<RectTransform>();
            tt.SetParent(_icon.transform.parent, false);
            tt.localScale = Vector3.one;
            tt.sizeDelta = new Vector2(w, h);
            tt.anchoredPosition = new Vector2(panel.anchoredPosition.x + w * i, panel.anchoredPosition.y);
            _icons[i] = t;
            t.isOn = false;
            t.onValueChanged.AddListener(OnIcon);
        }
        _icon.gameObject.SetActive(false);

        _btnLastIcons.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnLastIcons);
        _btnNextIcons.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnNextIcons);

        //生成队徽
        RandomCreateClubIcon();

    }

    void OnEnable()
    {
        _logoCurrentGroup = 0;
        for (int i = 0; i < 10; i++)
        {
            int index = _logoCurrentGroup * 10 + i;
            if(index<_logoCount)
            {
                _icons[i].transform.GetChild(0).GetComponent<UIClubIcon>().ShowLogo(index + 1);
                _icons[i].gameObject.SetActive(true);
            }
            else
            {
                _icons[i].gameObject.SetActive(false);
            }
        }

        _btnLastIcons.interactable = false;

        if(_logoCount > 10)
            _btnNextIcons.interactable = true;

        RandomCreateClubIcon();
    }

    public string GetFiugre()
    {
       string figure = _kIndex.ToString() + "_" + _di2Index.ToString() + "_" + _diColor.ToString() + "_" + _di2Color.ToString() + "_" + _logoIndex.ToString() + "_" + _logoColor.ToString();
       return figure;
    }

    void RandomCreateClubIcon()
    {
        foreach(var s in _shapes)
        {
            s.isOn = false;
        }

        foreach (var s in _textures)
        {
            s.isOn = false;
        }

        foreach (var s in _icons)
        {
            s.isOn = false;
        }

        foreach (var s in _color1Toggle)
        {
            s.isOn = false;
        }


        foreach (var s in _color2Toggle)
        {
            s.isOn = false;
        }

        foreach (var s in _color3Toggle)
        {
            s.isOn = false;
        }

        _kIndex = UnityEngine.Random.Range(0,_shapeCount) + 1;
        _di2Index = UnityEngine.Random.Range(0, _textureCount) + 1;
        _logoIndex = UnityEngine.Random.Range(_logoCurrentGroup*10, _logoCount) + 1;
        _diColor = UnityEngine.Random.Range(0, _colors.Count);
        _di2Color = UnityEngine.Random.Range(0, _colors.Count);
        _logoColor = UnityEngine.Random.Range(0, _colors.Count);
        _clubIcon.ShowIcon(_kIndex, _colors[_diColor], _di2Index, _colors[_di2Color], _logoIndex, _colors[_logoColor]);

        _shapes[_kIndex-1].isOn = true;
        _textures[_di2Index - 1].isOn = true;
        _icons[(_logoIndex - 1)%10].isOn = true;

        _color1Toggle[_diColor].isOn = true;
        _color2Toggle[_di2Color].isOn = true;
        _color3Toggle[_logoColor].isOn = true;
    }

    void OnLastIcons()
    {
        if(_logoCurrentGroup>0)
        {
            _logoCurrentGroup--;

            _icons[0].isOn = true;
            for (int i = 1; i < 10; i++)
            {
                _icons[i].isOn = false;
            }

            for (int i = 0; i < 10; i++)
            {
                int index = _logoCurrentGroup * 10 + i;
                if (index < _logoCount)
                {
                    _icons[i].transform.GetChild(0).GetComponent<UIClubIcon>().ShowLogo(index + 1);
                    _icons[i].gameObject.SetActive(true);
                }
                else
                {
                    _icons[i].gameObject.SetActive(false);
                }
            }
        }


        if (_logoCurrentGroup <= 0)
            _btnLastIcons.interactable = false;

        if (_logoCurrentGroup < _logoCount / 10)
            _btnNextIcons.interactable = true;

    }

    void OnNextIcons()
    {
        if (_logoCurrentGroup < _logoCount/10)
        {
            _logoCurrentGroup++;

            _icons[0].isOn = true;
            for (int i = 1; i < 10; i++)
            {
                _icons[i].isOn = false;
            }

            for (int i = 0; i < 10; i++)
            {
                int index = _logoCurrentGroup * 10 + i;
                if (index < _logoCount)
                {
                    _icons[i].transform.GetChild(0).GetComponent<UIClubIcon>().ShowLogo(index + 1);
                    _icons[i].gameObject.SetActive(true);
                }
                else
                {
                    _icons[i].gameObject.SetActive(false);
                }
            }
        }

        if(_logoCurrentGroup>0)
            _btnLastIcons.interactable = true;

        if (_logoCurrentGroup >= _logoCount / 10)
            _btnNextIcons.interactable = false;
    }

    void BuildColor1(RectTransform colorGroup, ref List<Toggle> colorToggles ,UnityEngine.Events.UnityAction<bool> OnEvent)
    {
        //color1
        RectTransform colorPanel = colorGroup.transform.GetChild(0).GetComponent<RectTransform>();
        for (int i = 1; i < 17; i++)
        {
            RectTransform t = Instantiate(colorPanel);
            t.SetParent(colorPanel.transform.parent, false);
            t.localScale = Vector3.one;
            t.sizeDelta = new Vector2(colorPanel.sizeDelta.x, colorPanel.sizeDelta.y);
            t.anchoredPosition = new Vector2(colorPanel.anchoredPosition.x + (colorPanel.sizeDelta.x + 4) * i, colorPanel.anchoredPosition.y);
        }

        colorToggles = new List<Toggle>();
        int cIndex = 0;
        for (int i = 0; i < colorGroup.childCount; i++)
        {
            colorPanel = colorGroup.transform.GetChild(i).GetComponent<RectTransform>();
            for (int j = 0; j < colorPanel.childCount; j++)
            {
                Toggle t = colorPanel.GetChild(j).GetComponent<Toggle>();

                Image c = colorPanel.GetChild(j).transform.GetChild(0).gameObject.GetComponent<Image>();
                if (c is Image)
                {
                    colorPanel.GetChild(j).transform.name = cIndex.ToString();

                    if (cIndex < _colors.Count)
                    {
                        int d1 = cIndex % colorPanel.childCount;//0- colorPanel.childCount-1 行
                        int d2 = cIndex / colorPanel.childCount;//列

                        c.color = _colors[d1*17 + d2];
                        colorPanel.GetChild(j).gameObject.SetActive(true);
                        cIndex++;
                        t.onValueChanged.AddListener(OnEvent);
                        colorToggles.Add(t);
                    }
                    else
                    {
                        colorPanel.GetChild(j).gameObject.SetActive(false);
                    }
                }
            }
        }

    }

    void OnColor1(bool s)
    {
        for (int i = 0; i < _color1Toggle.Count; i++)
        {
            if (_color1Toggle[i].isOn)
            {
                _diColor = int.Parse(_color1Toggle[i].name);
                int d1 = _diColor % 4;//0- 3行
                int d2 = _diColor / 4;//列
                _diColor = d1 * 17 + d2;
                _clubIcon.ShowIcon(_kIndex,_colors[_diColor], _di2Index, _colors[_di2Color], _logoIndex, _colors[_logoColor]);
            }
        }
    }

    void OnColor2(bool s)
    {
        for (int i = 0; i < _color2Toggle.Count; i++)
        {
            if (_color2Toggle[i].isOn)
            {
                _di2Color = int.Parse(_color2Toggle[i].name);
                int d1 = _di2Color % 4;//0- 3行
                int d2 = _di2Color / 4;//列
                _di2Color = d1 * 17 + d2;

                _clubIcon.ShowIcon(_kIndex, _colors[_diColor], _di2Index, _colors[_di2Color], _logoIndex, _colors[_logoColor]);
            }
        }
    }

    void OnColor3(bool s)
    {
        for (int i = 0; i < _color3Toggle.Count; i++)
        {
            if (_color3Toggle[i].isOn)
            {
                _logoColor = int.Parse(_color3Toggle[i].name);
                int d1 = _logoColor % 4;//0- 3行
                int d2 = _logoColor / 4;//列
                _logoColor = d1 * 17 + d2;

                _clubIcon.ShowIcon(_kIndex, _colors[_diColor], _di2Index, _colors[_di2Color], _logoIndex, _colors[_logoColor]);
            }
        }
    }

    void OnIcon(bool s)
    {
        for (int i = 0; i < _icons.Length; i++)
        {
            if (_icons[i].isOn)
            {
                _logoIndex = _logoCurrentGroup * 10 + i + 1;
                _clubIcon.ShowIcon(_kIndex, _colors[_diColor], _di2Index, _colors[_di2Color], _logoIndex, _colors[_logoColor]);
            }
        }
    }

    void OnTexture(bool s)
    {
        for(int i=0;i <_textures.Length;i++)
        {
            if(_textures[i].isOn)
            {
                _di2Index = i + 1;
                _clubIcon.ShowIconDi2(_kIndex, _di2Index);
            }
        }
    }

    void OnShape(bool s)
    {
        for (int i = 0; i < _shapes.Length; i++)
        {
            if (_shapes[i].isOn)
            {
                _kIndex = i + 1;
                _clubIcon.ShowIconKuang(_kIndex);

                for(int j=0;j<_textures.Length;j++)
                {
                    if(j<_textureCount)
                    {
                        _textures[j].transform.GetChild(0).GetComponent<UIClubIcon>().ShowIconDi2(_kIndex, j + 1);
                        _textures[j].gameObject.SetActive(true);
                    }
                    else _textures[j].gameObject.SetActive(false);
                }
            }
        }
    }

}
