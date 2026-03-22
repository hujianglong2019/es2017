using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;

public class UIChampionshipJourneyItem : MonoBehaviour
{
    public UICupIcon _cupIcon;
    public Image _cup;
    public Image[] _bgs;
    public Text _optimal, _recent, _aggregate;

    public Color _goldColor, _silverColor, _bronzeColor, _normalColor;

    public void Show(EMCup cup)
    {
        _cupIcon.Show(cup.cupID);

        EMCup.EMCupHistoryDetail bestHistory = cup.PlayerHistory._bestRank;

        if (null == bestHistory || bestHistory._rank > 3)
        {
            _cup.sprite = ResourceManager.FindSprite("UI/cup", "cup_4");
            _cup.color = new Color(0, 0, 0, 88f / 255);
            foreach (var bg in _bgs)
            {
                bg.color = _normalColor;
            }
            _bgs[0].gameObject.SetActive(false);
        }
        else
        {
            _cup.sprite = ResourceManager.FindSprite("UI/cup", "cup_" + bestHistory._rank.ToString());
            _cup.color = Color.white;
            if (bestHistory._rank == 1)
            {
                foreach (var bg in _bgs)
                {
                    bg.color = _goldColor;
                }
                _bgs[0].gameObject.SetActive(true);
            }
            else if (bestHistory._rank == 2)
            {
                foreach (var bg in _bgs)
                {
                    bg.color = _silverColor;
                }
                _bgs[0].gameObject.SetActive(true);
            }
            else if (bestHistory._rank == 3)
            {
                foreach (var bg in _bgs)
                {
                    bg.color = _bronzeColor;
                }
                _bgs[0].gameObject.SetActive(true);
            }
        }

        if (null != bestHistory)
            _optimal.text = bestHistory._time.Year.ToString() + " " + GetRankText(bestHistory._rank, cup);
        else
            _optimal.text = "-";

        EMCup.EMCupHistoryDetail recentHistory = cup.PlayerHistory._recentRank;
        if (null != recentHistory)
            _recent.text = recentHistory._time.Year.ToString() + " " + GetRankText(recentHistory._rank, cup);
        else
            _recent.text = "-";

        _aggregate.text = GetAggregateText(cup.PlayerHistory);
    }

    string GetRankText(int rank, EMCup cup)
    {
        if (rank == 1)
        {
            return Language.Instance.GetText("STRINGS.UI.SPONSOR.CUP1ST");
        }
        else if (rank <= 2)
        {
            return Language.Instance.GetText("STRINGS.UI.SPONSOR.CUP2ND");
        }
        else if (rank <= 3)
        {
            if(LuaManager.Instance.IsCupHasThirdRank(cup.cupID))
                return Language.Instance.GetText("STRINGS.UI.SPONSOR.CUP3RD");
            else
                return Language.Instance.GetText("STRINGS.UI.SPONSOR.CUP4TH");
        }
        else if (rank <= 4)
        {
            return Language.Instance.GetText("STRINGS.UI.SPONSOR.CUP4TH");
        }
        else if (rank <= 8)
        {
            return Language.Instance.GetText("STRINGS.UI.SPONSOR.CUP8TH");
        }
        else if (rank <= 16)
        {
            return Language.Instance.GetText("STRINGS.UI.SPONSOR.CUP16TH");
        }
        else
            return Language.Instance.GetText("STRINGS.UI.SPONSOR.CUPJOINED");
    }

    string GetAggregateText(EMCup.EMCupHistory history)
    {
        if (history._1stTimes == 0 && history._2ndTimes == 0 && history._3rdTimes == 0)
            return "-";
        else
        {
            string result = "";
            if (history._1stTimes > 0)
                return result += string.Format(Language.Instance.GetText("STRINGS.UI.CHAMPION.CUP1STTIMES"), history._1stTimes.ToString());

            if (history._2ndTimes > 0)
                return result += string.Format(Language.Instance.GetText("STRINGS.UI.CHAMPION.CUP2NDTIMES"), history._2ndTimes.ToString());

            if (history._3rdTimes > 0)
                return result += string.Format(Language.Instance.GetText("STRINGS.UI.CHAMPION.CUP4THTIMES"), history._3rdTimes.ToString());

            return result;
        }
    }
}
