using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CSMapRender : MonoBehaviour
{
    public GameObject _c4Install;
    public GameObject _c4Explode;

    public HPBar _c4InstallBar;
    public HPBar _c4ExplodeBar;

    [HideInInspector]
    public MeshRenderer render;

    void Start()
    {
        render = GetComponent<MeshRenderer>();
    }

    public Vector3 GetMapPosition(Vector2 pos)
    {
       float w =  render.bounds.extents.x / CSGameManager.Instance._game._map._xUnit;
       float h =  render.bounds.extents.y / CSGameManager.Instance._game._map._yUnit;

       return render.bounds.center + new Vector3((int)pos.x * w, (int)pos.y * h, 0);
    }

    public void ShowC4InstallBar( Vector3 pos, float value)
    {
        Vector3 showP = CSGameManager.Instance._game._map.GetMapPosition(pos);
        if (_c4InstallBar != null)
        {
            _c4InstallBar.transform.localPosition = showP;
            _c4InstallBar.SetHPBar(value);
            _c4InstallBar.gameObject.SetActive(true);
        }
           
    }

    public void ShowC4DefuseBar(Vector3 pos,float value)
    {
        Vector3 showP = CSGameManager.Instance._game._map.GetMapPosition(pos);
        if (_c4ExplodeBar != null)
        {
            _c4ExplodeBar.transform.localPosition = showP;
            _c4ExplodeBar.SetHPBar(value);
            _c4ExplodeBar.gameObject.SetActive(true);
        }
    }

    public void HideC4InstallBar()
    {
        if (_c4InstallBar != null)
        {
            _c4InstallBar.gameObject.SetActive(false);
        }
    }

    public void HideC4DefuseBar()
    {
        if (_c4ExplodeBar != null)
        {
            _c4ExplodeBar.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!CSGameManager.Exists || CSGameManager.Instance._game == null)
            return;

        if (CSGameManager.Instance._game._stat._c4Installed && !CSGameManager.Instance._game._stat._c4Defused && !CSGameManager.Instance._game._stat._c4Exploded)
        {
            Vector2 pos = CSGameManager.Instance._game._stat._c4InstallSite.MapPosition;
            Vector3 showP = CSGameManager.Instance._game._map.GetMapPosition(pos);
            showP.z -= 5f;
            _c4Install.transform.localPosition = showP;
            _c4Install.SetActive(true);
        }
        else _c4Install.SetActive(false);

        if (CSGameManager.Instance._game._stat._c4Installed && !CSGameManager.Instance._game._stat._c4Defused && CSGameManager.Instance._game._stat._c4Exploded)
        {
            Vector2 pos = CSGameManager.Instance._game._stat._c4InstallSite.MapPosition;
            Vector3 showP = CSGameManager.Instance._game._map.GetMapPosition(pos);
            showP.z -= 5f;

            _c4Explode.transform.localPosition = showP;
            _c4Explode.SetActive(true);
        }
        else _c4Explode.SetActive(false);
    }
}