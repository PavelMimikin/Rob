using Core.Updater;
using Game.Global.Settings;
using Models.Prediction.BattleInput;
using UnityEngine;

namespace Game.Battle.Inputs.Updaters.Keyboard
{
	public class KeyboardHelicopterMouseTiltGTAInputUpdater : IUpdater
	{
		private readonly InputActions.CharacterControlActions _actions;

		private readonly BattleInputModel _battleInputModel;

		private readonly IChangeBufferValue<HelicopterInputSetting> _inputSetting;

		private Vector2 _offset;

		public KeyboardHelicopterMouseTiltGTAInputUpdater(InputActions.CharacterControlActions actions, BattleInputModel battleInputModel, IChangeBufferValue<HelicopterInputSetting> inputSetting)
		{
		}

		public void Update()
		{
		}

		private Vector2 ResolveMouseDrag()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
