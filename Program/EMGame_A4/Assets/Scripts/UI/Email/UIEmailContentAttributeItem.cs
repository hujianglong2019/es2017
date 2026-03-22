using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentAttributeItem : UIScrollView2Item
{
    public UITeamMemberHead _memberHead;
    public Transform _originalValue;
    public Transform _addValue;
    public Transform _addValueIcon;
    public Transform _reduceValue;
    public Transform _reduceValueIcon;
    public Text _haveNoTrain;

    public void Show(EmailData.AttributeData emailData, int page)
    {
        EMTeamMember et = GameManager.Instance._game.GetTeamMember(emailData.playerID);
        _haveNoTrain.gameObject.SetActive(true);
        _haveNoTrain.color = Color.white;

        if (!emailData.haveTrain)
        {
            if (GameManager.Instance._game._trainingManager.GetTraningData(et._data.id)._trainingPlan.id > 0)
            {
                _haveNoTrain.ShowText("STRINGS.UI.EMAIL.TRAIN.ISTRAINING");
                _haveNoTrain.color = Color.yellow;
            }
            else
            {
                _haveNoTrain.ShowText("STRINGS.UI.EMAIL.TRAIN.HAVENOTRAIN");
            }
        }
        else
        {
            if (emailData.trainingPlanID == 0)
            {
                _haveNoTrain.ShowText("STRINGS.UI.EMAIL.TRAIN.FINISHEDTRAINING");
            }
            else
            {
                _haveNoTrain.ShowText(LuaManager.Instance.GetTrainingPlanData(emailData.trainingPlanID).GetName());
            }
            _haveNoTrain.color = Color.green;
        }

        _memberHead.Show(et);

        float[] charge = new float[5];
        float[] reduce = emailData.LastMonthReduce;
        charge = emailData.LastMonthAdd;

        if (charge.Length > 5)
            System.Array.Resize(ref charge, 5);

        int attLength = 0;
        if (page != 0)
            attLength = emailData.OriAttribute.Length - page * 6;
        else
            attLength = charge.Length;

        if (reduce == null)
        {
            reduce = new float[emailData.LastMonthReduce.Length];
        }

        for (int i = 0; i < _originalValue.childCount; i++)
        {
            _originalValue.GetChild(i).GetComponent<Text>().text = "";
            _addValueIcon.GetChild(i).Find("up").gameObject.SetActive(false);
            _addValueIcon.GetChild(i).Find("cp").gameObject.SetActive(false);
            _addValue.GetChild(i).GetComponent<Text>().text = "";
        }
        for (int i = 0; i < _reduceValueIcon.childCount; i++)
        {
            _reduceValue.GetChild(i).GetComponent<Text>().text = "";
            _reduceValueIcon.GetChild(i).Find("down").gameObject.SetActive(false);
            _reduceValueIcon.GetChild(i).Find("cp").gameObject.SetActive(false);
        }

        for (int i = 0; i < attLength; i++)
        {
            _originalValue.GetChild(i).GetComponent<Text>().text = Mathf.FloorToInt(emailData.OriAttribute[page * 6 + i]).ToString();
            if (Mathf.Abs(charge[page * 6 + i]) < 0.01)
            {
                _addValueIcon.GetChild(i).Find("up").gameObject.SetActive(false);
                _addValueIcon.GetChild(i).Find("cp").gameObject.SetActive(true);
                _addValue.GetChild(i).gameObject.SetActive(false);
            }
            else
            {
                _addValue.GetChild(i).gameObject.SetActive(true);
                if (charge[page * 6 + i] > 0)
                {
                    _addValueIcon.GetChild(i).Find("up").gameObject.SetActive(true);
                    _addValueIcon.GetChild(i).Find("cp").gameObject.SetActive(false);
                    _addValue.GetChild(i).GetComponent<Text>().text = charge[page * 6 + i].ToString("0.00");
                    _addValue.GetChild(i).GetComponent<Text>().color = Color.green;
                }
                else
                {
                    _addValueIcon.GetChild(i).Find("up").gameObject.SetActive(false);
                    _addValueIcon.GetChild(i).Find("cp").gameObject.SetActive(false);
                    _addValue.GetChild(i).GetComponent<Text>().text = charge[page * 6 + i].ToString("0.00");
                    _addValue.GetChild(i).GetComponent<Text>().color = Color.red;
                }
            }
            if (Mathf.Abs(reduce[page * 6 + i]) < 0.01)
            {
                _reduceValueIcon.GetChild(i).Find("down").gameObject.SetActive(false);
                _reduceValueIcon.GetChild(i).Find("cp").gameObject.SetActive(true);
            }
            else
            {
                if (reduce[page * 6 + i] > 0)
                {
                    _reduceValueIcon.GetChild(i).Find("down").gameObject.SetActive(true);
                    _reduceValueIcon.GetChild(i).Find("cp").gameObject.SetActive(false);
                    _reduceValue.GetChild(i).GetComponent<Text>().text = reduce[page * 6 + i].ToString("0.00");
                    _reduceValue.GetChild(i).GetComponent<Text>().color = Color.red;
                }
            }
        }
    }
}
