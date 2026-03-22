using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentItem : MonoBehaviour
{
    public EmailType type;
    protected UIEmailContent _baseContent;

    protected bool _init = false;
    protected EmailData _data;
    protected Button _confirm;
    protected GameObject _confirmShineBG;

    protected virtual void Init()
    {
        _init = true;
    }

    public virtual void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        if (!_init)
            Init();

        _data = data;
        _baseContent = baseContent;
        _baseContent.GetButton(-1);
        _baseContent._sender.Show(_data.GetTitle(), _data.sender);

        Utility.SetActive(this.gameObject, true);

        if (_data.bMustResponed)
        {
            _confirm = _baseContent.GetButton(0);
            _confirm.onClick.RemoveAllListeners();
            _confirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickConfirm);
            _confirm.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.WORD.CONFIRM");
            _confirmShineBG = _confirm.transform.GetChild(1).gameObject;

            if (_data.Responed == true)
            {
                _confirm.interactable = false;
                _confirmShineBG.SetActive(false);
                _confirm.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.WORD.CONFIRMED");
            }
            else
            {
                _confirm.interactable = true;
                _confirmShineBG.SetActive(true);

                if (GameManager.Instance._game.GameSetting.GetEmailAuto(data.tpye))
                {
                    StopCoroutine("Confirm");
                    StartCoroutine("Confirm");
                }
            }
        }
        
        this.enabled = true;
    }

    IEnumerator Confirm()
    {
        yield return new WaitForEndOfFrame();
        if(_data.bMustResponed && !_data.Responed)
            OnClickConfirm();
    }

    public virtual void OnClickConfirm()
    {
        _data.Responed = true;
        _confirm.interactable = false;
        _confirm.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.WORD.CONFIRM");
        _confirmShineBG.SetActive(false);
    }
}
