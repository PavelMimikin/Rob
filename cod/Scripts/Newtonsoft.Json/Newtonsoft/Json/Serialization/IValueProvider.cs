using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Serialization
{
	[NullableContext(1)]
	public interface IValueProvider
	{
		void SetValue(object target, [Nullable(2)] object value);

		object GetValue(object target);
	}
}
