using System;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Streams
{
	internal sealed class IMemoryOwnerStream<TSource> : MemoryStream<TSource> where TSource : struct, ISpanOwner
	{
		[Nullable(1)]
		private readonly IDisposable disposable;

		public IMemoryOwnerStream(TSource source, [Nullable(1)] IDisposable disposable)
			: base(default(TSource), false)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}
	}
}
