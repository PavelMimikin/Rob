using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class UMXDataPackArraySerializer
	{
		public static T[] Serializer<T, U>(List<U> runtimeDataEnumerable) where T : struct, UMXDataPackSerializer<U>
		{
			return null;
		}

		public static void Deserializer<T, U>(T[] dataPackDataArray, List<U> runtimeDataList) where T : struct, UMXDataPackSerializer<U> where U : new()
		{
		}
	}
}
