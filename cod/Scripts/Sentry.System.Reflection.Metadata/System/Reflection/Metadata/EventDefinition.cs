using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct EventDefinition
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private EventDefinitionHandle Handle
		{
			get
			{
				return default(EventDefinitionHandle);
			}
		}

		public StringHandle Name
		{
			get
			{
				return default(StringHandle);
			}
		}

		public EventAttributes Attributes
		{
			get
			{
				return EventAttributes.None;
			}
		}

		public EntityHandle Type
		{
			get
			{
				return default(EntityHandle);
			}
		}

		[NullableContext(1)]
		internal EventDefinition(System.Reflection.Metadata.MetadataReader reader, EventDefinitionHandle handle)
		{
			_reader = null;
			_rowId = 0;
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}

		public EventAccessors GetAccessors()
		{
			return default(EventAccessors);
		}
	}
}
