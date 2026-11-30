using System.Runtime.CompilerServices;
using Framework.Core.Identified;
using Models.Data.FurnitureLoot;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.Models.SetPosition;
using Models.References;

namespace Models.Models.FurnitureLoot
{
	public class FurnitureLootModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetPositionModel _003CPositionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPositionModel _003CInteractPositionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CSpawnTickIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHasCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003COwnerPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<FurnitureTypeDescription> _003CFurnitureType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<IIdentified> _003CFurnitureId_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public SetPositionModel PositionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPositionModel_003Ek__BackingField;
			}
		}

		public IPositionModel InteractPositionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractPositionModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> SpawnTickIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnTickIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> HasCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CHasCargo_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> OwnerPublicId
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerPublicId_003Ek__BackingField;
			}
		}

		public bool LootChanged { get; set; }

		public IPrimitiveModel<FurnitureTypeDescription> FurnitureType
		{
			[CompilerGenerated]
			get
			{
				return _003CFurnitureType_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<IIdentified> FurnitureId
		{
			[CompilerGenerated]
			get
			{
				return _003CFurnitureId_003Ek__BackingField;
			}
		}

		public FurnitureLootModel(int id, FurnitureLootData data)
		{
		}
	}
}
