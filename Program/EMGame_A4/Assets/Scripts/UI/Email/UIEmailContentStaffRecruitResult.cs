using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentStaffRecruitResult : UIEmailContentItem
{
    public Text _text;
    public UIScrollViewLayoutGroup _scroll;
    private List<int> _result;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);
        _result = _data.data as List<int>;
        _scroll.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnScrollUpdate),_result.Count);

        _confirm.onClick.RemoveAllListeners();
        _confirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, FinishRecruit);
        _confirm.transform.GetChild(0).GetComponent<Text>().ShowText(Language.Instance.GetText("STRINGS.UI.EMAIL.STAFF.FINISHRECRUITING"));
        _text.ShowText(Language.Instance.GetText(_data.content));
    }

    bool OnScrollUpdate(int index, GameObject item)
    {
        if (index >= _result.Count)
            return false;

        item.GetComponent<UIEmailContentStaffRecruitResultItem>().Show(_result[index], _data.Responed);
        return true;
    }

    void FinishRecruit()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.EMAIL.STAFF.FINISHRECRUITINGQUESTION", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(OnFinish));
    }

    void OnFinish(UIDialogBtnStat stat)
    {
        if(stat == UIDialogBtnStat.ok)
        {
            base.OnClickConfirm();
            _scroll.Refresh();
        }
    }
}
