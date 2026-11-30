using Models.References.BattlePass;

namespace Models.Utils.Extensions
{
	public static class BattlePassDescriptionExtensions
	{
		public static bool IsActive(this BattlePassDescription description, long now)
		{
			return false;
		}
	}
}
