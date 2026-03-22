using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIEmailContentPlayerResearchFinished : UIEmailContentItem
{
    public Text _text;
    public UITeamMemberHead _head;

    public GameObject _skill, _understand, _levelup, _levelupSingle, _levelupMulti;
    public RectTransform _rectTransform;
    public RectTransform _rectLevelup;

    public UIHeroSkillItem _skillItem;
    public List<UITeamTacticsDevelopHereIcon> _understandings;
    public List<RectTransform> _understandingRects;
    public UIEmailContentPlayerResearchFinishedItem _levelupSingleItem;
    public List<UIEmailContentPlayerResearchFinishedItem> _levelupMultiItems;

    public UIHeroUnderstandItem _skillCost;

    public UITeamTacticsDevelopHereIcon _consume, _result;
    public Text _consumeText;

    private EMTeamMember _member;
    private EMResearchManager.Research _research;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent, data);

        List<object> emailData = null;

        if (data.data is EMResearchManager.Research)
            _research = data.data as EMResearchManager.Research;
        else
        {
            emailData = (List<object>)data.data;
            if(emailData[0] is EMResearchManager.ResearchNew)
                _research = emailData[0] as EMResearchManager.ResearchNew;
            else
                _research = emailData[0] as EMResearchManager.Research;
        }
        _member = GameManager.Instance._game.GetTeamMember(_research.member);

        _head.Show(_member);

        if (_research.IsSkillResearch)
        {
            List<int> heroes = new List<int>();
            List<int> oldLevel = new List<int>();

            if(null != emailData)
            {
                if (emailData.Count > 1 && null != emailData[1])
                    heroes = (List<int>)emailData[1];
                if (emailData.Count > 2 && null != emailData[2])
                    oldLevel = (List<int>)emailData[2];
            }

            Utility.SetActive(_skill, true);
            Utility.SetActive(_understand, false);

            _text.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.EMAIL.PLAYER.SKILLRESEARCHCOMPLETEDESC"), _research.timeTotal);

            int level = _research.result.star;
            if (_research.result.hero == 0) //通用技巧
            {
                if(heroes.Count > 0)
                {
                    Utility.SetActive(_levelup, true);
                    Utility.SetActive(_levelupSingle, false);
                    Utility.SetActive(_levelupMulti, true);

                    for (int i = 0; i < heroes.Count; i++)
                    {
                        if(i >= _levelupMultiItems.Count)
                        {
                            UIEmailContentPlayerResearchFinishedItem item = Instantiate(_levelupMultiItems[0]);
                            item.transform.SetParent(_levelupMultiItems[0].transform.parent);
                            item.transform.localScale = Vector3.one;
                            item.transform.localPosition = Vector3.zero;
                            RectTransform template = _levelupMultiItems[0].GetComponent<RectTransform>();
                            Vector2 pos = new Vector2(template.anchoredPosition.x + (30 + template.sizeDelta.x) * (i % 3), template.anchoredPosition.y - (template.sizeDelta.y + 20) * (i / 3));
                            item.GetComponent<RectTransform>().anchoredPosition = pos;
                            _levelupMultiItems.Add(item);
                        }
                        _levelupMultiItems[i].Show(heroes[i], oldLevel[i], level);
                        Utility.SetActive(_levelupMultiItems[i].gameObject, true);
                    }

                    for (int i = heroes.Count; i < _levelupMultiItems.Count; i++)
                    {
                        Utility.SetActive(_levelupMultiItems[i].gameObject, false);
                    }

                    int line = _levelupMultiItems.Count % 3 == 0 ? _levelupMultiItems.Count / 3 : _levelupMultiItems.Count / 3 + 1;
                    _rectLevelup.sizeDelta = new Vector2(_rectLevelup.sizeDelta.x, 30 + (int)(line * (_levelupMultiItems[0].GetComponent<RectTransform>().sizeDelta.y + 20) + 20));
                }
                else
                {
                    Utility.SetActive(_levelup, false);
                }
            }
            else //专属技巧
            {
                if (oldLevel.Count > 0)
                {
                    Utility.SetActive(_levelup, true);
                    Utility.SetActive(_levelupSingle, true);
                    Utility.SetActive(_levelupMulti, false);

                    _rectLevelup.sizeDelta = new Vector2(_rectLevelup.sizeDelta.x, 180);

                    _levelupSingleItem.Show(_research.result.hero, oldLevel[0], level);
                }
                else
                {
                    Utility.SetActive(_levelup, false);
                }
            }

            _skillItem.Show(_research.result, false, null, true);

            if (_research is EMResearchManager.ResearchNew)
            {
                Utility.SetActive(_skillCost.gameObject, true);

                string param = ((EMResearchManager.ResearchNew)_research).materialType;

                _skillCost.Show(param);
                _skillCost.ShowNumber(LuaManager.Instance.GetHeroUnderstandConsume(_research.result.star));

                for (int i = 0; i < _understandingRects.Count; i++)
                {
                    Utility.SetActive(_understandingRects[i].gameObject, false);
                }
            }
            else
            {
                Utility.SetActive(_skillCost.gameObject, false);

                int count = _research.material.Count;
                for (int i = 0; i < count; i++)
                {
                    Utility.SetActive(_understandingRects[i].gameObject, true);
                    _understandings[i].Show(new EMTeamMember.MemberSkillItem((EMMobaUnderstandType)_research.material[i].id, _research.material[i].level, _research.material[i].param));
                }
                for (int i = count; i < _understandingRects.Count; i++)
                {
                    Utility.SetActive(_understandingRects[i].gameObject, false);
                }

                if (count % 2 != 0)
                {
                    _understandingRects[0].anchoredPosition = Vector2.zero;
                    for (int j = 1; j < count; j++)
                    {
                        _understandingRects[j].anchoredPosition = new Vector2(90 * ((j - 1) / 2 + 1) * (j % 2 != 0 ? -1 : 1), 0);
                    }
                    if (count > 2)
                    {
                        Vector2 pos = _understandingRects[count - 2].anchoredPosition;
                        _understandingRects[count - 2].anchoredPosition = _understandingRects[0].anchoredPosition;
                        _understandingRects[0].anchoredPosition = pos;
                    }
                }
                else
                {
                    _understandingRects[0].anchoredPosition = new Vector2(-45, 0);
                    for (int j = 1; j < count; j++)
                    {
                        _understandingRects[j].anchoredPosition = new Vector2((45 + j / 2 * 15) * (j % 2 == 0 ? -1 : 1), 0);
                    }
                    if (count > 2)
                    {
                        Vector2 pos = _understandingRects[count - 2].anchoredPosition;
                        _understandingRects[count - 2].anchoredPosition = _understandingRects[0].anchoredPosition;
                        _understandingRects[0].anchoredPosition = pos;
                    }
                }
            }
        }
        else
        {
            Utility.SetActive(_skill, false);
            Utility.SetActive(_understand, true);

            _text.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.EMAIL.PLAYER.UNDERSTANDRESEARCHCOMPLETEDESC"), _research.timeTotal);

            _consume.Show(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroSpecified, _research.material[0].level, _research.material[0].param));
            _consumeText.text = "x " + LuaManager.Instance.GetHeroUnderstandConsume(_research.material[0].level + 1);
            _result.Show(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroSpecified, _research.material[0].level + 1, _research.material[0].param));
        }
    }

    public override void OnClickConfirm()
    {
        if (_research.IsSkillResearch)
        {
            //判断是否超出技巧潜力上限
            bool _overFlow = _member._data.skillLimit < _member.MemberSkillCost + LuaManager.Instance.GetMobaSkillCost(_research.result.star, _research.result.hero);

            if (!_overFlow)
            {
                base.OnClickConfirm();

                _member.AddSkill(_research.result);

                UIManager.Instance.RefreshActiveUI();
            }
            else
            {
                UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.EMAIL.PLAYER.SKILLLIMITANDFORGET", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(OnDialogButton), new UIDialog.UIDialogCallBack(OnDialogButton));
            }
        }
        else
        {
            base.OnClickConfirm();
            _member.AddSkillUnderstanding(EMMobaUnderstandType.HeroSpecified, _research.material[0].level + 1, _research.material[0].param);
        }
    }

    void OnDialogButton(UIDialogBtnStat stat)
    {
        if(stat == UIDialogBtnStat.ok)
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.HeroSkillForget, UIManager.CanvasType.normal, _research.member);
        }
        else
        {
            base.OnClickConfirm();
        }
    }

    void LateUpdate()
    {
        if(_understand.activeSelf)
            _rectTransform.sizeDelta = new Vector2(_rectTransform.sizeDelta.x, 542);
        else
        {
            float y = 247 + _skill.GetComponent<RectTransform>().sizeDelta.y;
            _rectTransform.sizeDelta = new Vector2(_rectTransform.sizeDelta.x, y);
        }
    }
}
