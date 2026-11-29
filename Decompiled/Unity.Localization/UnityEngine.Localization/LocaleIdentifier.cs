using System;
using System.Globalization;

namespace UnityEngine.Localization;

[Serializable]
public struct LocaleIdentifier : IEquatable<LocaleIdentifier>, IComparable<LocaleIdentifier>
{
	[SerializeField]
	private string m_Code = null;

	private CultureInfo m_CultureInfo = null;

	public string Code => null;

	public CultureInfo CultureInfo => null;

	public LocaleIdentifier(string code)
	{
	}

	public LocaleIdentifier(CultureInfo culture)
	{
	}

	public LocaleIdentifier(SystemLanguage systemLanguage)
	{
	}

	public static implicit operator LocaleIdentifier(string code)
	{
		return default;
	}

	public static implicit operator LocaleIdentifier(CultureInfo culture)
	{
		return default;
	}

	public static implicit operator LocaleIdentifier(SystemLanguage systemLanguage)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(LocaleIdentifier other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public int CompareTo(LocaleIdentifier other)
	{
		return 0;
	}

	public static bool operator ==(LocaleIdentifier l1, LocaleIdentifier l2)
	{
		return false;
	}

	public static bool operator !=(LocaleIdentifier l1, LocaleIdentifier l2)
	{
		return false;
	}
}
