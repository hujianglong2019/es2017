using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerSkillWindow : UIAnchoredPanel
{
    public Text _name;
    public Text _desc;
    public RectTransform _descRect;
    public RectTransform _descContent;
    public Text _effectName;
    public Text _effectDesc;
    public RectTransform _effectNameContent;
    public RectTransform _effectDescRect;
    public RectTransform _effectDescContent;

    protected override void Update()
    {
        if (null == _target || !_target.gameObject.activeInHierarchy)
        {
            gameObject.SetActive(false);
            return;
        }

        if (null != _target)
        {
            _self.SetParent(_target);
            Vector3 screenPos = UIManager.Instance._uiCamera.WorldToScreenPoint(_target.position);
            if (screenPos.y > Screen.height * 2 / 3)
            {
                if (screenPos.x < Screen.width / 2)
                {
                    _self.anchorMin = Vector2.one;
                    _self.anchorMax = Vector2.one;
                    _self.pivot = Vector2.up;
                }
                else
                {
                    _self.anchorMin = Vector2.up;
                    _self.anchorMax = Vector2.up;
                    _self.pivot = Vector2.one;
                }
                _self.anchoredPosition = Vector2.zero;
            }
            else if (screenPos.y < Screen.height / 3)
            {
                if (screenPos.x < Screen.width / 2)
                {
                    _self.anchorMin = Vector2.right;
                    _self.anchorMax = Vector2.right;
                    _self.pivot = Vector2.zero;
                }
                else
                {
                    _self.anchorMin = Vector2.zero;
                    _self.anchorMax = Vector2.zero;
                    _self.pivot = Vector2.right;
                }
                _self.anchoredPosition = Vector2.zero;
            }
            else
            {
                if (screenPos.x < Screen.width / 2)
                {
                    _self.anchorMin = new Vector2(1, 0.5f);
                    _self.anchorMax = new Vector2(1, 0.5f);
                    _self.pivot = new Vector2(0, 0.5f);
                }
                else
                {
                    _self.anchorMin = new Vector2(0, 0.5f);
                    _self.anchorMax = new Vector2(0, 0.5f);
                    _self.pivot = new Vector2(1, 0.5f);
                }
                _self.anchoredPosition = Vector2.zero;
            }

            _self.SetParent(UIManager.Instance.GetCanvas(_canvas));
            _self.SetAsLastSibling();
        }

        if (_descRect.sizeDelta.y < 130)
            _descContent.sizeDelta = new Vector2(_descContent.sizeDelta.x, 150);
        else
            _descContent.sizeDelta = new Vector2(_descContent.sizeDelta.x, _descRect.sizeDelta.y + 20);

        if(_self.sizeDelta.y != _descContent.sizeDelta.y)
        {
            Vector2 pivot = _self.pivot;
            _self.pivot = new Vector2(0, 1);
            _self.sizeDelta = new Vector2(_self.sizeDelta.x, _descContent.sizeDelta.y);
            _self.pivot = pivot;
        }

        if(_effectDescContent.gameObject.activeSelf)
        {
            _effectDescContent.sizeDelta = new Vector2(_effectDescContent.sizeDelta.x, _effectDescRect.sizeDelta.y + 20);
        }
    }

    void LateUpdate()
    {

    }

    public void Show(uint skill, RectTransform target, UIManager.CanvasType canvas)
    {
        if (null == _self)
            _self = GetComponent<RectTransform>();

        _target = target;

        if(_canvas != canvas)
        {
            _canvasTrans = null;
            _canvas = canvas;
        }

        CfgCareerTalent cfg = GameManager.Instance._careerGame._talentManager.GetTalent(skill);
        if(null != cfg)
        {
            _name.text = XL.Game.Language.Language.Instance.GetText(cfg._name);
            _desc.text = EMCareerUtility.GetTalentDescription(cfg);

            string require = "";
            foreach (var item in cfg._heroRequire)
            {
                if (item != EMCharacter.NONE)
                {
                    require += "[" + XL.Game.Language.Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CHARACTER." + item.ToString()) + "] ";
                }
            }

            if (!string.IsNullOrEmpty(require))
            {
                _desc.text += "\n" + string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.TALENT_CHAMPION_REQUIRE"), " <color=#C6B673>" + require + "</color>");
            }
        }

        Utility.SetActive(_effectNameContent.gameObject, false);
        Utility.SetActive(_effectDescContent.gameObject, false);
    }

    public void Show(EMTeamMember.MemberSkill skill, RectTransform target, UIManager.CanvasType canvas)
    {
        if (null == _self)
            _self = GetComponent<RectTransform>();

        _target = target;

        if (_canvas != canvas)
        {
            _canvasTrans = null;
            _canvas = canvas;
        }

        string name = "";
        string desc = "";

        CfgCareerTalent cfg;
        if (GameManager.Instance._careerGame._talentSkillManager._valuesDic.TryGetValue(skill.attack, out cfg))
        {
            name = XL.Game.Language.Language.Instance.GetText(cfg._name);
            desc = EMCareerUtility.GetTalentDescription(cfg);


            CfgCareerTalentSkillEffect cfgEffect = GameManager.Instance._careerGame._talentSkillEffectManager.GetSkillEffect(skill.effect);
            if (null != cfgEffect)
            {
                Utility.SetActive(_effectNameContent.gameObject, true);
                Utility.SetActive(_effectDescContent.gameObject, true);

                _effectName.text = XL.Game.Language.Language.Instance.GetText(cfgEffect._name);
                if (!string.IsNullOrEmpty(name))
                    name += "·";
                name += _effectName.text;

                desc = string.Format(LanguageManager.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.EFFECT.HAVE_EFFECT"), "<color=#FFCF39>" + _effectName.text + "</color>") + "\n" + desc;
                _effectDesc.text = EMCareerUtility.GetTalentEffectDescription(cfgEffect);
            }
            else
            {
                Utility.SetActive(_effectNameContent.gameObject, false);
                Utility.SetActive(_effectDescContent.gameObject, false);
            }

            _name.text = name;
            _desc.text = desc;
        }
        else
        {
            CfgCareerTalentSkillEffect cfgEffect = GameManager.Instance._careerGame._talentSkillEffectManager.GetSkillEffect(skill.effect);
            if (null != cfgEffect)
            {
                _name.text = XL.Game.Language.Language.Instance.GetText(cfgEffect._name);
                _desc.text = EMCareerUtility.GetTalentEffectDescription(cfgEffect);
                Utility.SetActive(_effectNameContent.gameObject, false);
                Utility.SetActive(_effectDescContent.gameObject, false);
            }
        }
    }
}
