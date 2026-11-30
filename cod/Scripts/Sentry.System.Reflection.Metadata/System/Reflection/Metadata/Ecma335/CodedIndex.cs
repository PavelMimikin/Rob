namespace System.Reflection.Metadata.Ecma335
{
	internal static class CodedIndex
	{
		private enum HasCustomAttributeTag
		{
			MethodDef = 0,
			Field = 1,
			TypeRef = 2,
			TypeDef = 3,
			Param = 4,
			InterfaceImpl = 5,
			MemberRef = 6,
			Module = 7,
			DeclSecurity = 8,
			Property = 9,
			Event = 10,
			StandAloneSig = 11,
			ModuleRef = 12,
			TypeSpec = 13,
			Assembly = 14,
			AssemblyRef = 15,
			File = 16,
			ExportedType = 17,
			ManifestResource = 18,
			GenericParam = 19,
			GenericParamConstraint = 20,
			MethodSpec = 21,
			BitCount = 5
		}

		private enum HasConstantTag
		{
			Field = 0,
			Param = 1,
			Property = 2,
			BitCount = 2
		}

		private enum CustomAttributeTypeTag
		{
			MethodDef = 2,
			MemberRef = 3,
			BitCount = 3
		}

		private enum HasDeclSecurityTag
		{
			TypeDef = 0,
			MethodDef = 1,
			Assembly = 2,
			BitCount = 2
		}

		private enum HasFieldMarshalTag
		{
			Field = 0,
			Param = 1,
			BitCount = 1
		}

		private enum HasSemanticsTag
		{
			Event = 0,
			Property = 1,
			BitCount = 1
		}

		private enum ImplementationTag
		{
			File = 0,
			AssemblyRef = 1,
			ExportedType = 2,
			BitCount = 2
		}

		private enum MemberForwardedTag
		{
			Field = 0,
			MethodDef = 1,
			BitCount = 1
		}

		private enum MemberRefParentTag
		{
			TypeDef = 0,
			TypeRef = 1,
			ModuleRef = 2,
			MethodDef = 3,
			TypeSpec = 4,
			BitCount = 3
		}

		private enum MethodDefOrRefTag
		{
			MethodDef = 0,
			MemberRef = 1,
			BitCount = 1
		}

		private enum ResolutionScopeTag
		{
			Module = 0,
			ModuleRef = 1,
			AssemblyRef = 2,
			TypeRef = 3,
			BitCount = 2
		}

		private enum TypeDefOrRefOrSpecTag
		{
			TypeDef = 0,
			TypeRef = 1,
			TypeSpec = 2,
			BitCount = 2
		}

		private enum TypeDefOrRefTag
		{
			TypeDef = 0,
			TypeRef = 1,
			BitCount = 2
		}

		private enum TypeOrMethodDefTag
		{
			TypeDef = 0,
			MethodDef = 1,
			BitCount = 1
		}

		private enum HasCustomDebugInformationTag
		{
			MethodDef = 0,
			Field = 1,
			TypeRef = 2,
			TypeDef = 3,
			Param = 4,
			InterfaceImpl = 5,
			MemberRef = 6,
			Module = 7,
			DeclSecurity = 8,
			Property = 9,
			Event = 10,
			StandAloneSig = 11,
			ModuleRef = 12,
			TypeSpec = 13,
			Assembly = 14,
			AssemblyRef = 15,
			File = 16,
			ExportedType = 17,
			ManifestResource = 18,
			GenericParam = 19,
			GenericParamConstraint = 20,
			MethodSpec = 21,
			Document = 22,
			LocalScope = 23,
			LocalVariable = 24,
			LocalConstant = 25,
			ImportScope = 26,
			BitCount = 5
		}

		public static int HasCustomAttribute(EntityHandle handle)
		{
			return 0;
		}

		public static int HasConstant(EntityHandle handle)
		{
			return 0;
		}

		public static int CustomAttributeType(EntityHandle handle)
		{
			return 0;
		}

		public static int HasDeclSecurity(EntityHandle handle)
		{
			return 0;
		}

		public static int HasFieldMarshal(EntityHandle handle)
		{
			return 0;
		}

		public static int HasSemantics(EntityHandle handle)
		{
			return 0;
		}

		public static int Implementation(EntityHandle handle)
		{
			return 0;
		}

		public static int MemberForwarded(EntityHandle handle)
		{
			return 0;
		}

		public static int MemberRefParent(EntityHandle handle)
		{
			return 0;
		}

		public static int MethodDefOrRef(EntityHandle handle)
		{
			return 0;
		}

		public static int ResolutionScope(EntityHandle handle)
		{
			return 0;
		}

		public static int TypeDefOrRef(EntityHandle handle)
		{
			return 0;
		}

		public static int TypeDefOrRefOrSpec(EntityHandle handle)
		{
			return 0;
		}

		public static int TypeOrMethodDef(EntityHandle handle)
		{
			return 0;
		}

		public static int HasCustomDebugInformation(EntityHandle handle)
		{
			return 0;
		}

		private static HasCustomAttributeTag ToHasCustomAttributeTag(System.Reflection.Metadata.HandleKind kind)
		{
			return HasCustomAttributeTag.MethodDef;
		}

		private static HasConstantTag ToHasConstantTag(System.Reflection.Metadata.HandleKind kind)
		{
			return HasConstantTag.Field;
		}

		private static CustomAttributeTypeTag ToCustomAttributeTypeTag(System.Reflection.Metadata.HandleKind kind)
		{
			return (CustomAttributeTypeTag)0;
		}

		private static HasDeclSecurityTag ToHasDeclSecurityTag(System.Reflection.Metadata.HandleKind kind)
		{
			return HasDeclSecurityTag.TypeDef;
		}

		private static HasFieldMarshalTag ToHasFieldMarshalTag(System.Reflection.Metadata.HandleKind kind)
		{
			return HasFieldMarshalTag.Field;
		}

		private static HasSemanticsTag ToHasSemanticsTag(System.Reflection.Metadata.HandleKind kind)
		{
			return HasSemanticsTag.Event;
		}

		private static ImplementationTag ToImplementationTag(System.Reflection.Metadata.HandleKind kind)
		{
			return ImplementationTag.File;
		}

		private static MemberForwardedTag ToMemberForwardedTag(System.Reflection.Metadata.HandleKind kind)
		{
			return MemberForwardedTag.Field;
		}

		private static MemberRefParentTag ToMemberRefParentTag(System.Reflection.Metadata.HandleKind kind)
		{
			return MemberRefParentTag.TypeDef;
		}

		private static MethodDefOrRefTag ToMethodDefOrRefTag(System.Reflection.Metadata.HandleKind kind)
		{
			return MethodDefOrRefTag.MethodDef;
		}

		private static ResolutionScopeTag ToResolutionScopeTag(System.Reflection.Metadata.HandleKind kind)
		{
			return ResolutionScopeTag.Module;
		}

		private static TypeDefOrRefOrSpecTag ToTypeDefOrRefOrSpecTag(System.Reflection.Metadata.HandleKind kind)
		{
			return TypeDefOrRefOrSpecTag.TypeDef;
		}

		private static TypeDefOrRefTag ToTypeDefOrRefTag(System.Reflection.Metadata.HandleKind kind)
		{
			return TypeDefOrRefTag.TypeDef;
		}

		private static TypeOrMethodDefTag ToTypeOrMethodDefTag(System.Reflection.Metadata.HandleKind kind)
		{
			return TypeOrMethodDefTag.TypeDef;
		}

		private static HasCustomDebugInformationTag ToHasCustomDebugInformationTag(System.Reflection.Metadata.HandleKind kind)
		{
			return HasCustomDebugInformationTag.MethodDef;
		}
	}
}
