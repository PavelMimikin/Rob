using System;
using System.Collections.Generic;
using Sentry.Unity.Integrations;
using UnityEngine;

namespace Sentry.Unity;

public sealed class SentryUnityOptions : SentryOptions
{
	public const string PackageName = "io.sentry.unity";

	private CompressionLevelWithAuto _requestBodyCompressionLevel;

	internal string? _defaultUserId;

	internal bool MultiThreading;

	public bool Enabled { get; set; }

	public bool AutoStartupTraces { get; set; }

	public bool AutoSceneLoadTraces { get; set; }

	public bool CaptureInEditor { get; set; }

	public IThrottler? Throttler { get; set; }

	[Obsolete("Use Throttler instead. This property will be removed in a future version.")]
	public bool EnableLogDebouncing { get; set; }

	[Obsolete("Use Throttler instead. This property will be removed in a future version.")]
	public TimeSpan DebounceTimeLog { get; set; }

	[Obsolete("Use Throttler instead. This property will be removed in a future version.")]
	public TimeSpan DebounceTimeWarning { get; set; }

	[Obsolete("Use Throttler instead. This property will be removed in a future version.")]
	public TimeSpan DebounceTimeError { get; set; }

	public new CompressionLevelWithAuto RequestBodyCompressionLevel
	{
		get
		{
			return CompressionLevelWithAuto.Optimal;
		}
		set
		{
		}
	}

	public bool AttachScreenshot { get; set; }

	public bool AttachViewHierarchy { get; set; }

	public int MaxViewHierarchyRootObjects { get; set; }

	public int MaxViewHierarchyObjectChildCount { get; set; }

	public int MaxViewHierarchyDepth { get; set; }

	public ScreenshotQuality ScreenshotQuality { get; set; }

	public int ScreenshotCompression { get; set; }

	public Dictionary<LogType, bool> CaptureStructuredLogsForLogType { get; set; }

	public bool AddBreadcrumbsWithStructuredLogs { get; set; }

	public bool CaptureLogErrorEvents { get; set; }

	public Dictionary<LogType, bool> AddBreadcrumbsForLogType { get; set; }

	public TimeSpan AnrTimeout { get; set; }

	public bool FilterBadGatewayExceptions { get; set; }

	public bool IosNativeSupportEnabled { get; set; }

	public bool IosWatchdogTerminationIntegrationEnabled { get; set; }

	public bool EnableAppHangTracking { get; set; }

	public TimeSpan AppHangTimeout { get; set; }

	public NativeInitializationType IosNativeInitializationType { get; set; }

	public bool AndroidNativeSupportEnabled { get; set; }

	public NativeInitializationType AndroidNativeInitializationType { get; set; }

	public bool AndroidNativeAnrEnabled { get; set; }

	public bool AndroidReportHistoricalAnrs { get; set; }

	public bool AndroidAttachAnrThreadDump { get; set; }

	public bool AndroidTombstoneEnabled { get; set; }

	public bool AndroidReportHistoricalTombstones { get; set; }

	public bool NdkIntegrationEnabled { get; set; }

	public bool NdkScopeSyncEnabled { get; set; }

	public int PostGenerateGradleProjectCallbackOrder { get; set; }

	public bool WindowsNativeSupportEnabled { get; set; }

	public bool MacosNativeSupportEnabled { get; set; }

	public ExperimentalSentryUnityOptions Experimental { get; }

	public bool LinuxNativeSupportEnabled { get; set; }

	public bool XboxNativeSupportEnabled { get; set; }

	public bool PlayStationNativeSupportEnabled { get; set; }

	public bool SwitchNativeSupportEnabled { get; set; }

	public bool Il2CppLineNumberSupportEnabled { get; set; }

	public bool PerformanceAutoInstrumentationEnabled { get; set; }

	public new StackTraceMode StackTraceMode { get; private set; }

	internal Func<SentryEvent, bool>? BeforeCaptureScreenshotInternal { get; private set; }

	internal Func<Texture2D, SentryEvent, Texture2D?>? BeforeSendScreenshotInternal { get; private set; }

	internal Func<SentryEvent, bool>? BeforeCaptureViewHierarchyInternal { get; private set; }

	internal Func<ViewHierarchy, SentryEvent, ViewHierarchy?>? BeforeSendViewHierarchyInternal { get; private set; }

	internal string? DefaultUserId
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal ContextWriter? NativeContextWriter { get; set; }

	internal INativeDebugImageProvider? NativeDebugImageProvider { get; set; }

	internal Action? NativeSupportCloseCallback { get; set; }

	internal List<string> SdkIntegrationNames { get; set; }

	internal ISentryUnityInfo UnityInfo { get; private set; }

	internal Action<SentryUnityOptions>? PlatformConfiguration { get; private set; }

	public void SetBeforeCaptureScreenshot(Func<SentryEvent, bool> beforeAttachScreenshot)
	{
	}

	public void SetBeforeSendScreenshot(Func<Texture2D, SentryEvent, Texture2D?> beforeSendScreenshot)
	{
	}

	public void SetBeforeSendViewHierarchy(Func<ViewHierarchy, SentryEvent, ViewHierarchy?> beforeSendViewHierarchy)
	{
	}

	public void SetBeforeCaptureViewHierarchy(Func<SentryEvent, bool> beforeAttachViewHierarchy)
	{
	}

	public SentryUnityOptions()
	{
	}

	internal SentryUnityOptions(IApplication? application = null, SentryMonoBehaviour? behaviour = null, ISentryUnityInfo? unityInfo = null, bool isBuilding = false)
	{
	}

	internal static bool IsKnownPlatform(Nullable platform = null)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
