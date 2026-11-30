using Core;
using Core.Updater;
using Game.Common;
using UnityEngine;

namespace Game.Global.Reputation
{
	public class ReputationSceneUpdater : IUpdater
	{
		private readonly IUpdater _modelUpdater;

		private readonly IUpdater _updater;

		public ReputationSceneUpdater(GlobalModel globalModel, ReputationSceneModel reputationSceneModel, ReputationSceneView reputationSceneView, GameObject soundEmitter, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
