using NodeCanvas.Framework;
using ParadoxNotion;
using ParadoxNotion.Design;
using UnityEngine;


namespace NodeCanvas.DialogueTrees{

	/// <summary>
	/// Base class for DialogueTree nodes that can live within a DialogueTree Graph.
	/// </summary>
	abstract public class DTNode : Node {

		[SerializeField]
		private string _actorName = DialogueTree.INSTIGATOR_NAME;
		[SerializeField]
		private string _actorParameterID;

        //[HideInInspector]
        //public bool _player;
        //[HideInInspector]
        //public uint _npc;

		public override string name{
			get
			{
				if (requireActorSelection){
					if (DLGTree.definedActorParameterNames.Contains(actorName)){
						return string.Format("{0}", actorName);
					}
					return string.Format("<color=#d63e3e>* {0} *</color>", _actorName);
				}
				return base.name;
			}
		}

		virtual public bool requireActorSelection{get {return true; }}
		public override int maxInConnections{ get{return -1;} }
		public override int maxOutConnections{ get{return 1;} }
		sealed public override System.Type outConnectionType{ get{return typeof(DTConnection);} }
		sealed public override bool allowAsPrime {get{return true;}}
		sealed public override Alignment2x2 commentsAlignment{ get{return Alignment2x2.Right;}}
		sealed public override Alignment2x2 iconAlignment{ get{return Alignment2x2.Bottom;}}

		protected DialogueTree DLGTree{
			get{return (DialogueTree)graph;}
		}

		///The key name actor parameter to be used for this node
		protected string actorName{
			get
			{
				var result = DLGTree.GetParameterByID(_actorParameterID);
				return result != null? result.name : _actorName;
			}
			set
			{
				if (_actorName != value && !string.IsNullOrEmpty(value)){
					_actorName = value;
					var param = DLGTree.GetParameterByName(value);
					_actorParameterID = param != null? param.ID : null;
				}
			}
		}

		///The DialogueActor that will execute the node
		protected IDialogueActor finalActor{
			get
			{
				var result = DLGTree.GetActorReferenceByID(_actorParameterID);
				return result != null? result : DLGTree.GetActorReferenceByName(_actorName);
			}
		}


		////////////////////////////////////////
		///////////GUI AND EDITOR STUFF/////////
		////////////////////////////////////////
		#if UNITY_EDITOR

		protected override void OnNodeInspectorGUI(){
			if (requireActorSelection){
				GUI.backgroundColor = EditorUtils.lightBlue;
				actorName = EditorUtils.StringPopup(actorName, DLGTree.definedActorParameterNames, false, false);
				GUI.backgroundColor = Color.white;
			}


            //UnityEditor.EditorGUILayout.BeginHorizontal();
            //UnityEditor.EditorGUILayout.PrefixLabel("Is Player");
            //_player = GUILayout.Toggle(_player, "");
            //UnityEditor.EditorGUILayout.EndHorizontal();
            //if (!_player)
            //{
            //    UnityEditor.EditorGUILayout.BeginHorizontal();
            //    UnityEditor.EditorGUILayout.PrefixLabel("NPC");

            //    CfgCareerNPC npc = ModCfgManager.GetCfgNPC(_npc);
            //    if (null == npc)
            //        GUILayout.Label("Null");
            //    else
            //        GUILayout.Label(LocalizationWindow.GetString(npc._name));

            //    GUILayout.Space(4);
            //    if (Sirenix.Utilities.Editor.SirenixEditorGUI.IconButton(Sirenix.Utilities.Editor.EditorIcons.SettingsCog))
            //    {
            //        ModNPCSelectWindow itemWindow = ModNPCSelectWindow.OpenWindow((id) =>
            //        {
            //            _npc = id;
            //        });
            //    }
            //    UnityEditor.EditorGUILayout.EndHorizontal();
            //}

			base.OnNodeInspectorGUI();
		}

		protected override UnityEditor.GenericMenu OnContextMenu(UnityEditor.GenericMenu menu){
			menu.AddItem(new GUIContent("Breakpoint"), isBreakpoint, ()=>{ isBreakpoint = !isBreakpoint; });
			return menu;
		}
		
		#endif
	}
}