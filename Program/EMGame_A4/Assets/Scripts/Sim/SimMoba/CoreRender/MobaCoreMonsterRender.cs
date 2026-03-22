using UnityEngine;
using System.Collections.Generic;
using System.Collections;

 
public class MobaCoreMonsterRender : MonoBehaviour
{
    public int _side;
    public MobaCoreMonsterType _type;

    public HPBar _hpBar;
    private MobaCoreMonster _monsterData;

    void Awake()
    {
        for (int i = 0; i < this.transform.childCount; i++)
        {
            HPBar bar = this.transform.GetChild(i).gameObject.GetComponent<HPBar>();
            if (bar != null)
            {
                _hpBar = bar;
                _hpBar.gameObject.SetActive(false);
                break;
            }
        }
    }

    public void Init(MobaCoreMonster data)
    {
        _monsterData = data;
        this.transform.localPosition = MobaGame.Instance._gameRender._mapRender.GetMapPosition(_monsterData._posX, _monsterData._posY, false);
        _monsterData.OnDamage = Damage;
        UpdateHp();
    }

    public void Tick(int tickCount)
    {
        if(_monsterData.CurrentHp > 0)
        {
            Utility.SetActive(this.gameObject, true);
        }
        else
        {
            Utility.SetActive(this.gameObject, false);
        }

        UpdateHp();
    }

    void Damage(MobaCoreActor attackActor)
    {
        if (_monsterData.CurrentHp <= 0)
        {
            Dead();
        }

        UpdateHp();
    }

    void UpdateHp()
    {
        if (_hpBar != null)
        {
            if (_monsterData.CurrentHp < _monsterData.MaxHp())
            {
                _hpBar.SetHPBar(_monsterData.CurrentHp / _monsterData.MaxHp());
                _hpBar.gameObject.SetActive(true);
            }
            else
            {
                _hpBar.gameObject.SetActive(false);
            }
        }
    }

    void Dead()
    {
        Utility.SetActive(this.gameObject, false);
    }
}
