using System.Collections.Generic;

namespace System.Text.Json.Serialization
{
	internal sealed class PreserveReferenceResolver : ReferenceResolver
	{
		private uint _referenceCount;

		private readonly Dictionary<string, object> _referenceIdToObjectMap;

		private readonly Dictionary<object, string> _objectToReferenceIdMap;

		public PreserveReferenceResolver(bool writing)
		{
		}

		public override void AddReference(string referenceId, object value)
		{
		}

		public override string GetReference(object value, out bool alreadyExists)
		{
			alreadyExists = default(bool);
			return null;
		}

		public override object ResolveReference(string referenceId)
		{
			return null;
		}
	}
}
