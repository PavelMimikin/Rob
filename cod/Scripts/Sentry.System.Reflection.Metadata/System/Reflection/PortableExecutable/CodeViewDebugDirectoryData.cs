using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct CodeViewDebugDirectoryData
	{
		[CompilerGenerated]
		private readonly Guid _003CGuid_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CAge_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CPath_003Ek__BackingField;

		public Guid Guid
		{
			[CompilerGenerated]
			get
			{
				return _003CGuid_003Ek__BackingField;
			}
		}

		public int Age
		{
			[CompilerGenerated]
			get
			{
				return _003CAge_003Ek__BackingField;
			}
		}

		public string Path
		{
			[CompilerGenerated]
			get
			{
				return _003CPath_003Ek__BackingField;
			}
		}

		internal CodeViewDebugDirectoryData(Guid guid, int age, string path)
		{
			_003CGuid_003Ek__BackingField = default(Guid);
			_003CAge_003Ek__BackingField = 0;
			_003CPath_003Ek__BackingField = null;
		}
	}
}
