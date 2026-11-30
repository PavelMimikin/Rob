using System.Collections.Generic;
using AK.Wwise;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.AccessEntity;

namespace Game.Battle.EntityModel.AccessEntity
{
	public class AccessEntityViewAnimationUpdater : IStoppedUpdater
	{
		private readonly AccessEntityModel _accessEntityModel;

		private readonly AccessEntityView _view;

		private readonly AccessEntitySoundEnumViewDescriptions _soundViewDescriptions;

		private readonly INow _now;

		private readonly HashSet<Event> _activeLoopEvents;

		private bool _wasGettingAccess;

		private bool _wasHasAccess;

		public AccessEntityViewAnimationUpdater(AccessEntityModel accessEntityModel, AccessEntityView view, AccessEntitySoundEnumViewDescriptions soundViewDescriptions, INow now, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}

		private void OnSoundEventPosted(string eventKey)
		{
		}

		private void OnSoundEventStopped(string eventKey)
		{
		}

		private void StopLoopEvents()
		{
		}
	}
}
