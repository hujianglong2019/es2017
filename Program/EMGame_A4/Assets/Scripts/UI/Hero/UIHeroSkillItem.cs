using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using XL.Game.Language;

public class UIHeroSkillItem : MonoBehaviour
{
    public Text _name;
    public TextMeshProUGUI _namePro;
    public UICustomProgressBar _star;
    public UICustomProgressBarSplit _starSplit;
    public Image _type;
    public Text _typeName;
    //public Text _level;
    public Image _icon;

    public Text _desc;
    public TextMeshProUGUI _descPro;

    public Image _bg;

    public GameObject _select;

    public UISkillDetailHint _hint;
    public UICareerSkillHint _careerHint;

    public Button _selectBtn;

    public GameObject _hide;

    private RectTransform _rectTransform;
    public RectTransform rectTransform
    {
        get
        {
            if (null == _rectTransform)
                _rectTransform = GetComponent<RectTransform>();

            return _rectTransform;
        }
    }

    public void Show(EMTeamMember.MemberSkill skill, bool showSelect = false, UnityEngine.Events.UnityAction<int> selectCallback = null, bool showHide = false)
    {
        if (null == skill)
        {
            Utility.SetActive(gameObject, false);
            return;
        }

        if (null != _hint)
            _hint.SetSkill(skill);

        if (null != _careerHint)
            _careerHint.SetSkill(skill);

        if (GameManager.Instance._gameMode == GameMode.Career)
        {
            CfgCareerTalent cfgTalent = null, cfgEffect = null;
            GameManager.Instance._careerGame._talentSkillManager._valuesDic.TryGetValue(skill.attack, out cfgTalent);
            //GameManager.Instance._careerGame._talentSkillEffectManager._valuesDic.TryGetValue(skill.effect, out cfgEffect);

            string name = "";
            if (null != cfgTalent)
                name = Language.Instance.GetText(cfgTalent._name);

            if (null != _name)
            {
                _name.text = name;
            }

            if(null != _namePro)
            {
                _namePro.text = name;
            }

            if (null != _type)
            {
                if (null != cfgTalent)
                    _type.sprite = cfgTalent._imageIcon;
            }

            if(null != _typeName)
            {
                _typeName.text = name;
            }
        }
        else
        {
            LuaManager.CfgMobaSkill cfg = LuaManager.Instance.GetCfgMobaSkill(skill.skill);
            if (null != _hide)
            {
                if (showHide)
                    Utility.SetActive(_hide, skill.isHide);
                else
                    Utility.SetActive(_hide, false);
            }

            if (null != cfg)
            {
                if (null != _name)
                    _name.ShowText(cfg.name);

                if (null != _namePro)
                    _namePro.text = Language.Instance.GetText(cfg.name);

                if (null != _desc)
                {
                    string[] param = new string[cfg.param[skill.star].Count];
                    for (int i = 0; i < param.Length; i++)
                    {
                        param[i] = cfg.param[skill.star][i].ToString();
                    }
                    _desc.text = string.Format(Language.Instance.GetText(cfg.desc), param);
                }

                if (null != _descPro)
                {
                    string[] param = new string[cfg.param[skill.star].Count];
                    for (int i = 0; i < param.Length; i++)
                    {
                        param[i] = cfg.param[skill.star][i].ToString();
                    }
                    _descPro.text = string.Format(Language.Instance.GetText(cfg.desc), param);
                }
            }

            if (null != _type)
            {
                if (skill.type == EMMobaSkillType.Dart)
                    _type.sprite = ResourceManager.FindSprite("skill", "icon_skill_MeleeBurst");
                else if (skill.type == EMMobaSkillType.Protect)
                    _type.sprite = ResourceManager.FindSprite("skill", "icon_skill_Support");
                else if (skill.type == EMMobaSkillType.RemotePoke)
                    _type.sprite = ResourceManager.FindSprite("skill", "icon_skill_RemotePoke");
                else if (skill.type == EMMobaSkillType.MeleeAttack)
                    _type.sprite = ResourceManager.FindSprite("skill", "icon_skill_MeleeContinuous");
                else
                    _type.sprite = ResourceManager.FindSprite("skill", "icon_skill_Common");
            }

            if (null != _typeName)
            {
                _typeName.ShowText("STRINGS.UI.MOBA_BP." + skill.type.ToString().ToUpper() + "_MOBASKILL");
            }
        }

        if(_star!=null)
            _star.Show(skill.star / 5f);

        if(_starSplit!=null)
            _starSplit.Show(skill.star / 5f);

        if (null != _bg)
        {
            Color color = UIHeroPoolItem.GetColorByHeroLevel(skill.star);
            _bg.color = new Color(color.r, color.g, color.b, _bg.color.a);
        }

        if (null != _icon)
        {
            if (skill.hero > 0)
            {
                if (GameManager.Instance._gameMode == GameMode.Career)
                {
                    _icon.sprite = GameManager.Instance._careerGame._championManager.GetChampion((uint)skill.hero)._image;
                }
                else
                {
                    LuaManager.CfgChampions hero = LuaManager.Instance._cfgGetHeroData(skill.hero);
                    _icon.sprite = ResourceManager.GetherosHeadDataTexture("HerosData", hero.image, Vector2.zero);
                }
            }
            else
            {
                _icon.sprite = ResourceManager.FindSprite("skill", "icon_character_" + skill.character.ToString());
            }
        }

        if(null != _selectBtn)
        {
            Utility.SetActive(_selectBtn.gameObject, showSelect);
            if(null != selectCallback)
            {
                _selectBtn.onClick.RemoveAllListeners();
                _selectBtn.onClick.AddListener(()=> { selectCallback(skill.index); });
            }
        }

        Utility.SetActive(gameObject, true);
    }

    public void Select(bool select)
    {
        if (null != _select)
            Utility.SetActive(_select, select);
    }
}
