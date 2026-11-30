using Framework.Replication.Data;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;

namespace Models.ClientNotification.ClientNotificationData
{
	public class RouletteRoundResultNotificationData : CompositeData, IPrimitiveData<ClientNotification.RouletteRoundResult>, IData
	{
		private readonly IPrimitiveData<int> _rouletteEntityId;

		private readonly ListData<RouletteWinnerData> _winners;

		public ClientNotification.RouletteRoundResult Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
