using System.Runtime.CompilerServices;
using Models.References.Weapon;

namespace Models.Models.ShotResultModel
{
	public class ShotResultModel
	{
		[CompilerGenerated]
		private readonly ShotResult[] _003CShotResult_003Ek__BackingField;

		public ShotResult[] ShotResult
		{
			[CompilerGenerated]
			get
			{
				return _003CShotResult_003Ek__BackingField;
			}
		}

		public bool HasResult { get; private set; }

		public long TargetTickIndex { get; private set; }

		public int Count { get; private set; }

		public WeaponDescription Weapon { get; private set; }

		public void Set(long targetTickIndex, int shotCount, WeaponDescription weapon)
		{
		}

		public void SetResult(int shotIndex, ShotResult shotResult)
		{
		}

		public void Clear()
		{
		}
	}
}
