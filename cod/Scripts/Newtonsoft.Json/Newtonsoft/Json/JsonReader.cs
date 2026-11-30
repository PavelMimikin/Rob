using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json
{
	[NullableContext(2)]
	[Nullable(0)]
	public abstract class JsonReader : IDisposable
	{
		[NullableContext(0)]
		protected internal enum State
		{
			Start = 0,
			Complete = 1,
			Property = 2,
			ObjectStart = 3,
			Object = 4,
			ArrayStart = 5,
			Array = 6,
			Closed = 7,
			PostValue = 8,
			ConstructorStart = 9,
			Constructor = 10,
			Error = 11,
			Finished = 12
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CMoveToContentFromNonContentAsync_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			[Nullable(0)]
			public JsonReader _003C_003E4__this;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CReadAndMoveToContentAsync_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			[Nullable(0)]
			public JsonReader _003C_003E4__this;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CReadArrayIntoByteArrayAsync_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<byte[]> _003C_003Et__builder;

			[Nullable(0)]
			public JsonReader _003C_003E4__this;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			private List<byte> _003Cbuffer_003E5__2;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CReaderReadAndAssertAsync_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public JsonReader _003C_003E4__this;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSkipAsync_003Ed__1 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public JsonReader _003C_003E4__this;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private int _003Cdepth_003E5__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private JsonToken _tokenType;

		private object _value;

		internal char _quoteChar;

		internal State _currentState;

		private JsonPosition _currentPosition;

		private CultureInfo _culture;

		private DateTimeZoneHandling _dateTimeZoneHandling;

		private int? _maxDepth;

		private bool _hasExceededMaxDepth;

		internal DateParseHandling _dateParseHandling;

		internal FloatParseHandling _floatParseHandling;

		private string _dateFormatString;

		private List<JsonPosition> _stack;

		protected State CurrentState
		{
			get
			{
				return State.Start;
			}
		}

		public bool CloseInput { get; set; }

		public bool SupportMultipleContent { get; set; }

		public virtual char QuoteChar
		{
			get
			{
				return '\0';
			}
			protected internal set
			{
			}
		}

		public DateTimeZoneHandling DateTimeZoneHandling
		{
			get
			{
				return DateTimeZoneHandling.Local;
			}
			set
			{
			}
		}

		public DateParseHandling DateParseHandling
		{
			get
			{
				return DateParseHandling.None;
			}
			set
			{
			}
		}

		public FloatParseHandling FloatParseHandling
		{
			get
			{
				return FloatParseHandling.Double;
			}
			set
			{
			}
		}

		public string DateFormatString
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int? MaxDepth
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual JsonToken TokenType
		{
			get
			{
				return JsonToken.None;
			}
		}

		public virtual object Value
		{
			get
			{
				return null;
			}
		}

		public virtual Type ValueType
		{
			get
			{
				return null;
			}
		}

		public virtual int Depth
		{
			get
			{
				return 0;
			}
		}

		[Nullable(1)]
		public virtual string Path
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[Nullable(1)]
		public CultureInfo Culture
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
			[NullableContext(1)]
			set
			{
			}
		}

		[NullableContext(1)]
		public virtual Task<bool> ReadAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[NullableContext(1)]
		[AsyncStateMachine(typeof(_003CSkipAsync_003Ed__1))]
		public Task SkipAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[NullableContext(1)]
		[AsyncStateMachine(typeof(_003CReaderReadAndAssertAsync_003Ed__2))]
		internal Task ReaderReadAndAssertAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		[NullableContext(1)]
		public virtual Task<bool?> ReadAsBooleanAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public virtual Task<byte[]> ReadAsBytesAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CReadArrayIntoByteArrayAsync_003Ed__5))]
		internal Task<byte[]> ReadArrayIntoByteArrayAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		[NullableContext(1)]
		public virtual Task<DateTime?> ReadAsDateTimeAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[NullableContext(1)]
		public virtual Task<DateTimeOffset?> ReadAsDateTimeOffsetAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[NullableContext(1)]
		public virtual Task<decimal?> ReadAsDecimalAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[NullableContext(1)]
		public virtual Task<double?> ReadAsDoubleAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[NullableContext(1)]
		public virtual Task<int?> ReadAsInt32Async(CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		public virtual Task<string> ReadAsStringAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[NullableContext(1)]
		[AsyncStateMachine(typeof(_003CReadAndMoveToContentAsync_003Ed__12))]
		internal Task<bool> ReadAndMoveToContentAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		[NullableContext(1)]
		internal Task<bool> MoveToContentAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		[NullableContext(1)]
		[AsyncStateMachine(typeof(_003CMoveToContentFromNonContentAsync_003Ed__14))]
		private Task<bool> MoveToContentFromNonContentAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		internal JsonPosition GetPosition(int depth)
		{
			return default(JsonPosition);
		}

		private void Push(JsonContainerType value)
		{
		}

		private JsonContainerType Pop()
		{
			return JsonContainerType.None;
		}

		private JsonContainerType Peek()
		{
			return JsonContainerType.None;
		}

		public abstract bool Read();

		public virtual int? ReadAsInt32()
		{
			return null;
		}

		internal int? ReadInt32String(string s)
		{
			return null;
		}

		public virtual string ReadAsString()
		{
			return null;
		}

		public virtual byte[] ReadAsBytes()
		{
			return null;
		}

		[NullableContext(1)]
		internal byte[] ReadArrayIntoByteArray()
		{
			return null;
		}

		[NullableContext(1)]
		private bool ReadArrayElementIntoByteArrayReportDone(List<byte> buffer)
		{
			return false;
		}

		public virtual double? ReadAsDouble()
		{
			return null;
		}

		internal double? ReadDoubleString(string s)
		{
			return null;
		}

		public virtual bool? ReadAsBoolean()
		{
			return null;
		}

		internal bool? ReadBooleanString(string s)
		{
			return null;
		}

		public virtual decimal? ReadAsDecimal()
		{
			return null;
		}

		internal decimal? ReadDecimalString(string s)
		{
			return null;
		}

		public virtual DateTime? ReadAsDateTime()
		{
			return null;
		}

		internal DateTime? ReadDateTimeString(string s)
		{
			return null;
		}

		public virtual DateTimeOffset? ReadAsDateTimeOffset()
		{
			return null;
		}

		internal DateTimeOffset? ReadDateTimeOffsetString(string s)
		{
			return null;
		}

		internal void ReaderReadAndAssert()
		{
		}

		[NullableContext(1)]
		internal JsonReaderException CreateUnexpectedEndException()
		{
			return null;
		}

		internal void ReadIntoWrappedTypeObject()
		{
		}

		public void Skip()
		{
		}

		protected void SetToken(JsonToken newToken)
		{
		}

		protected void SetToken(JsonToken newToken, object value)
		{
		}

		protected void SetToken(JsonToken newToken, object value, bool updateIndex)
		{
		}

		internal void SetPostValueState(bool updateIndex)
		{
		}

		private void UpdateScopeWithFinishedValue()
		{
		}

		private void ValidateEnd(JsonToken endToken)
		{
		}

		protected void SetStateBasedOnCurrent()
		{
		}

		private void SetFinished()
		{
		}

		private JsonContainerType GetTypeForCloseToken(JsonToken token)
		{
			return JsonContainerType.None;
		}

		void IDisposable.Dispose()
		{
		}

		protected virtual void Dispose(bool disposing)
		{
		}

		public virtual void Close()
		{
		}

		internal void ReadAndAssert()
		{
		}

		internal void ReadForTypeAndAssert(JsonContract contract, bool hasConverter)
		{
		}

		internal bool ReadForType(JsonContract contract, bool hasConverter)
		{
			return false;
		}

		internal bool ReadAndMoveToContent()
		{
			return false;
		}

		internal bool MoveToContent()
		{
			return false;
		}

		private JsonToken GetContentToken()
		{
			return JsonToken.None;
		}
	}
}
