//using UnityEngine;
//using System.Collections;
//using XL.Game.Language;

//public class UIClub : UIBase
//{
//    protected EMClub _club;

//    public UIClubHome _home;
//    public UIFacility _facility;
//    public UIClubFinance _finance;
//    public UIClubAchievement _achievement;

//    protected UICenter _center;

//    protected override void Awake()
//    {
//        base.Awake();

//        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
//        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
//        _center.GetComponent<RectTransform>().SetAsFirstSibling();
//        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;
//        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
//        _center._title.text = Language.Instance.GetText("word.club");

//        _center._tabsName = new string[2];
//        _center._tabsName[0] = "word.home";
//        _center._tabsName[1] = "word.facility";
 
//        _center._tabsView = new RectTransform[2];
//        _center._tabsView[0] = _home.GetComponent<RectTransform>();
//        _center._tabsView[1] = _facility.GetComponent<RectTransform>();
//        _center.ShowTime(false);

//        _center._tabs[0].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Home);
//        _center._tabs[1].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Facility);
//    }

//    void Home()
//    {
//        _home.Show(_club);
//    }

//    void Facility()
//    {
//        _facility.Show(_club);
//    }

//    void Finance()
//    {

//    }

//    void Achievement()
//    {

//    }

//    void BtnClose()
//    {
//        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.Club, UIManager.CanvasType.normal,"");
//    }

//    public override void Close(params object[] argument)
//    {
//        base.Close(argument);
//    }

//    public override void Open(params object[] argument)
//    {
//        base.Open(argument);

//        _club = GameManager.Instance._game.GetPlayerClub();
        
//        if (argument[0].ToString() == "email")
//        {
//            _center.ShowView(1);
//            Facility();
//        }
//        else
//        {
//            _center.ShowView(0);
//            Home();
//        }
//    }

//    public override void Reopen()
//    {
//        base.Reopen();

//        if(_home.gameObject.activeSelf)
//        {
//            Home();
//        }
//    }
//}
