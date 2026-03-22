using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;
using TMPro;

 
public class UIDialogSystemSentItem : MonoBehaviour {

    public GameObject _person1;
    public UITeamMemberHead _head1;
    public UITextEffectPro _msg1;

    public GameObject _person2;
    public UIClubIcon _clubIcon;
    public UITextEffectPro _msg2;
    public Button[] _msgSelects;

    public GameObject _tip;
    public UITextEffectPro _tipMsg;

    public Action<EMDialogSent> OnShowMsgEnd;

    private EMDialogSent _sentData;

    void HideAll()
    {
        Utility.SetActive(_person1, false);
        Utility.SetActive(_person2, false);
        Utility.SetActive(_tip, false);
    }

    public void ShowSent(EMDialogSent sent)
    {
        Utility.SetActive(this.gameObject, true);

        _sentData = sent;

        HideAll();

        if(sent.isHint)
        {
            ShowTip(sent);
        }
        else if (sent.personId!=0)
        {
            ShowPerson1(sent);
        }
        else
        {
            ShowPerson2(sent);
        }
    }

    void ShowTip(EMDialogSent sent)
    {
        Utility.SetActive(_tip, true);
 
        _tipMsg._textStr = sent.GetMsg();
        _tipMsg.StartEffect();
        _tipMsg.OnEffectEnd = OnEffectEnd;
    }

    void ShowPerson1(EMDialogSent sent)
    {
        Utility.SetActive(_person1, true);

        EMTeamMember member = GameManager.Instance._game.GetTeamMember(sent.personId);
        _head1.Show(member);
        _msg1._textStr = sent.GetMsg();
        _msg1.StartEffect();
        _msg1.OnEffectEnd = OnEffectEnd;
    }

    void OnEffectEnd()
    {
        if (OnShowMsgEnd != null)
            OnShowMsgEnd(_sentData);
    }

    void ShowPerson2(EMDialogSent sent)
    {
        Utility.SetActive(_person2, true);

        _clubIcon.ShowIcon(GameManager.Instance._game.GetPlayerClub());

        //1.普通对话
        if (sent.option.Count==0)
        {
            Utility.SetActive(_msg2.transform.parent.gameObject, true);
            _msg2._textStr = sent.GetMsg();
            _msg2.StartEffect();
            _msg2.OnEffectEnd = OnEffectEnd;

            foreach (var op in _msgSelects)
            {
                Utility.SetActive(op.gameObject, false);
            }
        }
        //选项对话
        else if (sent.option.Count > 0)
        {
            Utility.SetActive(_msg2.transform.parent.gameObject, false);
            foreach (var op in _msgSelects)
            {
                Utility.SetActive(op.gameObject, false);
            }

            for(int i=0;i< sent.option.Count;i++)
            {
                _msgSelects[i].gameObject.name = i.ToString();
                int index = i;
                _msgSelects[i].onClick.AddListener(delegate () { this.OnMsgSelected(index); });
                _msgSelects[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>().text =Language.Instance.GetText(sent.option[i]);
                Utility.SetActive(_msgSelects[i].gameObject, true);
            }
        }
    }


    void OnMsgSelected(int index)
    {
        int i = index;

        _sentData.selectOption = index;

        Utility.SetActive(_msg2.transform.parent.gameObject, true);
        _msg2._textStr =_sentData.GetMsg();
        _msg2.StartEffect();
        _msg2.OnEffectEnd = OnEffectEnd;

        foreach (var op in _msgSelects)
        {
            Utility.SetActive(op.gameObject, false);
        }
    }

}
