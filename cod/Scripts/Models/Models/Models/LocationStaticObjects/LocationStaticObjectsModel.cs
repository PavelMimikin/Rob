using Framework.Replication.Enum;
using Models.Models.PhysicsBodies;
using Models.Models.WorldEntities;
using Models.References.HideObject;
using Models.References.Location;

namespace Models.Models.LocationStaticObjects
{
	public class LocationStaticObjectsModel
	{
		public void Add(LocationDescription location, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public void Remove(LocationDescription location, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private void AddHideObjects(ReadOnlyEnum<LocationHideObjectDescription> hideObjects, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private void RemoveHideObjects(ReadOnlyEnum<LocationHideObjectDescription> hideObjects, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
