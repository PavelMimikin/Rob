using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct MethodImport
	{
		private readonly MethodImportAttributes _attributes;

		private readonly StringHandle _name;

		private readonly ModuleReferenceHandle _module;

		public MethodImportAttributes Attributes
		{
			get
			{
				return MethodImportAttributes.None;
			}
		}

		public StringHandle Name
		{
			get
			{
				return default(StringHandle);
			}
		}

		public ModuleReferenceHandle Module
		{
			get
			{
				return default(ModuleReferenceHandle);
			}
		}

		internal MethodImport(MethodImportAttributes attributes, StringHandle name, ModuleReferenceHandle module)
		{
			_attributes = MethodImportAttributes.None;
			_name = default(StringHandle);
			_module = default(ModuleReferenceHandle);
		}
	}
}
