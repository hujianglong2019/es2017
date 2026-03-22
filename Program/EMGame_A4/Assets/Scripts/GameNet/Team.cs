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
    public class TeamInfo
    {
        public string name;
        public EMNation nation;
        public string region;
        public Sprite logo;
        public string founded;
    }

    [Serializable]
    public class Team
    {
        public UInt32 id;
        public TeamInfo info;
        public List<int> members;
    }
}
