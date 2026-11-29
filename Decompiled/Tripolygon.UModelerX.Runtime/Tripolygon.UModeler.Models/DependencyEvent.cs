using System;
using System.ComponentModel;
using System.Reflection;

namespace Tripolygon.UModeler.Models;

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

	public string SourceName { get; }

	public string EventName { get; }

	public MemberInfo SourceMemberInfo => null;

	public SourceInstance SourceInstance => null;

	internal string Key => null;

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
