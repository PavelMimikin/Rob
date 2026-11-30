using AK.Wwise;
using Core;
using Models.Models.ProlongedInteraction;
using Models.Models.WorldEntities;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class CharacterSecurityUnlockSoundUpdater : LODUpdater
	{
		private readonly GameObject _soundEmitter;

		private readonly Event _soundEvent;

		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		private readonly SecurityPanelViewDescriptions _securityPanelViewDescriptions;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private bool _isActive;

		public CharacterSecurityUnlockSoundUpdater(GameObject soundEmitter, Event soundEvent, ProlongedInteractionModel prolongedInteractionModel, SecurityPanelViewDescriptions securityPanelViewDescriptions, IRegisterDisposable registerDisposable, WorldEntitiesModel worldEntitiesModel)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
