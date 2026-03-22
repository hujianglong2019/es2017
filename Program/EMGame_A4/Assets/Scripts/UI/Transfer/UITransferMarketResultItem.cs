using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;
using System.Collections.Generic;
using System.Linq;

public class UITransferMarketResultItem : MonoBehaviour
{
    public Button _follow, _transfer;
    public Image _followIcon;
    public Image _yellow;
    public Image _green;
    public Image _gray;
    public Text _transferText;
    public UIHintCustom _hint;

    protected EMTeamMember _member;

    void Awake()
    {
        _follow.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickFollow);
        _yellow.gameObject.SetActive(false);
        _green.gameObject.SetActive(false);
        _gray.gameObject.SetActive(false);
    }

    void OnClickFollow()
    {
        _member.follow = !_member.follow;
        _followIcon.gameObject.SetActive(_member.follow);
    }

    public void OnClickTransfer()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        EMClub club = _member.GetClub();
        if(club==null)
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.ContractPlayer, UIManager.CanvasType.normal, _member);
        }
        else
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.ContractTransfer, UIManager.CanvasType.normal, _member);
        }
    }

    public void Show(EMTeamMember member)
    {
        _member = member;
        _followIcon.gameObject.SetActive(_member.follow);

        if (null != _transfer)
        {
            EMClub club = member.GetClub();
            if (club == null)
            {
                if(_transferText!=null)
                {
                    _transferText.ShowText("STRINGS.UI.TRANSFER.COMMON.NEGOTIATION_CONTRACT");
                }
            }
            else
            {
                if (_transferText != null)
                {
                    _transferText.ShowText("STRINGS.UI.TRANSFER.COMMON.NEGOTIATION_TRANSFER");
                }
            }

            _hint._content = "";
            if (_member.ContractStatus != ContractStatus.FreeAgent && GameManager.Instance._game.TransferDay() > 30) //非转会期
            {
                _transfer.interactable = false;
                _gray.gameObject.SetActive(true);
                _yellow.gameObject.SetActive(false);
                _green.gameObject.SetActive(false);
                _hint._content = "STRINGS.UI.TRANSFER.TRANSFER_MARKET.TRANSFERWINDOWCLOSE";
            }
            else if (GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember().Count >= EMClub.GetPlayerNumber()) //已满员
            {
                _transfer.interactable = true;
                _gray.gameObject.SetActive(true);
                _yellow.gameObject.SetActive(false);
                _green.gameObject.SetActive(false);
                _hint._content = "STRINGS.UI.CONTRACTPLAYER.TEAMISFULL";
            }
            else if (null != club && club._data.id == GameManager.Instance._game._playerClubId) //自己人
            {
                _transfer.interactable = false;
                _gray.gameObject.SetActive(true);
                _yellow.gameObject.SetActive(false);
                _green.gameObject.SetActive(false);
                _hint._content = "STRINGS.UI.TRANSFER.TRANSFER_MARKET.MEMBERISINTEAM";
            }
            else
            {
                _transfer.interactable = true;
                _gray.gameObject.SetActive(false);
                if (_member.IsFreeAgent())
                {
                    if (EMTeamMember.IsTeamClaimAchieve(_member))
                    {
                        _green.gameObject.SetActive(true);
                        _yellow.gameObject.SetActive(false);
                    }
                    else
                    {
                        _green.gameObject.SetActive(false);
                        _yellow.gameObject.SetActive(true);
                    }
                }
                else
                {
                    EMTeam team = GameManager.Instance._game.GetTeam(_member.CurrentContract.teamId);
                    if (null!= team && EMTeamMember.IsClaimAchieve(_member, GameManager.Instance._game.GetPlayerTeam(), Mathf.Clamp(team.GetCurrentLeague().Const.level - 1 + 10000, 10001, 10003)))
                    {
                        _green.gameObject.SetActive(true);
                        _yellow.gameObject.SetActive(false);
                    }
                    else
                    {
                        _green.gameObject.SetActive(false);
                        _yellow.gameObject.SetActive(true);
                    }
                }
            }
        }

    }
}
