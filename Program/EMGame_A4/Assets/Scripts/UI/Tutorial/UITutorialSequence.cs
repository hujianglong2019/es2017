using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections.Generic;

public class UITutorialSequence : MonoBehaviour {

    public string _sequenceName;

    public enum TutorialStepType
    {
        Common,
        FPS,
        MOBA,
    }
    public UnityAction OnTutorialEnd;

    /// <summary>
    /// 引导的显示层级控制
    /// </summary>
    private UIManager.CanvasType _canvasType;
    private GameObject _sourceParent;

    private List<UITutorialStep> _steps;
    private int _stepIndex;
    private bool _init;

    public UITutorialStep CurrentSetp
    {
        get
        {
            if(_stepIndex < _steps.Count)
                return _steps[_stepIndex];
            return null;
        }
    }

    public bool StartTutorial(GameObject sourceParent,UIManager.CanvasType canvasType)
    {
        _canvasType = canvasType;
        _sourceParent = sourceParent;

        Init();

        ///检查是否开启引导，是否已经被引导过
        if ( GameManager.Instance._gameMode == GameMode.Club && !GameManager.Instance._game._tutorial || null == GameManager.Instance.GetTutorialManager())
        {
            return false;
        }

        if (GameManager.Instance._gameMode == GameMode.Career)
        {
            return false;
        }

        bool bTutorial = GameManager.Instance.GetTutorialManager().CheckTutorial(_sequenceName);
        if (bTutorial)
        {
            return false;
        }

        UIManager.Instance.Command(UIOperation.Show, UIModelName.Tutorial, _canvasType, this);
        Utility.SetActive(this.gameObject, true);
        _stepIndex = 0;
        ShowStep(_stepIndex);

        return true;
    }


    void Init()
    {
        _steps = new List<UITutorialStep>();
        for(int i=0;i<this.transform.childCount;i++)
        {
            UITutorialStep step = this.transform.GetChild(i).GetComponent<UITutorialStep>();
            if(step!=null)
            {
                step._sourceParent = this._sourceParent;
                _steps.Add(step);
                Utility.SetActive(step.gameObject, false);
            }
        }
    }
 
    void NextStep() 
    {
        _stepIndex++;
        if(_stepIndex < _steps.Count)
        {
            ShowStep(_stepIndex);
        }
        else
        {
            TutorialEnd();
        }
    }

    void ShowStep(int index)
    {
        if (index >= _steps.Count)
        {
            return;
        }

        if (_steps[index]._gameType == TutorialStepType.Common || _steps[index]._gameType.ToString().Equals(GameManager.Instance.GetPlayerTeam()._data.game.ToString()))
        {
            _steps[index].OnTutorialStepEnd = OnTutorialStepEnd;
            _steps[index].Show();
        }
        else
        {
            NextStep();
        }
    }

    void TutorialEnd()
    {
        ///引导结束 恢复到原来的层级，设置为已经引导过
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.Tutorial, _canvasType,this);

        this.transform.SetParent(this._sourceParent.transform);
        this.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        this.GetComponent<RectTransform>().localScale = Vector3.one;
        this.transform.SetAsLastSibling();
        GameManager.Instance.GetTutorialManager().CloseTutorial(_sequenceName);

        Utility.SetActive(this.gameObject, false); 

        if (OnTutorialEnd != null)
            OnTutorialEnd();
    }

    void OnTutorialStepEnd()
    {
        NextStep();
    }

}
