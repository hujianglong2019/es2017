using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerNPCAppointment : MonoBehaviour
{
    public RectTransform _rect;
    public Text _name;
    public Text _relation;
    public UIScrollViewLayoutGroup _itemsGroup;
    public List<string> _talksWord;

    [HideInInspector]
    public uint npc;

    private CfgCareerNPC _cfgNPC;
    private Action _callback;

    public void Show(Action callback)
    {
        _callback = callback;

        this.GetComponent<RectTransform>().anchoredPosition = new Vector2(307-600,-14);
        this.GetComponent<RectTransform>().DOAnchorPos(new Vector2(307, -14), 1F).OnComplete(new TweenCallback(ShowEnd));

        _cfgNPC = GameManager.Instance._careerGame._npcManager.GetNpc(npc);

        _name.text = XL.Game.Language.Language.Instance.GetText(_cfgNPC._roleData._nickName);
        _relation.text = GameManager.Instance._careerGame._player.GetRelationLevel(npc).ToString();

        string[] contents = new string[3]
        {
            "(*^_^*)",
            "嗨！今天有安排吗？",
            "有空的话要不要见个面？"
        };

        if (_talksWord==null || _talksWord.Count == 0)
        {
            _talksWord = new List<string>();
            for (int i = 0; i < contents.Length; i++)
            {
                _talksWord.Add(contents[i]);
            }
        }
        gameObject.SetActive(true);
        _itemsGroup.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTalksUpdate), _talksWord.Count);
       
    }

    void ShowEnd()
    {
        if (_callback != null)
            _callback();
    }

    bool OnTalksUpdate(int index,GameObject item)
    {
        if (index >= _talksWord.Count)
            return false;

        item.transform.Find("Icon").GetComponent<Image>().sprite = _cfgNPC._roleData._imageHead;
        item.transform.Find("Text").GetComponent<Text>().text = UICareerDialogue.GetPatternText(_talksWord[index]);
        return true;
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }
}
