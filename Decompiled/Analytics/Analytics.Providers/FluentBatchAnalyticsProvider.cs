using System;
using System.IO;
using System.Text.Json;
using Core.Collections;
using Framework.Core.Now;
using Framework.Utility.Sink;

namespace Analytics.Providers;

public class FluentBatchAnalyticsProvider : IFluentAnalyticsBatchProvider, IFluentAnalyticsProvider, IDisposable
{
	private readonly struct Record
	{
		public AnalyticsRequest Request { get; } = null;

		public long Ts { get; } = 0L;

		public string Uid { get; } = null;

		public Record(AnalyticsRequest request, long ts, string uid)
		{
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

	public int PendingRequestsCount => 0;

	public bool HasPendingRequests => false;

	public bool HasFullBatch => false;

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

	private bool TryWriteRecord(in Record record)
	{
		return false;
	}

	public void Dispose()
	{
	}
}
