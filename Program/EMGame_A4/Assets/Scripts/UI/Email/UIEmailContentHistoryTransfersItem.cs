using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIEmailContentHistoryTransfersItem : UIScrollView2Item
{
    public Text _date;
    public Text _name;
    public UIClubIcon _clubIn;
    public UIClubIcon _clubOut;
    public Text _transferFee;

    public void Show(TransferHistoryData data)
    {
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(data.memberId);
        _date.text = Utility.FormatDateTime(data.date);
        _name.text = member._data.nickName;
        _clubIn.ShowIcon(GameManager.Instance._game.GetTeam(data.inTeamId).GetClub());
        if (data.outTeamId == 0)
        {
            if(null != _clubOut._textMeshName)
                _clubOut._textMeshName.text = Language.Instance.GetText("word.freeagent");
            if(null != _clubOut._name)
                _clubOut._name.text = Language.Instance.GetText("word.freeagent");
        }
        else
            _clubOut.ShowIcon(GameManager.Instance._game.GetTeam(data.outTeamId).GetClub());
        _transferFee.text = Utility.GetMoneyWithSymbol(data.price, GameConst.CurrencyType(), false);
    }
}
