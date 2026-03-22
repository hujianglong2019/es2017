using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
 
public class ModManager
{
    private SteamModPublisher _modPublisher;
    private SteamModFetcher _modFetcher;
    private SteamModSubscriber _modSubscriber;
    private SteamModVoter _modVoter;
    private SteamModLoader _modLoader;

    private string _activeModsSaveFileName = "ActiveMods.txt";
    private List<ModSteam> _allUserSubscribedMods = new List<ModSteam>();
    private List<ModSteam> _userPublishedMods = new List<ModSteam>();
    private List<ModSteam> _allWorkshopItems = new List<ModSteam>();
    private List<ModSteam> _subscribedWorkshopItems = new List<ModSteam>();
 

    public List<ModSteam> AllUserSubscribedMods
    {
        get
        {
            return this._allUserSubscribedMods;
        }
    }

    public List<ModSteam> SubscribedWorkshopItems
    {
        get
        {
            return this._subscribedWorkshopItems;
        }
    }

    public List<ModSteam> UserPublishedMods
    {
        get
        {
            return this._userPublishedMods;
        }
    }

    public List<ModSteam> AllWorkshopItems
    {
        get
        {
            return this._allWorkshopItems;
        }
    }



    public SteamModPublisher ModPublisher
    {
        get
        {
            return this._modPublisher;
        }
    }

    public SteamModFetcher ModFetcher
    {
        get
        {
            return this._modFetcher;
        }
    }

    public SteamModSubscriber ModSubscriber
    {
        get
        {
            return this._modSubscriber;
        }
    }

    public SteamModVoter ModVoter
    {
        get
        {
            return _modVoter;
        }
    }

    public SteamModLoader ModLoader
    {
        get
        {
            return this._modLoader;
        }
    }

    public void Start()
    {
        this._modPublisher = new SteamModPublisher();
        this._modPublisher.Init();
        this._modFetcher = new SteamModFetcher();
        this._modFetcher.Init();
        this._modSubscriber = new SteamModSubscriber();
        this._modVoter = new SteamModVoter();
        this._modLoader = new SteamModLoader();

        LoadSubscribedMods();
    }

    public void LoadSubscribedMods()
    {
        if (SteamManager.Initialized)
        {
            SteamModFetcher modFetcher = this.ModFetcher;
            modFetcher.OnFetchSubscribedSuccess = (Action<List<ModSteam>, uint>)Delegate.Combine(modFetcher.OnFetchSubscribedSuccess, new Action<List<ModSteam>, uint>(this.LoadActiveModsSavedFile));
            this.ModFetcher.GetAllUserSubscribedMods(1u);
        }
    }

    /// <summary>
    /// º§ªÓMOD
    /// </summary>
    public void SaveActiveModsFile()
    {
        if (!SteamManager.Initialized)
        {
            Debug.Log("ModManager::SaveActiveMods - trying to save active mods when Steam is not Initialized!", null);
            return;
        }

        StringBuilder stringBuilder = new StringBuilder();
        List<ModSteam> list = this.AllUserSubscribedMods;
        for (int i = 0; i < list.Count; i++)
        {
            ulong publishedFileId = list[i].ModDetails.m_nPublishedFileId.m_PublishedFileId;
            int num = (!list[i].IsActive) ? 0 : 1;
            stringBuilder.AppendLine(publishedFileId + "," + num);
        }
        string path = Path.Combine(Application.persistentDataPath, this._activeModsSaveFileName);
        File.WriteAllText(path, stringBuilder.ToString());
    }
  
    private void LoadActiveModsSavedFile(List<ModSteam> inSteamModList, uint inTotalMatchingResults)
    {
        if (!SteamManager.Initialized)
        {
            Debug.Log("ModManager::LoadActiveModsSavedFile - trying to save active mods when Steam is not Initialized!", null);
            return;
        }
        SteamModFetcher modFetcher = this.ModFetcher;
        modFetcher.OnFetchSubscribedSuccess = (Action<List<ModSteam>, uint>)Delegate.Remove(modFetcher.OnFetchSubscribedSuccess, new Action<List<ModSteam>, uint>(this.LoadActiveModsSavedFile));
        string path = Path.Combine(Application.persistentDataPath, this._activeModsSaveFileName);
        if (File.Exists(path))
        {
            string inActiveModsText = File.ReadAllText(path);
            this.ParseActiveModsData(inActiveModsText);
        }
    }

    private void ParseActiveModsData(string inActiveModsText)
    {
        if (!SteamManager.Initialized)
        {
            Debug.Log("ModManager::LoadActiveModsSavedFile - trying to save active mods when Steam is not Initialized!", null);
            return;
        }
        using (StringReader stringReader = new StringReader(inActiveModsText))
        {
            string text;
            while ((text = stringReader.ReadLine()) != null)
            {
                string[] array = text.Split(new char[]
                {
                        ','
                });
                ulong inPublishedID = 0uL;
                if (ulong.TryParse(array[0], out inPublishedID))
                {
                    int num = 0;
                    if (int.TryParse(array[1], out num))
                    {
                        bool active = num == 1;
                        ModSteam subscribedMod = this.GetSubscribedMod(inPublishedID);
                        if (subscribedMod != null)
                        {
                            subscribedMod.IsActive = active;
                        }
                    }
                }
            }
        }
    }

    public void OpenItemWebpageOnOverlay(PublishedFileId_t inPublishedFileId)
    {
        if (!SteamManager.Initialized)
        {
            Debug.Log("ModManager::OpenItemWebpageOnOverlay - trying to open webpage item when Steam is not Initialized!", null);
            return;
        }
        SteamFriends.ActivateGameOverlayToWebPage("steam://url/CommunityFilePage/" + inPublishedFileId);
    }

    public void OpenItemWebpageOnOverlay(ModSteam inSteamMod)
    {
        this.OpenItemWebpageOnOverlay(inSteamMod.ModDetails.m_nPublishedFileId);
    }

    public void OpenWebpageLinkOnOverlay(string inLink)
    {
        if (!SteamManager.Initialized)
        {
            Debug.Log("ModManager::OpenWebpageOnOverlay - trying to open webpage item when Steam is not Initialized!", null);
            return;
        }
        SteamFriends.ActivateGameOverlayToWebPage(inLink);
    }

    public void OpenWorkshopOnOverlay()
    {
        if (!SteamManager.Initialized)
        {
            Debug.Log("ModManager::OpenWorkshopOnOverlay - trying to open webpage item when Steam is not Initialized!", null);
            return;
        }
        SteamFriends.ActivateGameOverlayToWebPage("http://steamcommunity.com/app/" + SteamManager.Instance.AppId.ToString() + "/workshop/");
    }


    public bool IsModAlreadyInList(List<ModSteam> inListToCheck, ulong inPublishedID)
    {
        for (int i = 0; i < inListToCheck.Count; i++)
        {
            if (inListToCheck[i].ModDetails.m_nPublishedFileId.m_PublishedFileId == inPublishedID)
            {
                return true;
            }
        }
        return false;
    }

    public bool IsModAlreadyInList(List<ModSteam> inListToCheck, PublishedFileId_t inPublishedID)
    {
        return this.IsModAlreadyInList(inListToCheck, inPublishedID.m_PublishedFileId);
    }

    public bool IsModAlreadyInList(List<ModSteam> inListToCheck, ModSteam inSteamMod)
    {
        return this.IsModAlreadyInList(inListToCheck, (ulong)inSteamMod.ModDetails.m_nPublishedFileId);
    }


    public ModSteam GetSubscribedMod(ulong inPublishedID)
    {
        return this.GetMod(this.AllUserSubscribedMods, inPublishedID);
    }
    public ModSteam GetPublishedMod(ulong inPublishedID)
    {
        return this.GetMod(this.UserPublishedMods, inPublishedID);
    }
    public ModSteam GetWorkshopMod(ulong inPublishedID)
    {
        return this.GetMod(this.AllWorkshopItems, inPublishedID);
    }
    private ModSteam GetMod(List<ModSteam> inModList, ulong inPublishedID)
    {
        ModSteam result = null;
        for (int i = 0; i < inModList.Count; i++)
        {
            if (inModList[i].ModDetails.m_nPublishedFileId.m_PublishedFileId == inPublishedID)
            {
                result = inModList[i];
                break;
            }
        }
        return result;
    }
}

