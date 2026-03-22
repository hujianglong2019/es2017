using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using rail;


public class UIWorkshopModsSubmitUpdate_Wegame : MonoBehaviour
{
    public Button _btnUpdateMod;
    public Dropdown _nameList;
    public InputField _nameInput;
    public InputField _description;
    public Text _tags;
    public Text _tags_local;
    public Text _data;

    public GameObject _noImage;
    public Image _preview;
    public Text _noDataTip;

    public Text _version;

    private List<RailSpaceWorkDescriptor> _publishedMods = new List<RailSpaceWorkDescriptor>();
    private RailSpaceWorkDescriptor _updateMod;
    private IRailSpaceWork _updateModDetail;

    void Awake()
    {
        this._nameList.onValueChanged.AddListener(OnModNameListDropdown);
        this._btnUpdateMod.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, new UnityAction(this.OnClickUpdateMod));
    }

    void OnEnable()
    {
        if (WeGameManager.Initialized)
        {
            WeGameModFetcher modFetcher = WeGameManager.Instance.ModManager.ModFetcher;
            modFetcher.OnFetchMyPublishedSuccess = this.OnFetchSuccess;
            modFetcher.OnFetchMyPublishedFailure = this.OnFetchFail;

            WeGameModPublisher modPublisher = WeGameManager.Instance.ModManager.ModPublisher;
            modPublisher.OnUploadComplete = this.OnUploadComplete;
            modPublisher.OnUploadFail =  this.OnUploadFail;
        }
    }

    void OnDisable()
    {
        if (WeGameManager.Initialized)
        {
            WeGameModFetcher modFetcher = WeGameManager.Instance.ModManager.ModFetcher;
            modFetcher.OnFetchMyPublishedSuccess = null;
            modFetcher.OnFetchMyPublishedFailure = null;

            WeGameModPublisher modPublisher = WeGameManager.Instance.ModManager.ModPublisher;
            modPublisher.OnUploadComplete = null;
            modPublisher.OnUploadFail = null;
        }
    }

    private void OnUploadComplete()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.MOD.MODSUBMIT.UPLOADCOMPLETE", UIDialogBtnStat.ok, null);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.WorkshopModsSubmit_Wegame, UIManager.CanvasType.top);
    }

    private void OnUploadFail(string msg)
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.ONUPLOADFAIL"), msg), UIDialogBtnStat.ok, null);
    }

    private void OnFetchSuccess(AsyncQuerySpaceWorksResult result)
    {
        _publishedMods = result.spacework_descriptors;

        InitModNameList();
    }

    private void OnFetchFail(string inErrorType)
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.GETMYPUBLISHED_FAILED"), inErrorType), UIDialogBtnStat.ok, null);
    }

    void InitModNameList()
    {
        this._nameList.options.Clear();
        for (int i = 0; i < this._publishedMods.Count; i++)
        {
            this._nameList.options.Add(new Dropdown.OptionData(_publishedMods[i].name));
        }
        this._nameList.value = 0;
        this._nameList.RefreshShownValue();
        OnModNameListDropdown(0);
    }

    void OnModNameListDropdown(int value)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0f);
        _updateMod = null;

        if (value < this._publishedMods.Count)
        {
            _updateMod = this._publishedMods[value];
            _nameInput.text = _updateMod.name;
            _description.text = _updateMod.description;

            WeGameManager.Instance.ModManager.ModFetcher.UpdateMetadata( _updateMod.id,out _updateModDetail);
            List<string> tags = new List<string>();
            _updateModDetail.GetTags(tags);
            string strs = "";
            foreach (var str in tags)
            {
                strs += Language.Instance.GetText("STRINGS.UI.MOD.TAG." + str.Replace('&', '_').ToUpper()) + ", ";
            }
            if (!string.IsNullOrEmpty(strs))
                _tags.text = strs.Substring(0, strs.LastIndexOf(','));
            else _tags.text = "";

            string version = "";
            _updateModDetail.GetVersion(out version);
            _version.text = Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODVERSION") + ":" + version;

        }

        this._btnUpdateMod.interactable = true;
    }

    public void Show()
    {
        if (!WeGameManager.Instance.ModManager.ModPublisher.StagingMod.AssestBundleDataReady)
        {
            Utility.SetActive(_noDataTip.gameObject, true);
            Utility.SetActive(this.gameObject, false);
            return;
        }

        Utility.SetActive(_noDataTip.gameObject, false);
        Utility.SetActive(this.gameObject, true);

        _nameInput.transform.Find("Placeholder").GetComponent<Text>().text = Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.INPUTMODNAME");
        _description.transform.Find("Placeholder").GetComponent<Text>().text = Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.INPUTMODDESCRIPTION");

        Texture2D tex2d = WeGameManager.Instance.ModManager.ModPublisher.StagingMod.GetPreviewImage();
        if (tex2d != null)
        {
            Utility.SetActive(_noImage, false);
            Utility.SetActive(_preview.gameObject, true);
            _preview.sprite = Sprite.Create(tex2d, new Rect(0, 0, tex2d.width - 1, tex2d.height - 1), Vector2.zero);
        }
        else
        {
            Utility.SetActive(_noImage, true);
            Utility.SetActive(_preview.gameObject, false);
        }

        //Tags
        List<string> tags = WeGameManager.Instance.ModManager.ModPublisher.StagingMod.Tags;
        string strs = "";
        foreach (var str in tags)
        {
            strs += Language.Instance.GetText("STRINGS.UI.MOD.TAG." + str.Replace('&', '_').ToUpper()) + ", ";
        }
        if (!string.IsNullOrEmpty(strs))
            _tags_local.text = strs.Substring(0, strs.LastIndexOf(','));
        else _tags_local.text = "";


        //data
        string dataString = "";
        if (WeGameManager.Instance.ModManager.ModPublisher.StagingMod.AllModFiles.Count > 0)
        {
            foreach (var item in WeGameManager.Instance.ModManager.ModPublisher.StagingMod.AllModFiles)
            {
                string str = "";
                if (item.GetModFileTag() != null)
                {
                    str = Language.Instance.GetText("STRINGS.UI.MOD.TAG." + item.GetModFileTag().Replace('&', '_').ToUpper()) + ", " + item.FileInfo.FullName + "\n\n";
                }

                dataString += str;
            }
        }

        _data.text = dataString;


        this._btnUpdateMod.interactable = false;
   
        WeGameManager.Instance.ModManager.ModFetcher.GetMyPublished();

    }

    void OnClickUpdateMod()
    {
        if (_updateMod != null)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);

            string version = "";
            _updateModDetail.GetVersion(out version);
            int ver = 0;
            int.TryParse(version, out ver);
            ver++;
            WeGameManager.Instance.ModManager.ModPublisher.UpdateMod(_updateMod.id, _nameInput.text, _description.text, ver.ToString());
        }
    }
}
