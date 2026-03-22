using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections.Generic;

public class UINavigation : MonoBehaviour
{
    public List<Button> _buttons;

    public Button _btnLeft, _btnRight;

    public float _gap;

    private int _count;

    public void RegisterLeftRightBtn(UnityAction leftCallback, UnityAction rightCallback)
    {
        if(null != _btnLeft)
        {
            _btnLeft.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, leftCallback);
        }
        if (null != _btnRight)
        {
            _btnRight.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, rightCallback);
        }
    }

    public void Show(int count, int startIndex = 1)
    {
        for (int i = 0; i < count; i++)
        {
            if(i < _buttons.Count)
            {
                _buttons[i].gameObject.SetActive(true);
            }
            else
            {
                Button newButton = Instantiate(_buttons[0]);
                newButton.transform.SetParent(transform);
                newButton.transform.localScale = Vector3.one;
                newButton.transform.localPosition = Vector3.zero;
                newButton.gameObject.name = (i + 1).ToString();
                newButton.GetComponentInChildren<Text>().text = (i + 1).ToString();
                newButton.gameObject.SetActive(true);
                _buttons.Add(newButton);
            }

            _buttons[i].interactable = (i + 1 != startIndex);
        }
        for (int i = count; i < _buttons.Count; i++)
        {
            _buttons[i].gameObject.SetActive(false);
        }

        _count = count;
        ResetPosition(count);
    }

    void ResetPosition(int count)
    {
        float width = _buttons[0].GetComponent<RectTransform>().sizeDelta.x;
        float startX = 0;
        if(count % 2 == 0)
        {
            startX = -(count / 2 - 0.5f) * (width + _gap);
        }
        else
        {
            if (count > 1)
            {
                startX = -count / 2 * (width + _gap);
            }
            else
                startX = 0;
        }

        for (int i = 0; i < count; i++)
        {
            _buttons[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(startX + (width + _gap) * i , 0);
        }
    }

    public void OnButtonClick(Button b)
    {
        foreach (var item in _buttons)
        {
            item.interactable = item.GetInstanceID() != b.GetInstanceID();
        }
    }

    public void ChangeToIndex(int index)
    {
        for (int i = 0; i < _count; i++)
        {
            _buttons[i].interactable = (i + 1 != index);
        }
    }
}
