using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models;

public sealed class PropertiesObject : IDisposable
{
	private static readonly Dictionary<Type, ValidationAttributeCollection> validationAttributesByType;

	private readonly ScopeAffectionCollection scopeAffections;

	private readonly DependencyEventCollection dependencyEvents;

	private readonly DependencyPropertyCollection dependencyProperties;

	private readonly PropertyInstance instance;

	private IDisposable initializer;

	private bool isDisposed;

	[CompilerGenerated]
	private Action<string> m_PropertyChanged;

	[CompilerGenerated]
	private static Action<ScopeAffectionInfo> m_ScopeUpdated;

	public bool IsEnabled { get; set; }

	public event Action<string> PropertyChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	internal static event Action<ScopeAffectionInfo> ScopeUpdated
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public PropertiesObject(INotifyPropertyChanged obj)
	{
	}

	public PropertiesObject(Type staticType)
	{
	}

	private PropertiesObject(PropertyInstance instance)
	{
	}

	public void Initialize()
	{
	}

	public void Dispose()
	{
	}

	public void SetStringField(ref string field, string value, string propertyName)
	{
	}

	public void SetField<T>(ref T field, T value, string propertyName)
	{
	}

	public void SetField<T>(ref T field, T value, string propertyName, bool force)
	{
	}

	private bool CorrectValue<T>(string propertyName, ref T value)
	{
		return false;
	}

	private void InvokePropertyChangedEvent(string propertyName)
	{
	}

	private void InvokeScopeAffectionAction(ScopeAffectionInfo scopeAffection)
	{
	}

	private void InvokePropertyAction(MemberInfo obj)
	{
	}

	private void InvokeEventAction(MemberInfo obj, object[] arguments)
	{
	}

	private void InvokePropertyValidateMethod<T>(T value, string propertyName)
	{
	}

	private void InvokePropertyChangingMethod<T>(T value, string propertyName)
	{
	}

	private void InvokePropertyChangedMethod<T>(T value, string propertyName)
	{
	}

	private static void CollectValidationAttributesAll(Type type)
	{
	}
}
