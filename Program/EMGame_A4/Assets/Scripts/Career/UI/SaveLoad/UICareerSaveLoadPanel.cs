using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerSaveLoadPanel : MonoBehaviour
{
    public Text _title;
    public Button _btnConfirm;
    public Button _btnDelete;
    public UIScrollViewLayoutGroup _scroll;

    private Career.SaveLoad.SaveFileInfo[] _files;
    private UICareerSaveLoad.SaveLoadType _type;
    public int _currentIndex;

    private void Awake()
    {
        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnConfirm);
        _btnDelete.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnDelete);
    }

    public void SelectIndex(int index)
    {
        _currentIndex = index;
        _scroll.Refresh();
        RectTransform item = _scroll.GetItem(index);
        if (item != null)
        {
            item.gameObject.GetComponent<UICareerSaveLoadItem>().Select(true);
        }

        Utility.SetActive(_btnConfirm.gameObject, true);

        if (_files[_currentIndex] != null)
            Utility.SetActive(_btnDelete.gameObject, true);
        else Utility.SetActive(_btnDelete.gameObject, false);
    }

    public void Refresh()
    {
        GameManager.Instance._saveSystemCareer.Refresh();
        Career.SaveLoad.SaveFileInfo[] gameDatafilesCloud = GameManager.Instance._saveSystemCareer._saveFileListCloud;
        Show(gameDatafilesCloud,_type);
    }

    void OnConfirm()
    {
        RectTransform item = _scroll.GetItem(_currentIndex);
        if (item != null)
        {
            item.gameObject.GetComponent<UICareerSaveLoadItem>().OnConfirm();
        }
    }

    void OnDelete()
    {
        RectTransform item = _scroll.GetItem(_currentIndex);
        if (item != null)
        {
            item.gameObject.GetComponent<UICareerSaveLoadItem>().OnDelete();
        }
    }

    void Update()
    {
        if (UIManager.Instance._UIListTop.Count > 0)
        {
            if (UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] != this.transform.parent.gameObject.GetComponent<UIBase>())
            {
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            OnDelete();
        }
    }

    public void Show(Career.SaveLoad.SaveFileInfo[] files, UICareerSaveLoad.SaveLoadType type)
    {
        _files = files;
        _type = type;
        _scroll.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(UpdateItem),files.Length);

        Utility.SetActive(_btnConfirm.gameObject, false);
        Utility.SetActive(_btnDelete.gameObject, false);

        if (type == UICareerSaveLoad.SaveLoadType.Load)
        {
            _title.ShowText("STRINGS.UI.CAREERUI.SAVELOAD.LOADGAME_SELECT");
            for(int i=0;i<_files.Length;i++)
            {
                if(_files[i]!=null)
                {
                    SelectIndex(i);
                    break;
                }
            }
        }
        else if (type == UICareerSaveLoad.SaveLoadType.Save)
        {
            _title.ShowText("STRINGS.UI.CAREERUI.SAVELOAD.SAVEGAME_SELECT");
            SelectIndex(0);
        } 
    }

    bool UpdateItem(int index,GameObject item)
    {
        if (index > _files.Length)
            return false;

        item.GetComponent<UICareerSaveLoadItem>().Show(index,_files[index], _type);
        return true;
    }
}
