using System;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;

namespace Unity.Collections;

[NativeContainer]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
public struct NativeReference<T> : INativeDisposable, IDisposable, IEquatable<NativeReference<T>> where T : struct
{
	[NativeContainer]
	[NativeContainerIsReadOnly]
	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
	public struct ReadOnly
	{
		[NativeDisableUnsafePtrRestriction]
		private unsafe readonly void* m_Data = null;

		public T Value => default;

		internal unsafe ReadOnly(void* data)
		{
		}
	}

	[NativeDisableUnsafePtrRestriction]
	internal unsafe void* m_Data = null;

	internal AllocatorManager.AllocatorHandle m_AllocatorLabel = default;

	public T Value
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public readonly bool IsCreated => false;

	public unsafe NativeReference(AllocatorManager.AllocatorHandle allocator, NativeArrayOptions options = (NativeArrayOptions)1)
	{
	}

	public unsafe NativeReference(T value, AllocatorManager.AllocatorHandle allocator)
	{
	}

	private static void Allocate(AllocatorManager.AllocatorHandle allocator, out NativeReference<T> reference)
	{
		reference = default;
	}

	public void Dispose()
	{
	}

	public JobHandle Dispose(JobHandle inputDeps)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public void CopyFrom(NativeReference<T> reference)
	{
	}

	public void CopyTo(NativeReference<T> reference)
	{
	}

	[ExcludeFromBurstCompatTesting("Equals boxes because Value does not implement IEquatable<T>")]
	public bool Equals(NativeReference<T> other)
	{
		return false;
	}

	[ExcludeFromBurstCompatTesting("Takes managed object")]
	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(NativeReference<T> left, NativeReference<T> right)
	{
		return false;
	}

	public static bool operator !=(NativeReference<T> left, NativeReference<T> right)
	{
		return false;
	}

	public static void Copy(NativeReference<T> dst, NativeReference<T> src)
	{
	}

	public ReadOnly AsReadOnly()
	{
		return default;
	}

	public static implicit operator ReadOnly(NativeReference<T> nativeReference)
	{
		return default;
	}
}
