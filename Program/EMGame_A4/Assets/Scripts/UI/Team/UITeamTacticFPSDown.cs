using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class UITeamTacticFPSDown : MonoBehaviour
{
    public GameObject _tacticItem;
    public Text _experience;
    public Text _name;
    public Image _bg;

    public UIScrollView2 _tacticScrollView;

    public class OnTacticSelectChanged : UnityEvent<int> { }
    public OnTacticSelectChanged onTacticSelectChanged = new OnTacticSelectChanged();

    public int _currentTacticId;
    protected List<int> _tacticKey;
    protected EMTeam _team;

    void Awake()
    {
        this.GetComponent<Button>().onClick.AddListener(OnClickOpenTacticScrollView);
        _tacticScrollView.Init(new UIScrollView2.ItemUpdateDeleget(OnFpsDownItemUpdate));
        _tacticScrollView.gameObject.SetActive(false);
    }

    void OnClickOpenTacticScrollView()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        if (_tacticScrollView.gameObject.activeSelf)
        {
            _tacticScrollView.gameObject.SetActive(false);
        }
        else if (!_tacticScrollView.gameObject.activeSelf)
        {
            _tacticScrollView.gameObject.SetActive(true);
        }
    }

    bool OnFpsDownItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _tacticKey.Count)
            return false;

        int tacticIndex = _tacticKey[index];
        FpsTacticData tacticData = _team._data.fpsLineupData._fpsTactics[tacticIndex];

        item.GetComponent<UITeamTacticFPSDownItem>().Show(index, tacticData);
        item.GetComponent<UITeamTacticFPSDownItem>().onClickTacticItem.RemoveAllListeners();
        item.GetComponent<UITeamTacticFPSDownItem>().onClickTacticItem.AddListener(OnClickTacticItem);
        return true;
    }

    void OnClickTacticItem(int index)
    {
        int tacticId = _tacticKey[index];
        _currentTacticId = tacticId;
        FpsTacticData tacticData = _team._data.fpsLineupData._fpsTactics[tacticId];
 
        //显示
        _experience.text = ((int)(tacticData._tacticExperience * 100)).ToString() + "%";
        float h = _bg.GetComponent<RectTransform>().sizeDelta.y;
        float dx = this.GetComponent<RectTransform>().sizeDelta.x * tacticData._tacticExperience;
        _bg.GetComponent<RectTransform>().sizeDelta = new Vector2(dx, h);
        _bg.color = new Color(1 - tacticData._tacticExperience, 60f / 255f, 0, 1);
        _name.text = tacticData._name;
        
        _tacticScrollView.gameObject.SetActive(false);

        //事件
        onTacticSelectChanged.Invoke(tacticId);
      
    }


    public void Show(bool isT,EMTeam team)
    {
        _team = team;
        _tacticKey = new List<int>();

        if (isT)
        {
            var tatics = _team._data.fpsLineupData._fpsTactics.Where(n => n.Key < 10000 && n.Value._used);
            foreach(var t in tatics)
            {
                _tacticKey.Add(t.Key);
            }
        }
        else
        {
            var tatics = _team._data.fpsLineupData._fpsTactics.Where(n => n.Key > 10000 && n.Value._used);
            foreach (var t in tatics)
            {
                _tacticKey.Add(t.Key);
            }
        }

        _tacticKey.Sort();
        _tacticScrollView.Reload(_tacticKey.Count);

        float height =  (_tacticItem.GetComponent<RectTransform>().rect.height + _tacticScrollView._itemGap) * _tacticKey.Count;

        float maxHeight = (_tacticItem.GetComponent<RectTransform>().rect.height + _tacticScrollView._itemGap) * _tacticScrollView._itemCount;
        if (height < maxHeight)
            _tacticScrollView.GetComponent<RectTransform>().sizeDelta = new Vector2(_tacticItem.GetComponent<RectTransform>().sizeDelta.x, height);

        OnClickTacticItem(0);
    }
}
