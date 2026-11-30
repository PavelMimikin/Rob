using System;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Core.Unit;
using Framework.Rpc.CastHeader;

namespace Framework.Rpc.Handler
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class CastHandler<TDestination, TArguments, TInput> : IHandler<TArguments, Unit>
	{
		private readonly CastHeader<TDestination, TInput> _header;

		private readonly Action<TArguments, TInput> _handler;

		public CastHandler(CastHeader<TDestination, TInput> header, Action<TArguments, TInput> handler)
		{
		}

		public Unit Handle(IBinaryReadStream inputStream, TArguments arguments)
		{
			return default(Unit);
		}
	}
}
