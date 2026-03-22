using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIShowFollows : UIBase, IPointerEnterHandler, IPointerExitHandler
{
    private List<EMTeamMember> SortMemberList;
    private int FirstTeamMemberCount = 0;
    public UIScrollView2 _fansScrollView;
    private Transform _mCanvas;
    private Transform _gamemain;
    public Text _title;
    protected override void Awake()
    {
        base.Awake();
        //_fansScrollView.Init(new UIScrollView2.ItemUpdateDeleget(OnContractItem));
        //_mCanvas = GameObject.Find("Canvas").gameObject.GetComponent<RectTransform>();
        //_gamemain = GameObject.Find("GameMain").gameObject.GetComponent<RectTransform>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //transform.parent.FindChild("GameMain").GetComponent<UIGameMain>()._canClose = false;
        //UIManager.Instance.Command(UIOperation.Show, UIModelName.ShowFollows, UIManager.CanvasType.top);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //UIManager.Instance.Command(UIOperation.Hide, UIModelName.ShowFollows, UIManager.CanvasType.top);
        //_gamemain.SetParent(_mCanvas,false);
        //_gamemain.SetAsFirstSibling();
        //_mCanvas.transform.FindChild("GameMain").GetComponent<UIGameMain>()._canClose = true;
    }

    bool OnContractItem(bool init, int index, GameObject item)
    {
        if (init)
            return false;
        if (GameManager.Instance._game.GetPlayerTeams().Count == 1)
        {
            if (index >= SortMemberList.Count + 1)
                return false;
        }
        else
        {
            if (index >= SortMemberList.Count + 2)
                return false;
        }

        item.gameObject.name = index.ToString();
        item.GetComponent<UIFollowItem>().Show(index, FirstTeamMemberCount, SortMemberList);
        return true;
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        SortMemberList = new List<EMTeamMember>();
        SortMemberList = GameManager.Instance._game.GetPlayerClub().GetAllMember();
        SortMemberList.Sort((x, y) => -(x._data.fans.CompareTo(y._data.fans) + x._data.game.CompareTo(y._data.game) * 2));
        FirstTeamMemberCount = 0;
        if (GameManager.Instance._game.GetPlayerTeams().Count == 1)
        {
            if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.MOBA)
            {
                for (int i = 0; i < SortMemberList.Count; i++)
                {
                    if (SortMemberList[i]._data.game == EMGameType.MOBA)
                        FirstTeamMemberCount++;
                }
                _fansScrollView.Reload(SortMemberList.Count + 1);
            }
            else
            {
                for (int i = 0; i < SortMemberList.Count; i++)
                {
                    if (SortMemberList[i]._data.game == EMGameType.FPS)
                        FirstTeamMemberCount++;
                }
                _fansScrollView.Reload(SortMemberList.Count + 1);
            }
        }
        else
        {
            for (int i = 0; i < SortMemberList.Count; i++)
            {
                if (SortMemberList[i]._data.game == EMGameType.MOBA)
                    FirstTeamMemberCount++;
            }
            _fansScrollView.Reload(SortMemberList.Count + 2);
        }
        _title.text = Language.Instance.GetText("word.fansnum");
    }
}