using System;

namespace Tripolygon.UModelerX.Runtime.MessagePack
{
	[AttributeUsage(AttributeTargets.Constructor, AllowMultiple = false, Inherited = true)]
	public class SerializationConstructorAttribute : Attribute
	{
	}
}
