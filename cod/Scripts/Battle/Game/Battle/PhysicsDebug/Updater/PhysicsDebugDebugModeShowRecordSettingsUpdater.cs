using System.Collections.Generic;
using Core.Updater;
using Game.Battle.PhysicsDebug.Model;
using Game.Battle.PhysicsDebug.View;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.Updater
{
	public class PhysicsDebugDebugModeShowRecordSettingsUpdater : IUpdater
	{
		private readonly PhysicsDebugModel _model;

		private readonly PhysicsDebugView _view;

		private bool _lastDebugModeShowServer;

		private bool _lastDebugModeShowClient;

		private bool _lastDebugModeShowView;

		public PhysicsDebugDebugModeShowRecordSettingsUpdater(PhysicsDebugModel model, PhysicsDebugView view)
		{
		}

		public void Update()
		{
		}

		private void SetEnabledForSpawnedEntities(IEnumerable<GameObject> spawnedEntities, bool enabled)
		{
		}
	}
}
