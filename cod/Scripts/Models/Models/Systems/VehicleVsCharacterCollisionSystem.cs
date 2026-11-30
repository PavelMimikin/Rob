using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.PhysicsScene;
using Models.Models.Vehicle;
using Models.Physics.BroadPhase.Data;
using Models.Physics.Collections.Data;
using Models.Physics.Utils.SpecialCollisionsData;
using Models.References.Location;

namespace Models.Systems
{
	public abstract class VehicleVsCharacterCollisionSystem : IUpdateSystem
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

		private readonly LocationDescription _location;

		private readonly PhysicsLinkedListData<VehicleVsCharacterSpecialCollisionData> _vehicleVsCharacterSpecialCollisions;

		private readonly float _allowedPenetration;

		protected VehicleVsCharacterCollisionSystem(PhysicsSceneModel physicsSceneModel, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters, LocationDescription location, PhysicsLinkedListData<VehicleVsCharacterSpecialCollisionData> vehicleVsCharacterSpecialCollisions)
		{
		}

		public void Update(ITick tick)
		{
		}

		private void HandleVehicleVsBattleCharacterCollision(long now, VehicleModel vehicle, BattleCharacterModel battleCharacter, ref BroadPhaseContactData broadPhaseContact, bool isInverted)
		{
		}

		protected abstract void ApplyKnockdown(long now, BattleCharacterModel battleCharacter, VehicleModel vehicle, [In][IsReadOnly] ref Vector3 vehiclePosition, [In][IsReadOnly] ref Quaternion vehicleOrientation);

		private bool IsKnockedDownByVehiclePressure(BattleCharacterModel battleCharacter, [In][IsReadOnly] ref Vector3 pressureDirection, float contactDistance)
		{
			return false;
		}

		private bool IsKnockedDownByVehicleContactVelocity([In][IsReadOnly] ref Vector3 vehicleLinearVelocity, [In][IsReadOnly] ref Vector3 contactDirectionTowardsCharacter, [In][IsReadOnly] ref Vector3 vehicleForward)
		{
			return false;
		}

		private bool IsBattleCharacterHaveOppositePressure(BattleCharacterModel battleCharacter, [In][IsReadOnly] ref Vector3 pressureDirection)
		{
			return false;
		}
	}
}
