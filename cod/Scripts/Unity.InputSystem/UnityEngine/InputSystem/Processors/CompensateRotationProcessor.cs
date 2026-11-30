using System.ComponentModel;

namespace UnityEngine.InputSystem.Processors
{
	[DesignTimeVisible(false)]
	internal class CompensateRotationProcessor : InputProcessor<Quaternion>
	{
		public override CachingPolicy cachingPolicy
		{
			get
			{
				return CachingPolicy.CacheResult;
			}
		}

		public override Quaternion Process(Quaternion value, InputControl control)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Quaternion);
		}

		public override string ToString()
		{
			return null;
		}
	}
}
