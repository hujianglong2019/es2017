using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerNavRelation : MonoBehaviour
{
    public Text _name, _npcName, _npcDesc, _relationDesc;
    public Image _npcImage, _npcImageBG;
    public UIScrollViewLayoutGroup _npcs, _talents;

    protected List<uint> _relations = new List<uint>();
    protected CfgCareerNPC _currentNPC;
    protected int _currentNPCRelationLevel;

    //public int _testLevel;
    //[ContextMenu("Test")]
    //void Test()
    //{
    //    GameManager.Instance._careerGame._player.AddRelationLevel(_relations[_npcs.SelectedIndex]);
    //    ShowRelation();
    //}

    void ShowRelation()
    {
        if (_relations.Count <= 0)
            return;

        _currentNPC = GameManager.Instance._careerGame._npcManager.GetNpc(_relations[_npcs.SelectedIndex]);
        if (null == _currentNPC)
            return;

        _currentNPCRelationLevel = GameManager.Instance._careerGame._player.GetRelationLevel(_relations[_npcs.SelectedIndex]);

        _npcImage.sprite = _currentNPC._roleData._imageHalf;
        _npcImageBG.sprite = _currentNPC._roleData._imageHalf;

        if (_currentNPCRelationLevel > 0)
        {
            _name.ShowText(XL.Game.Language.Language.Instance.GetText(_currentNPC._relationTag));
            _npcName.ShowText(XL.Game.Language.Language.Instance.GetText(_currentNPC._roleData._nickName));

            //_npcDesc.ShowText(XL.Game.Language.Language.Instance.GetText(_currentNPC._roleData._desc));
            //if (_currentNPC._relationText.Count == 0)
            //    _relationDesc.ShowText("");
            //else if (_currentNPCRelationLevel <= _currentNPC._relationText.Count)
            //    _relationDesc.ShowText(XL.Game.Language.Language.Instance.GetText(_currentNPC._relationText[_currentNPCRelationLevel - 1]));
            //else
            //    _relationDesc.ShowText(XL.Game.Language.Language.Instance.GetText(_currentNPC._relationText[_currentNPC._relationText.Count - 1]));

            _npcImage.color = Color.white;
        }
        else
        {
            _name.ShowText("???");
            _npcName.ShowText("???");
            _npcDesc.ShowText("???");
            _relationDesc.ShowText(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.RELATION.STRANGER"));

            _npcImage.color = new Color(0, 0, 0, 0.5f);
        }

        _talents.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTalentItemUpdate), _currentNPC._relationTalent.Count);
    }

    bool OnRelationItemUpdate(int index, GameObject item)
    {
        if (index >= _relations.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UICareerNavRelationItem>().Show(_relations[index]);

        return true;
    }

    bool OnTalentItemUpdate(int index, GameObject item)
    {
        if (index >= _currentNPC._relationTalent.Count)
            return false;

        if (_currentNPC._relationTalent[index]._level > _currentNPCRelationLevel)
        {
            item.SetActive(false);
            return false;
        }

        item.GetComponent<UICareerNavRelationTalentItem>().Show(_currentNPC._relationTalent[index], _currentNPCRelationLevel);

        return true;
    }

    public void OnNPCSelected(GameObject item)
    {
        int index = int.Parse(item.name);
        if(index < _relations.Count)
        {
            _npcs.SelectedIndex = index;
            ShowRelation();
        }
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }

    public void Show(int index = 0)
    {
        _relations = new List<uint>();
        foreach (var npc in GameManager.Instance._careerGame._npcManager.NPCs)
        {
            int RelationLevel = GameManager.Instance._careerGame._player.GetRelationLevel(npc.ID);

            if (!string.IsNullOrEmpty(npc._relationTag) && RelationLevel>0)
                _relations.Add(npc.ID);
        }

        if (_relations.Count<=0)
        {
            this.GetComponent<CanvasGroup>().alpha = 0F;
            return;
        }

        _npcs.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnRelationItemUpdate), _relations.Count);
        _npcs.SelectedIndex = index;

        ShowRelation();

        Utility.SetActive(gameObject, true);
        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
    }

    public void ShowByID(uint npcID)
    {
        int index = 0;
        for(int i = 0; i < _relations.Count; i ++)
        {
            if(_relations[i] == npcID)
            {
                index = i;
                break;
            }
        }

        Show(index);
    }
}
