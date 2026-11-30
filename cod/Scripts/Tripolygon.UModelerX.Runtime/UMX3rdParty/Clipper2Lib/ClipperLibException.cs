using System;
using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	public class ClipperLibException : Exception
	{
		[NullableContext(1)]
		public ClipperLibException(string description)
		{
		}
	}
}
