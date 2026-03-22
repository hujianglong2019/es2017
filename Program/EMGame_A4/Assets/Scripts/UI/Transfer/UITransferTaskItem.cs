using UnityEngine;
using System.Collections;

public class UITransferTaskItem : MonoBehaviour
{
    public UIStaffHead _staffHead;
    public UIStaffObserverSeek _taskSeek;
    public UIStaffObserverInvestigateItem[] _taskInvestigate;

    public float[] _oneInvestigate, _twoInvestigate, _threeInvestigate;

    private RectTransform[] _taskInvestigateRect;

    public void Show(EMStaffObserver observer)
    {
        _staffHead.Show(observer);

        if(null != _taskSeek)
        {
            _taskSeek.Show(observer);
        }

        if(null != _taskInvestigate && _taskInvestigate.Length > 0)
        {
            if(null == _taskInvestigateRect)
            {
                _taskInvestigateRect = new RectTransform[_taskInvestigate.Length];
                for (int i = 0; i < _taskInvestigate.Length; i++)
                {
                    _taskInvestigateRect[i] = _taskInvestigate[i].GetComponent<RectTransform>();
                }
            }

            if(observer._investigateTask.Count == 1)
            {
                _taskInvestigate[0].Show(observer);
                _taskInvestigateRect[0].anchoredPosition = new Vector2(_taskInvestigateRect[0].anchoredPosition.x, _oneInvestigate[0]);

                _taskInvestigate[1].gameObject.SetActive(false);
                _taskInvestigate[2].gameObject.SetActive(false);
            }
            else if(observer._investigateTask.Count == 2)
            {
                _taskInvestigate[0].Show(observer);
                _taskInvestigateRect[0].anchoredPosition = new Vector2(_taskInvestigateRect[0].anchoredPosition.x, _twoInvestigate[0]);

                _taskInvestigate[1].gameObject.SetActive(true);
                _taskInvestigate[2].gameObject.SetActive(false);

                _taskInvestigate[1].Show(observer);
                _taskInvestigateRect[1].anchoredPosition = new Vector2(_taskInvestigateRect[1].anchoredPosition.x, _twoInvestigate[1]);
            }
            else if (observer._investigateTask.Count == 3)
            {
                _taskInvestigate[0].Show(observer);
                _taskInvestigateRect[0].anchoredPosition = new Vector2(_taskInvestigateRect[0].anchoredPosition.x, _threeInvestigate[0]);

                _taskInvestigate[1].gameObject.SetActive(true);
                _taskInvestigate[2].gameObject.SetActive(true);

                _taskInvestigate[1].Show(observer);
                _taskInvestigateRect[1].anchoredPosition = new Vector2(_taskInvestigateRect[1].anchoredPosition.x, _threeInvestigate[1]);
                _taskInvestigate[2].Show(observer);
                _taskInvestigateRect[2].anchoredPosition = new Vector2(_taskInvestigateRect[2].anchoredPosition.x, _threeInvestigate[2]);
            }
        }
    }
}
