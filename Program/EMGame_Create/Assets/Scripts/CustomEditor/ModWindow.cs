using UnityEngine;
#if UNITY_EDITOR
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using Sirenix.OdinInspector.Editor;
using Sirenix.OdinInspector;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;

public class ModWindow : OdinMenuEditorWindow
{
    public static ModWindow _instance;

    [MenuItem("Mod/Content Editor", priority = 1)]
    public static void OpenWindow()
    {
        var window = GetWindow<ModWindow>();
        // Nifty little trick to quickly position the window in the middle of the editor.
        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 800);
        _instance = window;
    }

    ModPlayerManager _modPlayerManager;
    ModNPCManager _modNPCManager;
    ModRoleManager _modRoleManager;
    ModTalentManager _modTalentManager;
    //ModTalentBufferManager _modTalentBufferManager;
    ModTalentSkillManager _modTalentSkillManager;
    ModTalentSkillEffectManager _modTalentSkillEffectManager;
    ModTeamManager _modTeamManager;
    //ModTeamOpponentManager _modTeamOpponentManager;
    ModSceneManager _modSceneManager;
    //ModDialogManager _modDialogManager;
    ModScheduleManager _modScheduleManager;
    ModChampionManager _modChampionManager;
    //ModChampionBuffManager _modChampionBuffManager;
    ModChampionDistributionManager _modChampionDistributionManager;
    ModChampionObstacleManager _modChampionObstacleManager;
    ModStoreManager _modStoreManager;
    ModGoodsManager _modGoodsManager;
    ModLadderGoalManager _modLadderGoalManager;
    ModTrainPlanManager _modTrainPlanManager;

    protected override OdinMenuTree BuildMenuTree()
    {
        _modPlayerManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModPlayerManager>("Assets/Resources/Config/ModPlayerManager.asset");
        _modNPCManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModNPCManager>("Assets/Resources/Config/ModNPCManager.asset");
        _modRoleManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModRoleManager>("Assets/Resources/Config/ModRoleManager.asset");
        _modTalentManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModTalentManager>("Assets/Resources/Config/ModTalentManager.asset");
        //_modTalentBufferManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModTalentBufferManager>("Assets/Resources/Config/ModTalentBufferManager.asset");
        _modTalentSkillManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModTalentSkillManager>("Assets/Resources/Config/ModTalentSkillManager.asset");
        _modTalentSkillEffectManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModTalentSkillEffectManager>("Assets/Resources/Config/ModTalentSkillEffectManager.asset");
        _modTeamManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModTeamManager>("Assets/Resources/Config/ModTeamManager.asset");
        //_modTeamOpponentManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModTeamOpponentManager>("Assets/Resources/Config/ModTeamOpponentManager.asset");
        //_modDialogManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModDialogManager>("Assets/Resources/Config/ModDialogManager.asset");
        _modScheduleManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModScheduleManager>("Assets/Resources/Config/ModScheduleManager.asset");
        _modChampionManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModChampionManager>("Assets/Resources/Config/ModChampionManager.asset");
        //_modChampionBuffManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModChampionBuffManager>("Assets/Resources/Config/ModChampionBuffManager.asset");
        _modSceneManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModSceneManager>("Assets/Resources/Config/ModSceneManager.asset");
        _modChampionDistributionManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModChampionDistributionManager>("Assets/Resources/Config/ModChampionDistributionManager.asset");
        _modChampionObstacleManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModChampionObstacleManager>("Assets/Resources/Config/ModChampionObstacleManager.asset");
        _modStoreManager = AssetDatabase.LoadAssetAtPath<ModStoreManager>("Assets/Resources/Config/ModStoreManager.asset");
        _modGoodsManager = AssetDatabase.LoadAssetAtPath<ModGoodsManager>("Assets/Resources/Config/ModGoodsManager.asset");
        _modLadderGoalManager = AssetDatabase.LoadAssetAtPath<ModLadderGoalManager>("Assets/Resources/Config/ModLadderGoalManager.asset");
        _modTrainPlanManager = AssetDatabase.LoadAssetAtPath<ModTrainPlanManager>("Assets/Resources/Config/ModTrainPlanManager.asset");

        OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true)
            {
                { "Player", _modPlayerManager,    EditorIcons.Male},
                { "NPC", _modNPCManager,    EditorIcons.Female},
                { "Role", _modRoleManager,    EditorIcons.Female},
                { "Talent", _modTalentManager,    EditorIcons.Eject},
                { "Skill/Attack", _modTalentSkillManager,    EditorIcons.Eject},
                { "Skill/Effect", _modTalentSkillEffectManager,    EditorIcons.Eject},
                //{ "Skill/Buffer", _modTalentBufferManager,    EditorIcons.Eject},
                { "Team", _modTeamManager,    EditorIcons.Flag},
                //{ "TeamOpponent", _modTeamOpponentManager,    EditorIcons.DayCalendar},
                { "Scene", _modSceneManager,    EditorIcons.House},
                //{ "Dialog", _modDialogManager,    EditorIcons.Pen},
                { "Schedule", _modScheduleManager,    EditorIcons.Table},
                { "Champion/Champion", _modChampionManager,    EditorIcons.Crosshair},
                //{ "Champion/Buff", _modChampionBuffManager,    EditorIcons.Crosshair},
                { "Champion/Distribution", _modChampionDistributionManager,    EditorIcons.Crosshair},
                { "Champion/Obstacle", _modChampionObstacleManager,    EditorIcons.Crosshair},
                { "Store/Store", _modStoreManager, EditorIcons.Money },
                { "Store/Goods", _modGoodsManager, EditorIcons.Money},
            };

        //foreach (var item in _modChampionManager.Champions)
        //{
        //    item._hp._base = 500;
        //    item._hp._add = 50;
        //    item._ap._base = 100;
        //    item._ap._add = 10;
        //    item._ad._base = 100;
        //    item._ad._add = 10;
        //    item._def._base = 0.25f;
        //    item._def._add = 0;
        //    item._res._base = 0.25f;
        //    item._res._add = 0;
        //}

        //tree.Selection.OnSelectionChanged += OnSelectionChanged;

        return tree;
    }

    protected override void OnDestroy()
    {
        //切标签时刷新ModItemManager
        //if (CurrentDrawingTargets != null && CurrentDrawingTargets.Count > 0 && CurrentDrawingTargets[0] is ModItemManager)
        //{
        //    (CurrentDrawingTargets[0] as ModItemManager).OnDestory();
        //}

        _modTalentManager.Save();
        _modTalentSkillManager.Save();
        _modTalentSkillEffectManager.Save();
        _modTeamManager.Save();
        //_modTeamOpponentManager.Save();
        _modChampionDistributionManager.Save();
        _modChampionObstacleManager.Save();
        _modGoodsManager.Save();
        _modRoleManager.Save();
        _modNPCManager.Save();
        _modLadderGoalManager.Save();
        _modTrainPlanManager.Save();

        //foreach (var role in _modRoleManager._roles)
        //{
        //    for (int i = 0; i < role._baseAbility.Length; i++)
        //    {
        //        role._baseAbility[i] = role._baseAbility[i] - (role._level - 1) * (role._addAbilityPerLevel[i]);
        //    }

        //    EditorUtility.SetDirty(role);
        //}

        UnityEditor.EditorUtility.SetDirty(_modPlayerManager);
        UnityEditor.EditorUtility.SetDirty(_modNPCManager);
        UnityEditor.EditorUtility.SetDirty(_modRoleManager);
        UnityEditor.EditorUtility.SetDirty(_modTalentManager);
        //UnityEditor.EditorUtility.SetDirty(_modTalentBufferManager);
        UnityEditor.EditorUtility.SetDirty(_modTalentSkillManager);
        UnityEditor.EditorUtility.SetDirty(_modTalentSkillEffectManager);
        UnityEditor.EditorUtility.SetDirty(_modTeamManager);
        //UnityEditor.EditorUtility.SetDirty(_modTeamOpponentManager);
        //UnityEditor.EditorUtility.SetDirty(_modDialogManager);
        UnityEditor.EditorUtility.SetDirty(_modScheduleManager);
        UnityEditor.EditorUtility.SetDirty(_modChampionManager);
        //UnityEditor.EditorUtility.SetDirty(_modChampionBuffManager);
        UnityEditor.EditorUtility.SetDirty(_modSceneManager);
        UnityEditor.EditorUtility.SetDirty(_modChampionDistributionManager);
        UnityEditor.EditorUtility.SetDirty(_modChampionObstacleManager);
        UnityEditor.EditorUtility.SetDirty(_modStoreManager);
        UnityEditor.EditorUtility.SetDirty(_modGoodsManager);
        UnityEditor.EditorUtility.SetDirty(_modLadderGoalManager);
        UnityEditor.EditorUtility.SetDirty(_modTrainPlanManager);

        AssetDatabase.SaveAssets();

        base.OnDestroy();

        Resources.UnloadUnusedAssets();
        System.GC.Collect();
    }

    //参数1 为要查找的总路径， 参数2 保存路径
    public static void GetDirs(string dirPath, ref List<string> dirs)
    {
        foreach (string path in Directory.GetFiles(dirPath))
        {
            //获取所有文件夹中包含后缀为 .prefab 的路径
            if (System.IO.Path.GetExtension(path) == ".asset")
            {
                dirs.Add(path.Substring(path.IndexOf("Resources") + 10).Replace(".asset", "").Replace(Path.DirectorySeparatorChar, '/'));
            }
        }

        if (Directory.GetDirectories(dirPath).Length > 0)  //遍历所有文件夹
        {
            foreach (string path in Directory.GetDirectories(dirPath))
            {
                GetDirs(path, ref dirs);
            }
        }
    }
    protected void OnSelectionChanged()
    {
        //切标签时刷新ModItemManager
        //if (CurrentDrawingTargets != null && CurrentDrawingTargets.Count > 0 && CurrentDrawingTargets[0] is ModItemManager)
        //{
        //    (CurrentDrawingTargets[0] as ModItemManager).Save();
        //}
    }
}

#endif