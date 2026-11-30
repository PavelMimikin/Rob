using System;
using System.Runtime.CompilerServices;
using Models.Models.BattleCharacterStamina;
using Models.References.Character;

namespace Models.Utils.Extensions
{
	public static class BattleCharacterStaminaExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ValueTuple<long, int, bool> ChangeDirection(BattleCharacterStaminaConfig config, long now, long directionChangeTs, int directionChangeAmount, bool decreaseDirection)
		{
			return default(ValueTuple<long, int, bool>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ChangeDirection(long now, BattleCharacterStaminaModel stamina)
		{
		}

		public static int GetAmount(BattleCharacterStaminaConfig config, long now, long directionChangeTs, int directionChangeAmount, bool decreaseDirection)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetAmount(long now, BattleCharacterStaminaModel stamina)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsActive(long directionChangeTs)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsActive(BattleCharacterStaminaModel stamina)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ValueTuple<long, int, bool> Clear()
		{
			return default(ValueTuple<long, int, bool>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Clear(BattleCharacterStaminaModel stamina)
		{
		}
	}
}
