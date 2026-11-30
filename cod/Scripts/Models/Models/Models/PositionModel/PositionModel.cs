using System.Numerics;
using System.Runtime.CompilerServices;

namespace Models.Models.PositionModel
{
	public class PositionModel : IPositionModel
	{
		[CompilerGenerated]
		private readonly float _003CX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CZ_003Ek__BackingField;

		public float X
		{
			[CompilerGenerated]
			get
			{
				return _003CX_003Ek__BackingField;
			}
		}

		public float Y
		{
			[CompilerGenerated]
			get
			{
				return _003CY_003Ek__BackingField;
			}
		}

		public float Z
		{
			[CompilerGenerated]
			get
			{
				return _003CZ_003Ek__BackingField;
			}
		}

		public PositionModel(Vector3 position)
		{
		}

		public PositionModel(float x, float y, float z)
		{
		}
	}
}
