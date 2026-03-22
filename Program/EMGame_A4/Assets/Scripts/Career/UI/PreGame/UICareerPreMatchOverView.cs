using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;
using DG.Tweening;

public class UICareerPreMatchOverView : MonoBehaviour
{
    public Text _score1, _score2;
    public Text _competition, _bo;
    public Text _date;
    public Image _team1Icon, _team2Icon;
    public Text _team1Name, _team2Name;
    public List<UICareerPreMatchPlayerItem> _team1Players, _team2Players;
    public RectTransform _team1Group, _team2Group;

    public void Show(EMMatch match,bool frist)
    {
        if(null != match.Result && null != match.Result.scroe)
        {
            _score1.text = match.Result.scroe[0].ToString();
            _score2.text = match.Result.scroe[1].ToString();
        }
        else
        {
            _score1.text = _score2.text = "0";
        }

        if(null == match.Result || null == match.Result.history)
        {
            _competition.text = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.PREPARE.COMPETITIONINDEX"), 1);
        }
        else
        {
            _competition.text = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.PREPARE.COMPETITIONINDEX"), match.Result.history.Count + 1);
        }

        _bo.text = match._gameSystem.ToString();

        _date.text = GameConst.CurrentTimeFormat(GameManager.Instance._careerGame.CurrentDate);

        _team1Icon.sprite = match.Club1._icon;
        _team1Name.text = Language.Instance.GetText(match.Club1._data.name);
        _team2Icon.sprite = match.Club2._icon;
        _team2Name.text = Language.Instance.GetText(match.Club2._data.name);

        for (int i = 0; i < 5; i++)
        {
            if(i >= _team1Players.Count)
            {
                UICareerPreMatchPlayerItem player = Instantiate(_team1Players[0]);
                Utility.SetParent(player.transform, _team1Players[0].transform.parent);
                _team1Players.Add(player);
            }

            if(i < match.Team1._data.members.Count)
            {
                _team1Players[i].Show(GameManager.Instance.GetTeamMember(match.Team1._data.members[i]));
            }
        }

        for (int i = 0; i < 5; i++)
        {
            if (i >= _team2Players.Count)
            {
                UICareerPreMatchPlayerItem player = Instantiate(_team2Players[0]);
                Utility.SetParent(player.transform, _team2Players[0].transform.parent);
                _team2Players.Add(player);
            }

            if (i < match.Team2._data.members.Count)
            {
                _team2Players[i].Show(GameManager.Instance.GetTeamMember(match.Team2._data.members[i]));
            }
        }

        Utility.SetActive(gameObject, true);

        if(frist)
        {
            this.GetComponent<CanvasGroup>().alpha = 0F;
            this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);

            Vector2 startP1 = _team1Group.anchoredPosition;
            startP1.x -= 500;
            _team1Group.anchoredPosition = startP1;
            _team1Group.DOAnchorPosX(startP1.x + 500, 0.5F).SetEase(Ease.OutBounce);
            _team1Group.GetComponent<CanvasGroup>().alpha = 0F;
            _team1Group.GetComponent<CanvasGroup>().DOFade(1, 0.5F);

            Vector2 startP2 = _team2Group.anchoredPosition;
            startP2.x += 500;
            _team2Group.anchoredPosition = startP2;
            _team2Group.DOAnchorPosX(startP2.x - 500, 0.5F).SetEase(Ease.OutBounce);
            _team2Group.GetComponent<CanvasGroup>().alpha = 0F;
            _team2Group.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
        }
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }
}
