using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamTacticsDevelopResearchFpsItem : MonoBehaviour
{
    public GameObject _doing, _empty;

    public UITeamMemberHead _member;
    public UITeamTacticsDevelopKnowlegdeIcon _map;
    public UIStaffHead _coach;
    public RectTransform _progress;
    public Text _time;

    public void Show(EMResearchManager.Research research)
    {
        Utility.SetActive(gameObject, true);
        if(null == research)
        {
            Utility.SetActive(_doing, false);
            Utility.SetActive(_empty, true);
        }
        else
        {
            Utility.SetActive(_doing, true);
            Utility.SetActive(_empty, false);

            _member.Show(GameManager.Instance._game.GetTeamMember(research.member));

            Utility.SetActive(_coach.gameObject, false);
            if(research.IsSkillResearch)
            {
                _coach.Show(research.coach);
                Utility.SetActive(_coach.gameObject, true);
            }

            _progress.localScale = new Vector3((research.timeTotal - research.time) / (float)research.timeTotal, 1, 1);
            _time.text = string.Format(XL.Game.Language.Language.Instance.GetText("word.leftdays"), research.time);

            _map.Show(research.material[0].ChangeToFpsKnowlegde());
        }
    }
}
