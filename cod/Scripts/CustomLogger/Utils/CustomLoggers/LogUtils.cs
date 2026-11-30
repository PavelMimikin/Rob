using System;

namespace Utils.CustomLoggers
{
	public static class LogUtils
	{
		public static TResult AndReturn<TResult>(this Exception _, TResult value)
		{
			return default(TResult);
		}

		public static string Truncate(this string stringToCrop, int minLength = 4, int length = 8)
		{
			return null;
		}
	}
}
