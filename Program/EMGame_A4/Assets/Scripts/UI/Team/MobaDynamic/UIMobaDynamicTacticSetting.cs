using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIMobaDynamicTacticSetting : MonoBehaviour
{
    public UIMobaTacticSetting _setting;
    public Button _btnConfirm, _btnCancel;

    protected int[] _temp;

    void Awake()
    {
        _setting = Instantiate(_setting);
        _setting.transform.SetParent(transform);
        _setting.transform.localScale = Vector3.one;
        _setting.transform.localPosition = Vector3.zero;

        _btnConfirm.transform.SetAsLastSibling();
        _btnCancel.transform.SetAsLastSibling();

        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnCancel);
    }

    public void Show()
    {
        int[] value = GameManager.Instance.GetPlayerTeam()._data.mobaLineupData.teamInstruction;
        _temp = new int[value.Length];
        for (int i = 0; i < value.Length; i++)
        {
            _temp[i] = value[i];
        }

        if (MobaUIController.Instance._careerMode)
            _setting.GetComponent<UICareerStartMatchTactic>().Show();
        else
            _setting.Show();

        Utility.SetActive(_btnConfirm.gameObject, true);
        Utility.SetActive(_btnCancel.gameObject, true);

        MobaGame.Instance.ShowBlurEffect(true);
    }

    void Close()
    {
        UITeamDetailsDynamicManager.Instance.Close();

        MobaUIController.Instance.EndTacticPause();

        MobaGame.Instance.EventController.ChangeStrategy(false);

        MobaGame.Instance.GetCoreGame().RecordTeamTacticSettings(MobaGame.Instance.TickCount);

        MobaGame.Instance.ShowBlurEffect(false);
    }

    void OnCancel()
    {
        if (MobaUIController.Instance._careerMode)
        {
            Utility.SetActive(_btnConfirm.gameObject, false);
            Utility.SetActive(_btnCancel.gameObject, false);

            List<UICareerDialogueCustom.DialogData> data = new List<UICareerDialogueCustom.DialogData>();
            data.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.SIM_MOBA.TACTICSETTING.CANCEL_DIALOG_CONTENT") });
            data.Add(new UICareerDialogueCustom.DialogData() {
                _type = UICareerDialogueCustom.DialogDataType.MultipleChoice,
                _choices = new List<string>() { XL.Game.Language.Language.Instance.GetText("STRINGS.WORD.CONFIRM"), XL.Game.Language.Language.Instance.GetText("STRINGS.WORD.CANCEL") },
                _choiceEffect = new List<UICareerDialogueCustom.DialogAction>() {
                            new UICareerDialogueCustom.DialogAction() { _type = UICareerDialogueCustom.DialogActionType.DoMethod, _method = (b)=>
                            {
                                ConfirmCancel(UIDialogBtnStat.ok);
                            } } ,
                            new UICareerDialogueCustom.DialogAction() {  _type = UICareerDialogueCustom.DialogActionType.DoMethod, _method = (b)=>
                            {
                                Utility.SetActive(_btnConfirm.gameObject, true);
                                Utility.SetActive(_btnCancel.gameObject, true);
                            } } }
            });
            UICareerDialogueCustom.Show(data, null, UIManager.CanvasType.moba_top)._single = true;
        }
        else
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.moba_top, "", "STRINGS.UI.SIM_MOBA.TACTICSETTING.CANCEL_DIALOG_CONTENT", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(ConfirmCancel));
    }

    void ConfirmCancel(UIDialogBtnStat stat)
    {
        if(stat == UIDialogBtnStat.ok)
        {
            int[] value = new int[_temp.Length];
            for (int i = 0; i < value.Length; i++)
            {
                value[i] = _temp[i];
            }

            if(GameManager.Instance._gameMode == GameMode.Club)
                GameManager.Instance.GetPlayerTeam()._data.mobaLineupData.teamInstruction = value;
            else if(GameManager.Instance._gameMode == GameMode.Career)
                GameManager.Instance._careerGame._teamInstruction = value;
            Close();
        }
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Return))
        {
            Close();
        }

        else if(Input.GetKeyDown(KeyCode.Escape))
        {
            OnCancel();
        }
    }
}
