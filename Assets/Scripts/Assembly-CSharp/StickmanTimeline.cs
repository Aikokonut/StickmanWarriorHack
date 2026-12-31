using System.Collections.Generic;

public class StickmanTimeline
{
	public StickmanType StickmanType { get; private set; }

	public int StickmanHead { get; private set; }

	public List<StickmanKey> Keys { get; private set; }

	public StickmanTimeline(StickmanType stickmanType, int stickmanHead = -1)
	{
		StickmanType = stickmanType;
		StickmanHead = stickmanHead;
		List<StickmanKey> list = new List<StickmanKey>();
		Keys = list;
	}
}
