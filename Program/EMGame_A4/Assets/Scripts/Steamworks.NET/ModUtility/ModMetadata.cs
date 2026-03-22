using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
 
public class ModMetadata
{
    private Dictionary<string, string> _metaData = new Dictionary<string, string>();

    public void LoadMetadata(string inStringMetadata)
    {
        StringReader stringReader = new StringReader(inStringMetadata);
        while (true)
        {
            string text = stringReader.ReadLine();
            if (string.IsNullOrEmpty(text))
            {
                break;
            }
            string[] array = text.Split(new char[]
            {
                    ','
            });
            this._metaData.Add(array[0], array[1]);
        }
    }

    public string GetMetadataForFile(string inFileName)
    {
        if (this._metaData.ContainsKey(inFileName))
        {
            return this._metaData[inFileName];
        }
        return null;
    }

    public static string CreateMetadata(ModBase inMod)
    {
        return string.Empty;
    }


    public void Clear()
    {
        this._metaData.Clear();
    }
}
 
