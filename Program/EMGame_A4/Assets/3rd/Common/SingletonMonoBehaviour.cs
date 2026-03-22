using System;
using UnityEngine;
public class SingletonMonoBehaviour<T> : MonoBehaviour where T : SingletonMonoBehaviour<T>
{
	private static SingletonMonoBehaviour<T> uniqueInstance;
	public static T Instance
	{
		get
		{
			if (!SingletonMonoBehaviour<T>.Exists)
			{
			}
			return (T)((object)SingletonMonoBehaviour<T>.uniqueInstance);
		}
	}
	public static bool Exists
	{
		get;
		private set;
	}
	protected virtual void Awake()
	{
		if (SingletonMonoBehaviour<T>.uniqueInstance == null)
		{
			SingletonMonoBehaviour<T>.uniqueInstance = this;
			SingletonMonoBehaviour<T>.Exists = true;
		}
		else
		{
			if (SingletonMonoBehaviour<T>.uniqueInstance != this)
			{
				throw new InvalidOperationException("Cannot have two instances of a SingletonMonoBehaviour : " + typeof(T).ToString() + ".");
			}
		}
	}
	protected virtual void OnDestroy()
	{
		if (SingletonMonoBehaviour<T>.uniqueInstance == this)
		{
			SingletonMonoBehaviour<T>.Exists = false;
			SingletonMonoBehaviour<T>.uniqueInstance = null;
		}
	}
}
