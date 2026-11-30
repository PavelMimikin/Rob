using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.References.Character;

namespace Models.Systems
{
	public class CharacterControllerStateInAirSystem : System<CharacterControllerModel>
	{
		protected override void Tick(ITick tick)
		{
		}

		private CharacterControllerStateDescription GetNewState(CharacterControllerStateDescription oldState, float airVelocityY)
		{
			return null;
		}

		public CharacterControllerStateInAirSystem()
			: base(0)
		{
		}
	}
}
