using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
#endif

namespace GameNet
{ 

    [Serializable]
    public class Team
    {
#if UNITY_EDITOR
        [ReadOnly]
#endif
        public uint id;

#if UNITY_EDITOR
        [Title("战队名", "全称，缩写")]
#endif
#if UNITY_EDITOR
        [Required]
#endif
        public string name;

#if UNITY_EDITOR
        [Required]
#endif
        public string nickName;

#if UNITY_EDITOR
        [Title("国家", "")]
#endif
        public EMNation nation;

#if UNITY_EDITOR
        [Title("队标", "")]
        [ValidateInput("CheckFigureSize", "Sprite size must 128*128")]
#endif
        public Sprite logo;

#if UNITY_EDITOR
        [Title("战队描述", "")]
        [SelectLocalization]
#endif
        public string description;

#if UNITY_EDITOR
        [Title("战队选手", "")]
        [SelectMember]
#endif
        public List<uint> members;

        public Team Clone()
        {
            return (Team)this.MemberwiseClone();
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
