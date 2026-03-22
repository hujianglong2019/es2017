using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerNavStatusAbility : MonoBehaviour
{
    public Text _progressText;
    public RectTransform _progress;
    public float _progressMax = 381.9f;
    public Transform _frontItem, _backItem;

    protected List<Transform> _frontItems, _backItems;

    void Awake()
    {
        _frontItem.gameObject.SetActive(false);
        _backItem.gameObject.SetActive(false);

        _frontItems = new List<Transform>();
        _backItems = new List<Transform>();
    }

    public void Show(EMCareerCharacter character, int ability, int expCurrent, int expMax)
    {
        _progressText.text = expCurrent + "/" + expMax;
        _progress.sizeDelta = new Vector2((float)expCurrent / expMax * _progressMax, _progress.sizeDelta.y);

        int max = GameManager.Instance._careerGame._player.GetCharacterAbilityMaxLevel(character);

        for (int i = 0; i < max; i++)
        {
            if(i >= _frontItems.Count)
            {
                Transform front = Instantiate(_frontItem);
                Utility.SetParent(front, _frontItem.parent);
                _frontItems.Add(front);
                Transform back = Instantiate(_backItem);
                Utility.SetParent(back, _backItem.parent);
                _backItems.Add(back);
            }

            Utility.SetActive(_backItems[i].gameObject, true);
            Utility.SetActive(_frontItems[i].gameObject, i < ability);
        }

        for (int i = max; i < _frontItems.Count; i++)
        {
            Utility.SetActive(_backItems[i].gameObject, false);
            Utility.SetActive(_frontItems[i].gameObject, false);
        }
    }
}
