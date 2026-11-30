using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.External.Tools.Extensions
{
	internal static class JArrayExtension
	{
		public static void AddAnyBoxedType(this JArray jsonArray, object value)
		{
		}

		public static IEnumerable<object> GetAnyBoxedTypeOfValues(this JArray jsonArray)
		{
			return null;
		}
	}
}
