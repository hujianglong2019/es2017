using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using LuaInterface;

public class HeroIcon : MonoBehaviour
{
    public Image Icon;
    public Text Name;
    public GameObject _select;

    public UIHeroDetailHint _hint;

    [HideInInspector]
    public bool _isSelected = false;

    public void Show(int heroID)
    {
        if (heroID != 0)
        {
            LuaManager.CfgChampions Data = LuaManager.Instance._cfgGetHeroData(heroID);
            transform.name = heroID.ToString();
            if(null != Name)
                Name.ShowText(Data.name);
            if(null != Icon)
                Icon.sprite = ResourceManager.GetherosHeadDataTexture("HerosData", Data.image, Vector2.zero);
        }

        if (null != Icon)
        {
            Icon.gameObject.SetActive(true);
            if (_isSelected)
            {
                Icon.raycastTarget = false;
                Icon.color = new Color32(255, 255, 255, 30);
            }
            else
            {
                Icon.raycastTarget = true;
                Icon.color = new Color32(255, 255, 255, 255);
            }
        }

        if (null != _hint)
            _hint.SetHero(null, heroID);
    }

    public void Show(uint heroID)
    {
        if (heroID != 0)
        {
            CfgChampionNew Data = GameManager.Instance._careerGame._championManager.GetChampion(heroID);
            transform.name = heroID.ToString();
            if (null != Name)
                Name.ShowText(Data._name);
            if (null != Icon)
                Icon.sprite = Data._image;
        }

        if (null != Icon)
        {
            Icon.gameObject.SetActive(true);
            if (_isSelected)
            {
                Icon.raycastTarget = false;
                Icon.color = new Color32(255, 255, 255, 30);
            }
            else
            {
                Icon.raycastTarget = true;
                Icon.color = new Color32(255, 255, 255, 255);
            }
        }

        if (null != _hint)
            _hint.SetHero(null, (int)heroID);
    }

    public void Select(bool selected)
    {
        if (selected)
        {
            Icon.raycastTarget = false;
            Icon.color = new Color32(255, 255, 255, 30);
        }
        else
        {
            Icon.raycastTarget = true;
            Icon.color = new Color32(255, 255, 255, 255);
        }
    }
}
