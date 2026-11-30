using System.Runtime.CompilerServices;

namespace System.Diagnostics.CodeAnalysis
{
	[NullableContext(2)]
	[Nullable(0)]
	[ExcludeFromCodeCoverage]
	[DebuggerNonUserCode]
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
	internal sealed class DynamicDependencyAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly string _003CMemberSignature_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DynamicallyAccessedMemberTypes _003CMemberTypes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Type _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CTypeName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CAssemblyName_003Ek__BackingField;

		public string MemberSignature
		{
			[CompilerGenerated]
			get
			{
				return _003CMemberSignature_003Ek__BackingField;
			}
		}

		public DynamicallyAccessedMemberTypes MemberTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CMemberTypes_003Ek__BackingField;
			}
		}

		public Type Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public string TypeName
		{
			[CompilerGenerated]
			get
			{
				return _003CTypeName_003Ek__BackingField;
			}
		}

		public string AssemblyName
		{
			[CompilerGenerated]
			get
			{
				return _003CAssemblyName_003Ek__BackingField;
			}
		}

		public string Condition { get; set; }

		[NullableContext(1)]
		public DynamicDependencyAttribute(string memberSignature)
		{
		}

		[NullableContext(1)]
		public DynamicDependencyAttribute(string memberSignature, Type type)
		{
		}

		[NullableContext(1)]
		public DynamicDependencyAttribute(string memberSignature, string typeName, string assemblyName)
		{
		}

		[NullableContext(1)]
		public DynamicDependencyAttribute(DynamicallyAccessedMemberTypes memberTypes, Type type)
		{
		}

		[NullableContext(1)]
		public DynamicDependencyAttribute(DynamicallyAccessedMemberTypes memberTypes, string typeName, string assemblyName)
		{
		}
	}
}
