using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using System.Linq;

public class UIEmailContentItemCreateTeam : UIEmailContentItem
{
    public Text _content;
    public UIScrollView2 _createTeams;
    public Text _moneyNeed;
    public Text _remain;
    public Button _btnCreateTeam;
    public Button _btnRemind;
    public GameObject _tip;
 
    public Button _cancel;
    
 
    protected List<int> _teamsId;
    private long _thisTeamCost;
    void Awake()
    {
        _createTeams.Init(new UIScrollView2.ItemUpdateDeleget(OnCreateTeamUpdate));
        _btnCreateTeam.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Resure);
        _btnRemind.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Remain);
        _btnCreateTeam.transform.Find("Text").GetComponent<Text>().text = "word.createteam";
        _btnRemind.transform.Find("Text").GetComponent<Text>().text = "word.remainnextweek";
        _remain.text = Language.Instance.GetText("word.nextremain");
    }

    void Resure()
    {
        if (_teamsId.Count == 0)
        {
            _btnCreateTeam.transform.parent.gameObject.SetActive(false);
            _content.text = Language.Instance.GetText("sent.havenoteamchoose");
            return;
        }

        TransactionItem item = new TransactionItem();
        item.title = Language.Instance.GetText("word.creatteamsalary{0:S}");
        item.cost = -_thisTeamCost;
        UIManager.Instance.Command(UIOperation.Show, UIModelName.FinanceExpense, UIManager.CanvasType.top, item, new UIFinanceExpense.UIFinanceExpenseCallBack(CreateTeam));
    }

    void CreateTeam(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(_teamsId[_createTeams.SelectedIndex]);
            team.GetClub()._data.teams.Remove(team._data.id);
            GameManager.Instance._game.GetPlayerClub()._data.teams.Add(team._data.id);
            team._data.clubId = GameManager.Instance._game.GetPlayerClub()._data.id;

            foreach (var m in team.GetAllTeamMember())
            {
                GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, m._data.nickName, -m.GetSalary(), TransactionItem.ExpensesType.PlayerWages);
            }
            _teamsId.RemoveAt(_createTeams.SelectedIndex);
            _createTeams.Reload(_teamsId.Count);

            Confirm(UIDialogBtnStat.ok);
        } 
    }

    void Remain()
    {
        UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"", "word.confirmremain", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(Confirm));
    }

    void Confirm(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            GameManager.Instance._game._emailManager.RemoveEmail(_data);
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Email, UIManager.CanvasType.normal);
        }
    }


    bool OnCreateTeamUpdate(bool init,int index,GameObject item)
    {
        if (init)
            return false;

        if (index >= _teamsId.Count)
            return false;
        

        item.name = index.ToString();
        item.GetComponent<Button>().onClick.RemoveAllListeners();
        item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickItem(item); });
        item.GetComponent<UIEmailContentItemCreateTeamItem>().Show(_teamsId[index]);
        if (index == 0)
            OnClickItem(item);
        return true;
    }

    void OnClickItem(GameObject item)
    {
        int index = int.Parse(item.name);
        _createTeams.SelectedIndex = index;
        long cTeamMoney = 0;
        for (int i = 0; i < 5; i++)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(GameManager.Instance._game.GetTeam(_teamsId[index])._data.members[i]);
            cTeamMoney += member.CurrentContract.salary;
        }
        string s = Language.Instance.GetText("word.creatteamsalary{0:S}");
        s = string.Format(s,Utility.GetMoneyWithSymbol(cTeamMoney,GameConst.CurrencyType()));
        _thisTeamCost = cTeamMoney;
        _moneyNeed.text = s;
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);
 
        _content.text = Language.Instance.GetText(_data.content);
        _teamsId = _data.data as List<int>;
        if (_teamsId.Count > 0)
        {
            _createTeams.Reload(_teamsId.Count);
            _createTeams.SelectedIndex = 0;
        }
  
    }
}
