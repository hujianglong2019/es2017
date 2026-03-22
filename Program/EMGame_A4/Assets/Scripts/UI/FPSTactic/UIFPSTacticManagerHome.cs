using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIFPSTacticManagerHome : MonoBehaviour
{
    protected EMTeam _team;
    protected UIFpsMapEditorSelect.CfgFpsMap _currentMap;
    protected List<FpsTacticDataPower> _currentTacticT;
    protected List<FpsTacticDataPower> _currentTacticCT;

    public UITeamTacticFPSLineup _lineup;
    public UIScrollViewLayoutGroup _maps;

    public RectTransform _mapExp;
    public Text _mapExpValue;

    public RectTransform _T_Overall;
    public Text _T_Overall_Value;

    public RectTransform _CT_Overall;
    public Text _CT_Overall_Value;

    public Button _developT;
    public Button _developCT;
    public UIScrollViewLayoutGroup _tacticT;
    public UIScrollViewLayoutGroup _tacticCT;

    void Awake()
    {
        _developT.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, DevelopT);
        _developCT.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, DevelopCT);
    }

    void DevelopT()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.FPSTacticDevelop, UIManager.CanvasType.top,_currentMap,CSTeamSide.T);
    }

    void DevelopCT()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.FPSTacticDevelop, UIManager.CanvasType.top, _currentMap, CSTeamSide.CT);
    }

    public void Show(EMTeam team)
    {
        this.gameObject.SetActive(true);
        _team = team;
        _lineup.Show(_team, 0, true);
        _maps.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnMapItemUpdate), GameManager.Instance._game.FpsMapDatasList.Count);
        _maps.SelectedIndex = 0;
    }

    public void Reopen()
    {
        _lineup.Show(_team, 0, true);
        int lastSelectMap = _maps.SelectedIndex;
        _maps.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnMapItemUpdate), GameManager.Instance._game.FpsMapDatasList.Count);
        _maps.SelectedIndex = lastSelectMap;
    }

    #region MAP
    bool OnMapItemUpdate(int index, GameObject item)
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
        _currentTacticT = _team.GetAllFpsMapTacticDataPower(_currentMap.mapID, CSTeamSide.T);
        _currentTacticCT = _team.GetAllFpsMapTacticDataPower(_currentMap.mapID, CSTeamSide.CT);

        float allt = 0;
        foreach(var t in _currentTacticT)
        {
            allt += t.power;
        }

        _T_Overall.transform.localScale = new Vector3(allt/ _currentTacticT.Count, 1,1);
        _T_Overall_Value.text = ((int)(allt * 100)).ToString();

        float allct = 0;
        foreach (var t in _currentTacticCT)
        {
            allct += t.power;
        }

        _CT_Overall.transform.localScale = new Vector3(allct / _currentTacticCT.Count, 1, 1);
        _CT_Overall_Value.text = ((int)(allct * 100)).ToString();

        _tacticT.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTacticItemUpdate_T), _currentTacticT.Count);
        _tacticCT.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTacticItemUpdate_CT), _currentTacticCT.Count);

       int exp =  GameManager.Instance._game.FpsTacticDevelopManager.GetMapTacticExp(_currentMap.mapID);
        _mapExpValue.text = exp.ToString()+"EXP";

        float sclaeX = (float)exp / 10000;
        if (sclaeX > 1)
            sclaeX = 1;
        _mapExp.transform.localScale = new Vector3(sclaeX,1,1);

        foreach (var developItem in GameManager.Instance._game.FpsTacticDevelopManager.Develops)
        {
            if (developItem.mapID == _currentMap.mapID)
            {
                string leftDays = Language.Instance.GetText("STRINGS.UI.FPS_TACTICDEVELOP.LEFTDAYS");
                leftDays = string.Format(leftDays, developItem.currentTime.ToString());
                string tacticName = _currentMap.mapData.GetTactic(developItem.tacticID)._name;

                if (developItem.tacticID<10000)
                {
                   _developT.transform.Find("txt").GetComponent<Text>().text = tacticName + " " + leftDays;
                }
                else
                {
                    _developCT.transform.Find("txt").GetComponent<Text>().text = tacticName + " " + leftDays;
                }
            }
        }

    }
    #endregion

    #region Tactic

    bool OnTacticItemUpdate_T(int index, GameObject item)
    {
        if (index >= _currentTacticT.Count)
           return false;

        item.name = index.ToString();
        item.GetComponent<UIFPSTacticItem>().OnLevelUp = OnLevelUp;
        item.GetComponent<UIFPSTacticItem>().Show(_currentTacticT[index],false);
        return true;
    }

    bool OnTacticItemUpdate_CT(int index, GameObject item)
    {
        if (index >= _currentTacticCT.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UIFPSTacticItem>().OnLevelUp = OnLevelUp;
        item.GetComponent<UIFPSTacticItem>().Show(_currentTacticCT[index], false);
        return true;
    }


    void OnLevelUp(int mapId,int tacticID,int power)
    {
        int needExp = GameManager.Instance._game.FpsTacticDevelopManager.GetMapTacticExpNeed(mapId, tacticID, power);

        int haveExp = GameManager.Instance._game.FpsTacticDevelopManager.GetMapTacticExp(mapId);

        if (haveExp > needExp)
        {
            GameManager.Instance._game.FpsTacticDevelopManager.AddMapTacticExp(mapId, -needExp);
            _team.AddFpsMapTacticDataPower(mapId, tacticID, 0.01F);
        }

        Reopen();
    }

    #endregion
}
