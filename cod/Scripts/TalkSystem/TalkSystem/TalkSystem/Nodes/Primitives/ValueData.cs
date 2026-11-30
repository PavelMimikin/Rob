using System;
using TalkSystem.TalkSystem.Runtime.Primitives;
using UnityEngine;

namespace TalkSystem.TalkSystem.Nodes.Primitives
{
	[Serializable]
	public class ValueData
	{
		[SerializeField]
		private string _value;

		[field: SerializeField]
		public global::TalkSystem.TalkSystem.Runtime.Primitives.ValueType Type { get; private set; }

		public ValueData()
		{
		}

		public ValueData(global::TalkSystem.TalkSystem.Runtime.Primitives.ValueType type, string value)
		{
		}

		public int GetInt()
		{
			return 0;
		}

		public string GetString()
		{
			return null;
		}

		public TEnum GetEnum<TEnum>() where TEnum : struct, Enum
		{
			return default(TEnum);
		}
	}
}
