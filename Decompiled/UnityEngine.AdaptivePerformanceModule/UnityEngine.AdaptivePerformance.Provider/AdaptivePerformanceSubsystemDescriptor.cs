using System;
using System.Diagnostics;
using UnityEngine.SubsystemsImplementation;

namespace UnityEngine.AdaptivePerformance.Provider;

public sealed class AdaptivePerformanceSubsystemDescriptor : SubsystemDescriptorWithProvider<AdaptivePerformanceSubsystem, AdaptivePerformanceSubsystem.APProvider>
{
	public struct Cinfo
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Type subsystemImplementationType;

		public string id { get; set; }

		public Type providerType { get; set; }

		public Type subsystemTypeOverride { get; set; }
	}

	public AdaptivePerformanceSubsystemDescriptor(Cinfo cinfo)
	{
	}

	public static AdaptivePerformanceSubsystemDescriptor RegisterDescriptor(Cinfo cinfo)
	{
		return null;
	}
}
