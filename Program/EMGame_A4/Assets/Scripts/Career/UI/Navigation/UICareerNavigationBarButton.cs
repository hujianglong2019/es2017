using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerNavigationBarButton : MonoBehaviour
{
    public Button _button;
    public RectTransform _rect;
    public Text _text;
    public Image _image;

    public void SetActive(bool active)
    {
        if(active)
        {
            _button.interactable = false;
            //_rect.anchoredPosition = new Vector2(_rect.anchoredPosition.x, -48.8f);
            _rect.DOAnchorPosY(-48.8f, 0.5F);
            _text.DOColor(Color.white, 0.5f);
            _image.DOColor( new Color(118f / 255, 97f / 255, 76f / 255),0.5f);
        }
        else
        {
            _button.interactable = true;
            _rect.DOAnchorPosY(-62f, 0.5F);
            //_rect.anchoredPosition = new Vector2(_rect.anchoredPosition.x, -62f);
            _text.DOColor(new Color(0.5f, 0.5f, 0.5f, 0.5f), 0.5f);
            _image.DOColor(new Color(0.5f, 0.5f, 0.5f, 0.5f), 0.5f);
        }
    }
}
