using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
	public sealed class DependencyEventAttribute : DependencyAttributeBase
	{
		[CompilerGenerated]
		private readonly string _003CSourceName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CEventName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Type _003CStaticType_003Ek__BackingField;

		public string SourceName
		{
			[CompilerGenerated]
			get
			{
				return _003CSourceName_003Ek__BackingField;
			}
		}

		public string EventName
		{
			[CompilerGenerated]
			get
			{
				return _003CEventName_003Ek__BackingField;
			}
		}

		public override object TypeId
		{
			get
			{
				return null;
			}
		}

		internal Type StaticType
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticType_003Ek__BackingField;
			}
		}

		public DependencyEventAttribute(string eventName)
		{
		}

		public DependencyEventAttribute(string sourceName, string eventName)
		{
		}

		public DependencyEventAttribute(Type staticType, string eventName)
		{
		}
	}
}
