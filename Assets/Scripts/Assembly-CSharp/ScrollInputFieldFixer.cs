using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(InputField))]
public class ScrollInputFieldFixer : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler, IPointerClickHandler
{
	private ScrollRect _scrollRect;

	private InputField _input;

	private bool _isDragging;

	private void Start()
	{
		long bits = 0L;
		GetComponentInParent<ScrollRect>();
		_scrollRect = __Rewind.Reference<ScrollRect>(bits);
		GetComponent<InputField>();
		_input = __Rewind.Reference<InputField>(bits);
		_input.DeactivateInputField();
		_input.enabled = false;
	}

	public void OnBeginDrag(PointerEventData data)
	{
		if (!(_scrollRect == null) && !(_input == null))
		{
			InputField input = _input;
			_isDragging = true;
			input.DeactivateInputField();
			_input.enabled = false;
			_scrollRect.SendMessage("OnBeginDrag", data);
		}
	}

	public void OnDrag(PointerEventData data)
	{
		if (_scrollRect != null && _input != null)
		{
			_scrollRect.SendMessage("OnDrag", data);
		}
	}

	public void OnEndDrag(PointerEventData data)
	{
		if (!(_scrollRect == null) && !(_input == null))
		{
			ScrollRect scrollRect = _scrollRect;
			_isDragging = false;
			scrollRect.SendMessage("OnEndDrag", data);
		}
	}

	public void OnPointerClick(PointerEventData data)
	{
		if (!(_scrollRect == null) && !(_input == null) && !_isDragging && !data.dragging)
		{
			_input.enabled = true;
			_input.ActivateInputField();
		}
	}
}
