using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	internal class SourceInstance
	{
		[CompilerGenerated]
		private readonly object _003CInstance_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Type _003CType_003Ek__BackingField;

		public object Instance
		{
			[CompilerGenerated]
			get
			{
				return _003CInstance_003Ek__BackingField;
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

		protected BindingFlags BindingFlags
		{
			get
			{
				return BindingFlags.Default;
			}
		}

		public SourceInstance(object instance)
		{
		}

		public SourceInstance(Type staticType)
		{
		}

		public void Invoke(MethodInfo methodInfo, object[] parameters)
		{
		}

		public object GetValue(FieldInfo fieldInfo)
		{
			return null;
		}

		public object GetFieldValue(string fieldName)
		{
			return null;
		}

		public object GetPropertyValue(string propertyName)
		{
			return null;
		}

		public FieldInfo GetFieldInfo(string fieldName)
		{
			return null;
		}

		public EventInfo GetEventInfo(string eventName)
		{
			return null;
		}

		public PropertyInfo GetPropertyInfo(string propertyName)
		{
			return null;
		}

		public ValueTuple<SourceInstance, MemberInfo> GetSourceInstance(string sourceName)
		{
			return default(ValueTuple<SourceInstance, MemberInfo>);
		}
	}
}
