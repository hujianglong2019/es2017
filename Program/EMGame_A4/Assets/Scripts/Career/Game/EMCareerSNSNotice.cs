using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EMCareerSNSNotice
{
    public enum Type
    {
        Notice,
        LevelUp,
        LevelDown
    }

    public Type _type;
    public DateTime _date;
    public string _content;
    public int _fansChange;
    public int _level;
}
