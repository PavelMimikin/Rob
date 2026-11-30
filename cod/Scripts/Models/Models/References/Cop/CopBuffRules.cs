using Models.Models.PrimitiveModel;

namespace Models.References.Cop
{
	public static class CopBuffRules
	{
		public static bool HasBuff(IPrimitiveModel<long> model, long now)
		{
			return false;
		}

		public static bool IsEndless(IPrimitiveModel<long> model)
		{
			return false;
		}

		public static void SetEndless(IPrimitiveModel<long> model)
		{
		}

		public static void SetSirenBuffTemporary(IPrimitiveModel<long> model, long now)
		{
		}

		public static void SetCryBuffTemporary(IPrimitiveModel<long> model, long now)
		{
		}

		public static void SetReinforcementBuffTemporary(IPrimitiveModel<long> model, long now)
		{
		}

		public static void StopBuff(IPrimitiveModel<long> model)
		{
		}
	}
}
