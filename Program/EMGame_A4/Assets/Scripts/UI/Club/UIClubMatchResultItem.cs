using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class UIClubMatchResultItem : MonoBehaviour
{
    private EMMatch thisMatch;

    public Button _Video;
    public Button _stat;

    public Text _score;

    public UIClubIcon _clubName1;
    public UIClubIcon _clubName2;
    public GameObject _clubPosition;

    public int _index = 0;

    public void Show(EMMatch ma,int index)
    {
        _index = index;

        _clubName1.ShowIcon(ma.Team1.GetClub());
        _clubName2.ShowIcon(ma.Team2.GetClub());

        if (null == ma.Result.history || ma.Result.history.Count == 0)
        {
            _score.text = ma.Result.scroe[0] + " - " + ma.Result.scroe[1];
        }
        else
        {
            if (ma.Team1._data.game == EMGameType.FPS && ma.Result.detailScore != null)
            {
                _score.text = ma.Result.detailScore[_index][0] + " - " + ma.Result.detailScore[_index][1];
            }
            else
            {
                if (ma.Result.history[_index] == 0)
                {
                    _score.text = "1 - 0";
                }
                else
                {
                    _score.text = "0 - 1";
                }
            }
        }
        thisMatch = ma;

        bool showBtb = thisMatch.ReplayFile.Count >= 1;
        _Video.gameObject.SetActive(showBtb);
        _stat.gameObject.SetActive(showBtb);

        if(thisMatch.ReplayFile.Count<1)
        {
            _clubPosition.transform.localPosition = new Vector3(150, 0, 0);
        }
        else
        {
            _clubPosition.transform.localPosition = new Vector3(0, 0, 0);
        }
    }

    public void OnClickVideo()
    {
        MobaGameRecord.LoadRecordVideo(thisMatch.ReplayFile[_index]);
    }
    public void OnClickStat()
    {
        MobaGameRecord.LoadRecordStat(thisMatch.ReplayFile[_index]);
    }
}
