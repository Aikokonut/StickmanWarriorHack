using System.Collections.Generic;

public class Replay
{
	public List<StickmanTimeline> StickmanTimelines { get; private set; }

	public List<WeaponTimeline> WeaponTimelines { get; private set; }

	public ReplayEventsTimeline EventsTimeline { get; set; }

	public Replay()
	{
		List<StickmanTimeline> list = new List<StickmanTimeline>();
		StickmanTimelines = list;
		List<WeaponTimeline> list2 = new List<WeaponTimeline>();
		WeaponTimelines = list2;
		ReplayEventsTimeline replayEventsTimeline = new ReplayEventsTimeline();
		EventsTimeline = replayEventsTimeline;
	}
}
