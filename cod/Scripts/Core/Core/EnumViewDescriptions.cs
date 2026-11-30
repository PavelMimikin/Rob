using System.Collections.Generic;
using UnityEngine;

namespace Core
{
	public abstract class EnumViewDescriptions : ScriptableObject
	{
		public abstract bool TryGetGuidById(string id, out string guid);

		public abstract bool TryGetIdByGuid(string guid, out string id);

		public abstract IEnumerable<string> GetIds();
	}
	public abstract class EnumViewDescriptions<T> : EnumViewDescriptions, ISerializationCallbackReceiver where T : EnumViewDescription
	{
		private readonly Dictionary<string, T> _dictionary;

		private readonly Dictionary<string, string> _guidById;

		public List<T> List { get; private set; }

		public T this[string guid]
		{
			get
			{
				return null;
			}
		}

		protected int Count
		{
			get
			{
				return 0;
			}
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		public override bool TryGetGuidById(string id, out string guid)
		{
			guid = null;
			return false;
		}

		public override bool TryGetIdByGuid(string guid, out string id)
		{
			id = null;
			return false;
		}

		public override IEnumerable<string> GetIds()
		{
			return null;
		}
	}
}
