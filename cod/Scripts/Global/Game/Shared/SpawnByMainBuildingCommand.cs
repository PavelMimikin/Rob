using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.FirstAidCabinet;

namespace Game.Shared
{
	public class SpawnByMainBuildingCommand : ReviveCommand, IEquatable<SpawnByMainBuildingCommand>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public FirstAidCabinetSlotDescription FirstAidCabinetSlot { get; set; }

		public SpawnByMainBuildingCommand(FirstAidCabinetSlotDescription FirstAidCabinetSlot)
			: base(null)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(SpawnByMainBuildingCommand left, SpawnByMainBuildingCommand right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(SpawnByMainBuildingCommand left, SpawnByMainBuildingCommand right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public sealed override bool Equals(ReviveCommand other)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(SpawnByMainBuildingCommand other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SpawnByMainBuildingCommand([System.Runtime.CompilerServices.Nullable(1)] SpawnByMainBuildingCommand original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out FirstAidCabinetSlotDescription FirstAidCabinetSlot)
		{
			FirstAidCabinetSlot = null;
		}
	}
}
