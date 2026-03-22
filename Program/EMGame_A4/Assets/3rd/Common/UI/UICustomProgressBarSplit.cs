using UnityEngine;
using System.Collections;

public class UICustomProgressBarSplit : MonoBehaviour
{
    public RectTransform _container;
    public RectTransform[] _split;
    public RectTransform _progress;

    private float[] _splitWeight;

    private void OnEnable()
    {
        //StopCoroutine("test");
        //StartCoroutine("test");
    }

    IEnumerator test()
    {
        Show(0.0f);

        yield return new WaitForSeconds(1);

        Show(0.1f);

        yield return new WaitForSeconds(1);

        Show(0.2f);

        yield return new WaitForSeconds(1);

        Show(0.3f);

        yield return new WaitForSeconds(1);

        Show(0.4f);

        yield return new WaitForSeconds(1);

        Show(0.5f);

        yield return new WaitForSeconds(1);

        Show(0.6f);

        yield return new WaitForSeconds(1);

        Show(0.7f);
        yield return new WaitForSeconds(1);

        Show(0.8f);

        yield return new WaitForSeconds(1);

        Show(0.9f);

        yield return new WaitForSeconds(1);

        Show(1f);

        yield return new WaitForSeconds(1);
    }

    public void Show(float progress)
    {
        _splitWeight = new float[_split.Length];
        for (int i = 0; i < _splitWeight.Length; i++)
        {
            _splitWeight[i] = 1f / _splitWeight.Length;
        }

        progress = Mathf.Clamp(progress, 0f, 1f);

        int count = 0;
        for(int i=0;i< _splitWeight.Length;i++)
        {
            if (progress > _splitWeight[i])
            {
                count = i+1;
                progress -= _splitWeight[i];

                if(i == _splitWeight.Length-1)
                {
                    count = i;
                    progress = _splitWeight[i];
                    break;
                }
            }
            else break;
        }
        _progress.sizeDelta = new Vector2(_split[count].anchoredPosition.x + _split[count].sizeDelta.x * _splitWeight.Length * progress, _progress.sizeDelta.y);
    }
}
