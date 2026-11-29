using System.Runtime.CompilerServices;
using Models.Models.BattleCharacterStamina;
using Models.References.Character;

namespace Models.Utils.Extensions;

public static class BattleCharacterStaminaExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static (long, int, bool) ChangeDirection(BattleCharacterStaminaConfig config, long now, long directionChangeTs, int directionChangeAmount, bool decreaseDirection)
	{
		return default;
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
	public static (long, int, bool) Clear()
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Clear(BattleCharacterStaminaModel stamina)
	{
	}
}
