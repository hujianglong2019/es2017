using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;

public class UICareerResultRelation : MonoBehaviour
{
    public Text _name, _level;
    public UIExpBar _progress;

    private float _startValue;
    private float _endValue;
    private float _currentValue;
    private Tweener _hideTween;
    private Action _callback;

    public void Show(uint npcID, float value, Action callback)
    {
        _callback = callback;
        EMCareerNPC npc = GameManager.Instance._careerGame.GetNPC(npcID);
        if(npc!=null)
        {
            _startValue = GameManager.Instance._careerGame._player.GetRelationValue(npcID);
            if(_startValue==100)
            {
                GameManager.Instance._careerGame._player.AddRelation(npcID, -100);
                _startValue = 0;
            }
            _endValue = GameManager.Instance._careerGame._player.GetRelationValue(npcID)+value;
            _endValue = Mathf.Clamp(_endValue, 0, 100);
            Utility.SetActive(this.gameObject, true);
            _name.ShowText(XL.Game.Language.Language.Instance.GetText(npc.CfgNPC._relationTag));
            _level.text = GameManager.Instance._careerGame._player.GetRelationLevel(npcID).ToString();
            _currentValue = _startValue;
            _progress.ShowBar(_startValue / 10, 10);
            this.GetComponent<CanvasGroup>().alpha = 1;
            _hideTween = this.GetComponent<CanvasGroup>().DOFade(0, 0.5F).SetDelay(1F).OnComplete(
                    delegate {
                        Utility.SetActive(this.gameObject, false);
                        Utility.SetActive(this.transform.parent.gameObject, false);
                        if (_callback != null)
                        _callback();
                    }
                );
            _hideTween.Pause();
        }
        else
        {
            Utility.SetActive(this.gameObject, false);
        }
    }

    private void FixedUpdate()
    {
        float speed = (_endValue - _startValue)/2F;
        _currentValue = _currentValue + Time.fixedDeltaTime * speed;
        if (_currentValue > _endValue)
            _currentValue = _endValue;
        _progress.ShowBar(_currentValue / 10, 10);

        if(_currentValue == _endValue && !_hideTween.IsPlaying())
            _hideTween.Play();
    }
}
