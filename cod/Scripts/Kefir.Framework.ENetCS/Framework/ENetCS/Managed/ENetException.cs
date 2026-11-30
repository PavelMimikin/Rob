using System;
using System.Runtime.CompilerServices;

namespace Framework.ENetCS.Managed
{
	public class ENetException : Exception
	{
		[NullableContext(1)]
		public ENetException(string message)
		{
		}
	}
}
