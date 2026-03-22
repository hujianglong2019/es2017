using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerNavTeamItem : MonoBehaviour
{
    public Text _nickName;
    public Text _name;
    public Text _level;
    public Text _position;
    public Image _role;

    //public GameObject _select;

    public void Show(int npc)
    {
        EMCareerRole role = null;
        if (npc == 0)
            role = GameManager.Instance._careerGame._player;
        else if(npc > 0)
            role = GameManager.Instance._careerGame.GetNPC((uint)npc);
        else
        {
            role = new EMCareerOpponent();
            role.Init(GameManager.Instance._careerGame._roleManager.GetRole((uint)(-npc)));
        }

        if(null != role)
        {
            _nickName.text = role._nickName;
            _name.text = role._name;
            _level.text = "Lv." + role._level.ToString();
            _level.color = new Color(255F / 255F, 207F / 255F, 57F / 255F);

            _position.text = XL.Game.Language.Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + role._position.ToString().ToUpper());
            _role.sprite = role.GetRoleHalfImage();
        }
    }

    //public void Select(bool selected)
    //{
    //    _select.SetActive(selected);
    //}
}
