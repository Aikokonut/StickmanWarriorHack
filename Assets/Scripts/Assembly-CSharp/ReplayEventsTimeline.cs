using System.Collections.Generic;

public class ReplayEventsTimeline
{
	public List<ReplayEvent> Keys { get; private set; }

	public ReplayEventsTimeline()
	{
		List<ReplayEvent> list = new List<ReplayEvent>();
		Keys = list;
	}
}
