using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Battle;
using Models.References.Grenade;
using Models.References.Weapon;

namespace Models.ClientNotification.ClientNotificationData
{
	public class KillLogNotificationData : CompositeData, IPrimitiveData<ClientNotification.KillLog>, IData
	{
		private readonly IPrimitiveData<long> _targetPublicId;

		private readonly IPrimitiveData<bool> _targetIsDangerous;

		private readonly IPrimitiveData<string> _targetName;

		private readonly IPrimitiveData<string> _targetClanTag;

		private readonly IPrimitiveData<PlayerRoleDescription> _targetRole;

		private readonly IPrimitiveData<long> _actorPublicId;

		private readonly IPrimitiveData<bool> _actorIsDangerous;

		private readonly IPrimitiveData<string> _actorName;

		private readonly IPrimitiveData<string> _actorClanTag;

		private readonly IPrimitiveData<PlayerRoleDescription> _actorRole;

		private readonly IPrimitiveData<KillLogReasonDescription> _reason;

		private readonly IPrimitiveData<WeaponDescription> _weapon;

		private readonly IPrimitiveData<GrenadeDescription> _grenade;

		public ClientNotification.KillLog Value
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
