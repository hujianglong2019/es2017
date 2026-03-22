using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CSUIWeaponDragItem : MonoBehaviour {

    public RectTransform _imageRect;
    public Image _image;

    public Camera _camera;

    public void StartDrag(Sprite weapon, int size)
    {
        if (null == _camera)
            _camera = GameObject.FindGameObjectWithTag("UICamera").GetComponent<Camera>();

        _imageRect.sizeDelta = new Vector2(CSUIBuyWeapon.WeaponWidth[size], CSUIBuyWeapon.WeaponHeight);
        _image.sprite = weapon;
        Vector3 pos = _camera.ScreenToWorldPoint(Input.mousePosition);
        pos.z = 0;
        transform.position = pos;
        gameObject.SetActive(true);
    }

    public void EndDrag()
    {
        gameObject.SetActive(false);
    }

    void Update()
    {
        Vector3 pos = _camera.ScreenToWorldPoint(Input.mousePosition);
        pos.z = 0;
        transform.position = pos;
    }
}
