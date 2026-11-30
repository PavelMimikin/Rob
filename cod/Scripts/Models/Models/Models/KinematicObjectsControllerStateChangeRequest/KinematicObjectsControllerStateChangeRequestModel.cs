using Models.References.Battle;

namespace Models.Models.KinematicObjectsControllerStateChangeRequest
{
	public class KinematicObjectsControllerStateChangeRequestModel
	{
		public bool IsRequested
		{
			get
			{
				return false;
			}
		}

		public long RequestTs { get; private set; }

		public bool IsIgnoreCooldown { get; private set; }

		public bool IsTriggeredByCharacter { get; private set; }

		public int CharacterEntityId { get; private set; }

		public PlayerRoleDescription CharacterRole { get; private set; }

		public void Request(long ts)
		{
		}

		public void Request(long ts, bool ignoreCooldown, bool isTriggeredByCharacter, int characterEntityId, PlayerRoleDescription characterRole)
		{
		}

		public void Clear()
		{
		}

		private void Set(long ts, bool ignoreCooldown, bool isTriggeredByCharacter, int characterEntityId, PlayerRoleDescription characterRole)
		{
		}
	}
}
