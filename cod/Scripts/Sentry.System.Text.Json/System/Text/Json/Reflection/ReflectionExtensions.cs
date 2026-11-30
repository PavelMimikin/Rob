using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Reflection
{
	internal static class ReflectionExtensions
	{
		private const string ImmutableArrayGenericTypeName = "System.Collections.Immutable.ImmutableArray`1";

		private const string ImmutableListGenericTypeName = "System.Collections.Immutable.ImmutableList`1";

		private const string ImmutableListGenericInterfaceTypeName = "System.Collections.Immutable.IImmutableList`1";

		private const string ImmutableStackGenericTypeName = "System.Collections.Immutable.ImmutableStack`1";

		private const string ImmutableStackGenericInterfaceTypeName = "System.Collections.Immutable.IImmutableStack`1";

		private const string ImmutableQueueGenericTypeName = "System.Collections.Immutable.ImmutableQueue`1";

		private const string ImmutableQueueGenericInterfaceTypeName = "System.Collections.Immutable.IImmutableQueue`1";

		private const string ImmutableSortedSetGenericTypeName = "System.Collections.Immutable.ImmutableSortedSet`1";

		private const string ImmutableHashSetGenericTypeName = "System.Collections.Immutable.ImmutableHashSet`1";

		private const string ImmutableSetGenericInterfaceTypeName = "System.Collections.Immutable.IImmutableSet`1";

		private const string ImmutableDictionaryGenericTypeName = "System.Collections.Immutable.ImmutableDictionary`2";

		private const string ImmutableDictionaryGenericInterfaceTypeName = "System.Collections.Immutable.IImmutableDictionary`2";

		private const string ImmutableSortedDictionaryGenericTypeName = "System.Collections.Immutable.ImmutableSortedDictionary`2";

		private const string ImmutableArrayTypeName = "System.Collections.Immutable.ImmutableArray";

		private const string ImmutableListTypeName = "System.Collections.Immutable.ImmutableList";

		private const string ImmutableStackTypeName = "System.Collections.Immutable.ImmutableStack";

		private const string ImmutableQueueTypeName = "System.Collections.Immutable.ImmutableQueue";

		private const string ImmutableSortedSetTypeName = "System.Collections.Immutable.ImmutableSortedSet";

		private const string ImmutableHashSetTypeName = "System.Collections.Immutable.ImmutableHashSet";

		private const string ImmutableDictionaryTypeName = "System.Collections.Immutable.ImmutableDictionary";

		private const string ImmutableSortedDictionaryTypeName = "System.Collections.Immutable.ImmutableSortedDictionary";

		public const string CreateRangeMethodName = "CreateRange";

		private static readonly Type s_nullableType;

		public static Type GetCompatibleGenericBaseClass(this Type type, Type baseType)
		{
			return null;
		}

		[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2070:UnrecognizedReflectionPattern", Justification = "The 'interfaceType' must exist and so trimmer kept it. In which case It also kept it on any type which implements it. The below call to GetInterfaces may return fewer results when trimmed but it will return the 'interfaceType' if the type implemented it, even after trimming.")]
		public static Type GetCompatibleGenericInterface(this Type type, Type interfaceType)
		{
			return null;
		}

		public static bool IsImmutableDictionaryType(this Type type)
		{
			return false;
		}

		public static bool IsImmutableEnumerableType(this Type type)
		{
			return false;
		}

		public static string GetImmutableDictionaryConstructingTypeName(this Type type)
		{
			return null;
		}

		public static string GetImmutableEnumerableConstructingTypeName(this Type type)
		{
			return null;
		}

		private static string GetBaseNameFromGenericType(Type genericType)
		{
			return null;
		}

		public static bool IsVirtual(this PropertyInfo propertyInfo)
		{
			return false;
		}

		public static bool IsKeyValuePair(this Type type)
		{
			return false;
		}

		public static bool TryGetDeserializationConstructor([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.NonPublicConstructors)] this Type type, bool useDefaultCtorInAnnotatedStructs, out ConstructorInfo deserializationCtor)
		{
			deserializationCtor = null;
			return false;
		}

		public static object GetDefaultValue(this ParameterInfo parameterInfo)
		{
			return null;
		}

		[RequiresUnreferencedCode("Should only be used by the reflection-based serializer.")]
		public static Type[] GetSortedTypeHierarchy(this Type type)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsNullableOfT(this Type type)
		{
			return false;
		}

		public static bool IsAssignableFromInternal(this Type type, Type from)
		{
			return false;
		}

		public static bool IsInSubtypeRelationshipWith(this Type type, Type other)
		{
			return false;
		}

		private static bool HasJsonConstructorAttribute(ConstructorInfo constructorInfo)
		{
			return false;
		}

		public static bool HasRequiredMemberAttribute(this MemberInfo memberInfo)
		{
			return false;
		}

		public static bool HasSetsRequiredMembersAttribute(this MemberInfo memberInfo)
		{
			return false;
		}

		private static bool HasCustomAttributeWithName(this MemberInfo memberInfo, string fullName, bool inherit)
		{
			return false;
		}

		public static TAttribute GetUniqueCustomAttribute<TAttribute>(this MemberInfo memberInfo, bool inherit) where TAttribute : Attribute
		{
			return null;
		}

		public static object CreateInstanceNoWrapExceptions([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.NonPublicConstructors)] this Type type, Type[] parameterTypes, object[] parameters)
		{
			return null;
		}
	}
}
