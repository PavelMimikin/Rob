using System.Collections.Generic;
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

namespace Game.Battle.Target;

public class InteractAreasTargetSubsystem : TargetSubsystem<InteractAreasTargetObject>
{
	public readonly struct Options
	{
		private readonly float _requiredDot = 0f;

		private readonly IPositionModel _positionModel = null;

		public InteractAreasConditionType Condition { get; } = InteractAreasConditionType.NoneKinematic;

		public Vector3 Position
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default;
			}
		}

		public float RequiredDot => 0f;

		public Options(InteractAngle interactAngle, InteractAreasConditionType condition, IPositionModel positionModel)
		{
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
		distance = default;
		return false;
	}

	private bool CheckConditions(BattleCharacterModel player, int entityId, in Options options)
	{
		return false;
	}

	private bool CheckAngle(in Options options, out float dot)
	{
		dot = default;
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
