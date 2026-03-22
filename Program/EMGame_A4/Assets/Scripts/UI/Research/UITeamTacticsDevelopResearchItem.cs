using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamTacticsDevelopResearchItem : MonoBehaviour
{
    public GameObject _doing, _empty;
    public GameObject _skill, _understanding;

    public UITeamMemberHead _member;
    public UIHeroPoolItem _hero;
    //public UITeamTacticsDevelopHereIcon _hero;
    public UIStaffHead _coach;

    public UITeamTacticsDevelopHereIcon _understand;

    public RectTransform _progress;
    public Text _time;

    public void Show(EMResearchManager.ResearchNew research)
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

            if (research.IsSkillResearch) //技巧研究
            {
                Utility.SetActive(_skill, true);
                Utility.SetActive(_understanding, false);

                int heroID = 0;
                if(int.TryParse(research.materialType, out heroID))
                {
                    _hero.Show(new EMTeamMember.MemberSkillData(heroID, 1));
                }
                else
                {
                    _hero.Show(null, false, null, research.materialType);
                }

                //_hero.Show(new EMTeamMember.MemberSkillItem((EMMobaUnderstandType)research.material[0].id, research.material[0].level, research.material[0].param));
                _coach.Show(research.coach);
            }
            else //理解研究
            {
                Utility.SetActive(_skill, false);
                Utility.SetActive(_understanding, true);
                _understand.Show(new EMTeamMember.MemberSkillItem((EMMobaUnderstandType)research.material[0].id, research.material[0].level + 1, research.material[0].param));
            }

            _progress.localScale = new Vector3((research.timeTotal - research.time) / (float)research.timeTotal, 1, 1);
            _time.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.LEFTDAYS"), research.time.ToString());
        }
    }
}
