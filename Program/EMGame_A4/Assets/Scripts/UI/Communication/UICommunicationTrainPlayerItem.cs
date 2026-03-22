using UnityEngine;
using System.Collections.Generic;

public class UICommunicationTrainPlayerItem : MonoBehaviour
{
    public UITeamMemberHead _memberHead;

    public UIExpBar _exp;

    public UIEnduranceBar _endurance;

    public GameObject _select, _busy, _notEnough;

    private int _member, _enduranceValue;

    private bool _selected;

    public List<UICommunicationTrainHeroItem> _heroes;

    public List<string> _selectedHeroes { get; private set; }

    public void Show(int member, int endurance, bool selected, List<string> heroes)
    {
        Utility.SetActive(gameObject, true);

        _member = member;
        _enduranceValue = endurance;
        _selected = selected;
        _selectedHeroes = heroes;

        EMTeamMember teamMember = GameManager.Instance._game.GetTeamMember(member);

        _memberHead.Show(teamMember);

        _exp.ShowBar(teamMember.experienceCurrent, teamMember._data.experienceMax);

        if (teamMember.enduranceCurrent < endurance)
            _endurance.ShowBar(teamMember.enduranceCurrent, teamMember._data.endurance);
        else
            _endurance.ShowCostBar(teamMember.enduranceCurrent, teamMember._data.endurance, -endurance);

        Utility.SetActive(_notEnough, teamMember.enduranceCurrent < endurance);

        if (GameManager.Instance._game._trainingManager.IsMemberHaveQuickTrainingData(member))
        {
            Utility.SetActive(_select, false);
            Utility.SetActive(_busy, true);

            foreach (var item in _heroes)
            {
                item.Show(null);
            }
        }
        else
        {
            Utility.SetActive(_select, selected);
            Utility.SetActive(_busy, false);

            if (null != heroes)
            {
                for (int i = 0; i < _heroes.Count; i++)
                {
                    _heroes[i]._button.enabled = true;
                    if (i < heroes.Count)
                    {
                        _heroes[i].Show(heroes[i]);
                    }
                    else
                    {
                        _heroes[i].Show(null);
                    }
                }
            }
            
            if(!selected)
            {
                for (int i = 0; i < _heroes.Count; i++)
                {
                    _heroes[i]._button.enabled = false;
                }
            }
        }
    }

    private int _heroPosition;
    public void SelectHero(GameObject obj)
    {
        if (_selected)
        {
            _heroPosition = int.Parse(obj.name);

            UIManager.Instance.Command(UIOperation.Show, UIModelName.CommunicationTrainHeroSelect, UIManager.CanvasType.top, _member, this);
        }
    }

    public void DeleteHero(GameObject obj)
    {
        if (null != _selectedHeroes)
        {
            int index = int.Parse(obj.name);
            if(index < _selectedHeroes.Count)
            {
                _selectedHeroes.RemoveAt(index);
            }
            Show(_member, _enduranceValue, true, _selectedHeroes);
        }
    }

    public void OnSelectFinish(string result)
    {
        if (_selectedHeroes == null)
            _selectedHeroes = new List<string>();

        if(_selectedHeroes.Count > _heroPosition)
        {
            _selectedHeroes[_heroPosition] = result;
        }
        else
        {
            _selectedHeroes.Add(result);
        }

        Show(_member, _enduranceValue, true, _selectedHeroes);
    }
}
