using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class EMMobaWarChessHeroHud : MonoBehaviour
{
    public RectTransform _rect, _rectParent;

    private EMMobaWarChessRole _role;
    public Vector2 _hpSize = new Vector2(108, 14);
    public RectTransform _hpValue;
    public Image _skill;
    public List<UICareerChampionBattleBuff> _buffers;

    public Color _redHP, _blueHP;

    public RectTransform _tip;
    public GameObject _tipOp, _tipSelf;

    //private void Awake()
    //{
    //    _hpSize = _hpValue.sizeDelta;
    //}

    public void Init(EMMobaWarChessRole role)
    {
        float w = _hpSize.x * role._player._currentHp / role._player._hp;
        _hpValue.sizeDelta = new Vector2(w, _hpSize.y);
        _hpValue.GetComponent<Image>().color = role._player._side == 1 ? _redHP : _blueHP;
        _role = role;

        EMMobaWarChessRoleRender roleRender = EMMobaWarChessManager.Instance._render.GetRoleByData(role);
        if (null != roleRender)
            roleRender._hud = this;

        CfgCareerTalent cfgTalent = EMMobaWarChessManager.Instance.GetCfgTalent(role._player._mobaPlayerChampionNew._skillAttack);
        if (null != cfgTalent)
            _skill.sprite = cfgTalent._imageIcon;

        foreach (var item in _buffers)
        {
            Utility.SetActive(item.gameObject, false);
        }

        _role._onBuffChanged = OnBuffChanged;
        OnBuffChanged();

        _tip.localScale = new Vector3(1, 0, 1);
    }

    void OnDisable()
    {
        DOTween.Kill(_tip);
    }

    private void Update()
    {
        if(_role._player.IsDead())
        {
            gameObject.SetActive(false);
            return;
        }

        float w = _hpSize.x * _role._player._currentHp / _role._player._hp;
        _hpValue.sizeDelta = new Vector2(w, _hpSize.y);

        EMMobaWarChessRoleRender roleRender = EMMobaWarChessManager.Instance._render.GetRoleByData(_role);
        if (null == roleRender)
        {
            gameObject.SetActive(false);
            return;
        }

        Vector3 worldPosition = roleRender._hpPoint.transform.position;
        Vector3 screenPosition = EMMobaWarChessManager.Instance._render._gameCamera.WorldToScreenPoint(worldPosition);
        _rect.anchoredPosition = ScreenPointToUIPoint(this.GetComponentInParent<Canvas>(), screenPosition);
    }

    Vector2 ScreenPointToUIPoint(Canvas canvas, Vector3 ScreenPoint)
    {
        Vector2 v_new;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_rectParent, ScreenPoint, canvas.worldCamera, out v_new);
        return v_new;
    }

    void OnBuffChanged()
    {
        for (int i = 0; i < 4; i++)
        {
            if(i < _role._buffs.Count)
            {
                _buffers[i].Show(_role._buffs[i], _role._player);
            }
            else
            {
                Utility.SetActive(_buffers[i].gameObject, false);
            }
        }
    }

    public float GetDistanceToCamera()
    {
        if (_role._player.IsDead())
            return float.MaxValue;

        EMMobaWarChessRoleRender roleRender = EMMobaWarChessManager.Instance._render.GetRoleByData(_role);
        if(null == roleRender)
            return float.MaxValue;

        Vector3 worldPosition = roleRender.transform.position;
        float distance = Vector3.Distance(worldPosition, EMMobaWarChessManager.Instance._render._gameCamera.transform.position);
        return distance;
    }

    public void ShowTip(bool isOp)
    {
        _tip.DOScaleY(1, 0.1f).SetEase(Ease.OutBack);
        _tipOp.SetActive(isOp);
        _tipSelf.SetActive(!isOp);
    }

    public void HideTip()
    {
        _tip.DOScaleY(0, 0.1f);
    }
}
