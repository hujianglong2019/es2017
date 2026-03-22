using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EMMobaWarChessTileRender : MonoBehaviour
{
    public SpriteRenderer _kuang;
    public SpriteRenderer _bg;
    public SpriteRenderer _select;
    public Color _blue, _red;
    public GameObject _arrow;
    public List<GameObject> _arrowItems;
    public bool _canWalk;

    public void OnClickMove()
    {
        string[] pos = gameObject.name.Split('_');
        int x = int.Parse(pos[0]);
        int y = int.Parse(pos[1]);

        if(_canWalk)
        {
            ShowCenter();
            EMMobaWarChessManager.Instance.Move(x, y);
        }
    }

    public void MouseEnter()
    {
        string[] pos = gameObject.name.Split('_');
        int x = int.Parse(pos[0]);
        int y = int.Parse(pos[1]);

        if (_canWalk)
        {
            ShowCenter(true);
            EMMobaWarChessManager.Instance.ShowMovePath(x, y);
        }
    }

    public void MouseExit()
    {
        Utility.SetActive(_select.gameObject, false);
    }

    public void ShowWalk()
    {
        HideAll();

        Utility.SetActive(_kuang.gameObject, true);
        Utility.SetActive(_bg.gameObject, true);
        //_kuang.color = _blue;
        _bg.color = _blue;
        //_select.color = _blue;
        _canWalk = true;
    }

    public void ShowCantWalk()
    {
        HideAll();

        Utility.SetActive(_kuang.gameObject, true);
        Utility.SetActive(_bg.gameObject, true);
        //_kuang.color = _red;
        _bg.color = _red;
        //_select.color = _red;
        _canWalk = false;
    }

    public void ShowCenter(bool showSelect = false)
    {
        HideAll(showSelect);

        Utility.SetActive(_kuang.gameObject, true);
        Utility.SetActive(_bg.gameObject, true);
        Utility.SetActive(_select.gameObject, showSelect);
        //_kuang.color = _blue;
        _bg.color = _blue;
        //_select.color = _blue;
    }

    public void ShowArrow(int index,List<Vector2> path)
    {
        Utility.SetActive(_arrow.gameObject, true);

        foreach (var item in _arrowItems)
        {
            Utility.SetActive(item.gameObject, false);
        }

        if (path.Count < 2)
            return;
        
        if(index==0)
        {
            Utility.SetActive(_arrowItems[0].gameObject, true);
            Vector2 dir = path[1] - path[0];
            float angle = Vector2.Angle(Vector2.right, dir);
            Vector3 normal = Vector3.Cross(dir,Vector2.right);
            if (normal.z > 0)
                angle = - angle;
            _arrowItems[0].transform.localEulerAngles = new Vector3(0, 0, angle);
        }
        else if (index == path.Count-1)
        {
            Utility.SetActive(_arrowItems[3].gameObject, true);
            Vector2 dir = path[path.Count - 1] - path[path.Count - 2];
            float angle = Vector2.Angle(Vector2.right, dir);
            Vector3 normal = Vector3.Cross(dir,Vector2.right);
            if (normal.z > 0)
                angle = - angle;
            _arrowItems[3].transform.localEulerAngles = new Vector3(0, 0, angle);
        }
        else
        {
            Vector2 dir0 = path[index - 1] - path[index];
            Vector2 dir1 = path[index + 1] - path[index];

            float dot = dir0.x * dir1.x + dir0.y * dir1.y;
            if (dot == -1 || dot == 1)
            {
                Utility.SetActive(_arrowItems[1].gameObject, true);
                float angle = Vector2.Angle(Vector2.right, dir1);
                Vector3 normal = Vector3.Cross(dir1,Vector2.right);
                if (normal.z > 0)
                    angle = - angle;
                _arrowItems[1].transform.localEulerAngles = new Vector3(0, 0, angle);
            }
            else
            {
                Utility.SetActive(_arrowItems[2].gameObject, true);
                Vector2 dir = dir0 + dir1;
                float angle = Vector2.Angle(new Vector2(-1, -1), dir);
                Vector3 normal = Vector3.Cross(dir,new Vector2(-1, -1));
                if (normal.z > 0)
                    angle = - angle;
                _arrowItems[2].transform.localEulerAngles = new Vector3(0, 0, angle);
            }
        }
    }

    public void HideArrow()
    {
        Utility.SetActive(_arrow.gameObject, false);
        foreach (var item in _arrowItems)
        {
            Utility.SetActive(item.gameObject, false);
        }
    }

    void HideAll(bool arrowHide = true)
    {
        Utility.SetActive(_kuang.gameObject, false);
        Utility.SetActive(_bg.gameObject, false);
        Utility.SetActive(_select.gameObject, false);
        Utility.SetActive(_arrow.gameObject, !arrowHide);
    }
}

