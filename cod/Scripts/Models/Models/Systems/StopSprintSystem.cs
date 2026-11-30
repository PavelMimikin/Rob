using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterDamageZone;
using Models.Models.CharacterController;
using Models.Models.MoveDirectionModel;
using Models.Models.Sprint;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "sprintModel", "moveDirectionModel", "character", "battleCharacterDamageZone" })]
	public class StopSprintSystem : System<ValueTuple<SprintModel, IMoveDirectionModel, CharacterControllerModel, BattleCharacterDamageZoneModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		private bool ShouldStopSprint(IMoveDirectionModel moveDirectionModel, CharacterControllerModel character, BattleCharacterDamageZoneModel battleCharacterDamageZone)
		{
			return false;
		}

		public StopSprintSystem()
			: base(0)
		{
		}
	}
}
