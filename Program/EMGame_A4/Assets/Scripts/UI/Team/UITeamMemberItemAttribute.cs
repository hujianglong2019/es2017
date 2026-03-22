using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using XL.Game.Language;

public class UITeamMemberItemAttribute : MonoBehaviour
{
    private EMTeamMember _member;
    public List<Text> _abilityNames, _abilityValues;
    public UIPolygon _polygon;

    void Awake()
    {
        //foreach (var item in _abilityItemList)
        //{
        //    item.gameObject.SetActive(false);
        //}

        //int it = 0;
        //foreach (EMGameAblilityFps ablility in Enum.GetValues(typeof(EMGameAblilityFps)))
        //{
        //    if(ablility  != EMGameAblilityFps.NONE && ablility != EMGameAblilityFps.other)
        //    {
        //        _abilityItemList[it].GetComponent<Text>().ShowText("word." + ablility.ToString() + ":");
        //        _abilityItemList[it].gameObject.SetActive(true);
        //        it++;
        //    }
        //}
    }

    void OnEnable()
    {
        StartCoroutine(PolygonCO());
    }

    void OnDisable()
    {
        StopCoroutine(PolygonCO());
    }

    public void Show(EMTeamMember member)
    {
        _member = member;

        EMGameType gameType = EMGameType.MOBA;
        if (GameManager.Exists)
        {
            if (GameManager.Instance._gameMode == GameMode.Club)
                gameType = GameManager.Instance._game.gameType;
            else
                gameType = EMGameType.MOBA;
        }

        bool known = member.Knowledge == 1;
        bool unknown = member.Knowledge == 0;

        for (int i = 0; i < member._data.abilityNew.Length; i++)
        {
            if (gameType == EMGameType.MOBA)
                _abilityNames[i].ShowText("STRINGS.CONFIG.MOBA_ABILITY." + ((EMGameAblilityMoba)(i + 1)).ToString().ToUpper());
            else
                _abilityNames[i].ShowText("STRINGS.CONFIG.FPS_ABILITY." + ((EMGameAblilityFps)(i + 1)).ToString().ToUpper());

            bool clear = known || member.AbilityClearIndex.Contains(i);

            if (known)
            {
                _abilityValues[i].text = ((int)member._data.abilityNew[i]).ToString();
            }
            else if (unknown)
            {
                _abilityValues[i].text = Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.UNKNOWN");
            }
            else
            {
                _abilityValues[i].text = clear ? ((int)member._data.abilityNew[i]).ToString() : (_member.AbilityRandomMin[i] + "-" + _member.AbilityRandomMax[i]);
            }

            float addValue = 0;
            if (clear)
            {
                member.GetMoraleAblilityBuffer().TryGetValue(i, out addValue);
                if (addValue != 0)
                {
                    if (addValue <= -1)
                    {
                        _abilityValues[i].text = _abilityValues[i].text + "<color=#FF0000>↓" + (-(int)addValue).ToString() + "</color>";
                    }
                    else if (addValue >= 1)
                    {
                        _abilityValues[i].text = _abilityValues[i].text + "<color=#00FF00>↑" + ((int)addValue).ToString() + "</color>";
                    }
                }
            }

            if (known || member.AbilityClearIndex.Count >= member._data.abilityNew.Length)
            {
                _polygon.VerticesDistances[i] = (member._data.abilityNew[i] + addValue) / 100;
            }
            else
            {
                _polygon.VerticesDistances[i] = 0;
            }

            UIHintCustom hint = _abilityNames[i].GetComponent<UIHintCustom>();
            if(null != hint)
            {
                if (gameType == EMGameType.MOBA)
                    hint._content = "STRINGS.CONFIG.MOBA_ABILITY_DESC." + ((EMGameAblilityMoba)(i + 1)).ToString().ToUpper();
                else
                    hint._content = "STRINGS.CONFIG.FPS_ABILITY_DESC." + ((EMGameAblilityFps)(i + 1)).ToString().ToUpper();
            }
        }

        _polygon.Refresh();
    }

    IEnumerator PolygonCO()
    {
        yield return null;
        _polygon.Refresh();
        yield break;
    }

    /**
    public void Show(EMTeamMember member)
    {
        _member = member;

        foreach(var item in _abilityItemList)
        {
            item.gameObject.SetActive(false);
        }

        if (null == _member)
            return;

        bool isFps = true;
        if(_member._data.game == EMGameType.FPS)
        {
            int i = 0;
            foreach (EMGameAblilityFps ablility in Enum.GetValues(typeof(EMGameAblilityFps)))
            {
                if (ablility != EMGameAblilityFps.NONE && ablility != EMGameAblilityFps.other)
                {
                    if (null != _abilityItemList[i].GetComponent<UIHintCustom>())
                        _abilityItemList[i].GetComponent<UIHintCustom>()._content = "word." + ablility.ToString() + "des";

                    _abilityItemList[i].GetComponent<TextScript>().ShowText("word." + ablility.ToString() + ":");
                    _abilityItemList[i].gameObject.SetActive(true);
                    i++;
                }
            }
        }
        else if (_member._data.game == EMGameType.MOBA)
        {
            int i = 0;
            foreach (EMGameAblilityMoba ablility in Enum.GetValues(typeof(EMGameAblilityMoba)))
            {
                if (i >= _abilityItemList.Count)
                    break;

                if (ablility != EMGameAblilityMoba.NONE && ablility != EMGameAblilityMoba.other)
                {
                    _abilityItemList[i].GetComponent<UIHintCustom>()._content = "word." + ablility.ToString() + "des";
                    _abilityItemList[i].GetComponent<TextScript>().ShowText("word." + ablility.ToString() + ":");
                    _abilityItemList[i].gameObject.SetActive(true);
                    i++;
                }
            }
            isFps = false;
        }

        if(member._data.abilityNew!=null)
        {
            bool known = member.Knowledge == 1;
            bool unknown = member.Knowledge == 0;
            bool reduce = member.MentalFitness <= 100 || member.BodyFitness <= 100;
            for (int i = 0; i < member._data.abilityNew.Length; i++)
            {
                if (i >= _abilityItemList.Count)
                    break;

                //for(int j=0;j< _abilityItemList[i].childCount;j++)
                //{
                //    _abilityItemList[i].GetChild(j).gameObject.SetActive(false);
                //}

                bool clear = known || member.AbilityClearIndex.Contains(i);

                if(known)
                {
                    _abilityItemList[i].FindChild("Text").GetComponent<Text>().text = ((int)member._data.abilityNew[i]).ToString();
                }
                else if (unknown)
                    _abilityItemList[i].FindChild("Text").GetComponent<Text>().text = Language.Instance.GetText("word.unknown");
                else
                {
                    _abilityItemList[i].FindChild("Text").GetComponent<Text>().text = clear ? ((int)member._data.abilityNew[i]).ToString() : (_member.AbilityRandomMin[i] + "-" + _member.AbilityRandomMax[i]);
                }
                Transform slide = _abilityItemList[i].FindChild("slider");
                if (null != slide)
                {
                    if (clear)
                    {
                        float length = member._data.abilityNew[i] / 100;
                        slide.GetChild(0).localScale = new Vector3(length, 1, 1);
                    }
                    else
                    {
                        slide.GetChild(0).localScale = new Vector3(0, 1, 1);
                    }
                    Transform reduceText = _abilityItemList[i].FindChild("reduceText");
                    if (null != reduceText)
                    {
                        Image reduceImage = slide.GetChild(0).GetChild(0).GetComponent<Image>();
                        if (clear)
                        {
                            if (reduce)
                            {
                                float reduceValue = member._data.abilityNew[i] - (isFps ? member.GetAblilityFps(i) : member.GetAblilityMoba(i));
                                if (reduceValue >= 1)
                                {
                                    reduceImage.transform.localScale = new Vector3(reduceValue / member._data.abilityNew[i], 1, 1);
                                    reduceImage.color = Color.red;
                                    reduceText.GetComponent<Text>().text = "<color=#FF0000>↓" + ((int)reduceValue).ToString() + "</color>";
                                    reduceImage.gameObject.SetActive(true);
                                    reduceText.gameObject.SetActive(true);
                                }
                                else if (reduceValue <= -1)
                                {
                                    reduceImage.transform.localScale = new Vector3(reduceValue / member._data.abilityNew[i], 1, 1);
                                    reduceImage.color = Color.green;
                                    reduceText.GetComponent<Text>().text = "<color=#00FF00>↑" + ((int)-reduceValue).ToString() + "</color>";
                                    reduceImage.gameObject.SetActive(true);
                                    reduceText.gameObject.SetActive(true);
                                }
                                else
                                {
                                    reduceImage.gameObject.SetActive(false);
                                    reduceText.gameObject.SetActive(false);
                                }
                            }
                            else
                            {
                                reduceImage.gameObject.SetActive(false);
                                reduceText.gameObject.SetActive(false);
                            }
                        }
                        else
                        {
                            reduceImage.gameObject.SetActive(false);
                            reduceText.gameObject.SetActive(false);
                        }
                    }
                }
            }
               
        }
        
    }
    **/
    /**
    public void ShowTrainingResult(EMTeamMember member,TrainingData data,int index)//index 0 week 1 month 2 year
    {
        Show(member);

        if (null != member && member._data.abilityNew != null)
        {
            for (int i = 0; i < member._data.abilityNew.Length; i++)
            {
                float value;
                if(index==0)
                    value = data._latestWeekDataAdd[i];
                else if (index == 1)
                    value = data._latestMonthDataAdd[i];
                else 
                    value = data._latestYearDataAdd[i];

                _abilityItemList[i].GetChild(0).gameObject.SetActive(true);

                if (value>0)
                {
                    _abilityItemList[i].GetChild(0).GetComponent<Text>().text = "+" + value.ToString("F2");
                    _abilityItemList[i].GetChild(0).GetComponent<Text>().color = _color[1];

                    if(index == 0)
                    {
                        if (value > 1)
                            _abilityItemList[i].GetChild(1).gameObject.SetActive(true);
                        if(value >2)
                            _abilityItemList[i].GetChild(2).gameObject.SetActive(true);
                    }

                    if (index == 1)
                    {
                        if (value > 5)
                            _abilityItemList[i].GetChild(1).gameObject.SetActive(true);
                        if (value > 10)
                            _abilityItemList[i].GetChild(2).gameObject.SetActive(true);
                    }

                    if (index == 2)
                    {
                        if (value > 20)
                            _abilityItemList[i].GetChild(1).gameObject.SetActive(true);
                        if (value > 40)
                            _abilityItemList[i].GetChild(2).gameObject.SetActive(true);
                    }
                }
                   
                else if (value < 0)
                {
                    _abilityItemList[i].GetChild(0).GetComponent<Text>().text = value.ToString("F2");
                    _abilityItemList[i].GetChild(0).GetComponent<Text>().color = _color[2];
                }
                else
                {
                    _abilityItemList[i].GetChild(0).GetComponent<Text>().text = value.ToString("F2");
                    _abilityItemList[i].GetChild(0).GetComponent<Text>().color = _color[0];
                }
            }
        }
    }**/
}
