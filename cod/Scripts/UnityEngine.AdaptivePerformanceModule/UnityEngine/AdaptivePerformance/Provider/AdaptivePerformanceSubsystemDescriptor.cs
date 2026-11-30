using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.SubsystemsImplementation;

namespace UnityEngine.AdaptivePerformance.Provider
{
	public sealed class AdaptivePerformanceSubsystemDescriptor : SubsystemDescriptorWithProvider<AdaptivePerformanceSubsystem, AdaptivePerformanceSubsystem.APProvider>
	{
		public struct Cinfo
		{
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private Type subsystemImplementationType;

			public string id
			{
				[IsReadOnly]
				get;
				set; }

			public Type providerType
			{
				[IsReadOnly]
				get;
				set; }

			public Type subsystemTypeOverride
			{
				[IsReadOnly]
				get;
				set; }
		}

		public AdaptivePerformanceSubsystemDescriptor(Cinfo cinfo)
		{
		}

		public static AdaptivePerformanceSubsystemDescriptor RegisterDescriptor(Cinfo cinfo)
		{
			return null;
		}
	}
}
