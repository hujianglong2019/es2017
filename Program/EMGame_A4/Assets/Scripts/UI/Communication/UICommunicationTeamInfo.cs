using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UICommunicationTeamInfo : MonoBehaviour
{
    public RectTransform rectTransform;
    public float _normalHeight = 118, _expendHeight = 188, _normalButtonPanelY = -150.5f, _progressButtonPanelY = -183.5f;
    public RectTransform _buttonPanel;
    public RectTransform _progressPanel;

    public UIClubIcon _clubIcon;
    public Text _nationText;
    public Image _nationBg;
    public Text _relationText;
    public Image _relationBg;

    public RectTransform _progressBg;
    public Text _progressText;

    public Button _trainBtn, _tradeBtn;
    public UIHintCustom _trainBtnTip, _tradeBtnTip;

    private EMClub _club;

    public void Show(EMClub club, EMClub other = null)
    {
        _club = club;

        if (null != _clubIcon)
            _clubIcon.ShowIcon(club);
        if (null != _nationText)
            _nationText.text = LuaManager.Instance.GetTable("CfgNation." + club._data.nation.ToString())["name"].ToString();
        if (null != _nationBg)
            _nationBg.sprite = ResourceManager.FindSprite("UI/nation", club._data.nation.ToString());

        ClubRelation.RelationState relation = club.relationData.GetRelationState(club, other == null ? GameManager.Instance._game.GetPlayerClub() : other);
        if (null != _relationText)
            _relationText.ShowText("word." + relation.ToString().ToLower());
        if (null != _relationBg)
            _relationBg.color = GetTeamRelationColor(relation);

        QuickTrainingData trainingData = GameManager.Instance._game._trainingManager.GetQuickTrainingDataByClub(_club._data.id);
        if(null != trainingData)
        {
            if (null != _progressPanel)
            {
                _progressBg.localScale = new Vector3(1 - trainingData.time / (float)trainingData.totalTime, 1, 1);
                _progressText.text = string.Format(XL.Game.Language.Language.Instance.GetText("word.leftdays"), trainingData.time);
                Utility.SetActive(_progressPanel.gameObject, true);
                _buttonPanel.anchoredPosition = new Vector2(_buttonPanel.anchoredPosition.x, _progressButtonPanelY);

                rectTransform.anchoredPosition = new Vector2(rectTransform.sizeDelta.x, (_buttonPanel.gameObject.activeSelf ? _expendHeight : _normalHeight) + _progressPanel.sizeDelta.y);
            }
        }
        else
        {
            if (null != _progressPanel)
            {
                Utility.SetActive(_progressPanel.gameObject, false);
                _buttonPanel.anchoredPosition = new Vector2(_buttonPanel.anchoredPosition.x, _normalButtonPanelY);

                rectTransform.anchoredPosition = new Vector2(rectTransform.sizeDelta.x, (_buttonPanel.gameObject.activeSelf ? _expendHeight : _normalHeight));
            }
        }

        if (null != _trainBtn && null != _tradeBtn)
        {

            bool refuseQuickTraining = false;
            bool refuseDiscuss = false;
            string traningTip = "";
            string tradeTip = "";

            GetRefuseStat(relation, ref refuseQuickTraining, ref refuseDiscuss, ref traningTip, ref tradeTip);

            _trainBtnTip._content = traningTip;
            _tradeBtnTip._content = tradeTip;
            Utility.SetActive(_trainBtnTip.gameObject, true);
            Utility.SetActive(_tradeBtnTip.gameObject, true);

            if (traningTip == "")
            {
                Utility.SetActive(_trainBtnTip.gameObject, false);
            }

            if (tradeTip == "")
            {
                Utility.SetActive(_tradeBtnTip.gameObject, false);
            }

            //已经在集训的时候不能再进行快速集训
            _trainBtn.interactable = !refuseQuickTraining && null == trainingData;
            _tradeBtn.interactable = !refuseDiscuss;
        }

        Utility.SetActive(gameObject, true);
    }

    void GetRefuseStat(ClubRelation.RelationState relation, ref bool refuseQuickTraining, ref bool refuseDiscuss, ref string traningTip, ref string tradeTip)
    {
        ///快速集训 关系限制Cooperative，
        ///
        ///商谈 杯赛，联赛限制，次数限制

        //对抗关系时，不能再进行快速集训。并拒绝商谈 
        //如果玩家和AI战队参加同一个杯赛，则在杯赛结束之前，不能在进行快速集训。并拒绝商谈
        refuseQuickTraining = false;
        refuseDiscuss = false;

        if (relation != ClubRelation.RelationState.Cooperative)
        {
            refuseQuickTraining = true;
            traningTip = Language.Instance.GetText("word.noquicktraining_relation");
        }

        if (_club.HaveCupWhichPlayerJoinedToPlay())
        {
            refuseQuickTraining = true;
            refuseDiscuss = true;
            traningTip = Language.Instance.GetText("word.noquicktraining_cup");
            tradeTip = Language.Instance.GetText("word.nodiscuss_cup");
            return;
        }


        EMSeason season = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().GetCurrentSeason();

        //同一个月内有联赛对抗赛程安排，则在比赛结束前，不能再进行快速集训。并拒绝商谈
        foreach (var match in season.GetTargetTeamMatches(GameManager.Instance._game.GetPlayerTeam()._data.id, _club.mainTeam._data.id))
        {
            if (null == match.Result && match._date.Month == GameManager.Instance._game.CurrentDate.Month)
            {
                refuseQuickTraining = true;
                refuseDiscuss = true;
                traningTip = Language.Instance.GetText("word.noquicktraining_leaguematch");
                tradeTip = Language.Instance.GetText("word.nodiscuss_leaguematch");
                return;
            }
        }

        //在联赛的赛程的最后3个月，排名相近的队伍（排名差 <= 2），不能再进行快速集训。并拒绝商谈
        if (season.CurrentRound >= 12 && !season.IsSeasonEnd())
        {
            int rank = _club.mainTeam.GetCurrentLeagueRank() - GameManager.Instance._game.GetPlayerTeam().GetCurrentLeagueRank();
            if (rank >= -2 && rank <= 2)
            {
                refuseQuickTraining = true;
                refuseDiscuss = true;
                traningTip = Language.Instance.GetText("word.noquicktraining_leaguerank");
                tradeTip = Language.Instance.GetText("word.nodiscuss_leaguerank");
                return;
            }
        }

        //比有有剩余商谈次数
        if (GameManager.Instance._game.communicationTimes <= 0)
        {
            tradeTip = Language.Instance.GetText("word.nodiscuss_times");
            refuseDiscuss = true;
        }
    }

    public void Show(int teamID, EMClub other = null)
    {
        EMClub club = GameManager.Instance._game.GetTeam(teamID).GetClub();
        Show(club, other);
    }

    public void Expand(bool expand)
    {
        if(expand)
        {
            rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, _expendHeight + (_progressPanel.gameObject.activeSelf ? _progressPanel.sizeDelta.y : 0));
        }
        else
        {
            rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, _normalHeight + (_progressPanel.gameObject.activeSelf ? _progressPanel.sizeDelta.y : 0));
        }
        _buttonPanel.gameObject.SetActive(expand);
    }

    public void OpenCommunicationTrain()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.CommunicationTrain, UIManager.CanvasType.normal, _club);
    }

    public void OpenCommunicationTrade()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.CommunicationTrade, UIManager.CanvasType.normal, _club);
    }

    public static Color GetTeamRelationColor(ClubRelation.RelationState relation)
    {
        switch(relation)
        {
            case ClubRelation.RelationState.Oppositional:
                return new Color(176 / 255f, 84 / 255f, 56 / 255f, 1);
            case ClubRelation.RelationState.Cooperative:
                return new Color(106 / 255f, 166 / 255f, 53 / 255f, 1);
            case ClubRelation.RelationState.Normal:
                return new Color(234 / 255f, 205 / 255f, 110 / 255f, 1);
        }
        return new Color(234 / 255f, 205 / 255f, 110 / 255f, 1);
    }
}
