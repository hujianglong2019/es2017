using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UITeamMemberEmotionItem : MonoBehaviour
{
    public Text _typeText;
    public Image _typeBg;
    public Image _type;
    public Text _content;
    public Text _time;
    public Button _commutication;

    private EMTeamMember _member;
    private EMTeamMember.EventEmotion _emotion;

    public void Show(EMTeamMember member, int emotionIndex, bool haveDiscount)  
    {
        gameObject.SetActive(true);

        _member = member;

        string time = "";
        bool canCommutication = false;

        if (emotionIndex < member._eventEmotion.Count)
        {
            _emotion = member._eventEmotion[emotionIndex];
            string content = Language.Instance.GetText("STRINGS.CONFIG.EMOTION." + _emotion.type.ToString().ToUpper());

            if (null != _typeText)
            {
                _typeText.ShowText("STRINGS.CONFIG.EMOTION." + _emotion.state.ToString().ToUpper());
            }

            if (_emotion.state == EventEmotionState.Angry)
            {
                //愤怒
                if(null!= _type)
                    _type.sprite = ResourceManager.FindSprite("UI/common", "face_10");

                if (null != _typeBg)
                {
                    _typeBg.color = GetEmotionBgColor("Angry");
                }

                canCommutication = false;
                time = "∞ ";

                string h = Language.Instance.GetText("STRINGS.CONFIG.EMOTION.ANGRYHINT");
                content += "\n<color=#ffa51dd4>"+h+"</color>";
            }
            else
            {
                if (_emotion.waitAndSee)
                {
                    //观望 平静
                    if (null != _type)
                        _type.sprite = ResourceManager.FindSprite("UI/common", "face_7");

                    if (null != _typeText)
                    {
                        _typeText.ShowText("STRINGS.CONFIG.EMOTION.WAITANDSEE");
                    }

                    if (null != _typeBg)
                    {
                        _typeBg.color = GetEmotionBgColor("WaitAndSee");
                    }

                    canCommutication = false;

                    time = _emotion.waitTime.ToString() + " ";

                    string request = "";

                    if(_emotion.type == EventEmotionType.Salary)//工资不满的观望仍然可以再谈
                    {
                        canCommutication = true;
                        request = "\n" + Language.Instance.GetText("STRINGS.DIALOG.LOWSALARY42");
                    }

                    switch(_emotion.waitAndSeeEvent)
                    {
                        case EventEmotionHandleType.GetCupChampion:
                            int cupLevel = int.Parse(_emotion.waitAndSeeEventParam[0]);
                            request = "\n" + string.Format(Language.Instance.GetText("STRINGS.CONFIG.EMOTION.REQUESTGETCUPCHAMPION"), Language.Instance.GetText("STRINGS.UI.CHAMPION." + ((EMCupType)cupLevel).ToString().ToUpper()));
                            break;
                        case EventEmotionHandleType.GetExpectAppearanceRate:
                            request = "\n" + string.Format(Language.Instance.GetText("STRINGS.CONFIG.EMOTION.REQUESTAPPEARANCERATE"), ((int)(member.ExpectAppearanceRate * 100)).ToString() + "%");
                            break;
                        case EventEmotionHandleType.GetTeamMemberClaim:
                            int claimId = int.Parse(_emotion.waitAndSeeEventParam[0]);
                            request = "\n" + Language.Instance.GetText(LuaManager.Instance.GetTeamMemberClaim(claimId).GetDesc(_member._data.game,_member._data.nation));
                            break;
                    }

                    content += request;

                    string h = Language.Instance.GetText("STRINGS.CONFIG.EMOTION.WAITTOSEETOANGRYHINT");
                    content += "\n<color=#ffa51dd4>" + h +"</color>";
                }
                else
                {
                    //不满
                    if (null != _type)
                        _type.sprite = ResourceManager.FindSprite("UI/common", "face_9");
                    if (null != _typeBg)
                    {
                        _typeBg.color = GetEmotionBgColor("Discontent");
                    }
                    canCommutication = true;
                    time = _emotion.DiscontentTime.ToString() + " ";
                }

            }

            if(null != _time)
                _time.text = time + Language.Instance.GetText("STRINGS.UI.BUSINESS.DAYS");


            _content.text = content;
        }
        else
        {
            int ei = emotionIndex - member._eventEmotion.Count;

            if(member.AllEmotions.ContainsKey((EmotionType)ei))
            {
                time = member.AllEmotions[(EmotionType)ei].keepTime.ToString() + " ";
                _content.ShowText(member.AllEmotions[(EmotionType)ei].desc);

                canCommutication = false;

                EMTeamMember.Emotion em = member.AllEmotions[(EmotionType)ei];

                if (null != _typeText)
                {
                    _typeText.ShowText("STRINGS.CONFIG.EMOTION." + em.state.ToString().ToUpper());
                }
                if (em.state == EmotionState.Excited)
                {
                    if (null != _type)
                        _type.sprite = ResourceManager.FindSprite("UI/common", "face_6");
                    if (null != _typeBg)
                    {
                        _typeBg.color = GetEmotionBgColor("Excited");
                    }
                }
                else if (em.state == EmotionState.Low || em.state == EmotionState.Sad)
                {
                    if (null != _type)
                        _type.sprite = ResourceManager.FindSprite("UI/common", "face_8");
                    if (null != _typeBg)
                    {
                        _typeBg.color = GetEmotionBgColor("Sad");
                    }
                }
                else
                {
                    if (null != _type)
                        _type.sprite = ResourceManager.FindSprite("UI/common", "face_7");
                    if (null != _typeBg)
                    {
                        _typeBg.color = GetEmotionBgColor("");
                    }
                }

                if (member.AllEmotions[(EmotionType)ei].desc == "" || member.AllEmotions[(EmotionType)ei].desc == null)
                    gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
 
        if (null != _commutication)
            _commutication.interactable = canCommutication;

        if (null != _time)
            _time.text = time + Language.Instance.GetText("STRINGS.UI.BUSINESS.DAYS");
    }

    public void Commutication()
    {
        if(null != _emotion)
        {
            GameManager.Instance._game._dialogEventManager.RemoveForEmotion(_member, _emotion.id);

            EMDialogEvent dialogEvent = new EMDialogEvent();
            dialogEvent.senderID = _member._data.id;
            dialogEvent.type = _emotion.dialogType;
            dialogEvent.emotionEventID = _emotion.id;

            UIManager.Instance.Command(UIOperation.Show, UIModelName.DialogSystem, UIManager.CanvasType.top, dialogEvent);
        }
    }

    public static Color GetEmotionBgColor(string type)
    {
        switch(type)
        {
            case "Excited":
                return new Color(89f/255, 141f/255, 48f/255);
            case "WaitAndSee":
            case "Calm":
                return new Color(155f / 255, 115f / 255, 46f / 255);
            case "Angry":
                return new Color(143f / 255, 45f / 255, 46f / 255);
            case "Discontent":
            case "Sad":
            case "Low":
                return new Color(155f / 255, 78f / 255, 46f / 255);

        }
        return new Color(155f / 255, 115f / 255, 46f / 255);
    }
}
