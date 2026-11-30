using ClientCore.Time;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.InteractEntity;
using Models.Models.InteractRaycast;
using UnityEngine;

namespace Game.Battle.Target
{
	public class UnityCastTargetSubsystemChecker
	{
		private readonly ReadOnly.Dictionary<int, IInteractEntityModel> _interactEntities;

		private readonly TimeModel _time;

		private readonly InteractRaycastModel _interactRaycastModel;

		public UnityCastTargetSubsystemChecker(ReadOnly.Dictionary<int, IInteractEntityModel> interactEntities, TimeModel time, InteractRaycastModel interactRaycastModel)
		{
		}

		public bool CheckAngle(RaycastHit hit, Vector3 playerPosition, RaycastTargetOptions raycastTargetOptions)
		{
			return false;
		}

		public bool CheckInteract(BattleCharacterModel model, float upOffset, UnityRaycastTargetOptions targetOptions, RaycastHit hit, out TargetCheckerHitResult targetCheckerHitResult)
		{
			targetCheckerHitResult = default(TargetCheckerHitResult);
			return false;
		}

		public bool CheckByEntity(BattleCharacterModel model, int entityId, ref TargetCheckerHitResult targetCheckerHitResult)
		{
			return false;
		}
	}
}
