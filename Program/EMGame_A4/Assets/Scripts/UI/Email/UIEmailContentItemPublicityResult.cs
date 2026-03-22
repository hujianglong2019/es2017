using UnityEngine;
using System;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentItemPublicityResult : UIEmailContentItem
{
    public EmailData.PublicityData _publicityData;
    public Image[] value;
    public Text[] clubName;
    public RectTransform[] _small;
    public RectTransform[] _arrow;
    public Text _emailContent;
    public UIMultilayerTag[] _tags;
    public UIMultilayerTag[] _faceTags;
    public float speed = 0.2f;
 
    void Update()
    {
        if (_publicityData != null && _data.Responed)
        {
            Setaddbar(true);
        }
    }

    void Setaddbar(bool Ifadd)
    {

        for (int i = 0; i < _publicityData._addImpression.Length; i++)
        {
            //各个值显示(动态增加)
            value[i].gameObject.SetActive(true);
            float heightScale = 0.0f;
            if (Ifadd)
                heightScale = (float)_publicityData._addImpression[i];
            float nowScale = heightScale + _publicityData._mediaImpression[i];
            int maxLevel = LuaManager.Instance._impressionLevel.Count;
            if (nowScale > LuaManager.Instance._impressionLevel[maxLevel].value[1])
                nowScale = LuaManager.Instance._impressionLevel[maxLevel].value[1];
            else if (nowScale < LuaManager.Instance._impressionLevel[1].value[0])
                nowScale = LuaManager.Instance._impressionLevel[1].value[0];
            Vector3 targetWidth = new Vector3(1, (nowScale) / 125, 1);
            value[i].GetComponent<RectTransform>().localScale = Vector3.MoveTowards(value[i].GetComponent<RectTransform>().localScale, targetWidth, Time.deltaTime * speed);

            //笑脸位置
            Vector2 pos = value[i].GetComponent<RectTransform>().anchoredPosition;
            float y = value[i].GetComponent<RectTransform>().rect.height * value[i].GetComponent<RectTransform>().localScale.y;
            pos.y += y;
            pos.x += value[i].GetComponent<RectTransform>().rect.width / 2 * value[i].GetComponent<RectTransform>().localScale.x;
            _small[i].anchoredPosition = pos;

            //箭头位置
            Vector2 pos2 = value[i].GetComponent<RectTransform>().anchoredPosition;
            float y2 = value[i].GetComponent<RectTransform>().rect.height * value[i].GetComponent<RectTransform>().localScale.y;
            pos2.y += y2;
            _arrow[i].anchoredPosition = pos2;
            _arrow[i].gameObject.SetActive(true);

            //1.title 位置  2.背景的颜色
            if (value[i].GetComponent<RectTransform>().localScale.y > 0)
            {
                _arrow[i].GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0);
                value[i].GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/Common", "bg_title13");
                clubName[i].transform.localPosition = new Vector3(value[i].transform.localPosition.x, value[i].transform.localPosition.y, value[i].transform.localPosition.z);
                clubName[i].GetComponent<RectTransform>().pivot = new Vector2(0.5F, 1F);
            }
            else
            {
                _arrow[i].GetComponent<RectTransform>().pivot = new Vector2(0.5f, 1);
                value[i].GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/Common", "bg_title12");
                clubName[i].transform.localPosition = new Vector3(value[i].transform.localPosition.x, value[i].transform.localPosition.y, value[i].transform.localPosition.z);
                clubName[i].GetComponent<RectTransform>().pivot = new Vector2(0.5F, 0F);
            }

            //3.笑脸的显示
            float currentValue = value[i].GetComponent<RectTransform>().localScale.y * 125;
            LuaManager.CfgImpressionLevel im = LuaManager.Instance.GetImpressionLevelByValue((int)currentValue);

            if (im.impressionLevel < 3)
            {
                _small[i].GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/Common", "face_3");
            }
            else if (im.impressionLevel < 6)
            {
                _small[i].GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/Common", "face_2");
            }
            else 
            {
                _small[i].GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/Common", "face_1");
            }

            if (_tags[i] != null)
            {
                string desc = "";
                desc = Language.Instance.GetText(im.name) + "\n" + Language.Instance.GetText(LuaManager.Instance.GetCurrentLevelDescripetion(im.impressionLevel)[i]);
                _tags[i].hint[0] = desc;
            }

            if (_faceTags[i] != null)
            {
                string desc = "";
                desc = Language.Instance.GetText(im.name) + "\n" + Language.Instance.GetText(LuaManager.Instance.GetCurrentLevelDescripetion(im.impressionLevel)[i]);
                _faceTags[i].hint[0] = desc;
            }
            if (Ifadd)
            {
                //4.增长程度的显示
                if (_publicityData._addImpression[i] >= LuaManager.Instance._mediaProfit[LuaManager.Instance._mediaProfit.Count - 1].profitMin)
                {
                    for (int ci = 0; ci < _arrow[i].transform.childCount; ci++)
                    {
                        _arrow[i].transform.GetChild(ci).gameObject.SetActive(true);
                        _arrow[i].transform.GetChild(ci).GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/Common", "btn_arrow9");
                    }
                }
                else if (_publicityData._addImpression[i] > 0)
                {
                    _arrow[i].gameObject.SetActive(true);
                    for (int ci = 0; ci < _arrow[i].transform.childCount; ci++)
                    {
                        _arrow[i].transform.GetChild(ci).gameObject.SetActive(false);
                    }
                    _arrow[i].GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/Common", "btn_arrow9");

                }
                else if (_publicityData._addImpression[i] == 0)
                {
                    _arrow[i].gameObject.SetActive(false);
                }
                else if (_publicityData._addImpression[i] < 0)
                {
                    _arrow[i].gameObject.SetActive(true);
                    for (int ci = 0; ci < _arrow[i].transform.childCount; ci++)
                    {
                        _arrow[i].transform.GetChild(ci).gameObject.SetActive(false);
                    }
                    _arrow[i].GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/Common", "btn_arrow10");

                }
                else
                {
                    for (int ci = 0; ci < _arrow[i].transform.childCount; ci++)
                    {
                        _arrow[i].transform.GetChild(ci).gameObject.SetActive(false);
                    }
                }
            }
            else
            {
                _arrow[i].gameObject.SetActive(false);
            }

        }
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);

 
        _publicityData = data.data as EmailData.PublicityData;

        //1.邮件内容
        _emailContent.GetComponent<Text>().text = string.Format(Language.Instance.GetText(data.content), Utility.FormatDateTime(_publicityData.startTime), Language.Instance.GetText(LuaManager.Instance._mediaPublicity[_publicityData.mediaId].name)); ;

        //2.好感度的对象
        for (int i = 0; i < _publicityData._mediaImpression.Length; i++)
        {
            clubName[i].GetComponent<Text>().text = Language.Instance.GetText("STRINGS.UI.BUSINESS." + ((EMMediaAudience)(i + 1)).ToString().ToUpper());
        }

        //3.初始值显示
        for (int i = 0; i < _publicityData._mediaImpression.Length; i++)
        {
            Vector3 targetWidth = new Vector3(1, (float)_publicityData._mediaImpression[i]/ 125, 1);
            value[i].GetComponent<RectTransform>().localScale = targetWidth;
        }
        Setaddbar(false);
 
    }

}
