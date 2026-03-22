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
    public class MemberInfo
    {
        protected string firstName;
        protected string lastName;
        protected string nickName;
        public Sprite figure;
        protected EMNation nation;
        protected string region;
        /// <summary>
        /// "1986.1.1"
        /// </summary>
        protected string birth;

        public string Name
        {
            get
            {
                return this.lastName + " " + this.firstName;
            }
        }

        public string FullName
        {
            get
            {
                return this.lastName + " '" + this.nickName + "' " + this.firstName;
            }
        }
    }

    [Serializable]
    public class Member
    {
        public UInt32 id;
        public MemberInfo info;
        protected float[] ability;
        protected string position;
        protected int teamId;
    }
}
