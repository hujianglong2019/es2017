using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;


public class UIWorkshopModsSubmitUpdate : MonoBehaviour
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

    private List<ModSteam> _publishedMods = new List<ModSteam>();
    private ModSteam _updateMod;
 
    void Awake()
    {
        this._nameList.onValueChanged.AddListener(OnModNameListDropdown);
        this._btnUpdateMod.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, new UnityAction(this.OnClickUpdateMod));
    }

    void OnEnable()
    {
        if (SteamManager.Initialized)
        {
            SteamModFetcher modFetcher = SteamManager.Instance.ModManager.ModFetcher;
            modFetcher.OnFetchPublishedSuccess = (Action<List<ModSteam>, uint>)Delegate.Combine(modFetcher.OnFetchPublishedSuccess, new Action<List<ModSteam>, uint>(this.OnFetchSuccess));
            modFetcher.OnFetchPublishedFailure = (Action<string>)Delegate.Combine(modFetcher.OnFetchPublishedFailure, new Action<string>(this.OnFetchFail));

            SteamModPublisher modPublisher = SteamManager.Instance.ModManager.ModPublisher;
            modPublisher.OnUploadComplete = (Action)Delegate.Combine(modPublisher.OnUploadComplete, new Action(this.OnUploadComplete));
            modPublisher.OnUploadFail = (Action<string>)Delegate.Combine(modPublisher.OnUploadFail, new Action<string>(this.OnUploadFail));
        }
    }

    void OnDisable()
    {
        if (SteamManager.Initialized)
        {
            SteamModFetcher modFetcher = SteamManager.Instance.ModManager.ModFetcher;
            modFetcher.OnFetchPublishedSuccess = (Action<List<ModSteam>, uint>)Delegate.Remove(modFetcher.OnFetchPublishedSuccess, new Action<List<ModSteam>, uint>(this.OnFetchSuccess));
            modFetcher.OnFetchPublishedFailure = (Action<string>)Delegate.Remove(modFetcher.OnFetchPublishedFailure, new Action<string>(this.OnFetchFail));

            SteamModPublisher modPublisher = SteamManager.Instance.ModManager.ModPublisher;
            modPublisher.OnUploadComplete = (Action)Delegate.Remove(modPublisher.OnUploadComplete, new Action(this.OnUploadComplete));
            modPublisher.OnUploadFail = (Action<string>)Delegate.Remove(modPublisher.OnUploadFail, new Action<string>(this.OnUploadFail));
        }
    }

    private void OnUploadComplete()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.MOD.MODSUBMIT.UPLOADCOMPLETE", UIDialogBtnStat.ok, null);
    }

    private void OnUploadFail(string msg)
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.ONUPLOADFAIL"), msg), UIDialogBtnStat.ok, null);
    }

    private void OnFetchSuccess(List<ModSteam> inSteamModList, uint inTotalMatchingResult)
    {
        Debug.Log("OnFetchSuccess");

        _publishedMods = SteamManager.Instance.ModManager.UserPublishedMods;

        InitModNameList();
    }

    private void OnFetchFail(string inErrorType)
    {
        Debug.Log("OnFetchFail");
    }

    void InitModNameList()
    {
        this._nameList.options.Clear();
        for (int i = 0; i < this._publishedMods.Count; i++)
        {
            this._nameList.options.Add(new Dropdown.OptionData(_publishedMods[i].ModDetails.m_rgchTitle));
        }
        this._nameList.value = 0;
        this._nameList.RefreshShownValue();
        OnModNameListDropdown(0);
    }

    void OnModNameListDropdown(int value)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0f);
        _updateMod = null;

        if ( value < this._publishedMods.Count)
        {
            _updateMod = this._publishedMods[value];
            _nameInput.text = _updateMod.ModDetails.m_rgchTitle;
            _description.text = _updateMod.ModDetails.m_rgchDescription;

            List<string> tags = _updateMod.Tags;
            string strs = "";
            foreach (var str in tags)
            {
                strs += Language.Instance.GetText("STRINGS.UI.MOD.TAG." + str.Replace('&', '_').ToUpper()) + ", ";
            }

            if (!string.IsNullOrEmpty(strs))
                _tags.text = strs.Substring(0, strs.LastIndexOf(','));
            else _tags.text = "";

        }

        this._btnUpdateMod.interactable = true;
    }

    public void Show()
    {
        if (!SteamManager.Instance.ModManager.ModPublisher.StagingMod.AssestBundleDataReady)
        {
            Utility.SetActive(_noDataTip.gameObject, true);
            Utility.SetActive(this.gameObject, false);
            return;
        }

        Utility.SetActive(_noDataTip.gameObject, false);
        Utility.SetActive(this.gameObject, true);

        _nameInput.transform.Find("Placeholder").GetComponent<Text>().text = Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.INPUTMODNAME");
        _description.transform.Find("Placeholder").GetComponent<Text>().text = Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.INPUTMODDESCRIPTION");

        Texture2D tex2d = SteamManager.Instance.ModManager.ModPublisher.StagingMod.GetPreviewImage();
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
        List<string> tags = SteamManager.Instance.ModManager.ModPublisher.StagingMod.Tags;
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
        if (SteamManager.Instance.ModManager.ModPublisher.StagingMod.AllModFiles.Count > 0)
        {
            foreach (var item in SteamManager.Instance.ModManager.ModPublisher.StagingMod.AllModFiles)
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
        _publishedMods = new List<ModSteam>();
        SteamManager.Instance.ModManager.ModFetcher.GetUserPublishedMods(new string[0], new string[0]);

    }

    void OnClickUpdateMod()
    {
        if (_updateMod != null)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);
            SteamManager.Instance.ModManager.ModPublisher.UpdateExistingMod(_updateMod.ModDetails.m_nPublishedFileId, _nameInput.text, _description.text);
        }
    }
}
