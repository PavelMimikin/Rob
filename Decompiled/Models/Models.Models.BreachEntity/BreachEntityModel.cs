using System;
using System.Collections.Generic;
using Models.Models.BreachStateEntity;
using Models.References.Inventory;

namespace Models.Models.BreachEntity;

public class BreachEntityModel
{
	private readonly Func<IEnumerable<InventoryItemDescription>> _breachItemsFunc;

	public long CastTime { get; }

	public long BreachDuration { get; }

	public BreachStateEntityModel BreachStateEntityModel { get; }

	public BreachEntityModel(long castTime, long breachDuration, Func<IEnumerable<InventoryItemDescription>> breachItemsFunc, BreachStateEntityModel breachStateEntityModel)
	{
	}

	public IEnumerable<InventoryItemDescription> GetBreachItems()
	{
		return null;
	}
}
