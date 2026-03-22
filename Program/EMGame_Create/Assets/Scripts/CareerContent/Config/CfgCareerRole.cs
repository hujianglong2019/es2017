using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
#endif

[CreateAssetMenu(fileName = "Role.asset", menuName = "Config/Create Role")]
[Serializable]
public class CfgCareerRole : ScriptableObject
{
#if UNITY_EDITOR
    [LabelText("ID 不可重复")]
#endif
    public uint ID;

#if UNITY_EDITOR
    [LabelText("姓名")]
    [SelectLocalization]
#endif
    public string _name;

#if UNITY_EDITOR
    [LabelText("比赛ID")]
    [SelectLocalization]
#endif
    public string _nickName;

#if UNITY_EDITOR
    [FoldoutGroup("Base")]
    [LabelText("头像（256）")]
#endif
    public Sprite _imageHead;
#if UNITY_EDITOR
    [FoldoutGroup("Base")]
    [LabelText("半身像（1024）")]
#endif
    public Sprite _imageHalf;

#if UNITY_EDITOR
    [FoldoutGroup("Base")]
    [LabelText("场景互动头像")]
#endif
    public Sprite _imageInteractionIcon;


#if UNITY_EDITOR
    [FoldoutGroup("选手能力（不是选手不用填写）")]
    [LabelText("场上位置")]
#endif
    public EMGamePositionMoba _position;

#if UNITY_EDITOR
    [FoldoutGroup("选手能力（不是选手不用填写）")]
    [LabelText("能力等级")]
#endif
    public int _level = 1;

#if UNITY_EDITOR
    [FoldoutGroup("选手能力（不是选手不用填写）")]
    [LabelText("初始比赛能力")]
    [RoleAbility]
#endif
    public float[] _baseAbility = new float[5];

#if UNITY_EDITOR
    [FoldoutGroup("选手能力（不是选手不用填写）")]
    [LabelText("比赛能力每级成长")]
    [RoleAbilityGrowth]
#endif
    public float[] _addAbilityPerLevel = new float[5];

#if UNITY_EDITOR
    [FoldoutGroup("选手能力（不是选手不用填写）")]
    [CustomValueDrawer("DrawAbility")]
#endif
    [NonSerialized]
    private int _ability;

#if UNITY_EDITOR
    [FoldoutGroup("选手能力（不是选手不用填写）")]
    [LabelText("精神上限（初始，每级成长）")]
    [IncrementalValue]
#endif
    public IncrementalValue _spirit = new IncrementalValue() { _base = 50, _add = 1 };
#if UNITY_EDITOR
    [FoldoutGroup("选手能力（不是选手不用填写）")]
    [LabelText("压力上限（初始，每级成长）")]
    [IncrementalValue]
#endif
    public IncrementalValue _stress = new IncrementalValue() { _base = 50, _add = 1 };
#if UNITY_EDITOR
    [FoldoutGroup("选手能力（不是选手不用填写）")]
    [LabelText("英雄技巧个数上限（只有主角有效）")]
#endif
    public float _skillLimit = 100;
#if UNITY_EDITOR
    [FoldoutGroup("选手能力（不是选手不用填写）")]
    [LabelText("英雄技巧（选手英雄池）")]
#endif
    public CfgCareerRoleHeroSkill[] _skills;

#if UNITY_EDITOR
    [FoldoutGroup("选手能力（不是选手不用填写）")]
    [LabelText("比赛天赋（文件引用）")]
#endif
    public List<CfgCareerTalent> _talents;

    public CfgCareerRole Clone()
    {
        return (CfgCareerRole)this.MemberwiseClone();
    }

    void OnImageChange()
    {
#if UNITY_EDITOR
        if (null != _imageHalf)
        {
            string path = AssetDatabase.GetAssetPath(_imageHalf);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            TextureImporterSettings setting = new TextureImporterSettings();
            importer.ReadTextureSettings(setting);
            setting.spritePivot = new Vector2(0.5f, 0);
            importer.SetTextureSettings(setting);

            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();
            AssetDatabase.ImportAsset(path);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
#endif
    }

    int DrawAbility(int value, GUIContent label)
    {
#if UNITY_EDITOR
        GUILayout.Label("  选手当前等级能力");
        GUILayout.Label("  单杀：" + (_baseAbility[0] + (_level > 0 ? (_level - 1) * _addAbilityPerLevel[0] : 0)).ToString());
        GUILayout.Label("  团战：" + (_baseAbility[1] + (_level > 0 ? (_level - 1) * _addAbilityPerLevel[1] : 0)).ToString());
        GUILayout.Label("  Farm:" + (_baseAbility[2] + (_level > 0 ? (_level - 1) * _addAbilityPerLevel[2] : 0)).ToString());
        GUILayout.Label("  意识：" + (_baseAbility[3] + (_level > 0 ? (_level - 1) * _addAbilityPerLevel[3] : 0)).ToString());
        GUILayout.Label("  判断：" + (_baseAbility[4] + (_level > 0 ? (_level - 1) * _addAbilityPerLevel[4] : 0)).ToString());
#endif
        return 0;
    }
}

[Serializable]
public class CfgCareerRoleHeroSkill
{

#if UNITY_EDITOR
    [LabelText("通用")]
#endif
    public bool _isCommon;

#if UNITY_EDITOR
    [ShowIf("_isCommon")]
    [LabelText("通用类型")]
#endif
    public EMCharacter _character = EMCharacter.Fighters;

    //public EMMobaSkillType _type;
#if UNITY_EDITOR
    [HideIf("_isCommon")]
    [LabelText("特定英雄")]
    [SelectChampion]
#endif
    public uint _hero = 1;

#if UNITY_EDITOR
    [CustomValueDrawer("DrawLevel")]
    [LabelText("熟练度")]
#endif
    public int _level = 1;

#if UNITY_EDITOR
    [LabelText("英雄技巧（文件引用）")]
#endif
    public CfgCareerTalent _skillBase;

#if UNITY_EDITOR
    [LabelText("英雄技巧效果（文件引用）")]
#endif
    public CfgCareerTalent _skillEffect;


#if UNITY_EDITOR
    int DrawType(int value, GUIContent label)
    {
        SirenixEditorGUI.BeginIndentedHorizontal();

        var hideLabel = label == null;
        if (hideLabel == false)
        {
            GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 4).ExpandWidth(false));
        }
        else
        {
            GUILayout.Space(5);
        }

        List<int> indexs = new List<int>();
        List<string> names = new List<string>();

        List<EMCharacter> characters = new List<EMCharacter>();

        if (_isCommon)
            characters.Add(_character);
        else
        {
            CfgChampionNew cfg = ModCfgManager.GetCfgChampion(_hero);
            foreach (var role in cfg._role)
            {
                characters.Add(role._role);
            }
        }

        foreach (var character in characters)
        {
            switch(character)
            {
                case EMCharacter.Assassin:
                    AddCharacter(ref indexs, ref names, new int[] { 101, 102, 103, 104 }, new string[] { "突进·重击", "突进·致命打击", "突进·猛袭", "突进·凶猛" });
                    break;
                case EMCharacter.Master:
                    AddCharacter(ref indexs, ref names, new int[] { 101, 102, 103, 104, 201, 202, 203, 204, 205 }, new string[] { "突进·重击", "突进·致命打击", "突进·猛袭", "突进·凶猛","远程消耗·乱箭","远程消耗·齐发","远程消耗·精准射击","远程消耗·致命射击","远程消耗·冷箭" });
                    break;
                case EMCharacter.Shooter:
                    AddCharacter(ref indexs, ref names, new int[] { 201, 202, 203, 204, 205 }, new string[] { "远程消耗·乱箭", "远程消耗·齐发", "远程消耗·精准射击", "远程消耗·致命射击", "远程消耗·冷箭" });
                    break;
                case EMCharacter.Fighters:
                case EMCharacter.Tank:
                    AddCharacter(ref indexs, ref names, new int[] { 301, 302, 303, 304 }, new string[] { "近身·迎面痛击", "近身·重袭", "近身·蛮横", "近身·恶霸" });
                    break;
                case EMCharacter.Support:
                    AddCharacter(ref indexs, ref names, new int[] { 401, 402, 403, 404 }, new string[] { "支援·默默支持","支援·攻击专注","支援·团队输出","支援·团队屏障" });
                    break;
                case EMCharacter.NONE:
                    AddCharacter(ref indexs, ref names, new int[] { 1, 2, 3, 4, 5 }, new string[] { "普通·骚扰敌方", "普通·主动干扰", "普通·当面干扰", "普通·持续骚扰", "普通·不断干扰" });
                    break;
            }
        }

        int index = 0;
        int[] values = indexs.ToArray();
        for (int i = 0; i < values.Length; i++)
        {
            if(values[i] == (int)value)
            {
                index = i;
                break;
            }
        }

        index = EditorGUILayout.Popup(index, names.ToArray());

        SirenixEditorGUI.EndIndentedHorizontal();

        return indexs[index];
    }

    void AddCharacter(ref List<int> indexs, ref List<string> names, int[] index, string[] name)
    {
        foreach (var i in index)
        {
            if (!indexs.Contains(i))
                indexs.Add(i);
        }

        foreach (var n in name)
        {
            if (!names.Contains(n))
                names.Add(n);
        }
    }

    int DrawLevel(int value, GUIContent label)
    {
        SirenixEditorGUI.BeginIndentedHorizontal();

        var hideLabel = label == null;
        if (hideLabel == false)
        {
            GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 4).ExpandWidth(false));
        }
        else
        {
            GUILayout.Space(5);
        }

        int[] indexs;
        string[] names;

        if(_isCommon)
        {
            indexs = new int[3] { 1, 2, 3};
            names = new string[3] { "普通职业", "职业高手", "职业顶级"};
        }
        else
        {
            indexs = new int[5] { 1, 2, 3, 4, 5 };
            names = new string[5] { "普通职业", "职业高手", "职业顶级", "王者级", "传奇级" };
        }

        int index = 0;
        for (int i = 0; i < indexs.Length; i++)
        {
            if (indexs[i] == (int)value)
            {
                index = i;
                break;
            }
        }

        index = EditorGUILayout.Popup(index, names);

        SirenixEditorGUI.EndIndentedHorizontal();

        return indexs[index];
    }
#endif
}

[Serializable]
public class CfgCareerRoleHeroUnderstand
{
#if UNITY_EDITOR
    [LabelText("通用")]
#endif
    public bool _isCommon;

#if UNITY_EDITOR
    [ShowIf("_isCommon")]
    [LabelText("通用类型")]
#endif
    public EMCharacter _character = EMCharacter.Fighters;

#if UNITY_EDITOR
    [HideIf("_isCommon")]
    [LabelText("特定英雄")]
    [SelectChampion]
#endif
    public uint _hero = 1;
}