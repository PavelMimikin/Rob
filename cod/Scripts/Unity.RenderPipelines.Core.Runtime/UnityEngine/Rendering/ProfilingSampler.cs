using System;
using Unity.Profiling;
using UnityEngine.Profiling;

namespace UnityEngine.Rendering
{
	[IgnoredByDeepProfiler]
	public class ProfilingSampler
	{
		private Recorder m_Recorder;

		private Recorder m_InlineRecorder;

		internal CustomSampler sampler { get; private set; }

		internal CustomSampler inlineSampler { get; private set; }

		public string name { get; private set; }

		public bool enableRecording
		{
			set
			{
			}
		}

		public float gpuElapsedTime
		{
			get
			{
				return 0f;
			}
		}

		public int gpuSampleCount
		{
			get
			{
				return 0;
			}
		}

		public float cpuElapsedTime
		{
			get
			{
				return 0f;
			}
		}

		public int cpuSampleCount
		{
			get
			{
				return 0;
			}
		}

		public float inlineCpuElapsedTime
		{
			get
			{
				return 0f;
			}
		}

		public int inlineCpuSampleCount
		{
			get
			{
				return 0;
			}
		}

		public static ProfilingSampler Get<TEnum>(TEnum marker) where TEnum : Enum
		{
			return null;
		}

		public ProfilingSampler(string name)
		{
		}

		public void Begin(CommandBuffer cmd)
		{
		}

		public void End(CommandBuffer cmd)
		{
		}

		internal bool IsValid()
		{
			return false;
		}

		private ProfilingSampler()
		{
		}
	}
}
