using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.BattleCharacter;
using Models.Models.PhysicsScene;

namespace Models.Utils.Extensions
{
	public static class BattleCharacterKnockdownExtensions
	{
		public static void SetRequestFromVehicle(PhysicsSceneModel physicsSceneModel, BattleCharacterModel battleCharacter, [In][IsReadOnly] ref Vector3 vehiclePosition, [In][IsReadOnly] ref Quaternion vehicleOrientation)
		{
		}
	}
}
