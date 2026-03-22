using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIHeroBanPickChange : MonoBehaviour
{
    public UIHeroBanPick _heroBP;
    public List<UIHeroPoolItem> _heroes;

    protected List<UIHeroBanPick.BPData> bpData;
    protected int _index;

    void Awake()
    {
        EventTriggerListener.Get(this.gameObject).onEnter = OnEnter;
        EventTriggerListener.Get(this.gameObject).onExit = OnExit;
    }

    void OnEnter(GameObject obj)
    {

    }

    void OnExit(GameObject obj)
    {
        gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        //if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        if (Input.GetMouseButtonDown(1))
        {
            gameObject.SetActive(false);
        }
    }

    public void Show(GameObject go)
    {
        bool heroChangeEnable = UIHeroBanPick.BPManagerInstance.state == UIHeroBanPick.BPState.Finish;
        if (!heroChangeEnable)
            return;

        int index = int.Parse(go.name);
        GetComponent<RectTransform>().anchoredPosition = go.GetComponent<RectTransform>().anchoredPosition + new Vector2(0, -88f);

        bpData = _heroBP._bpDataBlue;
        _index = index;

        int current = 0;
        for (int i = 0; i < bpData.Count; i++)
        {
            if(i != index)
            {
                _heroes[current].gameObject.name = i.ToString();
                _heroes[current].Show(new EMTeamMember.MemberSkillData(bpData[i].hero, bpData[index].member.GetHeroSkillLevel(bpData[i].hero)));
                current++;
            }
        }

        gameObject.SetActive(true);
    }

    public void Select(GameObject go)
    {
        int index = int.Parse(go.name);

        //Exchange
        int hero = bpData[_index].hero;
        bpData[_index].hero = bpData[index].hero;
        bpData[index].hero = hero;

        _heroBP.ResetScrollMember();

        gameObject.SetActive(false);
    }
}
