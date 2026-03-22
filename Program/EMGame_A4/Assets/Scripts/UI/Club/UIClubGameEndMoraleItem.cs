using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using TMPro;

public class UIClubGameEndMoraleItem : MonoBehaviour
{
    public TMPro.TextMeshProUGUI _textMeshName;
    public Image _icon;
    public Image _iconOgr;
    public Text _emotionTextOrg, _emotionTextNow;
    public Image _emotionBgOrg, _emotionBgNow;
    public Text _tip;

    public void Show(EMTeamMember member, string emotionStr , string emotionStrOrg)
    {
        this.gameObject.SetActive(true);

        if (_textMeshName != null)
        {
            _textMeshName.text = "<link=\"ai_teammember:" + member._data.id.ToString() + "\">" + member._data.nickName + "</link>";
        }

        if (emotionStr == null)
            emotionStr = "";

        if (emotionStrOrg == null || !Enum.IsDefined(typeof(EmotionState), emotionStrOrg))
            emotionStrOrg = member.emotion.ToString();

        if (Enum.IsDefined(typeof(EmotionState), emotionStr))
        {
            EmotionState emotion = (EmotionState)Enum.Parse(typeof(EmotionState), emotionStr);
            EmotionState emotionOgr = (EmotionState)Enum.Parse(typeof(EmotionState), emotionStrOrg);

            _emotionTextOrg.ShowText("STRINGS.CONFIG.EMOTION." + emotionStrOrg.ToUpper());
            _emotionTextNow.ShowText("STRINGS.CONFIG.EMOTION." + emotionStr.ToUpper());
            _emotionBgOrg.color = UITeamMemberEmotionItem.GetEmotionBgColor(emotionStrOrg);
            _emotionBgNow.color = UITeamMemberEmotionItem.GetEmotionBgColor(emotionStr);

            if (emotion == EmotionState.Calm)
            {
                //平静
                _icon.sprite = ResourceManager.FindSprite("UI/common", "face_7");
            }
            else if (emotion == EmotionState.Excited)
            {
                //兴奋
                _icon.sprite = ResourceManager.FindSprite("UI/common", "face_6");
            }
            else
            {
                //低落
                _icon.sprite = ResourceManager.FindSprite("UI/common", "face_8");
            }
            _icon.gameObject.SetActive(true);

            if (emotionOgr == EmotionState.Calm)
            {
                //平静
                _iconOgr.sprite = ResourceManager.FindSprite("UI/common", "face_7");
            }
            else if (emotionOgr == EmotionState.Excited)
            {
                //兴奋
                _iconOgr.sprite = ResourceManager.FindSprite("UI/common", "face_6");
            }
            else
            {
                //低落
                _iconOgr.sprite = ResourceManager.FindSprite("UI/common", "face_8");
            }
            _iconOgr.gameObject.SetActive(true);

            if (_tip != null)
                _tip.gameObject.SetActive(false);

          
        }
        else if (_tip != null)
        {
            _tip.gameObject.SetActive(true);
            _tip.ShowText("STRINGS.UI.EMAIL.GAMEEND.NOCHANGE");
            _icon.gameObject.SetActive(false);
        }

        //_icon.sprite = ResourceManager.FindSprite("UI/common", "morale");

        //this.gameObject.SetActive(true);
        //switch (member.moraleState)
        //{
        //    case MoraleState.High:
        //        _icon.color = new Color(0, 1, 0, 1);
        //        _icon.transform.localEulerAngles = new Vector3(0, 0, 0);
        //        break;
        //    case MoraleState.Good:
        //        _icon.color = new Color(0.5f, 1, 0, 1);
        //        _icon.transform.localEulerAngles = new Vector3(0, 0, -45);
        //        break;
        //    case MoraleState.Normal:
        //        _icon.color = new Color(1, 1, 0, 1);
        //        _icon.transform.localEulerAngles = new Vector3(0, 0, -90);
        //        break;
        //    case MoraleState.Bad:
        //        _icon.color = new Color(1, 0.5f, 0, 1);
        //        _icon.transform.localEulerAngles = new Vector3(0, 0, -135);
        //        break;
        //    case MoraleState.Poor:
        //        _icon.color = new Color(1, 0, 0, 1);
        //        _icon.transform.localEulerAngles = new Vector3(0, 0, -180);
        //        break;
        //}
    }
}
