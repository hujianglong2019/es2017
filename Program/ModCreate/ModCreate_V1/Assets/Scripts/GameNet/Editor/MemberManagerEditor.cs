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
    [CustomEditor(typeof(MemberManager))]
    public class MemberManagerEditor : OdinEditor
    {
        MemberManager _manager;

        protected override void OnEnable()
        {
            base.OnEnable();
            _manager = target as MemberManager;
        }

        public override void OnInspectorGUI()
        {
            Check();
            base.OnInspectorGUI();
        }

        protected void Check()
        {
            for (int i = 0; i < _manager._members.Count; i++)
            {
                if (_manager._members[i].id == 0)
                {
                    uint id = _manager.GetNextID();
                    _manager._members[i].id = id;
                }
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}
