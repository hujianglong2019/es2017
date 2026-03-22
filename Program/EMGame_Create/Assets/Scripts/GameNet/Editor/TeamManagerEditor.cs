using System;
using UnityEditor;
using UnityEngine;

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;

using NodeCanvas.DialogueTrees;
using ParadoxNotion.Design;


namespace GameNet.Editor
{
    [CustomEditor(typeof(TeamManager))]
    public class TeamManagerEditor : OdinEditor
    {
        TeamManager _manager;

        protected override void OnEnable()
        {
            base.OnEnable();
            _manager = target as TeamManager;
        }

        public override void OnInspectorGUI()
        {
            Check();
            base.OnInspectorGUI();
        }

        protected void Check()
        {
            for (int i = 0; i < _manager._teams.Count; i++)
            {
                if (_manager._teams[i].id == 0)
                {
                    uint id = _manager.GetNextID();
                    _manager._teams[i].id = id;
                }
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}
