using System.ComponentModel;

namespace UnityEngine.InputSystem.Processors;

[DesignTimeVisible(false)]
internal class CompensateDirectionProcessor : InputProcessor<Vector3>
{
	public override CachingPolicy cachingPolicy => CachingPolicy.CacheResult;

	public override Vector3 Process(Vector3 value, InputControl control)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public override string ToString()
	{
		return null;
	}
}
