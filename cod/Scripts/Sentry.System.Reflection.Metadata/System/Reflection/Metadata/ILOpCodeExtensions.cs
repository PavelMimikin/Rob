namespace System.Reflection.Metadata
{
	internal static class ILOpCodeExtensions
	{
		public static bool IsBranch(this ILOpCode opCode)
		{
			return false;
		}

		public static int GetBranchOperandSize(this ILOpCode opCode)
		{
			return 0;
		}

		public static ILOpCode GetShortBranch(this ILOpCode opCode)
		{
			return ILOpCode.Nop;
		}

		public static ILOpCode GetLongBranch(this ILOpCode opCode)
		{
			return ILOpCode.Nop;
		}
	}
}
