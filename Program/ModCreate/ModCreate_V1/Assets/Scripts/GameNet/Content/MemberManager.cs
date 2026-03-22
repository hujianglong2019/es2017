using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using UnityEditor;
using System.Collections;
using System.Linq;
using Sirenix.OdinInspector;
#endif

namespace GameNet
{
    [CreateAssetMenu(fileName = "MemberManager.asset", menuName = "GameNet/Create MemberManager")]
    public class MemberManager : ScriptableObject
    {
        #region Singleton
        private static MemberManager _instance;
        public static MemberManager Instance
        {
            get
            {
                return _instance;
            }
        }
        public static bool Exist
        {
            get
            {
                return _instance != null;
            }
        }
        #endregion

#if UNITY_EDITOR
        /// <summary>
        /// ID的管理，增量，只在编辑内容时有用
        /// </summary>
        public uint _currentID;

        public uint GetNextID()
        {
            return ++_currentID;
        }
#endif

#if UNITY_EDITOR
        [ListDrawerSettings(NumberOfItemsPerPage = 10)]
        [MemberAttribute]
#endif
        [SerializeField]
        public List<Member> _members = new List<Member>();

        private Dictionary<uint, Member> _allMembers;

        public MemberManager Clone()
        {
            return (MemberManager)this.MemberwiseClone();
        }

        public Member GetValue(uint id)
        {
            Member result;
            _allMembers.TryGetValue(id, out result);
            return result;
        }

        /// <summary>
        /// 在Game框架使用载入配置的克隆体
        /// </summary>
        /// <param name="ab"></param>
        public static void LoadAssetBundle(AssetBundle ab)
        {
            _instance = ab.LoadAsset<MemberManager>("MemberManager").Clone();
            _instance.Reset();
        }

        public void Reset()
        {
            _allMembers = new Dictionary<uint, Member>();
            foreach (var item in _members)
            {
                _allMembers.Add(item.id, item);
            }
        }
    }
}