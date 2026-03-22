using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NodeCanvas.DialogueTrees;
using Spine.Unity;

public class EMCareerNPCRender : MonoBehaviour
{
    //public SkeletonAnimation _animation;

    public uint Id
    {
        private set;
        get;
    }

    private CfgCareerNPC _cfgNPC;

    private GameObject _prefab;

    public void Init()
    {
        Transform prefab = transform.Find("Prefab");
        if (null != prefab)
            Destroy(prefab.gameObject);

        _prefab = null;
    }

    //public void OnMouseDown()
    //{
    //    if (EMCareerGameRender.Instance._stop || null == EMCareerGameRender.Instance._nearestNPC || EMCareerGameRender.Instance._nearestNPC.Id != Id)
    //        return;

    //    OnInteract();
    //}

    public void SetID(uint id)
    {
        Id = id;
    }

    public void ShowNPC(uint id)
    {
        Id = id; 
        _cfgNPC = GameManager.Instance._careerGame._npcManager.GetNpc(id);

        if(null != _prefab)
        {
            Destroy(_prefab);
        }

        //if(null != _cfgNPC._roleData._prefab)
        //{
        //    _prefab = Instantiate(_cfgNPC._roleData._prefab);
        //    _prefab.name = "Prefab";
        //    Utility.SetParent(_prefab.transform, transform);
        //}
        //else
        //{
        //    _prefab = Instantiate(EMCareerGameRender.Instance._defaultNPCPrefab);
        //    _prefab.name = "Prefab";
        //    Utility.SetParent(_prefab.transform, transform);
        //}

        //_prefab.AddComponent<EMCareerNPCRenderCollider>().Init(this);

        //TODO load animation
        //#if UNITY_EDITOR
        //        _animation.skeletonDataAsset = UnityEditor.AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/SpineExamples/Spine/Hero/hero-mesh_SkeletonData.asset");
        //        _animation.Initialize(true);
        //        _animation.state.SetAnimation(0, "Idle", true);
        //#endif

        gameObject.SetActive(true);
    }

    public virtual string GetInteractText()
    {
        _cfgNPC = GameManager.Instance._careerGame._npcManager.GetNpc(Id);
        if (null != _cfgNPC)
            return XL.Game.Language.Language.Instance.GetText(_cfgNPC._roleData._nickName);
        else
        {
            SceneElement item = gameObject.GetComponent<SceneElement>();
            if (null != item)
            {
                if(!string.IsNullOrEmpty(item._interactStr))
                    return XL.Game.Language.Language.Instance.GetText(item._interactStr);
            }
        }
        return XL.Game.Language.Language.Instance.GetText("STRINGS.WORD.INTERACT");
    }

    #region Talk
    void OnTalkToPlayer(DialogueTree dialog)
    {
        ModDialogManager.StartDialogue(dialog, "", OnTalkEnd);
        //(UIManager.Instance.GetTargetUI(UINameID.Dialogue) as UIDialogue)._dialogueTreeController.graph.OnFinish += OnTalkEnd;
    }

    void OnTalkEnd(bool end)
    {
        if(gameObject.activeSelf)
            EMCareerGameRender.Instance._nearestNPC = this;

        //初次见面的NPC好感等级会提升到1
        //if(Id > 0)
        //{
        //    if(null != _cfgNPC && !string.IsNullOrEmpty(_cfgNPC._tag))
        //    {
        //        if(GameManager.Instance._careerGame._player.GetRelationLevel(Id) == 0)
        //        {
        //            CfgCareerAction action = new CfgCareerAction() { _type = CareerActionType.GetItem, _item = new CfgCareerItem() {
        //                _type = CareerItemType.RelationLevel, _npcRelationLevel = Id, _itemCount = 1 } };
        //            EMCareerActionManager.TakeAction(action);
        //            UICareerDialogueCustom.Show(new List<UICareerDialogueCustom.DialogData>() { new UICareerDialogueCustom.DialogData() {
        //            _npc = Id, _content = EMCareerActionManager.GetActionDesc(action)} }, null);
        //        }
        //    }
        //}
    }

    public virtual void OnInteract()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerInteractHint, UIManager.CanvasType.normal);

        //刷新跟npc对话的任务
        //AppManager.Instance.game.TaskManager.AddRequirement(CfgRequirementType.TalkToFixedNPC, _npcConfigID, 1);

        DialogueTree dialog = GameManager.Instance._careerGame.GetCareerNPCDialogue(Id);
        if (dialog != null)
        {
            OnTalkToPlayer(dialog);
        }
        else
        {
            SceneElement item = gameObject.GetComponent<SceneElement>();
            if (null != item)
                OnTalkToPlayer(item._dTree);
        }
    }
    #endregion
}
