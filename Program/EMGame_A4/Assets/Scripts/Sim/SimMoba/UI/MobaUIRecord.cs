using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using XL.Game.Language;

public class MobaUIRecord : UIBase
{
    public UIScrollView2 _records;

    public Button _btnOK;
    public Button _btnCancel;

    private List<MobaGameRecordFileInfo> _recordFileInfos;

    protected override void Awake()
    {
        base.Awake();

        GameObject bg = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UIBlack") as GameObject);
        bg.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        bg.GetComponent<RectTransform>().SetAsFirstSibling();
        bg.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _btnOK.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnLoadRecord);
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnCancel);
        _records.Init(new UIScrollView2.ItemUpdateDeleget(this.OnRecordsItemUpdate));
    }

    bool OnRecordsItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if(index>= _recordFileInfos.Count)
            return false;

        item.name = index.ToString();
        item.gameObject.GetComponent<MobaUIRecordItem>().Show(_recordFileInfos[index]);
        item.GetComponent<MobaUIRecordItem>().OnSelected = OnItemSelected;
        _records.SelectedIndex = _records.SelectedIndex;
        item.gameObject.GetComponent<MobaUIRecordItem>()._deleteBtn.onClick.RemoveAllListeners();
        item.gameObject.GetComponent<MobaUIRecordItem>()._deleteBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { Delete(item); });
        item.GetComponent<Button>().onClick.RemoveAllListeners();
        item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickItem(item); });

        return true;
    }

    void Delete(GameObject obj)
    {
        int index = int.Parse(obj.name);
        _records.SelectedIndex = index;

        string d = Language.Instance.GetText("sent.deletefile");
        string d2 = string.Format(d, _recordFileInfos[_records.SelectedIndex].fileName);
        UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"word.deletefile", d2, UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(DeleteCallBack));

    }

    void DeleteCallBack(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            MobaGameRecordFileInfo fileInfo = _recordFileInfos[_records.SelectedIndex];

            if (File.Exists(fileInfo.fileInfo.FullName))
            {
                try
                {
                    File.Delete(fileInfo.fileInfo.FullName);
                }
                catch (IOException)
                {
                }
            }

            _recordFileInfos = MobaGameRecord.GetLocalRecordFileInfos();
            _records.Reload(_recordFileInfos.Count);
            _records.SelectedIndex = 0;
        }
    }

    void OnItemSelected()
    {
        //_itemInfo.gameObject.SetActive(true);
        //_itemInfo.Show(_gameDatafiles[_saveGames.SelectedIndex]);
    }

    void OnClickItem(GameObject obj)
    {
        int index = int.Parse(obj.name);
        _records.SelectedIndex = index;
    }

    void OnLoadRecord()
    {
        if(_records.SelectedIndex < _recordFileInfos.Count)
        {
            MobaGameRecord mobaRecord = new MobaGameRecord();
            MobaGameRecord.LoadData(_recordFileInfos[_records.SelectedIndex], ref mobaRecord);

            EMMatch match = new EMMatch();
            match._seasonId = (int)EMGameType.MOBA;
            GameManager.Instance._game.CurrentMatch = match;

            UIManager.Instance.Command(UIOperation.Show, UIModelName.LoadingMatch, UIManager.CanvasType.top, match, mobaRecord);
            UIManager.Instance._eventSystem.gameObject.SetActive(false);
        }

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.MobaUIRecord, UIManager.CanvasType.top);
    }

    void OnCancel()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.MobaUIRecord, UIManager.CanvasType.top);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _recordFileInfos = MobaGameRecord.GetLocalRecordFileInfos();
        _records.Reload(_recordFileInfos.Count);
        _records.SelectedIndex = 0;
    }

}