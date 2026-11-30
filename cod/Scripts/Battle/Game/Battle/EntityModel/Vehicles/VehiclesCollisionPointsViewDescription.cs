using AK.Wwise;
using UnityEngine;

namespace Game.Battle.EntityModel.Vehicles
{
	[CreateAssetMenu(fileName = "VehiclesCollisionPointsViewDescription", menuName = "ScriptableObjects/VehiclesCollisionPointsViewDescription")]
	public class VehiclesCollisionPointsViewDescription : ScriptableObject
	{
		[field: Header("Search Settings")]
		[field: Tooltip("Радиус поиска транспорта от игрока. Если транспорт находится за пределами радиуса, то точки коллизий для него искаться не будут.")]
		[field: SerializeField]
		public float SearchRadius { get; private set; }

		[field: Tooltip("Максимально возможное количество транспорта при поиске точек коллизий. Если в радиусе находится транспорта больше, чем это значение, то выбираются ближайшие в приоритете.")]
		[field: SerializeField]
		public int MaxVehiclesCount { get; private set; }

		[field: Header("Advanced Search Settings")]
		[field: Tooltip("Максимальный косинус угла между глобальным вектором вверх и вертикальным базис вектором автомобиля при котором будет учитываться террейн в поиске. Может принимать значения в диапазоне [-1, 1], где 1 = автомобиль стоит так, что его вертикальный вектор направлен идеально вверх, а -1 = направлен идеально вниз (перевернут)")]
		[field: SerializeField]
		public float TerrainFilterCos { get; private set; }

		[field: SerializeField]
		public Switch BreakableWwiseSwitch { get; private set; }
	}
}
