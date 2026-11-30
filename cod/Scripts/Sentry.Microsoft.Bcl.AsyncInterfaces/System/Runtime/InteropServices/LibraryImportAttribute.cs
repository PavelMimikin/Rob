using System.Runtime.CompilerServices;

namespace System.Runtime.InteropServices
{
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	internal sealed class LibraryImportAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CLibraryName_003Ek__BackingField;

		public string LibraryName
		{
			[CompilerGenerated]
			get
			{
				return _003CLibraryName_003Ek__BackingField;
			}
		}

		public string EntryPoint { get; set; }

		public StringMarshalling StringMarshalling { get; set; }

		public Type StringMarshallingCustomType { get; set; }

		public bool SetLastError { get; set; }

		public LibraryImportAttribute(string libraryName)
		{
		}
	}
}
