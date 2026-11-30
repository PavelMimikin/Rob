using System;

namespace Tripolygon.UModelerX.Runtime
{
	public class WalkerException : Exception
	{
		public EdMesh excepteionMesh;

		public static Action<WalkerException> WalkerExceptionAction;

		public WalkerException(EdMesh excepteionMesh, string message)
		{
		}
	}
}
