using Models.References.Battle;

namespace Models.Models.RoleTime
{
	public class RoleTimeModel
	{
		public long StartTs { get; private set; }

		public PlayerRoleDescription Role { get; private set; }

		public int PartySize { get; private set; }

		public void Set(long startTs, PlayerRoleDescription role, int partySize)
		{
		}
	}
}
