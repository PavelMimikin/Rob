using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Tripolygon.UModeler.Models
{
	public sealed class UMPropertyContext : INotifyPropertyChanged, IDisposable, ICustomTypeDescriptor
	{
		private class EmptyPropertySerializer : IPropertySerializer
		{
			[CompilerGenerated]
			private static readonly EmptyPropertySerializer _003CDefault_003Ek__BackingField;

			public bool CanWrite
			{
				get
				{
					return false;
				}
			}

			public static EmptyPropertySerializer Default
			{
				[CompilerGenerated]
				get
				{
					return _003CDefault_003Ek__BackingField;
				}
			}

			public object GetValue(string key, Type propertyType)
			{
				return null;
			}

			public void SetValue(string key, Type propertyType, object value)
			{
			}

			public void DeleteValue(string key)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CGetDescriptorsByStaticProperty_003Ed__46 : IEnumerable<UMPropertyDescriptor>, IEnumerable, IEnumerator<UMPropertyDescriptor>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private UMPropertyDescriptor _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private Type type;

			public Type _003C_003E3__type;

			private UMStaticPropertyAttribute[] _003C_003E7__wrap1;

			private int _003C_003E7__wrap2;

			private UMPropertyDescriptor[] _003C_003E7__wrap3;

			private int _003C_003E7__wrap4;

			private IEnumerator<UMPropertyDescriptor> _003C_003E7__wrap5;

			UMPropertyDescriptor IEnumerator<UMPropertyDescriptor>.Current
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
			public _003CGetDescriptorsByStaticProperty_003Ed__46(int _003C_003E1__state)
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

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<UMPropertyDescriptor> IEnumerable<UMPropertyDescriptor>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInitProperty_003Ed__39 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public UMPropertyDescriptor descriptor;

			public UMPropertyContext _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static readonly Dictionary<Type, UMPropertyDescriptor[]> descriptorsByType;

		private readonly Dictionary<string, UMPropertyDescriptor> descriptorByName;

		private readonly Type[] externalTypes;

		[CompilerGenerated]
		private readonly object _003CInstance_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Type _003CInstanceType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UMPropertyDescriptorCollection _003CDescriptors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPropertySerializer _003CPropertySerializer_003Ek__BackingField;

		private PropertyDescriptorCollection propertyDescriptorCollection;

		public object Instance
		{
			[CompilerGenerated]
			get
			{
				return _003CInstance_003Ek__BackingField;
			}
		}

		public Type InstanceType
		{
			[CompilerGenerated]
			get
			{
				return _003CInstanceType_003Ek__BackingField;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public UMPropertyDescriptorCollection Descriptors
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptors_003Ek__BackingField;
			}
		}

		public IPropertySerializer PropertySerializer
		{
			[CompilerGenerated]
			get
			{
				return _003CPropertySerializer_003Ek__BackingField;
			}
		}

		public bool SupportsNotifyPropertyChanged
		{
			get
			{
				return false;
			}
		}

		public event PropertyChangedEventHandler PropertyChanged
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

		public UMPropertyContext(object instance)
		{
		}

		public UMPropertyContext(object instance, IPropertySerializer propertySerializer)
		{
		}

		private UMPropertyContext(object instance, UMPropertyDescriptor[] descriptors, IPropertySerializer propertySerializer)
		{
		}

		public void Reset()
		{
		}

		public void Reset(IReadOnlyDictionary<string, object> valueByName)
		{
		}

		public void ResetProperty(UMPropertyDescriptor descriptor)
		{
		}

		public void Commit()
		{
		}

		public void Commit(string propertyName)
		{
		}

		public void Update()
		{
		}

		public void Update(string propertyName)
		{
		}

		public void Dispose()
		{
		}

		public object GetPropertyOwner(UMPropertyDescriptor propertyDescriptor)
		{
			return null;
		}

		private void OnPropertyChanged(PropertyChangedEventArgs e)
		{
		}

		private void AttachEvent()
		{
		}

		private void DetachEvent()
		{
		}

		private void InitProperties()
		{
		}

		[AsyncStateMachine(typeof(_003CInitProperty_003Ed__39))]
		private void InitProperty(UMPropertyDescriptor descriptor)
		{
		}

		private void InitPropertyByDefault(UMPropertyDescriptor descriptor)
		{
		}

		private void UpdateProperty(UMPropertyDescriptor descriptor)
		{
		}

		private void CommitProperty(UMPropertyDescriptor descriptor)
		{
		}

		private void CommitProperty(UMPropertyDescriptor descriptor, object value)
		{
		}

		private static IEnumerable<UMPropertyDescriptor> GetDescriptors(object obj)
		{
			return null;
		}

		private static IEnumerable<UMPropertyDescriptor> GetPureDescriptors(object obj)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CGetDescriptorsByStaticProperty_003Ed__46))]
		private static IEnumerable<UMPropertyDescriptor> GetDescriptorsByStaticProperty(Type type)
		{
			return null;
		}

		private void Instance_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
		}

		private void External_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
		}

		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return null;
		}

		string ICustomTypeDescriptor.GetClassName()
		{
			return null;
		}

		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return null;
		}

		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return null;
		}

		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return null;
		}

		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return null;
		}

		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			return null;
		}

		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return null;
		}
	}
}
