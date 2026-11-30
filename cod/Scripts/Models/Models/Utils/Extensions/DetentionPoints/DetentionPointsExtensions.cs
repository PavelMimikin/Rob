using System.Runtime.CompilerServices;
using Models.Models.DetentionPoints;
using Models.Models.PrimitiveModel;
using Models.References.Battle;
using Models.References.Location;

namespace Models.Utils.Extensions.DetentionPoints
{
	public static class DetentionPointsExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsPointsAvailableOnLocation(LocationDescription location)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsPointsAvailableForBattleCharacter(IPrimitiveModel<PlayerRoleDescription> role)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsMaxPoints(DetentionPointsModel model)
		{
			return false;
		}
	}
}
