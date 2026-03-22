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

/// <summary>
/// <para>Add, Edit or remove custom color palettes used by the <see cref="ColorPaletteAttribute"/>.</para>
/// <para>
/// You can modify the configuration in the Odin Preferences window found in 'Tools -> Odin Inspector -> Preferences -> Drawers -> Color Palettes',
/// or by locating the configuration file stored as a serialized object in the Sirenix folder under 'Odin Inspector/Config/Editor/GameContentItemManager'.
/// </para>
/// </summary>
#if UNITY_EDITOR
//[InitializeOnLoad]
//[SirenixEditorConfig]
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
                if (_instance == null)
                    _instance = new MemberManager();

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

        [HideInInspector]
        public UInt32 _currentID;

#if UNITY_EDITOR
        [SerializeField]
        [ListDrawerSettings(NumberOfItemsPerPage = 10)]
        [MemberAttribute]
#endif
        public List<Member> _members = new List<Member>();

        
        public MemberManager Clone()
        {
            return (MemberManager)this.MemberwiseClone();
        }

        public UInt32 GetNextID()
        {
            return ++_currentID;
        }

      

        private Dictionary<UInt32, Member> _allMembers;

        public void ResetDic()
        {
            _allMembers = new Dictionary<uint, Member>();
            foreach (var item in _members)
            {
                _allMembers.Add(item.id, item);
            }
        }

        public Member GetNpc(UInt32 id)
        {
            Member result;
            _allMembers.TryGetValue(id, out result);
            return result;
        }

        public static void LoadAssetBundle(AssetBundle ab)
        {
            _instance = ab.LoadAsset<MemberManager>("MemberManager").Clone();
            _instance.ResetDic();
        }
    }
}