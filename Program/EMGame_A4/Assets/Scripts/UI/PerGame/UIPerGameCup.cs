using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIPerGameCup : MonoBehaviour
{
    public UICupIcon _cupIcon;

    public UIPerGameCupSponsorItem[] _sponsorSelectItems;
    public GameObject _sponsorCover, _noAvaliableSponsor, _lock1, _lock2;

    public UIScrollView2 _recordScroll;
    public Text _score;

    public Text _round;

    private bool _init;
    private EMMatch _match;
    private int _recordCount;
    protected int _cupID = -1;

    void Init()
    {
        if(!_init)
        {
            _recordScroll.Init(new UIScrollView2.ItemUpdateDeleget(OnRecordUpdate));

            _init = true;
        }
    }

	public void Show(EMMatch match)
    {
        Init();

        int sponsorSelectIndex = GameManager.Instance._game._sponsorManager._cupSponsorSelectIndex;

        _match = match;
        EMCup cup = EMCup.GetCup(match._cupID);

        _cupIcon.Show(match._cupID);

        _round.text = cup.GetMatchRoundIndexStr(match);

        //Show Sponsor Bonus Detail
        for (int i = 0; i < _sponsorSelectItems.Length; i++)
        {
            _sponsorSelectItems[i].gameObject.SetActive(false);
        }

        int count = 0;
        EMSponsorManager.CupSponsorData[] sponsors = GameManager.Instance._game._sponsorManager._cupSponsors;
        for (int i = 0; i < 2; i++)
        {
            if (i < sponsors.Length && sponsors[i].id > 0)
            {
                count++;
                _sponsorSelectItems[i].Show(cup, sponsors[i], i == sponsorSelectIndex);
                _sponsorSelectItems[i].gameObject.SetActive(true);
            }
        }

        if (_sponsorSelectItems[0].gameObject.activeSelf)
            _sponsorSelectItems[1].GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -133);
        else
            _sponsorSelectItems[1].GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 44.7f);

        _noAvaliableSponsor.SetActive(count <= 0);
        _sponsorCover.SetActive(cup.sponsorLocked);
        _lock1.SetActive(cup.sponsorLocked);
        _lock2.SetActive(cup.sponsorLocked);

        if (null != match.Result)
        {
            _score.text = match.Result.scroe[0].ToString() + " - " + match.Result.scroe[1].ToString();
            _recordCount = match.Result.history.Count;
            _recordScroll.Reload(_recordCount);
        }
        else
        {
            _score.text = "0 - 0";
            _recordCount = 0;
            _recordScroll.Reload(0);
        }

        if (!cup.sponsorLocked && sponsorSelectIndex == -1 && sponsors[0].id > 0)
        {
            SelectSponsor(0);
        }
    }

    bool OnRecordUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _recordCount)
            return false;

        item.GetComponent<UIPerGameCupRecordItem>().Show(_match, index);

        return true;
    }

    public void SelectSponsor(int index)
    {
        for (int i = 0; i < _sponsorSelectItems.Length; i++)
        {
            if (i == index)
            {
                if (!_sponsorSelectItems[i].Select)
                {
                    _sponsorSelectItems[i].Show(true);
                    if (null != GameManager.Instance._game._sponsorManager._cupSponsors && GameManager.Instance._game._sponsorManager._cupSponsors.Length > index)
                    {
                        GameManager.Instance._game._sponsorManager._cupSponsorSelectIndex = index;
                    }
                }
                else
                {
                    _sponsorSelectItems[i].Show(false);
                    if (null != GameManager.Instance._game._sponsorManager._cupSponsors && GameManager.Instance._game._sponsorManager._cupSponsors.Length > index)
                    {
                        GameManager.Instance._game._sponsorManager._cupSponsorSelectIndex = -1;
                    }
                }
            }
            else
            {
                _sponsorSelectItems[i].Show(false);
            }
        }
    }
}
