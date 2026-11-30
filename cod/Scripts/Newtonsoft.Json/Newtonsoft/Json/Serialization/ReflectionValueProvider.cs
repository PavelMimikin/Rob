using System.Reflection;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Serialization
{
	[NullableContext(1)]
	[Nullable(0)]
	public class ReflectionValueProvider : IValueProvider
	{
		private readonly MemberInfo _memberInfo;

		public ReflectionValueProvider(MemberInfo memberInfo)
		{
		}

		public void SetValue(object target, [Nullable(2)] object value)
		{
		}

		public object GetValue(object target)
		{
			return null;
		}
	}
}
