using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UISaveGamesLoad : UIBase
{
    //和SaveGames 分开逻辑清晰一些

    public RectTransform _rect;

    public UISaveGamesItemInfo _itemInfo;
    public UIScrollView2 _saveGames;

    public Button _btnDelete;
    public Button _btnOK;
    public Button _btnCancel;
    public UnityAction OnCancel;

    private List<SaveFileInfo> _gameDatafiles;


    protected override void Awake()
    {
        base.Awake();

        //GameObject bg = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UIBlack") as GameObject);
        //bg.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        //bg.GetComponent<RectTransform>().SetAsFirstSibling();
        //bg.GetComponent<RectTransform>().localPosition = Vector3.zero;
        //bg.GetComponent<UIBlurEffect>().OnBlurEffectEnd = OnBlurEffectEnd;

        _saveGames.Init(new UIScrollView2.ItemUpdateDeleget(this.OnItemUpdate));
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _btnDelete.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnDelete);
        _btnOK.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnLoad);

    }

    //void OnBlurEffectEnd()
    //{
    //    _rect.gameObject.SetActive(true);
    //}

    bool OnItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _gameDatafiles.Count)
            return false;

        item.name = index.ToString();

        item.GetComponent<UISaveGamesItem>().OnSelected = OnItemSelected;
        _saveGames.SelectedIndex = _saveGames.SelectedIndex;

        item.GetComponent<Button>().onClick.RemoveAllListeners();
        item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickItem(item); });
        item.GetComponent<UISaveGamesItem>().Show( _gameDatafiles[index]);
        
        return true;
    }

    void OnItemSelected()
    {
        _itemInfo.gameObject.SetActive(true);
        _itemInfo.Show(_gameDatafiles[_saveGames.SelectedIndex]);

        if (_saveGames.SelectedIndex >= 0)
        {
            _btnOK.interactable = true;
        }
    }

    void OnClickItem(GameObject obj)
    {
        int index = int.Parse(obj.name);
        _saveGames.SelectedIndex = index;
    }
 

    #region Delete
    void BtnDelete()
    {
        if (_saveGames.SelectedIndex != -1)
        {
            string d = Language.Instance.GetText("sent.deletefile");
            string d2 = string.Format(d, _gameDatafiles[_saveGames.SelectedIndex].GetDisplayName());
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top, "STRINGS.UI.SAVELOAD.DELETEFILE_TITLE", d2, UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(DeleteCallBack));
        }
        else
        {
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top, "STRINGS.UI.SAVELOAD.DELETEFILE_TITLE", "STRINGS.UI.SAVELOAD.NOFILESELECTED", UIDialogBtnStat.ok, null);
        }
    }

    void DeleteCallBack(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            GameManager.Instance._saveSystem.Delete(_gameDatafiles[_saveGames.SelectedIndex]);
            ReloadFileData();
            //OnBlurEffectEnd();
        }
    }
    #endregion

    #region Load
    void BtnLoad()
    {
        if (_saveGames.SelectedIndex >= 0)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.LoginLoading, UIManager.CanvasType.normal, false);
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.Login, UIManager.CanvasType.normal);
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.SaveGamesLoad, UIManager.CanvasType.normal);
            GameManager.Instance._saveSystem.Load(_gameDatafiles[_saveGames.SelectedIndex]);
        }
    }
    #endregion

    #region Cancel
    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.SaveGamesLoad, UIManager.CanvasType.normal);

        if (OnCancel != null)
            OnCancel();
    }
    #endregion


    public override void Open(params object[] argument)
    {
        base.Open(argument);
        ReloadFileData();
    }


    void ReloadFileData()
    {
        //_rect.gameObject.SetActive(false);
        _itemInfo.gameObject.SetActive(false);
        GameManager.Instance._saveSystem.Refresh();
        _gameDatafiles = GameManager.Instance._saveSystem._saveFileList;
        _saveGames.Reload(_gameDatafiles.Count);

        if (_gameDatafiles.Count <= 0)
        {
            _btnDelete.interactable = false;
            _btnOK.interactable = false;
        }
        else
        {
            _btnDelete.interactable = true;
            _btnOK.interactable = true;
        }

        if(_saveGames.SelectedIndex == -1)
        {
            _btnOK.interactable = false;
        }
    }
}
