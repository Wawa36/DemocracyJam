using UnityEngine;

public class InputTracker
{
	public enum DragDirection
	{
		None,
		Left,
		Right,
		Up,
		Down
	}

	bool IsDragging
	{
		get => m_isDragging;
		set
		{
			if (m_isDragging == value)
			{
				if (m_isDragging)
				{
					OnDragging();
				}

				return;
			}

			m_isDragging = value;
			if (m_isDragging)
			{
				OnDragStarted();
			}
			else
			{
				OnDragEnded();
			}
		}
	}
	bool m_isDragging = false;
	Vector3 m_dragStartPosition;
	float m_lastClickTime = 0f;

	UI_Box m_box;
	bool hadDrag = false;
	public InputTracker(UI_Box box)
	{
		m_box = box;
	}

	public void Update()
	{
		IsDragging = Input.GetMouseButton(0);

		if (Input.GetMouseButtonDown(0))
		{
			bool isDoubleClick = (Time.time - m_lastClickTime) < 0.2f;
			m_lastClickTime = Time.time;
			if (isDoubleClick)
				m_box.Like();
		}
	}

	void OnDragStarted()
	{
		m_dragStartPosition = Input.mousePosition;
		hadDrag = false;
	}

	void OnDragging()
	{
		var dragCurrentPosition = Input.mousePosition;
		var dragOffset = dragCurrentPosition.y - m_dragStartPosition.y;

		if (Mathf.Abs(dragOffset) > 50)
		{
			m_box.Offset((dragOffset * 2) / 5);
			hadDrag = true;
		}
	}

	void OnDragEnded()
	{


		var dragEndPosition = Input.mousePosition;
		var dragVector = dragEndPosition - m_dragStartPosition;

		var dragDirection = GetDragDirection(dragVector);

		switch (dragDirection)
		{
			case DragDirection.Right:
				m_box.CarouselPrevious();
				break;
			case DragDirection.Left:
				m_box.CarouselNext();
				break;
			case DragDirection.Down:
				m_box.Previous();
				break;
			case DragDirection.Up:
				m_box.Next();
				break;
			default:
				break;
		}

		if (hadDrag)
			m_box.ResetOffset();
	}

	DragDirection GetDragDirection(Vector3 dragVector)
	{
		if (dragVector.magnitude < 50f)
			return DragDirection.None;
		if (Mathf.Abs(dragVector.x) > Mathf.Abs(dragVector.y))
		{
			return dragVector.x > 0 ? DragDirection.Right : DragDirection.Left;
		}
		else
		{
			return dragVector.y > 0 ? DragDirection.Up : DragDirection.Down;
		}
	}
}
