using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.Aiming;
using Models.Models.BodyId;
using Models.Models.Crouch;
using Models.Models.PrimitiveModel;
using Models.Models.SphereCast;
using Models.Models.WeaponModel;
using Models.Physics.Scene;
using Models.References;
using Models.References.Character;

namespace Models.Models.BattleCharacterCamera
{
	public class BattleCharacterCameraModel
	{
		private readonly BattleCharacterConfig _battleCharacterConfig;

		private readonly AimingModel _aimingModel;

		private readonly CrouchModel _crouchModel;

		private readonly IWeaponModel _weaponModel;

		private readonly BodyIdModel _bodyIdModel;

		private readonly IPrimitiveModel<AimModeDescription> _aimModeModel;

		private readonly IPrimitiveModel<bool> _isLeftShoulderView;

		private bool IsLeftShoulder
		{
			get
			{
				return false;
			}
		}

		public BattleCharacterCameraModel(BattleCharacterConfig battleCharacterConfig, AimingModel aimingModel, CrouchModel crouchModel, IWeaponModel weaponModel, BodyIdModel bodyIdModel, IPrimitiveModel<AimModeDescription> aimModeModel, IPrimitiveModel<bool> isLeftShoulderView)
		{
		}

		public Vector3 CalculateCameraPositionForShot([In][IsReadOnly] ref Vector3 battleCharacterShotTransformPosition, [In][IsReadOnly] ref Quaternion battleCharacterShotLookRotation, long now, SphereCastModel sphereCastModel, PhysicsData physicsData)
		{
			return default(Vector3);
		}

		public Vector3 CalculateCameraPositionForInteract([In][IsReadOnly] ref Vector3 battleCharacterTransformPosition, [In][IsReadOnly] ref Quaternion battleCharacterLookRotation, long now, SphereCastModel sphereCastModel, PhysicsData physicsData)
		{
			return default(Vector3);
		}

		public Vector3 CalculateCameraPositionForThreatNpc([In][IsReadOnly] ref Vector3 battleCharacterTransformPosition, [In][IsReadOnly] ref Vector3 battleCharacterLookDirection, long now)
		{
			return default(Vector3);
		}
	}
}
