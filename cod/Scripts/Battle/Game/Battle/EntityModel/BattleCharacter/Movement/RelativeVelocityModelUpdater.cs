using ClientCore.Time;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.BattleCharacter.Rotation;
using Game.Global.Character;
using Models.Models.CharacterSpeed;
using Models.Models.PrimitiveModel;
using Models.References.Character;

namespace Game.Battle.EntityModel.BattleCharacter.Movement
{
	public class RelativeVelocityModelUpdater : IUpdater
	{
		private readonly CharacterRelativeVelocityModel _relativeVelocityModel;

		private readonly INow _now;

		private readonly CharacterSpeedModel _characterSpeedModel;

		private readonly TimeModel _time;

		private readonly MovementTimeline _movementTimeline;

		private readonly RotationTimeline _rotationTimeline;

		private readonly CharacterRotationModel _characterRotation;

		private readonly CharacterVelocityModel _characterVelocityModel;

		private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerStateModel;

		private readonly float _dt;

		private long _lastTs;

		public RelativeVelocityModelUpdater(CharacterRelativeVelocityModel relativeVelocityModel, INow now, CharacterSpeedModel characterSpeedModel, TimeModel time, MovementTimeline movementTimeline, RotationTimeline rotationTimeline, CharacterVelocityModel velocityModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerStateModel)
		{
		}

		public void Update()
		{
		}
	}
}
