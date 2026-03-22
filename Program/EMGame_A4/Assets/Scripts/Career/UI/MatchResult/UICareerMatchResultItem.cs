using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerMatchResultItem : MonoBehaviour
{
    const float PROGRESS_WIDTH = 476;
    private float EXP_PERFRAME = 1;

    public CanvasGroup _group;
    public RectTransform _content;
    public Image _icon;
    public Text _level;
    public Text _expAdd;
    public RectTransform _expBaseProgress, _expAddProgress;
    public GameObject _levelUp;
    public GameObject _hero, _common;
    public UICareerChampionItem _heroInfo, _commonInfo;
    public Text _understand, _commonUnderstand;
    public UIScrollViewLayoutGroup _extra;

    protected EMCareerRole role;
    protected float _exp, _levelUpExp;
    protected float _timer, _expCounter, _expLevelCounter;
    protected int _levelAdd;
    protected List<PlayerHeroAmountData> _extraData;

    public void Show(int memberIndex, float showDelay, float experience, int understand, EMCharacter commonCharacter, int commonUnderstand, List<PlayerHeroAmountData> extra = null)
    {
        uint id = GameManager.Instance._careerGame._playerTeamMembers[memberIndex];

        if(id == 0)
        {
            role = GameManager.Instance._careerGame._player;

            if (understand > 0)
            {
                Utility.SetActive(_hero, true);

                string hero = role._mobaGameUseHero;
                if (string.IsNullOrEmpty(hero)) hero = "1";
                _heroInfo.Show(hero, role.GetHeroSkillLevel(hero));

                _understand.text = understand.ToString();
            }
            else
            {
                Utility.SetActive(_hero, false);
            }

            if (commonUnderstand > 0)
            {
                Utility.SetActive(_common, true);

                _commonInfo.Show(commonCharacter.ToString(), role.GetHeroSkillLevel(commonCharacter.ToString()));

                _commonUnderstand.text = commonUnderstand.ToString();
            }
            else
            {
                Utility.SetActive(_common, false);
            }

            if(null != _extra)
            {
                _extraData = extra;
                if (null != extra)
                {
                    for (int i = 0; i < _extraData.Count; i ++)
                    {
                        _extraData[i].level = role.GetHeroSkillLevel(_extraData[i].hero);
                    }

                    _extra.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnExtraItemUpdate), _extraData.Count);
                }
                else
                    _extra.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnExtraItemUpdate), 0);
            }
        }
        else
        {
            role = GameManager.Instance._careerGame.GetNPC(id);

            if(null != _extra)
                _extra.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnExtraItemUpdate), 0);

            Utility.SetActive(_hero, false);
            Utility.SetActive(_common, false);
        }

        _expCounter = _expLevelCounter = 0;

        _exp = experience;
        _level.text = "Lv." + role._level.ToString();
        _level.color = new Color(255F / 255F, 207F / 255F, 57F / 255F);

        _expBaseProgress.sizeDelta = new Vector2(PROGRESS_WIDTH * role.GameExp / role.LEVELUP_EXP, _expBaseProgress.sizeDelta.y);
        _expAddProgress.sizeDelta = new Vector2(0, _expAddProgress.sizeDelta.y);

        Utility.SetActive(_levelUp, false);

        _icon.sprite = role.GetRoleHeadImage();

        _expAdd.text = "+" + ((int)experience).ToString();

        _group.alpha = 0;
        _group.DOFade(1, UICareerMatchResult.TIME_SHOW).SetDelay(showDelay);
        _content.anchoredPosition = new Vector2(0, UICareerMatchResult.MOVE_POS);
        _content.DOAnchorPos(Vector2.zero, UICareerMatchResult.TIME_SHOW).SetDelay(showDelay);
        _timer = showDelay;

        _levelUpExp = role.LEVELUP_EXP;
        _levelAdd = 0;
        EXP_PERFRAME = _levelUpExp / 60;

        if(experience > 0)
            AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_UpgradeProgress, false, 0);
    }

    void Update()
    {
        if(_timer > 0)
        {
            _timer -= Time.deltaTime;
        }
        else
        {
            if (_expCounter >= _exp)
                return;

            _expCounter += EXP_PERFRAME;
            _expLevelCounter += EXP_PERFRAME;
            if (_expCounter > _exp)
            {
                _expCounter = _exp;
                _expLevelCounter -= (_expCounter - _exp);
            }

            float progress = _levelAdd == 0 ? (role.GameExp + _expLevelCounter) : _expLevelCounter;

            _expAddProgress.sizeDelta = new Vector2(PROGRESS_WIDTH * _expLevelCounter / _levelUpExp, _expAddProgress.sizeDelta.y);

            if (progress >= _levelUpExp)
            {
                _levelAdd++;
                _expLevelCounter = 0;
                _level.text = "Lv." + (role._level + _levelAdd).ToString();
                _level.color = new Color(255F / 255F, 207F / 255F, 57F / 255F);

                _levelUpExp = role.GetLevelUpExp(role._level + _levelAdd);
                EXP_PERFRAME = _levelUpExp / 60;

                _expBaseProgress.sizeDelta = new Vector2(0, _expBaseProgress.sizeDelta.y);
                _expAddProgress.sizeDelta = new Vector2(0, _expAddProgress.sizeDelta.y);

                AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Upgrade, false, 0);

                _levelUp.SetActive(true);
            }
        }
    }

    bool OnExtraItemUpdate(int index, GameObject item)
    {
        if (null == _extraData || index >= _extraData.Count)
            return false;

        item.GetComponentInChildren<UICareerChampionItem>().Show(_extraData[index].hero, _extraData[index].level);
        item.transform.Find("Understand").GetComponent<Text>().text = _extraData[index].amount.ToString();

        return true;
    }
}
