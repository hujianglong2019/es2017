using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UICommunicationTrainHeroItem : MonoBehaviour
{
    public Button _button;
    public Image _icon;
    public GameObject _add;

    public void Show(string icon)
    {
        if(string.IsNullOrEmpty(icon))
        {
            Utility.SetActive(_add, true);
            Utility.SetActive(_icon.gameObject, false);
        }
        else
        {
            Utility.SetActive(_add, false);
            Utility.SetActive(_icon.gameObject, true);

            int heroID = 0;
            if(int.TryParse(icon, out heroID))
            {
                LuaManager.CfgChampions hero = LuaManager.Instance._cfgGetHeroData(heroID);
                _icon.sprite = ResourceManager.GetherosHeadDataTexture("HerosData", hero.image, Vector2.zero);
            }
            else
            {
                _icon.sprite = ResourceManager.FindSprite("skill", "icon_character_" + icon);
            }
        }
    }
}
