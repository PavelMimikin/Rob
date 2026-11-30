using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;

namespace DevToDev.Migration.Gzip
{
	internal class ParallelDeflateOutputStream : Stream
	{
		[Flags]
		private enum TraceBits : uint
		{
			None = 0u,
			NotUsed1 = 1u,
			EmitLock = 2u,
			EmitEnter = 4u,
			EmitBegin = 8u,
			EmitDone = 0x10u,
			EmitSkip = 0x20u,
			EmitAll = 0x3Au,
			Flush = 0x40u,
			Lifecycle = 0x80u,
			Session = 0x100u,
			Synch = 0x200u,
			Instance = 0x400u,
			Compress = 0x800u,
			Write = 0x1000u,
			WriteEnter = 0x2000u,
			WriteTake = 0x4000u,
			All = uint.MaxValue
		}

		private static readonly int IO_BUFFER_SIZE_DEFAULT;

		private static readonly int BufferPairsPerCore;

		private List<WorkItem> _pool;

		private readonly bool _leaveOpen;

		private bool emitting;

		private Stream _outStream;

		private int _maxBufferPairs;

		private int _bufferSize;

		private AutoResetEvent _newlyCompressedBlob;

		private readonly object _outputLock;

		private bool _isClosed;

		private bool _firstWriteDone;

		private int _currentlyFilling;

		private int _lastFilled;

		private int _lastWritten;

		private int _latestCompressed;

		private CRC32 _runningCrc;

		private readonly object _latestLock;

		private Queue<int> _toWrite;

		private Queue<int> _toFill;

		private readonly CompressionLevel _compressLevel;

		private Exception _pendingException;

		private bool _handlingException;

		private readonly object _eLock;

		private readonly TraceBits _DesiredTrace;

		[CompilerGenerated]
		private readonly CompressionStrategy _003CStrategy_003Ek__BackingField;

		public CompressionStrategy Strategy
		{
			[CompilerGenerated]
			get
			{
				return _003CStrategy_003Ek__BackingField;
			}
		}

		public int MaxBufferPairs
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int BufferSize
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int Crc32 { get; private set; }

		public long BytesProcessed { get; private set; }

		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		public override long Length
		{
			get
			{
				return 0L;
			}
		}

		public override long Position
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public ParallelDeflateOutputStream(Stream stream)
		{
		}

		public ParallelDeflateOutputStream(Stream stream, CompressionLevel level)
		{
		}

		public ParallelDeflateOutputStream(Stream stream, bool leaveOpen)
		{
		}

		public ParallelDeflateOutputStream(Stream stream, CompressionLevel level, bool leaveOpen)
		{
		}

		public ParallelDeflateOutputStream(Stream stream, CompressionLevel level, CompressionStrategy strategy, bool leaveOpen)
		{
		}

		private void _InitializePoolOfWorkItems()
		{
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		private void _FlushFinish()
		{
		}

		private void _Flush(bool lastInput)
		{
		}

		public override void Flush()
		{
		}

		public override void Close()
		{
		}

		public new void Dispose()
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		public void Reset(Stream stream)
		{
		}

		private void EmitPendingBuffers(bool doAll, bool mustWait)
		{
		}

		private void _DeflateOne(object wi)
		{
		}

		private bool DeflateOneSegment(WorkItem workitem)
		{
			return false;
		}

		[Conditional("Trace")]
		private void TraceOutput(TraceBits bits, string format, params object[] varParams)
		{
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		public override void SetLength(long value)
		{
		}
	}
}
