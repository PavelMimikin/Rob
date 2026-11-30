using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Core.Collections;
using Framework.Core.Now;
using Framework.Utility.Sink;

namespace Analytics.Providers
{
	public class FluentBatchAnalyticsProvider : IFluentAnalyticsBatchProvider, IFluentAnalyticsProvider, IDisposable
	{
		[IsReadOnly]
		private struct Record
		{
			[CompilerGenerated]
			private readonly AnalyticsRequest _003CRequest_003Ek__BackingField;

			[CompilerGenerated]
			private readonly long _003CTs_003Ek__BackingField;

			[CompilerGenerated]
			private readonly string _003CUid_003Ek__BackingField;

			public AnalyticsRequest Request
			{
				[CompilerGenerated]
				get
				{
					return _003CRequest_003Ek__BackingField;
				}
			}

			public long Ts
			{
				[CompilerGenerated]
				get
				{
					return _003CTs_003Ek__BackingField;
				}
			}

			public string Uid
			{
				[CompilerGenerated]
				get
				{
					return _003CUid_003Ek__BackingField;
				}
			}

			public Record(AnalyticsRequest request, long ts, string uid)
			{
				_003CRequest_003Ek__BackingField = null;
				_003CTs_003Ek__BackingField = 0L;
				_003CUid_003Ek__BackingField = null;
			}
		}

		private readonly CircularBuffer<Record> _records;

		private readonly MemoryStream _batchStream;

		private readonly MemoryStream _recordStream;

		private readonly Utf8JsonWriter _batchWriter;

		private readonly Utf8JsonWriter _recordWriter;

		private readonly ISink _sink;

		private readonly INow _now;

		private readonly int _maxRecordsCount;

		private readonly string _platform;

		private readonly string _version;

		private string _uid;

		public int PendingRequestsCount
		{
			get
			{
				return 0;
			}
		}

		public bool HasPendingRequests
		{
			get
			{
				return false;
			}
		}

		public bool HasFullBatch
		{
			get
			{
				return false;
			}
		}

		public FluentBatchAnalyticsProvider(ISink sink, INow now, int maxRecordsCount)
		{
		}

		public void SetUserId(string id)
		{
		}

		public void Send(AnalyticsRequest request)
		{
		}

		public void SendBatch()
		{
		}

		private bool TryWriteRecord([In][IsReadOnly] ref Record record)
		{
			return false;
		}

		public void Dispose()
		{
		}
	}
}
