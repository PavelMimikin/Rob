using System.Collections.Generic;
using Core.Updater;
using Game.Battle.PhysicsDebug.Model;
using Game.Battle.PhysicsDebug.View;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.Updater
{
	public class PhysicsDebugSwitchStateUpdater : IUpdater
	{
		private readonly PhysicsDebugView _view;

		private readonly PhysicsDebugModel _model;

		public PhysicsDebugSwitchStateUpdater(PhysicsDebugView view, PhysicsDebugModel model)
		{
		}

		public void Update()
		{
		}

		private void InitDebugMode()
		{
		}

		private void FreeDebugMode()
		{
		}

		private Material GenerateMaterialForDebug(Color32 color)
		{
			return null;
		}

		private void FindGameObjectsToHideForDebugMode(List<GameObject> result)
		{
		}

		private void SetEnabledForGameObjects(List<GameObject> gameObjects, bool enabled)
		{
		}
	}
}
