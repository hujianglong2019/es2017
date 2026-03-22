using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;


namespace NodeCanvas.DialogueTrees{

	[Name("Say")]
	[Description("Make the selected Dialogue Actor talk. You can make the text more dynamic by using variable names in square brackets\ne.g. [myVarName] or [Global/myVarName]")]
	public class StatementNode : DTNode{

		[SerializeField]
        public Statement statement = new Statement("This is a dialogue text");

		public override bool requireActorSelection{ get {return true;} }

		protected override Status OnExecute(Component agent, IBlackboard bb){
			//var tempStatement = statement.BlackboardReplace(bb);
			DialogueTree.RequestSubtitles( new SubtitlesRequestInfo(finalActor, statement, OnStatementFinish) );
			return Status.Running;
		}

		void OnStatementFinish(){
			status = Status.Success;
			DLGTree.Continue();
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

            //statement.text = UnityEditor.EditorGUILayout.TextArea(statement.text, areaStyle, GUILayout.Height(100));
            UnityEditor.EditorGUILayout.BeginHorizontal();
            UnityEditor.EditorGUILayout.PrefixLabel("Dialogue Text");
            string statementText = LocalizationWindow.GetString(statement.text);
            if(statementText.Length > 15) statementText = statementText.Substring(0, 15) + "...";
            GUILayout.Label(statementText);
            //if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
            //{
                //LocalizationWindow.OpenWindow(statement.text).Init((str) => {
                //    statement.text = str;
                //});
                //LocalizationEditor.LocalizationEditor.AddWindow().Init((str) => {
                //    statement.text = str;
                //});
            //}
            UnityEditor.EditorGUILayout.EndHorizontal();

            statement.audio = UnityEditor.EditorGUILayout.ObjectField("Audio File", statement.audio, typeof(AudioClip), false)  as AudioClip;
			statement.meta = UnityEditor.EditorGUILayout.TextField("Metadata", statement.meta);
		}

#endif
    }
}