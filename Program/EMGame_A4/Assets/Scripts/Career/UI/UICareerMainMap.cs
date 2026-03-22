using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerMainMap : MonoBehaviour
{
    public List<UICareerMapSite> _sites;
    public GameObject _bg;

    public uint _curretnScene;

    private Dictionary<string,GameObject> _mapBgs;

    private void Awake()
    {
        _mapBgs = new Dictionary<string, GameObject>();
        for(int i=0;i< _bg.transform.childCount;i++)
        {
            GameObject obj = _bg.transform.GetChild(i).gameObject;
            _mapBgs.Add(obj.name, obj);
        }
    }

    void ShowMapbg(uint ID)
    {
        foreach(var m in _mapBgs)
        {
            m.Value.GetComponent<CanvasGroup>().DOFade(0, 0.2F);
        }
        string name = "Map_" + ID.ToString();

        if (_mapBgs.ContainsKey(name))
        {
            _mapBgs[name].GetComponent<CanvasGroup>().DOFade(1, 0.2F);
        }  
    }

    public void Init()
    {
        foreach (var m in _mapBgs)
        {
            m.Value.GetComponent<CanvasGroup>().alpha = 0;
        }

        GameManager.Instance._careerGame._onSceneChanged -= OnSceneChanged;
        GameManager.Instance._careerGame._onSceneChanged += OnSceneChanged;
    }

    public void Show(uint parentSceneID)
    {
        _curretnScene = parentSceneID;

        if (_curretnScene != 0)
        {
            CfgCareerScene sceneParent = GameManager.Instance._careerGame._sceneManager.GetScene(_curretnScene);
            if (sceneParent._parentSceneID != 0)
            {
                CfgCareerScene sceneParentParent = GameManager.Instance._careerGame._sceneManager.GetScene(sceneParent._parentSceneID);
                if (sceneParentParent != null)
                   (UIManager.Instance.GetUI(UIModelName.CareerMain) as UICareerMain)._locationParent.text = LanguageManager.Instance.GetText(sceneParentParent._name);
            }
            else
            {
                (UIManager.Instance.GetUI(UIModelName.CareerMain) as UICareerMain)._locationParent.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.MAP.BIGMAP");
            }
        }
        else
        {
            (UIManager.Instance.GetUI(UIModelName.CareerMain) as UICareerMain)._locationParent.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.MAP.EXIT");
        }

        ShowMapbg(parentSceneID);

        foreach (var s in _sites)
        {
            s.gameObject.SetActive(false);
        }

        for (int i = 0; i < GameManager.Instance._careerGame._sceneManager._scenePositions.Count; i++)
        {
            if (i >= _sites.Count)
            {
                UICareerMapSite site = Instantiate(_sites[0]);
                Utility.SetParent(site.transform, _sites[0].transform.parent);
                _sites.Add(site);
            }

            _sites[i].OnSelectScene = OnSelectScene;
            _sites[i].Show(parentSceneID, GameManager.Instance._careerGame._sceneManager._scenePositions[i]);
        }

        Utility.SetActive(gameObject, true);
    }

    public void ShowSingle(uint sceneID)
    {
        foreach (var m in _mapBgs)
        {
            m.Value.GetComponent<CanvasGroup>().alpha = 0;
        }

        CfgCareerScene cfg = GameManager.Instance._careerGame._sceneManager.GetScene(sceneID);
        ShowMapbg(cfg._parentSceneID);

        foreach (var s in _sites)
        {
            s.gameObject.SetActive(false);
        }

        for (int i = 0; i < GameManager.Instance._careerGame._sceneManager._scenePositions.Count; i++)
        {
            if (i >= _sites.Count)
            {
                UICareerMapSite site = Instantiate(_sites[0]);
                Utility.SetParent(site.transform, _sites[0].transform.parent);
                _sites.Add(site);
            }

            _sites[i].OnSelectScene = OnSelectScene;
            _sites[i].ShowSingle(sceneID, GameManager.Instance._careerGame._sceneManager._scenePositions[i]);
        }

        Utility.SetActive(gameObject, true);
    }

    void OnExit(uint sceneID)
    {
        CfgCareerScene cfg = GameManager.Instance._careerGame._sceneManager.GetScene(sceneID);

        if (cfg._parentSceneID == 0)
        {
            Utility.SetActive(this.gameObject, false);
        }
        else
        {
            Show(cfg._parentSceneID);
        }
    }

    void OnSelectScene(uint sceneID)
    {
        List<CfgCareerScene> childScenes = GameManager.Instance._careerGame._sceneManager.GetChildScene(sceneID);
        if (childScenes.Count > 0)
        {
            Show(sceneID);
        }
        else
        {
            Utility.SetActive(this.gameObject, false);
            _curretnScene = sceneID;
            GameManager.Instance._careerGame.EnterScene(sceneID, true, true);
        }
    }

    void OnSceneChanged(uint scene)
    {
        _curretnScene = scene;
    }
}
