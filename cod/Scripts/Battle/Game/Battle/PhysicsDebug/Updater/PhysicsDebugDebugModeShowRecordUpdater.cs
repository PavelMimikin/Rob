using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.Car;
using Game.Battle.Entities.BattleCharacter;
using Game.Battle.EntityModel.Helicopter;
using Game.Battle.PhysicsDebug.Model;
using Game.Battle.PhysicsDebug.View;
using Game.Battle.PhysicsDebug.View.BattleCharacter;
using Game.Battle.PhysicsDebug.View.Car;
using Game.Battle.PhysicsDebug.View.Common;
using Game.Battle.PhysicsDebug.View.Helicopter;
using Game.Battle.PhysicsDebug.View.Kinematic;
using Models.Models.PhysicsDebug.Data;
using Models.Models.PhysicsDebug.Data.BattleCharacter;
using Models.Models.PhysicsDebug.Data.Car;
using Models.Models.PhysicsDebug.Data.Common;
using Models.Models.PhysicsDebug.Data.Helicopter;
using Models.Models.PhysicsDebug.Data.KinematicObject;
using Models.Models.WorldEntities;
using Models.References.Car;
using Models.References.Helicopter;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.Updater
{
	public class PhysicsDebugDebugModeShowRecordUpdater : IUpdater
	{
		private static readonly HashSet<int> ReusedEntityIdsSet;

		private readonly PhysicsDebugModel _model;

		private readonly PhysicsDebugView _view;

		private readonly CarViewDescriptions _carViewDescriptions;

		private readonly HelicopterViewDescriptions _helicopterViewDescriptions;

		private readonly CharacterSexesViewDescription _characterSexesViewDescription;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private bool _lastDebugModeState;

		private int _lastRecordIndex;

		private int _lastRecordSubIndex;

		private readonly string[] _wheelsGameObjectNames;

		public PhysicsDebugDebugModeShowRecordUpdater(PhysicsDebugModel model, PhysicsDebugView view, CarViewDescriptions carViewDescriptions, HelicopterViewDescriptions helicopterViewDescriptions, CharacterSexesViewDescription characterSexesViewDescription, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateReusedEntityIds(IEnumerable<int> ids)
		{
		}

		private void ShowRecord()
		{
		}

		private void ShowCars(PhysicsDebugTickData serverData, PhysicsDebugTickData clientData, PhysicsDebugTickData viewData, PhysicsDebugTickData serverNextData, PhysicsDebugTickData clientNextData, PhysicsDebugTickData viewNextData)
		{
		}

		private void ShowHelicopters(PhysicsDebugTickData serverData, PhysicsDebugTickData clientData, PhysicsDebugTickData viewData, PhysicsDebugTickData serverNextData, PhysicsDebugTickData clientNextData, PhysicsDebugTickData viewNextData)
		{
		}

		private void ShowBattleCharacters(PhysicsDebugTickData serverData, PhysicsDebugTickData clientData, PhysicsDebugTickData viewData, PhysicsDebugTickData serverNextData, PhysicsDebugTickData clientNextData, PhysicsDebugTickData viewNextData)
		{
		}

		private void ShowKinematicObjectsControllers(PhysicsDebugTickData serverData, PhysicsDebugTickData clientData, PhysicsDebugTickData viewData, PhysicsDebugTickData serverNextData, PhysicsDebugTickData clientNextData, PhysicsDebugTickData viewNextData)
		{
		}

		private PhysicsDebugTickData FindTickDataForTickIndex(long tickIndex, List<PhysicsDebugTickData> timeline)
		{
			return null;
		}

		private PhysicsDebugCarTickData FindCarTickDataForEntityId(PhysicsDebugTickData data, int entityId)
		{
			return null;
		}

		private PhysicsDebugHelicopterTickData FindHelicopterTickDataForEntityId(PhysicsDebugTickData data, int entityId)
		{
			return null;
		}

		private PhysicsDebugBattleCharacterTickData FindBattleCharacterTickDataForEntityId(PhysicsDebugTickData data, int entityId)
		{
			return null;
		}

		private PhysicsDebugKinematicObjectsControllerTickData FindKinematicObjectsControllerTickDataForEntityId(PhysicsDebugTickData data, int entityId)
		{
			return null;
		}

		private PhysicsDebugCarView CreateCar(CarDescription carDescription, Material material)
		{
			return null;
		}

		private PhysicsDebugCarWheelView AddCarWheelToNewEntity(string wheelGameObjectName, Transform parent)
		{
			return null;
		}

		private void RemoveCar(int entityId)
		{
		}

		private void RemoveCars(HashSet<int> cars)
		{
		}

		private PhysicsDebugHelicopterView CreateHelicopter(HelicopterDescription helicopterDescription, Material material)
		{
			return null;
		}

		private PhysicsDebugHelicopterWheelView AddHelicopterWheelToNewEntity(string wheelGameObjectName, Transform parent)
		{
			return null;
		}

		private void RemoveHelicopter(int entityId)
		{
		}

		private void RemoveHelicopters(HashSet<int> helicopters)
		{
		}

		private PhysicsDebugBattleCharacterView CreateBattleCharacter(Material material)
		{
			return null;
		}

		private void RemoveBattleCharacter(int entityId)
		{
		}

		private void RemoveBattleCharacters(HashSet<int> battleCharacters)
		{
		}

		private PhysicsDebugKinematicObjectsControllerView CreateKinematicObjectsController(int entityId, Color color)
		{
			return null;
		}

		private void RemoveKinematicObjectsController(int entityId)
		{
		}

		private void RemoveKinematicObjectsControllers(HashSet<int> kinematicObjects)
		{
		}

		private void OverrideGameObjectMaterial(GameObject node, Material material)
		{
		}

		private void SetCarDataToView(PhysicsDebugCarView view, PhysicsDebugCarTickData data, PhysicsDebugCarTickData nextData)
		{
		}

		private void SetCarTransformDataToView(PhysicsDebugCarView view, PhysicsDebugCarTickData data)
		{
		}

		private void SetCarVelocitiesDataToView(PhysicsDebugCarView view, PhysicsDebugCarTickData data)
		{
		}

		private void SetCarWheelsTransformDataToView(PhysicsDebugCarView view, PhysicsDebugCarTickData data)
		{
		}

		private void SetCarWheelsDataToView(PhysicsDebugCarWheelView[] wheelsView, PhysicsDebugCarTickData data, PhysicsDebugCarWheelTickData[] wheelsNextData)
		{
		}

		private void SetCarWheelsGroundDataToView(PhysicsDebugCarView view, PhysicsDebugCarTickData data, PhysicsDebugCarTickData nextData)
		{
		}

		private void SetCarManifoldsDataToView(PhysicsDebugCarView view, PhysicsDebugCarTickData data, PhysicsDebugCarTickData nextData)
		{
		}

		private void SetHelicopterDataToView(PhysicsDebugHelicopterView view, PhysicsDebugHelicopterTickData data, PhysicsDebugHelicopterTickData nextData)
		{
		}

		private void SetHelicopterTransformDataToView(PhysicsDebugHelicopterView view, PhysicsDebugHelicopterTickData data)
		{
		}

		private void SetHelicopterWheelsDataToView(PhysicsDebugHelicopterWheelView[] wheelsView, PhysicsDebugHelicopterWheelTickData[] wheelsNextData)
		{
		}

		private void SetHelicopterWheelsGroundDataToView(PhysicsDebugHelicopterView view, PhysicsDebugHelicopterTickData data, PhysicsDebugHelicopterTickData nextData)
		{
		}

		private void SetHelicopterVelocitiesDataToView(PhysicsDebugHelicopterView view, PhysicsDebugHelicopterTickData data)
		{
		}

		private void SetBattleCharacterDataToView(PhysicsDebugBattleCharacterView view, PhysicsDebugBattleCharacterTickData data, PhysicsDebugBattleCharacterTickData nextData)
		{
		}

		private void SetBattleCharacterTransformDataToView(PhysicsDebugBattleCharacterView view, PhysicsDebugBattleCharacterTickData data)
		{
		}

		private void SetBattleCharacterVelocitiesDataToView(PhysicsDebugBattleCharacterView view, PhysicsDebugBattleCharacterTickData data)
		{
		}

		private void SetBattleCharacterDebugDataToView(PhysicsDebugBattleCharacterView view, PhysicsDebugBattleCharacterTickData data, PhysicsDebugBattleCharacterTickData nextData)
		{
		}

		private void SetBattleCharacterGroundAndWaterCheckBySphereCastDebugDataToView(ref PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastView view, [In][IsReadOnly] ref PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData nextData)
		{
		}

		private void SetBattleCharacterWaterDebugDataToView(ref PhysicsDebugBattleCharacterWaterView view, [In][IsReadOnly] ref PhysicsDebugBattleCharacterWaterTickData nextData)
		{
		}

		private void SetBattleCharacterHeightAboveWaterDebugDataToView(ref PhysicsDebugBattleCharacterHeightAboveWaterView view, [In][IsReadOnly] ref PhysicsDebugBattleCharacterHeightAboveWaterTickData nextData)
		{
		}

		private void SetBattleCharacterWaterCheckByCollisionsDebugDataToView(ref PhysicsDebugBattleCharacterWaterCheckByCollisionsView view, [In][IsReadOnly] ref PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData nextData)
		{
		}

		private void SetBattleCharacterCharacterControllerInputVelocitySystemDataToView(ref PhysicsDebugCharacterControllerInputVelocitySystemView view, [In][IsReadOnly] ref PhysicsDebugCharacterControllerInputVelocitySystemTickData nextData)
		{
		}

		private void SetBattleCharacterManifoldsDataToView(PhysicsDebugBattleCharacterView view, PhysicsDebugBattleCharacterTickData data, PhysicsDebugBattleCharacterTickData nextData)
		{
		}

		private void SetKinematicObjectsControllerDataToView(PhysicsDebugKinematicObjectsControllerView view, PhysicsDebugKinematicObjectsControllerTickData data, PhysicsDebugKinematicObjectsControllerTickData nextData)
		{
		}

		private void SetKinematicObjectsControllerTransformDataToView(PhysicsDebugKinematicObjectsControllerView view, PhysicsDebugKinematicObjectsControllerTickData data)
		{
		}

		private void SetTimeOffsetDataToView(PhysicsDebugTimeOffsetView view, PhysicsDebugTimeOffsetData data)
		{
		}

		private void SetDeadReckoningDataToView(PhysicsDebugDeadReckoningView view, PhysicsDebugDeadReckoningData data)
		{
		}
	}
}
