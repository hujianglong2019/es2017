using UnityEngine;
using System.Collections;

public class UICustomProgressBar : MonoBehaviour
{
    public RectTransform _container;
    public RectTransform _progress;
	
    public void Show(float progress)
    {
        _progress.sizeDelta = new Vector2(_container.sizeDelta.x * progress, _progress.sizeDelta.y);
    }
}
