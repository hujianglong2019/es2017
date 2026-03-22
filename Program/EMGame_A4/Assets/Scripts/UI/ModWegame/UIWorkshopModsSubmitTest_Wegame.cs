using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;


public class UIWorkshopModsSubmitTest_Wegame : MonoBehaviour
{
    public Toggle _testMod;
    public GameObject _noImage;
    public Image _preview;
    public Text _tags;
    public Text _data;
    public Button _btnConfirm;
    public Text _noDataTip;

    void Awake()
    {
        this._btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, new UnityAction(this.OnConfirm));
        this._testMod.onValueChanged.RemoveAllListeners();
        this._testMod.onValueChanged.AddListener(new UnityAction<bool>(this.OnActivateStagingMod));
    }

    void OnActivateStagingMod(bool value)
    {
        if (_testMod.isOn)
            this._testMod.transform.GetChild(1).GetComponent<Text>().ShowText("STRINGS.UI.MOD.MODSUBMIT.TESTON");
        else this._testMod.transform.GetChild(1).GetComponent<Text>().ShowText("STRINGS.UI.MOD.MODSUBMIT.TESTOFF");
    }

    void OnConfirm()
    {
        WeGameModManager modManager = WeGameManager.Instance.ModManager;
        modManager.ModPublisher.StagingMod.IsTestLocal = _testMod.isOn;
        GameManager.Instance.SetHandleLog(_testMod.isOn);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.WorkshopModsSubmit_Wegame, UIManager.CanvasType.top);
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

        this._testMod.isOn = WeGameManager.Instance.ModManager.ModPublisher.StagingMod.IsTestLocal;
        OnActivateStagingMod(this._testMod.isOn);

        ///Preview
        Texture2D tex2d = WeGameManager.Instance.ModManager.ModPublisher.StagingMod.GetPreviewImage();
        if (tex2d != null)
        {
            Utility.SetActive(_noImage, false);
            Utility.SetActive(_preview.gameObject, true);

            _preview.sprite = Sprite.Create(tex2d, new Rect(0, 0, tex2d.width, tex2d.height), Vector2.zero);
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
            _tags.text = strs.Substring(0, strs.LastIndexOf(','));
        else _tags.text = "";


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
    }
}
