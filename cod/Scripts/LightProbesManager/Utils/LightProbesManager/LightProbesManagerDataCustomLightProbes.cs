using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Utils.LightProbesManager.CustomLightProbes;
using Utils.LightProbesManager.Jobs;

namespace Utils.LightProbesManager
{
	public class LightProbesManagerDataCustomLightProbes
	{
		private readonly Dictionary<CustomLightProbesGroup, int> _customLightProbesGroupToArrayId;

		private readonly Dictionary<int, CustomLightProbesGroup> _arrayIdToCustomLightProbesGroup;

		public UnsafeList<CustomLightProbesDataRuntime> CustomLightProbesDataRuntimes;

		public NativeParallelHashMap<int, LightProbeChange> LightProbeReceiverArrayIdToLightProbeChange;

		public bool CustomLightProbeGroupsExistOnScene
		{
			get
			{
				return false;
			}
		}

		public LightProbesManagerDataCustomLightProbes(int initialLightProbesReceiversCapacity)
		{
		}

		public void EnsureLightProbesReceiversCapacity(int requiredCapacity)
		{
		}

		public void Register(CustomLightProbesGroup lightProbesGroup, JobHandle jobHandle)
		{
		}

		public void Unregister(CustomLightProbesGroup lightProbesGroup, JobHandle jobHandle)
		{
		}

		public void Dispose(JobHandle jobHandle)
		{
		}
	}
}
