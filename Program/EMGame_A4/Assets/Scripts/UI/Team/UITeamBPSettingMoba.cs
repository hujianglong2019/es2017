using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UITeamBPSettingMoba : MonoBehaviour
{
    public Toggle _fullAuto, _customAuto, _hand;
    public Text _hint;
    public List<UITeamBPSettingMobaHeroItem> _banHeroes;
    public UIScrollView2 _scroll;
    public Image _mask;
    private EMTeam _team;
    private List<EMTeamMember> _members;
    private bool _init;

    void Init()
    {
        if (!_init)
        {
            _fullAuto.onValueChanged.AddListener((b) => 
            { if (b)
                {
                    GameManager.Instance._game._bpStep = BPStepType.FullAuto;
                    UpdateHint(BPStepType.FullAuto);
                }
            });
            _customAuto.onValueChanged.AddListener((b) => 
            { if (b)
                {
                    GameManager.Instance._game._bpStep = BPStepType.CustomAuto;
                    UpdateHint(BPStepType.CustomAuto);
                }
            });
            _hand.onValueChanged.AddListener((b) => 
            { if (b)
                {
                    GameManager.Instance._game._bpStep = BPStepType.Hand;
                    UpdateHint(BPStepType.Hand);
                }
            });

            _members = new List<EMTeamMember>();
            _scroll.Init(new UIScrollView2.ItemUpdateDeleget(OnScrollItemUpdate));

            _init = true;
        }
    }

    void UpdateHint(BPStepType bpType)
    {
        switch(bpType)
        {
            case BPStepType.FullAuto:
                _hint.ShowText("STRINGS.UI.MOBA_BP.FULLAUTOHINT");
                _mask.gameObject.SetActive(true);
                break;
            case BPStepType.Hand:
                _hint.ShowText("STRINGS.UI.MOBA_BP.MANUALHINT");
                _mask.gameObject.SetActive(true);
                break;
            case BPStepType.CustomAuto:
                _hint.ShowText("STRINGS.UI.MOBA_BP.CUSTOMAUTOHINT");
                _mask.gameObject.SetActive(false);
                break;
            default:
                _hint.ShowText("STRINGS.UI.MOBA_BP.FULLAUTOHINT");
                _mask.gameObject.SetActive(true);
                break;
        }
    }

    bool OnScrollItemUpdate(bool init, int index, GameObject item)
    {
        if (_team == null)
            return false;

        if (index >= _members.Count)
            return false;

        if (!init)
        {
            item.name = index.ToString();
            item.GetComponent<UITeamTacticMOBAPlayerItem>().Show(index, _team, _members[index], _scroll, false);

            if (index < 5)
            {
                string gameType = "STRINGS.CONFIG.POSITION_" + EMGameType.MOBA.ToString().ToUpper() + ".";
                item.GetComponent<UITeamTacticMOBAPlayerItem>()._playerPosition.ShowText(gameType + ((EMGamePositionMoba)index).ToString().ToUpper());
            }
            else
            {
                item.GetComponent<UITeamTacticMOBAPlayerItem>()._playerPosition.ShowText("STRINGS.UI.MOBA_BP.BENCH");
            }
        }

        return true;
    }

	public void Show(EMTeam team)
    {
        Init();

        switch (GameManager.Instance._game._bpStep)
        {
            case BPStepType.FullAuto:
                _fullAuto.isOn = true;
                _customAuto.isOn = _hand.isOn = false;
                break;
            case BPStepType.CustomAuto:
                _customAuto.isOn = true;
                _fullAuto.isOn = _hand.isOn = false;
                break;
            case BPStepType.Hand:
                _hand.isOn = true;
                _customAuto.isOn = _fullAuto.isOn = false;
                break;
        }

        _team = team;
        _members.Clear();
        for (int i = 0;  i < _team._data.members.Count; i ++)
        {
            _members.Add(GameManager.Instance._game.GetTeamMember(_team._data.members[i]));
        }

        for (int i = 0; i < _banHeroes.Count; i++)
        {
            if(i < _team._data.banList.Length)
            {
                _banHeroes[i].Show(_team._data.banList[i]);
            }
            else
            {
                _banHeroes[i].Show(0);
            }
        }

        _scroll.Reload(_members.Count);
    }
}
