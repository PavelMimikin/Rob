using System;

namespace Tripolygon.UModelerX.Runtime.MessagePack
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
	public class KeyAttribute : Attribute
	{
		public int? IntKey { get; private set; }

		public string StringKey { get; private set; }

		public KeyAttribute(int x)
		{
		}

		public KeyAttribute(string x)
		{
		}
	}
}
