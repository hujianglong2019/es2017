using UnityEngine;
using System.Collections.Generic;

public class UITeamMemberHeroPool : MonoBehaviour
{
    //public UINavigation _navigation;

    public List<UIHeroPoolItem> _heroes;

    public UIExpBar _depth;

    private EMTeamMember _member;

    private List<EMTeamMember.MemberSkillData> _heroData;

    private int _index;

    private bool _isPlayer;

    void Awake()
    {
        //_navigation.RegisterLeftRightBtn(OnBtnLeftClick, OnBtnRightClick);
    }

	public void Show(EMTeamMember member)
    {
        _member = member;
        _isPlayer = member.IsPlayerMember();

        _depth.ShowBar(member.MemberSkillCost / 100f * 10, member._data.skillLimit / 100f * 10);
        _depth.SetHint(((int)member.MemberSkillCost).ToString() + " / " + member._data.skillLimit);

        _heroData = member.HeroPool(member.IsPlayerMember() ? SkillHideType.Real : SkillHideType.Fade);

        _heroData.Sort((y, x) => { return x.level.CompareTo(y.level); });

        for (int i = _heroData.Count - 1; i >= 4 ; i --)
            _heroData.RemoveAt(i);

        //_navigation.Show(_heroData.Count % _heroes.Count == 0 ? _heroData.Count / _heroes.Count : (_heroData.Count / _heroes.Count + 1));

        _index = 0;

        RefreshHero();
    }

    public void OpenHeroPool()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.Show, UIModelName.MemberHeroPool, UIManager.CanvasType.top, _member._data.id);
    }

    private void RefreshHero()
    {
        for (int i = _index; i < _index + _heroes.Count; i++)
        {
            if (_index < _heroData.Count && i < _heroData.Count)
            {
                if(_isPlayer)
                    _heroes[i - _index].Show(_heroData[i], true, _member);
                else
                    _heroes[i - _index].Show(_heroData[i]); 
                _heroes[i - _index].gameObject.SetActive(true);
            }
            else
            {
                _heroes[i - _index].gameObject.SetActive(false);
            }
        }

        //_navigation._btnLeft.interactable = _index > 0;
        //_navigation._btnRight.interactable = _index < _heroData.Count - _heroes.Count;
    }

    //private void OnBtnLeftClick()
    //{
    //    _index -= _heroes.Count;
    //    _navigation.ChangeToIndex(((_index + 1) % _heroes.Count == 0 ? ((_index + 1) / _heroes.Count - 1) : (_index + 1) / _heroes.Count) + 1);
    //    RefreshHero();
    //}

    //private void OnBtnRightClick()
    //{
    //    _index += _heroes.Count;
    //    _navigation.ChangeToIndex(((_index + 1) % _heroes.Count == 0 ? ((_index + 1) / _heroes.Count - 1) : (_index + 1) / _heroes.Count) + 1);
    //    RefreshHero();
    //}

    //public void OnNevigationClick(GameObject button)
    //{
    //    int index = (int.Parse(button.name) - 1) * _heroes.Count;

    //    if (index < _index)
    //    {
    //        while (index < _index)
    //        {
    //            OnBtnLeftClick();
    //        }
    //    }
    //    else if (index > _index)
    //    {
    //        while (index > _index)
    //        {
    //            OnBtnRightClick();
    //        }
    //    }
    //}

    public void ShowHeroSkillTutorial()
    {
        GameManager.Instance._game._emailManager.SendTutorialSkill();
        (UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal) as UIGameMain).OpenEmail();
    }
}
