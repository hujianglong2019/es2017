using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public partial class EMTeamMember
{
    /// <summary>
    /// FPS 选手地图熟练度
    /// </summary>
    [Serializable]
    public class FpsMapProficiency
    {
        public int mapId;
        public int level;

        public FpsMapProficiency(int id,int lv)
        {
            this.mapId = id;
            this.level = lv;
        }
    }

    private List<FpsMapProficiency> _fpsMapProficiencys;

    public List<FpsMapProficiency> fpsMapProficiencys
    {
        get
        {
            if (_fpsMapProficiencys == null)
                _fpsMapProficiencys = new List<FpsMapProficiency>();

            return _fpsMapProficiencys;
        }
    }

    public FpsMapProficiency GetFpsMapProficiency(int mapID)
    {
        foreach(var item in fpsMapProficiencys)
        {
            if(item.mapId == mapID)
            {
                int maxLevel = 0;
                foreach (var skill in fpsSkills)
                {
                    if (skill.mapID == mapID && skill.skillLevel > maxLevel)
                    {
                        maxLevel = skill.skillLevel;
                    }
                }
                item.level = maxLevel;
                return item;
            }
        }

        FpsMapProficiency newProficiency = new FpsMapProficiency(mapID, 0);
        fpsMapProficiencys.Add(newProficiency);
        return newProficiency;
    }

    /// <summary>
    /// FPS 选手技巧
    /// </summary>
    [Serializable]
    public class FpsSkill
    {
        public int skillID;

        public int skillLevel;

        public int mapID;

        public FpsSkill(int id,int level,int mapid)
        {
            this.skillID = id;
            this.skillLevel = level;
            this.mapID = mapid;
        }

        public Sprite GetIcon()
        {
            LuaManager.CfgPlayerFpsSkill cfg = LuaManager.Instance.GetFPSSkill(this.skillID);
            Sprite ic = ResourceManager.FindSprite("UI/fps", cfg.icon.Replace(".png", ""));
            if (ic == null)
                ic = ResourceManager.FindSprite("UI/common2", "icon_picture");
            return ic;
        }
    }


    /// <summary>
    /// FPS 选手技巧
    /// </summary>
    [Serializable]
    public class FpsKnowlegde
    {
        public int id;
        public int level;
        public string param;
        public int count;

        public FpsKnowlegde(int knowlegdeID, int knowlegdeLevel,string knowlegdeParam)
        {
            this.id = knowlegdeID;
            this.level = knowlegdeLevel;
            this.param = knowlegdeParam;
            this.count = 1;
        }

        public bool IsMapKnowlegde()
        {
            LuaManager.CfgPlayerFpsKnowledge knowledge =  LuaManager.Instance.GetFPSKnowlegde(this.id);
            if (knowledge != null && knowledge.type == EMFPSKnowlegde.MapKnowledge)
                return true;

            return false;
        }

        public Sprite GetIcon()
        {
            LuaManager.CfgPlayerFpsKnowledge knowledge = LuaManager.Instance.GetFPSKnowlegde(this.id);

            if (knowledge != null && knowledge.type != EMFPSKnowlegde.MapKnowledge)
                return  ResourceManager.FindSprite("UI/fps", knowledge.icon.Replace(".png",""));

            if (knowledge != null && knowledge.type == EMFPSKnowlegde.MapKnowledge)
            {
                int mapId = -1;
                if(int.TryParse(param,out mapId))
                {
                    if (GameManager.Instance._game.FpsMapDatas.ContainsKey(mapId))
                    {
                        return GameManager.Instance._game.FpsMapDatas[mapId].mapSprite;
                    }
                }
            }

            return ResourceManager.FindSprite("UI/common2", "icon_picture");
        }

        public string GetName()
        {
            if(IsMapKnowlegde())
            {
                int mapId = -1;
                if (int.TryParse(param, out mapId))
                {
                    if (GameManager.Instance._game.FpsMapDatas.ContainsKey(mapId))
                    {
                        return GameManager.Instance._game.FpsMapDatas[mapId].mapName;
                    }
                }
            }

            LuaManager.CfgPlayerFpsKnowledge knowledge = LuaManager.Instance.GetFPSKnowlegde(this.id);
            if (knowledge != null)
                return knowledge.name;
            return "";
        }

    }

    /// <summary>
    /// FPS 选手技巧
    /// </summary>
    private List<FpsSkill> _fpsSkills;
    public List<FpsSkill> fpsSkills
    {
        get
        {
            if (null == _fpsSkills)
            {
                _fpsSkills = new List<FpsSkill>();
            }
            return _fpsSkills;
        }
        set
        {
            _fpsSkills = value;
        }
    }


    /// <summary>
    /// 获得选手地图熟练度 深度消耗
    /// </summary>
    public float FpsSkillCost
    {
        get
        {
            float result = 0;
            foreach (var skill in fpsSkills)
            {
                result += LuaManager.Instance.GetFpsSkillCost(skill.skillLevel);
            }

            return result;
        }
    }

    /// <summary>
    /// FPS 选手理解
    /// </summary>
    private List<FpsKnowlegde> _fpsKnowlegdes;
    public List<FpsKnowlegde> fpsKnowlegdes
    {
        get
        {
            if (null == _fpsKnowlegdes)
            {
                _fpsKnowlegdes = new List<FpsKnowlegde>();
            }
            return _fpsKnowlegdes;
        }
        set
        {
            _fpsKnowlegdes = value;
        }
    }


    public int GetKnowledgeCount(string name)
    {
        for(int i=0;i< fpsKnowlegdes.Count;i++)
        {
            if(fpsKnowlegdes[i].GetName() == name)
            {
                return fpsKnowlegdes[i].count;
            }
        }

        return 0;
    }

    public bool MapKnowledgeIsFull()
    {
        int count = 0;
        for (int i = 0; i < fpsKnowlegdes.Count; i++)
        {
            if (fpsKnowlegdes[i].IsMapKnowlegde())
            {
                count++;
            }
        }

        if (count >= EMDataFunctionTeamMember.HeroUnderstandMax)
            return true;
        return false;
    }

    public int GetMapKnowledgeCount(string mapId,int level)
    {
        int count = 0;
        for (int i = 0; i < fpsKnowlegdes.Count; i++)
        {
            if (fpsKnowlegdes[i].IsMapKnowlegde() && fpsKnowlegdes[i].param == mapId && fpsKnowlegdes[i].level == level)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>
    /// Remove Map Knowledge
    /// </summary>
    /// <param name="mapID"></param>
    /// <param name="level"></param>
    public void RemoveMapKnowledge(string mapID,int level)
    {
        for (int i = fpsKnowlegdes.Count - 1; i >= 0; i--)
        {
            if (fpsKnowlegdes[i].IsMapKnowlegde() && fpsKnowlegdes[i].param == mapID && fpsKnowlegdes[i].level == level)
            {
                fpsKnowlegdes.RemoveAt(i);
                break;
            }
        }
    }

    public void RemoveKnowledge(string konwledgeName)
    {
        for (int i = fpsKnowlegdes.Count - 1; i >= 0; i--)
        {
            if (fpsKnowlegdes[i].GetName() == konwledgeName)
            {
                fpsKnowlegdes[i].count--;

                if (fpsKnowlegdes[i].count <= 0)
                    fpsKnowlegdes.RemoveAt(i);
                break;
            }
        }
    }

    public void RemoveKnowledge(FpsKnowlegde konwledge)
    {
        for(int i = fpsKnowlegdes.Count-1;i>=0;i--)
        {
            if(fpsKnowlegdes[i] == konwledge)
            {
                fpsKnowlegdes.Remove(konwledge);
                break;
            }
        }
    }

    public void RemoveSkill(LuaManager.CfgPlayerFpsSkill skillCfg)
    {
        for (int i = fpsSkills.Count - 1; i >= 0; i--)
        {
            if (fpsSkills[i].skillID == skillCfg.id)
            {
                fpsSkills.RemoveAt(i);
                break;
            }
        }
    }


    public FpsSkill GetFPSSkill(int skillID)
    {
        for (int i = fpsSkills.Count - 1; i >= 0; i--)
        {
            if (fpsSkills[i].skillID == skillID)
            {
                return fpsSkills[i];
            }
        }

        return null;
    }


    public void AddFpsSkill(FpsSkill skilItem)
    {
        fpsSkills.Add(skilItem);
    }

    public void AddFpsKnowlegde(LuaManager.CfgPlayerFpsKnowledge cfgFpsKnowledge)
    {
        foreach (var item in fpsKnowlegdes)
        {
            if (item.id == cfgFpsKnowledge.id)
            {
                item.count++;
                return;
            }
        }

        fpsKnowlegdes.Add(new FpsKnowlegde(cfgFpsKnowledge.id, 0, ""));
    }

    public void AddFpsMapKnowlegde(int mapId,int level)
    {
        LuaManager.CfgPlayerFpsKnowledge  cfg = LuaManager.Instance.GetFPSMapKnowlegde();
        if(cfg!=null)
            fpsKnowlegdes.Add(new FpsKnowlegde(cfg.id, level, mapId.ToString()));
    }
}