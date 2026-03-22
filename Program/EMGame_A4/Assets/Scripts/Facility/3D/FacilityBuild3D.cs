using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[ExecuteInEditMode]
public class FacilityBuild3D : MonoBehaviour
{
    public enum ItemType
    {
        Computer,
        Bed,
        RunningMachine,
        Reading,
        Billiards,
        ConsoleGame
    }

    public float _initOrthographicSize = 6;
    public float _maxOrthographicSize = 11;
    public float _minOrthographicSize = 4;

    public Transform _trainingRoom, _diningRoom, _entertainmentRoom, _bedRoom, _healthCenter, _gym, _mediaRoom, _peripheralProducts;

    [HideInInspector]
    public int _level;

    public Dictionary<ItemType, List<FacilityItem3D>> _items = new Dictionary<ItemType, List<FacilityItem3D>>();

    void Awake()
    {
        _items = new Dictionary<ItemType, List<FacilityItem3D>>();
    }

    void FindItem(Transform transform)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            FindItem(transform.GetChild(i));
            FacilityItem3D item = transform.GetChild(i).GetComponent<FacilityItem3D>();
            if (item != null)
            {
                if(!_items.ContainsKey(item._type))
                {
                    _items.Add(item._type, new List<FacilityItem3D>());
                }
                _items[item._type].Add(item);
            }
        }
    }

    public List<FacilityItem3D> GetItem(ItemType type)
    {
        _items.Clear();

        FindItem(this.transform);

        if (_items.ContainsKey(type))
        {
            return _items[type];
        }
        return null;
    }
}
