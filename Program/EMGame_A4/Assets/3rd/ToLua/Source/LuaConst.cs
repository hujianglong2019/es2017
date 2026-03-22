using UnityEngine;

public static class LuaConst
{
    public static string luaDir =  Application.streamingAssetsPath + "/Lua";
    public static string luaLocalizationDir = Application.streamingAssetsPath + "/Localization";
    public static string toluaDir = Application.dataPath + "/3rd/ToLua/Lua";

    public static string zbsDir = "D:/ZeroBraneStudio/lualibs/mobdebug";

    public static bool openLuaSocket = true;        //是否打开Lua Socket库
}