using Core.Updater;
using Game.Battle.Emotion.Models;
using UnityEngine.InputSystem;

namespace Game.Battle.Emotion.InputHandlers
{
	public class EmotionAimInputUpdater : IUpdater
	{
		private readonly InputAction _lookAction;

		private readonly EmotionAimModel _aimModel;

		private readonly float _maxDistance;

		public EmotionAimInputUpdater(InputAction lookAction, EmotionAimModel aimModel, float maxDistance)
		{
		}

		public void Update()
		{
		}
	}
}
