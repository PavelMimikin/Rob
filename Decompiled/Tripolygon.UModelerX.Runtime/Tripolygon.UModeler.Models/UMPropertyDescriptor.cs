using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models;

public class UMPropertyDescriptor : PropertyDescriptor
{
	private class UMPropertyDescriptorInternal : UMPropertyDescriptor
	{
		public UMPropertyDescriptorInternal(PropertyInfo propertyInfo)
			: base(null)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetCustomAttributes_003Ed__75 : IEnumerable<Attribute>, IEnumerable, IEnumerator<Attribute>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Attribute _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private MemberInfo propertyInfo;

		public MemberInfo _003C_003E3__propertyInfo;

		private Attribute[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		Attribute IEnumerator<Attribute>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetCustomAttributes_003Ed__75(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<Attribute> IEnumerable<Attribute>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private static readonly Dictionary<Type, Type> descriptoprTypeByType;

	private static bool isInitialized;

	private readonly IUMPropertyAttribute attribute;

	private readonly PropertyInfo propertyInfo;

	public override string DisplayName { get; }

	public string ContextName { get; }

	public string Key { get; }

	public string OtherKey { get; }

	public string Comment { get; }

	public string ShortcutID { get; }

	public string PropertyName => null;

	public override Type PropertyType => null;

	public virtual Type SerializationType => null;

	public override TypeConverter Converter => null;

	public string[] Dependencies { get; }

	public int Order { get; }

	public override string Category { get; }

	public virtual object DefaultValue { get; }

	public override Type ComponentType { get; }

	public override bool IsReadOnly => false;

	public override bool SupportsChangeEvents => false;

	public virtual bool IsLazy { get; }

	public bool IsStatic => false;

	static UMPropertyDescriptor()
	{
	}

	protected UMPropertyDescriptor(PropertyInfo propertyInfo)
		: base((string)null, (Attribute[])null)
	{
	}

	public static TypeConverter GetConverter(Type type)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static UMPropertyDescriptor CreateDescriptor(PropertyInfo propertyInfo)
	{
		return null;
	}

	public override object GetValue(object component)
	{
		return null;
	}

	public override void SetValue(object component, object value)
	{
	}

	public override bool CanResetValue(object component)
	{
		return false;
	}

	public override void ResetValue(object component)
	{
	}

	public override bool ShouldSerializeValue(object component)
	{
		return false;
	}

	public override PropertyDescriptorCollection GetChildProperties(object instance, Attribute[] filter)
	{
		return null;
	}

	public virtual object ConvertToSerialization(object value)
	{
		return null;
	}

	public virtual object ConvertFromSerialization(object value)
	{
		return null;
	}

	internal static void Initialize()
	{
	}

	internal void InvokeValueChanged(object component)
	{
	}

	internal void Validate()
	{
	}

	protected virtual void OnValidate()
	{
	}

	private static void InitializePropertyDescriptors()
	{
	}

	private static void InitializeTypeConverters()
	{
	}

	private static Type GetDescriptorType(Type propertyType)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetCustomAttributes_003Ed__75))]
	private static IEnumerable<Attribute> GetCustomAttributes(MemberInfo propertyInfo)
	{
		return null;
	}

	private object GetDefaultValue()
	{
		return null;
	}
}
