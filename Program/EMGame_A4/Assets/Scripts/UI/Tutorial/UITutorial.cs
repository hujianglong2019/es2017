using UnityEngine;
using System.Collections.Generic;

public class UITutorial : UIBase
{
    public List<UITutorialSequence> _sequenceList = new List<UITutorialSequence>();

    private bool _isCareer;

    protected override void Awake()
    {
        base.Awake();
    }

    void LateUpdate()
    {
        if(_isCareer)
            transform.SetAsLastSibling();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _isCareer = GameManager.Instance._gameMode == GameMode.Career;

        UITutorialSequence obj = argument[0] as UITutorialSequence;
        _sequenceList.Add(obj);

        obj.transform.SetParent(this.transform);
        obj.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        obj.GetComponent<RectTransform>().localScale = Vector3.one;
        obj.transform.SetAsLastSibling();

        if(_sequenceList.Count>1)
        {
            for(int i=0;i< _sequenceList.Count-1;i++)
            {
               Utility.SetActive(_sequenceList[i].gameObject,false);
            }
        }
    }

    public override void Close(params object[] argument)
    {
        if(argument == null || argument.Length<=0)
        {
            base.Close(argument);
            return;
        }

        UITutorialSequence obj = argument[0] as UITutorialSequence;
        if(_sequenceList.Contains(obj))
            _sequenceList.Remove(obj);

        if (_sequenceList.Count > 0)
        {
            Utility.SetActive(_sequenceList[_sequenceList.Count-1].gameObject, true);
            if(_sequenceList[_sequenceList.Count - 1].CurrentSetp!=null)
                _sequenceList[_sequenceList.Count - 1].CurrentSetp.OnCloseTutoriaDialog();
        }
        else
        {
            base.Close(argument);
        }
    }
}
