using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct EditAndContinueLogEntry : IEquatable<EditAndContinueLogEntry>
	{
		[CompilerGenerated]
		private readonly EntityHandle _003CHandle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EditAndContinueOperation _003COperation_003Ek__BackingField;

		public EntityHandle Handle
		{
			[CompilerGenerated]
			get
			{
				return _003CHandle_003Ek__BackingField;
			}
		}

		public EditAndContinueOperation Operation
		{
			[CompilerGenerated]
			get
			{
				return _003COperation_003Ek__BackingField;
			}
		}

		public EditAndContinueLogEntry(EntityHandle handle, EditAndContinueOperation operation)
		{
			_003CHandle_003Ek__BackingField = default(EntityHandle);
			_003COperation_003Ek__BackingField = EditAndContinueOperation.Default;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(EditAndContinueLogEntry other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
