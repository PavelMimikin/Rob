using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;

namespace UnityEngine.Rendering
{
	internal struct GPUInstanceDataBufferBuilder : IDisposable
	{
		private NativeList<GPUInstanceComponentDesc> m_Components;

		private MetadataValue CreateMetadataValue(int nameID, int gpuAddress, bool isOverridden)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(MetadataValue);
		}

		public void AddComponent<T>(int propertyID, bool isOverriden, bool isPerInstance, InstanceType instanceType, InstanceComponentGroup componentGroup = InstanceComponentGroup.Default) where T : struct
		{
		}

		public void AddComponent(int propertyID, bool isOverriden, int byteSize, bool isPerInstance, InstanceType instanceType, InstanceComponentGroup componentGroup)
		{
		}

		public GPUInstanceDataBuffer Build([In][IsReadOnly] ref InstanceNumInfo instanceNumInfo)
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
