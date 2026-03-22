using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerBagPanel : MonoBehaviour
{
    public UICareerBagItem _currentItem;
    public UIScrollViewLayoutGroup _scroll;
    public RectTransform _detail;
    public Text _name, _desc;
    public Button[] _tabs;
    public Text _textNoGood;
    public RectTransform _select;
    public UICareerTeamMemberSelect _teamMemberSelect;
    public Button _btnConfirm;

    private List<CfgCareerGoods> _goods;
    private int _currentIndex;
    private int _currentTabIndex;
    private uint _playerID;

    private void Awake()
    {
        _teamMemberSelect = Instantiate(Resources.Load<UICareerTeamMemberSelect>("UIPrefabs/Career/UICareerTeamMemberSelect"));
        _teamMemberSelect.transform.SetParent(transform);
        Utility.SetActive(_teamMemberSelect.gameObject, false);
        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickConfirm);

        for (int i=0;i<_tabs.Length;i++)
        {
            int index = i;
            _tabs[i].name = i.ToString();
            _tabs[i].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickTab(index); });
        }
    }

    public void Show()
    {
        Utility.SetActive(this.gameObject, true);
        Utility.SetActive(_btnConfirm.gameObject, false);
        OnClickTab(_currentTabIndex, false);
    }

    public void Hide()
    {
        Utility.SetActive(this.gameObject, false);
    }

    public void SelectIndex(int index)
    {
        _currentIndex = index;
        _scroll.Refresh();
        RectTransform item = _scroll.GetItem(index);
        if (item != null)
        {
            _currentItem = item.gameObject.GetComponent<UICareerBagItem>();
            _currentItem.Select(true);
        }
        ShowGood(_goods[_currentIndex]);
    }

    void ShowGood(CfgCareerGoods good)
    {
        _name.ShowText(good._name);

        string desc = XL.Game.Language.Language.Instance.GetText(good._description) + "\n";

        foreach (var effect in good._effect)
        {
            desc += EMCareerActionManager.GetActionDesc(effect) + "\n";
            string detail = EMCareerActionManager.GetActionDetailDesc(effect);
            if(!string.IsNullOrEmpty(detail))
            {
                desc += detail + "\n";
            }
        }

        _desc.ShowText(desc);

        Utility.SetActive(_btnConfirm.gameObject, good._useType != EMCareerGoodsUseType.CannotUse);
    }

    void OnClickTab(int tabIndex,bool anim = true)
    {
        _currentTabIndex = tabIndex;

        for (int i = 0; i < _tabs.Length; i++)
        {
            _tabs[i].interactable = true;
        }
        _tabs[tabIndex].interactable = false;


        Vector2 pos = _tabs[tabIndex].GetComponent<RectTransform>().anchoredPosition;
        if (anim)
            _select.DOAnchorPosX(pos.x, 0.2F);
        else _select.anchoredPosition = new Vector2(pos.x, _select.anchoredPosition.y);
  
        _goods = new List<CfgCareerGoods>();
        foreach (var good in GameManager.Instance._careerGame._bagItems)
        {
            CfgCareerGoods g = GameManager.Instance._careerGame._goodsManager.GetGoods(good.Key);
            if((int)g._type == tabIndex && good.Value > 0)
            {
                _goods.Add(g);
            }
        }
        _scroll.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(UpdateItem), _goods.Count);
        if (_goods.Count > 0)
        {
            SelectIndex(0);
            Utility.SetActive(_textNoGood.gameObject,false);
            Utility.SetActive(_detail.gameObject, true);
        }
        else
        {
            Utility.SetActive(_textNoGood.gameObject, true);
            Utility.SetActive(_detail.gameObject, false);
            Utility.SetActive(_btnConfirm.gameObject, false);
        }
            
    }

    bool UpdateItem(int index,GameObject item)
    {
        if(index>= _goods.Count)
            return false;
        item.GetComponent<UICareerBagItem>().Show(index, _goods[index], this);
        return true;
    }

    void OnClickConfirm()
    {
        CfgCareerGoods good = _goods[_currentIndex];
        if (good == null)
            return;

        if(good._useType == EMCareerGoodsUseType.ChoosePlayer)
        {
            _teamMemberSelect.OnSelect = OnSelectTeamMember;
            _teamMemberSelect.ShowTeamMember();
        }
        else if (good._useType == EMCareerGoodsUseType.Immediately)
        {
            OnSelectTeamMember(0);
        }      
    }

    void OnSelectTeamMember(uint id)
    {
        _teamMemberSelect.Hide();
        _playerID = id;
        List<UICareerDialogueCustom.DialogData> data = new List<UICareerDialogueCustom.DialogData>();

        UICareerDialogueCustom.DialogData dataItem = new UICareerDialogueCustom.DialogData();
        dataItem._content = "STRINGS.UI.CAREERUI.STOREBAG.CONFRIM_USE";
        dataItem._type = UICareerDialogueCustom.DialogDataType.MultipleChoice;
        dataItem._choices = new List<string>();
        dataItem._choices.Add(LanguageManager.Instance.GetText("STRINGS.WORD.CONFIRM"));
        dataItem._choices.Add(LanguageManager.Instance.GetText("STRINGS.WORD.CANCEL"));

        dataItem._choiceEffect = new List<UICareerDialogueCustom.DialogAction>();
        UICareerDialogueCustom.DialogAction action1 = new UICareerDialogueCustom.DialogAction();
        action1._type = UICareerDialogueCustom.DialogActionType.DoMethod;
        action1._method = new UICareerDialogueCustom.OnDialogComplete(OnConfirm_Use);
        dataItem._choiceEffect.Add(action1);

        UICareerDialogueCustom.DialogAction action2 = new UICareerDialogueCustom.DialogAction();
        action2._type = UICareerDialogueCustom.DialogActionType.DoMethod;
        action2._method = null;
        dataItem._choiceEffect.Add(action2);

        data.Add(dataItem);
        UICareerDialogueCustom.ShowTop(data, null);
    }

    void OnConfirm_Use(bool value)
    {
        CfgCareerGoods good = _goods[_currentIndex];
        if(GameManager.Instance._careerGame._bagItems[good._id] <=0 )
        {
            GameManager.Instance._careerGame._bagItems[good._id] = 0;
            OnClickTab(_currentTabIndex);
            return;
        }

        GameManager.Instance._careerGame._bagItems[good._id]--;
        if (good._useOnce)
            GameManager.Instance._careerGame.AddComsumedGoods(good._id);

        string desc = "";
        foreach (var e  in good._effect)
        {
            CfgCareerAction newAction = new CfgCareerAction();
            if (e._type == CareerActionType.NPCGetItem && _playerID == 0)
            {
                newAction._type = CareerActionType.GetItem;
                newAction._item = e._npcItem;
            }
            else if (e._type == CareerActionType.NPCGetItem && _playerID != 0)
            {
                newAction._type = CareerActionType.NPCGetItem;
                newAction._npcItem = e._npcItem;
                newAction._npcGetItem = _playerID;
            }
            else
            {
                newAction = e;
            }

            EMCareerActionManager.TakeAction(newAction);
            desc += EMCareerActionManager.GetActionDesc(newAction);
        }

        List<UICareerDialogueCustom.DialogData> data = new List<UICareerDialogueCustom.DialogData>();
        UICareerDialogueCustom.DialogData dataItem = new UICareerDialogueCustom.DialogData();
        dataItem._content = desc;
        dataItem._type = UICareerDialogueCustom.DialogDataType.Subtitles;
        data.Add(dataItem);
        UICareerDialogueCustom.ShowTop(data, UseEndCallBack);
    }

    void UseEndCallBack(bool value)
    {
        OnClickTab(_currentTabIndex);
    }

    void Update()
    {
        if (UIManager.Instance._UIListTop.Count > 0)
        {
            if (UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] != this)
            {
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.Return) && _btnConfirm.gameObject.activeSelf)
        {
            OnClickConfirm();
        }
    }
}
