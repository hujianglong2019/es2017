using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentTradeRequestItem : MonoBehaviour
{
    public UIClubIcon _theirClub, _myClub;

    public UITeamMemberItemBaseinfo _theirMember, _myMember;

    public GameObject _detailMoney, _detailExp, _detailCredit, _detailCupPoints, _detailHero, _invalid;

    public RectTransform _arrow;

    public GameObject _btnChange;

    public Transform _lineupSelectParent;

    public UITeamTacticLineupSelect _lineupSelect;

    public bool Invalid
    {
        get
        {
            return _invalid.activeSelf;
        }
    }

    private EMCommunication.CommunicationTrade _trade;
    private EMCommunication.TradeData _data;
    private bool _isOut;

    public void Show(EMCommunication.CommunicationTrade trade, EMCommunication.TradeData data, bool isOut)
    {
        _trade = trade;
        _data = data;
        _isOut = isOut;

        EMClub club = GameManager.Instance._game.GetClub(trade._club);
        _theirClub.ShowIcon(club);

        _detailMoney.SetActive(false);
        _detailExp.SetActive(false);
        _detailCredit.SetActive(false);
        _detailCupPoints.SetActive(false);
        _detailHero.SetActive(false);

        if(isOut)
        {
            _arrow.localEulerAngles = new Vector3(0, 0, 90);
            _btnChange.SetActive(false);
            Utility.SetActive(_invalid, !data.AffordToPay());
        }
        else
        {
            _arrow.localEulerAngles = new Vector3(0, 0, 270);
            _btnChange.SetActive(true);
            _invalid.SetActive(false);
        }

        if (trade._state != EMCommunication.CommunicationTradeState.Waiting || (data.type != CommunicationResourceType.Skill && data.type != CommunicationResourceType.Exp))
            _btnChange.SetActive(false);

        switch(data.type)
        {
            case CommunicationResourceType.Money:
                _detailMoney.SetActive(true);
                _detailMoney.transform.Find("Text").GetComponent<Text>().text = Utility.GetMoneyWithSymbol(data.money, GameConst.CurrencyType(), false);
                break;
            case CommunicationResourceType.Exp:
                _detailExp.SetActive(true);
                _detailExp.transform.Find("Text").GetComponent<Text>().text = "x" + data.amount.ToString();
                break;
            case CommunicationResourceType.Credit:
                _detailCredit.SetActive(true);
                _detailCredit.transform.Find("Text").GetComponent<Text>().text = "x" + data.amount.ToString();
                break;
            case CommunicationResourceType.CupPoint:
                _detailCupPoints.SetActive(true);
                _detailCupPoints.transform.Find("Text").GetComponent<Text>().text = "x" + data.amount.ToString();
                break;
            case CommunicationResourceType.Skill:
                _detailHero.SetActive(true);
                UIHeroUnderstandItem hero = _detailHero.GetComponent<UIHeroUnderstandItem>();
                hero.Show(data.hero.ToString());
                hero.ShowNumber((int)data.amount);
                break;
        }

        if(data.type == CommunicationResourceType.Credit || data.type == CommunicationResourceType.CupPoint || data.type == CommunicationResourceType.Money)
        {
            _myMember.gameObject.SetActive(false);
            _myClub.gameObject.SetActive(true);
            _myClub.ShowIcon(GameManager.Instance._game.GetPlayerClub());
        }
        else
        {
            _myClub.gameObject.SetActive(false);
            if (data.member > 0)
            {
                _myMember.gameObject.SetActive(true);
                _myMember.Show(GameManager.Instance._game.GetTeamMember(data.member));
            }
            else
            {
                _myMember.gameObject.SetActive(false);
            }
        }
    }

    public void OnChangeClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        RectTransform lineupSelectRect = _lineupSelect.GetComponent<RectTransform>();
        lineupSelectRect.SetParent(_btnChange.transform, false);
        lineupSelectRect.localPosition = Vector3.zero;
        lineupSelectRect.anchoredPosition = Vector2.zero;
        _lineupSelect.gameObject.SetActive(true);
        int index = -1;
        if (_data.member > 0)
        {
            EMTeam team = GameManager.Instance._game.GetPlayerTeam();
            for (int i = 0; i < team._data.members.Count; i++)
            {
                if (team._data.members[i] == _data.member)
                {
                    index = i;
                    break;
                }
            }
        }
        _lineupSelect.Show(index, GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember());

        lineupSelectRect.SetParent(_lineupSelectParent, true);
        lineupSelectRect.SetAsLastSibling();
        //lineupSelectRect.localPosition = ;

        _lineupSelect.OnSelectChanged.RemoveAllListeners();
        _lineupSelect.OnSelectChanged.AddListener(OnLineupSelected);
    }

    void OnLineupSelected(int playerIndex)
    {
        _data.member = GameManager.Instance._game.GetPlayerTeam()._data.members[playerIndex];
        Show(_trade, _data, _isOut);
        _lineupSelect.Show(playerIndex, GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember());
        _lineupSelect.gameObject.SetActive(false);
    }

}
