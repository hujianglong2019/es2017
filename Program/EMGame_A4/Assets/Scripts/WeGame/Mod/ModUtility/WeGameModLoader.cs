using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using XL.Game.Language;


public class WeGameModLoader
{
    public List<ModBase> GetAchivedMods()
    {
        List<ModBase> mods = new List<ModBase>();

        WeGameModManager modManager = WeGameManager.Instance.ModManager;
        if (modManager.ModPublisher.StagingMod.IsTestLocal)
        {
            mods.Add(modManager.ModPublisher.StagingMod);
        }
        else
        {
            List<ModWeGame> allUserSubscribedMods = modManager._allSubscribed;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModWeGame steamMod = allUserSubscribedMods[i];
                if (steamMod.IsActive)
                {
                    mods.Add(steamMod);
                }
            }
        }

        return mods;
    }

    //public void ShowErrorDialog(string type, string content)
    //{
    //    if (!SteamManager.Initialized)
    //    {
    //        return;
    //    }

    //    ModManager modManager = SteamManager.Instance.ModManager;
    //    if (!modManager.ModPublisher.IsStaging)
    //    {
    //        string message = "";
    //        List<ModSteam> allUserSubscribedMods = modManager.AllUserSubscribedMods;
    //        for (int i = 0; i < allUserSubscribedMods.Count; i++)
    //        {
    //            ModSteam steamMod = allUserSubscribedMods[i];
    //            if (steamMod.IsActive && steamMod.ModTags.Contains(type))
    //            {
    //                message = string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), steamMod.ModDetails.m_rgchTitle);
    //                break;
    //            }
    //        }
    //        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", message + " " + type + " Error: " + content, UIDialogBtnStat.ok, null);
    //    }
    //    else
    //    {
    //        string message = string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), "Test");
    //        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", message + " " + type + " Error: " + content, UIDialogBtnStat.ok, null);
    //    }
    //}


    //public FileInfo GetMapLuaFile(ModMapFileInfo.MapType mapType)
    //{
    //    if (!SteamManager.Initialized)
    //    {
    //        return null;
    //    }

    //    ModManager modManager = SteamManager.Instance.ModManager;
    //    if (modManager.ModPublisher.IsStaging)
    //    {
    //        return modManager.ModPublisher.StagingMod.GetMapLuaFile(mapType);
    //    }
    //    else
    //    {
    //        List<ModSteam> allUserSubscribedMods = modManager.AllUserSubscribedMods;
    //        for (int i = 0; i < allUserSubscribedMods.Count; i++)
    //        {
    //            ModSteam steamMod = allUserSubscribedMods[i];
    //            if (steamMod.IsActive && steamMod._modMapFiles.Count > 0)
    //            {
    //                return steamMod.GetMapLuaFile(mapType);
    //            }
    //        }
    //    }
    //    return null;
    //}

    public bool GetTexture(ModImageFileInfo.ImageType inImageType, string inImageName, string inAssetBundleName, out Texture inTexture)
    {
        inTexture = null;

        WeGameModManager modManager = WeGameManager.Instance.ModManager;
        if (modManager.ModPublisher.StagingMod.IsTestLocal)
        {
            inTexture = modManager.ModPublisher.StagingMod.GetTextureImage(inImageType, inImageName, inAssetBundleName);
        }
        else
        {
            List<ModWeGame> allUserSubscribedMods = modManager._allSubscribed;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModWeGame steamMod = allUserSubscribedMods[i];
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
                    catch (Exception e)
                    {
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), steamMod.Name), UIDialogBtnStat.ok, null);
                    }
                }
            }
        }
        return inTexture != null;
    }

    /// <summary>
    /// 战队和选手数据
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public bool GetTeamAndMemberModData(NewGameData data = null)
    {
        WeGameModManager modManager = WeGameManager.Instance.ModManager;
        if (modManager.ModPublisher.StagingMod.IsTestLocal)
        {
            return modManager.ModPublisher.StagingMod.GetTeamAndMemberModData(data);
        }
        else
        {
            List<ModWeGame> allUserSubscribedMods = modManager._allSubscribed;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModWeGame steamMod = allUserSubscribedMods[i];
                if (steamMod.IsActive && steamMod.Tags.Contains("Leagues&Teams&Players"))
                {
                    try
                    {
                        return steamMod.GetTeamAndMemberModData(data);
                    }
                    catch (Exception e)
                    {
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), steamMod.Name), UIDialogBtnStat.ok, null);
                    }
                }
            }
        }

        return false;
    }


    /// <summary>
    /// 联赛
    /// </summary>
    /// <returns></returns>
    public bool GetCompetitionModData()
    {
        WeGameModManager modManager = WeGameManager.Instance.ModManager;
        if (modManager.ModPublisher.StagingMod.IsTestLocal)
        {
            return modManager.ModPublisher.StagingMod.GetCompetitionModData();
        }
        else
        {
            List<ModWeGame> allUserSubscribedMods = modManager._allSubscribed;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModWeGame steamMod = allUserSubscribedMods[i];
                if (steamMod.IsActive && steamMod.Tags.Contains("Leagues&Teams&Players"))
                {
                    try
                    {
                        return steamMod.GetCompetitionModData();
                    }
                    catch (Exception e)
                    {
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), steamMod.Name), UIDialogBtnStat.ok, null);
                    }
                }
            }
        }

        return false;
    }


    /// <summary>
    /// moba英雄
    /// </summary>
    /// <returns></returns>
    public bool GetChampionModData()
    {
        WeGameModManager modManager = WeGameManager.Instance.ModManager;
        if (modManager.ModPublisher.StagingMod.IsTestLocal)
        {
            return modManager.ModPublisher.StagingMod.GetChampionModData();
        }
        else
        {
            List<ModWeGame> allSubscribed = modManager._allSubscribed;
            for (int i = 0; i < allSubscribed.Count; i++)
            {
                ModWeGame steamMod = allSubscribed[i];

                if (steamMod.IsActive && steamMod.Tags.Contains("Champions"))
                {
                    try
                    {
                        return steamMod.GetChampionModData();
                    }
                    catch (Exception e)
                    {
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), steamMod.Name), UIDialogBtnStat.ok, null);
                    }
                }
            }
        }

        return false;
    }

    /// <summary>
    /// 新建战队
    /// </summary>
    /// <param name="clubData"></param>
    /// <param name="members"></param>
    /// <param name="modCoach"></param>
    /// <param name="modObserver"></param>
    /// <param name="modSecretary"></param>
    /// <returns></returns>
    public bool GetCreateTeamModData(ref List<ClubData> clubData, ref List<List<ModDataTeamMember>> members, ref List<StaffData> modCoach, ref List<StaffData> modObserver, ref List<StaffData> modSecretary)
    {

        WeGameModManager modManager = WeGameManager.Instance.ModManager;
        if (modManager.ModPublisher.StagingMod.IsTestLocal)
        {
            return modManager.ModPublisher.StagingMod.GetCreateTeamModData(ref clubData, ref members, ref modCoach, ref modObserver, ref modSecretary);
        }
        else
        {
            List<ModWeGame> allUserSubscribedMods = modManager._allSubscribed;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModWeGame steamMod = allUserSubscribedMods[i];
                if (steamMod.IsActive && steamMod.Tags.Contains("CreateTeam"))
                {
                    try
                    {
                        return steamMod.GetCreateTeamModData(ref clubData, ref members, ref modCoach, ref modObserver, ref modSecretary);
                    }
                    catch (Exception e)
                    {
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.MODERROR"), steamMod.Name), UIDialogBtnStat.ok, null);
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

        WeGameModManager modManager = WeGameManager.Instance.ModManager;
        if (modManager.ModPublisher.StagingMod.IsTestLocal)
        {
            return modManager.ModPublisher.StagingMod.GetLanguageFile(name);
        }
        else
        {
            List<ModWeGame> allUserSubscribedMods = modManager._allSubscribed;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModWeGame steamMod = allUserSubscribedMods[i];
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

        WeGameModManager modManager = WeGameManager.Instance.ModManager;
        if (modManager.ModPublisher.StagingMod.IsTestLocal)
        {
            return modManager.ModPublisher.StagingMod.GetAllLanguageFile();
        }
        else
        {
            List<ModWeGame> allUserSubscribedMods = modManager._allSubscribed;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModWeGame steamMod = allUserSubscribedMods[i];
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
        WeGameModManager modManager = WeGameManager.Instance.ModManager;
        Modname = "";
        if (modManager.ModPublisher.StagingMod.IsTestLocal)
        {
            Modname = LanguageManager.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.TESTLOCALMOD");
            return modManager.ModPublisher.StagingMod.GetCarrerFiles();
        }
        else
        {
            List<ModWeGame> allUserSubscribedMods = modManager._allSubscribed;
            for (int i = 0; i < allUserSubscribedMods.Count; i++)
            {
                ModWeGame steamMod = allUserSubscribedMods[i];
                if (steamMod.IsActive && steamMod._modCareerFiles.Count>0)
                {
                    Modname = steamMod.Name;
                    return steamMod.GetCarrerFiles();
                }
            }
        }
        return null;
    }
}

