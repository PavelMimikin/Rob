using System;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	internal class DependencyEvent : IDisposable
	{
		private readonly DependencyTargetCollection dependencyTargets;

		private readonly PropertyInstance propertyInstance;

		private readonly Action<MemberInfo, object[]> action;

		private EventInfo eventInfo;

		private SourceInstance sourceInstance;

		private MemberInfo sourceMemberInfo;

		private bool isDisposed;

		private bool isInvoking;

		[CompilerGenerated]
		private readonly string _003CSourceName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CEventName_003Ek__BackingField;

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

		public MemberInfo SourceMemberInfo
		{
			get
			{
				return null;
			}
		}

		public SourceInstance SourceInstance
		{
			get
			{
				return null;
			}
		}

		internal string Key
		{
			get
			{
				return null;
			}
		}

		public DependencyEvent(PropertyInstance propertyInstance, string sourceName, string eventName, Action<MemberInfo, object[]> action)
		{
		}

		public DependencyEvent(SourceInstance sourceInstance, string eventName, Action<MemberInfo, object[]> action)
		{
		}

		public void Add(int order, MemberInfo memberInfo)
		{
		}

		public void Dispose()
		{
		}

		public void Refresh()
		{
		}

		private void Source_EventInvoked(object sender, EventArgs e)
		{
		}

		private void Instance_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
		}

		private void InvokeActionOnlyPropertyInfo()
		{
		}

		private void AddHandler(EventHandler handler)
		{
		}

		private void RemoveHandler(EventHandler handler)
		{
		}

		private void SetEventInfo(EventInfo eventInfo)
		{
		}
	}
}
