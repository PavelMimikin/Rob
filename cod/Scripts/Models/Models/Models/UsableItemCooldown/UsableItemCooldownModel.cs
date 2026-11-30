using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Models.PrimitiveModel;
using Models.References.Inventory;

namespace Models.Models.UsableItemCooldown
{
	public class UsableItemCooldownModel
	{
		private readonly Dictionary<UsableItemTypeDescription, IPrimitiveModel<long>> _models;

		public IPrimitiveModel<long> this[UsableItemTypeDescription description]
		{
			get
			{
				return null;
			}
		}

		public UsableItemCooldownModel(ReferenceMapData<UsableItemTypeDescription, IPrimitiveData<long>> data)
		{
		}

		public bool CheckOnCooldown(UsableItemTypeDescription description, long now)
		{
			return false;
		}
	}
}
