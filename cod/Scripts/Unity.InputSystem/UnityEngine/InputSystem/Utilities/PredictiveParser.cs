using System;

namespace UnityEngine.InputSystem.Utilities
{
	internal struct PredictiveParser
	{
		private int m_Position;

		public void ExpectSingleChar(ReadOnlySpan<char> str, char c)
		{
		}

		public int ExpectInt(ReadOnlySpan<char> str)
		{
			return 0;
		}

		public ReadOnlySpan<char> ExpectString(ReadOnlySpan<char> str)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<char>);
		}

		public bool AcceptSingleChar(ReadOnlySpan<char> str, char c)
		{
			return false;
		}

		public bool AcceptString(ReadOnlySpan<char> input, out ReadOnlySpan<char> output)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			output = default(ReadOnlySpan<char>);
			return false;
		}

		public void AcceptInt(ReadOnlySpan<char> str)
		{
		}
	}
}
