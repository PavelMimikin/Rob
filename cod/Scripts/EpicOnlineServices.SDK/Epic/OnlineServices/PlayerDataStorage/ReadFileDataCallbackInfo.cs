using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct ReadFileDataCallbackInfo : ICallbackInfo
	{
		public object ClientData
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Filename
		{
			[IsReadOnly]
			get;
			set; }

		public uint TotalFileSizeBytes
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsLastChunk
		{
			[IsReadOnly]
			get;
			set; }

		public ArraySegment<byte> DataChunk
		{
			[IsReadOnly]
			get;
			set; }

		public object GetClientData()
		{
			return null;
		}

		public Result? GetResultCode()
		{
			return null;
		}
	}
}
