using System;

namespace Tripolygon.UModeler.Models
{
	public interface IPropertySerializer
	{
		bool CanWrite { get; }

		object GetValue(string key, Type propertyType);

		void SetValue(string key, Type propertyType, object value);

		void DeleteValue(string key);
	}
}
