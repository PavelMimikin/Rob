using ClientCore.Time;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Rotation;
using Game.Global.Character;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Rotation
{
	public class PlayerRotationInterpolationUpdater : IUpdater
	{
		private readonly IRotationModel _snapshotModel;

		private readonly CharacterRotationModel _resultModel;

		private readonly RotationTimeline _timeline;

		private readonly TimeModel _time;

		public PlayerRotationInterpolationUpdater(IRotationModel snapshotModel, CharacterRotationModel resultModel, RotationTimeline timeline, TimeModel time)
		{
		}

		public void Update()
		{
		}

		private void GetOrientationSnapshot(IRotationModel rotationModel, out Quaternion snapshot)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			snapshot = default(Quaternion);
		}
	}
}
