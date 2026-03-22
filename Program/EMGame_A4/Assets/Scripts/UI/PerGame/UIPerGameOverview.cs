using UnityEngine;
using System;
using System.Collections;
using XL.Game.Language;

public class UIPerGameOverview : MonoBehaviour
{
    protected EMMatch _match;
    protected UIPerGameOverviewFps _FPS;
    protected UIPerGameOverviewMoba _MOBA;

    void Awake()
    {
        GameObject fps = Resources.Load("UIPrefabs/PerGame/UIPerGameOverviewFps") as GameObject;
        _FPS = GameObject.Instantiate(fps).GetComponent<UIPerGameOverviewFps>();
        _FPS.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _FPS.GetComponent<RectTransform>().localPosition = Vector3.zero;

        GameObject moba = Resources.Load("UIPrefabs/PerGame/UIPerGameOverviewMoba") as GameObject;
        _MOBA = GameObject.Instantiate(moba).GetComponent<UIPerGameOverviewMoba>();
        _MOBA.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _MOBA.GetComponent<RectTransform>().localPosition = Vector3.zero;
    }

    public void Show(EMMatch match)
    {
        _match = match;

        _FPS.gameObject.SetActive(false);
        _MOBA.gameObject.SetActive(false);

        if (_match.Team1._data.game == EMGameType.FPS)
        {
            _FPS.gameObject.SetActive(true);
            _FPS.Show(_match);
        }
        else if (_match.Team2._data.game == EMGameType.MOBA)
        {
            _MOBA.gameObject.SetActive(true);
            _MOBA.Show(_match);
        }
    }
}
