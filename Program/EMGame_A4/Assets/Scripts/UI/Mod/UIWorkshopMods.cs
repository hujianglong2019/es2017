using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;


public class UIWorkshopMods : UIBase
{
    public enum FilterType
    {
        SubscribedItems,
        PublishedItems,
        AllItems
    }

    public Button[] _tabSelectMods;

    public Color _tabNormalColor;
    public Color _tabSelectColor;

    public Color _tabNormalFontColor;
    public Color _tabSelectFontColor;


    public Dropdown _dropdownTagsFilter;
    public Dropdown _dropdownRatingsFilter;   
    public UIScrollView2 _modScrollView;
    public Button _btnLeftPage;
    public Text _page;
    public Button _btnRightPage;
    public Button _btnClose;
    public Button _btnMangerMod;
    public UIWorkshopModsItemDetail _itemDetailsPanel;

    private UIWorkshopMods.FilterType _currentFilter = UIWorkshopMods.FilterType.AllItems;
    private List<string> _filterTags = new List<string>();
    private List<string> _filterTagsLocalisation = new List<string>();
    private List<ModSteam> _mods = new List<ModSteam>();

    private uint _currentPaging = 1;

    protected override void Awake()
    {
        base.Awake();
        this._modScrollView.Init(new UIScrollView2.ItemUpdateDeleget(OnModsGroupItemUpdate));
        this._tabSelectMods[0].onClick.AddListener(this.OnClickAllItems);
        this._tabSelectMods[1].onClick.AddListener(this.OnClickSubscribedItems);
        this._tabSelectMods[2].onClick.AddListener(this.OnClickPublishedItems);
        this._btnLeftPage.onClick.AddListener(new UnityAction(this.OnClickLeftPaging));
        this._btnRightPage.onClick.AddListener(new UnityAction(this.OnClickRightPaging));

        this._dropdownRatingsFilter.onValueChanged.AddListener(new UnityAction<int>(this.OnReviewRatingDropdown));
        this._dropdownTagsFilter.onValueChanged.AddListener(new UnityAction<int>(this.OnTagFilterDropdown));
        this._btnClose.onClick.AddListener(new UnityAction(this.BtnClose));
        this._btnMangerMod.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, new UnityAction(this.OnClickManagerMod));
    }

    private void Start()
    {
       
    }

    bool OnModsGroupItemUpdate(bool init,int index,GameObject item)
    {
        if (init)
            return false;

        if (index * 2 >= _mods.Count)
            return false;

        List<ModSteam> mods = new List<ModSteam>();
        mods.Add(_mods[index * 2]);

        if (index * 2 +1 <_mods.Count)
            mods.Add(_mods[index * 2 + 1]);

        Utility.SetActive(item.gameObject, true);
        item.GetComponent<UIWorkshopModsItemGroup>().Show(mods, index * 2 , new Action<int>(OnSelectItem), _selectedIndex,this);
        return true;
    }

    private int _selectedIndex = 0;

    void OnSelectItem(int index)
    {
        _selectedIndex = index;
        this._modScrollView.Refresh();
        _itemDetailsPanel.Show(_mods[index], index);
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.WorkshopMods, UIManager.CanvasType.top);

        if(SteamManager.Initialized)
        {
            ModManager modManager = SteamManager.Instance.ModManager;
            if (!modManager.ModPublisher.IsStaging)
            {
                ModSteam.UnloadDownloadedTextures();
                SteamManager.Instance.ModManager.SaveActiveModsFile();
                GameManager.Instance.MODInit();
            }
        }
    }

    void OnClickManagerMod()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.WorkshopModsSubmit, UIManager.CanvasType.top);
    }

    void OnEnable()
    {
        if (SteamManager.Initialized)
        {
            SteamModFetcher modFetcher = SteamManager.Instance.ModManager.ModFetcher;

            modFetcher.OnFetchSubscribedSuccess = (Action<List<ModSteam>, uint>)Delegate.Combine(modFetcher.OnFetchSubscribedSuccess, new Action<List<ModSteam>, uint>(this.OnFetchSuccess));
            modFetcher.OnFetchAllWorkshopItemsSuccess = (Action<List<ModSteam>, uint>)Delegate.Combine(modFetcher.OnFetchAllWorkshopItemsSuccess, new Action<List<ModSteam>, uint>(this.OnFetchSuccess));
            modFetcher.OnFetchPublishedSuccess = (Action<List<ModSteam>, uint>)Delegate.Combine(modFetcher.OnFetchPublishedSuccess, new Action<List<ModSteam>, uint>(this.OnFetchSuccess));
            modFetcher.OnFetchSubscribedFailure = (Action<string>)Delegate.Combine(modFetcher.OnFetchSubscribedFailure, new Action<string>(this.OnFetchFail));
            modFetcher.OnFetchAllWorkshopItemsFailure = (Action<string>)Delegate.Combine(modFetcher.OnFetchAllWorkshopItemsFailure, new Action<string>(this.OnFetchFail));
            modFetcher.OnFetchPublishedFailure = (Action<string>)Delegate.Combine(modFetcher.OnFetchPublishedFailure, new Action<string>(this.OnFetchFail));

            SteamModSubscriber modSubscriber = SteamManager.Instance.ModManager.ModSubscriber;
            modSubscriber.OnSubscribeItemAction = (Action)Delegate.Combine(modSubscriber.OnSubscribeItemAction, new Action(this.RefreshItemGridEntriesStatus));
            modSubscriber.OnUnsubscribeItemAction = (Action)Delegate.Combine(modSubscriber.OnUnsubscribeItemAction, new Action(this.RefreshItemGridEntriesStatus));
            modSubscriber.OnInstalledItemAction = (Action)Delegate.Combine(modSubscriber.OnInstalledItemAction, new Action(this.RefreshItemGridEntriesStatus));

        }
    }

    void OnDisable()
    {
        if (SteamManager.Initialized)
        {
            SteamModFetcher modFetcher = SteamManager.Instance.ModManager.ModFetcher;
            modFetcher.OnFetchSubscribedSuccess = (Action<List<ModSteam>, uint>)Delegate.Remove(modFetcher.OnFetchSubscribedSuccess, new Action<List<ModSteam>, uint>(this.OnFetchSuccess));
            modFetcher.OnFetchAllWorkshopItemsSuccess = (Action<List<ModSteam>, uint>)Delegate.Remove(modFetcher.OnFetchAllWorkshopItemsSuccess, new Action<List<ModSteam>, uint>(this.OnFetchSuccess));
            modFetcher.OnFetchPublishedSuccess = (Action<List<ModSteam>, uint>)Delegate.Remove(modFetcher.OnFetchPublishedSuccess, new Action<List<ModSteam>, uint>(this.OnFetchSuccess));
            modFetcher.OnFetchSubscribedFailure = (Action<string>)Delegate.Remove(modFetcher.OnFetchSubscribedFailure, new Action<string>(this.OnFetchFail));
            modFetcher.OnFetchAllWorkshopItemsFailure = (Action<string>)Delegate.Remove(modFetcher.OnFetchAllWorkshopItemsFailure, new Action<string>(this.OnFetchFail));
            modFetcher.OnFetchPublishedFailure = (Action<string>)Delegate.Remove(modFetcher.OnFetchPublishedFailure, new Action<string>(this.OnFetchFail));

            SteamModSubscriber modSubscriber = SteamManager.Instance.ModManager.ModSubscriber;
            modSubscriber.OnSubscribeItemAction = (Action)Delegate.Remove(modSubscriber.OnSubscribeItemAction, new Action(this.RefreshItemGridEntriesStatus));
            modSubscriber.OnUnsubscribeItemAction = (Action)Delegate.Remove(modSubscriber.OnUnsubscribeItemAction, new Action(this.RefreshItemGridEntriesStatus));
            modSubscriber.OnInstalledItemAction = (Action)Delegate.Remove(modSubscriber.OnInstalledItemAction, new Action(this.RefreshItemGridEntriesStatus));
        }
    }

    private void OnFetchSuccess(List<ModSteam> inSteamModList, uint inTotalMatchingResult)
    {
        Debug.Log("OnFetchSuccess");

        switch (this._currentFilter)
        {
            case UIWorkshopMods.FilterType.SubscribedItems:
                _mods = SteamManager.Instance.ModManager.SubscribedWorkshopItems;
                break;
            case UIWorkshopMods.FilterType.PublishedItems:
                _mods = SteamManager.Instance.ModManager.UserPublishedMods;
                break;
            case UIWorkshopMods.FilterType.AllItems:
                _mods = SteamManager.Instance.ModManager.AllWorkshopItems;
                break;
        }

        OnReviewRatingDropdown(0);
        MakeButtonsInteactible(true);
    }

    private void OnFetchFail(string inErrorType)
    {
        Debug.Log("OnFetchFail");
        MakeButtonsInteactible(true);
    }

    public void RefreshItemGridEntriesStatus()
    {
        this._modScrollView.Refresh();
    }

    private void MakeButtonsInteactible(bool inActivate)
    {
        this._btnLeftPage.interactable = (inActivate && this._currentPaging > 1u);
        uint num = this._currentPaging * 50u;
        uint totalResultsReturned = this.GetTotalResultsReturned();
        this._btnRightPage.interactable = (inActivate && num < totalResultsReturned);

        bool flag = _tabSelectMods[0] != null && _tabSelectMods[1] != null && _tabSelectMods[2] != null;
        if (flag)
        {
            this._tabSelectMods[0].interactable = inActivate;
            this._tabSelectMods[1].interactable = inActivate;
            this._tabSelectMods[2].interactable = inActivate;
        }
        this._dropdownTagsFilter.interactable = inActivate;
        this._dropdownRatingsFilter.interactable = inActivate;
    }

    private void OnActivateStagingMod(bool inActivate)
    {
        //ModManager modManager = SteamManager.Instance.ModManager;
        //modManager.ModPublisher.StagingMod.IsStaging = inActivate;

        //AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0f);
        //if (inActivate)
        //    this._togTestMod.transform.GetChild(1).GetComponent<Text>().ShowText("word.on");
        //else this._togTestMod.transform.GetChild(1).GetComponent<Text>().ShowText("word.off");

    }

    private void InitTagFilterList()
    {
        this._dropdownTagsFilter.options.Clear();
        this._filterTags.Clear();
        this._filterTagsLocalisation.Clear();
   
        this.AddFilterTags(ref this._filterTags, ModDataFileInfo.Tags);
        this.AddFilterTags(ref this._filterTags, ModLanguageFileInfo.Tags);
        this.AddFilterTags(ref this._filterTags, ModCareerFileInfo.Tags);
        this.AddFilterTags(ref this._filterTagsLocalisation, ModDataFileInfo.TagsLocalisation);
        this.AddFilterTags(ref this._filterTagsLocalisation, ModLanguageFileInfo.TagsLocalisation);
        this.AddFilterTags(ref this._filterTagsLocalisation, ModCareerFileInfo.TagsLocalisation);

        this._dropdownTagsFilter.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.ALL")));
        for (int i = 0; i < this._filterTags.Count; i++)
        {
            this._dropdownTagsFilter.options.Add(new Dropdown.OptionData(Language.Instance.GetText(this._filterTagsLocalisation[i])));
        }
        this._dropdownTagsFilter.value = 0;
        this._dropdownTagsFilter.RefreshShownValue();
    }

    private void AddFilterTags(ref List<string> inList, string[] tags)
    {
        for (int i = 0; i < tags.Length; i++)
        {
            if (!inList.Contains(tags[i]))
            {
                inList.Add(tags[i]);
            }
        }
    }

    private void InitReviewRatingDropdown()
    {
        this._dropdownRatingsFilter.options.Clear();
        int num = 5;
        this._dropdownRatingsFilter.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.ALL")));
        for (int i = 0; i < num; i++)
        {
            string ratingText = (i+1).ToString() + Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.RATINGSTAR");
            this._dropdownRatingsFilter.options.Add(new Dropdown.OptionData(ratingText));
        }
        this._dropdownRatingsFilter.value = 0;
        this._dropdownRatingsFilter.RefreshShownValue();
    }

    void ResetTabColorAndSelect(int index)
    {
        for(int i=0;i< _tabSelectMods.Length;i++)
        {
            _tabSelectMods[i].GetComponent<Image>().color = _tabNormalColor;
            _tabSelectMods[i].transform.GetChild(0).GetComponent<Text>().color = _tabNormalFontColor;
        }

        _tabSelectMods[index].GetComponent<Image>().color = _tabSelectColor;
        _tabSelectMods[index].transform.GetChild(0).GetComponent<Text>().color = _tabSelectFontColor;
    }

    void OnClickAllItems()
    {
        this._currentFilter = FilterType.AllItems;
        this._currentPaging = 1;
        this._page.text = this._currentPaging.ToString();
        this._dropdownRatingsFilter.onValueChanged.RemoveAllListeners();
        this._dropdownTagsFilter.onValueChanged.RemoveAllListeners();
        this._dropdownRatingsFilter.value = 0;
        this._dropdownTagsFilter.value = 0;

        QuerySteamWorkshop();
        ResetTabColorAndSelect(0);

        this._dropdownRatingsFilter.onValueChanged.AddListener(new UnityAction<int>(this.OnReviewRatingDropdown));
        this._dropdownTagsFilter.onValueChanged.AddListener(new UnityAction<int>(this.OnTagFilterDropdown));
    }

    void OnClickSubscribedItems()
    {
        this._currentFilter = FilterType.SubscribedItems;
        this._currentPaging = 1;
        this._page.text = this._currentPaging.ToString();
        this._dropdownRatingsFilter.onValueChanged.RemoveAllListeners();
        this._dropdownTagsFilter.onValueChanged.RemoveAllListeners();
        this._dropdownRatingsFilter.value = 0;
        this._dropdownTagsFilter.value = 0;

        QuerySteamWorkshop();
        ResetTabColorAndSelect(1);

        this._dropdownRatingsFilter.onValueChanged.AddListener(new UnityAction<int>(this.OnReviewRatingDropdown));
        this._dropdownTagsFilter.onValueChanged.AddListener(new UnityAction<int>(this.OnTagFilterDropdown));
    }

    void OnClickPublishedItems()
    {
        this._currentFilter = FilterType.PublishedItems;
        this._currentPaging = 1;
        this._page.text = this._currentPaging.ToString();
        this._dropdownRatingsFilter.onValueChanged.RemoveAllListeners();
        this._dropdownTagsFilter.onValueChanged.RemoveAllListeners();
        this._dropdownRatingsFilter.value = 0;
        this._dropdownTagsFilter.value = 0;

        QuerySteamWorkshop();
        ResetTabColorAndSelect(2);

        this._dropdownRatingsFilter.onValueChanged.AddListener(new UnityAction<int>(this.OnReviewRatingDropdown));
        this._dropdownTagsFilter.onValueChanged.AddListener(new UnityAction<int>(this.OnTagFilterDropdown));
    }

    void OnClickLeftPaging()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1,false,0);
        if (this._currentPaging > 0u)
        {
            this._currentPaging -= 1u;
            this.QuerySteamWorkshop();
        }

        this._page.text = this._currentPaging.ToString();
        this._btnLeftPage.interactable = (this._currentPaging > 0u);
        this._btnRightPage.interactable = true;
    }

    void OnClickRightPaging()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        uint totalResultsReturned = this.GetTotalResultsReturned();
        uint num = this._currentPaging * 50u;
        if (num < totalResultsReturned)
        {
            this._currentPaging += 1u;
            this.QuerySteamWorkshop();
        }

        this._page.text = this._currentPaging.ToString();
        this._btnLeftPage.interactable = true;
        this._btnRightPage.interactable = (num < totalResultsReturned);
    }

    private uint GetTotalResultsReturned()
    {
        switch (this._currentFilter)
        {
            case UIWorkshopMods.FilterType.SubscribedItems:
               return SteamManager.Instance.ModManager.ModFetcher.SubscribedItemsCount;
            case UIWorkshopMods.FilterType.PublishedItems:
                return SteamManager.Instance.ModManager.ModFetcher.PublishedItemsCount;
            case UIWorkshopMods.FilterType.AllItems:
                return SteamManager.Instance.ModManager.ModFetcher.AllWorkshopItemsCount;
            default:
                return 0u;
        }
    }

    void OnReviewRatingDropdown(int value)
    {
        int rating = this._dropdownRatingsFilter.value;
        if (rating >= 0)
        {
            //_mods = _mods.FindAll(n => n.Stars >= rating);
            switch (this._currentFilter)
            {
                case UIWorkshopMods.FilterType.SubscribedItems:
                    _mods = SteamManager.Instance.ModManager.SubscribedWorkshopItems.FindAll(n => n.Stars >= rating);
                    break;
                case UIWorkshopMods.FilterType.PublishedItems:
                    _mods = SteamManager.Instance.ModManager.UserPublishedMods.FindAll(n => n.Stars >= rating);
                    break;
                case UIWorkshopMods.FilterType.AllItems:
                    _mods = SteamManager.Instance.ModManager.AllWorkshopItems.FindAll(n => n.Stars >= rating);
                    break;
            }
        }
        this._modScrollView.Reload(_mods.Count / 2 + _mods.Count % 2);

        if(_mods.Count>0)
        {
            _itemDetailsPanel.Show(_mods[0], 0);
        }
    }

    void OnTagFilterDropdown(int value)
    {
        this.QuerySteamWorkshop();
    }

    public void ActivateMod(bool inActivate, ModSteam inSteamMod)
    {
        ModManager modManager = SteamManager.Instance.ModManager;
        ModSteam subscribedMod = modManager.GetSubscribedMod(inSteamMod.ModDetails.m_nPublishedFileId.m_PublishedFileId);
        if (subscribedMod != null)
        {
            subscribedMod.IsActive = inActivate;
        }
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if(SteamManager.Initialized)
        {
            InitTagFilterList();
            InitReviewRatingDropdown();

            this._currentPaging = 1;
            this._page.text = this._currentPaging.ToString();
            QuerySteamWorkshop();
        }
        else
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.MOD.WORKSHOP.STEAMCONNECTERROR", UIDialogBtnStat.ok, new UIDialog.UIDialogCallBack(CloseCallBack));
        }

    }

    void CloseCallBack(UIDialogBtnStat stat)
    {
        BtnClose();
    }
 
    private void QuerySteamWorkshop()
    {
        List<string> tagsFromDropdownMenu = this.GetTagsFromDropdownMenu();
        string[] excludeTags = null;
        MakeButtonsInteactible(false);

        switch (this._currentFilter)
        {
            case UIWorkshopMods.FilterType.SubscribedItems:
                SteamManager.Instance.ModManager.ModFetcher.QueryUserSubscribedMods(tagsFromDropdownMenu.ToArray(), excludeTags, this._currentPaging);
                break;
            case UIWorkshopMods.FilterType.PublishedItems:
                SteamManager.Instance.ModManager.ModFetcher.GetUserPublishedMods(tagsFromDropdownMenu.ToArray(), excludeTags, this._currentPaging);
                break;
            case UIWorkshopMods.FilterType.AllItems:
                SteamManager.Instance.ModManager.ModFetcher.GetAllWorkshopItems(tagsFromDropdownMenu.ToArray(), excludeTags, this._currentPaging);
                break;
        }
    }

    private List<string> GetTagsFromDropdownMenu()
    {
        List<string> list = new List<string>();
        int num = this._dropdownTagsFilter.value - 1;
        if (num >= 0)
        {
            list.Add(this._filterTags[num]);
        }
        return list;
    }

}
