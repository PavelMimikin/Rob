using System.Runtime.CompilerServices;
using Models.Models.Helicopter;

namespace Game.Battle.EntityModel.Helicopter.Models
{
	public class HelicopterEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly HelicopterModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterClientModel _003CClientModel_003Ek__BackingField;

		public HelicopterModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public HelicopterClientModel ClientModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClientModel_003Ek__BackingField;
			}
		}

		public HelicopterEntityModel(int id, HelicopterModel serverModel)
			: base(0)
		{
		}
	}
}
