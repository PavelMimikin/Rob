using System.Runtime.CompilerServices;

namespace Game.Battle.Entities.HubTrader
{
	[IsReadOnly]
	public struct LocationHubTraderViewModel
	{
		public readonly LocationHubTraderView LocationHubTraderView;

		public readonly int LaptopEntityId;

		public readonly int LaundererEntityId;

		public LocationHubTraderViewModel(LocationHubTraderView locationHubTraderView, int laptopEntityId, int laundererEntityId)
		{
			LocationHubTraderView = null;
			LaptopEntityId = 0;
			LaundererEntityId = 0;
		}
	}
}
