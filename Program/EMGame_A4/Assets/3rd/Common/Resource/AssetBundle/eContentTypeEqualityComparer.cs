using System;
using System.Collections.Generic;
public class eContentTypeEqualityComparer : EqualityComparer<eContentType>
{
	public override bool Equals(eContentType val1, eContentType val2)
	{
		return val1 == val2;
	}
	public override int GetHashCode(eContentType val)
	{
		return val.GetHashCode();
	}
}
