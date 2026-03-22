using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIStaffObserverInvestigateItem : MonoBehaviour
{
    public int _index;

    public GameObject _task, _empty;
    public Image _playerNation;
    public TMPro.TMP_Text _playerName;
    public Text _leftDays;
    public RectTransform _progress;

    private EMStaffObserver _observer;

	public void Show(EMStaffObserver observer)
    {
        _observer = observer;

        if(observer._investigateTask.Count > _index)
        {
            _task.SetActive(true);
            _empty.SetActive(false);

            EMTeamMember member = GameManager.Instance._game.GetTeamMember(observer._investigateTask[_index].target);
            _playerNation.sprite = ResourceManager.FindSprite("UI/nation", member._data.nation.ToString().ToLower());
            _playerName.text = "<link=\"ai_teammember:" + member._data.id.ToString() + "\">" + member._data.nickName + "</link>";

            _progress.localScale = new Vector3(1 - (float)observer._investigateTask[_index].time / LuaManager.Instance.GetInvestigateCostTime(), 1, 1);
            _leftDays.text = string.Format(Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.LEFTDAYS"), observer._investigateTask[_index].time.ToString());
        }
        else
        {
            _task.SetActive(false);
            _empty.SetActive(true);
        }
    }

    public void CancelInvestigate()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.STAFF_DETAIL.DETERMINETOCANCELINVESTIGATE", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(DoCancelInvestigate));
    }

    void DoCancelInvestigate(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            _observer.CancelInvestiage(_observer._investigateTask[_index].target);
            UIManager.Instance.RefreshActiveUI();
        }
    }
}
