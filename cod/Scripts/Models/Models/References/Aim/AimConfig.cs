using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Aim
{
	[BinarySerializable]
	public class AimConfig
	{
		[CompilerGenerated]
		private readonly long _003CCooldownAfterGrounded_003Ek__BackingField;

		public long CooldownAfterGrounded
		{
			[CompilerGenerated]
			get
			{
				return _003CCooldownAfterGrounded_003Ek__BackingField;
			}
		}

		public AimConfig(long cooldownAfterGrounded)
		{
		}
	}
}
