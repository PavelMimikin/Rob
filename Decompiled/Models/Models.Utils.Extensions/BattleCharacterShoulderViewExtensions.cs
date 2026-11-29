using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Input;

namespace Models.Utils.Extensions;

public static class BattleCharacterShoulderViewExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static LeftShoulderViewInputDescription GetInputToSwitchState(bool leftShoulderViewState)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetStateByInput(LeftShoulderViewInputDescription input)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 CalculateShoulderOffset(in Vector3 localShoulderOffset, in Quaternion heading, bool isLeftShoulderView)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 RecalculateLocalShoulderOffsetByLeftShoulderView(in Vector3 localShoulderOffset, bool isLeftShoulderView)
	{
		return default;
	}
}
