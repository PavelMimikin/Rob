using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.CharacterController;
using Models.Models.BattleCharacter;
using Models.Models.PhysicsBodies;
using Models.Utils.Collections.EventsSet;

namespace Models.Systems
{
	public class CharacterControllerVerticalExtraVelocityChangedSystem : IUpdateSystem
	{
		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly IEventsSet<CharacterControllerAirVelocityYChangedEvent> _airVelocityYChangeEvents;

		public CharacterControllerVerticalExtraVelocityChangedSystem(PhysicsBodiesModel physicsBodiesModel, IEventsSet<CharacterControllerAirVelocityYChangedEvent> airVelocityYChangeEvents)
		{
		}

		public void Update(ITick tick)
		{
		}

		private static void HandleEvent(BattleCharacterModel battleCharacterModel, ref CharacterControllerAirVelocityYChangedEvent eventData)
		{
		}

		private static void FallDamageHandle(BattleCharacterModel battleCharacterModel, ref CharacterControllerAirVelocityYChangedEvent eventData)
		{
		}

		private static void TryStartTrackFallDamage(BattleCharacterModel battleCharacterModel, ref CharacterControllerAirVelocityYChangedEvent eventData)
		{
		}

		private static void TryStopTrackFallDamage(BattleCharacterModel battleCharacterModel, ref CharacterControllerAirVelocityYChangedEvent eventData)
		{
		}
	}
}
