using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using System.Collections;

public class UIScrollRect : ScrollRect {

	public delegate void DragCallback( PointerEventData eventData);
	public delegate void MoveCallback( Vector2 speed);

	public DragCallback _dragCallbacker = null;
	public DragCallback _dragBeginCallbacker = null;
	public DragCallback _dragEndCallbacker = null;

	private MoveCallback _moveCallbacker = null;
	public MoveCallback MoveCallbacker
	{
		get { return _moveCallbacker; }
		set
		{
			onValueChanged.RemoveAllListeners();
            _moveCallbacker = value;

			if (null != _moveCallbacker)
			{
				onValueChanged.AddListener(OnMove);
			}
		}
	}

	public override void OnDrag(PointerEventData eventData)
	{
		base.OnDrag(eventData);

		if (null != _dragCallbacker)
            _dragCallbacker(eventData);
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
		base.OnBeginDrag(eventData);

		if (null != _dragBeginCallbacker)
            _dragBeginCallbacker(eventData);
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
		base.OnEndDrag(eventData);

		if (null != _dragEndCallbacker)
            _dragEndCallbacker( eventData);
	}

	private void OnMove(Vector2 _speed)
	{
		if (null != MoveCallbacker)
            MoveCallbacker( _speed);
	}

	public RectTransform ViewRect()
	{
		return viewRect;
	}
}
