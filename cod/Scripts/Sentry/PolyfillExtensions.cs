using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

[EditorBrowsable(EditorBrowsableState.Never)]
[ExcludeFromCodeCoverage]
[DebuggerNonUserCode]
internal static class PolyfillExtensions
{
	[CompilerGenerated]
	[DebuggerNonUserCode]
	private sealed class _003CExcept_003Ed__38<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private TSource _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEqualityComparer<TSource> comparer;

		public IEqualityComparer<TSource> _003C_003E3__comparer;

		private TSource item;

		public TSource _003C_003E3__item;

		private IEnumerable<TSource> target;

		public IEnumerable<TSource> _003C_003E3__target;

		private HashSet<TSource> _003Cset_003E5__2;

		private IEnumerator<TSource> _003C_003E7__wrap2;

		TSource IEnumerator<TSource>.Current
		{
			[DebuggerHidden]
			get
			{
				return default(TSource);
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CExcept_003Ed__38(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<TSource> IEnumerable<TSource>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	[DebuggerNonUserCode]
	private struct _003CGetByteArrayAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<byte[]> _003C_003Et__builder;

		public HttpClient target;

		public string requestUri;

		public CancellationToken cancellationToken;

		private HttpResponseMessage _003Cresponse_003E5__2;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	[DebuggerNonUserCode]
	private struct _003CGetStreamAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<Stream> _003C_003Et__builder;

		public HttpClient target;

		public string requestUri;

		public CancellationToken cancellationToken;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	[DebuggerNonUserCode]
	private struct _003CGetStringAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public HttpClient target;

		public string requestUri;

		public CancellationToken cancellationToken;

		private HttpResponseMessage _003Cresponse_003E5__2;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	[DebuggerNonUserCode]
	private struct _003CWaitAsync_003Ed__92<TResult> : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<TResult> _003C_003Et__builder;

		public Task<TResult> target;

		public TimeSpan timeout;

		public CancellationToken cancellationToken;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	[DebuggerNonUserCode]
	private struct _003CWaitForExitAsync_003Ed__69 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Process target;

		public CancellationToken cancellationToken;

		private EventHandler _003Chandler_003E5__2;

		private CancellationTokenRegistration _003C_003E7__wrap2;

		private ConfiguredTaskAwaitable<object>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Nullable(1)]
	private static ConcurrentDictionary<ParameterInfo, NullabilityInfo> parameterCache;

	[Nullable(1)]
	private static ConcurrentDictionary<PropertyInfo, NullabilityInfo> propertyCache;

	[Nullable(1)]
	private static ConcurrentDictionary<EventInfo, NullabilityInfo> eventCache;

	[Nullable(1)]
	private static ConcurrentDictionary<FieldInfo, NullabilityInfo> fieldCache;

	private const long TicksPerMicrosecond = 10000000L;

	private const uint MaxSupportedTimeout = 4294967294u;

	[NullableContext(1)]
	public static NullabilityInfo GetNullabilityInfo(this MemberInfo info)
	{
		return null;
	}

	[NullableContext(1)]
	public static NullabilityState GetNullability(this MemberInfo info)
	{
		return NullabilityState.Unknown;
	}

	[NullableContext(1)]
	public static bool IsNullable(this MemberInfo info)
	{
		return false;
	}

	[NullableContext(1)]
	public static NullabilityInfo GetNullabilityInfo(this FieldInfo info)
	{
		return null;
	}

	[NullableContext(1)]
	public static NullabilityState GetNullability(this FieldInfo info)
	{
		return NullabilityState.Unknown;
	}

	[NullableContext(1)]
	public static bool IsNullable(this FieldInfo info)
	{
		return false;
	}

	[NullableContext(1)]
	public static NullabilityInfo GetNullabilityInfo(this EventInfo info)
	{
		return null;
	}

	[NullableContext(1)]
	public static NullabilityState GetNullability(this EventInfo info)
	{
		return NullabilityState.Unknown;
	}

	[NullableContext(1)]
	public static bool IsNullable(this EventInfo info)
	{
		return false;
	}

	[NullableContext(1)]
	public static NullabilityInfo GetNullabilityInfo(this PropertyInfo info)
	{
		return null;
	}

	[NullableContext(1)]
	public static NullabilityState GetNullability(this PropertyInfo info)
	{
		return NullabilityState.Unknown;
	}

	[NullableContext(1)]
	public static bool IsNullable(this PropertyInfo info)
	{
		return false;
	}

	[NullableContext(1)]
	public static NullabilityInfo GetNullabilityInfo(this ParameterInfo info)
	{
		return null;
	}

	[NullableContext(1)]
	public static NullabilityState GetNullability(this ParameterInfo info)
	{
		return NullabilityState.Unknown;
	}

	[NullableContext(1)]
	public static bool IsNullable(this ParameterInfo info)
	{
		return false;
	}

	[NullableContext(1)]
	private static NullabilityState GetReadOrWriteState(NullabilityInfo nullability)
	{
		return NullabilityState.Unknown;
	}

	[NullableContext(1)]
	private static NullabilityState GetKnownState(string name, NullabilityInfo nullability)
	{
		return NullabilityState.Unknown;
	}

	[NullableContext(1)]
	private static bool IsNullable(string name, NullabilityInfo nullability)
	{
		return false;
	}

	[NullableContext(2)]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken.unsaferegister#system-threading-cancellationtoken-unsaferegister(system-action((system-object))-system-object)")]
	public static CancellationTokenRegistration UnsafeRegister(this CancellationToken target, [Nullable(new byte[] { 1, 2 })] Action<object> callback, object state)
	{
		return default(CancellationTokenRegistration);
	}

	[NullableContext(2)]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken.register#system-threading-cancellationtoken-register(system-action((system-object-system-threading-cancellationtoken))-system-object)")]
	public static CancellationTokenRegistration Register(this CancellationToken target, [Nullable(new byte[] { 1, 2 })] Action<object, CancellationToken> callback, object state)
	{
		return default(CancellationTokenRegistration);
	}

	[NullableContext(2)]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken.unsaferegister#system-threading-cancellationtoken-unsaferegister(system-action((system-object-system-threading-cancellationtoken))-system-object)")]
	public static CancellationTokenRegistration UnsafeRegister(this CancellationToken target, [Nullable(new byte[] { 1, 2 })] Action<object, CancellationToken> callback, object state)
	{
		return default(CancellationTokenRegistration);
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtokensource.cancelasync")]
	public static Task CancelAsync(this CancellationTokenSource target)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2.remove")]
	public static bool Remove<TKey, TValue>(this Dictionary<TKey, TValue> target, TKey key, [MaybeNullWhen(false)] out TValue value)
	{
		value = default(TValue);
		return false;
	}

	[AsyncStateMachine(typeof(_003CGetStreamAsync_003Ed__27))]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.getstreamasync#system-net-http-httpclient-getstreamasync(system-string-system-threading-cancellationtoken)")]
	public static Task<Stream> GetStreamAsync(this HttpClient target, string requestUri, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.getstreamasync#system-net-http-httpclient-getstreamasync(system-uri-system-threading-cancellationtoken)")]
	public static Task<Stream> GetStreamAsync(this HttpClient target, Uri requestUri, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetByteArrayAsync_003Ed__29))]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.getbytearrayasync#system-net-http-httpclient-getbytearrayasync(system-string-system-threading-cancellationtoken)")]
	public static Task<byte[]> GetByteArrayAsync(this HttpClient target, string requestUri, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.getbytearrayasync#system-net-http-httpclient-getbytearrayasync(system-uri-system-threading-cancellationtoken)")]
	public static Task<byte[]> GetByteArrayAsync(this HttpClient target, Uri requestUri, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetStringAsync_003Ed__31))]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.getstringasync#system-net-http-httpclient-getstringasync(system-string-system-threading-cancellationtoken)")]
	public static Task<string> GetStringAsync(this HttpClient target, string requestUri, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.getstringasync#system-net-http-httpclient-getstringasync(system-uri-system-threading-cancellationtoken)")]
	public static Task<string> GetStringAsync(this HttpClient target, Uri requestUri, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcontent.readasstreamasync#system-net-http-httpcontent-readasstreamasync(system-threading-cancellationtoken)")]
	public static Task<Stream> ReadAsStreamAsync(this HttpContent target, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcontent.readasbytearrayasync#system-net-http-httpcontent-readasbytearrayasync(system-threading-cancellationtoken)")]
	public static Task<byte[]> ReadAsByteArrayAsync(this HttpContent target, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcontent.readasstringasync#system-net-http-httpcontent-readasstringasync(system-threading-cancellationtoken)")]
	public static Task<string> ReadAsStringAsync(this HttpContent target, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.except?view=net-8.0#system-linq-enumerable-except-1(system-collections-generic-ienumerable((-0))-system-collections-generic-ienumerable((-0)))")]
	public static IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> target, TSource item)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.except?view=net-8.0#system-linq-enumerable-except-1(system-collections-generic-ienumerable((-0))-system-collections-generic-ienumerable((-0)))")]
	public static IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> target, params TSource[] items)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CExcept_003Ed__38<>))]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.except#system-linq-enumerable-except-1(system-collections-generic-ienumerable((-0))-system-collections-generic-ienumerable((-0))-system-collections-generic-iequalitycomparer((-0)))")]
	public static IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> target, TSource item, [Nullable(new byte[] { 2, 0 })] IEqualityComparer<TSource> comparer)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.except#system-linq-enumerable-except-1(system-collections-generic-ienumerable((-0))-system-collections-generic-ienumerable((-0))-system-collections-generic-iequalitycomparer((-0)))")]
	public static IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> target, IEqualityComparer<TSource> comparer, params TSource[] items)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.chunk")]
	public static IEnumerable<TSource[]> Chunk<TSource>(this IEnumerable<TSource> source, int size)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.maxby#system-linq-enumerable-maxby-2(system-collections-generic-ienumerable((-0))-system-func((-0-1)))")]
	public static TSource MaxBy<TSource, TKey>(this IEnumerable<TSource> target, Func<TSource, TKey> keySelector)
	{
		return default(TSource);
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.maxby?view=net-8.0#system-linq-enumerable-maxby-2(system-collections-generic-ienumerable((-0))-system-func((-0-1))-system-collections-generic-icomparer((-1)))")]
	public static TSource MaxBy<TSource, TKey>(this IEnumerable<TSource> target, Func<TSource, TKey> keySelector, [Nullable(new byte[] { 2, 0 })] IComparer<TKey> comparer)
	{
		return default(TSource);
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.minby#system-linq-enumerable-minby-2(system-collections-generic-ienumerable((-0))-system-func((-0-1)))")]
	public static TSource MinBy<TSource, TKey>(this IEnumerable<TSource> target, Func<TSource, TKey> keySelector)
	{
		return default(TSource);
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.minby?view=net-8.0#system-linq-enumerable-minby-2(system-collections-generic-ienumerable((-0))-system-func((-0-1))-system-collections-generic-icomparer((-1)))")]
	public static TSource MinBy<TSource, TKey>(this IEnumerable<TSource> target, Func<TSource, TKey> keySelector, [Nullable(new byte[] { 2, 0 })] IComparer<TKey> comparer)
	{
		return default(TSource);
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.skiplast")]
	public static IEnumerable<TSource> SkipLast<TSource>(this IEnumerable<TSource> target, int count)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.collectionextensions.getvalueordefault")]
	public static TValue GetValueOrDefault<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> target, TKey key)
	{
		return default(TValue);
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.collectionextensions.getvalueordefault#system-collections-generic-collectionextensions-getvalueordefault-2(system-collections-generic-ireadonlydictionary((-0-1))-0-1)")]
	public static TValue GetValueOrDefault<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> target, TKey key, TValue defaultValue = default(TValue))
	{
		return default(TValue);
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2.deconstruct")]
	public static void Deconstruct<TKey, TValue>(this KeyValuePair<TKey, TValue> target, out TKey key, out TValue value)
	{
		key = default(TKey);
		value = default(TValue);
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.contains#system-memoryextensions-contains-1(system-readonlyspan((-0))-0)")]
	public static bool Contains<T>(this ReadOnlySpan<T> target, T value) where T : IEquatable<T>
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.contains#system-memoryextensions-contains-1(system-span((-0))-0)")]
	public static bool Contains<T>(this Span<T> target, T value) where T : IEquatable<T>
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.sequenceequal#system-memoryextensions-sequenceequal-1(system-readonlyspan((-0))-system-readonlyspan((-0)))")]
	public static bool SequenceEqual(this ReadOnlySpan<char> target, string other)
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.sequenceequal#system-memoryextensions-sequenceequal-1(system-span((-0))-system-readonlyspan((-0)))")]
	public static bool SequenceEqual(this Span<char> target, string other)
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.startswith#system-memoryextensions-startswith-1(system-readonlyspan((-0))-system-readonlyspan((-0)))")]
	public static bool StartsWith(this ReadOnlySpan<char> target, string other, StringComparison comparison = StringComparison.CurrentCulture)
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.startswith#system-memoryextensions-startswith-1(system-span((-0))-system-readonlyspan((-0)))")]
	public static bool StartsWith(this Span<char> target, string other)
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.endswith#system-memoryextensions-endswith-1(system-readonlyspan((-0))-system-readonlyspan((-0)))")]
	public static bool EndsWith(this ReadOnlySpan<char> target, string other, StringComparison comparison = StringComparison.CurrentCulture)
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.endswith#system-memoryextensions-endswith-1(system-span((-0))-system-readonlyspan((-0)))")]
	public static bool EndsWith(this Span<char> target, string other)
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.timespan.nanoseconds")]
	public static int Nanoseconds(this TimeSpan target)
	{
		return 0;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetime.nanosecond")]
	public static int Nanosecond(this DateTime target)
	{
		return 0;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset.nanosecond")]
	public static int Nanosecond(this DateTimeOffset target)
	{
		return 0;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.timespan.microseconds")]
	public static int Microseconds(this TimeSpan target)
	{
		return 0;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetime.microsecond")]
	public static int Microsecond(this DateTime target)
	{
		return 0;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset.microsecond")]
	public static int Microsecond(this DateTimeOffset target)
	{
		return 0;
	}

	private static long TicksComponent(this TimeSpan target)
	{
		return 0L;
	}

	private static long TicksComponent(this DateTime target)
	{
		return 0L;
	}

	private static long TicksComponent(this DateTimeOffset target)
	{
		return 0L;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetime.addmicroseconds")]
	public static DateTime AddMicroseconds(this DateTime target, double microseconds)
	{
		return default(DateTime);
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset.addmicroseconds")]
	public static DateTimeOffset AddMicroseconds(this DateTimeOffset target, double microseconds)
	{
		return default(DateTimeOffset);
	}

	[AsyncStateMachine(typeof(_003CWaitForExitAsync_003Ed__69))]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.process.waitforexitasync")]
	public static Task WaitForExitAsync(this Process target, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.readasync#system-io-stream-readasync(system-memory((system-byte))-system-threading-cancellationtoken)")]
	public static ValueTask<int> ReadAsync(this Stream target, Memory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default(ValueTask<int>);
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.writeasync#system-io-stream-writeasync(system-readonlymemory((system-byte))-system-threading-cancellationtoken)")]
	public static ValueTask WriteAsync(this Stream target, ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default(ValueTask);
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.copytoasync#system-io-stream-copytoasync(system-io-stream-system-threading-cancellationtoken)")]
	public static Task CopyToAsync(this Stream target, Stream destination, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.copyto")]
	public static void CopyTo(this string target, Span<char> destination)
	{
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.trycopyto")]
	public static bool TryCopyTo(this string target, Span<char> destination)
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.gethashcode#system-string-gethashcode(system-stringcomparison)")]
	public static int GetHashCode(this string target, StringComparison comparisonType)
	{
		return 0;
	}

	private static StringComparer FromComparison(StringComparison comparison)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.contains#system-string-contains(system-string-system-stringcomparison)")]
	public static bool Contains(this string target, string value, StringComparison comparisonType)
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.contains#system-string-contains(system-char)")]
	public static bool StartsWith(this string target, char value)
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.contains#system-string-contains(system-char)")]
	public static bool EndsWith(this string target, char value)
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.split#system-string-split(system-char-system-stringsplitoptions)")]
	public static string[] Split(this string target, char separator, StringSplitOptions options = StringSplitOptions.None)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.split#system-string-split(system-char-system-int32-system-stringsplitoptions)")]
	public static string[] Split(this string target, char separator, int count, StringSplitOptions options = StringSplitOptions.None)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.contains#system-string-contains(system-char)")]
	public static bool Contains(this string target, char value)
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder.copyto#system-text-stringbuilder-copyto(system-int32-system-span((system-char))-system-int32)")]
	public static void CopyTo(this StringBuilder target, int sourceIndex, Span<char> destination, int count)
	{
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder.append#system-text-stringbuilder-append(system-readonlyspan((system-char)))")]
	public static StringBuilder Append(this StringBuilder target, ReadOnlySpan<char> value)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder.equals#system-text-stringbuilder-equals(system-readonlyspan((system-char)))")]
	public static bool Equals(this StringBuilder target, ReadOnlySpan<char> span)
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitasync#system-threading-tasks-task-waitasync(system-threading-cancellationtoken)")]
	public static Task WaitAsync(this Task target, CancellationToken cancellationToken)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitasync#system-threading-tasks-task-waitasync(system-timespan)")]
	public static Task WaitAsync(this Task target, TimeSpan timeout)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitasync#system-threading-tasks-task-waitasync(system-timespan-system-threading-cancellationtoken)")]
	public static Task WaitAsync(this Task target, TimeSpan timeout, CancellationToken cancellationToken)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitasync#system-threading-tasks-task-waitasync(system-threading-cancellationtoken)")]
	public static Task<TResult> WaitAsync<TResult>(this Task<TResult> target, CancellationToken cancellationToken)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1.waitasync#system-threading-tasks-task-1-waitasync(system-timespan)")]
	public static Task<TResult> WaitAsync<TResult>(this Task<TResult> target, TimeSpan timeout)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CWaitAsync_003Ed__92<>))]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1.waitasync#system-threading-tasks-task-1-waitasync(system-timespan-system-threading-cancellationtoken)")]
	public static Task<TResult> WaitAsync<TResult>(this Task<TResult> target, TimeSpan timeout, CancellationToken cancellationToken)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.textreader.readasync#system-io-textreader-readasync(system-memory((system-char))-system-threading-cancellationtoken)")]
	public static ValueTask<int> ReadAsync(this TextReader target, Memory<char> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default(ValueTask<int>);
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.textreader.readtoendasync#system-io-textreader-readtoendasync(system-threading-cancellationtoken)")]
	public static Task<string> ReadToEndAsync(this TextReader target, CancellationToken cancellationToken)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.textreader.readtoendasync#system-io-textreader-readlineasync(system-threading-cancellationtoken)")]
	public static Task<string> ReadLineAsync(this TextReader target, CancellationToken cancellationToken)
	{
		return null;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.textwriter.writeasync#system-io-textwriter-writeasync(system-readonlymemory((system-char))-system-threading-cancellationtoken)")]
	public static ValueTask WriteAsync(this TextWriter target, ReadOnlyMemory<char> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default(ValueTask);
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.textwriter.writelineasync#system-io-textwriter-writelineasync(system-readonlymemory((system-char))-system-threading-cancellationtoken)")]
	public static ValueTask WriteLineAsync(this TextWriter target, ReadOnlyMemory<char> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default(ValueTask);
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.textwriter.write#system-io-textwriter-write(system-readonlyspan((system-char)))")]
	public static void Write(this TextWriter target, ReadOnlySpan<char> buffer)
	{
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.textwriter.writeline#system-io-textwriter-writeline(system-readonlyspan((system-char)))")]
	public static void WriteLine(this TextWriter target, ReadOnlySpan<char> buffer)
	{
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.sbyte.tryformat")]
	public static bool TryFormat(this sbyte target, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default(ReadOnlySpan<char>), [Nullable(2)] IFormatProvider provider = null)
	{
		charsWritten = default(int);
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.byte.tryformat")]
	public static bool TryFormat(this byte target, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default(ReadOnlySpan<char>), [Nullable(2)] IFormatProvider provider = null)
	{
		charsWritten = default(int);
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.int16.tryformat")]
	public static bool TryFormat(this short target, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default(ReadOnlySpan<char>), [Nullable(2)] IFormatProvider provider = null)
	{
		charsWritten = default(int);
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.uint16.tryformat")]
	public static bool TryFormat(this ushort target, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default(ReadOnlySpan<char>), [Nullable(2)] IFormatProvider provider = null)
	{
		charsWritten = default(int);
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.int32.tryformat")]
	public static bool TryFormat(this int target, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default(ReadOnlySpan<char>), [Nullable(2)] IFormatProvider provider = null)
	{
		charsWritten = default(int);
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.uint32.tryformat")]
	public static bool TryFormat(this uint target, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default(ReadOnlySpan<char>), [Nullable(2)] IFormatProvider provider = null)
	{
		charsWritten = default(int);
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.int64.tryformat")]
	public static bool TryFormat(this long target, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default(ReadOnlySpan<char>), [Nullable(2)] IFormatProvider provider = null)
	{
		charsWritten = default(int);
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.uint64.tryformat")]
	public static bool TryFormat(this ulong target, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default(ReadOnlySpan<char>), [Nullable(2)] IFormatProvider provider = null)
	{
		charsWritten = default(int);
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.single.tryformat")]
	public static bool TryFormat(this float target, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default(ReadOnlySpan<char>), [Nullable(2)] IFormatProvider provider = null)
	{
		charsWritten = default(int);
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.double.tryformat")]
	public static bool TryFormat(this double target, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default(ReadOnlySpan<char>), [Nullable(2)] IFormatProvider provider = null)
	{
		charsWritten = default(int);
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.decimal.tryformat")]
	public static bool TryFormat(this decimal target, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default(ReadOnlySpan<char>), [Nullable(2)] IFormatProvider provider = null)
	{
		charsWritten = default(int);
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.boolean.tryformat")]
	public static bool TryFormat(this bool target, Span<char> destination, out int charsWritten)
	{
		charsWritten = default(int);
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset.tryformat")]
	public static bool TryFormat(this DateTimeOffset target, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default(ReadOnlySpan<char>), [Nullable(2)] IFormatProvider provider = null)
	{
		charsWritten = default(int);
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetime.tryformat")]
	public static bool TryFormat(this DateTime target, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default(ReadOnlySpan<char>), [Nullable(2)] IFormatProvider provider = null)
	{
		charsWritten = default(int);
		return false;
	}

	private static bool CopyToSpan(Span<char> destination, out int charsWritten, string result)
	{
		charsWritten = default(int);
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.reflection.memberinfo.hassamemetadatadefinitionas")]
	public static bool HasSameMetadataDefinitionAs(this MemberInfo target, MemberInfo other)
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.type.isgenericmethodparameter")]
	public static bool IsGenericMethodParameter(this Type target)
	{
		return false;
	}

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.type.getmemberwithsamemetadatadefinitionas")]
	internal static MemberInfo GetMemberWithSameMetadataDefinitionAs(this Type type, MemberInfo member)
	{
		return null;
	}

	[NullableContext(1)]
	public static Stream ReadAsStream(this HttpContent content, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[NullableContext(1)]
	public static void WriteRawValue(this Utf8JsonWriter writer, byte[] utf8Json)
	{
	}

	public static bool TryWriteBytes(this Guid guid, Span<byte> destination, bool bigEndian, out int bytesWritten)
	{
		bytesWritten = default(int);
		return false;
	}
}
