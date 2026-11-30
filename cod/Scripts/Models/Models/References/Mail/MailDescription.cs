using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Mail
{
	[BinarySerializable]
	public class MailDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CIsRealm_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CExpirationTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsPurchase_003Ek__BackingField;

		public bool IsRealm
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRealm_003Ek__BackingField;
			}
		}

		public long ExpirationTime
		{
			[CompilerGenerated]
			get
			{
				return _003CExpirationTime_003Ek__BackingField;
			}
		}

		public bool IsPurchase
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPurchase_003Ek__BackingField;
			}
		}

		public MailDescription(string id, int index, bool isRealm, long expirationTime, bool isPurchase)
			: base(null, 0)
		{
		}
	}
}
