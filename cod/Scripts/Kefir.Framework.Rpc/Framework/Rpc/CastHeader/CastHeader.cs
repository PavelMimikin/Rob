using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Rpc.Serializer;

namespace Framework.Rpc.CastHeader
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class CastHeader<TDestination, TInput> : IEquatable<CastHeader<TDestination, TInput>>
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

		public ISerializer<TInput> Serializer { get; set; }

		public CastHeader(byte Index, ISerializer<TInput> Serializer)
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
		public static bool operator !=([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0, 0 })] CastHeader<TDestination, TInput> left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0, 0 })] CastHeader<TDestination, TInput> right)
		{
			return false;
		}

		[CompilerGenerated]
		public static bool operator ==([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0, 0 })] CastHeader<TDestination, TInput> left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0, 0 })] CastHeader<TDestination, TInput> right)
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
		public virtual bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0, 0 })] CastHeader<TDestination, TInput> other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CastHeader([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 0 })] CastHeader<TDestination, TInput> original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out byte Index, out ISerializer<TInput> Serializer)
		{
			Index = default(byte);
			Serializer = null;
		}
	}
}
