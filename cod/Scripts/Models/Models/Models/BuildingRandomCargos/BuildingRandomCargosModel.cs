using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Data;
using Models.Models.BuildingRandomCargo;
using Models.References.Cargo;

namespace Models.Models.BuildingRandomCargos
{
	public class BuildingRandomCargosModel
	{
		private readonly Dictionary<LocationRandomCargoDescription, BuildingRandomCargoModel> _models;

		public BuildingRandomCargoModel this[LocationRandomCargoDescription description]
		{
			get
			{
				return null;
			}
		}

		public BuildingRandomCargosModel(ReferenceMapData<LocationRandomCargoDescription, RandomCargoData> cargosData, ReadOnlyEnum<LocationRandomCargoDescription> descriptions)
		{
		}
	}
}
