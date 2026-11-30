using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.Models.PhysicsScene;
using Models.Physics.BroadPhase.Data;
using Models.Physics.Collections.Data;
using Models.Physics.Utils.SpecialCollisionsData;

namespace Models.Systems
{
	public abstract class CarVsCarCollisionSystem : IUpdateSystem
	{
		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _characters;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsLinkedListData<CarVsCarSpecialCollisionData> _carVsCarSpecialCollisions;

		private readonly Random _random;

		protected CarVsCarCollisionSystem(ReadOnly.Dictionary<int, BattleCharacterModel> characters, PhysicsSceneModel physicsSceneModel, PhysicsLinkedListData<CarVsCarSpecialCollisionData> carVsCarSpecialCollisions)
		{
		}

		public void Update(ITick tick)
		{
		}

		private void HandleCarVsCarCollision(long now, CarModel car1, CarModel car2, ref BroadPhaseContactData broadPhaseContact)
		{
		}

		private bool IsCanBeSpecialBonnetToTrunkCollision(CarModel car1, CarModel car2)
		{
			return false;
		}

		private bool IsBonnetToTrunkCollision(CarModel car1, CarModel car2, ref BroadPhaseContactData broadPhaseContact, out CarModel carWithBonnet, out CarModel carWithTrunk, out Vector3 contactNormal)
		{
			carWithBonnet = null;
			carWithTrunk = null;
			contactNormal = default(Vector3);
			return false;
		}

		private bool IsTurnWheelsBonnetToTrunkCollision(CarModel carWithBonnet, CarModel carWithTrunk, [In][IsReadOnly] ref Vector3 contactNormal)
		{
			return false;
		}

		private void HandleTurnWheelsBonnetToTrunkCollision(long now, CarModel carWithBonnet, CarModel carWithTrunk)
		{
		}

		private int GetRandomInt(CarModel carModel)
		{
			return 0;
		}

		protected abstract bool IsCanApplyTurnWheelsBonnetToTrunkCollisionEffect(CarModel carWithTrunk);
	}
}
