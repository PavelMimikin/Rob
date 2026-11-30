using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices
{
	public sealed class Helper
	{
		private struct Allocation
		{
			public int Size
			{
				[IsReadOnly]
				get;
				private set; }

			public object Cache
			{
				[IsReadOnly]
				get;
				private set; }

			public bool? IsArrayItemAllocated
			{
				[IsReadOnly]
				get;
				private set; }

			public Allocation(int size, object cache, bool? isArrayItemAllocated = null)
			{
				Size = 0;
				Cache = null;
				IsArrayItemAllocated = null;
			}
		}

		private struct PinnedBuffer
		{
			public GCHandle Handle
			{
				[IsReadOnly]
				get;
				private set; }

			public int RefCount
			{
				[IsReadOnly]
				get;
				set; }

			public PinnedBuffer(GCHandle handle)
			{
				Handle = default(GCHandle);
				RefCount = 0;
			}
		}

		private class DelegateHolder
		{
			public List<Delegate> Delegates { get; private set; }

			public ulong? NotificationId { get; set; }

			public DelegateHolder(params Delegate[] delegates)
			{
			}
		}

		private static Dictionary<ulong, Allocation> s_Allocations;

		private static Dictionary<ulong, PinnedBuffer> s_PinnedBuffers;

		private static Dictionary<IntPtr, DelegateHolder> s_Callbacks;

		private static Dictionary<string, DelegateHolder> s_StaticCallbacks;

		private static long s_LastClientDataId;

		private static Dictionary<IntPtr, object> s_ClientDatas;

		internal static void AddCallback(out IntPtr clientDataPointer, object clientData, params Delegate[] delegates)
		{
			clientDataPointer = default(IntPtr);
		}

		internal static void AddCallback(IntPtr clientDataPointer, params Delegate[] delegates)
		{
		}

		internal static void RemoveCallback(IntPtr clientDataPointer)
		{
		}

		internal static bool TryGetCallback<TCallbackInfoInternal, TCallback, TCallbackInfo>(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct, ICallbackInfo
		{
			callback = null;
			callbackInfo = default(TCallbackInfo);
			return false;
		}

		internal static bool TryGetAndRemoveCallback<TCallbackInfoInternal, TCallback, TCallbackInfo>(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct, ICallbackInfo
		{
			callback = null;
			callbackInfo = default(TCallbackInfo);
			return false;
		}

		internal static bool TryGetStructCallback<TCallbackInfoInternal, TCallback, TCallbackInfo>(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct
		{
			callback = null;
			callbackInfo = default(TCallbackInfo);
			return false;
		}

		internal static void RemoveCallbackByNotificationId(ulong notificationId)
		{
		}

		internal static void AddStaticCallback(string key, params Delegate[] delegates)
		{
		}

		internal static bool TryGetStaticCallback<TCallback>(string key, out TCallback callback) where TCallback : class
		{
			callback = null;
			return false;
		}

		internal static void AssignNotificationIdToCallback(IntPtr clientDataPointer, ulong notificationId)
		{
		}

		private static IntPtr AddClientData(object clientData)
		{
			return (IntPtr)0;
		}

		private static void RemoveClientData(IntPtr clientDataPointer)
		{
		}

		private static object GetClientData(IntPtr clientDataPointer)
		{
			return null;
		}

		private static void Convert<THandle>(IntPtr from, out THandle to) where THandle : Handle, new()
		{
			to = null;
		}

		private static void Convert(Handle from, out IntPtr to)
		{
			to = default(IntPtr);
		}

		private static void Convert(byte[] from, out Utf8String to)
		{
			to = null;
		}

		private static void Convert(string from, out byte[] to, int fromLength)
		{
			to = null;
		}

		private static void Convert<TArray>(TArray[] from, out int to)
		{
			to = default(int);
		}

		private static void Convert<TArray>(TArray[] from, out uint to)
		{
			to = default(uint);
		}

		private static void Convert<TArray>(ArraySegment<TArray> from, out int to)
		{
			to = default(int);
		}

		private static void Convert<T>(ArraySegment<T> from, out uint to)
		{
			to = default(uint);
		}

		private static void Convert(int from, out bool to)
		{
			to = default(bool);
		}

		private static void Convert(bool from, out int to)
		{
			to = default(int);
		}

		private static void Convert(DateTimeOffset? from, out long to)
		{
			to = default(long);
		}

		private static void Convert(long from, out DateTimeOffset? to)
		{
			to = null;
		}

		internal static void Get<TArray>(TArray[] from, out int to)
		{
			to = default(int);
		}

		internal static void Get<TArray>(TArray[] from, out uint to)
		{
			to = default(uint);
		}

		internal static void Get(ArraySegment<byte> from, out uint to)
		{
			to = default(uint);
		}

		internal static void Get<TInternal, TPublic>(ref TInternal from, out TPublic to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
		{
			to = default(TPublic);
		}

		internal static void Get<TInternal, TPublic>(ref TInternal from, out TPublic? to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
		{
			to = null;
		}

		internal static void Get<T>(T from, out T? to) where T : struct
		{
			to = null;
		}

		internal static void Get(int from, out bool to)
		{
			to = default(bool);
		}

		internal static void Get(int from, out bool? to)
		{
			to = null;
		}

		internal static void Get(bool from, out int to)
		{
			to = default(int);
		}

		internal static void Get(long from, out DateTimeOffset? to)
		{
			to = null;
		}

		internal static void Get(IntPtr from, out ArraySegment<byte> to, uint arrayLength)
		{
			to = default(ArraySegment<byte>);
		}

		internal static void Get(IntPtr from, out Utf8String[] to, int arrayLength, bool isArrayItemAllocated)
		{
			to = null;
		}

		internal static void Get(IntPtr from, out Utf8String[] to, uint arrayLength, bool isArrayItemAllocated)
		{
			to = null;
		}

		internal static void Get<T>(IntPtr from, out T[] to, uint arrayLength, bool isArrayItemAllocated) where T : struct
		{
			to = null;
		}

		internal static void Get<T>(IntPtr from, out T[] to, int arrayLength, bool isArrayItemAllocated) where T : struct
		{
			to = null;
		}

		internal static void Get<THandle>(IntPtr from, out THandle to) where THandle : Handle, new()
		{
			to = null;
		}

		internal static void Get<THandle>(IntPtr from, out THandle[] to, uint arrayLength) where THandle : Handle, new()
		{
			to = null;
		}

		internal static void Get(IntPtr from, out IntPtr[] to, uint arrayLength)
		{
			to = null;
		}

		internal static void Get<TInternal, TPublic>(TInternal[] from, out TPublic[] to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
		{
			to = null;
		}

		internal static void Get<TInternal, TPublic>(IntPtr from, out TPublic[] to, int arrayLength, bool isArrayItemAllocated) where TInternal : struct, IGettable<TPublic> where TPublic : struct
		{
			to = null;
		}

		internal static void Get<TInternal, TPublic>(IntPtr from, out TPublic[] to, uint arrayLength, bool isArrayItemAllocated) where TInternal : struct, IGettable<TPublic> where TPublic : struct
		{
			to = null;
		}

		internal static void Get<T>(IntPtr from, out T? to) where T : struct
		{
			to = null;
		}

		internal static void Get(byte[] from, out Utf8String to)
		{
			to = null;
		}

		internal static void Get(IntPtr from, out object to)
		{
			to = null;
		}

		internal static void Get(IntPtr from, out Utf8String to)
		{
			to = null;
		}

		internal static void Get<TInternal, TPublic>(IntPtr from, out TPublic to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
		{
			to = default(TPublic);
		}

		internal static void Get<TInternal, TPublic>(IntPtr from, out TPublic? to) where TInternal : struct, IGettable<TPublic> where TPublic : struct
		{
			to = null;
		}

		internal static void Get<TInternal, TPublic>(ref TInternal from, out TPublic to, out IntPtr clientDataPointer) where TInternal : struct, ICallbackInfoInternal, IGettable<TPublic> where TPublic : struct
		{
			to = default(TPublic);
			clientDataPointer = default(IntPtr);
		}

		public static int GetAllocationCount()
		{
			return 0;
		}

		internal static void Copy(byte[] from, IntPtr to)
		{
		}

		internal static void Copy(ArraySegment<byte> from, IntPtr to)
		{
		}

		internal static void Dispose(ref IntPtr value)
		{
		}

		internal static void Dispose(ref IDisposable disposable)
		{
		}

		internal static void Dispose<TDisposable>(ref TDisposable disposable) where TDisposable : struct, IDisposable
		{
		}

		private static int GetAnsiStringLength(byte[] bytes)
		{
			return 0;
		}

		private static int GetAnsiStringLength(IntPtr pointer)
		{
			return 0;
		}

		private static void GetAllocation<T>(IntPtr source, out T target)
		{
			target = default(T);
		}

		private static void GetAllocation<T>(IntPtr source, out T? target) where T : struct
		{
			target = null;
		}

		private static void GetAllocation<THandle>(IntPtr source, out THandle[] target, int arrayLength) where THandle : Handle, new()
		{
			target = null;
		}

		private static void GetAllocation<T>(IntPtr from, out T[] to, int arrayLength, bool isArrayItemAllocated)
		{
			to = null;
		}

		private static void GetAllocation(IntPtr source, out Utf8String target)
		{
			target = null;
		}

		internal static IntPtr AddAllocation(int size)
		{
			return (IntPtr)0;
		}

		internal static IntPtr AddAllocation(uint size)
		{
			return (IntPtr)0;
		}

		private static IntPtr AddAllocation<T>(int size, T cache)
		{
			return (IntPtr)0;
		}

		private static IntPtr AddAllocation<T>(int size, T[] cache, bool? isArrayItemAllocated)
		{
			return (IntPtr)0;
		}

		private static IntPtr AddAllocation<T>(T[] array, bool isArrayItemAllocated)
		{
			return (IntPtr)0;
		}

		private static void RemoveAllocation(ref IntPtr pointer)
		{
		}

		private static bool TryGetAllocationCache(IntPtr pointer, out object cache)
		{
			cache = null;
			return false;
		}

		private static IntPtr AddPinnedBuffer(byte[] buffer, int offset)
		{
			return (IntPtr)0;
		}

		private static IntPtr AddPinnedBuffer(Utf8String str)
		{
			return (IntPtr)0;
		}

		internal static IntPtr AddPinnedBuffer(ArraySegment<byte> array)
		{
			return (IntPtr)0;
		}

		internal static IntPtr AddPinnedBuffer(byte[] array)
		{
			return (IntPtr)0;
		}

		private static void RemovePinnedBuffer(ref IntPtr pointer)
		{
		}

		internal static void Set<T>(T from, ref T? to) where T : struct
		{
		}

		internal static void Set<T>(T? from, ref T to) where T : struct
		{
		}

		internal static void Set<T>(T? from, ref T? to) where T : struct
		{
		}

		internal static void Set(bool? from, ref int to)
		{
		}

		internal static void Set<T>(T from, ref IntPtr to) where T : struct
		{
		}

		internal static void Set<T>(T? from, ref IntPtr to) where T : struct
		{
		}

		internal static void Set(object from, ref IntPtr to)
		{
		}

		internal static void Set(Utf8String from, ref IntPtr to)
		{
		}

		internal static void Set(Handle from, ref IntPtr to)
		{
		}

		internal static void Set<T>(T[] from, ref IntPtr to, bool isArrayItemAllocated)
		{
		}

		internal static void Set(ArraySegment<byte> from, ref IntPtr to, out uint arrayLength)
		{
			arrayLength = default(uint);
		}

		internal static void Set<T>(T[] from, ref IntPtr to, out int arrayLength, bool isArrayItemAllocated)
		{
			arrayLength = default(int);
		}

		internal static void Set<T>(T[] from, ref IntPtr to, out uint arrayLength, bool isArrayItemAllocated)
		{
			arrayLength = default(uint);
		}

		internal static void Set(DateTimeOffset? from, ref long to)
		{
		}

		internal static void Set(bool from, ref int to)
		{
		}

		internal static void Set(Utf8String from, ref byte[] to, int stringLength)
		{
		}

		internal static void Set<TPublic, TInternal>(ref TPublic from, ref TInternal to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
		{
		}

		internal static void Set<TPublic, TInternal>(TPublic? from, ref IntPtr to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
		{
		}

		internal static void Set<TPublic, TInternal>(TPublic? from, ref TInternal to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
		{
		}

		internal static void Set(Utf8String[] from, ref IntPtr to, out int arrayLength, bool isArrayItemAllocated)
		{
			arrayLength = default(int);
		}

		internal static void Set(Utf8String[] from, ref IntPtr to, out uint arrayLength, bool isArrayItemAllocated)
		{
			arrayLength = default(uint);
		}

		internal static void Set<TPublic, TInternal>(TPublic from, ref IntPtr to) where TPublic : struct where TInternal : struct, ISettable<TPublic>
		{
		}

		internal static void Set<TPublic, TInternal>(TPublic[] from, ref IntPtr to, out int arrayLength, bool isArrayItemAllocated) where TPublic : struct where TInternal : struct, ISettable<TPublic>
		{
			arrayLength = default(int);
		}

		internal static void Set<TPublic, TInternal>(TPublic[] from, ref IntPtr to, out uint arrayLength, bool isArrayItemAllocated) where TPublic : struct where TInternal : struct, ISettable<TPublic>
		{
			arrayLength = default(uint);
		}
	}
}
