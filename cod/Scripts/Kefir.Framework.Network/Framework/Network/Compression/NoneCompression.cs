using System.Runtime.CompilerServices;
using Framework.ENetCS.Managed;

namespace Framework.Network.Compression
{
	internal class NoneCompression : Compression
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		public override void ApplyTo(Host host)
		{
		}
	}
}
