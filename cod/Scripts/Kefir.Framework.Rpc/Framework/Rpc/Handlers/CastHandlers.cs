using System;
using System.Runtime.CompilerServices;
using Framework.Core.Unit;
using Framework.Rpc.CastHeader;
using Framework.Rpc.Headers;

namespace Framework.Rpc.Handlers
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
	public class CastHandlers<TDestination, TArguments> : Handlers<TArguments, Unit>
	{
		public CastHandlers(IHeaders<TDestination> headers)
			: base((byte)0)
		{
		}

		public void Add<TInput>(CastHeader<TDestination, TInput> header, Action<TArguments, TInput> handler)
		{
		}
	}
}
