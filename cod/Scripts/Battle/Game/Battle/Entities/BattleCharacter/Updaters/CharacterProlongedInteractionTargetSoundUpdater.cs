using AK.Wwise;
using Core;
using Game.Battle.EntityModel.PointOfInterest.Models;
using Game.Global.SoundEmit;
using Game.Locations;
using Models.Models.LootObjectModel;
using Models.Models.ProlongedInteraction;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterProlongedInteractionTargetSoundUpdater : LODUpdater
	{
		private struct SoundData
		{
			public SoundSource Source;

			public Event Start;

			public Event Interrupted;

			public Transform TargetTransform;

			public Switch SoundSwitch;

			public bool StopOnInterrupt;
		}

		private enum SoundSource
		{
			None = 0,
			Target = 1,
			Character = 2
		}

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ProlongedInteractionModel _prolongedInteractionModel;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly SoundEmitter _soundEmitter;

		private readonly GameObject _characterSoundEmitter;

		private readonly Event _takeLootSound;

		private int _entityId;

		private long _endTs;

		private SoundData _activeSound;

		public CharacterProlongedInteractionTargetSoundUpdater(IBattleEntitiesModel battleEntitiesModel, ProlongedInteractionModel prolongedInteractionModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, SoundEmitter soundEmitter, GameObject characterSoundEmitter, Event takeLootSound, IRegisterDisposable registerDisposable)
		{
		}

		protected override void InnerUpdate()
		{
		}

		private void HandleStartAction(int entityId)
		{
		}

		private void HandleStopAction()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}

		private bool TryResolveTarget(int entityId, out SoundData result)
		{
			result = default(SoundData);
			return false;
		}

		private SoundData ResolvePointOfInterest(PointOfInterestEntityModel pointOfInterest)
		{
			return default(SoundData);
		}

		private SoundData ResolveLootObject(ILootObjectModel lootObjectModel)
		{
			return default(SoundData);
		}
	}
}
