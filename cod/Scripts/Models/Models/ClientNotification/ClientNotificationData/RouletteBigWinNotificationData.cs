using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.ClientNotification.ClientNotificationData
{
	public class RouletteBigWinNotificationData : CompositeData, IPrimitiveData<ClientNotification.RouletteBigWin>, IData
	{
		private readonly IPrimitiveData<long> _publicId;

		private readonly IPrimitiveData<string> _name;

		private readonly IPrimitiveData<string> _clanTag;

		private readonly IPrimitiveData<int> _amount;

		public ClientNotification.RouletteBigWin Value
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
