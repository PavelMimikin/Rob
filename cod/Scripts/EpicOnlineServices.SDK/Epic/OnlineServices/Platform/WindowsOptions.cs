using System;
using System.Runtime.CompilerServices;
using Epic.OnlineServices.IntegratedPlatform;

namespace Epic.OnlineServices.Platform
{
	public struct WindowsOptions
	{
		public IntPtr Reserved
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ProductId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String SandboxId
		{
			[IsReadOnly]
			get;
			set; }

		public ClientCredentials ClientCredentials
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsServer
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String EncryptionKey
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String OverrideCountryCode
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String OverrideLocaleCode
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DeploymentId
		{
			[IsReadOnly]
			get;
			set; }

		public PlatformFlags Flags
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String CacheDirectory
		{
			[IsReadOnly]
			get;
			set; }

		public uint TickBudgetInMilliseconds
		{
			[IsReadOnly]
			get;
			set; }

		public WindowsRTCOptions? RTCOptions
		{
			[IsReadOnly]
			get;
			set; }

		public IntegratedPlatformOptionsContainer IntegratedPlatformOptionsContainerHandle
		{
			[IsReadOnly]
			get;
			set; }

		public IntPtr SystemSpecificOptions
		{
			[IsReadOnly]
			get;
			set; }

		public double? TaskNetworkTimeoutSeconds
		{
			[IsReadOnly]
			get;
			set; }
	}
}
