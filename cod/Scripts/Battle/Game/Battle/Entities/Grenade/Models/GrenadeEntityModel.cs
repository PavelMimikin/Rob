using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Models.Models.Grenade;

namespace Game.Battle.Entities.Grenade.Models
{
	public class GrenadeEntityModel : Game.Battle.EntityModel.EntityModel
	{
		[CompilerGenerated]
		private readonly GrenadeModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GrenadeClientModel _003CClientModel_003Ek__BackingField;

		public GrenadeModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public GrenadeClientModel ClientModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClientModel_003Ek__BackingField;
			}
		}

		public GrenadeEntityModel(int id, GrenadeModel serverModel)
			: base(0)
		{
		}
	}
}
