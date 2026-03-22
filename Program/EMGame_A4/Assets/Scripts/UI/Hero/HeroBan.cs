using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class HeroBan : MonoBehaviour
{
    public HeroBanPick _banPick;
    public Action OnBanChanged;
    public Text _time;
    [HideInInspector]
    public int timePick = 5;
    [HideInInspector]
    public int BanNum = 3;
    [HideInInspector]
    public Button currentBtn;
    private int LastBanNum = 0;

    // Use this for initialization
    private void Awake()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).GetComponent<HeroBanItem>()._addBTN.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, _banPick.DoHand);
            transform.GetChild(i).GetComponent<HeroBanItem>()._addBTN.interactable = false;
        }
    }

    public void ResetData()
    {
        timePick = 5;
        BanNum = 3;
        LastBanNum = 0;
        _time.gameObject.SetActive(true);
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).GetComponent<HeroBanItem>()._addBTN.interactable = false;
        }
    }
    

    IEnumerator StartBanPick()
    {

        if (_banPick._isHand)
        {
            _banPick._autoBtn.transform.GetChild(0).gameObject.SetActive(false);
            _banPick._handBtn.transform.GetChild(0).gameObject.SetActive(true);
        }
        else
        {
            _banPick._autoBtn.transform.GetChild(0).gameObject.SetActive(true);
            _banPick._handBtn.transform.GetChild(0).gameObject.SetActive(false);
        }
        
        while (BanNum > 0 && timePick > 0)
        {
            if (LastBanNum != BanNum)
            {
                Show(3 - BanNum);
                LastBanNum = BanNum;
                _banPick.ShowTip("word.blueban");
                _banPick.SideChangeColor(true, true);
                _time.text = "--";
                yield return new WaitForSeconds(2.0f);
            }
            if (_banPick._isHand)
            {
                ShowBtnTip();
            }
            else
            {
                HideBtnTip();
            }
            
            _time.text = timePick.ToString();
            yield return new WaitForSeconds(1);
            timePick--;
        }
        if (timePick == 0)
        {
            timePick = 5;
            DoBlueBan();
            _banPick.StartBanRoutine();
            Stop();
        }
    }

    public void HideBtnTip()
    {
        if (currentBtn != null)
            currentBtn.interactable = false;
        if (transform.GetChild(3 - BanNum).GetComponent<HeroBanItem>()._tip.activeSelf)
            transform.GetChild(3 - BanNum).GetComponent<HeroBanItem>()._tip.SetActive(false);
        _banPick._selectHeroTip.SetActive(false);
    }

    public void ShowBtnTip()
    {
        currentBtn = transform.GetChild(3 - BanNum).GetComponent<HeroBanItem>()._addBTN;
        currentBtn.interactable = true;
        if (!transform.GetChild(3 - BanNum).GetComponent<HeroBanItem>()._tip.activeSelf)
            transform.GetChild(3 - BanNum).GetComponent<HeroBanItem>()._tip.SetActive(true);
        _banPick._selectHeroTip.SetActive(true);
        Stop();
    }

    public void DoBlueBan()
    {
        AIBanBlue();
        HideBtnTip();
        BanNum--;
    }

    public void start()
    {
        StartCoroutine("StartBanPick");
    }

    public void Stop()
    {
        StopCoroutine("StartBanPick");
    }

    void AIBanBlue()
    {
        List<int> GMban = new List<int>();
        for (int i = 0; i < GameManager.Instance._game.GetPlayerTeam()._data.banList.Length; i++)
        {
            GMban.Add(GameManager.Instance._game.GetPlayerTeam()._data.banList[i]);
        }
        if (GMban.Count > 0)
        {
            for (int i = 0; i < GMban.Count; i++)
            {
                if (_banPick.TotleBan.Contains(GMban[i]) || GMban[i] == 0)
                {
                    continue;
                } 
                else
                {
                    _banPick.TotleBan.Add(GMban[i]);
                    if (OnBanChanged != null)
                        OnBanChanged();
                    return;
                }

            }
        }

        _banPick.TotleBan.Add(_banPick.SelectFormPool());
        if (OnBanChanged != null)
            OnBanChanged();
    }

    void Show(int j)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).GetComponent<HeroBanItem>()._icon._select.SetActive(false);
        }
        transform.GetChild(j).GetComponent<HeroBanItem>()._icon.gameObject.SetActive(true);
        transform.GetChild(j).GetComponent<HeroBanItem>()._icon._select.SetActive(true);
    }
}
