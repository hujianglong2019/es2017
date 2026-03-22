using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;


namespace NodeCanvas.DialogueTrees{

	[Name("Say")]
	[Description("Make the selected Dialogue Actor talk. You can make the text more dynamic by using variable names in square brackets\ne.g. [myVarName] or [Global/myVarName]")]
	public class StatementNode : DTNode{

		[SerializeField]
		private Statement statement = new Statement("This is a dialogue text");

		public override bool requireActorSelection{ get {return true;} }

		protected override Status OnExecute(Component agent, IBlackboard bb){
			var tempStatement = statement.BlackboardReplace(bb);
			DialogueTree.RequestSubtitles( new SubtitlesRequestInfo(finalActor, tempStatement, OnStatementFinish) );
			return Status.Running;
		}

		void OnStatementFinish(){
			status = Status.Success;
			DLGTree.Continue();
		}

        public override string name
        {
            get
            {
#if UNITY_EDITOR
                if (statement._player)
                    return string.Format("<color=black>* {0} *</color>", "Player");

                CfgCareerNPC npc = ModCfgManager.GetCfgNPC(statement._npc);

                if (null == npc)
                {
                    if (string.IsNullOrEmpty(statement._replacedName))
                        return string.Format("<color=red>* {0} *</color>", "NULL");
                    else
                        return string.Format("<color=black>* {0} *</color>", LocalizationWindow.GetString(statement._replacedName));
                }
                else
                    return string.Format("<color=black>* {0} *</color>", LocalizationWindow.GetString(npc._roleData._name));
#else
                return base.name;
#endif

            }
        }

        ////////////////////////////////////////
        ///////////GUI AND EDITOR STUFF/////////
        ////////////////////////////////////////
#if UNITY_EDITOR

        protected override void OnNodeGUI(){
            var content = LocalizationWindow.GetString(statement.text);
            var displayText = content.Length > 30? content.Substring(0, 30) + "..." : content;
			GUILayout.Label("\"<i> " + displayText + "</i> \"");
		}

        protected override void OnNodeInspectorGUI() {

            base.OnNodeInspectorGUI();
            var areaStyle = new GUIStyle(GUI.skin.GetStyle("TextArea"));
            areaStyle.wordWrap = true;

            UnityEditor.EditorGUILayout.BeginHorizontal();
            UnityEditor.EditorGUILayout.PrefixLabel("Is Player");
            statement._player = GUILayout.Toggle(statement._player, "");
            UnityEditor.EditorGUILayout.EndHorizontal();
            if (!statement._player)
            {
                UnityEditor.EditorGUILayout.BeginHorizontal();
                UnityEditor.EditorGUILayout.PrefixLabel("NPC");

                CfgCareerNPC npc = ModCfgManager.GetCfgNPC(statement._npc);
                if (null == npc)
                    GUILayout.Label("Null");
                else
                    GUILayout.Label(LocalizationWindow.GetString(npc._roleData._name));

                GUILayout.Space(4);
                if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.X))
                {
                    statement._npc = 0;
                }
                if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                {
                    SelectNPCWindow itemWindow = SelectNPCWindow.OpenWindow((id) =>
                    {
                        statement._npc = id;
                    });
                }
                UnityEditor.EditorGUILayout.EndHorizontal();

                UnityEditor.EditorGUILayout.BeginHorizontal();
                UnityEditor.EditorGUILayout.PrefixLabel("Replaced Name");

                GUILayout.Label(LocalizationWindow.GetString(statement._replacedName));

                GUILayout.Space(4);
                if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.X))
                {
                    statement._replacedName = "";
                }
                if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
                {
                    LocalizationWindow.OpenWindow(statement._replacedName).Init((str) =>
                    {
                        statement._replacedName = str;
                    });
                    //LocalizationEditor.LocalizationEditor.AddWindow().Init((str) => {
                    //    statement.text = str;
                    //});
                }
                UnityEditor.EditorGUILayout.EndHorizontal();
            }

            //statement.text = UnityEditor.EditorGUILayout.TextArea(statement.text, areaStyle, GUILayout.Height(100));
            UnityEditor.EditorGUILayout.BeginHorizontal();
            UnityEditor.EditorGUILayout.PrefixLabel("Dialogue Text");
            statement.text = UnityEditor.EditorGUILayout.TextArea(statement.text, areaStyle, GUILayout.Height(100));
            string statementText = LocalizationWindow.GetString(statement.text);
            if (statementText.Length > 15) statementText = statementText.Substring(0, 15) + "...";
            GUILayout.Label(statementText);
            if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
            {
                LocalizationWindow.OpenWindow(statement.text).Init((str) =>
                {
                    statement.text = str;
                });
                //LocalizationEditor.LocalizationEditor.AddWindow().Init((str) => {
                //    statement.text = str;
                //});
            }
            UnityEditor.EditorGUILayout.EndHorizontal();

            statement.audio = UnityEditor.EditorGUILayout.ObjectField("Audio File", statement.audio, typeof(AudioClip), false)  as AudioClip;
			statement.meta = UnityEditor.EditorGUILayout.TextField("Metadata", statement.meta);
		}

#endif
    }
}