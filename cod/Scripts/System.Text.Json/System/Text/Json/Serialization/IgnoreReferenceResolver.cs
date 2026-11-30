using System.Collections.Generic;

namespace System.Text.Json.Serialization
{
	internal sealed class IgnoreReferenceResolver : ReferenceResolver
	{
		private Stack<ReferenceEqualsWrapper> _stackForCycleDetection;

		internal override void PopReferenceForCycleDetection()
		{
		}

		internal override bool ContainsReferenceForCycleDetection(object value)
		{
			return false;
		}

		internal override void PushReferenceForCycleDetection(object value)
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
