using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using XL.Game.Language;

public class UIEmailContentCup : UIEmailContentItem
{
    public UIScrollViewLayoutGroup _cupList;
    public UICalenderPanel _calender;
    //public UIScrollView3 _sponsorList;

    public Button _clearBtn, _autoSelectBtn;

    public UICupIcon _cupDetail;

    public GameObject _cover;

 
    private List<EMCup> _cups;
    private List<int> _joinCups = new List<int>();

    protected override void Init()
    {
        base.Init();

        _clearBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickClear);
        _autoSelectBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAutoSelect);
    
   
        //_sponsorList.Init(new UIScrollView3.ItemUpdateDeleget(OnSponsorUpdate));

        _calender.CreateDayPanel();
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);
 
        _cups = _data.data as List<EMCup>;

        _confirm.onClick.RemoveAllListeners();
        _confirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Confirm);

        _calender.ShowMonthDay(new Dictionary<int, List<EMMatch>>(), _data.time, null);

        _cupList.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnCupListUpdate), _cups.Count);

        foreach (var join in _joinCups)
        {
            _calender.ShowAdditionalCupShedule(EMCup.GetCup(join));
        }

        _cover.SetActive(!_confirm.interactable);

    }

 

    bool OnCupListUpdate(int index, GameObject item)
    {
       
        if (index >= _cups.Count)
            return false;

        item.name = index.ToString();

        item.GetComponent<UIEmailContentCupSignUpItem>().Register(OnSelectCup, UIManager.Instance.GetUI(UIModelName.Email, UIManager.CanvasType.normal).transform, _cupDetail);
        //判断是否冲突
        bool conflict = false;
        int id = _cups[index].cupID;
        foreach (var join in _joinCups)
        {
            if (join != id)
            {
                if (EMCup.GetCup(join).isConflict(_cups[index]))
                {
                    conflict = true;
                    break;
                }
            }
        }
        if(!conflict)
        {
            foreach (var c in _cups)
            {
                if(c.cupID != id && c.mustJoin)
                {
                    if (c.isConflict(_cups[index]))
                    {
                        conflict = true;
                        break;
                    }
                }
            }
        }

        item.GetComponent<UIEmailContentCupSignUpItem>().Show(_cups[index], _joinCups.Contains(_cups[index].cupID), conflict);

        return true;
    }

    bool OnSponsorUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        return false;
    }

    void OnSelectCup(GameObject go)
    {
        int index = int.Parse(go.transform.parent.parent.name);
        OnSelectCup(index);
    }

    void OnSelectCup(int index)
    {
        if (index < _cups.Count)
        {
            int id = _cups[index].cupID;

            //先判断是否冲突
            foreach (var join in _joinCups)
            {
                if (join != id)
                {
                    if (EMCup.GetCup(join).isConflict(_cups[index]))
                    {
                        _calender.ShowRedCupSchedule(_cups[index]);
                        return;
                    }
                }
            }
            foreach (var c in _cups)
            {
                if (c.cupID != id && c.mustJoin)
                {
                    if (c.isConflict(_cups[index]))
                    {
                        _calender.ShowRedCupSchedule(_cups[index]);
                        return;
                    }
                }
            }

            if (_joinCups.Contains(id))
            {
                _joinCups.Remove(id);
                _calender.RemoveAdditionalCupShedule(_cups[index]);
            }
            else
            {
                _joinCups.Add(id);
                _calender.ShowAdditionalCupShedule(_cups[index]);
            }

            _cupList.Refresh();
        }
    }

    void OnClickClear()
    {
        foreach (var join in _joinCups)
        {
            _calender.RemoveAdditionalCupShedule(EMCup.GetCup(join));
        }
        _joinCups.Clear();
        _cupList.Refresh();
    }

    void OnClickAutoSelect()
    {
        for (int i = 0; i < _cups.Count; i++)
        {
            if(_cups[i].mustJoin)
                OnSelectCup(i);
            else
            {
                bool full = true;
                for (int j = 0; j < _cups[i].Const.phase[0].Length; j++)
                {
                    if (_cups[i].phases[0]._group[j]._team.Count < _cups[i].PhaseConst(_cups[i].Const.phase[0][j]).teamCount)
                    {
                        full = false;
                        break;
                    }
                }
                if (!full)
                    OnSelectCup(i);
            }
        }
    }

    void Confirm()
    {
        bool noSelect = true;
        foreach (var cup in _cups)
        {
            if (_joinCups.Contains(cup.cupID))
            {
                noSelect = false;
                break;
            }
        }
        foreach (var c in _cups)
        {
            if (c.mustJoin)
            {
                noSelect = false;
                break;
            }
        }

        UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"STRINGS.WORD.CONFIRM", noSelect ? "STRINGS.UI.EMAIL.CUPSIGNUP.CUPSIGNUPEMPTYCONFIRM" : "STRINGS.UI.EMAIL.CUPSIGNUP.CUPSIGNUPCONFIRM", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(ConfirmCallback));
    }

    void ConfirmCallback(UIDialogBtnStat stat)
    {
        if(stat == UIDialogBtnStat.ok)
        {
            OnClickConfirm();

            foreach (var c in _joinCups)
            {
                EMCup cup = EMCup.GetCup(c);
                if (!cup.playerJoin)
                {
                    cup.playerJoin = true;
                }
            }

            foreach(var cup in _cups)
            {
                cup.BuildMatches(0);
            }

            _joinCups = new List<int>();

            _cover.SetActive(true);
        }
    }
}


