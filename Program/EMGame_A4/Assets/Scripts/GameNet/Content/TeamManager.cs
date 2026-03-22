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
    [CreateAssetMenu(fileName = "TeamManager.asset", menuName = "GameNet/Create TeamManager")]
    public class TeamManager : ScriptableObject
    {
        #region Singleton
        private static TeamManager _instance;
        public static TeamManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new TeamManager();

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
        [TeamAttribute]
#endif
        public List<Team> _teams = new List<Team>();

        
        public TeamManager Clone()
        {
            return (TeamManager)this.MemberwiseClone();
        }

        public UInt32 GetNextID()
        {
            return ++_currentID;
        }

      

        private Dictionary<UInt32, Team> _allTeams;

        public void ResetDic()
        {
            _allTeams = new Dictionary<uint, Team>();
            foreach (var item in _teams)
            {
                _allTeams.Add(item.id, item);
            }
        }

        public Team GetTeam(UInt32 id)
        {
            Team result;
            _allTeams.TryGetValue(id, out result);
            return result;
        }

        public static void LoadAssetBundle(AssetBundle ab)
        {
            _instance = ab.LoadAsset<TeamManager>("TeamManager").Clone();
            _instance.ResetDic();
        }
    }
}