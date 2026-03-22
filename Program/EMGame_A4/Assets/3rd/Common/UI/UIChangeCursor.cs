using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class UIChangeCursor : MonoBehaviour {

    [HideInInspector]
    public Texture2D cursorTexture;
    [HideInInspector]
    public CursorMode cursorMode = CursorMode.Auto;
    [HideInInspector]
    public Vector2 hotSpot = Vector2.zero;

    void Awake()
    {
        cursorTexture = (Resources.Load("UI/common") as Texture2D);
        EventTriggerListener.Get(this.gameObject).onEnter += OnMouseEnter;
        EventTriggerListener.Get(this.gameObject).onExit += OnMouseExit;
    }

    void OnMouseEnter(GameObject obj)
    {
        Cursor.SetCursor(cursorTexture, hotSpot, cursorMode);
    }
    void OnMouseExit(GameObject obj)
    {
        Cursor.SetCursor(null, Vector2.zero, cursorMode);
    }
}
