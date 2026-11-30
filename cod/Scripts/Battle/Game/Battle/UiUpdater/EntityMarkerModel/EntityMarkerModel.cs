using Framework.Replication.Data.Primitive;
using Game.Global.Character;
using Models.Models.PositionModel;

namespace Game.Battle.UiUpdater.EntityMarkerModel
{
	public abstract class EntityMarkerModel : IEntityMarkerModel
	{
		private readonly IPrimitiveData<int> _entityIdData;

		protected bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		protected int EntityId
		{
			get
			{
				return 0;
			}
		}

		public abstract bool IsVisible { get; }

		public abstract IPositionModel Position { get; }

		public abstract IRotationModel Rotation { get; }

		protected EntityMarkerModel(IPrimitiveData<int> entityIdData)
		{
		}

		public abstract void UpdateTransform();
	}
}
