using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Models.Models.WindowBlinds;

namespace Game.Battle.Entities.WindowBlinds
{
	public class WindowBlindsEntityModel : Game.Battle.EntityModel.EntityModel
	{
		[CompilerGenerated]
		private readonly WindowBlindsModel _003CServer_003Ek__BackingField;

		public WindowBlindsModel Server
		{
			[CompilerGenerated]
			get
			{
				return _003CServer_003Ek__BackingField;
			}
		}

		public WindowBlindsEntityModel(int id, WindowBlindsModel serverModel)
			: base(0)
		{
		}
	}
}
