using ClientCore.DataTickModel;
using ClientCore.Time;
using Core.Pool;
using Core.Updater;
using Models.Models.TransformModel;

namespace Game.Battle.EntityModel.BattleCharacter.Movement
{
	public class MovementInterpolationUpdater : UpdaterPoolItem, IUpdater
	{
		private IDataTickModel _dataTickModel;

		private ITransformModel _transformModel;

		private SetMovementModel _setMovement;

		private MovementTimeline _timeline;

		private TimeModel _timeModel;

		private long _tickIndex;

		public MovementInterpolationUpdater Init(IDataTickModel dataTickModel, ITransformModel transformModel, SetMovementModel setMovement, MovementTimeline timeline, TimeModel timeModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
