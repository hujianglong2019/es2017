using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentItemEndorsement : UIEmailContentItem
{
    public Text _description;
    public Text _title2;
    public UIScrollView2 _endorsementItem;

    private List<EMTeamMember> _teamMembers;
    private int _pageNumber;
    private int _pageMax;

    public List<UITeamMemberHead> _playerHeadList;
    public Button _btnNext;
    public Button _btnLast;
    public Text _page;

    protected EMTeamMember _currentTeamMember;
    protected int _playerId;
    protected List<PeripheralProductData> _productDatas;
    protected bool _productSelected;
    protected int playerIndex;
    private bool _firstInSelect = true;

    void Awake()
    {
        _endorsementItem.Init(new UIScrollView2.ItemUpdateDeleget(OnEndorsementItem));
        _btnNext.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnPlayerNext);
        _btnLast.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnPlayerLast);

        for (int i = 0; i < _playerHeadList.Count; i++)
        {
            _playerHeadList[i].name = i.ToString();
            EventTriggerListener.Get(_playerHeadList[i].gameObject).onClick = OnClickPlayer;
        }
    }

    void OnPlayerNext()
    {
        if (_pageNumber < _pageMax - 1)
        {
            _pageNumber++;
            ShowPage();
            ShowPlayer();
        }
    }

    void OnPlayerLast()
    {
        if (_pageNumber > 0)
        {
            _pageNumber--;
            ShowPage();
            ShowPlayer();
        }
    }

    void OnClickPlayer(GameObject obj)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        int index = int.Parse(obj.name);
        playerIndex = _pageNumber * _playerHeadList.Count + index;
        _currentTeamMember = _teamMembers[playerIndex];
        foreach (var p in _playerHeadList)
        {
            p.Selected(false);
        }
        _playerHeadList[index].Selected(true);
        if (_firstInSelect)
            _firstInSelect = false;
        else if(!_firstInSelect && !_productSelected)
            UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, GameManager.Instance._game.GetPlayerTeam()._data.members[playerIndex]);
    }

    void ShowPage()
    {
        _pageMax = _teamMembers.Count / _playerHeadList.Count;
        if (_teamMembers.Count % _playerHeadList.Count > 0)
            _pageMax += 1;
        _page.text = (_pageNumber + 1).ToString() + "/" + _pageMax.ToString();

        if (_pageNumber == 0)
        {
            _btnLast.interactable = false;
        }
        else
        {
            _btnLast.interactable = true;
        }

        if (_pageNumber < _pageMax - 1)
        {
            _btnNext.interactable = true;
        }
        else
        {
            _btnNext.interactable = false;
        }
    }

    void ShowPlayer()
    {
        for (int i = 0; i < _playerHeadList.Count; i++)
        {
            int index = _pageNumber * _playerHeadList.Count + i;
            if (index < _teamMembers.Count)
            {
                _playerHeadList[i].Show(_teamMembers[_pageNumber * _playerHeadList.Count + i]);
                _playerHeadList[i].gameObject.SetActive(true);
            }
            else
            {
                _playerHeadList[i].gameObject.SetActive(false);
            }
        }

        OnClickPlayer(_playerHeadList[0].gameObject);
    }

    bool OnEndorsementItem(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (_productDatas == null)
            return false;

        if (index >= _productDatas.Count)
            return false;

        item.gameObject.name = index.ToString();

        item.GetComponent<Button>().onClick.RemoveAllListeners();
        if (_productSelected)
        {
            item.GetComponent<Button>().interactable = false;
        }
        else
        {
            item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickEndorsementItem(item); });
            item.GetComponent<Button>().interactable = true;
        }

        item.GetComponent<UIEmailContentItemEndorsementItem>().Show(_productDatas[index]);
        return true;
    }

    void OnClickEndorsementItem(GameObject item)
    {
        int index = int.Parse(item.name);
        _endorsementItem.SelectedIndex = index;
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);

        _productDatas = _data.data as List<PeripheralProductData>;
       
        _pageNumber = 0;
        _teamMembers = GameManager.Instance._game.GetPlayerClub().GetAllMember();

        ShowPage();
        ShowPlayer();
        _description.text = Language.Instance.GetText(_data.content);
        _title2.text = Language.Instance.GetText("STRINGS.UI.BUSINESS.CHOOSEENDORSEMENTPLAYER");
        _productSelected = false;
        int selectIndex = 0;
        for (int i = 0; i < _productDatas.Count; i++)
        {
            if (_productDatas[i].selected)
            {
                _confirm.interactable = false;
                _confirmShineBG.SetActive(false);
                selectIndex = i;
                _productSelected = true;
                break;
            }
        }

        _endorsementItem.Reload(_productDatas.Count);
        _endorsementItem.SelectedIndex = selectIndex;


        if(_productSelected)
        {
            _btnLast.gameObject.SetActive(false);
            _btnNext.gameObject.SetActive(false);
            _page.gameObject.SetActive(false);

            for(int i=1;i< _playerHeadList.Count;i++)
            {
                _playerHeadList[i].gameObject.SetActive(false);
            }
                
            _playerHeadList[0].Show(GameManager.Instance._game.GetTeamMember(_productDatas[selectIndex].teamMemberId));
            _playerHeadList[0].Selected(true);
            UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _productDatas[selectIndex].teamMemberId);
            _productDatas.Sort((x, y) => x.selected.CompareTo(y.selected));
            _productDatas.RemoveRange(0, _productDatas.Count - 1);
                
            _endorsementItem.Reload(_productDatas.Count);
            EventTriggerListener.Get(_playerHeadList[0].gameObject).onClick = null;
        }

        else
        {
            _btnLast.gameObject.SetActive(true);
            _btnNext.gameObject.SetActive(true);
            _page.gameObject.SetActive(true);

            for (int i = 1; i < _playerHeadList.Count; i++)
            {
                _playerHeadList[i].gameObject.SetActive(true);
            }

            EventTriggerListener.Get(_playerHeadList[0].gameObject).onClick = OnClickPlayer;
        }
    }

    public override void OnClickConfirm()
    {
        base.OnClickConfirm();
        PeripheralProductData data = _productDatas[_endorsementItem.SelectedIndex];
        _productDatas[_endorsementItem.SelectedIndex].selected = true;
        _productDatas[_endorsementItem.SelectedIndex].teamMemberId = _currentTeamMember._data.id;
        _productDatas[_endorsementItem.SelectedIndex].startPeripheralTime = GameManager.Instance._game.CurrentDate;

        GameManager.Instance._game._peripheralProductManager.PeripheralProduct.Add(data.Clone() as PeripheralProductData);
        ShowContent(_baseContent,_data);
    }
}
