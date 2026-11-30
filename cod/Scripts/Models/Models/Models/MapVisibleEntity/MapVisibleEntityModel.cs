using Framework.Replication.Data.Primitive;
using Models.Data.MapVisibleEntity;
using Models.Models.LocationBounds;

namespace Models.Models.MapVisibleEntity
{
	public class MapVisibleEntityModel
	{
		private readonly MapVisibleEntityData _data;

		private readonly LocationBoundsModel _locationBoundsModel;

		public float X
		{
			get
			{
				return 0f;
			}
		}

		public float Z
		{
			get
			{
				return 0f;
			}
		}

		public MapVisibleEntityModel(MapVisibleEntityData data, LocationBoundsModel locationBoundsModel)
		{
		}

		public void Set(int entityId)
		{
		}

		public void Unset()
		{
		}

		public void UpdatePosition(float x, float z)
		{
		}

		private void UpdateCoordinate(IPrimitiveData<int> data, int value)
		{
		}
	}
}
