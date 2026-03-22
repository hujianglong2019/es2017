using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UITeamCoach : MonoBehaviour
{
    public UITeamCoachItem[] _items;
    public GameObject _recruiting;
    public Text _recruitTime;
    public RectTransform _recruitProgress;

    public void ShowUnlock(List<int> position)
    {
        for (int i = 0; i < _items.Length; i++)
        {
            _items[i].Show(position.Contains(i));
        }
    }

    public void Show()
    {
        foreach (var item in _items)
        {
            item.Show();
        }

        if (null != _recruiting)
        {
            int time = GameManager.Instance._game._staffManager.CoachRecruitTime;
            if (time > 0)
            {
                _recruiting.SetActive(true);
                _recruitTime.text = string.Format(Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.LEFTDAYS"), time.ToString());
                int recruitTime = LuaManager.Instance.GetStaffRecruit(GameManager.Instance._game._staffManager.CoachRecruitID).time;
                _recruitProgress.localScale = new Vector3((float)(recruitTime - time) / recruitTime, 1, 1);
            }
            else
            {
                _recruiting.SetActive(false);
            }
        }
    }

    public void OpenStaffCenter()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.StaffCenter, UIManager.CanvasType.normal);
    }

    public void SeekCoach()
    {
        if (GameManager.Instance._game._staffManager.CoachRecruitTime > 0)
            return;

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.StaffRecruit, UIManager.CanvasType.normal, EMStaffType.Coach);
    }
}
