using Framework.Core.BinaryStream;

namespace Models.References.MoneyWorkbench
{
	public static class MoneyWorkbenchBonusEntryBinarySerializer
	{
		public static void WriteMoneyWorkbenchBonusEntry(this IBinaryWriteStream stream0, MoneyWorkbenchBonusEntry value)
		{
		}

		public static bool TryReadMoneyWorkbenchBonusEntry(this IBinaryReadStream stream0, out MoneyWorkbenchBonusEntry value0)
		{
			value0 = null;
			return false;
		}
	}
}
