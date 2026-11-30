using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Platform
{
	public struct InitializeThreadAffinity
	{
		public ulong NetworkWork
		{
			[IsReadOnly]
			get;
			set; }

		public ulong StorageIo
		{
			[IsReadOnly]
			get;
			set; }

		public ulong WebSocketIo
		{
			[IsReadOnly]
			get;
			set; }

		public ulong P2PIo
		{
			[IsReadOnly]
			get;
			set; }

		public ulong HttpRequestIo
		{
			[IsReadOnly]
			get;
			set; }

		public ulong RTCIo
		{
			[IsReadOnly]
			get;
			set; }

		public ulong EmbeddedOverlayMainThread
		{
			[IsReadOnly]
			get;
			set; }

		public ulong EmbeddedOverlayWorkerThreads
		{
			[IsReadOnly]
			get;
			set; }

		public ulong CryptographyWork
		{
			[IsReadOnly]
			get;
			set; }
	}
}
