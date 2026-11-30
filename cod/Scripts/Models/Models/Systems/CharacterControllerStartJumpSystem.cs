using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterDamageZone;
using Models.Models.CharacterController;
using Models.Models.EventModel;
using Models.Models.PhysicsScene;
using Models.Models.SphereCast;
using Models.References.Character;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "character", "jumpInput", "battleCharacterDamageZone" })]
	public class CharacterControllerStartJumpSystem : System<ValueTuple<CharacterControllerModel, IEventModel, BattleCharacterDamageZoneModel>>
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly SphereCastModel _sphereCastModel;

		private const float _eps = 1E-05f;

		private const float _castRadiusEps = 0.01f;

		public CharacterControllerStartJumpSystem(PhysicsSceneModel physicsSceneModel, SphereCastModel sphereCastModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private bool IsFreeSpaceAbove(CharacterControllerModel character)
		{
			return false;
		}

		private ValueTuple<float, float, float> CalculateCastParams(PhysicsCharacterConfig config, float capsuleLength, float capsuleRadius)
		{
			return default(ValueTuple<float, float, float>);
		}

		private bool IsJumpBlockedByDamageZone(BattleCharacterDamageZoneModel battleCharacterDamageZone)
		{
			return false;
		}

		private void ClearEvents(CharacterControllerModel character)
		{
		}
	}
}
