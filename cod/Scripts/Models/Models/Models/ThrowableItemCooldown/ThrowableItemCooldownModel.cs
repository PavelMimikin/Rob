using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Models.PrimitiveModel;
using Models.References.Inventory;

namespace Models.Models.ThrowableItemCooldown
{
	public class ThrowableItemCooldownModel
	{
		private readonly Dictionary<ThrowableItemTypeDescription, IPrimitiveModel<long>> _models;

		public IPrimitiveModel<long> this[ThrowableItemTypeDescription description]
		{
			get
			{
				return null;
			}
		}

		public ThrowableItemCooldownModel(ReferenceMapData<ThrowableItemTypeDescription, IPrimitiveData<long>> data)
		{
		}

		public bool CheckOnCooldown(ThrowableItemTypeDescription description, long now)
		{
			return false;
		}
	}
}
