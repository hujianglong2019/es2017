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
    [CreateAssetMenu(fileName = "CupManager.asset", menuName = "GameNet/Create CupManager")]
    public class CupManager : ScriptableObject
    {
        #region Singleton
        private static CupManager _instance;
        public static CupManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new CupManager();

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
        [CupAttribute]
#endif
        public List<Cup> _cups = new List<Cup>();

        
        public CupManager Clone()
        {
            return (CupManager)this.MemberwiseClone();
        }

        public UInt32 GetNextID()
        {
            return ++_currentID;
        }

      

        private Dictionary<UInt32, Cup> _allCups;

        public void ResetDic()
        {
            _allCups = new Dictionary<uint, Cup>();
            foreach (var item in _cups)
            {
                _allCups.Add(item.id, item);
            }
        }

        public Cup GetCup(UInt32 id)
        {
            Cup result;
            _allCups.TryGetValue(id, out result);
            return result;
        }

        public static void LoadAssetBundle(AssetBundle ab)
        {
            _instance = ab.LoadAsset<CupManager>("CupManager").Clone();
            _instance.ResetDic();
        }
    }
}