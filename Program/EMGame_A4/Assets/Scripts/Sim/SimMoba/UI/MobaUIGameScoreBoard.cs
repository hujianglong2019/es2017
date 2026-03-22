using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;


public class MobaUIGameScoreBoard : MonoBehaviour  {

    public UIClubIcon _teamIcon1;
    public UIClubIcon _teamIcon2;

    public Text _time;

    public Text _kill1;
    public Text _tower1;
    public Text _dragon1;
    public Text _money1;

    public Text _kill2;
    public Text _tower2;
    public Text _dragon2;
    public Text _money2;

    private bool _iconInit;

    void Start()
    {
        
    }

    void Update()
    {
        if(MobaGame.Exists && MobaGame.Instance._bInit)
        {
            if(!MobaGame.Instance._inGameMode && !_iconInit)
            {
                _teamIcon1.ShowIcon(MobaGame.Instance.GetTeam(0)._team.GetClub());
                _teamIcon2.ShowIcon(MobaGame.Instance.GetTeam(1)._team.GetClub());
            }
           
            _time.text = MobaGame.Instance.GetTimeString(1);
            _kill1.text = MobaGame.Instance.GetTeam(0)._statistics._kills.ToString();
            _kill2.text = MobaGame.Instance.GetTeam(1)._statistics._kills.ToString();

            _tower1.text = MobaGame.Instance.GetTeam(0)._statistics._towers.ToString();
            _tower2.text = MobaGame.Instance.GetTeam(1)._statistics._towers.ToString();

            _dragon1.text = MobaGame.Instance.GetTeam(0)._statistics._dragons.ToString();
            _dragon2.text = MobaGame.Instance.GetTeam(1)._statistics._dragons.ToString();

            if(null != _money1)
            {
                _money1.text = ((int)MobaGame.Instance.GetTeam(0).GetTeamMoney()).ToString();
            }

            if (null != _money2)
            {
                _money2.text = ((int)MobaGame.Instance.GetTeam(1).GetTeamMoney()).ToString();
            }
        }
    }
 
}
