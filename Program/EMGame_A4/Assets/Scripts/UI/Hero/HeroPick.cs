using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class HeroPick : MonoBehaviour
{
    public HeroBanPick _banPick;
    [HideInInspector]
    public int PickNum = 3;
    [HideInInspector]
    public int b = 0;
    [HideInInspector]
    public Action OnPickChanged;
    [HideInInspector]
    public Button currentBtn;
    [HideInInspector]
    public int[] Minus = new int[] { 1, 2, 2 };//blue pick num 1,2,2
    [HideInInspector]
    public int timePick = 5;
    public Text _time;
    
    private int LastBanNum = 0;
    private int a = 0;
    
    // Use this for initialization
    private void Awake()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).GetComponent<HeroPickItem>()._addBTN.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, _banPick.DoHand);
            transform.GetChild(i).GetComponent<HeroPickItem>()._addBTN.interactable = false;
        }
    }

    public void ResetData()
    {
        timePick = 5;
        PickNum = 3;
        LastBanNum = 0;
        a = 0;
        b = 0;
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).GetComponent<HeroPickItem>()._addBTN.interactable = false;
        }
    }

    IEnumerator StartBanPick()
    {       
        while (PickNum > 0 && timePick > 0)
        {
            if (LastBanNum != PickNum)
            {
                Show(Minus[3 - PickNum]);
                LastBanNum = PickNum;
                _banPick.ShowTip("word.bluepick");
                _banPick.SideChangeColor(false, true);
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
            DoBluePick();
            _banPick.StartPickRoutine();
            stop();
        }
    }

    public void HideBtnTip()
    {
        if (PickNum == 3)
        {
            if (currentBtn != null)
                currentBtn.interactable = false;
            if (transform.GetChild(0).GetComponent<HeroPickItem>()._tip.activeSelf)
                transform.GetChild(0).GetComponent<HeroPickItem>()._tip.SetActive(false);
        }
        else if(PickNum == 2)
        {
            transform.GetChild(1).GetComponent<HeroPickItem>()._addBTN.interactable = false;
            transform.GetChild(2).GetComponent<HeroPickItem>()._addBTN.interactable = false;
            if (transform.GetChild(1).GetComponent<HeroPickItem>()._tip.activeSelf)
                transform.GetChild(1).GetComponent<HeroPickItem>()._tip.SetActive(false);
            if (transform.GetChild(2).GetComponent<HeroPickItem>()._tip.activeSelf)
                transform.GetChild(2).GetComponent<HeroPickItem>()._tip.SetActive(false);
        }
        else if (PickNum == 1)
        {
            transform.GetChild(3).GetComponent<HeroPickItem>()._addBTN.interactable = false;
            transform.GetChild(4).GetComponent<HeroPickItem>()._addBTN.interactable = false;
            if (transform.GetChild(3).GetComponent<HeroPickItem>()._tip.activeSelf)
                transform.GetChild(3).GetComponent<HeroPickItem>()._tip.SetActive(false);
            if (transform.GetChild(4).GetComponent<HeroPickItem>()._tip.activeSelf)
                transform.GetChild(4).GetComponent<HeroPickItem>()._tip.SetActive(false);
        }
        _banPick._selectHeroTip.SetActive(false);
    }

    public void ShowBtnTip()
    {
        if (PickNum == 3)//蓝色方三次pick的个数为1，2，2. 只有picknum == 3 的时候是一个，其它都是两个。
        {
            currentBtn = transform.GetChild(0).GetComponent<HeroPickItem>()._addBTN;
            currentBtn.interactable = true;
            if (!transform.GetChild(0).GetComponent<HeroPickItem>()._tip.activeSelf)
                transform.GetChild(0).GetComponent<HeroPickItem>()._tip.SetActive(true);
        }
        else if (PickNum == 2)
        {
            transform.GetChild(1).GetComponent<HeroPickItem>()._addBTN.interactable = true;
            transform.GetChild(2).GetComponent<HeroPickItem>()._addBTN.interactable = true;
            if (!transform.GetChild(1).GetComponent<HeroPickItem>()._tip.activeSelf)
                transform.GetChild(1).GetComponent<HeroPickItem>()._tip.SetActive(true);
            if (!transform.GetChild(2).GetComponent<HeroPickItem>()._tip.activeSelf)
                transform.GetChild(2).GetComponent<HeroPickItem>()._tip.SetActive(true);
        }
        else if (PickNum == 1)
        {
            transform.GetChild(3).GetComponent<HeroPickItem>()._addBTN.interactable = true;
            transform.GetChild(4).GetComponent<HeroPickItem>()._addBTN.interactable = true;
            if (!transform.GetChild(3).GetComponent<HeroPickItem>()._tip.activeSelf)
                transform.GetChild(3).GetComponent<HeroPickItem>()._tip.SetActive(true);
            if (!transform.GetChild(4).GetComponent<HeroPickItem>()._tip.activeSelf)
                transform.GetChild(4).GetComponent<HeroPickItem>()._tip.SetActive(true);
        }
        _banPick._selectHeroTip.SetActive(true);
        stop();
    }

    public void DoBluePick()
    {
        if (PickNum > 0)
        {
            if (Minus[3 - PickNum] == 1)
            {
                b += 1;
                AIBanBlue(b-1);
            }
            else //2
            {
                b += 2;
                AIBanBlue(b-2);//第二次2个 a=3 队伍里第2个跟第3个队员   第三次2个 a=5 队伍里第4个跟第5个队员
                AIBanBlue(b-1);
            }
            HideBtnTip();
            PickNum--;
        }
    }

    public void start()
    {
        StartCoroutine("StartBanPick");
    }

    public void stop()
    {
        StopCoroutine("StartBanPick");
    }

    void AIBanBlue(int pos)
    {
        List<int> GMpick = new List<int>();
        for (int i = 0; i < GameManager.Instance._game.GetPlayerTeam()._data.GetPosHerosPick(pos).Count; i++)
        {
            GMpick.Add(GameManager.Instance._game.GetPlayerTeam()._data.GetPosHerosPick(pos)[i]);
        }
        if (GMpick.Count > 0)
        {
            for (int i = 0; i < GMpick.Count; i++)
            {
                if (_banPick.TotleBan.Contains(GMpick[i]) || _banPick.HaveSelect(GMpick[i]) || GMpick[i] == 0) //双方没ban也没选
                {
                    continue;
                }
                else
                {
                    _banPick._bluePickList.Add(GMpick[i]);
                    transform.GetChild(pos).GetComponent<HeroPickItem>()._icon.Show(GMpick[i]);
                    transform.GetChild(pos).GetComponent<HeroPickItem>()._icon.Name.gameObject.SetActive(true);
                    return;
                }

            }
        }

        _banPick._bluePickList.Add(_banPick.PickSelectFormPool());//随机一个没被双方ban或者选的英雄
        transform.GetChild(pos).GetComponent<HeroPickItem>()._icon.Show(_banPick._bluePickList[pos]);
        transform.GetChild(pos).GetComponent<HeroPickItem>()._icon.Name.gameObject.SetActive(true);
    }
    void Show(int num)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).GetComponent<HeroPickItem>()._icon._select.SetActive(false);
            _banPick._redPick.GetChild(i).GetComponent<HeroPickItem>()._icon._select.SetActive(false);
        }
        for (int i = a; i < a+num; i++)
        {
            transform.GetChild(i).GetComponent<HeroPickItem>()._icon.gameObject.SetActive(true);
            transform.GetChild(i).GetComponent<HeroPickItem>()._icon._select.SetActive(true);
        }
        a += num;
    }
}
