using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine.Localization.SmartFormat.Core.Extensions;

namespace UnityEngine.Localization.SmartFormat.Extensions
{
	[Serializable]
	public class ReflectionSource : ISource
	{
		private static readonly object[] k_Empty;

		[TupleElementNames(new string[] { null, null, "field", "method" })]
		private Dictionary<ValueTuple<Type, string>, ValueTuple<FieldInfo, MethodInfo>> m_TypeCache;

		[TupleElementNames(new string[] { null, null, "field", "method" })]
		private Dictionary<ValueTuple<Type, string>, ValueTuple<FieldInfo, MethodInfo>> TypeCache
		{
			get
			{
				return null;
			}
		}

		public ReflectionSource(SmartFormatter formatter)
		{
		}

		public bool TryEvaluateSelector(ISelectorInfo selectorInfo)
		{
			return false;
		}
	}
}
