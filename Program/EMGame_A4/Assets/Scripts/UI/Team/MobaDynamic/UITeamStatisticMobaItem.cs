using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System;
using XL.Game.Language;

public class UITeamStatisticMobaItem : MonoBehaviour
{
    public UITeamMemberHead _head;
    public HeroIcon _heroIcon;
    public Text _position;
    public Transform _slider;
    public UITeamStatisticMoba _statisticManager;
    private Color BlueColor1 = new Color(41 / 255f, 192 / 255f, 207 / 255f, 1);
    private Color BlueColor2 = new Color(44 / 255f, 113 / 255f, 121 / 255f, 1);
    private Color RedColor1 = new Color(203 / 255f, 48 / 255f, 69 / 255f, 1);
    private Color RedColor2 = new Color(124 / 255f, 45 / 255f, 56 / 255f, 1);
    
    private void Awake()
    {

    }

    public void Show(MobaCorePlayer player)
    {
        EMTeamMember member = player._teamMember;
        _head.Show(member);

        if(MobaUIController.Instance._careerMode)
            _heroIcon.Show(player._mobaPlayerChampionNew._champion.ID);
        else
            _heroIcon.Show(player._mobaPlayerChampion._champion.id);
        _position.text = player._playerPositionStr;
        //SetSliders();
    }

    public void SetSliders(float maxLength)
    {
        for (int i = 0; i < _slider.childCount; i++)
        {
            _slider.GetChild(i).gameObject.SetActive(false);
        }
        int indexID = int.Parse(transform.name);
        if (indexID < 0)
            return;
        for (int i = 0; i < _statisticManager.ToggleOnEnum.Count; i++)
        {
            _slider.GetChild(i).gameObject.SetActive(true);
            _slider.GetChild(i).name = _statisticManager.ToggleOnEnum[i].ToString();//named for easy to find the corret slider item
            
            _slider.GetChild(i).GetComponent<LayoutElement>().minHeight = 30 / _statisticManager.ToggleOnEnum.Count;// set item height

            float perCM = 0;
            if(maxLength > 1140)
                perCM = maxLength / 1140;//每一个长度单位的伤害。两条直线的间距为142.5f
            if (perCM < 1)
                perCM = 1;
            if (transform.parent.name == "TeamBlue")//蓝队
            {
                if (_statisticManager.ToggleOnEnum[i] == 1)
                {
                    _slider.Find("1").GetComponent<LayoutElement>().minWidth = MobaGame.Instance.GetPlayer(0, indexID).OutPut/perCM;//输出slider长度
                    _slider.Find("1").GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector2(_slider.Find("1").GetComponent<LayoutElement>().minWidth + 10, 0);//set slider name text position
                    _slider.Find("1").GetChild(0).GetComponent<Text>().text = MobaGame.Instance.GetPlayer(0, indexID).OutPut.ToString("0");//输出text
                    _slider.Find("1").GetComponent<Image>().color = BlueColor1;
                }
                else
                {
                    _slider.Find("2").GetComponent<LayoutElement>().minWidth = MobaGame.Instance.GetPlayer(0, indexID).SufferDamage / perCM;//承受伤害slider长度
                    _slider.Find("2").GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector3(_slider.Find("2").GetComponent<LayoutElement>().minWidth + 10, 0, 0);//set slider name text position
                    _slider.Find("2").GetChild(0).GetComponent<Text>().text = MobaGame.Instance.GetPlayer(0, indexID).SufferDamage.ToString("0");//承受伤害text
                    _slider.Find("2").GetComponent<Image>().color = BlueColor2;
                }
            }
            else//红队
            {
                if (_statisticManager.ToggleOnEnum[i] == 1)
                {
                    _slider.Find("1").GetComponent<LayoutElement>().minWidth = MobaGame.Instance.GetPlayer(1, indexID).OutPut / perCM;
                    _slider.Find("1").GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector3(_slider.Find("1").GetComponent<LayoutElement>().minWidth + 10, 0, 0);//set slider name text position
                    _slider.Find("1").GetChild(0).GetComponent<Text>().text = MobaGame.Instance.GetPlayer(1, indexID).OutPut.ToString("0");
                    _slider.Find("1").GetComponent<Image>().color = RedColor1;
                }
                else
                {
                    _slider.Find("2").GetComponent<LayoutElement>().minWidth = MobaGame.Instance.GetPlayer(1, indexID).SufferDamage/perCM;
                    _slider.Find("2").GetChild(0).GetComponent<RectTransform>().anchoredPosition = new Vector3(_slider.Find("2").GetComponent<LayoutElement>().minWidth + 10, 0, 0);//set slider name text position
                    _slider.Find("2").GetChild(0).GetComponent<Text>().text = MobaGame.Instance.GetPlayer(01, indexID).SufferDamage.ToString("0");
                    _slider.Find("2").GetComponent<Image>().color = RedColor2;
                }
            }
            

        }

        for (int i = 0; i < 2; i++)
        {
            if(_slider.GetChild(i).name == "1")
                _slider.GetChild(i).SetSiblingIndex(0);//位置按照toggle的顺序来，输出第一，承受伤害第二
        }
    }
}
