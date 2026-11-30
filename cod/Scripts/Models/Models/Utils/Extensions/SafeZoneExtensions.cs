using System.Runtime.CompilerServices;
using Models.Models.PhysicsBodies;
using Models.Physics.PhysicsBodies;

namespace Models.Utils.Extensions
{
	public static class SafeZoneExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsRuntimeDynamicObstacle(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId)
		{
			return false;
		}
	}
}
