using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerChampionCollocationItem : MonoBehaviour
{
    public Image _target;
    public Text _condition;
    public Text _buff;

    private CfgChampionNew _champion;

    public void Show(CfgChampionNew.ChampionRelation relation, bool isTeammate, MobaCorePlayer player = null)
    {
        _champion = GameManager.Instance._careerGame._championManager.GetChampion(relation._champion);
        _target.sprite = _champion._image;

        _condition.text = XL.Game.Language.Language.Instance.GetText(isTeammate ? "STRINGS.UI.CAREERUI.CHAMPION.SAMETEAMINBATTLE" : "STRINGS.UI.CAREERUI.CHAMPION.DIFFTEAMINBATTLE");

        _buff.text = EMCareerUtility.GetTalentEffectDescription(relation._buff._effect);
        if(!isTeammate)
        {
            _buff.text = _buff.text.Replace("<color=#FD8B0E>", "<color=#F14343>");
        }

        Text[] texts = GetComponentsInChildren<Text>();
        if(null != player && EMMobaWarChessManager.Exists && EMMobaWarChessManager.Instance.gameObject.activeSelf)
        {
            bool enable = false;
            int team = isTeammate ? player._side : (1 - player._side);
            foreach (var role in EMMobaWarChessManager.Instance._roles)
            {
                if(role._player._side == team)
                {
                    if (role._player._mobaPlayerChampionNew._champion.ID == relation._champion)
                    {
                        enable = true;
                        break;
                    }
                }
            }

            transform.Find("Enable").gameObject.SetActive(enable);
        }
        else
        {
            transform.Find("Enable").gameObject.SetActive(false);
        }
    }

    public void ShowChampion()
    {
        if (!MobaGame.Exists && !EMMobaWarChessManager.Exists)
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, UIManager.CanvasType.top, _champion.ID);
    }
}
