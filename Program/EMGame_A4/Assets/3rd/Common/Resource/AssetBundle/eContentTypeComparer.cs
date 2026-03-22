using System;
using System.Collections.Generic;
public class eContentTypeComparer : Comparer<eContentType>
{
	public override int Compare(eContentType val1, eContentType val2)
	{
		if (val1 < val2)
		{
			return -1;
		}
		if (val1 == val2)
		{
			return 0;
		}
		return 1;
	}
}
