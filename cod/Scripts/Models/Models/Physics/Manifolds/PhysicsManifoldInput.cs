using System.Runtime.CompilerServices;
using Models.Physics.Manifolds.Data.Input;

namespace Models.Physics.Manifolds
{
	public static class PhysicsManifoldInput
	{
		public static void ClearData(PhysicsManifoldInputData data)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void ClearManifoldTestsInput<T>(PhysicsManifoldTestsInputData<T> data) where T : struct
		{
		}

		public static int ReserveManifoldTestInput<T>(PhysicsManifoldTestsInputData<T> manifoldTestsInput) where T : struct
		{
			return 0;
		}
	}
}
