namespace System.Threading.Tasks.Sources
{
	internal static class ManualResetValueTaskSourceCoreShared
	{
		internal static readonly Action<object> s_sentinel;

		private static void CompletionSentinel(object _)
		{
		}
	}
}
