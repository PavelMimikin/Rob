using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.PhysicsScene;
using Models.Models.Vehicle;
using Models.Physics.Collections.Data;
using Models.Physics.Utils.SpecialCollisionsData;
using Models.References.Location;

namespace Models.Systems
{
	public class VehicleVsCharacterCollisionClientSystem : VehicleVsCharacterCollisionSystem
	{
		public VehicleVsCharacterCollisionClientSystem(PhysicsSceneModel physicsSceneModel, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters, LocationDescription location, PhysicsLinkedListData<VehicleVsCharacterSpecialCollisionData> vehicleVsCharacterSpecialCollisions)
			: base(null, null, null, null)
		{
		}

		protected override void ApplyKnockdown(long now, BattleCharacterModel battleCharacter, VehicleModel vehicle, [In][IsReadOnly] ref Vector3 vehiclePosition, [In][IsReadOnly] ref Quaternion vehicleOrientation)
		{
		}
	}
}
