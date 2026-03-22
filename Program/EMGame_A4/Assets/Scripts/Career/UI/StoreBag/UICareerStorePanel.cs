using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerStorePanel : MonoBehaviour
{
    public UIScrollViewLayoutGroup _scroll;
    public Text _name, _desc, _currentHave, _count,_countTitle;
    public UITextEffect _title;
    public Button _addCount, _reduceCount;
    public int _currentIndex;
    public GameObject _showPanel;
    public GameObject _buyItemPanel;
    public Text _CantBuytitle;

    private Dictionary<int, int> _goods;
    private List<int> _goodsID;
    private bool _isBuy;
    private string _storeName;
    public UICareerStoreItem _currentItem;
    private UICareerStore _uiStore;

    private void Awake()
    {
        _reduceCount.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickReduce);
        _addCount.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAdd);
    }

    public void Show(string storeName,Dictionary<int, int> goods,bool isBuy, UICareerStore uiStore)
    {
        _storeName = storeName;
        _uiStore = uiStore;
        _isBuy = isBuy;
        _goods = goods;
        _goodsID = new List<int>();
        foreach(var g in goods)
        {
            _goodsID.Add(g.Key);
        }

        if (_goodsID.Count>0)
        {
            Utility.SetActive(_showPanel, true);
            _scroll.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(UpdateItem), _goodsID.Count);
            SelectIndex(0);

            if (isBuy)
            {
                _title._textStr = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.STOREBAG.BUYSOMETHING");
                _title.ShowTypingEffect();
                _countTitle.ShowText("STRINGS.UI.CAREERUI.STOREBAG.BUGCOUNT");
            }
            else
            {
                _title._textStr = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.STOREBAG.SELLSOMETHING");
                _title.ShowTypingEffect();
                _countTitle.ShowText("STRINGS.UI.CAREERUI.STOREBAG.SELLCOUNT");
            }
        }
        else
        {
            Utility.SetActive(_showPanel, false);
            if (isBuy)
            {
                _title._textStr = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.STOREBAG.NOBUY");
                _title.ShowTypingEffect();
            }
            else
            {
                _title._textStr = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.STOREBAG.NOSELL");
                _title.ShowTypingEffect();
            }
        }
    }

    bool UpdateItem(int index,GameObject item)
    {
        if (index >= _goods.Count)
            return false;

        CfgCareerGoods good = GameManager.Instance._careerGame._goodsManager.GetGoods(_goodsID[index]);
        item.GetComponent<UICareerStoreItem>().Show(index, good, _goods[_goodsID[index]], _isBuy,this);
        return true;
    }

    public void SelectIndex(int index)
    {
        _currentIndex = index;
        _scroll.Refresh();
        RectTransform item = _scroll.GetItem(index);
        if (item != null)
        {
            _currentItem = item.gameObject.GetComponent<UICareerStoreItem>();
            _currentItem.Select(true);
        }
        ShowGood(_goodsID[_currentIndex]);
    }

    void ShowGood(int id)
    {
        CfgCareerGoods good = GameManager.Instance._careerGame._goodsManager.GetGoods(id);
        _name.ShowText(good._name);

        string desc = XL.Game.Language.Language.Instance.GetText(good._description) + "\n";

        foreach (var effect in good._effect)
        {
            desc += EMCareerActionManager.GetActionDesc(effect) + "\n";
            string detail = EMCareerActionManager.GetActionDetailDesc(effect);
            if (!string.IsNullOrEmpty(detail))
            {
                desc += detail + "\n";
            }
        }

        _desc.ShowText(desc);
        _currentHave.text = "0";
        if(GameManager.Instance._careerGame._bagItems.ContainsKey(good._id))
        {
            _currentHave.text = GameManager.Instance._careerGame._bagItems[good._id].ToString();
        }

        if (_isBuy)
        {
            int maxCount = GameManager.Instance._careerGame.GetStoreGoodCount(_storeName, _currentItem._good._id);
            if (_currentItem._good._cost * _currentItem._currentCount > GameManager.Instance._careerGame._player.GetResoruce(_currentItem._good._costType) || _currentItem._currentCount > maxCount)
            {
                _currentItem._currentCount=1;
            }
           
        }
        else if (GameManager.Instance._careerGame._bagItems.ContainsKey(_currentItem._good._id))
        {
            if (_currentItem._currentCount > GameManager.Instance._careerGame._bagItems[_currentItem._good._id])
            {
                _currentItem._currentCount = 1;
            }
        }

        if (_isBuy)
        {
            if(good._cost > GameManager.Instance._careerGame._player.GetResoruce(_currentItem._good._costType))
            {
                Utility.SetActive(_buyItemPanel, true);
                Utility.SetActive(_CantBuytitle.gameObject, true);
                _CantBuytitle.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.STOREBAG.MONEY_NOTENOUGH");
                if(good._costType == EMCareerGoodsCostType.Fans)
                    _CantBuytitle.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.STOREBAG.FAN_NOTENOUGH");

                if (_uiStore != null)
                {
                    _uiStore._btnConfirm.interactable = false;
                }
            }
            else
            {
                Utility.SetActive(_CantBuytitle.gameObject, false);
                Utility.SetActive(_buyItemPanel, true);
                if (_uiStore != null)
                {
                    _uiStore._btnConfirm.interactable = true;
                }
            }

            int maxCount = GameManager.Instance._careerGame.GetStoreGoodCount(_storeName, _currentItem._good._id);
            _count.text = _currentItem._currentCount.ToString() + "/" + maxCount.ToString();
        }
        else
        {
            if (_uiStore != null)
                Utility.SetActive(_uiStore._btnConfirm.gameObject, true);

            _count.text = _currentItem._currentCount.ToString() + "/" + GameManager.Instance._careerGame._bagItems[_currentItem._good._id].ToString();
        }
    }

    void OnClickReduce()
    {
        if(_currentItem!=null && _currentItem._currentCount>1)
        {
            _currentItem._currentCount--;

            if (_isBuy)
            {
                int maxCount = GameManager.Instance._careerGame.GetStoreGoodCount(_storeName, _currentItem._good._id);
                _count.text = _currentItem._currentCount.ToString() + "/" + maxCount.ToString();
            }
            else if (GameManager.Instance._careerGame._bagItems.ContainsKey(_currentItem._good._id))
            {
                _count.text = _currentItem._currentCount.ToString() + "/" + GameManager.Instance._careerGame._bagItems[_currentItem._good._id].ToString();
            }
        }
    }

    void OnClickAdd()
    {
        if (_currentItem != null)
        {
            if(_isBuy)
            {
                int count =  _currentItem._currentCount + 1;
                int maxCount = GameManager.Instance._careerGame.GetStoreGoodCount(_storeName, _currentItem._good._id);
                int all = GameManager.Instance._careerGame._player.GetResoruce(_currentItem._good._costType);
                if ( _currentItem._good._cost*count <= all && count<= maxCount)
                {
                    _currentItem._currentCount++;
                }
                _count.text = _currentItem._currentCount.ToString() + "/" + maxCount.ToString();
            }
            else if (GameManager.Instance._careerGame._bagItems.ContainsKey(_currentItem._good._id))
            {
                if(_currentItem._currentCount < GameManager.Instance._careerGame._bagItems[_currentItem._good._id])
                {
                    _currentItem._currentCount++;
                }
                _count.text = _currentItem._currentCount.ToString() + "/" + GameManager.Instance._careerGame._bagItems[_currentItem._good._id].ToString();
            }
           
        }
    }
}
