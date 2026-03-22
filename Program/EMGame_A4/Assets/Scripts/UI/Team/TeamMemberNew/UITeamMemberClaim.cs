using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UITeamMemberClaim : MonoBehaviour
{
    public UIScalePanel _scaleBtn;
    public RectTransform _content;
    public List<UIContractPlayerItem> _claims;

    public void Show(EMTeamMember member)
    {
        List <LuaManager.CfgTeamMemberClaim> cfgTeamMemberClaim = new List<LuaManager.CfgTeamMemberClaim>();
        for (int i = 0; i < member._data.TeamClaim.Length; i++)
        {
            cfgTeamMemberClaim.Add(LuaManager.Instance.GetTeamMemberClaim(member._data.TeamClaim[i]));
        }

        bool[] isNegotiateList = new bool[cfgTeamMemberClaim.Count];
        for (int i = 0; i < cfgTeamMemberClaim.Count; i++)
        {
            isNegotiateList[i] = EMTeamMember.IsClaimAchieve(member, GameManager.Instance._game.GetPlayerTeam(), cfgTeamMemberClaim[i]);
        }

        for (int i = 0; i < cfgTeamMemberClaim.Count; i++)
        {
            if(i>= _claims.Count)
            {
                UIContractPlayerItem go = Instantiate(_claims[0]);
                _claims.Add(go);
                go.transform.SetParent(_claims[0].transform.parent.transform);
                go.transform.localPosition = Vector3.zero;
                go.transform.localScale = Vector3.one;
                go.gameObject.SetActive(true);
            }

            _claims[i].Show(cfgTeamMemberClaim[i].GetDesc(member._data.game, member._data.nation), isNegotiateList[i]);
        }

        _content.GetComponent<UIContentResize>().Init();

    }

    void Update()
    {
        if (_scaleBtn._heightShow != 37 + (int)_content.sizeDelta.y)
        {
            _scaleBtn._heightShow = 37 + (int)_content.sizeDelta.y;
            _scaleBtn.ReSetPanel();
        }
    }
}
