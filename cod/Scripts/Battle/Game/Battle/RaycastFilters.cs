using Models.Physics.Utils;

namespace Game.Battle
{
	public static class RaycastFilters
	{
		public static readonly RaycastResult Result;

		public static bool NonPlayer(int type)
		{
			return false;
		}
	}
}
