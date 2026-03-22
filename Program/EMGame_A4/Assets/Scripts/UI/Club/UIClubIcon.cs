using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using TMPro;

public class UIClubIcon : MonoBehaviour {

    public Image _kuang;
    public Image _di;
    public Image _di2;
    public Image _logo;
    public Text _name;
    public TMPro.TextMeshProUGUI _textMeshName;

    protected int _kIndex;
    protected int _di2Index;
    protected int _logoIndex;

    protected Color _diColor;
    protected Color _di2Color;
    protected Color _logoColor;


    public void ShowCompetitionLogo(string atlas = "UICompetitionLogo/cpIcon", string name = "cpIcon")
    {
        _kuang.gameObject.SetActive(false);
        _di.gameObject.SetActive(true);
        _di2.gameObject.SetActive(false);
        _logo.gameObject.SetActive(true);

        _di.sprite = null;
        _di.color = Color.black;

        _logo.color = Color.white;
        _logo.sprite = ResourceManager.FindSprite(atlas,name);
    }

    public void ShowUnknowIcon()
    {
        _kuang.gameObject.SetActive(false);
        _di.gameObject.SetActive(true);
        _di2.gameObject.SetActive(false);
        _logo.gameObject.SetActive(true);

        _di.sprite = null;
        _di.color = Color.black;

        _logo.color = Color.white;
        _logo.sprite = null;//可以显示一个问号
    }

    public void ShowIcon(EMClub club)
    {
        if(null == club)
        {
            gameObject.SetActive(false);
            return;
        }

        if (null != club._icon)
            ShowIcon(club._icon);
        else if(!string.IsNullOrEmpty(club._data.figure))
            ShowIcon(club._data.figure);

        if (_name != null)
            _name.text = club._data.name;

        if(_textMeshName != null)
        {
            _textMeshName.text = "<link=\"ai_club:" + club._data.id.ToString() + "\">" + club._data.name + "</link>";
        }

        gameObject.SetActive(true);
    }

    public void ShowIcon(Sprite sp)
    {
        ShowIconTexture2D(sp);
    }

    public void ShowIcon(string fiuger)
    {
        if(fiuger.Contains(".png"))
        {
            ShowIconTexture2D(fiuger);
        }
        else
        {
            //shape - texture - c1 - c2 - logo - c3
            List<Color> _colors = LuaManager.Instance._clubIconColors;
            string[] n = fiuger.Split('_');
            ShowIcon(int.Parse(n[0]), _colors[int.Parse(n[2])], int.Parse(n[1]), _colors[int.Parse(n[3])], int.Parse(n[4]), _colors[int.Parse(n[5])]);
        }
    }

    public void ShowIcon(int k,Color di1Color, int di2,Color di2Color,int logo ,Color logoColor)
    {
        _kIndex = k;
        _di2Index = di2;
        _logoIndex = logo;
        _diColor = di1Color;
        _di2Color = di2Color;
        _logoColor = logoColor;

        ShowIcon();
        ShowColor();
    }

    public void ShowIconKuang(int k)
    {
        _kIndex = k;
        ShowIcon();
    }

    public void ShowIconDi2(int k,int d2)
    {
        _kIndex = k;
        _di2Index = d2;
        ShowIcon();
    }

    public void ShowLogo(int logoIndex)
    {
        _logoIndex = logoIndex;
        ShowIcon();

        _kuang.gameObject.SetActive(false);
        _di2.gameObject.SetActive(false);
        _logo.gameObject.SetActive(true);
    }


    void ShowIconTexture2D(string name)
    {
        _di.gameObject.SetActive(true);
        _di.color = Color.white;
        _kuang.gameObject.SetActive(false);
        _di2.gameObject.SetActive(false);
        _logo.gameObject.SetActive(false);

        Sprite sp = ResourceManager.GetClubLogo(name);
        if (sp != null)
            _di.sprite = sp;
    }

    void ShowIconTexture2D(Sprite sp)
    {
        _di.gameObject.SetActive(true);
        _di.color = Color.white;
        _kuang.gameObject.SetActive(false);
        _di2.gameObject.SetActive(false);
        _logo.gameObject.SetActive(false);

        _di.sprite = sp;
    }

    void ShowIcon()
    {
        string kuang = "clubicon_kuang" + _kIndex.ToString();
        string kuangd1 = "clubicon_kuang" + _kIndex.ToString() + "_di1";
        string kuangd2 = "clubicon_kuang" + _kIndex.ToString() + "_di2_" + _di2Index.ToString();
        string logostr = "clubicon_logo" + _logoIndex.ToString();

        _kuang.sprite = ResourceManager.FindSprite("UI/UIClubLogo/" + kuang, kuang);
        _di.sprite = ResourceManager.FindSprite("UI/UIClubLogo/" + kuangd1, kuangd1);
        _di2.sprite = ResourceManager.FindSprite("UI/UIClubLogo/" + kuangd2, kuangd2);
        _logo.sprite = ResourceManager.FindSprite("UI/UIClubLogo/" + logostr, logostr);

        _kuang.gameObject.SetActive(true);
        _di.gameObject.SetActive(true);
        _di2.gameObject.SetActive(true);
        _logo.gameObject.SetActive(true);
    }

    void ShowColor()
    {
        _kuang.color = Color.white;
        _di.color = _diColor;
        _di2.color = _di2Color;
        _logo.color = _logoColor;
    }

    public static string GetRandomIcon()
    {
        int shapeCount = LuaManager.Instance._clubIconShapeCount;
        int textureCount = LuaManager.Instance._clubIconTextureCount;
        int logoCount = LuaManager.Instance._clubIconLogoCount;

        int colorCount = LuaManager.Instance._clubIconColors.Count;

        int color1Index = UnityEngine.Random.Range(0, colorCount);
        int color2Index = 0;
        int color3Index = 0;


        int c1p = color1Index % 17;

        if (c1p == 0)
        {
            color2Index = UnityEngine.Random.Range(0, 17);
            color3Index = UnityEngine.Random.Range(17 * 2, 17 * 3);
        }
        else if (c1p == 1)
        {
            color2Index = UnityEngine.Random.Range(0, 17 * 2);
            color3Index = UnityEngine.Random.Range(17 * 2, 17 * 3);
        }
        else if (c1p == 3)
        {
            color2Index = UnityEngine.Random.Range(17 * 2, 17 * 3);
            color3Index = UnityEngine.Random.Range(0, 17 * 2);
        }
        else if (c1p == 4)
        {
            color2Index = UnityEngine.Random.Range(17 * 2, 17 * 3);
            color3Index = UnityEngine.Random.Range(0, 17);
        }


        int s = UnityEngine.Random.Range(1, shapeCount + 1);
        int t = UnityEngine.Random.Range(1, textureCount + 1);
        int l = UnityEngine.Random.Range(1, logoCount + 1);

        string figure = s.ToString() + "_" + t.ToString() + "_" + color1Index.ToString() +"_" + color2Index.ToString() +"_" + l.ToString()+"_"  + color3Index.ToString();
        return figure;
    }
}
