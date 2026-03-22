using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using rail;

public class WeGameModManager
{
    public  static  IRailUserSpaceHelper _userSpaceHelper;
    public  static RailCallBackHelper _callBackHelper;

    private WeGameModPublisher _modPublisher;
    private WeGameModFetcher _modFetcher;
    private WeGameModSubscriber _modSubscriber;
    private WeGameModVoter _modVoter;
    private WeGameModLoader _modLoader;

    public WeGameModLoader ModLoader
    {
        get
        {
            return _modLoader;
        }
    }

    public WeGameModPublisher ModPublisher
    {
        get
        {
            return this._modPublisher;
        }
    }

    public WeGameModFetcher ModFetcher
    {
        get
        {
            return this._modFetcher;
        }
    }

    public WeGameModSubscriber ModSubscriber
    {
        get
        {
            return this._modSubscriber;
        }
    }

    public WeGameModVoter ModVoter
    {
        get
        {
            return this._modVoter;
        }
    }

    public List<ModWeGame> _allSubscribed = new List<ModWeGame>();
    public List<ModWeGame> _allPublished = new List<ModWeGame>();
    public List<ModWeGame> _allMostPopular = new List<ModWeGame>();

    public void Init()
    {
        _userSpaceHelper = rail_api.RailFactory().RailUserSpaceHelper();
        _callBackHelper = RailCallBackHelper.Instance;

        this._modPublisher = new WeGameModPublisher();
 
        this._modFetcher = new WeGameModFetcher();
 
        this._modSubscriber = new WeGameModSubscriber();
 
        this._modVoter = new WeGameModVoter();

        this._modLoader = new WeGameModLoader();

        _modFetcher.GetMySubscribed();
    }

 
    public List<ulong> GetActiveMods()
    {
        string actives = PlayerPrefs.GetString("WeGame_Mod_Active");
        string[] IDs = actives.Split(',');

        List<ulong> activedIDs = new List<ulong>();
        for(int i=0;i< IDs.Length;i++)
        {
            ulong id = 0;
            if(ulong.TryParse( IDs[i],out id))
            {
                activedIDs.Add(id);
            }
        }
        return activedIDs;
    }

    public void SetModActive(ulong ID,bool value)
    {
        string activesStr = PlayerPrefs.GetString("WeGame_Mod_Active");

        if (value == false)
        {
            if(activesStr.Contains(ID.ToString()))
            {
                activesStr = activesStr.Replace(ID.ToString() + ",","");
            }
        }
        else
        {
            if (!activesStr.Contains(ID.ToString()))
            {
                activesStr += ID.ToString() + ",";
            }
        }

        PlayerPrefs.SetString("WeGame_Mod_Active", activesStr);
    }

    public bool IsModActive(ulong ID)
    {
        string activesStr = PlayerPrefs.GetString("WeGame_Mod_Active");
        if (activesStr.Contains(ID.ToString()))
        {
            return true;
        }
        return false;
    }


    //public void OpenItemWebpageOnOverlay(PublishedFileId_t inPublishedFileId)
    //{
    //    if (!SteamManager.Initialized)
    //    {
    //        Debug.Log("ModManager::OpenItemWebpageOnOverlay - trying to open webpage item when Steam is not Initialized!", null);
    //        return;
    //    }
    //    SteamFriends.ActivateGameOverlayToWebPage("steam://url/CommunityFilePage/" + inPublishedFileId);
    //}

    //public void OpenItemWebpageOnOverlay(ModSteam inSteamMod)
    //{
    //    this.OpenItemWebpageOnOverlay(inSteamMod.ModDetails.m_nPublishedFileId);
    //}

    //public void OpenWebpageLinkOnOverlay(string inLink)
    //{
    //    if (!SteamManager.Initialized)
    //    {
    //        Debug.Log("ModManager::OpenWebpageOnOverlay - trying to open webpage item when Steam is not Initialized!", null);
    //        return;
    //    }
    //    SteamFriends.ActivateGameOverlayToWebPage(inLink);
    //}

    //public void OpenWorkshopOnOverlay()
    //{
    //    if (!SteamManager.Initialized)
    //    {
    //        Debug.Log("ModManager::OpenWorkshopOnOverlay - trying to open webpage item when Steam is not Initialized!", null);
    //        return;
    //    }
    //    SteamFriends.ActivateGameOverlayToWebPage("http://steamcommunity.com/app/" + SteamManager.Instance.AppId.ToString() + "/workshop/");
    //}


    //public bool IsModAlreadyInList(List<ModSteam> inListToCheck, ulong inPublishedID)
    //{
    //    for (int i = 0; i < inListToCheck.Count; i++)
    //    {
    //        if (inListToCheck[i].ModDetails.m_nPublishedFileId.m_PublishedFileId == inPublishedID)
    //        {
    //            return true;
    //        }
    //    }
    //    return false;
    //}

    //public bool IsModAlreadyInList(List<ModSteam> inListToCheck, PublishedFileId_t inPublishedID)
    //{
    //    return this.IsModAlreadyInList(inListToCheck, inPublishedID.m_PublishedFileId);
    //}

    //public bool IsModAlreadyInList(List<ModSteam> inListToCheck, ModSteam inSteamMod)
    //{
    //    return this.IsModAlreadyInList(inListToCheck, (ulong)inSteamMod.ModDetails.m_nPublishedFileId);
    //}


    public ModWeGame GetSubscribedMod(ulong inPublishedID)
    {
        return this.GetMod(this._allSubscribed, inPublishedID);
    }
    //public ModBase GetPublishedMod(ulong inPublishedID)
    //{
    //    return this.GetMod(this.UserPublishedMods, inPublishedID);
    //}
    //public ModBase GetWorkshopMod(ulong inPublishedID)
    //{
    //    return this.GetMod(this.AllWorkshopItems, inPublishedID);
    //}

    private ModWeGame GetMod(List<ModWeGame> inModList, ulong inPublishedID)
    {
        ModWeGame result = null;
        for (int i = 0; i < inModList.Count; i++)
        {
            if (inModList[i].ID_Wegame.id_== inPublishedID)
            {
                result = inModList[i];
                break;
            }
        }
        return result;
    }

    public void ShowErrorDialog(string type, string content)
    {
        if (_modPublisher.StagingMod.IsTestLocal)
        {
            string message = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), XL.Game.Language.Language.Instance.GetText("Test"));
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", message + " " + type + " Error: " + content, UIDialogBtnStat.ok, null);
        }
        else
        {
            string message = "";

            for (int i = 0; i < _allSubscribed.Count; i++)
            {
                if(_allSubscribed[i].IsActive && _allSubscribed[i].Tags.Contains(type))
                {
                    message = _allSubscribed[i].Name;
                    break;
                }
            }

            message = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), message);
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", message + " " + type + " Error: " + content, UIDialogBtnStat.ok, null);
        }
    }
}

