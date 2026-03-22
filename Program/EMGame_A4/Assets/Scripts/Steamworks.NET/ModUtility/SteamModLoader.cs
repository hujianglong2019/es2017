using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using XL.Game.Language;

 
public class SteamModLoader
{
    public List<ModBase> GetAchivedMods()
    {
        List<ModBase> mods = new List<ModBase>();

        if (!SteamManager.Initialized)
        {
            return mods;
        }

        ModManager modManager = SteamManager.Instance.ModManager;
        if (modManager.ModPublisher.IsStaging)
        {
            mods.Add(modManager.ModPublisher.StagingMod);
        }
        else
        {
            List<ModSteam> allUserSubscribedMods = modManager.AllUserSubscribedMods;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModSteam steamMod = allUserSubscribedMods[i];
                if (steamMod.IsActive)
                {
                    mods.Add(steamMod);
                }
            }
        }

        return mods;
    }

    public void ShowErrorDialog(string type, string content)
    {
        if (!SteamManager.Initialized)
        {
            return;
        }

        ModManager modManager = SteamManager.Instance.ModManager;
        if (!modManager.ModPublisher.IsStaging)
        {
            string message = "";
            List<ModSteam> allUserSubscribedMods = modManager.AllUserSubscribedMods;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModSteam steamMod = allUserSubscribedMods[i];
                if (steamMod.IsActive && steamMod.Tags.Contains(type))
                {
                    message = string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), steamMod.ModDetails.m_rgchTitle);
                    break;
                }
            }
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", message + " " + type + " Error: " + content, UIDialogBtnStat.ok, null);
        }
        else
        {
            string message = string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), "Test");
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", message + " " + type + " Error: " + content, UIDialogBtnStat.ok, null);
        }
    }


    public FileInfo GetMapLuaFile(ModMapFileInfo.MapType mapType)
    {
        if (!SteamManager.Initialized)
        {
            return null;
        }

        ModManager modManager = SteamManager.Instance.ModManager;
        if (modManager.ModPublisher.IsStaging)
        {
            return modManager.ModPublisher.StagingMod.GetMapLuaFile(mapType);
        }
        else
        {
            List<ModSteam> allUserSubscribedMods = modManager.AllUserSubscribedMods;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModSteam steamMod = allUserSubscribedMods[i];
                if (steamMod.IsActive && steamMod._modMapFiles.Count > 0)
                {
                    return steamMod.GetMapLuaFile(mapType);
                }
            }
        }
        return null;
    }

    public bool GetTexture(ModImageFileInfo.ImageType inImageType, string inImageName,string inAssetBundleName, out Texture inTexture)
    {
        inTexture = null;
        if (!SteamManager.Initialized)
        {
            return false;
        }

        ModManager modManager = SteamManager.Instance.ModManager;
        if (modManager.ModPublisher.IsStaging)
        {
            inTexture = modManager.ModPublisher.StagingMod.GetTextureImage(inImageType, inImageName, inAssetBundleName);
        }
        else
        {
            List<ModSteam> allUserSubscribedMods = modManager.AllUserSubscribedMods;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModSteam steamMod = allUserSubscribedMods[i];
                if (steamMod.IsActive && steamMod._modImageFiles.Count > 0)
                {
                    try
                    {
                        Texture textureImage = steamMod.GetTextureImage(inImageType, inImageName, inAssetBundleName);
                        if (textureImage != null)
                        {
                            inTexture = textureImage;
                        }
                    }
                    catch(Exception e)
                    {
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), steamMod.ModDetails.m_rgchTitle), UIDialogBtnStat.ok, null);
                    }
                }
            }
        }
        return inTexture != null;
    }

    public bool GetTeamAndMemberModData(NewGameData data = null)
    {

        ModManager modManager = SteamManager.Instance.ModManager;
        if (modManager.ModPublisher.IsStaging)
        {
            return modManager.ModPublisher.StagingMod.GetTeamAndMemberModData(data);
        }
        else
        {
            List<ModSteam> allUserSubscribedMods = modManager.AllUserSubscribedMods;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModSteam steamMod = allUserSubscribedMods[i];
                if (steamMod.IsActive && steamMod.Tags.Contains("Leagues&Teams&Players"))
                {
                    try
                    {
                        return steamMod.GetTeamAndMemberModData(data);
                    }
                    catch (Exception e)
                    {
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), steamMod.ModDetails.m_rgchTitle), UIDialogBtnStat.ok, null);
                    }
                }
            }
        }

        return false;
    }

    public bool GetCompetitionModData()
    {
        ModManager modManager = SteamManager.Instance.ModManager;
        if (modManager.ModPublisher.IsStaging)
        {
            return modManager.ModPublisher.StagingMod.GetCompetitionModData();
        }
        else
        {
            List<ModSteam> allUserSubscribedMods = modManager.AllUserSubscribedMods;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModSteam steamMod = allUserSubscribedMods[i];
                if (steamMod.IsActive && steamMod.Tags.Contains("Leagues&Teams&Players"))
                {
                    try
                    { 
                        return steamMod.GetCompetitionModData();
                    }
                    catch (Exception e)
                    {
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), steamMod.ModDetails.m_rgchTitle), UIDialogBtnStat.ok, null);
                    }
                }
            }
        }

        return false;
    }

    public bool GetChampionModData()
    {

        ModManager modManager = SteamManager.Instance.ModManager;
        if (modManager.ModPublisher.IsStaging)
        {
            return modManager.ModPublisher.StagingMod.GetChampionModData();
        }
        else
        {
            List<ModSteam> allUserSubscribedMods = modManager.AllUserSubscribedMods;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModSteam steamMod = allUserSubscribedMods[i];

                if (steamMod.IsActive && steamMod.Tags.Contains("Champions"))
                {
                    try
                    { 
                        return steamMod.GetChampionModData();
                    }
                    catch (Exception e)
                    {
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), steamMod.ModDetails.m_rgchTitle), UIDialogBtnStat.ok, null);
                    }
                }
            }
        }

        return false;
    }

    public bool GetCreateTeamModData(ref List<ClubData> clubData, ref List<List<ModDataTeamMember>> members, ref List<StaffData> modCoach, ref List<StaffData> modObserver, ref List<StaffData> modSecretary)
    {

        ModManager modManager = SteamManager.Instance.ModManager;
        if(modManager.ModPublisher.IsStaging)
        {
            return modManager.ModPublisher.StagingMod.GetCreateTeamModData(ref clubData, ref members, ref modCoach, ref modObserver, ref modSecretary);
        }
        else
        {
            List<ModSteam> allUserSubscribedMods = modManager.AllUserSubscribedMods;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModSteam steamMod = allUserSubscribedMods[i];
                if (steamMod.IsActive && steamMod.Tags.Contains("CreateTeam"))
                {
                    try
                    { 
                        return steamMod.GetCreateTeamModData(ref clubData, ref members, ref modCoach, ref modObserver, ref modSecretary);
                    }
                    catch (Exception e)
                    {
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), steamMod.ModDetails.m_rgchTitle), UIDialogBtnStat.ok, null);
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Load Language Mod Data
    /// </summary>
    /// <returns></returns>
    public FileInfo GetLanguageFile(string name)
    {

        ModManager modManager = SteamManager.Instance.ModManager;
        if (modManager.ModPublisher.IsStaging)
        {
            return modManager.ModPublisher.StagingMod.GetLanguageFile(name);
        }
        else
        {
            List<ModSteam> allUserSubscribedMods = modManager.AllUserSubscribedMods;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModSteam steamMod = allUserSubscribedMods[i];
                if (steamMod.IsActive && steamMod._modLanguageFiles.Count > 0)
                {
                    return steamMod.GetLanguageFile(name);
                }
            }
        }
        return null;
    }

    public List<FileInfo> GetAllLanguageFile()
    {

        ModManager modManager = SteamManager.Instance.ModManager;
        if (modManager.ModPublisher.IsStaging)
        {
            return modManager.ModPublisher.StagingMod.GetAllLanguageFile();
        }
        else
        {
            List<ModSteam> allUserSubscribedMods = modManager.AllUserSubscribedMods;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModSteam steamMod = allUserSubscribedMods[i];
                if (steamMod.IsActive && steamMod._modLanguageFiles.Count > 0)
                {
                    return steamMod.GetAllLanguageFile();
                }
            }
        }
        return new List<FileInfo>();
    }


    public List<ModFileInfo> GetCareerFiles(out string Modname)
    {
        Modname = "";
        ModManager modManager = SteamManager.Instance.ModManager;
        if (modManager.ModPublisher.IsStaging)
        {
            Modname = LanguageManager.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.TESTLOCALMOD");
            return modManager.ModPublisher.StagingMod.GetCarrerFiles();
        }
        else
        {
            List<ModSteam> allUserSubscribedMods = modManager.AllUserSubscribedMods;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModSteam steamMod = allUserSubscribedMods[i];
                if (steamMod.IsActive && steamMod._modCareerFiles.Count>0)
                {
                    Modname = steamMod.ModDetails.m_rgchTitle;
                    return steamMod.GetCarrerFiles();
                }
            }
        }
        return null;
    }
}
 
