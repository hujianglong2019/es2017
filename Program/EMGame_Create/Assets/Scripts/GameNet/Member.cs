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
    public class Member
    {
#if UNITY_EDITOR
        [ReadOnly]
#endif
        public uint id;
        
#if UNITY_EDITOR
        [Title("姓名", "姓,名,游戏ID")]
#endif
#if UNITY_EDITOR
        [Required]
#endif
        public string firstName;
#if UNITY_EDITOR
        [Required]
#endif
        public string lastName;
#if UNITY_EDITOR
        [Required]
#endif
        public string nickName;


#if UNITY_EDITOR
        [Title("头像(128*128)", "")]
        [ValidateInput("CheckFigureSize", "Sprite size must 128*128")]
#endif
        public Sprite figure;

#if UNITY_EDITOR
        [Title("国家", "")]
#endif
        public EMNation nation;

#if UNITY_EDITOR
        [Title("生日", "")]
        [ValidateInput("CheckBirthFormat", "Birth Format must yyyy.mm.dd like 1990.1.21")]
#endif
        public string birth;


        protected uint teamId;
        protected string position;
        protected float[] ability;


        public string Name
        {
            get
            {
                if(nation == EMNation.CHN || nation == EMNation.HKG || nation == EMNation.TPE)
                    return this.firstName + " " + this.lastName;
                return this.lastName + " " + this.firstName;
            }
        }

        public string FullName
        {
            get
            {
                if (nation == EMNation.CHN || nation == EMNation.HKG || nation == EMNation.TPE)
                    return this.firstName + " '" + this.nickName + "' " + this.lastName;
                return this.lastName + " '" + this.nickName + "' " + this.firstName;
            }
        }


        public Member Clone()
        {
            return (Member)this.MemberwiseClone();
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

        private bool CheckBirthFormat(string birth)
        {
            if (birth == null)
                return false;

            string[] yyyymmdd = birth.Split('.');
            if (yyyymmdd.Length != 3)
                return false;

            for(int i=0;i< yyyymmdd.Length;i++)
            {
                int d = 0;
                if (!int.TryParse(yyyymmdd[i], out d))
                    return false;

                if(i==0)
                {
                    if(d<1800 || d>2018)
                        return false;
                }
                else if (i == 1)
                {
                    if (d <= 0 || d > 12)
                        return false;
                }
                else if (i == 2)
                {
                    if (d <= 0 || d > 31)
                        return false;
                }
            }

            return true;

        }
    }
}
