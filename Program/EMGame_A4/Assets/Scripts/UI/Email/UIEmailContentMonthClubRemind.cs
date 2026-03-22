using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIEmailContentMonthClubRemind : UIEmailContentItem
{
    public UIScalePanel _scaleTrain, _scaleRelation, _scaleMorale, _scaleObserver;
    public RectTransform _textTrain, _contentTrain, _buttonTrain;
    public RectTransform _textRelation, _contentRelation, _buttonRelation;
    public RectTransform _textMorale, _contentMorale, _buttonMorale;
    public RectTransform _textObserver, _contentObserver, _buttonObserver;
    public List<RectTransform> _rowTrain, _rowRelation, _rowMorale, _rowObserver;

    private EmailData.MonthCupRemindData _info;

    public void OnTrainClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Training, UIManager.CanvasType.normal);
    }

    public void OnRelationClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.TeamRelationManager, UIManager.CanvasType.normal, GameManager.Instance._game.GetPlayerTeam()._data.id, null);
    }

    public void OnObserverClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Transfer, UIManager.CanvasType.normal);
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent, data);

        _info = data.data as EmailData.MonthCupRemindData;

        ShowTrainInfo(_info._trainMembers);
        ShowRelationInfo(_info._relations);
        ShowMoraleInfo(_info._moraleMembers);
        ShowObserverInfo(_info._observers);
    }

    private List<Transform> ShowRow(int count, List<RectTransform> rowList, ref float height)
    {
        List<Transform> result = new List<Transform>();

        int rowCount = rowList[0].childCount;
        int row = count % rowCount == 0 ? count / rowCount : (count / rowCount + 1);
        for (int i = 0; i < row; i++)
        {
            if (i >= rowList.Count)
            {
                RectTransform newRow = Instantiate(rowList[0]);
                newRow.SetParent(rowList[0].parent);
                newRow.localScale = Vector3.one;
                newRow.localPosition = Vector3.zero;
                newRow.anchoredPosition = new Vector2(rowList[0].anchoredPosition.x, rowList[0].anchoredPosition.y - i * rowList[0].sizeDelta.y);
                rowList.Add(newRow);
            }
            rowList[i].gameObject.SetActive(true);
            if (i != row - 1) //非最后一排全部显示
            {
                for (int j = 0; j < rowCount; j++)
                {
                    Transform child = rowList[i].GetChild(j);
                    child.gameObject.SetActive(true);
                    result.Add(child);
                }
            }
            else //最后一排视情况显示
            {
                int childNum = count % rowCount == 0 ? rowCount : count % rowCount;
                for (int j = 0; j < childNum; j++)
                {
                    Transform child = rowList[i].GetChild(j);
                    child.gameObject.SetActive(true);
                    result.Add(child);
                }
                for (int j = childNum; j < rowCount; j++)
                {
                    rowList[i].GetChild(j).gameObject.SetActive(false);
                }
            }
        }
        for (int i = row; i < rowList.Count; i++)
        {
            rowList[i].gameObject.SetActive(false);
        }

        height = rowList[0].sizeDelta.y * row;

        return result;
    }

    private void ShowTrainInfo(List<int> members)
    {
        if(null == members || members.Count == 0)
        {
            _scaleTrain._target.gameObject.SetActive(false);
        }
        else
        {
            _scaleTrain._target.gameObject.SetActive(true);

            float rowHeight = 0;
            List<Transform> trainTrans = ShowRow(members.Count, _rowTrain, ref rowHeight);
            for (int i = 0; i < trainTrans.Count; i++)
            {
                trainTrans[i].GetComponent<UITeamMemberItemBaseinfo>().Show(GameManager.Instance._game.GetTeamMember(members[i]));
            }

            _buttonTrain.anchoredPosition = new Vector2(_buttonTrain.anchoredPosition.x, -(_textTrain.sizeDelta.y + rowHeight + _scaleTrain._heightStart));

            _scaleTrain._heightShow = _scaleRelation._heightStart + (int)(rowHeight + _textTrain.sizeDelta.y + _buttonTrain.sizeDelta.y) + 1;
            _scaleTrain.ReSetPanel();
        }
    }

    private void ShowRelationInfo(List<EmailData.MonthCupRemindData.MonthCupRemindRelationData> relations)
    {
        if (null == relations || relations.Count == 0)
        {
            _scaleRelation._target.gameObject.SetActive(false);
        }
        else
        {
            _scaleRelation._target.gameObject.SetActive(true);

            float rowHeight = 0;
            List<Transform> relationTrans = ShowRow(relations.Count, _rowRelation, ref rowHeight);
            for (int i = 0; i < relations.Count; i++)
            {
                relationTrans[i].GetChild(0).GetComponent<UITeamMemberItemBaseinfo>().Show(GameManager.Instance._game.GetTeamMember(relations[i].member1));
                relationTrans[i].GetChild(1).GetComponent<UITeamMemberItemBaseinfo>().Show(GameManager.Instance._game.GetTeamMember(relations[i].member2));
                relationTrans[i].GetChild(2).GetComponent<UITeamRelationText>().Show(EMTeamMember.GetRelationState(relations[i].relationValue));
            }

            _buttonRelation.anchoredPosition = new Vector2(_buttonRelation.anchoredPosition.x, -(_textRelation.sizeDelta.y + rowHeight + _scaleRelation._heightStart));

            _scaleRelation._heightShow = _scaleRelation._heightStart + (int)(rowHeight + _textRelation.sizeDelta.y + _buttonRelation.sizeDelta.y) + 1;
            _scaleRelation.ReSetPanel();
        }
    }

    private void ShowMoraleInfo(List<int> members)
    {
        if (null == members || members.Count == 0)
        {
            _scaleMorale._target.gameObject.SetActive(false);
        }
        else
        {
            _scaleMorale._target.gameObject.SetActive(true);

            float rowHeight = 0;
            List<Transform> moraleTrans = ShowRow(members.Count, _rowMorale, ref rowHeight);
            for (int i = 0; i < moraleTrans.Count; i++)
            {
                moraleTrans[i].GetComponent<UITeamMemberItemBaseinfo>().Show(GameManager.Instance._game.GetTeamMember(members[i]));
            }

            _buttonMorale.anchoredPosition = new Vector2(_buttonMorale.anchoredPosition.x, -(_textMorale.sizeDelta.y + rowHeight + _scaleMorale._heightStart));

            _scaleMorale._heightShow = _scaleMorale._heightStart + (int)(rowHeight + _textMorale.sizeDelta.y + _buttonMorale.sizeDelta.y) + 1;
            _scaleMorale.ReSetPanel();
        }
    }

    private void ShowObserverInfo(List<int> observers)
    {
        if (null == observers || observers.Count == 0)
        {
            _scaleObserver._target.gameObject.SetActive(false);
        }
        else
        {
            _scaleObserver._target.gameObject.SetActive(true);

            float rowHeight = 0;
            List<Transform> observerTrans = ShowRow(observers.Count, _rowObserver, ref rowHeight);
            for (int i = 0; i < observerTrans.Count; i++)
            {
                observerTrans[i].GetComponent<UIStaffHead>().Show(observers[i]);
            }

            _buttonObserver.anchoredPosition = new Vector2(_buttonObserver.anchoredPosition.x, -(_textObserver.sizeDelta.y + rowHeight + _scaleObserver._heightStart));

            _scaleObserver._heightShow = _scaleRelation._heightStart + (int)(rowHeight + _textObserver.sizeDelta.y + _buttonObserver.sizeDelta.y) + 1;
            _scaleObserver.ReSetPanel();
        }
    }
}
