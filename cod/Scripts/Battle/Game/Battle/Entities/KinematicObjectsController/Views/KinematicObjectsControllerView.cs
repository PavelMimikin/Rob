using Core;
using Game.Battle.Entities.KinematicObjectsController.Models;
using Game.Battle.Target;
using Models.References.KinematicObject;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.KinematicObjectsController.Views
{
	public class KinematicObjectsControllerView : MonoBehaviour, ISerializationCallbackReceiver
	{
		[SerializeField]
		public KinematicObjectsControllerKinematicObjectData[] KinematicObjects;

		[SerializeField]
		public Transform InteractPoint;

		[SerializeField]
		public LocalizedString Name;

		[field: SerializeField]
		public TargetObjectView VehicleTargetObjectView { get; set; }

		[field: SerializeField]
		public TargetObjectView CharacterTargetObjectView { get; set; }

		[field: SerializeField]
		[field: HideInInspector]
		public IdentifiedProperty<KinematicObjectMovementStateDescription> PortalClosedStateHide { private get; set; }

		public KinematicObjectMovementStateDescription PortalClosedState { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
