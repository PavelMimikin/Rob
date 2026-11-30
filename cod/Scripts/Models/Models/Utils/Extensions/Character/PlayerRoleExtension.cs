using Models.References.Battle;

namespace Models.Utils.Extensions.Character
{
	public static class PlayerRoleExtension
	{
		public static bool IsCop(this PlayerRoleDescription role)
		{
			return false;
		}

		public static bool IsRobber(this PlayerRoleDescription role)
		{
			return false;
		}
	}
}
