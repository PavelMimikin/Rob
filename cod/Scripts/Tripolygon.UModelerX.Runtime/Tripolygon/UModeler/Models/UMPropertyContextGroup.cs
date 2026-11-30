using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	public class UMPropertyContextGroup : INotifyPropertyChanged, IDisposable, ICustomTypeDescriptor
	{
		private readonly UMPropertyContext[] contexts;

		private readonly IEnumerable<IGrouping<string, UMPropertyDescriptor>> grouping;

		private readonly Dictionary<UMPropertyDescriptor, UMPropertyContext> contextByDescriptor;

		private PropertyDescriptorCollection propertyDescriptorCollection;

		public UMPropertyContext[] Contexts
		{
			get
			{
				return null;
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

		static UMPropertyContextGroup()
		{
		}

		public UMPropertyContextGroup(params UMPropertyContext[] contexts)
		{
		}

		public void Dispose()
		{
		}

		private void Context_PropertyChanged(object sender, PropertyChangedEventArgs e)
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
