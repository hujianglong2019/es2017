using System;
using System.Collections.Generic;
using UnityEngine;
public class ComponentCache<ComponentType> where ComponentType : MonoBehaviour
{
	private struct CacheItem<V>
	{
		public GameObject gameObject;
		public V component;
		public CacheItem(GameObject gameObject_, V component_)
		{
			this.gameObject = gameObject_;
			this.component = component_;
		}
	}
	private int _capacity;
	private Dictionary<GameObject, LinkedListNode<ComponentCache<ComponentType>.CacheItem<ComponentType>>> _cacheMap;
	private LinkedList<ComponentCache<ComponentType>.CacheItem<ComponentType>> _lruList = new LinkedList<ComponentCache<ComponentType>.CacheItem<ComponentType>>();
	public ComponentCache(int capacity)
	{
		this._capacity = capacity;
		this._cacheMap = new Dictionary<GameObject, LinkedListNode<ComponentCache<ComponentType>.CacheItem<ComponentType>>>(capacity);
	}
	public ComponentType get(GameObject gameObject)
	{
		LinkedListNode<ComponentCache<ComponentType>.CacheItem<ComponentType>> linkedListNode;
		if (this._cacheMap.TryGetValue(gameObject, out linkedListNode))
		{
			ComponentType component = linkedListNode.Value.component;
			this._lruList.Remove(linkedListNode);
			this._lruList.AddLast(linkedListNode);
			return component;
		}
		ComponentType component2 = gameObject.GetComponent<ComponentType>();
		this.add(gameObject, component2);
		return component2;
	}
	public void add(GameObject gameObject, ComponentType component)
	{
		if (this._cacheMap.Count >= this._capacity)
		{
			this.RemoveFirst();
		}
        ComponentCache<ComponentType>.CacheItem<ComponentType> value = new ComponentCache<ComponentType>.CacheItem<ComponentType>(gameObject, component);
		LinkedListNode<ComponentCache<ComponentType>.CacheItem<ComponentType>> linkedListNode = new LinkedListNode<ComponentCache<ComponentType>.CacheItem<ComponentType>>(value);
		this._lruList.AddLast(linkedListNode);
		this._cacheMap.Add(gameObject, linkedListNode);
	}
	private void RemoveFirst()
	{
		LinkedListNode<ComponentCache<ComponentType>.CacheItem<ComponentType>> first = this._lruList.First;
		this._lruList.RemoveFirst();
		this._cacheMap.Remove(first.Value.gameObject);
	}
}
