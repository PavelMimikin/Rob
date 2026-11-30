using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.Request;
using Models.Models.WorldModel.TeleportWorld;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "teleportRequest", "Position", "LookDirection" })]
	public class TeleportSystem : System<ValueTuple<int, RequestModel<ValueTuple<Vector3, Vector3>>>>
	{
		private readonly TeleportWorldModel _teleportWorldModel;

		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

		public TeleportSystem(TeleportWorldModel teleportWorldModel, ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}
	}
}
