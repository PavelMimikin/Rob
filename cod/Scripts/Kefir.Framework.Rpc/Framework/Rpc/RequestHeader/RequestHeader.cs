using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Rpc.Serializer;

namespace Framework.Rpc.RequestHeader
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class RequestHeader<TDestination, TInput, TOutput> : IEquatable<RequestHeader<TDestination, TInput, TOutput>>
	{
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public byte Index { get; set; }

		public ISerializer<TInput> Input { get; set; }

		public ISerializer<TOutput> Output { get; set; }

		public RequestHeader(byte Index, ISerializer<TInput> Input, ISerializer<TOutput> Output)
		{
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public static bool operator !=([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0, 0, 0 })] RequestHeader<TDestination, TInput, TOutput> left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0, 0, 0 })] RequestHeader<TDestination, TInput, TOutput> right)
		{
			return false;
		}

		[CompilerGenerated]
		public static bool operator ==([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0, 0, 0 })] RequestHeader<TDestination, TInput, TOutput> left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0, 0, 0 })] RequestHeader<TDestination, TInput, TOutput> right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0, 0, 0 })] RequestHeader<TDestination, TInput, TOutput> other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RequestHeader([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 0, 0 })] RequestHeader<TDestination, TInput, TOutput> original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out byte Index, out ISerializer<TInput> Input, out ISerializer<TOutput> Output)
		{
			Index = default(byte);
			Input = null;
			Output = null;
		}
	}
}
