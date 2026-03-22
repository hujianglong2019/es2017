using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Text;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
#endif

namespace GameNet
{
    [Serializable]
    public class Cup
    {
        /// <summary>
        /// 我们为模组作者提供不同的具体赛事赛制，赛制的定义太过繁琐！
        /// </summary>
        public enum System
        {
            LOL_S7_16TEAMS,//16支队伍分4组小组循环，8支队伍进入单败BO5淘汰赛
        }

        public enum FormatType
        {
            RoundRobin = 0,
            KnockOut = 1,
        }

        public enum MatchBOType
        {
            BO1 = 1,
            BO2 = 2,
            BO3 = 3,
            BO5 = 5,
        }

        public enum TeamCount
        {
            Count4 = 4,
            Count8 = 8,
            Count16 = 16,
            Count32 = 32,
            Count64 = 64,
        }

        /// <summary>
        /// 一个杯赛由多个阶段组成
        /// </summary>
        [Serializable]
        public class Stage
        {
            public string name;
            public List<Group> groups;
        }

        /// <summary>
        /// 每个阶段，有一个或者多个小组
        /// </summary>
        [Serializable]
        public class Group
        {
            public string name;

            public Format format;

#if UNITY_EDITOR
            [SelectTeam]
#endif
            public List<uint> teams;
        }

        /// <summary>
        /// 每个小组的比赛有特定的赛制
        /// </summary>
        [Serializable]
        public class Format
        {
            public FormatType formatType;
            public MatchBOType boType;

#if UNITY_EDITOR
            [ShowIf("formatType", FormatType.RoundRobin)]
#endif
            public int rounds;


#if UNITY_EDITOR
            [ShowIf("formatType", FormatType.RoundRobin)]
#endif
            public int[] roundDay;


#if UNITY_EDITOR
            [ShowIf("formatType", FormatType.KnockOut)]
#endif
            public TeamCount teamCount;
        }

#if UNITY_EDITOR
        [ReadOnly]
#endif
        public uint id;

#if UNITY_EDITOR
        [Title("杯赛全称", "")]
        [SelectLocalization]
#endif
        public string name;

#if UNITY_EDITOR
        [Title("杯赛缩写", "")]
        [SelectLocalization]
#endif
        public string abbreviation;

#if UNITY_EDITOR
        [Title("杯赛介绍", "")]
        [SelectLocalization]
#endif
        public string description;

#if UNITY_EDITOR
        [Title("杯赛赛制介绍", "")]
        [SelectLocalization]
#endif
        public string rule;

#if UNITY_EDITOR
        [Title("杯赛LOGO", "")]
        [ValidateInput("CheckFigureSize", "Sprite size must 128*128")]
#endif
        public Sprite logo;


#if UNITY_EDITOR
        [Title("杯赛奖金", "")]
        [ListDrawerSettings(NumberOfItemsPerPage = 10, ShowIndexLabels = true)]
#endif
        public uint[] bonus;

#if UNITY_EDITOR
        [Title("杯赛赛制", "")]
#endif
        public System system;

#if UNITY_EDITOR
        [SelectTeam]
        [Title("杯赛参赛队伍", "")]
        [ValidateInput("CheckTeamCount", "队伍数错误", InfoMessageType.Error)]
#endif
        public List<uint> teams;

        private bool CheckTeamCount(List<uint> value)
        {
            if(system== System.LOL_S7_16TEAMS && value.Count==16)
                return true;
            return false;
        }

        private bool CheckFigureSize(Sprite sprite, ref string errorMessage)
        {
            if (sprite == null) return false;

            if (sprite.rect.width == 144 && sprite.rect.height == 144)
            {
                return true;
            }

            return false;
        }
    }

}