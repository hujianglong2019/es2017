using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System;

public class UIMobaSimBattleHero : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public UIHeroPoolItem _champion;
    public Text _level;
    public RectTransform _hp;

    public GameObject _select;

    protected Action<UIMobaSimBattleHero> _onEnter;
    protected Action _onExit;

    public MobaCorePlayer _player
    {
        private set;
        get;
    }

    public void Show(MobaCorePlayer player, Action<UIMobaSimBattleHero> onEnter, Action onExit)
    {
        _player = player;

        _onEnter = onEnter;
        _onExit = onExit;

        if(null != _champion)
        {
            _champion.Show(new EMTeamMember.MemberSkillData(player._mobaPlayerChampion._champion.id, player._teamMember.GetHeroSkillLevel(player._mobaPlayerChampion._champion.id)));
        }

        if (null != _level)
            _level.text = "Lv " + player.GetLevel();

        if (null != _hp)
            _hp.localScale = new Vector3(player._currentHp / player._hp, 1, 1);
    }

    public void Select(bool select)
    {
        Utility.SetActive(_select, select);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(null != _onEnter)
            _onEnter(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if(null != _onExit)
            _onExit();
    }
}
