using UnityEngine;

public class ReplayEvent
{
	public float Time { get; private set; }

	public float Duration { get; private set; }

	public ReplayEventType Type { get; private set; }

	public Vector2 Position { get; private set; }

	public object Data { get; private set; }

	public ReplayEvent(float time, ReplayEventType type, Vector2 position, object data = null, float duration = 1f / 15f)
	{
		Data = data;
		Time = time;
		Duration = duration;
		Position = position;
		Type = type;
	}
}
