using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Framework.Core.BinaryStream;
using Framework.Rpc.Handler;

namespace Framework.Rpc.Handlers
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class Handlers<TArguments, TResult> : IHandlers<TArguments, TResult>, IEnumerable
	{
		protected readonly IHandler<TArguments, TResult>[] _handlers;

		protected Handlers(byte count)
		{
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public TResult Handle(IBinaryReadStream inputStream, TArguments arguments)
		{
			return default(TResult);
		}

		private bool TryGetHandler(byte index, [MaybeNullWhen(false)] out IHandler<TArguments, TResult> item)
		{
			item = null;
			return false;
		}
	}
}
