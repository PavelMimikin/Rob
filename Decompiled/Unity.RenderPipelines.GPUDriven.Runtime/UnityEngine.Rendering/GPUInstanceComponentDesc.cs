namespace UnityEngine.Rendering;

internal struct GPUInstanceComponentDesc(int inPropertyID, int inByteSize, bool inIsOverriden, bool inPerInstance, InstanceType inInstanceType, InstanceComponentGroup inComponentType)
{
	public int propertyID = 0;

	public int byteSize = 0;

	public bool isOverriden = false;

	public bool isPerInstance = false;

	public InstanceType instanceType = InstanceType.MeshRenderer;

	public InstanceComponentGroup componentGroup = (InstanceComponentGroup)0u;
}
