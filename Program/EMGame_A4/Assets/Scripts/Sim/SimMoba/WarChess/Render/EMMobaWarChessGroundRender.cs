using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EMMobaWarChessGroundRender : MonoBehaviour
{
    //public GameObject _ground;
    public List<GameObject> _obstacle;

    private void Awake()
    {
        foreach (var item in _obstacle)
        {
            float size = UnityEngine.Random.Range(0.8f, 1.2f) * item.transform.localScale.x;
            item.transform.localScale = new Vector3(size, size, size);
            item.transform.localPosition = new Vector3(0, -(size - 1f) / 2F, 0);
        }
    }

    public void Show()
    {
        this.gameObject.SetActive(true);
        //this._ground.SetActive(false);
        foreach (var item in _obstacle)
        {
            Utility.SetActive(item, false);
        }
    }

    public void ShowObstacle()
    {
        _obstacle[Utility.Random(EMMobaWarChessManager.Instance._random, 0, _obstacle.Count)].SetActive(true);
    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
    }
}
