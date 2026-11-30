using Game.Battle.EntityModel.Water;
using UnityEngine;

namespace Game.Battle.Entities.Car.Soaking
{
	public class CarSoakingView : MonoBehaviour
	{
		[SerializeField]
		[Range(0f, 1f)]
		private float _dryingSpeed;

		[SerializeField]
		[Range(0f, 1f)]
		private float _dryingSpeedMinimal;

		[Tooltip("Чтобы линия намокания не выглядела заметно по воксельному, нужно чтобы сразу несколько вокселей постепенно намокали при пересечении воды, не делайте SoakingStartOffsetY меньше 2 * WetMapVoxelSize.")]
		[SerializeField]
		[Range(-1f, 1f)]
		private float _soakingStartOffsetY;

		[SerializeField]
		[Range(-1f, 1f)]
		private float _soakingCompleteOffsetY;

		[SerializeField]
		private bool _debugSoakingUsingGizmos;

		private CarSoakingMechanic _carSoakingMechanic;

		[field: SerializeField]
		public CarMaterialView CarMaterialView { get; private set; }

		[field: SerializeField]
		public float WetMapVoxelSize { get; private set; }

		public void Initialize(CarSoakingModel model, WorldWaterZonesClientModel waterZonesModel, bool locationHasWaterZones)
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		public void ClearSoaking()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
