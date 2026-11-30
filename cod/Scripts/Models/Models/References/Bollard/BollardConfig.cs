using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Bollard
{
	[BinarySerializable]
	public class BollardConfig
	{
		[CompilerGenerated]
		private readonly long _003CUseCooldown_003Ek__BackingField;

		public long UseCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CUseCooldown_003Ek__BackingField;
			}
		}

		public BollardConfig(long useCooldown)
		{
		}
	}
}
