using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UISaveGames : UIBase
{
    public UISaveGamesItemInfo _itemInfo;
 
    public UIScrollView2 _saveGames;
    public TMPro.TMP_InputField _dataFileName;
    public Text _title;

    public Button _btnDelete;
    public Button _btnSave, _btnLoad;
    public Button _btnCancel;
    public UnityAction OnCancel;

    public Button _btnLocal, _btnCloud,_btnOpenDir;
    public Text _openDirText;
    public GameObject _cloudPanel;
    public Text _cloudTotal, _cloudAvaliable;

    //public GameObject _tabs;

    private List<SaveFileInfo> _gameDatafiles;

    private bool _isSave;

    bool IsLocal { get { return !_btnLocal.interactable; } }

    protected override void Awake()
    {
        base.Awake();
  
        //GameObject bg = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UIBlack") as GameObject);
        //bg.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        //bg.GetComponent<RectTransform>().SetAsFirstSibling();
        //bg.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _dataFileName.onValueChanged.AddListener(OnDataFileNameValueChanged);
        _saveGames.Init(new UIScrollView2.ItemUpdateDeleget(this.OnItemUpdate));
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _btnDelete.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnDelete);
        _btnSave.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnSave);
        _btnLoad.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnLoad);
        _btnLocal.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnLocal);
        _btnCloud.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnCloud);
        _btnOpenDir.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OpenSaveDir);
    }

    bool OnItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _gameDatafiles.Count)
        {
            item.SetActive(false);
            return false;
        }

        item.name = index.ToString();

        item.GetComponent<UISaveGamesItem>().OnSelected = OnItemSelected;
        _saveGames.SelectedIndex = _saveGames.SelectedIndex;

        item.GetComponent<Button>().onClick.RemoveAllListeners();
        item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickItem(item); });
        item.GetComponent<UISaveGamesItem>().Show( _gameDatafiles[index]);
        item.SetActive(true);
        
        return true;
    }

    void OnItemSelected()
    {
        _itemInfo.gameObject.SetActive(true);
        _itemInfo.Show(_gameDatafiles[_saveGames.SelectedIndex]);
    }

    void OnClickItem(GameObject obj)
    {
        int index = int.Parse(obj.name);
        _saveGames.SelectedIndex = index;
        _dataFileName.text = _gameDatafiles[_saveGames.SelectedIndex].GetDisplayName();
    }

    void OnDataFileNameValueChanged(string str)
    {
        int selectedIndex = -1;

        if (null != _gameDatafiles)
        {
            for (int i = 0; i < _gameDatafiles.Count; i++)
            {
                if (_gameDatafiles[i].GetDisplayName() == _dataFileName.text)
                {
                    selectedIndex = i;
                }
            }
        }

        if (selectedIndex != -1)
            _saveGames.SelectedIndex = selectedIndex;
        else _saveGames.SelectedIndex = -1;
    }

    #region Cloud
    void BtnLocal()
    {
        if(_isSave)
        {

        }
        else
        {
            _dataFileName.text = "";
        }

        _btnLocal.interactable = false;
        _btnCloud.interactable = true;
        _cloudPanel.SetActive(false);
        ReloadFileData();

        _openDirText.ShowText("STRINGS.UI.SAVELOAD.OPENLOCALDIR");
    }

    void BtnCloud()
    {
        if(_isSave)
        {
            
        }
        else
        {
            _dataFileName.text = "";
        }

        _btnLocal.interactable = true;
        _btnCloud.interactable = false;
        _cloudPanel.SetActive(true);
        ReloadFileData();

        _openDirText.ShowText("STRINGS.UI.SAVELOAD.OPENCLOUDDIR");
    }
    #endregion

    #region Delete
    private int _deleteIndex;
    void BtnDelete()
    {
        if (_saveGames.SelectedIndex != -1)
        {
            _deleteIndex = _saveGames.SelectedIndex;
            string d = Language.Instance.GetText("STRINGS.UI.SAVELOAD.DELETEFILE");
            string d2 = string.Format(d, _gameDatafiles[_saveGames.SelectedIndex].GetDisplayName());
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top, "STRINGS.UI.SAVELOAD.DELETEFILE_TITLE", d2, UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(DeleteCallBack));
        }
        else
        {
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top, "STRINGS.UI.SAVELOAD.NOFILESELECTED_TITLE", "STRINGS.UI.SAVELOAD.NOFILESELECTED", UIDialogBtnStat.ok, null);
        }
    }

    public void Delete(GameObject g)
    {
        int index = int.Parse(g.name);
        if (index >= 0)
        {
            _deleteIndex = index;
            string d = Language.Instance.GetText("STRINGS.UI.SAVELOAD.DELETEFILE");
            string d2 = string.Format(d, _gameDatafiles[index].GetDisplayName());
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top, "STRINGS.UI.SAVELOAD.DELETEFILE_TITLE", d2, UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(DeleteCallBack));
        }
        else
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "STRINGS.UI.SAVELOAD.NOFILESELECTED_TITLE", "STRINGS.UI.SAVELOAD.NOFILESELECTED", UIDialogBtnStat.ok, null);
        }
    }

    void DeleteCallBack(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            GameManager.Instance._saveSystem.Delete(_gameDatafiles[_deleteIndex]);
            ReloadFileData();
            _dataFileName.text = "";
        }
    }
    #endregion

    #region Save
    void BtnSave()
    {
        if (_saveGames.SelectedIndex >= 0)
        {
            string wordtitle = Language.Instance.GetText("STRINGS.UI.SAVELOAD.REPLACEEXISTINGFILE_TITLE") + "?";
            string wordContent = Language.Instance.GetText("STRINGS.UI.SAVELOAD.REPLACEEXISTINGFILE");
            wordContent = string.Format(wordContent, _gameDatafiles[_saveGames.SelectedIndex].GetDisplayName());
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,wordtitle, wordContent, UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(SaveGameCallBack));
        }
        else if (_saveGames.SelectedIndex == -1)
        {
            if(_dataFileName.text=="")
                _dataFileName.text = System.DateTime.Now.ToString("yyyy-MM-dd") + " " + GameManager.Instance._game.GetPlayerClub()._data.name;

            if (Language.Instance.ContainSensitiveWords(_dataFileName.text))
            {
                _dataFileName.text = Language.Instance.GetText("STRINGS.UI.LOGIN.CONTAINSENSITIVE");
                return;
            }
            GameManager.Instance._game._isCloud = !IsLocal;
            GameManager.Instance._saveSystem.OnSaveComplete += ReloadFileData;
            UIManager.Instance.Command(UIOperation.Show, UIModelName.SaveLoadProgress, UIManager.CanvasType.top, GameManager.Instance._saveSystem.FileNameFilter(_dataFileName.text));
            //GameManager.Instance._saveSystem.SaveAs(_dataFileName.text, false, true);
        }

    }

    void SaveGameCallBack(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            GameManager.Instance._game._isCloud = !IsLocal;
            GameManager.Instance._saveSystem.OnSaveComplete += ReloadFileData;
            UIManager.Instance.Command(UIOperation.Show, UIModelName.SaveLoadProgress, UIManager.CanvasType.top, _gameDatafiles[_saveGames.SelectedIndex].GetDisplayName());
            //GameManager.Instance._saveSystem.SaveImplementation(_gameDatafiles[_saveGames.SelectedIndex]._gameInfo.fileName, false, true);
        }
    }
    #endregion

    #region load
    void BtnLoad()
    {
        if (_saveGames.SelectedIndex >= 0)
        {
            string wordtitle = Language.Instance.GetText("STRINGS.UI.SAVELOAD.LOAD");
            string wordContent = Language.Instance.GetText("STRINGS.UI.SAVELOAD.LOAD") + " " + _gameDatafiles[_saveGames.SelectedIndex].GetDisplayName() + " ?";
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,wordtitle, wordContent, UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(LoadGameCallBack));
        }
    }

    void LoadGameCallBack(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            UIManager.Instance.ClearAllUI();

            UIManager.Instance.Command(UIOperation.Show, UIModelName.LoginLoading, UIManager.CanvasType.normal, false);
            //UIManager.Instance.Command(UIOperation.Hide, UIModelName.Pause, UIManager.CanvasType.top);
            //UIManager.Instance.Command(UIOperation.Hide, UIModelName.SaveGames, UIManager.CanvasType.top);
            GameManager.Instance._saveSystem.Load(_gameDatafiles[_saveGames.SelectedIndex]);
        }
    }
    #endregion

    #region Cancel
    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.SaveGames, this._canvasType);

        if (OnCancel != null)
        {
            OnCancel();
            OnCancel = null;
        }
    }
    #endregion


    void OpenSaveDir()
    {
        string v_OpenFolderPath =   SaveSystem._saveLocationCloud  ;
        if (IsLocal)
            v_OpenFolderPath =  SaveSystem._saveLocationLocal  ;

        System.Diagnostics.Process.Start("explorer.exe", v_OpenFolderPath);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _isSave = (bool)argument[0];

        if(_isSave) //显示存档界面
        {
            _title.ShowText("STRINGS.UI.SAVELOAD.SAVEGAME");
            _btnLoad.gameObject.SetActive(false);
            _btnSave.gameObject.SetActive(true);
            //_dataFileName.gameObject.SetActive(true);
            //RectTransform rect = _saveGames.GetComponent<RectTransform>();
            //rect.anchoredPosition = new Vector2(296, -428);
            //rect.sizeDelta = new Vector2(532, 560);
            //_tabs.SetActive(true);

            _dataFileName.interactable = true;
            _dataFileName.text = System.DateTime.Now.ToString("yyyy-MM-dd") + " " + GameManager.Instance._game.GetPlayerClub()._data.name;
        }
        else //显示读档界面
        {
            _title.ShowText("STRINGS.UI.SAVELOAD.LOADGAME");
            _btnLoad.gameObject.SetActive(true);
            _btnSave.gameObject.SetActive(false);
            //_dataFileName.gameObject.SetActive(false);
            //RectTransform rect = _saveGames.GetComponent<RectTransform>();
            //rect.anchoredPosition = new Vector2(296, -396.25f);
            //rect.sizeDelta = new Vector2(532, 623.5f);
            //_tabs.SetActive(false);

            _dataFileName.interactable = false;
            _dataFileName.text = "";
        }

        if (SteamManager.Initialized)
        {
            ulong[] cloud = SteamManager.Instance.CheckCloudStatus();
            if(null != cloud)
            {
                _cloudTotal.text = (cloud[0] / 1024 / 1024f).ToString("F2") + "MB";
                _cloudAvaliable.text = (cloud[1] / 1024 / 1024f).ToString("F2") + "MB";
            }
        }
        if (null != GameManager.Instance._game)
        {
            if (GameManager.Instance._game._isCloud)
            {
                BtnCloud();
            }
            else
            {
                BtnLocal();
            }
        }
        else
        {
            ReloadFileData();
        }
    }

    void ReloadFileData()
    {
        bool isLocal = IsLocal;

        GameManager.Instance._saveSystem.Refresh();
        _itemInfo.gameObject.SetActive(false);
        //_gameDatafiles = GameManager.Instance._saveSystem._saveFileList;
        _gameDatafiles = new List<SaveFileInfo>();

        if (isLocal)
        {
            _gameDatafiles = GameManager.Instance._saveSystem._saveFileList;
        }
        else
        {
            _gameDatafiles = GameManager.Instance._saveSystem._saveFileListCloud;
        }

        _saveGames.Reload(_gameDatafiles.Count);

        if (_gameDatafiles.Count <= 0)
        {
            _btnDelete.interactable = false;
            _btnLoad.interactable = false;
        }
        else
        {
            _btnDelete.interactable = true;
            _btnLoad.interactable = true;
        }
    }
}
