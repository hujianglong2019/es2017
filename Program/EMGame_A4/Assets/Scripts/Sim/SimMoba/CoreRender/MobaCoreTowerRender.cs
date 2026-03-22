using UnityEngine;
using System;
using System.Collections;


 

public class MobaCoreTowerRender : MonoBehaviour
{
    public int _side;
    public MobaCoreTowerType _type;

    public Animation _attckAnimation;

    [HideInInspector]
    public GameObject _live;
    public GameObject _dead;
    public GameObject _deadEffect;

    [HideInInspector]
    public GameObject _deadInstance;
    [HideInInspector]
    public GameObject _deadEffectInstance;

    [HideInInspector]
    public HPBar _hpBar;

    private MobaCoreTower _towerData;

    public void Tick(int tickCount)
    {

    }

    public void Init(MobaCoreTower towerData)
    {
        _towerData = towerData;
        _towerData.OnDamage = OnDamage;
        _towerData.OnDestoryed = OnDestoryed;
        for (int i = 0; i < this.transform.childCount; i++)
        {
            HPBar bar = this.transform.GetChild(i).gameObject.GetComponent<HPBar>();
            if (bar != null)
            {
                _hpBar = bar;
                _hpBar.gameObject.SetActive(false);
            }

            if (this.transform.GetChild(i).gameObject.name == "live")
                _live = this.transform.GetChild(i).gameObject;
        }

        _deadInstance = GameObject.Instantiate(_dead);
        _deadInstance.transform.SetParent(this.transform);
        _deadInstance.transform.localScale = new Vector3(3, 3, 1);
        _deadInstance.transform.localPosition = new Vector3(0, -0.7f, 1);
        _deadInstance.SetActive(false);

        _deadEffectInstance = GameObject.Instantiate(_deadEffect);
        _deadEffectInstance.transform.SetParent(this.transform);
        _deadEffectInstance.transform.localScale = Vector3.one * 3;
        _deadEffectInstance.transform.localPosition = new Vector3(0.05f, 0.33f, 0f);
        _deadEffectInstance.SetActive(false);

 
        if (_towerData._side == 0)
            _deadInstance.GetComponent<SpriteRenderer>().sprite = ResourceManager.FindSprite("UI/moba", "tower1dead");
        _deadInstance.SetActive(false);
        _deadEffectInstance.SetActive(false);

        if (_live != null)
            _live.gameObject.SetActive(true);

        if (_dead != null)
            _deadInstance.gameObject.SetActive(false);
    }

    void OnDestoryed(MobaCoreActor beAttackActor)
    {
        if (_towerData.CurrentHp <= 0)
        {
            if (_deadEffect != null)
            {
                Utility.SetActive(_deadEffectInstance, false);
                Utility.SetActive(_deadEffectInstance, true);
            }
            Utility.SetActive(_hpBar.gameObject, false);
            Invoke("Dead", 0f);
        }
    }

    void OnDamage(MobaCoreActor beAttackActor)
    {
        if (_towerData.CurrentHp > 0 && _towerData.CurrentHp < _towerData.MaxHp())
        {
            _hpBar.SetHPBar(_towerData.CurrentHp / _towerData.MaxHp());
            Utility.SetActive(_hpBar.gameObject,true);
        }
        else
        {
            Utility.SetActive(_hpBar.gameObject, false);
        }

        if (_attckAnimation != null)
            _attckAnimation.Play();
    }

    void Dead()
    {
        if (_live != null)
            _live.gameObject.SetActive(false);

        if (_dead != null)
            _deadInstance.gameObject.SetActive(true);
    }
}
