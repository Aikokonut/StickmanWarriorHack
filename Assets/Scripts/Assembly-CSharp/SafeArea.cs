using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeArea : MonoBehaviour
{
	[SerializeField]
	[Tooltip("Whether to affect the safe area on the horizontal axis (left/right)")]
	private bool _conformX = true;

	[SerializeField]
	[Tooltip("Whether to affect the safe area on the vertical axis (top/bottom)")]
	private bool _conformY = true;

	[SerializeField]
	[Tooltip("Make horizontal insets symmetric by using the larger of the left/right safe area insets")]
	private bool _symmetricX;

	[SerializeField]
	[Tooltip("Make vertical insets symmetric by using the larger of the top/bottom safe area insets")]
	private bool _symmetricY;

	[SerializeField]
	[Tooltip("Enable debug log")]
	private bool _debugLog;

	private RectTransform _rectTransform;

	private Rect _lastSafeArea;

	private bool _needUpdate;

	private void Awake()
	{
		_rectTransform = GetComponent<RectTransform>();
		ApplySafeArea();
	}

	private void LateUpdate()
	{
		float x = _lastSafeArea.x;
		float y = _lastSafeArea.y;
		float width = _lastSafeArea.width;
		float height = _lastSafeArea.height;
		Rect safeArea = Screen.safeArea;
		if ((!((x == safeArea.x) & (y == safeArea.y) & (width == safeArea.width)) | (height != safeArea.height)) || _needUpdate)
		{
			ApplySafeArea();
			_needUpdate = false;
		}
	}

	private void OnValidate()
	{
		_needUpdate = true;
	}

	private void ApplySafeArea()
	{
		Rect safeArea = Screen.safeArea;
		int width = Screen.width;
		int height = Screen.height;
		float num = width;
		float num2 = safeArea.x + safeArea.width;
		bool symmetricX = _symmetricX;
		float num3 = height;
		float num4 = safeArea.y + safeArea.height;
		bool conformX = _conformX;
		bool symmetricY = _symmetricY;
		bool conformY = _conformY;
		float num5 = num - num2;
		float num6 = ((!(num5 < safeArea.x)) ? num5 : safeArea.x);
		float num7 = num3 - num4;
		float num8;
		if (conformX)
		{
			num8 = (symmetricX ? (num - num6) : num2);
		}
		else
		{
			num8 = num;
		}
		float num9 = ((!(num7 < safeArea.y)) ? num7 : safeArea.y);
		float num10;
		if (conformY)
		{
			num10 = (symmetricY ? (num3 - num9) : num4);
		}
		else
		{
			num10 = num3;
		}
		Vector2 anchorMin = new Vector2(((!(((!conformX) ? 0f : (symmetricX ? num6 : safeArea.x)) > 0f)) ? 0f : ((!conformX) ? 0f : (symmetricX ? num6 : safeArea.x))) / num, ((!(((!conformY) ? 0f : (symmetricY ? num9 : safeArea.y)) > 0f)) ? 0f : ((!conformY) ? 0f : (symmetricY ? num9 : safeArea.y))) / num3);
		_rectTransform.anchorMin = anchorMin;
		Vector2 anchorMax = new Vector2(((!(num8 < num)) ? num : num8) / num, ((!(num10 < num3)) ? num3 : num10) / num3);
		_rectTransform.anchorMax = anchorMax;
		_rectTransform.anchoredPosition = Vector2.zero;
		_rectTransform.sizeDelta = Vector2.zero;
		bool debugLog = _debugLog;
		_lastSafeArea = safeArea;
		if (debugLog)
		{
			Vector2 vector = new Vector2(num, num3);
			object arg = vector;
			Rect rect = safeArea;
			Debug.Log($"Screen: {arg}, SafeArea: {rect}");
		}
	}
}
