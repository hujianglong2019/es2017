using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class testRot : MonoBehaviour
{
    public float rotateSpeed = 10f;
    public float moveSpeed = 0.5f;
    public float endMove = 0.5f;
    public float startMove = 0f;

    public ParticleSystem Tips;

    public GameObject goUnit;

    private Vector3 position;
    private bool isUp = true;
    private bool isShowTips = false;
    private bool isShowBuild = false;

    private float timer = 0f;

    public float t = 0.0f;

    private Material[] mat;

    void Start()
    {
        Renderer[] renderers = goUnit.GetComponentsInChildren<Renderer>();
        mat = new Material[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            mat[i] = renderers[i].material;
        }
    }

    void Update()
    {
        if (UIManager.Exists && UIManager.Instance.CurrentUI != null)
            return;
        MoveAndRotate();
        if (Input.GetMouseButtonDown(0))
        {
            RayPoint();
        }
        if (isShowTips)
        {
            timer += Time.deltaTime;
            if (timer >= Tips.startLifetime)
            {
              //  Tips.transform.gameObject.SetActive(false);
                isShowTips = false;
                timer = 0f;
                this.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
            }
        }
        if (isShowBuild)
        {
            t += Time.deltaTime;
            SetMaterialColor(new Color(0.2f, 0.2f, 0.2f, Mathf.Sin(t * 6.29f)));
            if (t >= 1)
            {
                SetMaterialColor(new Color(0.2f, 0.2f, 0.2f, 0f));
                isShowBuild = false;
                t = 0f;
            }
        }
    }
    private void MoveAndRotate()
    {
        transform.Rotate(0, Time.deltaTime * rotateSpeed, 0);
        position = transform.localPosition;
        if (isUp)
        {
            transform.Translate(Vector3.up * Time.deltaTime * moveSpeed);
            if (position.y >= endMove)
            {
                isUp = false;
            }
        }
        else
        {
            transform.Translate(Vector3.down * Time.deltaTime * moveSpeed);
            if (position.y <= startMove)
            {
                isUp = true;
            }
        }
    }
    private void RayPoint()
    {
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.gameObject == gameObject)
            {
             //   Tips.transform.gameObject.SetActive(true);
                isShowTips = true;
                isShowBuild = true;
            }
        }
    }

    private void SetMaterialColor(Color c)
    {
        if (null == mat) return; 
        for (int i = 0; i < mat.Length; i++)
        {
            mat[i].SetColor("_TintColor", c);
        }
    }
}
