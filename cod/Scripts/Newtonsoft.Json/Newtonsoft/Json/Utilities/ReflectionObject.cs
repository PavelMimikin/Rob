using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class ReflectionObject
	{
		[Nullable(new byte[] { 2, 1 })]
		[CompilerGenerated]
		private readonly ObjectConstructor<object> _003CCreator_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDictionary<string, ReflectionMember> _003CMembers_003Ek__BackingField;

		[Nullable(new byte[] { 2, 1 })]
		public ObjectConstructor<object> Creator
		{
			[CompilerGenerated]
			get
			{
				return _003CCreator_003Ek__BackingField;
			}
		}

		public IDictionary<string, ReflectionMember> Members
		{
			[CompilerGenerated]
			get
			{
				return _003CMembers_003Ek__BackingField;
			}
		}

		private ReflectionObject([Nullable(new byte[] { 2, 1 })] ObjectConstructor<object> creator)
		{
		}

		public object GetValue(object target, string member)
		{
			return null;
		}

		public void SetValue(object target, string member, [Nullable(2)] object value)
		{
		}

		public Type GetType(string member)
		{
			return null;
		}

		public static ReflectionObject Create(Type t, params string[] memberNames)
		{
			return null;
		}

		public static ReflectionObject Create(Type t, [Nullable(2)] MethodBase creator, params string[] memberNames)
		{
			return null;
		}
	}
}
