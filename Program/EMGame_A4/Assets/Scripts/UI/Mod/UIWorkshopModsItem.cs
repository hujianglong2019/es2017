using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using XL.Game.Language;

public class UIWorkshopModsItem : MonoBehaviour
{
    public RawImage _previewImage;
    public GameObject _noImageObject;
    public Button _url;
    public Text _title;
    public Text _tag;
    public Text _descrption;
    public Text _editor;

    public Text _fileSize;
    public Text _fileSubmitDate;
    public Text _fileUpdateDate;

    public UIOverallStar _star;
    public Text _rating;
    public Toggle _btnReviewUp;
    public Toggle _btnReviewDown;

    public Button _btnSubscribe;
    public Button _btnUnsubscribe;

    public Toggle _toggleActive;

    public GameObject _installed;

    public Image _installingValue;
    public Text _installingText;

    public Button _btnSelect;
    public Image _selectBg;

    public Action<int> OnSelected;

    private ModSteam _mod;
    private UIWorkshopMods _owner;
    private int _modIndex;
    private Vector2 _maxSizePreview = new Vector2(256f, 128f);

    private void Awake()
    {
        _btnSubscribe.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickSubscribe);
        _btnUnsubscribe.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickUnSubscribe);
        _url.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickURL);
        this._toggleActive.onValueChanged.AddListener(new UnityAction<bool>(this.OnActivateToggle));

        if (_btnReviewUp!=null)
        {
            this._btnReviewUp.onValueChanged.AddListener(delegate (bool value)
            {
                this.Vote(true, value);
            });
            this._btnReviewDown.onValueChanged.AddListener(delegate (bool value)
            {
                this.Vote(false, value);
            });
        }

        if(_btnSelect!=null)
        {
            _btnSelect.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickSelect);
        }
    }

    void OnClickURL()
    {
        SteamManager.Instance.ModManager.OpenItemWebpageOnOverlay(this._mod);
    }

    void OnClickSelect()
    {
        if (OnSelected != null)
            OnSelected(_modIndex);
    }

    private void OnEnable()
    {
        if (SteamManager.Initialized && _btnReviewUp != null)
        {
            SteamModVoter modVoter = SteamManager.Instance.ModManager.ModVoter;
            modVoter.OnGetVoteSuccessful = (Action<ulong, bool, bool, bool>)Delegate.Combine(modVoter.OnGetVoteSuccessful, new Action<ulong, bool, bool, bool>(this.OnGetSteamModVote));
            modVoter.OnVoteSuccessful = (Action<ulong, bool>)Delegate.Combine(modVoter.OnVoteSuccessful, new Action<ulong, bool>(this.OnVoteSteamMod));

            SteamModFetcher modFetcher = SteamManager.Instance.ModManager.ModFetcher;
            modFetcher.OnFetchSteamModAuthor = (Action<ulong>)Delegate.Combine(modFetcher.OnFetchSteamModAuthor, new Action<ulong>(this.OnFetchAuthorName));
        }
    }
    private void OnDisable()
    {
        if (SteamManager.Initialized && _btnReviewUp != null)
        {
            SteamModVoter modVoter = SteamManager.Instance.ModManager.ModVoter;
            modVoter.OnGetVoteSuccessful = (Action<ulong, bool, bool, bool>)Delegate.Remove(modVoter.OnGetVoteSuccessful, new Action<ulong, bool, bool, bool>(this.OnGetSteamModVote));
            modVoter.OnVoteSuccessful = (Action<ulong, bool>)Delegate.Remove(modVoter.OnVoteSuccessful, new Action<ulong, bool>(this.OnVoteSteamMod));

            SteamModFetcher modFetcher = SteamManager.Instance.ModManager.ModFetcher;
            modFetcher.OnFetchSteamModAuthor = (Action<ulong>)Delegate.Remove(modFetcher.OnFetchSteamModAuthor, new Action<ulong>(this.OnFetchAuthorName));
        }
    }

    private void OnFetchAuthorName(ulong inSteamID)
    {
        if (this._mod != null && this._mod.ModDetails.m_ulSteamIDOwner == inSteamID)
        {
            if(_editor!=null)
            {
                string editor = Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.MODEDITOR");
                this._editor.text = editor + " : " + this._mod.AuthorName;
            }
        }
    }

    void ShowVote()
    {
        _rating.text = this._mod.TotalVotes.ToString() + Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.RATING");
        _star.Show(1F, (float)this._mod.Stars / 5F, 5);

        if (_btnReviewUp != null)
        {
            SteamModVoter modVoter = SteamManager.Instance.ModManager.ModVoter;
            modVoter.GetModVote(this._mod);
            this._btnReviewUp.interactable = false;
            this._btnReviewDown.interactable = false;
            this._btnReviewUp.group.allowSwitchOff = true;
            this._btnReviewUp.isOn = false;
            this._btnReviewDown.isOn = false;
            this._btnReviewDown.group.allowSwitchOff = false;
        }
    }

    private void Vote(bool inThumbsUp, bool inVoting)
    {
        if (inVoting && this._mod != null)
        {
            SteamModVoter modVoter = SteamManager.Instance.ModManager.ModVoter;
            modVoter.VoteMod(this._mod, inThumbsUp);
        }
    }

    void OnVoteSteamMod(ulong inSteamID, bool inThumbsUp)
    {
        if (this._mod.ModDetails.m_nPublishedFileId.m_PublishedFileId == inSteamID)
        {
            this._btnReviewUp.onValueChanged.RemoveAllListeners();
            this._btnReviewDown.onValueChanged.RemoveAllListeners();
            this._btnReviewUp.isOn = inThumbsUp;
            this._btnReviewDown.isOn = !inThumbsUp;

            this._btnReviewUp.onValueChanged.AddListener(delegate (bool value)
            {
                this.Vote(true, value);
            });
            this._btnReviewDown.onValueChanged.AddListener(delegate (bool value)
            {
                this.Vote(false, value);
            });
        }

        this._btnReviewUp.interactable = true;
        this._btnReviewDown.interactable = true;
    }

    void OnGetSteamModVote(ulong inSteamID, bool inThumbsDown, bool inThumbsUp, bool inNotVoted)
    {
        if (this._mod.ModDetails.m_nPublishedFileId.m_PublishedFileId == inSteamID)
        {
            this._btnReviewUp.onValueChanged.RemoveAllListeners();
            this._btnReviewDown.onValueChanged.RemoveAllListeners();
            this._btnReviewUp.isOn = inThumbsUp;
            this._btnReviewDown.isOn = inThumbsDown;

            this._btnReviewUp.onValueChanged.AddListener(delegate (bool value)
            {
                this.Vote(true, value);
            });
            this._btnReviewDown.onValueChanged.AddListener(delegate (bool value)
            {
                this.Vote(false, value);
            });
        }

        this._btnReviewUp.interactable = true;
        this._btnReviewDown.interactable = true;
    }

    void OnClickReviewUp()
    {

    }

    void OnClickReviewDown()
    {

    }

    void OnClickSubscribe()
    {
        SteamManager.Instance.ModManager.ModSubscriber.SubscribeItem(this._mod);
    }

    void OnClickUnSubscribe()
    {
        if (this._owner != null)
            this._owner.ActivateMod(false, this._mod);
        SteamManager.Instance.ModManager.ModSubscriber.UnsubscribeItem(this._mod);
    }

    void Start()
    {
        RectTransform component = this._previewImage.GetComponent<RectTransform>();
        if (component != null)
        {
            this._maxSizePreview = this._previewImage.GetComponent<RectTransform>().sizeDelta;
        }
    }

    void Update()
    {
        if (this._mod == null)
        {
            _title.text = "-";
 
            Utility.SetActive(this._installed, false);
            Utility.SetActive(this._installingValue.transform.parent.gameObject, false);
            Utility.SetActive(this._noImageObject, true);
            Utility.SetActive(this._previewImage.gameObject, false);
        }
        else
        {
            if (this._mod.IsDownloading)
            {
                Utility.SetActive(this._installingValue.transform.parent.gameObject, true);
                float num = SteamManager.Instance.ModManager.ModFetcher.GetDownloadProgress(this._mod);
                string str = Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.INSTALLING") + ((int)(num*100)).ToString() + "%";
                this._installingValue.transform.localScale = new Vector3(num, 1, 1);
                this._installingText.text = str;
                Utility.SetActive(this._installed, false);
            }
            else
            {
                if (this._mod.IsSubscribed && this._mod.IsInstalled)
                {
                    Utility.SetActive(this._installingValue.transform.parent.gameObject, false);
                    Utility.SetActive(this._installed, true);
                }
                else
                {
                    Utility.SetActive(this._installingValue.transform.parent.gameObject, false);
                    Utility.SetActive(this._installed, false);
                    Utility.SetActive(this._toggleActive.transform.parent.gameObject, false);
                }
            }
        }
    }

    public void Show(ModSteam mod,int index,Action<int> onSelect, int selectedIndex,UIWorkshopMods owner)
    {
        Utility.SetActive(this.gameObject, true);

        this._modIndex = index;
        this.OnSelected = onSelect;
        this._mod = mod;
        this._owner = owner;
        _title.text = _mod.ModDetails.m_rgchTitle;


        if(this._selectBg!=null)
        {
            if (selectedIndex == this._modIndex)
            {
                Utility.SetActive(this._selectBg.gameObject, true);
            }
            else
            {
                Utility.SetActive(this._selectBg.gameObject, false);
            }
        }

        if (null != _tag)
        {
            string tags = "";
            foreach (var item in _mod.Tags)
            {
                tags += item + ", ";
            }
            _tag.text = tags.Substring(0, tags.LastIndexOf(','));
        }
  
        if(_descrption!=null)
            _descrption.text = _mod.ModDetails.m_rgchDescription;

        if (_editor != null)
        {
            string editor = string.Empty;
            _editor.text = editor;
            if (SteamManager.Instance.ModManager.ModFetcher.FetchAuthorName(this._mod, out editor))
            {

                string editorStr = Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.MODEDITOR");
                this._editor.text = editorStr + " : " + this._mod.AuthorName;
            }
        }

        if(_fileSize!=null)
        {
            float num = 1000000f;
            this._fileSize.text = ((float)this._mod.ModDetails.m_nFileSize / num).ToString("0.00") + " Mb";
            this._fileSubmitDate.text = Utility.FormatDateTime(Utility.FromUnixTime(this._mod.ModDetails.m_rtimeCreated));
            this._fileUpdateDate.text = Utility.FormatDateTime(Utility.FromUnixTime(this._mod.ModDetails.m_rtimeUpdated));
        }

        if (this._mod._previewTexture == null)
        {
            if (string.IsNullOrEmpty(mod._previewImageURL))
            {

            }
            else
            {
                this._mod.OnFetchPreview = (Action)Delegate.Remove(this._mod.OnFetchPreview, new Action(this.SetupPreviewImage));
                this._mod.OnFetchPreview = (Action)Delegate.Combine(this._mod.OnFetchPreview, new Action(this.SetupPreviewImage));
                StartCoroutine(this._mod.DownloadPreviewTexture());
            }
        }

        SetupPreviewImage();
        ShowVote();
        UpdateButtonsState();
    }

    public void UpdateButtonsState()
    {
        Utility.SetActive(this._btnSubscribe.gameObject, !this._mod.IsSubscribed);
        Utility.SetActive(this._btnUnsubscribe.gameObject, this._mod.IsSubscribed);
        Utility.SetActive(this._toggleActive.transform.parent.gameObject, this._mod.IsSubscribed && this._mod.IsInstalled);
     
        this._toggleActive.onValueChanged.RemoveAllListeners();
        ModManager modManager = SteamManager.Instance.ModManager;
        ModSteam subscribedMod = modManager.GetSubscribedMod(this._mod.ModDetails.m_nPublishedFileId.m_PublishedFileId);

        bool flag = SteamManager.IsSteamOnline();

        if (this._mod.IsSubscribed && this._mod == null && !flag)
        {
            this._toggleActive.isOn = false;
            this._toggleActive.interactable = false;
        }
        else
        {
            if (subscribedMod != null)
            {
                this._toggleActive.interactable = true;
                this._toggleActive.isOn = subscribedMod.IsActive;
            }
            else
            {
                this._toggleActive.interactable = true;
                this._toggleActive.isOn = this._mod.IsActive;
            }
        }

        if (this._toggleActive.isOn)
            this._toggleActive.transform.GetChild(1).GetComponent<Text>().ShowText("STRINGS.UI.MOD.MODSUBMIT.TESTON");
        else this._toggleActive.transform.GetChild(1).GetComponent<Text>().ShowText("STRINGS.UI.MOD.MODSUBMIT.TESTOFF");

        this._toggleActive.onValueChanged.AddListener(new UnityAction<bool>(this.OnActivateToggle));
    }

    void OnActivateToggle(bool inActivate)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1,false, 0f);
        this._mod.IsActive = inActivate;

        if(this._owner!=null)
            this._owner.ActivateMod(inActivate, this._mod);

        if (this._toggleActive.isOn)
            this._toggleActive.transform.GetChild(1).GetComponent<Text>().ShowText("STRINGS.UI.MOD.MODSUBMIT.TESTON");
        else this._toggleActive.transform.GetChild(1).GetComponent<Text>().ShowText("STRINGS.UI.MOD.MODSUBMIT.TESTOFF");
    }

    private void SetupPreviewImage()
    {
        if (this._mod != null && this._mod._previewTexture != null)
        {
            Utility.SetActive(this._noImageObject, false);
            Utility.SetActive(this._previewImage.gameObject, true);
            this._previewImage.texture = this._mod._previewTexture;
            RectTransform component = this._previewImage.GetComponent<RectTransform>();
            Vector2 imageSize = new Vector2((float)this._mod._previewTexture.width, (float)this._mod._previewTexture.height);
            component.sizeDelta = GetResizedImageSize(imageSize, this._maxSizePreview);
        }
        else
        {
            Utility.SetActive(this._noImageObject, true);
            Utility.SetActive(this._previewImage.gameObject, false);
        }
    }

    public static Vector2 GetResizedImageSize(Vector2 imageSize, Vector2 maxSize)
    {
        float a = maxSize.x / imageSize.x;
        float b = maxSize.y / imageSize.y;
        float num = Mathf.Min(a, b);
        float x = imageSize.x * num;
        float y = imageSize.y * num;
        return new Vector2(x, y);
    }
}
