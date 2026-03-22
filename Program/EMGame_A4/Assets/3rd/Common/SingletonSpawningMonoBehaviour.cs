using System;
using UnityEngine;
public class SingletonSpawningMonoBehaviour<T> : MonoBehaviour where T : SingletonSpawningMonoBehaviour<T>
{
	private static SingletonSpawningMonoBehaviour<T> uniqueInstance;
	protected static bool applicationQuitting;
	public static T Instance
	{
		get
		{
			if (!SingletonSpawningMonoBehaviour<T>.Exists)
			{
				if (SingletonSpawningMonoBehaviour<T>.applicationQuitting || !Application.isPlaying)
				{
					return (T)((object)null);
				}
				GameObject gameObject = new GameObject("Singleton " + typeof(T).ToString(), new Type[]
				{
					typeof(T)
				});
				SingletonSpawningMonoBehaviour<T>.uniqueInstance = gameObject.GetComponent<T>();
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				SingletonSpawningMonoBehaviour<T>.Exists = true;
			}
			return (T)((object)SingletonSpawningMonoBehaviour<T>.uniqueInstance);
		}
	}
	public static bool Exists
	{
		get;
		private set;
	}
	protected virtual void Awake()
	{
		if (SingletonSpawningMonoBehaviour<T>.uniqueInstance == null)
		{
			SingletonSpawningMonoBehaviour<T>.uniqueInstance = this;
			SingletonSpawningMonoBehaviour<T>.Exists = true;
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
		else
		{
			if (SingletonSpawningMonoBehaviour<T>.uniqueInstance != this)
			{
				throw new InvalidOperationException("Cannot have two instances of a SingletonMonoBehaviour : " + typeof(T).ToString() + ".");
			}
		}
	}
	protected virtual void OnApplicationQuit()
	{
		SingletonSpawningMonoBehaviour<T>.applicationQuitting = true;
	}
	protected virtual void OnDestroy()
	{
		if (SingletonSpawningMonoBehaviour<T>.uniqueInstance == this)
		{
			SingletonSpawningMonoBehaviour<T>.Exists = false;
			SingletonSpawningMonoBehaviour<T>.uniqueInstance = null;
		}
	}
	public static T Get()
	{
		return SingletonSpawningMonoBehaviour<T>.Instance;
	}
}
