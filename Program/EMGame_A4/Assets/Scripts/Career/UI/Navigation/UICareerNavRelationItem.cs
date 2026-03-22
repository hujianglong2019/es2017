using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerNavRelationItem : MonoBehaviour
{
    public GameObject _known, _unknown;
    public Text _name, _level;
    public UIExpBar _progress;

    public void Show(uint npcID)
    {
        EMCareerNPC npc = GameManager.Instance._careerGame.GetNPC(npcID);
        if(npc == null || GameManager.Instance._careerGame._player.GetRelationLevel(npcID) <= 0)
        {
            Utility.SetActive(_known, false);
            Utility.SetActive(_unknown, true);
        }
        else
        {
            Utility.SetActive(_known, true);
            Utility.SetActive(_unknown, false);

            _name.ShowText(XL.Game.Language.Language.Instance.GetText(npc.CfgNPC._relationTag));
            _level.text = GameManager.Instance._careerGame._player.GetRelationLevel(npcID).ToString();
            _progress.ShowBar(GameManager.Instance._careerGame._player.GetRelationValue(npcID) / 10, 10);
        }
    }
}
