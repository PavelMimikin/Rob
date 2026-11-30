using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Reflection
{
	[NullableContext(1)]
	[Nullable(0)]
	[ExcludeFromCodeCoverage]
	internal sealed class NullabilityInfoContext
	{
		[NullableContext(0)]
		[Flags]
		private enum NotAnnotatedStatus
		{
			None = 0,
			Private = 1,
			Internal = 2
		}

		[NullableContext(2)]
		[Nullable(0)]
		[IsReadOnly]
		private struct NullableAttributeStateParser
		{
			[Nullable(1)]
			private static readonly object UnknownByte;

			private readonly object _nullableAttributeArgument;

			public static NullableAttributeStateParser Unknown
			{
				get
				{
					return default(NullableAttributeStateParser);
				}
			}

			public NullableAttributeStateParser(object nullableAttributeArgument)
			{
				_nullableAttributeArgument = null;
			}

			public bool ParseNullableState(int index, ref NullabilityState state)
			{
				return false;
			}
		}

		private const string CompilerServicesNameSpace = "System.Runtime.CompilerServices";

		private readonly Dictionary<Module, NotAnnotatedStatus> _publicOnlyModules;

		private readonly Dictionary<MemberInfo, NullabilityState> _context;

		[CompilerGenerated]
		private static readonly bool _003CIsSupported_003Ek__BackingField;

		internal static bool IsSupported
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSupported_003Ek__BackingField;
			}
		}

		[NullableContext(2)]
		private NullabilityState? GetNullableContext(MemberInfo memberInfo)
		{
			return null;
		}

		public NullabilityInfo Create(ParameterInfo parameterInfo)
		{
			return null;
		}

		private void CheckParameterMetadataType(ParameterInfo parameter, NullabilityInfo nullability)
		{
		}

		private static ParameterInfo GetMetaParameter(MethodBase metaMethod, ParameterInfo parameter)
		{
			return null;
		}

		private static MethodInfo GetMethodMetadataDefinition(MethodInfo method)
		{
			return null;
		}

		private static void CheckNullabilityAttributes(NullabilityInfo nullability, IList<CustomAttributeData> attributes)
		{
		}

		public NullabilityInfo Create(PropertyInfo propertyInfo)
		{
			return null;
		}

		private bool IsPrivateOrInternalMethodAndAnnotationDisabled(MethodBase method)
		{
			return false;
		}

		public NullabilityInfo Create(EventInfo eventInfo)
		{
			return null;
		}

		public NullabilityInfo Create(FieldInfo fieldInfo)
		{
			return null;
		}

		private static void EnsureIsSupported()
		{
		}

		private bool IsPrivateOrInternalFieldAndAnnotationDisabled(FieldInfo fieldInfo)
		{
			return false;
		}

		private bool IsPublicOnly(bool isPrivate, bool isFamilyAndAssembly, bool isAssembly, Module module)
		{
			return false;
		}

		private static NotAnnotatedStatus PopulateAnnotationInfo(IList<CustomAttributeData> customAttributes)
		{
			return NotAnnotatedStatus.None;
		}

		private NullabilityInfo GetNullabilityInfo(MemberInfo memberInfo, Type type, NullableAttributeStateParser parser)
		{
			return null;
		}

		private NullabilityInfo GetNullabilityInfo(MemberInfo memberInfo, Type type, NullableAttributeStateParser parser, ref int index)
		{
			return null;
		}

		private static NullableAttributeStateParser CreateParser(IList<CustomAttributeData> customAttributes)
		{
			return default(NullableAttributeStateParser);
		}

		private void TryLoadGenericMetaTypeNullability(MemberInfo memberInfo, NullabilityInfo nullability)
		{
		}

		private static MemberInfo GetMemberMetadataDefinition(MemberInfo member)
		{
			return null;
		}

		private static Type GetPropertyMetaType(PropertyInfo property)
		{
			return null;
		}

		private void CheckGenericParameters(NullabilityInfo nullability, MemberInfo metaMember, Type metaType, [Nullable(2)] Type reflectedType)
		{
		}

		private bool TryUpdateGenericParameterNullability(NullabilityInfo nullability, Type genericParameter, [Nullable(2)] Type reflectedType)
		{
			return false;
		}

		private bool TryUpdateGenericTypeParameterNullabilityFromReflectedType(NullabilityInfo nullability, Type genericParameter, Type context, Type reflectedType)
		{
			return false;
		}

		private static bool TryPopulateNullabilityInfo(NullabilityInfo nullability, NullableAttributeStateParser parser, ref int index)
		{
			return false;
		}

		[NullableContext(2)]
		private static NullabilityState TranslateByte(object value)
		{
			return NullabilityState.Unknown;
		}

		private static NullabilityState TranslateByte(byte b)
		{
			return NullabilityState.Unknown;
		}

		private static bool IsValueTypeOrValueTypeByRef(Type type)
		{
			return false;
		}
	}
}
