using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

[Serializable]
public class EMCareerDateTime
{
    public int _year = 2018;
    public int _month = 1;
    public int _day = 1;

    public DateTime ToDateTime()
    {
        return new DateTime(_year, _month, _day);
    }
}

