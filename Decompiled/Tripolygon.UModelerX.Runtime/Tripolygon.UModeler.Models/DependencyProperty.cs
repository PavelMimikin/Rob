using System;
using System.ComponentModel;
using System.Reflection;

namespace Tripolygon.UModeler.Models;

internal class DependencyProperty : IDisposable
{
	private readonly DependencyTargetCollection dependencyTargets;

	private readonly PropertyInstance propertyInstance;

	private readonly Action<MemberInfo> action;

	private PropertyInfo propertyInfo;

	private PropertyInstance sourceInstance;

	private MemberInfo sourceMemberInfo;

	private bool isDisposed;

	private bool isInvoking;

	public string SourceName { get; }

	public string PropertyName { get; }

	public MemberInfo SourceMemberInfo => null;

	public SourceInstance SourceInstance => null;

	internal string Key => null;

	public DependencyProperty(PropertyInstance propertyInstance, string sourceName, string propertyName, Action<MemberInfo> action)
	{
	}

	public DependencyProperty(PropertyInstance sourceInstance, string propertyName, Action<MemberInfo> action)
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

	private void Source_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
	}

	private void Instance_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
	}

	private void InvokeActionOnlyPropertyInfo()
	{
	}

	private void RefreshSource()
	{
	}
}
