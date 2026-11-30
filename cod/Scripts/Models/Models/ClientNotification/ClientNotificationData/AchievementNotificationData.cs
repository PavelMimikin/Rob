using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Achievement;

namespace Models.ClientNotification.ClientNotificationData
{
	public class AchievementNotificationData : CompositeData, IPrimitiveData<ClientNotification.AchievementUnlocked>, IData
	{
		private readonly IPrimitiveData<AchievementDescription> _achievement;

		public ClientNotification.AchievementUnlocked Value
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
