using System;
using System.Collections.Generic;

namespace Tripolygon.UModeler.Models
{
	public sealed class UMPropertySerializer : IPropertySerializer
	{
		[Serializable]
		private struct ValueInfo
		{
			public string key;

			public int type;

			public string value;

			public static ValueInfo Create(string key, object value)
			{
				return default(ValueInfo);
			}

			private static int GetType(object value)
			{
				return 0;
			}

			private static string ToString(object value)
			{
				return null;
			}

			public object GetValue()
			{
				return null;
			}
		}

		[Serializable]
		private class ValueArrayInfo
		{
			public ValueInfo[] values;
		}

		private readonly Dictionary<string, object> valueByKey;

		public bool CanWrite
		{
			get
			{
				return false;
			}
		}

		public object GetValue(string key, Type propertyType)
		{
			return null;
		}

		public void SetValue(string key, Type propertyType, object value)
		{
		}

		public void DeleteValue(string key)
		{
		}

		public string ToJson()
		{
			return null;
		}

		public void FromJson(string json)
		{
		}
	}
}
