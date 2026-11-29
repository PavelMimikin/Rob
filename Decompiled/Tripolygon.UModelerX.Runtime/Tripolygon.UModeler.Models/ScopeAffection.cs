using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;

namespace Tripolygon.UModeler.Models;

internal class ScopeAffection : IDisposable
{
	private readonly List<ScopeAffectionInfo> propertyScopeInfoList;

	private readonly PropertyInstance instance;

	private readonly Action<ScopeAffectionInfo> action;

	private bool isDisposed;

	public string PropertyName { get; }

	public ScopeAffection(PropertyInstance instance, PropertyInfo propertyInfo, Action<ScopeAffectionInfo> action)
	{
	}

	public void Dispose()
	{
	}

	public void Add(ScopeAffectionInfo propertyScopeInfo)
	{
	}

	private void Target_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
	}
}
