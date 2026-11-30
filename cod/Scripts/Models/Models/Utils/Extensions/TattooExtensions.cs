using Models.Models.Tattoos;
using Models.References.Tattoo;

namespace Models.Utils.Extensions
{
	public static class TattooExtensions
	{
		public static bool TryGetNextTattooToUnlock(TattoosModel tattoosModel, out TattooDescription nextTattooDescription, out int nextGradeIndex)
		{
			nextTattooDescription = null;
			nextGradeIndex = default(int);
			return false;
		}

		private static bool IsTattooAvailableToUnlock(TattoosModel tattoosModel, TattooDescription tattooDescription, out int nextGradeIndex)
		{
			nextGradeIndex = default(int);
			return false;
		}

		public static int GetGradeIndexOrDefault(this TattoosModel model, TattooDescription tattooDescription)
		{
			return 0;
		}
	}
}
