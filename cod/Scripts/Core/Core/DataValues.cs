using System;
using Framework.Replication.Data;
using Framework.Replication.Serializer.Stream.Write;
using Framework.Value.Values;

namespace Core
{
	public static class DataValues
	{
		[ThreadStatic]
		private static WriteStreamSerializer _serializer;

		public static IValue ToValue(IData data)
		{
			return null;
		}
	}
}
