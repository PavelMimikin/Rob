using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ModuleDefinition
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		public int Generation
		{
			get
			{
				return 0;
			}
		}

		public StringHandle Name
		{
			get
			{
				return default(StringHandle);
			}
		}

		public GuidHandle Mvid
		{
			get
			{
				return default(GuidHandle);
			}
		}

		public GuidHandle GenerationId
		{
			get
			{
				return default(GuidHandle);
			}
		}

		public GuidHandle BaseGenerationId
		{
			get
			{
				return default(GuidHandle);
			}
		}

		[NullableContext(1)]
		internal ModuleDefinition(System.Reflection.Metadata.MetadataReader reader)
		{
			_reader = null;
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}
	}
}
