using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cinemachine;
using Content.ContentWrappers;
using Game.Battle.Entities.Car.Soaking;
using Game.Battle.EntityModel.Vehicles.Views;
using UnityEngine;
using UnityEngine.Serialization;
using Utils.Constraints.Components;
using Utils.LightProbesManager;
using Utils.TweenAnimation;

namespace Game.Battle.Entities.Car
{
	public class CarEntityView : MonoBehaviour, IComponentContent
	{
		[SerializeField]
		public Transform _transform;

		[Header("Wheels")]
		[SerializeField]
		public Transform _flWheel;

		[SerializeField]
		public Transform _frWheel;

		[SerializeField]
		public Transform _blWheel;

		[SerializeField]
		public Transform _brWheel;

		[Header("BrakeSupport")]
		[SerializeField]
		public Transform _flWheelBrakeSupport;

		[SerializeField]
		public Transform _frWheelBrakeSupport;

		[SerializeField]
		public Transform _blWheelBrakeSupport;

		[SerializeField]
		public Transform _brWheelBrakeSupport;

		[Header("Vfx")]
		[SerializeField]
		public Transform FlWheelVfxSpawnPoint;

		[SerializeField]
		public Transform FrWheelVfxSpawnPoint;

		[SerializeField]
		public Transform BlWheelVfxSpawnPoint;

		[SerializeField]
		public Transform BrWheelVfxSpawnPoint;

		[SerializeField]
		public Transform ExhaustSmokeVfxSpawnPoint;

		[SerializeField]
		public TweenAnimation[] steeringWheelAdjustmentAnims;

		private bool _isMaleDriver;

		private Vector3 _flWheelStartLocalPosition;

		private Vector3 _frWheelStartLocalPosition;

		private Vector3 _blWheelStartLocalPosition;

		private Vector3 _brWheelStartLocalPosition;

		private Quaternion _flWheelStartLocalRotation;

		private Quaternion _frWheelStartLocalRotation;

		private Quaternion _blWheelStartLocalRotation;

		private Quaternion _brWheelStartLocalRotation;

		[field: FormerlySerializedAs("<Vehicle>k__BackingField")]
		[field: Header("Vehicle")]
		[field: SerializeField]
		public VehicleEntityView VehicleEntity { get; private set; }

		public bool HasRearBrakes
		{
			get
			{
				return false;
			}
		}

		[field: SerializeField]
		public GameObject BlSkidSoundEmitter { get; private set; }

		[field: SerializeField]
		public GameObject BrSkidSoundEmitter { get; private set; }

		[field: Header("Common")]
		[field: SerializeField]
		public VehicleAnimationView CarAnimationView { get; private set; }

		[field: SerializeField]
		public TweenAnimation SpoilerAnimation { get; private set; }

		[field: Header("Light")]
		[field: SerializeField]
		public CarMaterialView CarMaterialView { get; private set; }

		[field: SerializeField]
		public CarHeadlightsView CarHeadlightsView { get; private set; }

		[field: Header("Soaking")]
		[field: SerializeField]
		public CarSoakingView CarSoakingView { get; private set; }

		[field: Header("Presentation")]
		[field: SerializeField]
		public CinemachineVirtualCamera PresentationCamera { get; private set; }

		[field: Header("Constraints")]
		[field: SerializeField]
		public ConstraintIslandComponent SuspensionConstraints { get; private set; }

		[field: SerializeField]
		[field: Space]
		public LightProbeReceiver LightProbeReceiver { get; private set; }

		private void Awake()
		{
		}

		public void SetPositionAndOrientation([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public void SetFLWheelTransform([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public void SetFRWheelTransform([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public void SetBLWheelTransform([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public void SetBRWheelTransform([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public void SetFLBrakeSupport([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public void SetFRBrakeSupport([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public void SetBLBrakeSupport([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public void SetBRBrakeSupport([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public void SetDriverIsMale(bool isMale)
		{
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
