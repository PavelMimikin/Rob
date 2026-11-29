using Game.Battle.EntityModel;
using Models.Models.WindowBlinds;

namespace Game.Battle.Entities.WindowBlinds;

public class WindowBlindsEntityModel : Game.Battle.EntityModel.EntityModel
{
	public WindowBlindsModel Server { get; }

	public WindowBlindsEntityModel(int id, WindowBlindsModel serverModel)
		: base(0)
	{
	}
}
