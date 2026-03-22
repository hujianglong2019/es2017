using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;
using LuaInterface;
using System.Collections.Generic;

public class UICompetitionKDA : MonoBehaviour
{
    public UITeamMemberItemBaseinfo _baseinfo;
    //public Text Kill;
    public Text KillValue;
    //public Text Death;
    public Text DeathValue;
    //public Text Assist;
    public Text AssistValue;
    //public Text Rating;
    public Text RatingValue;

    private EMMatch.DMatchResultPerson[] MembersData = new EMMatch.DMatchResultPerson[5];
    public void Show(EMMatch.DMatchResultPerson[] _data)
    {
        MembersData = _data;
        float HighstKDA = 0;
        EMMatch.DMatchResultPerson HighstPerson = new EMMatch.DMatchResultPerson();
        if (_data == null)
            return;
        for (int i = 0; i < MembersData.Length; i++)
        {
            if (CalculateKDA(MembersData[i]) > HighstKDA)
            {
                HighstKDA = CalculateKDA(MembersData[i]);
                HighstPerson = MembersData[i];
            }
            else if (CalculateKDA(MembersData[i]) == HighstKDA)
            {
                if (MembersData[i].kill > HighstPerson.kill)
                {
                    HighstKDA = CalculateKDA(MembersData[i]);
                    HighstPerson = MembersData[i];
                }
            }
        }

        if(HighstPerson.teamMemberId == 0) //胜者方评分全为0 则取经济最高的选手作为MVP
        {
            int maxEco = int.MinValue, index = 0;
            for (int i = MembersData.Length - 1; i >= 0; i--)
            {
                if(MembersData[i].eco > maxEco)
                {
                    index = i;
                    maxEco = MembersData[i].eco;
                }
            }
            HighstPerson = MembersData[index];
        }

        showInfo(HighstPerson);
    }

    float CalculateKDA(EMMatch.DMatchResultPerson person)
    {
        return person.rating;
    }

    public void showInfo(EMMatch.DMatchResultPerson person)
    {
        if (_baseinfo != null && person != null)
            _baseinfo.Show(GameManager.Instance.GetTeamMember(person.teamMemberId));
        //if (Kill != null)
        //{
        //    Kill.text = Language.Instance.GetText("word.killall");
        //}

        if (KillValue != null)
        {
            KillValue.text = person.kill.ToString("0.0");
        }

        //if (Death != null)
        //{
        //    Death.text = Language.Instance.GetText("word.deadall");
        //}

        if (DeathValue != null)
        {
            DeathValue.text = person.dead.ToString("0.0");
        }

        //if (Assist != null)
        //{
        //    Assist.text = Language.Instance.GetText("word.assistall");
        //}

        if (AssistValue != null)
        {
            AssistValue.text = person.assist.ToString("0.0");
        }

        //if (Rating != null)
        //{
        //    Rating.text = Language.Instance.GetText("word.rating");
        //}

        if (RatingValue != null)
        {
            RatingValue.text = person.rating.ToString("0.00");
        }
    }
}
