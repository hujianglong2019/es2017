using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using System.Linq;
using XL.Game.Language;

public class UIFacilityMediaItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Transform _dayDetail;
    public Transform _parent;
    private int MediaId = 0;
    public GameObject _select;
    public Image _icon;
    public int _x = 0;
    public int _y = 0;
    public Text _lockWarning;

    private GameObject _detailParent;


    private void Awake()
    {
        _detailParent = _dayDetail.parent.gameObject;
    }

    public void Show(int mediaID)
    {
        Utility.SetActive(this.gameObject, true);

        if (GameManager.Instance._game._mediaPublicityManager.setData.mediaID != mediaID)
            _select.SetActive(false);
        this.transform.Find("productname").GetComponent<Text>().text = Language.Instance.GetText(LuaManager.Instance._mediaPublicity[mediaID].name);
        _icon.sprite = ResourceManager.FindSprite("UI/UIMediaLogo/UIMediaLogo", LuaManager.Instance._mediaPublicity[mediaID].icon);

        Button btn = this.GetComponent<Button>();
        if(btn!=null)
        {
            btn.interactable = true;
        }

        if(_lockWarning!=null)
        {
            if(GameManager.Instance._game.GetRoomLevel(EMRoomType.Media) >= LuaManager.Instance._mediaPublicity[mediaID].lockLevel)
            {
                Utility.SetActive(_lockWarning.transform.parent.gameObject, false);
            }
            else
            {
                Utility.SetActive( _lockWarning.transform.parent.gameObject,true);
                string str = Language.Instance.GetText("STRINGS.UI.BUSINESS.NEEDROOMLEVEL");
                string roomName = Language.Instance.GetText(LuaManager.Instance._cfgRoomData[(int)EMRoomType.Media][1].name);
                str = string.Format(str, roomName, LuaManager.Instance._mediaPublicity[mediaID].lockLevel.ToString());
                _lockWarning.text = str;

                if (btn != null)
                {
                    btn.interactable = false;
                }
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //Debug.Log(_parent.GetComponent<UIFacilityShowMedias>().bCanOpen);
        //if (!_parent.GetComponent<UIFacilityShowMedias>().bCanOpen)
        //    return;
        _dayDetail.gameObject.SetActive(true);
        MediaId = int.Parse(this.gameObject.name);
        _dayDetail.GetComponent<UIFacilityMediaDetailsItem>().Show(MediaId);

        Vector3 pos = this.GetComponent<RectTransform>().position;

        Vector3 ScreenPos = UIManager.Instance._uiCamera.WorldToScreenPoint(pos);

        CanvasScaler scaler = GetComponentInParent<CanvasScaler>();
        Vector3 testPos = new Vector3(ScreenPos.x * scaler.referenceResolution.x / Screen.width, ScreenPos.y * scaler.referenceResolution.y / Screen.height, ScreenPos.z);
        testPos.x += this.GetComponent<RectTransform>().sizeDelta.x - _x;

        if (testPos.y - _dayDetail.GetComponent<RectTransform>().sizeDelta.y < 0)
        {
            testPos.y += _dayDetail.GetComponent<RectTransform>().sizeDelta.y - testPos.y - _y;
        }

        testPos = new Vector3(testPos.x * Screen.width / scaler.referenceResolution.x, testPos.y * Screen.height / scaler.referenceResolution.y, testPos.z);
        Vector3 newPos = UIManager.Instance._uiCamera.ScreenToWorldPoint(testPos);

        _dayDetail.GetComponent<RectTransform>().position = newPos;

        Canvas canvas = _dayDetail.GetComponentInParent<Canvas>();
        _dayDetail.transform.SetParent(canvas.transform);
        _dayDetail.GetComponent<RectTransform>().SetAsLastSibling();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _dayDetail.gameObject.SetActive(false);
        _dayDetail.SetParent(_detailParent.transform);
    }
}
