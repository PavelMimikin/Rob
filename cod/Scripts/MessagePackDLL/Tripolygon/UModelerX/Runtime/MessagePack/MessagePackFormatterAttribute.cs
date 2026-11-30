using System;

namespace Tripolygon.UModelerX.Runtime.MessagePack
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface, AllowMultiple = false, Inherited = true)]
	public class MessagePackFormatterAttribute : Attribute
	{
		public Type FormatterType { get; private set; }

		public object[] Arguments { get; private set; }

		public MessagePackFormatterAttribute(Type formatterType)
		{
		}

		public MessagePackFormatterAttribute(Type formatterType, params object[] arguments)
		{
		}
	}
}
