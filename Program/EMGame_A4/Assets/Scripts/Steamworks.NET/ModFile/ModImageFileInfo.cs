using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ModImageFileInfo : ModFileInfo
{
    public enum ImageType
    {
        MemberLogos,
        TeamLogos,
        SponsorLogos,
        ChampionLogos,
        LeagueLogos,
        None,
    }

    private ImageType _imageType;
    public ImageType mImageType
    {
        get
        {
            string text = this.FileInfo.NameWithoutExtension().ToLower();
            switch (text)
            {
                case "memberlogos":
                    this._imageType = ImageType.MemberLogos;
                    break;
                case "teamlogos":
                    this._imageType = ImageType.TeamLogos;
                    break;
                case "sponsorlogos":
                    this._imageType = ImageType.SponsorLogos;
                    break;
                case "championlogos":
                    this._imageType = ImageType.ChampionLogos;
                    break;
                case "leaguelogos":
                    this._imageType = ImageType.LeagueLogos;
                    break;
            }

            return this._imageType;
        }
    }

    public static readonly string[] ImageTags = new string[]
    {
            "MemberLogos",
            "TeamLogos",
            "SponsorLogos",
            "ChampionLogos",
            "LeagueLogos"
    };

    public static readonly string[] ImageTagsLocalisation = new string[]
    {
            "STRINGS.UI.MOD.TAG.MEMBERLOGOS",
            "STRINGS.UI.MOD.TAG.TEAMLOGOS",
            "STRINGS.UI.MOD.TAG.SPONSORLOGOS",
            "STRINGS.UI.MOD.TAG.CHAMPIONLOGOS",
            "STRINGS.UI.MOD.TAG.LEAGUELOGOS",
    };

    public static bool IsDataFile(FileInfo inFileInfo)
    {
        string text = inFileInfo.Name.ToLowerInvariant();
        if (text == "memberlogos" || text == "teamlogos" || text == "sponsorlogos" || text == "championlogos" || text == "leaguelogos")
            return true;   
        return false;
    }

    public override string GetModFileTag()
    {

        switch (this.mImageType)
        {
            case ImageType.MemberLogos:
                return ImageTags[0];

            case ImageType.TeamLogos:
                return ImageTags[1];

            case ImageType.SponsorLogos:
                return ImageTags[2];

            case ImageType.ChampionLogos:
                return ImageTags[3];

            case ImageType.LeagueLogos:
                return ImageTags[4];

            default:
                return null;
        }
    }

}
 
