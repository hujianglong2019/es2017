using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using UnityEngine;
using LuaInterface;

namespace XL.Game.Language
{

    public class Language : SingletonSpawningMonoBehaviour<Language>
    {
        public int _languageIndex;
        private List<string> _sensitiveWords;
        public int CurrentLanguage
        {
            get {

                if (GameManager.Exists && GameManager.Instance._isSteam)
                    return PlayerPrefs.GetInt("Language", 0);
                else
                    return PlayerPrefs.GetInt("Language", 1);
            }
            set {
                PlayerPrefs.SetInt("Language", value);
                _languageIndex = value;
                LuaManager.Instance.LoadLanguage(_languageIndex);
            }
        }

        protected override void Awake()
        {
            base.Awake();
            _sensitiveWords = new List<string>((Resources.Load("Lua/SensitiveWords") as TextAsset).text.Split('、'));

            for (int i = _sensitiveWords.Count - 1; i >= 0; i --)
            {
                if (_sensitiveWords[i] == "")
                    _sensitiveWords.RemoveAt(i);
            }
        }

        void Start()
        {
            LuaManager.Instance.InitLocalization();
            LanguageManager.Instance.Init();

            if (!PlayerPrefs.HasKey("Language"))
            {
                //默认语言，后面需要根据地理位置，或者steam的语言设置来选择默认语言
                if(GameManager.Instance._isSteam)
                    PlayerPrefs.SetInt("Language", 0);
                else  PlayerPrefs.SetInt("Language", 1);
            }
            CurrentLanguage = CurrentLanguage;
        }

        public string GetText(string text)
        {
            if (text == "" || text == null)
                return "";

            if (!text.Contains("."))
                return text;

            text = text.Trim();
            string colon =  text.Substring(text.Length - 1);
            if(colon==":")
            {
                text = text.Substring(0, text.Length - 1).Trim();
                colon = " :";
            }
            else
            {
                colon = "";
            }

            string value = LanguageManager.Instance.GetText(text.ToUpper());
            if (string.IsNullOrEmpty(value))
                value = LuaManager.Instance.GetLocalizaitonStr(text,CurrentLanguage);
            return value + colon;
        }

        public bool ContainSensitiveWords(string words)
        {
            string result = words;

            if (words == Language.Instance.GetText("STRINGS.UI.LOGIN.CONTAINSENSITIVE"))
                return true;

            if (_sensitiveWords.Contains(words))
                return true;

            if (_sensitiveWords.Contains(words.ToLower()))
                return true;

            if (_sensitiveWords.Contains(words.ToUpper()))
                return true;

            return false;
        }
    }


}
