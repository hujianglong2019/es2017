using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class UIHeroBanPickMember : MonoBehaviour
{
    [HideInInspector]
    public bool _blueTeam;
    [HideInInspector]
    public int _index;

    public Image _bg;
    public Color _selectColor;

    public UITeamMemberItemBaseinfo _memberInfo;
    public UIHeroPoolItem _heroInfo;
    public GameObject _heroAdd;
    public GameObject _heroSelect;
    public UIHeroSkillItem _skillInfo;
    public GameObject _skillAdd;
    public GameObject _skillDown;

    public HeroPositionMove _heroMove;
    public GameObject _heroChange;

    public GameObject _arrow;
    public UIHeroBanPickHint _hint;

    private UIHeroBanPick.BPData _bpData;
    public UIHeroBanPick.BPData bpData { get { return _bpData; } }

    public void Show(UIHeroBanPick.BPData BPData,int index)
    {
        _bpData = BPData;
        _index = index;

        gameObject.name = index.ToString();

        if (UIHeroBanPick.BPManagerInstance.isMemberSelect(_blueTeam, _index))
        {
            _bg.color = _selectColor;
        }
        else
        {
            _bg.color = Color.clear;
        }

        if(_bpData.hero > 0)
        {
            Utility.SetActive(_heroInfo.gameObject, true);

            if(_bpData.member.IsPlayerMember())
                _heroInfo.Show(new EMTeamMember.MemberSkillData(_bpData.hero, bpData.member.GetHeroSkillLevel(_bpData.hero)), true, _bpData.member);
            else
                _heroInfo.Show(new EMTeamMember.MemberSkillData(_bpData.hero, bpData.member.GetHeroSkillLevel(_bpData.hero)));
            if (null != _heroAdd)
                Utility.SetActive(_heroAdd, false);

            bool heroChangeEnable = UIHeroBanPick.BPManagerInstance.state == UIHeroBanPick.BPState.Finish;

            if (null != _heroChange)
                Utility.SetActive(_heroChange, heroChangeEnable);
            if (null != _heroMove)
                _heroMove.enabled = heroChangeEnable;
        }
        else
        {
            Utility.SetActive(_heroInfo.gameObject, false);
            if (null != _heroAdd)
                Utility.SetActive(_heroAdd, true);

            if (null != _heroChange)
                Utility.SetActive(_heroChange, false);
            if (null != _heroMove)
                _heroMove.enabled = false;
        }

        if(_bpData.skill > 0)
        {
            _skillInfo.Show(_bpData.member.GetSkill(_bpData.skill), false, null, true);

            if (null != _skillAdd)
                Utility.SetActive(_skillAdd, false);
            if(null != _skillDown)
            {
                Utility.SetActive(_skillDown, ((int)_bpData.member.moraleState) < 0);
            }
        }
        else
        {
            Utility.SetActive(_skillInfo.gameObject, false);
            if (null != _skillAdd)
                Utility.SetActive(_skillAdd, true);
        }


        UIHeroBanPick.BPState bpState = UIHeroBanPick.BPManagerInstance.state;
        if (_blueTeam)
        {           
            if (bpState == UIHeroBanPick.BPState.Pick && UIHeroBanPick.BPManagerInstance.currentMemberIsBlue && UIHeroBanPick.BPManagerInstance.currentMemberIndex == _index)
            {
                Utility.SetActive(_heroSelect, true);
            }
            else
            {
                Utility.SetActive(_heroSelect, false);
            }

            if (null != _hint)
            {
                if (bpState == UIHeroBanPick.BPState.Ban)
                {
                    if (BPData.banLevel > 0)
                    {
                        _hint.Show(UIHeroBanPickHint.State.Warning2, this);
                    }
                    else if (BPData.banLevel == 0)
                    {
                        _hint.Show(UIHeroBanPickHint.State.Warning1, this);
                    }
                    else
                    {
                        _hint.Hide();
                    }
                }
                else
                {
                    if (bpState == UIHeroBanPick.BPState.Finish)
                    {
                        _hint.Show(UIHeroBanPickHint.State.Face, this);
                    }
                    else
                    {
                        _hint.Hide();
                    }
                }
            }
        }
        else
        {     
            if (bpState == UIHeroBanPick.BPState.Pick && !UIHeroBanPick.BPManagerInstance.currentMemberIsBlue && UIHeroBanPick.BPManagerInstance.currentMemberIndex == _index)
            {
                Utility.SetActive(_heroSelect, true);
            }
            else
            {
                Utility.SetActive(_heroSelect, false);
            }          
        }

        _memberInfo.Show(_bpData.member);
        _memberInfo._mobaPosition.text = XL.Game.Language.Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + Enum.GetNames(typeof(EMGamePositionMoba))[_index]);

        if (null != _arrow)
        {
            Utility.SetActive(_arrow, UIHeroBanPick.BPManagerInstance._dialog.targetBPMember == this);
            if (_hint.gameObject.activeSelf && _arrow.activeSelf)
                Utility.SetActive(_hint.gameObject, false);
        }
    }

    public void OnMemberClick()
    {
        if(UIHeroBanPick.BPManagerInstance.isMemberSelect(_blueTeam, _index))
        {
            if (_blueTeam)
                UIHeroBanPick.BPManagerInstance._blueScrollSelect = -1;
            else
                UIHeroBanPick.BPManagerInstance._redScrollSelect = -1;
        }
        else
        {
            if (_bpData.hero > 0)
                UIHeroBanPick.BPManagerInstance.ShowMemberHeroDetail(_blueTeam, _bpData.member, _bpData.hero);

            if (_blueTeam)
                UIHeroBanPick.BPManagerInstance._blueScrollSelect = _index;
            else
                UIHeroBanPick.BPManagerInstance._redScrollSelect = _index;
        }

        UIHeroBanPick.BPManagerInstance.ResetScrollMember();
    }

    public void OnHintClick()
    {
        UIHeroBanPick.BPManagerInstance._dialog.Show(this);
        UIHeroBanPick.BPManagerInstance.ResetScrollMember();
        UIHeroBanPick.BPManagerInstance._dialog.Show(this);
    }
}
