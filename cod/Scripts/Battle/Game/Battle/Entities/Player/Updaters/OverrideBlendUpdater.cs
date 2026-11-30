using Cinemachine;
using Core;
using Core.Updater;
using Game.Battle.Entities.BattleCharacter;
using UnityEngine;

namespace Game.Battle.Entities.Player.Updaters
{
	public class OverrideBlendUpdater : IUpdater
	{
		private readonly AnimationStateAssistant _assistant;

		public OverrideBlendUpdater(AnimationStateAssistant assistant, IRegisterDisposable disposable)
		{
		}

		private CinemachineBlendDefinition OverrideCinemachineBlend(ICinemachineCamera from, ICinemachineCamera to, CinemachineBlendDefinition defaultBlend, MonoBehaviour owner)
		{
			return default(CinemachineBlendDefinition);
		}

		public void Update()
		{
		}
	}
}
