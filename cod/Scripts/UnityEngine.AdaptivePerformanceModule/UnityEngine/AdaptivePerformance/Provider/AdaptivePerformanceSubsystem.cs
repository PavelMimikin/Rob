using System;
using UnityEngine.SubsystemsImplementation;

namespace UnityEngine.AdaptivePerformance.Provider
{
	public class AdaptivePerformanceSubsystem : AdaptivePerformanceSubsystemBase<AdaptivePerformanceSubsystem, AdaptivePerformanceSubsystemDescriptor, AdaptivePerformanceSubsystem.APProvider>
	{
		public abstract class APProvider : SubsystemProvider<AdaptivePerformanceSubsystem>
		{
			protected bool m_Running;

			public abstract Feature Capabilities { get; set; }

			public abstract IApplicationLifecycle ApplicationLifecycle { get; }

			public abstract IDevicePerformanceLevelControl PerformanceLevelControl { get; }

			public abstract Version Version { get; }

			public virtual string Stats
			{
				get
				{
					return null;
				}
			}

			public abstract bool Initialized { get; set; }

			public abstract PerformanceDataRecord Update();
		}

		public override IApplicationLifecycle ApplicationLifecycle
		{
			get
			{
				return null;
			}
		}

		public override IDevicePerformanceLevelControl PerformanceLevelControl
		{
			get
			{
				return null;
			}
		}

		public override Version Version
		{
			get
			{
				return null;
			}
		}

		public override Feature Capabilities
		{
			get
			{
				return Feature.None;
			}
		}

		public override string Stats
		{
			get
			{
				return null;
			}
		}

		public override bool Initialized
		{
			get
			{
				return false;
			}
		}

		public override PerformanceDataRecord Update()
		{
			return default(PerformanceDataRecord);
		}
	}
}
