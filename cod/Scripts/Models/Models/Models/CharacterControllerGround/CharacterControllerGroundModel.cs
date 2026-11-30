using System.Numerics;
using Framework.Replication.Data.Primitive;

namespace Models.Models.CharacterControllerGround
{
	public class CharacterControllerGroundModel
	{
		private readonly IPrimitiveData<byte> _groundSurfaceType;

		public bool GroundFound { get; private set; }

		public Vector3 GroundPoint { get; private set; }

		public Vector3 GroundNormal { get; private set; }

		public byte GroundSurfaceType
		{
			get
			{
				return 0;
			}
		}

		public CharacterControllerGroundModel(IPrimitiveData<byte> groundSurfaceType)
		{
		}

		public void Update(bool groundFound, Vector3 groundPoint, Vector3 groundNormal, byte groundSurfaceType)
		{
		}

		public void Clear()
		{
		}
	}
}
