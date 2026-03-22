using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using XL.Game.Language;

public class UITeamTacticFPSNew : MonoBehaviour
{
    [HideInInspector]
    public EMTeam _team;

    public UITeamTacticFPSLineup _lineup;
    public UIScrollViewLayoutGroup _maps;

    public Toggle[] _ctt;
    public UIScrollView2 _tactics;

    public Button _btnAddTactic;
    public GameObject _tacticDetail;
    public UIFpsMapTacticEditorSettingMap _mapPlayer;
    public Text _tacticDesc;
    public Text _tacticProficiency;
    public Text _tacticWinRate;
    public Text _tacticUsedTimes;
    public List<Toggle> _tacticSettings;

    protected List<FpsTacticsData> _currentTactics;
    protected int _currentTacticIndex;
    protected UIFpsMapEditorSelect.CfgFpsMap _currentMap;
    protected FpsTacticsData _currentFpsTacticsData;

    void Awake()
    {
        for (int i = 0; i < _ctt.Length; i++)
        {
            _ctt[i].onValueChanged.AddListener(OnCTTToggleChanged);
        }

        _tactics.Init(new UIScrollView2.ItemUpdateDeleget(OnTacticItemUpdate));
        _btnAddTactic.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAddTactic);

        for(int i=1;i< (int)FpsTacticSeting.Count;i++)
        {
            Toggle tg = GameObject.Instantiate(_tacticSettings[0]);
            RectTransform template = _tacticSettings[0].GetComponent<RectTransform>();
            tg.transform.SetParent(template.parent);
            tg.transform.localPosition = Vector3.zero;
            tg.transform.localScale = Vector3.one;
            _tacticSettings.Add(tg);
        }

        for (int i = 0; i < (int)FpsTacticSeting.Count; i++)
        {
            _tacticSettings[i].transform.GetChild(1).GetComponent<Text>().ShowText("FpsTacticSeting." + ((FpsTacticSeting)(i)).ToString());
        }
    }

 

    bool OnMapItemUpdate(int index,GameObject item)
    {
        if (index >= GameManager.Instance._game.FpsMapDatasList.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<Button>().onClick.RemoveAllListeners();
        item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickMapItem(item); });
        item.GetComponent<UITeamTacticFPSNewMapItem>().OnSelect = OnMapSelect;
        item.GetComponent<UITeamTacticFPSNewMapItem>().Show(index, GameManager.Instance._game.FpsMapDatasList[index]);
        return false;
    }

    void OnClickMapItem(GameObject item)
    {
        _maps.SelectedIndex = int.Parse(item.name);
    }

    void OnMapSelect(UIFpsMapEditorSelect.CfgFpsMap map)
    {
        _currentMap = map;

        for (int i = 0; i < _ctt.Length; i++)
        {
            _ctt[i].isOn = false;
        }
        _ctt[0].isOn = true;

        _mapPlayer.Init(_currentMap);
    }

    bool OnTacticItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _currentTactics.Count)
            return false;

        FpsTacticsData tacticData = _currentTactics[index];

        item.GetComponent<UITeamTacticFPSNewTacticItem>()._btnEdit.onClick.RemoveAllListeners();
        item.GetComponent<UITeamTacticFPSNewTacticItem>()._btnEdit.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickEditTactic(index); });

        if (_currentTactics.Count == 1)
        {
            Utility.SetActive(item.GetComponent<UITeamTacticFPSNewTacticItem>()._btnDelete.gameObject, false);
        }
        else
        {
            Utility.SetActive(item.GetComponent<UITeamTacticFPSNewTacticItem>()._btnDelete.gameObject, true);
            item.GetComponent<UITeamTacticFPSNewTacticItem>()._btnDelete.onClick.RemoveAllListeners();
            item.GetComponent<UITeamTacticFPSNewTacticItem>()._btnDelete.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickDeleteTactic(index); });
        }

        item.GetComponent<UITeamTacticFPSNewTacticItem>().Show(index, tacticData);
        item.GetComponent<UITeamTacticFPSNewTacticItem>().OnSelect = OnTacticSelected;
        item.GetComponent<Button>().onClick.RemoveAllListeners();
        item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickTacticItem(index); });

        return true;
    }

    public void Show(EMTeam team)
    {
        _team = team;

        if (GameManager.Instance._game.FpsMapDatasList.Count == 0)
            return;

        _maps.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnMapItemUpdate), GameManager.Instance._game.FpsMapDatasList.Count);
        _maps.SelectedIndex = 0;


        _lineup.Show(_team, 0, true);
    }

    void OnCTTToggleChanged(bool value)
    {
        for (int i = 0; i < _ctt.Length; i++)
        {
            if (_ctt[i].isOn)
            {
                if (i == 0)//t
                {
                    ShowTactic(true);
                }
                else if (i == 1)//ct
                {
                    ShowTactic(false);
                }
            }
        }
    }

    void ShowTactic(bool isT)
    {
        _currentTactics = _team.GetAllFpsMapTacticData(_currentMap.mapID,CSTeamSide.CT);

        if (isT)
            _currentTactics = _team.GetAllFpsMapTacticData(_currentMap.mapID,CSTeamSide.T);
            
        _tactics.Reload(_currentTactics.Count);

        if(_currentTactics.Count>0)
        {
            _currentTacticIndex = 0;
            OnClickTacticItem(0);
            Utility.SetActive(_tacticDetail, true);
        }
        else
        {
            Utility.SetActive(_tacticDetail, false);
        }

    }

    void OnClickTacticItem(int index)
    {
         _currentTacticIndex = index;
        _tactics.SelectedIndex = _currentTacticIndex;
    }

    /// <summary>
    /// Show Tactic Detail
    /// </summary>
    /// <param name="tacticData"></param>
    void OnTacticSelected(FpsTacticsData tacticData)
    {
        CSTeamTactic tactic = tacticData.GetTactic();
        _currentFpsTacticsData = tacticData;
        _mapPlayer.Show(tactic, null);
        _tacticDesc.ShowText(tactic.Desc);

        _tacticProficiency.text = Language.Instance.GetText("UITeamTacticFPSNew.TacticProficiency:") +" " + tacticData.GetTacticProficiency().ToString();

        _tacticWinRate.text = Language.Instance.GetText("UITeamTacticFPSNew.TacticWinRate:") + " " + ((int)(tacticData.GetTacticWinRate()*100)).ToString() + "%";

        _tacticUsedTimes.text = Language.Instance.GetText("UITeamTacticFPSNew.TacticTotalUsed:") + " " + tacticData.GetTacticUsedTimes().ToString();


        for (int i = 0; i < (int)FpsTacticSeting.Count; i++)
        {
            _tacticSettings[i].onValueChanged.RemoveAllListeners();
            _tacticSettings[i].isOn = tacticData.GetSetting((FpsTacticSeting)(i));
            _tacticSettings[i].onValueChanged.AddListener(OnTacitcSettingChange);
        }

        int activeCount = 0;
        for(int i=0;i< _currentTactics.Count;i++)
        {
            if(_currentTactics[i].GetSetting(FpsTacticSeting.Active))
            {
                activeCount++;
            }
        }

        _tacticSettings[(int)FpsTacticSeting.Active].interactable = true;
        if (activeCount<=1 && _tacticSettings[(int)FpsTacticSeting.Active].isOn)
        {
            _tacticSettings[(int)FpsTacticSeting.Active].interactable = false;
        }

        if(activeCount==0 && _currentTactics.Count>0)
        {
            _tacticSettings[(int)FpsTacticSeting.Active].isOn = true;
            _tactics.Refresh();
        }

    }

    void OnTacitcSettingChange(bool value)
    {
        for (int i = 0; i < (int)FpsTacticSeting.Count; i++)
        {
            _currentFpsTacticsData.SetSetting((FpsTacticSeting)(i), _tacticSettings[i].isOn);
        }

        _tactics.Refresh();
    }

    /// <summary>
    /// 新增战术
    /// </summary>
    void OnClickAddTactic()
    {
        CSTeamSide side = CSTeamSide.T;
        for (int i = 0; i < _ctt.Length; i++)
        {
            if (_ctt[i].isOn)
            {
                if (i == 1)//ct
                {
                    side = CSTeamSide.CT;
                }
            }
        }

        FpsTacticsData tacticData = _team.AddNewTactic(_currentMap.mapID, side);
        if (tacticData==null)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "UITeamTacticFPSNew.TacticIsFull", UIDialogBtnStat.ok, null);
        }
        else
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);
            StartCoroutine("AddTactic", tacticData);
        }
    }

    IEnumerator AddTactic(FpsTacticsData tacticData)
    {
        yield return new WaitForSeconds(0.2f);
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FpsMapTacticEditorSetting, UIManager.CanvasType.normal, tacticData.tactic, _currentMap);
    }

    /// <summary>
    /// 编辑战术
    /// </summary>
    void OnClickEditTactic(int index)
    {
        OnClickTacticItem(index);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);
        StartCoroutine("EditTactic");
    }

    IEnumerator EditTactic()
    {
        yield return new WaitForSeconds(0.2f);
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FpsMapTacticEditorSetting, UIManager.CanvasType.normal, _currentFpsTacticsData.tactic, _currentMap);
    }

    /// <summary>
    /// 删除战术
    /// </summary>
    void OnClickDeleteTactic(int index)
    {
        OnClickTacticItem(index);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "UITeamTacticFPSNew.DeleteTactic", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(OnClickDeleteCallback));
    }

    void OnClickDeleteCallback(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            _team.RemoveTactic(_currentFpsTacticsData);
            OnCTTToggleChanged(true);
        }
    }

}
