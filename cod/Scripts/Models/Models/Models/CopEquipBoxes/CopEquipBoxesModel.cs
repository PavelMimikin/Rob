using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Models.CopEquipBox;
using Models.References;

namespace Models.Models.CopEquipBoxes
{
	public class CopEquipBoxesModel
	{
		private readonly Dictionary<LocationCopEquipBoxDescription, CopEquipBoxModel> _models;

		public CopEquipBoxModel this[LocationCopEquipBoxDescription description]
		{
			get
			{
				return null;
			}
		}

		public CopEquipBoxesModel(ReadOnlyEnum<LocationCopEquipBoxDescription> descriptions, ReferenceMapData<LocationCopEquipBoxDescription, IPrimitiveData<bool>> copEquipBoxesData)
		{
		}
	}
}
