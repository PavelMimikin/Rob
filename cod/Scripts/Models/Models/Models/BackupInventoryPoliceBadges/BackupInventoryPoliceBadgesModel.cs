using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Models.InventoryModel;
using Models.Models.PrimitiveModel;
using Models.References.Cop;

namespace Models.Models.BackupInventoryPoliceBadges
{
	public class BackupInventoryPoliceBadgesModel
	{
		private readonly Dictionary<PoliceBadgeDescription, IPrimitiveModel<int>> _models;

		public IPrimitiveModel<int> this[PoliceBadgeDescription description]
		{
			get
			{
				return null;
			}
		}

		public BackupInventoryPoliceBadgesModel(IReferenceMapData<PoliceBadgeDescription, IPrimitiveData<int>> policeBadgesData)
		{
		}

		public void UpdateValuesByInventory(IInventoryModel inventoryModel)
		{
		}

		public void Reset()
		{
		}
	}
}
