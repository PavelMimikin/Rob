using System;
using System.ComponentModel;
using System.Reflection;

namespace Tripolygon.UModeler.Models
{
	internal class PropertyInstance : SourceInstance
	{
		public PropertyInstance(INotifyPropertyChanged instance)
			: base((object)null)
		{
		}

		public PropertyInstance(Type staticType)
			: base((object)null)
		{
		}

		public ValueTuple<PropertyInstance, MemberInfo> GetPropertyInstance(string sourceName)
		{
			return default(ValueTuple<PropertyInstance, MemberInfo>);
		}

		public void AddPropertyChangedEventHandler(PropertyChangedEventHandler handler)
		{
		}

		public void RemovePropertyChangedEventHandler(PropertyChangedEventHandler handler)
		{
		}
	}
}
