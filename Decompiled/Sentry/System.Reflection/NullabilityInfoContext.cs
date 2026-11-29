using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Reflection;

[ExcludeFromCodeCoverage]
internal sealed class NullabilityInfoContext
{
	[Flags]
	private enum NotAnnotatedStatus
	{
		None = 0,
		Private = 1,
		Internal = 2
	}

	private readonly struct NullableAttributeStateParser(object? nullableAttributeArgument)
	{
		private static readonly object UnknownByte;

		private readonly object? _nullableAttributeArgument = null;

		public static NullableAttributeStateParser Unknown => default;

		public bool ParseNullableState(int index, ref NullabilityState state)
		{
			return false;
		}
	}

	private const string CompilerServicesNameSpace = "System.Runtime.CompilerServices";

	private readonly Dictionary<Module, NotAnnotatedStatus> _publicOnlyModules;

	private readonly Dictionary<MemberInfo, NullabilityState> _context;

	internal static bool IsSupported { get; }

	private NullabilityState? GetNullableContext(MemberInfo? memberInfo)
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
		return default;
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

	private void CheckGenericParameters(NullabilityInfo nullability, MemberInfo metaMember, Type metaType, Type? reflectedType)
	{
	}

	private bool TryUpdateGenericParameterNullability(NullabilityInfo nullability, Type genericParameter, Type? reflectedType)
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

	private static NullabilityState TranslateByte(object? value)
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
