using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Core.Collections;
using Game.Targets;
using Models.Models.BattleCharacter;
using Models.Models.InteractEntity;
using Models.Models.InteractRaycast;
using Models.Models.KinematicObjectsController;
using Models.Models.PositionModel;
using Models.Models.Vehicle;
using Models.Models.WorldEntities;
using UnityEngine;

namespace Game.Battle.Target
{
	public class InteractAreasTargetSubsystem : TargetSubsystem<InteractAreasTargetObject>
	{
		[IsReadOnly]
		public struct Options
		{
			private readonly float _requiredDot;

			private readonly IPositionModel _positionModel;

			[CompilerGenerated]
			private readonly InteractAreasConditionType _003CCondition_003Ek__BackingField;

			public InteractAreasConditionType Condition
			{
				[CompilerGenerated]
				get
				{
					return _003CCondition_003Ek__BackingField;
				}
			}

			public Vector3 Position
			{
				get
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0008: Unknown result type (might be due to invalid IL or missing references)
					return default(Vector3);
				}
			}

			public float RequiredDot
			{
				get
				{
					return 0f;
				}
			}

			public Options(InteractAngle interactAngle, InteractAreasConditionType condition, IPositionModel positionModel)
			{
				_requiredDot = 0f;
				_positionModel = null;
				_003CCondition_003Ek__BackingField = InteractAreasConditionType.NoneKinematic;
			}

			public bool CheckFitsInSector(float dotProduct)
			{
				return false;
			}
		}

		private readonly Dictionary<InteractAreasTargetObject, IDisposableUpdater> _regularGridUpdaters;

		private readonly BattleModel _battleModel;

		private readonly ReadOnly.Dictionary<int, KinematicObjectsControllerModel> _kinematicObjectsControllers;

		private readonly InteractRaycastModel _interactRaycastModel;

		private readonly ReadOnly.Dictionary<int, IInteractEntityModel> _interactEntities;

		private readonly InteractAreasNearPlayerModel _nearInteractAreas;

		private readonly Dictionary<InteractAreasTargetObject, int> _gridIdByTargetObject;

		private readonly ReadOnly.Dictionary<int, VehicleModel> _vehicles;

		public InteractAreasTargetSubsystem(BattleModel battleModel, WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel)
			: base((TargetModel[])null)
		{
		}

		protected override void OnAdd(InteractAreasTargetObject targetObject)
		{
		}

		protected override void OnRemove(InteractAreasTargetObject targetObject)
		{
		}

		protected override void OnAddProvider(ITargetProvider targetProvider, string debugId)
		{
		}

		protected override void OnRemoveProvider(ITargetProvider targetProvider)
		{
		}

		protected override bool TryFindTarget(out ITargetObject targetObject, out ITargetProvider targetProvider, out float distance)
		{
			targetObject = null;
			targetProvider = null;
			distance = default(float);
			return false;
		}

		private bool CheckConditions(BattleCharacterModel player, int entityId, [In][IsReadOnly] ref Options options)
		{
			return false;
		}

		private bool CheckAngle([In][IsReadOnly] ref Options options, out float dot)
		{
			dot = default(float);
			return false;
		}

		private bool CheckInteractAreaByKinematicRaycast(BattleCharacterModel model, Vector3 position, int entityId, ref InteractAreaHitResult debugResult)
		{
			return false;
		}

		private bool CheckInteractAreaByInteractEntities(IInteractEntityModel interactEntityModel, BattleCharacterModel model, int entityId, ref InteractAreaHitResult debugResult)
		{
			return false;
		}
	}
}
