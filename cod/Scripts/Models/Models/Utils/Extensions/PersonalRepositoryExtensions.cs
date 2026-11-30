using System;
using Models.References.Inventory;

namespace Models.Utils.Extensions
{
	public static class PersonalRepositoryExtensions
	{
		public static readonly Func<InventoryItemDescription, bool> IsItemAllowedFunc;

		public static bool IsItemAllowed(InventoryItemDescription item)
		{
			return false;
		}
	}
}
