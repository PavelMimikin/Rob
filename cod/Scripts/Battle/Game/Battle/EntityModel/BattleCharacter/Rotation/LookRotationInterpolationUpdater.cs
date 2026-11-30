using ClientCore.DataTickModel;
using ClientCore.Time;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.Character;
using Models.Models.LookDirection;

namespace Game.Battle.EntityModel.BattleCharacter.Rotation
{
	public class LookRotationInterpolationUpdater : IUpdater
	{
		private readonly IDataTickModel _dataTickModel;

		private readonly LookDirectionModel _lookDirection;

		private readonly CharacterRotationModel _rotation;

		private readonly RotationTimeline _lookRotationTimeline;

		private readonly TimeModel _timeModel;

		private readonly INow _now;

		private long _tickIndex;

		public LookRotationInterpolationUpdater(IDataTickModel dataTickModel, LookDirectionModel lookDirection, CharacterRotationModel rotation, RotationTimeline lookRotationTimeline, TimeModel timeModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
