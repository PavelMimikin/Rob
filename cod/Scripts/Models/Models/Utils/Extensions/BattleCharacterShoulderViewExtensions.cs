using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.References.Input;

namespace Models.Utils.Extensions
{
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
		public static Vector3 CalculateShoulderOffset([In][IsReadOnly] ref Vector3 localShoulderOffset, [In][IsReadOnly] ref Quaternion heading, bool isLeftShoulderView)
		{
			return default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 RecalculateLocalShoulderOffsetByLeftShoulderView([In][IsReadOnly] ref Vector3 localShoulderOffset, bool isLeftShoulderView)
		{
			return default(Vector3);
		}
	}
}
