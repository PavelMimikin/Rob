using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.MoveDirectionModel;
using Models.Models.TransformModel;
using Models.Models.VectorInput;
using Models.References.Character;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "battleCharacterDescription", "moveInputModel", "moveDirectionInput", "transform" })]
	public class MoveDirectionSystem : System<ValueTuple<BattleCharacterConfig, VectorInputModel, IMoveDirectionModel, ITransformModel>>
	{
		private const float _eps = 0.01f;

		protected override void Tick(ITick tick)
		{
		}

		public MoveDirectionSystem()
			: base(0)
		{
		}
	}
}
