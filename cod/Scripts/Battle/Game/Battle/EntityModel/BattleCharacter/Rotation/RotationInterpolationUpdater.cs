using ClientCore.DataTickModel;
using ClientCore.Time;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.Character;
using Models.Models.TransformModel;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Rotation
{
	public class RotationInterpolationUpdater : UpdaterPoolItem, IUpdater
	{
		private IDataTickModel _dataTickModel;

		private ITransformModel _snapshotModel;

		private IRotationModel _resultModel;

		private RotationTimeline _timeline;

		private TimeModel _time;

		private INow _interpolationNow;

		private long _tickIndex;

		public RotationInterpolationUpdater Init(IDataTickModel dataTickModel, ITransformModel snapshotModel, IRotationModel resultModel, RotationTimeline timeline, TimeModel time, INow interpolationNow)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void GetOrientationSnapshot(ITransformModel transformModel, out Quaternion snapshot)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			snapshot = default(Quaternion);
		}

		void IUpdater.Update()
		{
		}
	}
}
