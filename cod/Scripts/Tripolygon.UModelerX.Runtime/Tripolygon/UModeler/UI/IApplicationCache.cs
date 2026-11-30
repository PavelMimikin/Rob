using System;

namespace Tripolygon.UModeler.UI
{
	public interface IApplicationCache
	{
		bool Contains(string key);

		void SetValue(string key, object value, DateTime expiredTime);

		object GetValue(string key);

		object GetValue(string key, object defaultValue);

		bool Remove(string key);
	}
}
