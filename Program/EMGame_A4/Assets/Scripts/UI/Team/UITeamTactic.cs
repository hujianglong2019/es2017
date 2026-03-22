using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamTactic : MonoBehaviour
{
    protected EMTeam _team;
    protected UIFPSTacticManagerHome _fpsTactic;
    protected UITeamTacticMOBA _mobaTactic;

    private bool _init;

    void Init()
    {
        GameObject fps = Resources.Load("UIPrefabs/Team/FPSTacticDevelop/UIFPSTacticManagerHome") as GameObject;
        _fpsTactic = GameObject.Instantiate(fps).GetComponent<UIFPSTacticManagerHome>();
        _fpsTactic.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _fpsTactic.GetComponent<RectTransform>().localPosition = Vector3.zero;
        _fpsTactic.gameObject.SetActive(false);

        GameObject moba = Resources.Load("UIPrefabs/Team/UITeamTacticMOBA") as GameObject;
        _mobaTactic = GameObject.Instantiate(moba).GetComponent<UITeamTacticMOBA>();
        _mobaTactic.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _mobaTactic.GetComponent<RectTransform>().localPosition = Vector3.zero;
        _mobaTactic.gameObject.SetActive(false);
    }
    
    public void Show(EMTeam team)
    {
        if(!_init)
        {
            Init();
            _init = true;
        }

        _team = team;

        _fpsTactic.gameObject.SetActive(false);
        _mobaTactic.gameObject.SetActive(false);
        
        if(_team._data.game == EMGameType.FPS)
        {
            _fpsTactic.gameObject.SetActive(true);
            _fpsTactic.Show(_team);
        }
        else if (_team._data.game == EMGameType.MOBA)
        {
            _mobaTactic.gameObject.SetActive(true);
            _mobaTactic.Show(_team);
        }
    }
}
