using System;
using System.Collections.Generic;
using Game.Battle.OBBScope;
using Game.Targets;
using Models.MathUtils;
using Models.Models.PositionModel;
using Models.Models.RotationModel;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Target
{
	[Serializable]
	public class InteractAreasTargetObjectOptions
	{
		[SerializeField]
		[HideInInspector]
		public int EntityId;

		[SerializeField]
		public LocalizedString TargetName;

		[SerializeField]
		protected OBBBox[] _obbScope;

		[SerializeField]
		private Transform _interactPosition;

		[SerializeField]
		private InteractAngle _interactAngle;

		[SerializeField]
		private InteractAreasConditionType _areasCondition;

		public InteractAreasTargetObjectOptions(int entityId, LocalizedString targetName, OBBBox[] obbScope, Transform interactPosition, InteractAngle interactAngle, InteractAreasConditionType areasCondition)
		{
		}

		public InteractAreasTargetObject BuildGlobal(int entityId, TargetHintObject targetHintObject, Transform targetObjectView)
		{
			return null;
		}

		public InteractAreasTargetObject BuildGlobal(TargetHintObject targetHintObject, Transform targetObjectView)
		{
			return null;
		}

		public InteractAreasTargetObject BuildLocal(int entityId, IReadOnlyList<OBB> localObbs, TargetHintObject targetHintObject, IPositionModel positionModel, IRotationModel rotationModel)
		{
			return null;
		}

		public InteractAreasTargetObject BuildLocal(IReadOnlyList<OBB> localObbs, TargetHintObject targetHintObject, IPositionModel positionModel, IRotationModel rotationModel)
		{
			return null;
		}

		protected InteractAreasTargetSubsystem.Options GetOptions(IPositionModel positionModel)
		{
			return default(InteractAreasTargetSubsystem.Options);
		}
	}
}
