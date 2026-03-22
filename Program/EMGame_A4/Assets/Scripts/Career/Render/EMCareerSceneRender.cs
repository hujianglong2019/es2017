using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine.Unity;

public class EMCareerSceneRender : MonoBehaviour
{
    private uint _sceneID;
    private int _dayScheduleIndex;

    private GameObject _scene;

    public List<SceneElement> accesses
    {
        private set;
        get;
    }

    public List<EMCareerNPCRender> items
    {
        private set;
        get;
    }

    public void Show(CfgCareerScene scene)
    {
        int dayScheduleIndex = GameManager.Instance._careerGame.DayScheduleIndex;

        if(null == scene._prefabs[dayScheduleIndex])
        {
            dayScheduleIndex = 0;
        }

        if (_sceneID != scene.ID || _dayScheduleIndex != dayScheduleIndex)
        {
            if (null != _scene)
            {
                Destroy(_scene);
            }

            if (null != scene._prefabs[dayScheduleIndex])
            {
                _scene = Instantiate(scene._prefabs[dayScheduleIndex]);
            }
            else
            {
                if (scene._prefabs[0] == null)
                    Debug.LogError("Need scene prefab !!!");
                else
                {
                    _scene = Instantiate(scene._prefabs[0]);
                }
            }
        }

        accesses = new List<SceneElement>();
        items = new List<EMCareerNPCRender>();
        if (null != _scene)
        {
            Utility.SetLayer(_scene, 11);
            //Utility.SetSorting(_scene, -10);
            Utility.SetParent(_scene.transform, transform);

            uint index = uint.MaxValue;
            foreach (var item in _scene.GetComponentsInChildren<SceneElement>(true))
            {
                bool active = true;
                foreach(var condition in item._conditions)
                {
                    if(!EMCareerUtility.CheckCondition(condition))
                    {
                        active = false;
                        break;
                    }
                }

                if(!active)
                {
                    item.gameObject.SetActive(false);
                    continue;
                }

                index--;
                if (item._isAccess)
                {
                    accesses.Add(item);
                    EMCareerAccessRender accessRender = item.gameObject.GetComponent<EMCareerAccessRender>();
                    if(accessRender==null)
                        accessRender = item.gameObject.AddComponent<EMCareerAccessRender>();
                    accessRender.ShowAccess(item._toScene);
                    accessRender.SetID(index);

                    EMCareerNPCRenderCollider collider = item.gameObject.GetComponent<EMCareerNPCRenderCollider>();
                    if (collider == null)
                        collider = item.gameObject.AddComponent<EMCareerNPCRenderCollider>();
                    collider.Init(accessRender);
                    item.gameObject.SetActive(true);
                }
                else
                {
                    EMCareerNPCRender itemRender = item.gameObject.GetComponent<EMCareerNPCRender>();
                    if(itemRender==null)
                        itemRender = item.gameObject.AddComponent<EMCareerNPCRender>();
                    itemRender.SetID(index);
                    EMCareerNPCRenderCollider collider = item.gameObject.GetComponent<EMCareerNPCRenderCollider>();
                    if (collider == null)
                        collider = item.gameObject.AddComponent<EMCareerNPCRenderCollider>();
                    collider.Init(itemRender);
                    item.gameObject.SetActive(true);
                    items.Add(itemRender);
                }
            }
        }

        _sceneID = scene.ID;
        _dayScheduleIndex = dayScheduleIndex;
    }
}
