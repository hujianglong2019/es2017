using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UITeamRelation : MonoBehaviour
{
    public GameObject _targetPlayer;
    public UITeamRelationPlayer _targetRelationPlayer;
    public GameObject[] _teamPlayer;
    public UITeamRelationPlayer[] _scrollPlayers;
    public List<UITeamRelationPlayer> _panelPlayers;
    public List<UITeamRelationArrow> _arrows;
    public List<UITeamRelationText> _relationTexts;
    public UIScrollRectScaler _playerScroll;

    public RectTransform _emotionContainer;
    public RectTransform _emotionsGroup;
    public UIScalePanel _scaleBtn;
    public List<UITeamMemberEmotionItem> _emotionItems;

    public List<UITeamRelationActivityItem> _activities;

    public Color[] _relationArrowColor;
    //public string[] _relationTextString;

    public int _rectRelationValue = 5;

    public Image _emotionImage;
    public Text _emotionText;

    private EMTeamMember _currentPlayer;
    public EMTeamMember currentPlayer { get { return _currentPlayer; } }

    private float _contentSize;
    private float contentSize { get { if (_contentSize == 0) _contentSize = _playerScroll.GetComponent<RectTransform>().sizeDelta.x;  return _contentSize; } }

    private EMTeamMember _lastTarget;

    private List<EMTeamMember> _members;

    public void Show(EMTeamMember target, bool noreplace = false)
    {
        if (noreplace)
            target = _lastTarget;

        _lastTarget = target;

        _members = new List<EMTeamMember>();
        int index = target == null ? 0 : 1;

        if (target == null)
        {
            _targetPlayer.SetActive(false);
        }
        else if(target.IsPlayerMember())
        {
            index = 0;
            _targetPlayer.SetActive(false);
        }
        else
        {
            _targetRelationPlayer.Show(target);
            _targetPlayer.SetActive(true);
            _members.Add(target);
        }

        EMTeam team = GameManager.Instance._game.GetPlayerTeam();
        for (int i = 0; i < team._data.members.Count; i++)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[i]);
            if(null != member)
            {
                _members.Add(member);
            }
        }

        //Scroll
        for (int i = 0; i < _teamPlayer.Length; i++)
        {
            if(i < _members.Count - index)
            {
                _scrollPlayers[i].Show(_members[i + index]);
                _teamPlayer[i].gameObject.SetActive(true);
            }
            else
            {
                _teamPlayer[i].gameObject.SetActive(false);
            }
        }

        //Relation Panel
        if (_members.Count > 0)
            RefreshRelation(_members[0]);

        if(target!=null && target.IsPlayerMember())
        {
            RefreshRelation(target);
        }

        //Activities
        foreach (var item in _activities)
        {
            item.Show(target != null && !target.IsPlayerMember());
        }

        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.TeamBuilding, UIManager.CanvasType.normal);
    }

    public void OnClickActivity()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.TeamBuilding, UIManager.CanvasType.normal);
    }

    public void RefreshRelation(EMTeamMember member)
    {
        _currentPlayer = member;

        _targetRelationPlayer._head.Selected(_lastTarget == member);
        foreach (var item in _scrollPlayers)
        {
            if(item.gameObject.activeSelf)
                item._head.Selected(item.IsSelected(member));
        }

        foreach (var item in _panelPlayers)
        {
            item.gameObject.SetActive(false);
        }

        foreach (var item in _arrows)
        {
            item.gameObject.SetActive(false);
        }

        foreach (var item in _relationTexts)
        {
            item.gameObject.SetActive(false);
        }

        UITeamRelationPlayer target = GetPlayer();
        target.Show(member);
        target.rectTransform.anchoredPosition = Vector2.zero;
        target.gameObject.SetActive(true);

        _playerScroll.ResetContent();

        bool first = false;
        int count = 0;

        float angleDelta = 360f / (_members.Count - 1);
        float top = float.MinValue, bottom = float.MaxValue, left = float.MaxValue, right = float.MinValue;
        for (int i = 0; i < _members.Count; i++)
        {
            if (_members[i]._data.id == member._data.id)
                continue;

            UITeamRelationPlayer player = GetPlayer();

            player.Show(_members[i]);

            float relationValue = 0;
            RelationState state = _members[i].GetTeamMemberRelation(member, ref relationValue);
            int rectNum = (int)(relationValue / _rectRelationValue) + 1;
            Vector2 pos;

            //固定第一个关系选手在150度角位置
            if (!first)
            {
                pos = GetArrow().Show(rectNum, 150, state, GetRelationText());
                first = true;
            }
            else
            {
                count++;
                float angle = 150 - angleDelta * count;
                if (angle < 0) angle += 360;
                pos = GetArrow().Show(rectNum, angle, state, GetRelationText());
            }

            player.rectTransform.anchoredPosition = pos;
            player.gameObject.SetActive(true);

            float y = player.rectTransform.anchoredPosition.y;
            if (y > top)
                top = y;
            if (y < bottom)
                bottom = y;

            float x = player.rectTransform.anchoredPosition.x;
            if (x > right)
                right = x;
            if (x < left)
                left = x;
        }

        float leftDis = -contentSize < left - 150 ? -contentSize : left - 150;

        foreach (var item in _panelPlayers)
        {
            if (item.gameObject.activeSelf)
            {
                item.rectTransform.anchoredPosition -= new Vector2(leftDis, top + 150);
            }
        }

        foreach (var item in _arrows)
        {
            if (item.gameObject.activeSelf)
            {
                item._content.anchoredPosition -= new Vector2(leftDis, top + 150);
            }
        }

        foreach (var item in _relationTexts)
        {
            if (item.gameObject.activeSelf)
            {
                item._transform.anchoredPosition -= new Vector2(leftDis, top + 150);
            }
        }

        _playerScroll.content.sizeDelta = new Vector2(right - left, top - bottom) + new Vector2(leftDis == -contentSize ? (contentSize + left) * 2: 300, 300);
        _playerScroll.content.anchoredPosition = Vector2.zero;

        //Emotion
        ResetEmotion();
    }

    void ResetEmotion()
    {
        RectTransform baseItem = _emotionItems[0].GetComponent<RectTransform>();

        foreach (var item in _emotionItems)
        {
            item.gameObject.SetActive(false);
        }

        int count = _currentPlayer._eventEmotion.Count;
        int discountNum = 0;
        foreach (var item in _currentPlayer._eventEmotion)
        {
            if (item.state == EventEmotionState.Angry || (item.state == EventEmotionState.Discontent && !item.waitAndSee))
                discountNum++;
        }

        count += _currentPlayer.AllEmotions.Count;

        if (_emotionItems.Count < count)
        {
            for (int i = _emotionItems.Count; i < count; i++)
            {
                UITeamMemberEmotionItem item = Instantiate(_emotionItems[0]);
                RectTransform rect = item.GetComponent<RectTransform>();
                rect.SetParent(_emotionItems[0].transform.parent);
                rect.transform.localScale = Vector3.one;
                rect.transform.localPosition = Vector3.zero;
                rect.anchoredPosition = baseItem.anchoredPosition - new Vector2(0, baseItem.sizeDelta.y * i);
                _emotionItems.Add(item);
            }
        }

        int disableCount = 0;
        for (int i = 0; i < count; i++)
        {
            _emotionItems[i].Show(_currentPlayer, i, discountNum > 0);
            if (!_emotionItems[i].gameObject.activeSelf)
                disableCount++;
        }

        _emotionContainer.sizeDelta = new Vector2(_emotionContainer.sizeDelta.x, _scaleBtn._heightStart + _emotionsGroup.sizeDelta.y);
        _scaleBtn._heightShow = (int)_emotionContainer.sizeDelta.y;
        _scaleBtn.ReSetPanel(false);
        _emotionText.ShowText(EMTeamMember.GetMemberEmotionIconAndName(_currentPlayer, _emotionImage));  
    }

    void Update()
    {
        _emotionContainer.sizeDelta = new Vector2(_emotionContainer.sizeDelta.x, _scaleBtn._heightStart+ _emotionsGroup.sizeDelta.y);
        if (_scaleBtn._heightShow != (int)_emotionContainer.sizeDelta.y)
        {
            _scaleBtn._heightShow = (int)_emotionContainer.sizeDelta.y;
            _scaleBtn.ReSetPanel(false);
        }
    }

    UITeamRelationPlayer GetPlayer()
    {
        for (int i = 0; i < _panelPlayers.Count; i++)
        {
            if (!_panelPlayers[i].gameObject.activeSelf)
                return _panelPlayers[i];
        }

        UITeamRelationPlayer player = Instantiate(_panelPlayers[0]);
        player.transform.SetParent(_panelPlayers[0].transform.parent);
        player.transform.localScale = Vector3.one;
        player.transform.localPosition = Vector3.zero;
        _panelPlayers.Add(player);
        return player;
    }

    UITeamRelationArrow GetArrow()
    {
        for (int i = 0; i < _arrows.Count; i++)
        {
            if (!_arrows[i].gameObject.activeSelf)
                return _arrows[i];
        }

        UITeamRelationArrow arrow = Instantiate(_arrows[0]);
        arrow.transform.SetParent(_arrows[0].transform.parent);
        arrow.transform.localScale = Vector3.one;
        arrow.transform.localPosition = Vector3.zero;
        _arrows.Add(arrow);
        return arrow;
    }

    UITeamRelationText GetRelationText()
    {
        for (int i = 0; i < _relationTexts.Count; i++)
        {
            if (!_relationTexts[i].gameObject.activeSelf)
                return _relationTexts[i];
        }

        UITeamRelationText item = Instantiate(_relationTexts[0]);
        item._transform.SetParent(_relationTexts[0]._transform.parent);
        item._transform.localScale = Vector3.one;
        item._transform.localPosition = Vector3.zero;
        _relationTexts.Add(item);
        return item;
    }
}
