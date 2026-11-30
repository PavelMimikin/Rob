using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Unity.Collections
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[GenerateTestsForBurstCompatibility]
	internal struct Memory
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		[GenerateTestsForBurstCompatibility]
		internal struct Unmanaged
		{
			[StructLayout(LayoutKind.Sequential, Size = 1)]
			[GenerateTestsForBurstCompatibility]
			internal struct Array
			{
				private static bool IsCustom(AllocatorManager.AllocatorHandle allocator)
				{
					return false;
				}

				private unsafe static void* CustomResize(void* oldPointer, long oldCount, long newCount, AllocatorManager.AllocatorHandle allocator, long size, int align)
				{
					return null;
				}

				internal unsafe static void* Resize(void* oldPointer, long oldCount, long newCount, AllocatorManager.AllocatorHandle allocator, long size, int align)
				{
					return null;
				}

				[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
				internal unsafe static T* Resize<[IsUnmanaged] T>(T* oldPointer, long oldCount, long newCount, AllocatorManager.AllocatorHandle allocator) where T : struct
				{
					return null;
				}

				[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
				internal unsafe static T* Allocate<[IsUnmanaged] T>(long count, AllocatorManager.AllocatorHandle allocator) where T : struct
				{
					return null;
				}

				[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
				internal unsafe static void Free<[IsUnmanaged] T>(T* pointer, long count, AllocatorManager.AllocatorHandle allocator) where T : struct
				{
				}
			}

			internal unsafe static void* Allocate(long size, int align, AllocatorManager.AllocatorHandle allocator)
			{
				return null;
			}

			internal unsafe static void Free(void* pointer, AllocatorManager.AllocatorHandle allocator)
			{
			}

			[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
			internal unsafe static T* Allocate<[IsUnmanaged] T>(AllocatorManager.AllocatorHandle allocator) where T : struct
			{
				return null;
			}

			[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
			internal unsafe static void Free<[IsUnmanaged] T>(T* pointer, AllocatorManager.AllocatorHandle allocator) where T : struct
			{
			}
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		[GenerateTestsForBurstCompatibility]
		internal struct Array
		{
			[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
			internal unsafe static void Set<[IsUnmanaged] T>(T* pointer, long count, T t = default(T)) where T : struct
			{
			}

			[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
			internal unsafe static void Clear<[IsUnmanaged] T>(T* pointer, long count) where T : struct
			{
			}

			[GenerateTestsForBurstCompatibility(GenericTypeArguments = new Type[] { typeof(int) })]
			internal unsafe static void Copy<[IsUnmanaged] T>(T* dest, T* src, long count) where T : struct
			{
			}
		}

		internal const long k_MaximumRamSizeInBytes = 1099511627776L;

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		internal static void CheckByteCountIsReasonable(long size)
		{
		}
	}
}
