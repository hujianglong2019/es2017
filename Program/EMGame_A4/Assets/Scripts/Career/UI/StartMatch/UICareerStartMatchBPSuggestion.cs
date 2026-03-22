using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerStartMatchBPSuggestion :MonoBehaviour
{
    public enum BPType
    {
        Ban,
        Pick
    }

    public UICareerStartMatchBP _bp;
    public Image _coachIcon, _voiceIcon;
    public GameObject _coachPanel, _banPanel, _pickPanel, _skillPanel, _skillEmpty;
    public Text _pickPosition, _skillPosition;
    public UIScrollViewLayoutGroup _banLick, _pickList, _skillList;

    protected BPType _type;
    protected List<EMTeamMember.MemberSkillData> _banData, _pickData;
    protected List<int> _pickForCollocation;        //0-按熟练度 n-按搭配n英雄
    protected List<EMTeamMember.MemberSkill> _skillData;

    public void Show(bool enable = true)
    {
        CfgCareerNPC coach = GameManager.Instance._careerGame._npcManager.GetNpc(GameManager.Instance._careerGame._player._cocahID);
        if(coach!=null)
            _coachIcon.sprite = coach._roleData._imageHead;

        UICareerStartMatchBP.BPState state = _bp.state;

        if(_bp.isAutoBP && state != UICareerStartMatchBP.BPState.Finish)
        {
            Hide();
            return;
        }
        else if(state == UICareerStartMatchBP.BPState.Finish)
        {
            Utility.SetActive(_coachPanel, true);
            Utility.SetActive(_skillPanel, true);
            Utility.SetActive(_banPanel, false);
            Utility.SetActive(_pickPanel, false);

            EMTeamMember member = _bp._bpDataBlue[_bp.TeamBlueIndex].member;
            int hero = _bp._bpDataBlue[_bp.TeamBlueIndex].hero;

            _skillData = member._role.GetHeroSkill(hero);
            _skillData.Sort((y, x) => (x.star.CompareTo(y.star)));
            _skillList.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnSkillListUpdate), _skillData.Count);

            Utility.SetActive(_skillEmpty, _skillData.Count == 0);
            _skillPosition.text = XL.Game.Language.Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + member._data.position[0]);
        }
        else if (state == UICareerStartMatchBP.BPState.Ban)
        {
            if (enable)
            {
                Utility.SetActive(_coachPanel, true);
                Utility.SetActive(_banPanel, true);
                Utility.SetActive(_pickPanel, false);
                Utility.SetActive(_skillPanel, false);
            }

            //始终推荐BAN对面熟练度最高的3个英雄
            List<EMTeamMember.MemberSkillData> heroPool = new List<EMTeamMember.MemberSkillData>();
            for (int i = 0; i < _bp._bpDataRed.Count; i++)
            {
                foreach (var hero in _bp._bpDataRed[i].member._role.GetHeroPool())
                {
                    if (_bp.isHeroPicked(hero.id))
                        continue;

                    if (null == (heroPool.Find((h) => (h.id == hero.id && h.level == hero.level))))
                    {
                        heroPool.Add(hero);
                    }
                }
            }
            heroPool.Sort((y, x) => {
                return x.level.CompareTo(y.level);
            });

            _banData = new List<EMTeamMember.MemberSkillData>();
            for (int i = 0; i < _bp.BanCount; i++)
            {
                if (i < heroPool.Count)
                    _banData.Add(heroPool[i]);
            }

            _banLick.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnBanListUpdate), _banData.Count);
        }
        else
        {
            if (enable)
            {
                Utility.SetActive(_coachPanel, true);
                Utility.SetActive(_banPanel, false);
                Utility.SetActive(_pickPanel, true);
                Utility.SetActive(_skillPanel, false);
            }

            int num = DateTime.Now.Millisecond % 10;
            List<EMTeamMember.MemberSkillData> heroPool = _bp._bpDataBlue[_bp.currentMemberIndex].member._role.GetHeroPool();
            for (int i = heroPool.Count - 1; i >= 0; i--)
            {
                if (_bp.isHeroPicked(heroPool[i].id))
                {
                    heroPool.RemoveAt(i);
                }
            }

            List<EMCharacter> require = new List<EMCharacter>();
            foreach (var item in _bp._bpDataBlue[_bp.currentMemberIndex].member._role._talents)
            {
                CfgCareerTalent talent = GameManager.Instance._careerGame._talentManager.GetTalent(item);
                if (null != talent)
                {
                    foreach(var character in talent._heroRequire)
                    {
                        if (!require.Contains(character))
                            require.Add(character);
                    }
                } 
            }

            heroPool.Sort((y, x) => {
                if (x.level != y.level)
                    return x.level.CompareTo(y.level);
                else
                {
                    CfgChampionNew cfgHeroX = GameManager.Instance._careerGame._championManager.GetChampion((uint)x.id);
                    CfgChampionNew cfgHeroY = GameManager.Instance._careerGame._championManager.GetChampion((uint)y.id);
                    if(null != cfgHeroX && null != cfgHeroY)
                    {
                        if (cfgHeroX._role.Find((n) => (require.Contains(n._role))) != null)
                            return 1;
                        else if (cfgHeroY._role.Find((n) => (require.Contains(n._role))) != null)
                            return -1;
                    }
                }
                return ((x.id % 10 + num) % 10).CompareTo((y.id % 10 + num) % 10);
            });

            _pickData = new List<EMTeamMember.MemberSkillData>();
            _pickForCollocation = new List<int>();
            _pickData.Add(heroPool[0]);
            _pickForCollocation.Add(0);
            if(_bp.currentMemberIndex > 0)
            {
                //尝试找可搭配英雄
                List<EMTeamMember.MemberSkillData> collocationPool = new List<EMTeamMember.MemberSkillData>();
                for (int i = _bp.currentMemberIndex - 1; i >= 0; i--)
                {
                    int hero = _bp._bpDataBlue[i].hero;
                    CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion((uint)hero);
                    if (null != cfgHero._relationTeam)
                    {
                        foreach (var item in cfgHero._relationTeam)
                        {
                            if (!_bp.isHeroPicked((int)item._champion))
                                collocationPool.Add(new EMTeamMember.MemberSkillData((int)item._champion, _bp._bpDataBlue[_bp.currentMemberIndex].member._role.GetHeroSkillLevel((int)item._champion)) { star = hero });
                        }
                    }
                }

                if (collocationPool.Count > 0)
                {
                    collocationPool.Sort((y, x) =>
                    {
                        if (x.level != y.level)
                            return x.level.CompareTo(y.level);
                        else
                            return ((x.id % 10 + num) % 10).CompareTo((y.id % 10 + num) % 10);
                    });
                }

                for (int i = 1; i < collocationPool.Count; i++)
                {
                    if (null == _pickData.Find((n) => (n.id == collocationPool[i].id)))
                    {
                        _pickData.Add(collocationPool[i]);
                        _pickForCollocation.Add(collocationPool[i].star);
                        if (_pickData.Count >= 3)
                            break;
                    }
                }
            }

            if (_pickData.Count == 1)
            {
                for (int i = 1; i < heroPool.Count; i++)
                {
                    if (null == _pickData.Find((n) => (n.id == heroPool[i].id)))
                    {
                        _pickData.Add(heroPool[i]);
                        _pickForCollocation.Add(0);
                        if (_pickData.Count >= 3)
                            break;
                    }
                }
            }

            _pickList.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnPickListUpdate), _pickData.Count);
            //_pickList.transform.localPosition = Vector3.zero;
            //_pickList.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            _pickPosition.text = XL.Game.Language.Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + _bp._bpDataBlue[_bp.currentMemberIndex].member._data.position[0]);
        }

        if (enable)
        {
            Color color = _voiceIcon.color;
            color.a = 1;
            _voiceIcon.color = color;
            _voiceIcon.DOFade(0.2f, 0.6f).SetLoops(5, LoopType.Yoyo);
        }
    }

    public void Hide()
    {
        Utility.SetActive(_coachPanel, false);
        Utility.SetActive(_banPanel, false);
        Utility.SetActive(_pickPanel, false);
    }

    public void Refresh()
    {
        Show(false);
    }

    public void BanHero(GameObject item)
    {
        int index = int.Parse(item.name);

        _bp.BanMemberHero(_banData[index].id);

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Ban, false, 0);
    }

    public void PickHero(GameObject item)
    {
        int index = int.Parse(item.name);

        _bp.PickMemberHero(_pickData[index].id);

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Pick, false, 0);
    }

    public void SelectSkill(GameObject item)
    {
        int index = int.Parse(item.name);
        _bp.SelectMemberHeroSkill(_skillData[index].index);

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
    }

    bool OnBanListUpdate(int index, GameObject item)
    {
        if (index >= _banData.Count)
            return false;

        item.name = index.ToString();
        item.GetComponentInChildren<UICareerChampionItem>().Show(_banData[index].id.ToString(), _banData[index].level);

        return true;
    }

    bool OnPickListUpdate(int index, GameObject item)
    {
        if (index >= _pickData.Count)
            return false;

        item.name = index.ToString();

        item.GetComponentInChildren<UICareerChampionItem>().Show(_pickData[index].id.ToString(), _pickData[index].level);
        if (index >= _pickForCollocation.Count || _pickForCollocation[index] == 0)
            item.transform.Find("Desc").GetComponent<Text>().text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.STARTMATCH.SELFBESTCHAMPION");
        else
        {
            CfgChampionNew cfg = GameManager.Instance._careerGame._championManager.GetChampion((uint)_pickData[index].id);
            foreach (var buff in cfg._relationTeam)
            {
                if(buff._champion == _pickForCollocation[index])
                {
                    item.transform.Find("Desc").GetComponent<Text>().text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.STARTMATCH.TEAMCHAMPIONBUFF"),
                        XL.Game.Language.Language.Instance.GetText(GameManager.Instance._careerGame._championManager.GetChampion((uint)_pickForCollocation[index])._name), 
                        EMCareerUtility.GetTalentEffectDescription(buff._buff._effect));
                    break;
                }
            }
        }

        return true;
    }

    bool OnSkillListUpdate(int index, GameObject item)
    {
        if (index >= _skillData.Count)
            return false;

        item.name = index.ToString();
        item.GetComponentInChildren<UIHeroSkillItem>().Show(_skillData[index]);

        return true;
    }
}
