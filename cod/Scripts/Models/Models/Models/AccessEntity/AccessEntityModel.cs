using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.PositionModel;
using Models.References.Access;

namespace Models.Models.AccessEntity
{
	public class AccessEntityModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationAccessEntityDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPositionModel _003CInteractPositionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPositionModel _003CPositionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AccessStateModel _003CAccessStateModel_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public LocationAccessEntityDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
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

		public IPositionModel PositionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPositionModel_003Ek__BackingField;
			}
		}

		public AccessStateModel AccessStateModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAccessStateModel_003Ek__BackingField;
			}
		}

		public AccessEntityModel(AccessEntityData data)
		{
		}
	}
}
