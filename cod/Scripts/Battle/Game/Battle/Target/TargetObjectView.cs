using System;
using System.Collections.Generic;
using Game.Targets;
using Models.MathUtils;
using Models.Models.PositionModel;
using Models.Models.RotationModel;
using UnityEngine;

namespace Game.Battle.Target
{
	[Serializable]
	public class TargetObjectView : MonoBehaviour
	{
		public enum SubsystemType
		{
			Raycast = 0,
			Spherecast = 1,
			InteractArea = 2
		}

		[SerializeField]
		private SubsystemType _type;

		[SerializeField]
		private Transform _hintTransform;

		[SerializeField]
		private Transform[] _additionalHintTransforms;

		[SerializeField]
		private Transform _pingMarkerPositionTransform;

		[SerializeField]
		private Collider[] _colliders;

		[SerializeField]
		private UnityRaycastTargetObjectOptions _unityRaycastTargetObjectOptions;

		[SerializeField]
		private UnitySpherecastTargetObjectOptions _unitySpherecastTargetObjectOptions;

		[SerializeField]
		private InteractAreasTargetObjectOptions _interactAreasTargetObjectOptions;

		private TargetHintObject _targetHintObject;

		private Transform[] _hintTransforms;

		public TargetHintObject TargetHintObject
		{
			get
			{
				return null;
			}
		}

		private Transform[] HintTransforms
		{
			get
			{
				return null;
			}
		}

		public ITargetObject CreateTargetObject(int entityId)
		{
			return null;
		}

		public ITargetObject CreateTargetObject()
		{
			return null;
		}

		public InteractAreasTargetObject CreateInteractAreas(IReadOnlyList<OBB> localObbs, IPositionModel positionModel, IRotationModel rotationModel)
		{
			return null;
		}

		public InteractAreasTargetObject CreateInteractAreas(int entityId, IReadOnlyList<OBB> localObbs, IPositionModel positionModel, IRotationModel rotationModel)
		{
			return null;
		}

		public void SetExternalOptions(params UnityRaycastTargetOptions[] options)
		{
		}

		public void SetColliders(Collider[] colliders)
		{
		}

		public void ClearColliders()
		{
		}

		public void SetHintPosition(Transform hintPosition)
		{
		}

		public void ClearHintPosition()
		{
		}

		public void SetHintPositionsFromTargetObject(TargetObjectView source)
		{
		}

		private Transform[] BuildHintTransforms()
		{
			return null;
		}

		public void Initialize(SubsystemType type, UnityRaycastTargetObjectOptions unityRaycastTargetObjectOptions, UnitySpherecastTargetObjectOptions unitySpherecastTargetObjectOptions, InteractAreasTargetObjectOptions interactAreasTargetObjectOptions, Collider[] colliders, Transform hintTransform, Transform pingMarkerPositionTransform, Transform[] additionalHintTransforms)
		{
		}
	}
}
