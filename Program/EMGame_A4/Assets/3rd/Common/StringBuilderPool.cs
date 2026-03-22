using System;
using System.Collections.Generic;
using System.Text;
public static class StringBuilderPool
{
	private static readonly int kInitalCapacity;
	private static readonly Queue<StringBuilder> m_stringBuilderPool;
	static StringBuilderPool()
	{
		StringBuilderPool.kInitalCapacity = 10;
		StringBuilderPool.m_stringBuilderPool = new Queue<StringBuilder>(StringBuilderPool.kInitalCapacity);
		for (int i = 0; i < StringBuilderPool.kInitalCapacity; i++)
		{
			StringBuilderPool.m_stringBuilderPool.Enqueue(new StringBuilder(1024));
		}
	}
	public static void Discard(StringBuilder stringbuilder)
	{
		stringbuilder.Length = 0;
		StringBuilderPool.m_stringBuilderPool.Enqueue(stringbuilder);
	}
	public static StringBuilder GetPooled()
	{
		if (StringBuilderPool.m_stringBuilderPool.Count > 0)
		{
			return StringBuilderPool.m_stringBuilderPool.Dequeue();
		}
		return new StringBuilder(1024);
	}
}
