using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;

public class UITeamMemberEvaluationItem : MonoBehaviour
{
    public UIOverallStar _stars;
    public Text _type, _difficulty;
    public Text _request;
    public Image _bg;
    public Color[] _difficultyColor;
    public Text _tip;

    private RectTransform _starsUnknown;

    public void Show(EMTeamMember member, int claimIndex, bool valueClear, bool claimClear)
    {
        LuaManager.CfgTeamMemberClaim claim = LuaManager.Instance.GetTeamMemberClaim(member._data.upgradeClaim[claimIndex]);

        if(null == _starsUnknown)
        {
            _starsUnknown = UIManager.Instance.GenerateTextUnknown(_stars.GetComponent<RectTransform>());
        }
        if(valueClear)
        {
            _starsUnknown.gameObject.SetActive(false);
            _stars.gameObject.SetActive(true);
            _stars.Show(member._data.upgradePotential[claimIndex] / (float)member._data.abilityNew.Length / 100f * LuaManager.Instance.GetRatingMagnification(member._data.game), 0);
        }
        else
        {
            _starsUnknown.gameObject.SetActive(true);
            _stars.gameObject.SetActive(false);
        }

        if(claimClear)
        {
            _type.ShowText("STRINGS.UI.STAFF_DETAIL.POTENTIAL_CLAIMTYPE" + claim.type.ToString().ToUpper());
            _difficulty.ShowText("STRINGS.UI.STAFF_DETAIL.POTENTIAL_CLAIM_DIFFICULTY" + claim.difficulty.ToString());

            bool pingjing = member.upgradeData.state == MemberUpgradeState.Doing && member.upgradeData.level == claimIndex;

            if(!pingjing)
            {
                _request.gameObject.SetActive(false);
            }
            else
            {
                _request.gameObject.SetActive(true);
                _request.text = Language.Instance.GetText(claim.GetDesc(member._data.game, member._data.nation));

                switch (claim.IDType)
                {
                    case EMTeamMemberClaimID.ToGetAssistsInDays:
                    case EMTeamMemberClaimID.ToGetKillsInDays:
                    case EMTeamMemberClaimID.ToGetMatchTimesInDays:
                    case EMTeamMemberClaimID.ToGetWinMatchTimesInDays:
                    case EMTeamMemberClaimID.ToGetMatchTimesWithLimitDieInDays:
 
                        int needInDays = Convert.ToInt32(claim.param[claim.param.Length-1]) + member.upgradeData.delayStartDay;
                        int leftday = needInDays - (GameManager.Instance._game.CurrentDate - member.upgradeData.time).Days;
                        string day = "(" + leftday.ToString() + "/"  + needInDays.ToString() +  ")";
                        _request.text = Language.Instance.GetText(claim.GetDesc(member._data.game, member._data.nation, day));
                     
                        break;
                    default:
                        _request.text = Language.Instance.GetText(claim.GetDesc(member._data.game, member._data.nation));
                        break;
                }

                switch (claim.IDType)
                {
                    case EMTeamMemberClaimID.ToGetAssists:
                    case EMTeamMemberClaimID.ToGetAssistsInDays:
                    case EMTeamMemberClaimID.ToGetKills:
                    case EMTeamMemberClaimID.ToGetKillsInDays:
                    case EMTeamMemberClaimID.ToGetMatchTimes:
                    case EMTeamMemberClaimID.ToGetMatchTimesInDays:
                    case EMTeamMemberClaimID.ToGetWinMatchTimes:
                    case EMTeamMemberClaimID.ToGetWinMatchTimesInDays:
                        _request.text += "(" + (member.upgradeData.claimParam.Count > 0 ? member.upgradeData.claimParam[0] : 0) + "/" + claim.param[0] + ")";
                        break;
                    case EMTeamMemberClaimID.ToGetMatchTimesWithLimitDie:
                    case EMTeamMemberClaimID.ToGetMatchTimesWithLimitDieInDays:
                        _request.text += "(" + (member.upgradeData.claimParam.Count > 0 ? member.upgradeData.claimParam[0] : 0) + "/" + claim.param[0] + ",";
                        _request.text += (member.upgradeData.claimParam.Count > 1 ? member.upgradeData.claimParam[1] : 0) + "/" + claim.param[1] + ")";
                        break;
                    case EMTeamMemberClaimID.ToGetCupRankTimes:
                        _request.text += "(" + (member.upgradeData.claimParam.Count > 0 ? member.upgradeData.claimParam[0] : 0) + "/" + claim.param[3] + ")";
                        break;
                }
            }

            if (member.upgradeData.level > claimIndex)
                _tip.ShowText("STRINGS.UI.STAFF_DETAIL.FINISHED");
            else if (member.upgradeData.level == claimIndex && member.upgradeData.state == MemberUpgradeState.Failed)
                _tip.ShowText("STRINGS.UI.STAFF_DETAIL.FAILED");
            else
                _tip.ShowText("");

            _bg.color = _difficultyColor[claim.difficulty];
        }
        else
        {
            _type.ShowText("STRINGS.UI.STAFF_DETAIL.UNKNOWN");
            _difficulty.ShowText("STRINGS.UI.STAFF_DETAIL.UNKNOWN");
            _request.gameObject.SetActive(false);
            _bg.color = _difficultyColor[2];
            _tip.ShowText("");
        }

        gameObject.SetActive(true);
    }
}
