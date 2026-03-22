using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections;
using XL.Game.Language;

public class UISaveGamesItemInfo : MonoBehaviour
{
    public Text _filename;
    public TMPro.TextMeshProUGUI _clubname;
    public UIClubIcon _clubIcon;
    public UICompetitionIcon _cpIcon;
    public TMPro.TextMeshProUGUI _cpName;
    public Text _nationRegion;
    public Text _lv;
    public Text _fund;
    public Text _followers;
    public Text _gameTime;
 
    public Text _fileSize;
    public Text _createDate;
    public Text _lastModifyDate;

    public void Show(SaveFileInfo saveFile)
    {
        GameSaveData data = saveFile._gameInfo;
        _filename.text = saveFile.GetDisplayName();
        _clubname.text = data.clubName;
        _clubIcon.ShowIcon(data.clubIcon);

        if(null != saveFile._gameInfo.gameTime)
            _gameTime.text = GameConst.CurrentTimeFormat(saveFile._gameInfo.gameTime);
        else
            _gameTime.text = "";

        _nationRegion.text = data.region + " . " + data.nation;
        _cpName.text = Language.Instance.GetText( data.competitionName);
        _cpIcon._logo.sprite = ResourceManager.FindSprite("UI/UICompetitionLogo/leaguelogo", data.competitionIcon);

        _lv.text = "LV" + data.clubLevel.ToString();
        _fund.text = Utility.GetMoneyWithSymbol(data.fund, GameConst.CurrencyType(), false);
        _followers.text = data.followers.ToString();

        _fileSize.text = data.fileSize;
        _createDate.text = GameConst.CurrentTimeFormat(data.createDate, true);
        _lastModifyDate.text = GameConst.CurrentTimeFormat(data.lastModifyDate, true);
    }
}
