using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamMemberAwardItem : MonoBehaviour
{

    //个人荣誉的数据 存放在赛事那边好呢，还是跟着个人走？
    private int _competitionDataId;

    public Text _year;
    public Text _comptitionName;
    public Text _award;

    public void Show(int id)
    {
        _competitionDataId = id;

        EMSeason cpData =  GameManager.Instance._game.GetSeason(_competitionDataId);

        if(_year!=null)
        {
            _year.text = cpData._startYear.ToString();
            _comptitionName.text = GameManager.Instance._game.GetCompetition(cpData._competitionId).Const.name;
        }

        if (_comptitionName != null)
        {
            _comptitionName.text = GameManager.Instance._game.GetCompetition(cpData._competitionId).Const.name;
        }

        if (_award != null)
        {
            _award.text = "";
        }
    }

   
}
