using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UICommunicationTradeItemExp : UICommunicationTradeItemBase
{
    public UITeamMemberHead _playerSource, _playerTarget;
    public Text _offerExpValue;

    public override void Show(UICommunicationTrade.TradeData data)
    {
        base.Show(data);

        _offerExpValue.text = data.exp.ToString();

        EMTeamMember member1 = GameManager.Instance._game.GetTeamMember(_data.teamMember1Id);
        _playerSource.Show(member1);

        EMTeamMember member2 = GameManager.Instance._game.GetTeamMember(_data.teamMember2Id);
        _playerTarget.Show(member2);
    }
}
