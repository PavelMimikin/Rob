using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Models.BuildingStaticCargo;
using Models.References.Cargo;

namespace Models.Models.BuildingStaticCargos
{
	public class BuildingStaticCargosModel
	{
		private readonly Dictionary<LocationStaticCargoDescription, BuildingStaticCargoModel> _models;

		public BuildingStaticCargoModel this[LocationStaticCargoDescription description]
		{
			get
			{
				return null;
			}
		}

		public BuildingStaticCargosModel(ReferenceMapData<LocationStaticCargoDescription, IPrimitiveData<bool>> cargosData, ReadOnlyEnum<LocationStaticCargoDescription> descriptions)
		{
		}
	}
}
