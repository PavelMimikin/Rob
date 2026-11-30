using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Models.BreachStateEntity;
using Models.References.Inventory;

namespace Models.Models.BreachEntity
{
	public class BreachEntityModel
	{
		private readonly Func<IEnumerable<InventoryItemDescription>> _breachItemsFunc;

		[CompilerGenerated]
		private readonly long _003CCastTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CBreachDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachStateEntityModel _003CBreachStateEntityModel_003Ek__BackingField;

		public long CastTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCastTime_003Ek__BackingField;
			}
		}

		public long BreachDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CBreachDuration_003Ek__BackingField;
			}
		}

		public BreachStateEntityModel BreachStateEntityModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBreachStateEntityModel_003Ek__BackingField;
			}
		}

		public BreachEntityModel(long castTime, long breachDuration, Func<IEnumerable<InventoryItemDescription>> breachItemsFunc, BreachStateEntityModel breachStateEntityModel)
		{
		}

		public IEnumerable<InventoryItemDescription> GetBreachItems()
		{
			return null;
		}
	}
}
