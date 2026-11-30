using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cinemachine;
using Game.Battle.Entities.Car;
using Game.Battle.Entities.Helicopter.Views;
using Game.Battle.EntityModel.Vehicles.Views;
using Game.Global;
using UnityEngine;
using UnityEngine.Serialization;
using Utils.LightProbesManager;

namespace Game.Battle.EntityModel.Helicopter.Views
{
	public class HelicopterEntityView : MonoBehaviour
	{
		[Header("Rotors")]
		[SerializeField]
		public HelicopterRotorView MainRotor;

		[SerializeField]
		public HelicopterRotorView SecondaryRotor;

		[SerializeField]
		public HelicopterBladeBlurView HelicopterBladeBlurView;

		[Header("Chassis")]
		[SerializeField]
		public HelicopterChassisView LeftChassis;

		[SerializeField]
		public HelicopterChassisView RightChassis;

		[Header("Vfx")]
		[SerializeField]
		public Transform LandingEffectPoint;

		[field: FormerlySerializedAs("<Vehicle>k__BackingField")]
		[field: Header("Vehicle")]
		[field: SerializeField]
		public VehicleEntityView VehicleEntity { get; private set; }

		[field: SerializeField]
		public VehicleAnimationView AnimationView { get; private set; }

		[field: Header("Common")]
		[field: SerializeField]
		public Transform Transform { get; private set; }

		[field: Header("Materials")]
		[field: SerializeField]
		public HelicopterMaterialView HelicopterMaterialView { get; private set; }

		[field: SerializeField]
		public MaterialInstanceWrapper MaterialInstanceProvider { get; private set; }

		[field: SerializeField]
		public LightProbeReceiver LightProbeReceiver { get; private set; }

		[field: Header("Presentation")]
		[field: SerializeField]
		public CinemachineVirtualCamera PresentationCamera { get; private set; }

		public void SetPosition([In][IsReadOnly] ref Vector3 position)
		{
		}

		public void SetOrientation([In][IsReadOnly] ref Quaternion orientation)
		{
		}
	}
}
