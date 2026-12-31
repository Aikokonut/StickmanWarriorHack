using System.Collections.Generic;

public class CampaignScreen : BaseCampaignScreen
{
	protected override IList<int> Campaigns => App.Campaigns.Keys;
}
