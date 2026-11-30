using System.Runtime.CompilerServices;

namespace Models.References.Interact
{
	public sealed class RadiusInteractDescription : InteractDescription
	{
		[CompilerGenerated]
		private readonly float _003CDistance_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSqrDistance_003Ek__BackingField;

		public float Distance
		{
			[CompilerGenerated]
			get
			{
				return _003CDistance_003Ek__BackingField;
			}
		}

		public float SqrDistance
		{
			[CompilerGenerated]
			get
			{
				return _003CSqrDistance_003Ek__BackingField;
			}
		}

		public RadiusInteractDescription(float distance)
		{
		}
	}
}
