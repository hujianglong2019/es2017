using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UICommunicationTradeItemSkill : UICommunicationTradeItemBase
{
    public UITeamMemberHead _playerSource, _playerTarget;
    public List<UICommunicationTradeSkill> _skillItems;

    public override void Show(UICommunicationTrade.TradeData data)
    {
        base.Show(data);

        EMTeamMember member1 = GameManager.Instance._game.GetTeamMember(_data.teamMember1Id);
        _playerSource.Show(member1);

        EMTeamMember member2 = GameManager.Instance._game.GetTeamMember(_data.teamMember2Id);
        _playerTarget.Show(member2);

        for(int i=0;i< _skillItems.Count;i++)
        {
            if(i< data.skills.Count)
            {
                _skillItems[i].Show(data.skills[i], true, false);
            }
            else
            {
                Utility.SetActive(_skillItems[i].gameObject, false);
            }
        }

    }
}
