using System.Collections;
using System.Collections.Generic;
using Models.Models.PocketSlotModel;
using Models.Models.ReadOnlyDictionaryModel;
using Models.References.Inventory;

namespace Models.Models.PocketSlotsModel
{
	public interface IPocketSlotsModel : IReadOnlyDictionaryModel<PocketSlotDescription, IPocketSlotModel>, IReadOnlyDictionary<PocketSlotDescription, IPocketSlotModel>, IEnumerable<KeyValuePair<PocketSlotDescription, IPocketSlotModel>>, IEnumerable, IReadOnlyCollection<KeyValuePair<PocketSlotDescription, IPocketSlotModel>>
	{
		IPocketSlotModel this[int index] { get; }
	}
}
