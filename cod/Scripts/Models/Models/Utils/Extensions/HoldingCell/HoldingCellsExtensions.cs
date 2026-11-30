using System.Runtime.CompilerServices;
using Models.Models.BattleCharacterHoldingCell;
using Models.Models.HoldingCell;
using Models.Models.WorldEntities;

namespace Models.Utils.Extensions.HoldingCell
{
	public static class HoldingCellsExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static HoldingCellModel GetHoldingCell(WorldEntitiesModel worldEntitiesModel)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsBattleCharacterDetained(BattleCharacterHoldingCellModel battleCharacterHoldingCell)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsBattleCharacterDetained(long holdingCellReleaseTs)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsBattleCharacterReadyForRelease(BattleCharacterHoldingCellModel battleCharacterHoldingCell, long now)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetBattleCharacterDetained(BattleCharacterHoldingCellModel battleCharacterHoldingCell, long now)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetBattleCharacterReleased(BattleCharacterHoldingCellModel battleCharacterHoldingCell)
		{
		}
	}
}
