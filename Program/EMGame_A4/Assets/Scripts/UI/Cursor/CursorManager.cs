using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class CursorManager
{
	public enum CursorState
    {
		Normal,
		Clickable,
        Draging,
		Tooltip,
        Unavailable,
        Count
	}
	private CursorState _state;
    public CursorState State
    {
        get
        {
            return _state;
        }

        set
        {
            _state = value;
        }
    }

	private Dictionary<int, Texture2D> _textures = new Dictionary<int, Texture2D>();

    private const int _cacheSize = 64;
    private ComponentCache<Selectable> _selectableCache = new ComponentCache<Selectable>(_cacheSize);
	private ComponentCache<CursorOptions> _cursorOptionsCache = new ComponentCache<CursorOptions>(_cacheSize);

	public void Start()
	{
		for (CursorState state = CursorState.Normal; state < CursorState.Count; state++)
		{
			switch (state)
			{
			case CursorState.Normal:
				this._textures.Add((int)state, Resources.Load<Texture2D>("Cursors/mouse1"));
				break;

			case CursorState.Clickable:
				this._textures.Add((int)state, Resources.Load<Texture2D>("Cursors/mouse2"));
				break;

            case CursorState.Draging:
                this._textures.Add((int)state, Resources.Load<Texture2D>("Cursors/mouse4"));
                break;

            case CursorState.Unavailable:
                this._textures.Add((int)state, Resources.Load<Texture2D>("Cursors/mouse3"));
                break;

            case CursorState.Tooltip:
				this._textures.Add((int)state, Resources.Load<Texture2D>("Cursors/mouse5"));
				break;
			}
		}
	}

    public void Update()
	{
		if (this._state == CursorState.Normal)
		{
			this.CheckInteratibleState();
		}

		Texture2D texture = this._textures[(int)this._state];
		Cursor.SetCursor(texture, this.GetOffset(), CursorMode.Auto);
		Cursor.visible = true;
		this._state = CursorState.Normal;
    }

	void CheckInteratibleState()
	{
		Selectable selectable = this.FindInteractableObject(UIManager.Instance.UIObjectsAtMousePosition);
		if (selectable != null)
		{
			CursorOptions cursorOptions = this._cursorOptionsCache.get(selectable.gameObject);
			if (cursorOptions != null)
			{
				this._state = cursorOptions.state;
			}
			else
			{
				if (selectable.IsInteractable())
				{
					this._state = CursorState.Clickable;
				}
				else
				{
					this._state = CursorState.Unavailable;
				}
			}
		}
		else
		{
			this._state = CursorState.Normal;
		}
	}

    Selectable FindInteractableObject(List<RaycastResult> inResults)
	{
		if (inResults.Count == 0)
		{
			return null;
		}
		Transform transform = inResults[0].gameObject.GetComponent<Transform>();
		while (transform != null)
		{
			Selectable selectable = this._selectableCache.get(transform.gameObject);
			if (selectable != null && selectable.IsInteractable())
			{
				return selectable;
			}
			transform = transform.parent;
		}
		return null;
	}

    Vector2 GetOffset()
    {
        switch (this._state)
        {
            case CursorState.Normal:
            case CursorState.Clickable:
            case CursorState.Draging:
                return new Vector2(10f, 0f);
            case CursorState.Tooltip:
                return new Vector2(13f, 9f);
            case CursorState.Unavailable:
            case CursorState.Count:
            default:
                return new Vector2(0f, 0f);
        }
    }
}
