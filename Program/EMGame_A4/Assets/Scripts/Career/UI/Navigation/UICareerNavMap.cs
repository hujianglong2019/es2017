using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerNavMap : MonoBehaviour
{
    public List<UICareerMapSite> _sites;

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }

    public void Show()
    {
        foreach(var s in _sites)
        {
            s.gameObject.SetActive(false);
        }

        for (int i = 0; i < GameManager.Instance._careerGame._sceneManager._scenePositions.Count; i++)
        {
            if(i >= _sites.Count)
            {
                UICareerMapSite site = Instantiate(_sites[0]);
                Utility.SetParent(site.transform, _sites[0].transform.parent);
                _sites.Add(site);
            }

            _sites[i].Show(0,GameManager.Instance._careerGame._sceneManager._scenePositions[i]);
        }

        Utility.SetActive(gameObject, true);

        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
    }

    public void Show(uint sceneID)
    {

    }
}
