using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;

public class UITeamMemberItemInjury : MonoBehaviour {

    public TextScript _injuryName;
    public Text _recoveryTime;
    public Button _speedUpbtn;

    protected EMTeamMember _member;

    void Awake()
    {
        _speedUpbtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, SpeedUp);
    }

    void SpeedUp()
    {
        if(GameManager.Instance._game.GetRoomLevel(EMRoomType.HealthCenter) <= 0)
        {
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"", "word.needhealthcenter", UIDialogBtnStat.ok, null);
            return;
        }

        TransactionItem item = new TransactionItem();
        item.title = Language.Instance.GetText("word.treat") + " " + _member._data.nickName;
        item.cost = -_member.PlayerValue / 24;
        UIManager.Instance.Command(UIOperation.Show, UIModelName.FinanceExpense, UIManager.CanvasType.top, item, new UIFinanceExpense.UIFinanceExpenseCallBack(SpeedUpCallback));
    }

    void SpeedUpCallback(UIDialogBtnStat stat)
    {
        GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, Language.Instance.GetText("word.treat") + " " + _member._data.nickName, -_member.PlayerValue / 24, TransactionItem.ExpensesType.OtherOut);
        _member.beTreated = true;
        if (_member.mentalInjuredId != 0)
        {
            //_member.MentalFitness += GameManager.Instance._game.GetRoomFuncValue(EMRoomAddType.treateffectadd);
            _member.RecoverFromMentalHurt();
        }
        else if(_member.bodyInjuredId != 0)
        {
            //_member.BodyFitness += GameManager.Instance._game.GetRoomFuncValue(EMRoomAddType.treateffectadd);
            _member.RecoverFromPhysicalHurt();
        }
        UIManager.Instance.RefreshActiveUI();
    }

    public void Show(EMTeamMember member)
    {
        _member = member;

        if (_member.mentalInjuredId != 0)
        {
            _injuryName.ShowText(LuaManager.Instance.GetMentalInjure(member.mentalInjuredId).name);
            _recoveryTime.text = GetMentalHurtRecoveryTime();
        }
        else if (_member.bodyInjuredId != 0)
        {
            _injuryName.ShowText(LuaManager.Instance.GetPhysicalInjure(member.bodyInjuredId).name);
            _recoveryTime.text = GetPhysicalHurtRecoveryTime();
        }
        else
        {
            _injuryName.ShowText("");
            _recoveryTime.text = "";
        }

        _speedUpbtn.interactable = !_member.beTreated;
        _speedUpbtn.GetComponentInChildren<TextScript>().ShowText(_member.beTreated ? "word.treated" : "word.treat");
    }

    public string GetMentalHurtRecoveryTime()
    {
        int days = -1;
        foreach (var item in GameManager.Instance._game._trainingManager._trainingPlanData)
        {
            if (item.Value._memberId == _member._data.id)
            {
                float recovery = item.Value.GetMemberMentalRecovery();
                if (recovery > 0)
                {
                    days = Mathf.CeilToInt((100 - _member.MentalFitness) / recovery);
                }
                break;
            }
        }

        if (days > 1)
            return days + Language.Instance.GetText("word.days");
        else if (days >= 0)
            return days + Language.Instance.GetText("word.day");
        else
            return Language.Instance.GetText("word.infinity");
    }

    public string GetPhysicalHurtRecoveryTime()
    {
        int days = -1;
        foreach (var item in GameManager.Instance._game._trainingManager._trainingPlanData)
        {
            if (item.Value._memberId == _member._data.id)
            {
                float recovery = item.Value.GetMemberPhysicalRecovery();
                if (recovery > 0)
                {
                    days = Mathf.CeilToInt((100 - _member.BodyFitness) / recovery);
                }
                break;
            }
        }

        if (days > 1)
            return days + Language.Instance.GetText("word.days");
        else if (days >= 0)
            return days + Language.Instance.GetText("word.day");
        else
            return Language.Instance.GetText("word.infinity");
    }
}
