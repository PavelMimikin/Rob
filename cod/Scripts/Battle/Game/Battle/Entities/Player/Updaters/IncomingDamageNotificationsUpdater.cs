using System.Collections.Generic;
using ClientCore.Time;
using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.EntityModel.Player;
using UI;

namespace Game.Battle.Entities.Player.Updaters
{
	public class IncomingDamageNotificationsUpdater : IUpdater
	{
		private readonly IncomingDamageNotificationsView _incomingDamageNotificationsView;

		private readonly BattleCameraModel _cameraModel;

		private readonly HitsCacheModel _hitsCacheModel;

		private readonly PooledLoadedComponentContent<DamageDirectionView> _template;

		private readonly TimeModel _timeModel;

		private readonly INow _now;

		private readonly Dictionary<int, IDisposableContent<DamageDirectionView>> _sectorViews;

		private readonly Dictionary<int, float> _sectorViewEndTimes;

		private readonly HashSet<int> _sectorsToHide;

		private readonly HashSet<int> _sectorsToRemove;

		public IncomingDamageNotificationsUpdater(IncomingDamageNotificationsView incomingDamageNotificationsView, BattleCameraModel cameraModel, HitsCacheModel hitsCacheModel, PooledLoadedComponentContent<DamageDirectionView> template, IRegisterDisposable registerDisposable, TimeModel timeModel)
		{
		}

		public void Update()
		{
		}

		private void ClearNotifications()
		{
		}

		private void ShowNotifications()
		{
		}

		private void HideNotifications()
		{
		}

		private void RotateNotificationsRoot()
		{
		}
	}
}
