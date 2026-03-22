using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NodeCanvas.DialogueTrees;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

public class SceneElement : MonoBehaviour
{

#if UNITY_EDITOR
    [FoldoutGroup("主界面互动显示")]
    [SelectLocalization]
#endif
    public string _name;

#if UNITY_EDITOR
    [FoldoutGroup("主界面互动显示")]
#endif
    public Sprite _icon;

#if UNITY_EDITOR
    [FoldoutGroup("主界面互动显示")]
#endif
    public bool _isItem;


    public bool _isAccess;

#if UNITY_EDITOR
    [ShowIf("_isAccess")]
    [SelectScene]
#endif
    public uint _toScene;
#if UNITY_EDITOR
    [HideIf("_isAccess")]
#endif
    public DialogueTree _dTree;
#if UNITY_EDITOR
    [HideIf("_isAccess")]
    [SelectLocalization]
#endif
    public string _interactStr;

    public List<CfgCareerCondition> _conditions;

}
