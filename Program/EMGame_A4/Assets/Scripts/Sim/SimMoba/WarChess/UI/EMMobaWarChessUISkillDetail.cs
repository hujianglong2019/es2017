using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EMMobaWarChessUISkillDetail : MonoBehaviour
{
    public Transform _parent;
    public RectTransform _rectTransform;

    public Text _name;
    public Text _desc;
    public RectTransform _descRect;
    public RectTransform _descContentRect;
    public Text _effectName;
    public Text _effectDesc;
    public RectTransform _effectNameContent;
    public RectTransform _effectDescRect;
    public RectTransform _effectDescContent;

    void Update()
    {
        float height = _descRect.sizeDelta.y;
        if (height < 150) height = 150;
        _descContentRect.sizeDelta = new Vector2(_descContentRect.sizeDelta.x, height);

        if (_effectDescContent.gameObject.activeSelf)
        {
            _effectDescContent.sizeDelta = new Vector2(_effectDescContent.sizeDelta.x, _effectDescRect.sizeDelta.y + 20);
        }
    }

    public void Show(RectTransform target, EMMobaWarChessRole role)
    {
        uint skillID = 0;
        _desc.text = "";
        if (uint.TryParse(target.name, out skillID))
        {
            CfgCareerTalent skill = EMMobaWarChessManager.Instance.GetCfgTalent(skillID);
            if (null != skill)
            {
                _name.text = XL.Game.Language.Language.Instance.GetText(skill._name);

                if(skill._cost > 0)
                {
                    _desc.text += string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.SPIRITCOST"), skill._cost.ToString()) + "\n";
                }

                _desc.text += EMCareerUtility.GetTalentDescription(skill, role._player._mobaPlayerChampionNew);

                //显示爆发信息
                if (role.Burst)
                {
                    if (role.IsBurst)
                        _desc.text = _desc.text + "\n" + XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.INBURST");
                    else
                        _desc.text = _desc.text + "\n" + string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BURSTCOUNTER"), role.BurstCD.ToString());
                }

                if(skillID == role._player._mobaPlayerChampionNew._skillAttack)
                {
                    if (null != GameManager.Instance._careerGame)
                    {
                        CfgCareerTalentSkillEffect cfgEffect = GameManager.Instance._careerGame._talentSkillEffectManager.GetSkillEffect(role._player._mobaPlayerChampionNew._skillEffectID);
                        if(null != cfgEffect)
                        {
                            Utility.SetActive(_effectNameContent.gameObject, true);
                            Utility.SetActive(_effectDescContent.gameObject, true);

                            _effectName.text = XL.Game.Language.Language.Instance.GetText(cfgEffect._name);
                            if (!string.IsNullOrEmpty(_effectName.text))
                                _name.text += "·";
                            _name.text += _effectName.text;

                            _desc.text = string.Format(LanguageManager.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.EFFECT.HAVE_EFFECT"), "<color=#FFCF39>" + _effectName.text + "</color>") + "\n" + _desc.text;
                            _effectDesc.text = EMCareerUtility.GetTalentEffectDescription(cfgEffect, role._player._mobaPlayerChampionNew);
                        }
                        else
                        {
                            Utility.SetActive(_effectNameContent.gameObject, false);
                            Utility.SetActive(_effectDescContent.gameObject, false);
                        }
                    }
                    else
                    {
                        CfgCareerTalent effect = EMMobaWarChessManager.Instance.GetCfgTalent(role._player._mobaPlayerChampionNew._skillEffectID);
                        if (null != effect)
                        {
                            _name.text += "·" + XL.Game.Language.Language.Instance.GetText(effect._name);
                            if (MobaGame.Exists)
                                _desc.text += EMCareerUtility.GetTalentDescription(effect, role._player._mobaPlayerChampionNew);
                            else
                                _desc.text += EMCareerUtility.GetTalentDescription(effect);
                        }
                        Utility.SetActive(_effectNameContent.gameObject, false);
                        Utility.SetActive(_effectDescContent.gameObject, false);
                    }
                }
                else
                {
                    Utility.SetActive(_effectNameContent.gameObject, false);
                    Utility.SetActive(_effectDescContent.gameObject, false);
                }
            }
            else
                return;
        }

        _rectTransform.SetParent(target);
        _rectTransform.anchoredPosition = new Vector2(0, 10);
        _rectTransform.SetParent(_parent);
        _rectTransform.SetSiblingIndex(_parent.childCount - 2);

        gameObject.SetActive(true);
    }
}
