using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UICareerPlayerSelectItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public UICareerPreMatchPlayerItem _player;

    public GameObject _selected;

    public void OnPointerEnter(PointerEventData eventData)
    {
        _selected.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _selected.SetActive(false);
    }

    public void Show(int memberID)
    {
        if (memberID > 0)
            _player.Show(GameManager.Instance._careerGame.GetNPC((uint)memberID));
        else
            _player.Show(GameManager.Instance._careerGame._player);
    }
}
