using Models.Models.InventoryModel;

namespace Models.Inventory
{
	public static class DynamicLineCountInventoryExtension
	{
		public static void ResetLineCount(this IInventoryModel inventory)
		{
		}

		public static void RestrictLineCount(this IInventoryModel inventory)
		{
		}

		private static void SetLineCount(this IInventoryModel inventory, int lineCount)
		{
		}

		private static int GetNotEmptyLineCount(this IInventoryModel inventory)
		{
			return 0;
		}
	}
}
