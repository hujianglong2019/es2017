using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;


public class UIWorkshopModsSubmitCreate : MonoBehaviour
{
    public Button _btnSubmitMod;
    public InputField _nameInput;
    public InputField _description;
    public Text _tags;
    public Text _data;
    public GameObject _noImage;
    public Image _preview;
    public Text _noDataTip;

    private void Awake()
    {
        this._btnSubmitMod.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, new UnityAction(this.OnClickSubmitMod));
    }

    private void OnEnable()
    {
        if (SteamManager.Initialized)
        {
            SteamModPublisher modPublisher = SteamManager.Instance.ModManager.ModPublisher;
            modPublisher.OnUploadComplete = (Action)Delegate.Combine(modPublisher.OnUploadComplete, new Action(this.OnUploadComplete));
            modPublisher.OnUploadFail = (Action<string>)Delegate.Combine(modPublisher.OnUploadFail, new Action<string>(this.OnUploadFail));
        }
    }

    private void OnDisable()
    {
        if (SteamManager.Initialized)
        {
            SteamModPublisher modPublisher = SteamManager.Instance.ModManager.ModPublisher;
            modPublisher.OnUploadComplete = (Action)Delegate.Remove(modPublisher.OnUploadComplete, new Action(this.OnUploadComplete));
            modPublisher.OnUploadFail = (Action<string>)Delegate.Remove(modPublisher.OnUploadFail, new Action<string>(this.OnUploadFail));
        }
    }

    private void OnUploadComplete()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.MOD.MODSUBMIT.SUBMITMODCOMPLETE", UIDialogBtnStat.ok, null);
    }

    private void OnUploadFail(string msg)
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.SUBMITMODFAILED"), msg), UIDialogBtnStat.ok, null);
    }


    void OnClickSubmitMod()
    {
        if (string.IsNullOrEmpty(_nameInput.text))
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.MOD.MODSUBMIT.NAMECANNOTBEEMPTY", UIDialogBtnStat.ok, null);
            return;
        }

        SteamManager.Instance.ModManager.ModPublisher.PublishMod(_nameInput.text, _description.text);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);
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
            _tags.text = strs.Substring(0, strs.LastIndexOf(','));
        else _tags.text = "";


        //data
        string dataString = "";
        if (SteamManager.Instance.ModManager.ModPublisher.StagingMod.AllModFiles.Count >0)
        {
            foreach(var item in SteamManager.Instance.ModManager.ModPublisher.StagingMod.AllModFiles)
            {
                string str = "";
                if(item.GetModFileTag()!=null)
                {
                    str = Language.Instance.GetText("STRINGS.UI.MOD.TAG." + item.GetModFileTag().Replace('&','_').ToUpper() ) + ", " + item.FileInfo.FullName + "\n\n";
                }

                dataString += str;
            }
        }

        _data.text = dataString;

    }
}
