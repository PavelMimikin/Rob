using System.Collections;
using System.Collections.Generic;
using Models.Models.InventorySlotModel;
using Models.Models.ReadOnlyDictionaryModel;
using Models.References.Inventory;

namespace Models.Models.InventorySlotsModel
{
	public interface IInventorySlotsModel : IReadOnlyDictionaryModel<InventorySlotDescription, IInventorySlotModel>, IReadOnlyDictionary<InventorySlotDescription, IInventorySlotModel>, IEnumerable<KeyValuePair<InventorySlotDescription, IInventorySlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair<InventorySlotDescription, IInventorySlotModel>>
	{
		IInventorySlotModel this[int index] { get; }
	}
}
