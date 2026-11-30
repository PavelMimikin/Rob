using System.Security.Cryptography;

namespace Models.Utils.SerializeReferences
{
	public static class ReferencesHash
	{
		private static readonly HashAlgorithm _md5;

		public static string Compute(byte[] bytes)
		{
			return null;
		}

		public static bool Check(string hash, byte[] bytes)
		{
			return false;
		}
	}
}
