using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EMMobaWarChessEffectManager : SingletonMonoBehaviour<EMMobaWarChessEffectManager>
{
    private Dictionary<string, GameObject> _effectsPrefab;
    private Dictionary<string, List<GameObject>> _effectsPool;

    protected override void Awake()
    {
        base.Awake();

        _effectsPrefab = new Dictionary<string, GameObject>();
        _effectsPool = new Dictionary<string, List<GameObject>>();

        for (int i=0;i<this.transform.childCount;i++)
        {
            GameObject effect = this.transform.GetChild(i).gameObject;
            _effectsPrefab.Add(effect.name, effect);
            _effectsPool.Add(effect.name, new List<GameObject>());
            _effectsPool[effect.name].Add(effect);
            Utility.SetActive(effect, false);
        }
    }

    void OnDisable()
    {
        HideAllEffect();
    }

    public void HideAllEffect()
    {
        foreach (var item in _effectsPool)
        {
            foreach (var effect in item.Value)
            {
                Utility.SetActive(effect, false);
            }
        }
    }

    public void ShowEffect(string name,Vector3 localPosition, Transform obj)
    {
        if(_effectsPool.ContainsKey(name))
        {
            GameObject effect = null;
            foreach(var e in _effectsPool[name])
            {
                if(e.gameObject.activeSelf == false)
                {
                    effect = e;
                    break;
                }
            }

            if(effect==null)
            {
                effect = GameObject.Instantiate(_effectsPrefab[name]);
                effect.transform.SetParent(this.transform);
                _effectsPool[name].Add(effect);
            }
               
            if(obj!=null)
                effect.transform.SetParent(obj);
            effect.transform.localPosition = localPosition;
            effect.transform.localScale = Vector3.one;
            effect.gameObject.SetActive(true);

            effect.transform.SetParent(this.transform);
        }
    }
}

