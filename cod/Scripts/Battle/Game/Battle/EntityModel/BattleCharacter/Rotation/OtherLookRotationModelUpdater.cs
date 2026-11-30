using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Global.Character;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Rotation
{
	public class OtherLookRotationModelUpdater : IUpdater
	{
		private readonly CharacterRotationModel _rotationModel;

		public OtherLookRotationModelUpdater(CharacterRotationModel rotationModel)
		{
		}

		public void Update()
		{
		}

		private Quaternion GetOtherLookRotation([In][IsReadOnly] ref Quaternion interpolatedLookRotation)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Quaternion);
		}
	}
}
