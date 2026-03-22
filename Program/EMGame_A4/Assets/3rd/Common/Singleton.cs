using System;
public class Singleton<T> where T : class, new()
{
	private static T mUniqueInstance;
	public static T Instance
	{
		get
		{
			if (Singleton<T>.mUniqueInstance == null)
			{
				Singleton<T>.mUniqueInstance = Activator.CreateInstance<T>();
			}
			return Singleton<T>.mUniqueInstance;
		}
	}
	public static bool Exists
	{
		get
		{
			return Singleton<T>.mUniqueInstance != null;
		}
	}
	public Singleton()
	{
		if (Singleton<T>.mUniqueInstance != null)
		{
			throw new InvalidOperationException("Singleton [" + typeof(T) + "] cannot be manually instantiated.");
		}
	}
	public static void ClearInstance()
	{
		Singleton<T>.mUniqueInstance = (T)((object)null);
	}
}
