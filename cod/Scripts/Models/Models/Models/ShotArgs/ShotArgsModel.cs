using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Replication.Data.Primitive;
using Models.References.Weapon;

namespace Models.Models.ShotArgs
{
	public class ShotArgsModel
	{
		private readonly IPrimitiveData<Vector3> _position;

		private readonly IPrimitiveData<Vector3> _direction;

		private readonly IPrimitiveData<WeaponDescription> _weapon;

		public Vector3 Position
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 Direction
		{
			get
			{
				return default(Vector3);
			}
		}

		public WeaponDescription Weapon
		{
			get
			{
				return null;
			}
		}

		public float ShotStartOffsetFromCamera { get; private set; }

		public ShotArgsModel(IPrimitiveData<Vector3> position, IPrimitiveData<Vector3> direction, IPrimitiveData<WeaponDescription> weapon)
		{
		}

		public void Set([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Vector3 direction, WeaponDescription weapon, float shotStartOffsetFromCamera)
		{
		}
	}
}
