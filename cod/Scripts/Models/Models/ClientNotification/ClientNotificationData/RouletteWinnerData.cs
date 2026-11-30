using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.ClientNotification.ClientNotificationData
{
	public class RouletteWinnerData : CompositeData
	{
		private readonly IPrimitiveData<int> _characterEntityId;

		private readonly IPrimitiveData<int> _reward;

		public int CharacterEntityId
		{
			get
			{
				return 0;
			}
		}

		public int Reward
		{
			get
			{
				return 0;
			}
		}

		public void Set(int characterEntityId, int reward)
		{
		}
	}
}
