using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using System.IO;

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;

using NodeCanvas.DialogueTrees;
using ParadoxNotion.Design;

[CustomEditor(typeof(CfgChampionDistribution))]
public class CfgChampionDistributionEditor : OdinEditor
{
    [HideInInspector]
    public HelperMap map;

    protected override void OnEnable()
    {
        base.OnEnable();

        if (null != map)
            DestroyImmediate(map);

        map = Instantiate(Resources.Load<HelperMap>("Map"));
        Utility.SetParent(map.transform, null);
        map.Init(target as CfgChampionDistribution);
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if (null != map)
            DestroyImmediate(map.gameObject);

        map = null;
    }


    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (null != map)
            map.UpdateDistribution();
    }
}