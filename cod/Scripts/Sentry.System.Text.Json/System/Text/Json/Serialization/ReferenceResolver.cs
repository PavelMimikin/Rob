using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class ReferenceResolver
	{
		public abstract void AddReference(string referenceId, object value);

		public abstract string GetReference(object value, out bool alreadyExists);

		public abstract object ResolveReference(string referenceId);

		internal virtual void PopReferenceForCycleDetection()
		{
		}

		internal virtual void PushReferenceForCycleDetection(object value)
		{
		}

		internal virtual bool ContainsReferenceForCycleDetection(object value)
		{
			return false;
		}
	}
}
