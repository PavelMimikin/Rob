using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.ClientNotification.ClientNotificationData
{
	public class RouletteWinningNumberNotificationData : CompositeData, IPrimitiveData<ClientNotification.RouletteWinningNumber>, IData
	{
		private readonly IPrimitiveData<int> _rouletteEntityId;

		private readonly IPrimitiveData<int> _winningNumber;

		public ClientNotification.RouletteWinningNumber Value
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
