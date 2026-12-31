using System.Collections.Generic;

public class CoopCampaignScreen : BaseCampaignScreen
{
	protected override IList<int> Campaigns => App.CoopCampaigns.Keys;
}
