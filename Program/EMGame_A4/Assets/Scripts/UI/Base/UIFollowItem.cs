using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class UIFollowItem : MonoBehaviour
{
    public Image line;
    public Text _player;
    public Text _fansNum;

    public void Show(int index,int MobaMemberCount,List<EMTeamMember> SortMemberList)
    {
        if (GameManager.Instance._game.GetPlayerTeams().Count == 1)
        {
            if (index < MobaMemberCount + 1)
            {
                if (index == 0)
                {
                    if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.MOBA)
                        _player.text = "MOBA";
                    else
                        _player.text = "FPS";

                    _player.color = new Color32(111, 255, 243, 255);
                    _fansNum.text = "";
                    this.GetComponent<Image>().enabled = true;
                }
                else
                {
                    _player.text = SortMemberList[index - 1]._data.nickName;
                    _fansNum.text = SortMemberList[index - 1].Followers.ToString();
                    _fansNum.color = Utility.ShowFansColor(index-1);
                    line.gameObject.SetActive(true);
                }
            }
        }
        else
        {
            if (index < MobaMemberCount + 1)
            {
                if (index == 0)
                {
                    _player.text = "MOBA";
                    _player.color = new Color32(111, 255, 243, 255);
                    _fansNum.text = "";
                    this.GetComponent<Image>().enabled = true;
                }
                else
                {
                    _player.text = SortMemberList[index - 1]._data.nickName;
                    _fansNum.text = SortMemberList[index - 1].Followers.ToString();
                    _fansNum.color = Utility.ShowFansColor(index - 1);
                    line.gameObject.SetActive(true);
                }
            }
            else
            {
                if (index == MobaMemberCount + 1)
                {
                    _player.text = "FPS";
                    _player.color = new Color32(111, 255, 243, 255);
                    _fansNum.text = "";
                    this.GetComponent<Image>().enabled = true;
                }
                else
                {
                    _player.text = SortMemberList[index - 2]._data.nickName;
                    _fansNum.text = SortMemberList[index - 2].Followers.ToString();
                    _fansNum.color = Utility.ShowFansColor(index - 1);
                    line.gameObject.SetActive(true);
                }
            }
        }
        
    }
}

 