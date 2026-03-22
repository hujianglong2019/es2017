using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using rail;

public class UIWorkshopModsItemDetail_Wegame : MonoBehaviour
{
    public RawImage _previewImage;
    public GameObject _noImageObject;
    public Button _btnURL;
    public Text _title;
    public Text _tag;
    public Text _descrption;
    public Text _editor;
    public Text _version;

    public Text _fileSize;
    public Text _fileSubmitDate;
    public Text _fileUpdateDate;

    public Toggle _btnReviewUp;
    public Toggle _btnReviewDown;
    public Text _countReviewUp;
    public Text _countReviewDown;

    public Text _subCount;
    public Text _rating;

    private ModWeGame _modWegame;
    private IRailBrowser _browser_render = null;

    private void Awake()
    {
        _btnURL.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickURL);
    }

    private void OnReviewUp(bool value)
    {
        if (value)
        {
            WeGameManager.Instance.ModManager.ModVoter.OnFailure = OnVoteFailure;
            WeGameManager.Instance.ModManager.ModVoter.OnSuccess = OnVoteSuccess_Five;
            WeGameManager.Instance.ModManager.ModVoter.Vote(_modWegame.ID_Wegame, EnumRailSpaceWorkVoteValue.kRailSpaceWorkVoteFive);
        }
    }

    private void OnReviewDown(bool value)
    {
        if (value)
        {
            WeGameManager.Instance.ModManager.ModVoter.OnFailure = OnVoteFailure;
            WeGameManager.Instance.ModManager.ModVoter.OnSuccess = OnVoteSuccess_There;
            WeGameManager.Instance.ModManager.ModVoter.Vote(_modWegame.ID_Wegame, EnumRailSpaceWorkVoteValue.kRailSpaceWorkVoteThree);
        }
    }

    void OnVoteFailure(string error)
    {
        WeGameManager.Instance.ModManager.ModVoter.OnFailure = null;
        WeGameManager.Instance.ModManager.ModVoter.OnSuccess = null;
    }

    void OnVoteSuccess_Five(AsyncVoteSpaceWorkResult result)
    {
        if (result.id != _modWegame.ID_Wegame)
            return;

        WeGameManager.Instance.ModManager.ModVoter.OnFailure = null;
        WeGameManager.Instance.ModManager.ModVoter.OnSuccess = null;
        _modWegame.MyVote = 5;
    }

    void OnVoteSuccess_There(AsyncVoteSpaceWorkResult result)
    {
        if (result.id != _modWegame.ID_Wegame)
            return;

        WeGameManager.Instance.ModManager.ModVoter.OnFailure = null;
        WeGameManager.Instance.ModManager.ModVoter.OnSuccess = null;
        _modWegame.MyVote = 1;
    }

    void OnClickURL()
    {
        IRailBrowserHelper browser_helper = rail_api.RailFactory().RailBrowserHelper();
        _browser_render = browser_helper.AsyncCreateBrowser(_modWegame.URL, 1024, 768, "");
        if (_browser_render != null)
        {
            Debug.Log("CreateRender success!");
        }
        else
        {
            Debug.Log("CreateRender failed!");
        }
    }

    public void Show(ModWeGame modWegame)
    {
        _modWegame = modWegame;
        ShowInfo(_modWegame);
    }

    private void OnEnable()
    {
        if (_modWegame != null)
        {
            _btnURL.gameObject.SetActive(true);
        }
        else
        {
            _btnURL.gameObject.SetActive(false);
        }
    }

    void ShowInfo(ModWeGame modWegame)
    {
        if(_modWegame!=null)
        {
            _btnURL.gameObject.SetActive(true);
        }
        else
        {
            _btnURL.gameObject.SetActive(false);
        }

        _descrption.text= modWegame.Description;
        _title.text = modWegame.Name;

        if(modWegame.PreviewTexture == null )
        {
           Utility.SetActive(_noImageObject.gameObject,true);
           Utility.SetActive(_previewImage.gameObject,false);
        }
        else
        {
            Utility.SetActive(_previewImage.gameObject, true);
            _previewImage.texture = modWegame.PreviewTexture;
        }

        _btnReviewUp.onValueChanged.RemoveAllListeners();
        _btnReviewDown.onValueChanged.RemoveAllListeners();

        _btnReviewUp.isOn = false;
        _btnReviewDown.isOn = false;

        int vote = modWegame.MyVote;
        if(vote >=4)
        {
            _btnReviewUp.isOn = true;
            _btnReviewDown.isOn = false;
        }
        else if(vote >= 1 && vote < 4)
        {
            _btnReviewUp.isOn = false;
            _btnReviewDown.isOn = true;
        }

        _btnReviewUp.onValueChanged.AddListener(OnReviewUp);
        _btnReviewDown.onValueChanged.AddListener(OnReviewDown);

        _rating.text = Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.RATING") + " : " + modWegame.Score + "%";
        _subCount.text = Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.SUBSCRIBEDCOUNT") + " : " + modWegame.TotalSubs;

        _countReviewUp.text = modWegame.TotalGood.ToString();
        _countReviewDown.text = modWegame.TotalBad.ToString();

        if (null != _tag)
        {
            List<string> tagString = modWegame.Tags;
            string strs = "";
            foreach (var str in tagString)
            {
                strs += Language.Instance.GetText("STRINGS.UI.MOD.TAG." + str.Replace('&', '_').ToUpper()) + ", ";
            }
            if (!string.IsNullOrEmpty(strs))
                _tag.text = strs.Substring(0, strs.LastIndexOf(','));
            else _tag.text = "";
        }

        _version.text = Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODVERSION") + " : " + modWegame.Version;
        _editor.text = modWegame.AuthorName;

        if (_fileSize != null)
        {
            this._fileSize.text = ((float)modWegame.WorkFileSize / (1024f*1024f)).ToString("0.00") + Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.MB");
            this._fileSubmitDate.text = Utility.FormatDateTime(Utility.FromUnixTime(modWegame.CreateTime));
            this._fileUpdateDate.text = Utility.FormatDateTime(Utility.FromUnixTime(modWegame.LastUpdateTime));
        }
    }
}
