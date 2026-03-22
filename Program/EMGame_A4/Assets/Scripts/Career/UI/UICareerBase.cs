using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UICareerBase : UIBase
{
    public bool _closeByESC = true;

    public override void Open(params object[] argument)
    {
        if(!gameObject.activeSelf)
            UIManager.Instance._careerUICount++;

        base.Open(argument);

        ShowBottomBar();
    }

    public override void Reopen()
    {
        base.Reopen();

        ShowBottomBar();
    }

    public override void Hide()
    {

    }

    public override void Close(params object[] argument)
    {
        if (gameObject.activeSelf)
            UIManager.Instance._careerUICount--;

        base.Close(argument);

        HideBottomBar();
    }

    protected virtual void ShowBottomBar()
    {
        UIManager.Instance.ShowCareerBottomBar(this, true);
        ShowExtroBottomButtons();
    }

    protected virtual void HideBottomBar()
    {
        UIManager.Instance.HideCareerBottomBar();
    }

    protected virtual void ShowExtroBottomButtons()
    {

    }

    protected override void Update()
    {
        base.Update();
        UpdateHotKey();
    }

    protected virtual bool UpdateHotKey()
    {
        if (UIManager.Instance._UIListTop.Count > 0)
        {
            if (UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] != this)
            {
                return false;
            }
        }

        return true;
    }

    public void PlayClickSound()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Click, false, 0);
    }
}
