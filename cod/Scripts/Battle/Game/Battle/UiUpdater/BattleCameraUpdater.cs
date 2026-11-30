using Cinemachine;
using Core.Updater;
using Game.Global;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Battle.UiUpdater
{
	public class BattleCameraUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public BattleCameraUpdater(CinemachineBrain cameraBrain, BattleModel battleModel, BattleScreenView battleScreenView, Volume[] volumes, DepthOfField depthOfField, GlobalModel globalModel, BattleScreenContent battleScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
