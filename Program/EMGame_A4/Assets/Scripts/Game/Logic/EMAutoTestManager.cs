using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class EMAutoTestManager : SingletonSpawningMonoBehaviour<EMAutoTestManager>
{
    public enum ActionType
    {
        ButtonClick,
    }

    [Serializable]
    public class Action
    {
        public string _actionTarget;
        public ActionType _actionType;
        public EmailType _emailType;
        [HideInInspector]
        public Button _buttonTarget;
    }

    [Serializable]
    public class TestEvent
    {
        public bool _enable;
        public UIModelName _ui;
        public List<Action> _actions;
    }

    public float _deltaTime = 0.1f;

    public List<TestEvent> _commonEvents;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }


    private float _timer;
    void Update()
    {
        _timer += Time.deltaTime;
        if(_timer >= _deltaTime)
        {
            _timer = 0;

            if(null != UIManager.Instance.GetUI(UIModelName.Dialog) && UIManager.Instance.GetUI(UIModelName.Dialog).gameObject.activeSelf)
            {
                (UIManager.Instance.GetUI(UIModelName.Dialog) as UIDialog).OnClickConfirm();
            }

            if (MobaGame.Exists)
            {
                if(MobaGame.Instance._bPlay && !MobaUIController.Instance.Finishing)
                    MobaUIController.Instance._btnFinish.onClick.Invoke();
                if(MobaUIMain.Instance.End)
                    MobaUIController.Instance._btnFinish.onClick.Invoke();
            }
            else if(CSGameManager.Exists)
            {
                if(CSUIDagger.Instance.DaggerFinish)
                {
                    CSUIDagger.Instance.FinishDaggerImmediately();
                    if (!CSUIFpsSimMain.Instance.Finishing)
                        CSUIFpsSimMain.Instance._btnFinish.onClick.Invoke();
                    if(CSUIFpsSimMain.Instance.End)
                        CSUIFpsSimMain.Instance._btnFinish.onClick.Invoke();
                }
            }
            else
            {
                for (int i = 0; i < _commonEvents.Count; i++)
                {
                    if (UIManager.Instance.UIExists(_commonEvents[i]._ui) && UIManager.Instance.GetUI(_commonEvents[i]._ui, UIManager.CanvasType.normal).gameObject.activeSelf)
                    {
                        if (_commonEvents[i]._ui != UIModelName.Email)
                        {
                            for (int j = 0; j < _commonEvents[i]._actions.Count; j++)
                            {
                                if (null == _commonEvents[i]._actions[j]._buttonTarget)
                                {
                                    _commonEvents[i]._actions[j]._buttonTarget = UIManager.Instance.GetUI(_commonEvents[i]._ui, UIManager.CanvasType.normal).transform.Find(_commonEvents[i]._actions[j]._actionTarget).GetComponent<Button>();
                                }

                                if (null == _commonEvents[i]._actions[j]._buttonTarget)
                                {
                                    Debug.LogError("Connot find " + _commonEvents[i]._ui + " (" + _commonEvents[i]._actions[j]._actionTarget + ")");
                                    continue;
                                }

                                if (_commonEvents[i]._actions[j]._buttonTarget.gameObject.activeInHierarchy && _commonEvents[i]._actions[j]._buttonTarget.interactable)
                                    _commonEvents[i]._actions[j]._buttonTarget.onClick.Invoke();
                            }
                        }
                        else
                        {
                            UIEmailContent emailContent = (UIManager.Instance.GetUI(UIModelName.Email, UIManager.CanvasType.normal) as UIEmail)._content;
                            for (int j = 0; j < _commonEvents[i]._actions.Count; j++)
                            {
                                if (null == _commonEvents[i]._actions[j]._buttonTarget)
                                {
                                    if(null == emailContent.GetContentItem(_commonEvents[i]._actions[j]._emailType).transform.Find(_commonEvents[i]._actions[j]._actionTarget))
                                        Debug.LogError("Connot find " + _commonEvents[i]._ui + " (" + _commonEvents[i]._actions[j]._emailType + " - " + _commonEvents[i]._actions[j]._actionTarget + ")");
                                    _commonEvents[i]._actions[j]._buttonTarget = emailContent.GetContentItem(_commonEvents[i]._actions[j]._emailType).transform.Find(_commonEvents[i]._actions[j]._actionTarget).GetComponent<Button>();
                                }

                                if (null == _commonEvents[i]._actions[j]._buttonTarget)
                                {
                                    Debug.LogError("Connot find " + _commonEvents[i]._ui + " (" + _commonEvents[i]._actions[j]._actionTarget + ")");
                                    continue;
                                }

                                if (_commonEvents[i]._actions[j]._buttonTarget.gameObject.activeInHierarchy && _commonEvents[i]._actions[j]._buttonTarget.interactable)
                                {
                                    if (_commonEvents[i]._actions[j]._emailType == EmailType.LeagueSponsorGet)
                                        (emailContent.GetContentItem(_commonEvents[i]._actions[j]._emailType) as UIEmailContentItemSponsor).Select(0);
                                    _commonEvents[i]._actions[j]._buttonTarget.onClick.Invoke();
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
