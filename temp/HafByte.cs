// Decompiled with JetBrains decompiler
// Type: System.Byte
// Assembly: System.Runtime, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a
// MVID: E66989D0-1796-4680-9EB4-2B1FC9F34F99
// Assembly location: /usr/lib/dotnet/packs/Microsoft.NETCore.App.Ref/10.0.16/ref/net10.0/System.Runtime.dll
// XML documentation location: /usr/lib/dotnet/packs/Microsoft.NETCore.App.Ref/10.0.16/ref/net10.0/System.Runtime.xml

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;

#nullable enable
namespace EU.CqrXs.Util;

/// <summary>Represents an 8-bit unsigned integer.</summary>
public readonly struct HalfByte : 
  IComparable,
  IComparable<byte>,
  IConvertible,
  IEquatable<byte>,
  IFormattable,
  IParsable<byte>,
  ISpanFormattable,
  ISpanParsable<byte>,
  IUtf8SpanFormattable,
  IUtf8SpanParsable<byte>,
  IAdditionOperators<byte, byte, byte>,
  IAdditiveIdentity<byte, byte>,
  IBinaryInteger<byte>,
  IBinaryNumber<byte>,
  IBitwiseOperators<byte, byte, byte>,
  IComparisonOperators<byte, byte, bool>,
  IEqualityOperators<byte, byte, bool>,
  IDecrementOperators<byte>,
  IDivisionOperators<byte, byte, byte>,
  IIncrementOperators<byte>,
  IModulusOperators<byte, byte, byte>,
  IMultiplicativeIdentity<byte, byte>,
  IMultiplyOperators<byte, byte, byte>,
  INumber<byte>,
  INumberBase<byte>,
  ISubtractionOperators<byte, byte, byte>,
  IUnaryNegationOperators<byte, byte>,
  IUnaryPlusOperators<byte, byte>,
  IShiftOperators<byte, int, byte>,
  IMinMaxValue<byte>,
  IUnsignedNumber<byte>
{
  private readonly byte _dummyPrimitive;
  /// <summary>Represents the largest possible value of a <see cref="T:System.Byte" />. This field is constant.</summary>
  public const byte MaxValue = 255 /*0xFF*/;
  /// <summary>Represents the smallest possible value of a <see cref="T:System.Byte" />. This field is constant.</summary>
  public const byte MinValue = 0;

  /// <summary>Gets the additive identity of the current type.</summary>
  static byte IAdditiveIdentity<byte, byte>.AdditiveIdentity { get; }

  /// <summary>Gets an instance of the binary type in which all bits are set.</summary>
  static byte IBinaryNumber<byte>.AllBitsSet { get; }

  /// <summary>Gets the maximum value of the current type.</summary>
  static byte IMinMaxValue<byte>.MaxValue { get; }

  /// <summary>Gets the minimum value of the current type.</summary>
  static byte IMinMaxValue<byte>.MinValue { get; }

  /// <summary>Gets the multiplicative identity of the current type.</summary>
  static byte IMultiplicativeIdentity<byte, byte>.MultiplicativeIdentity { get; }

  /// <summary>Gets the value <c>1</c> for the type.</summary>
  static byte INumberBase<byte>.One { get; }

  /// <summary>Gets the radix, or base, for the type.</summary>
  static int INumberBase<byte>.Radix { get; }

  /// <summary>Gets the value <c>0</c> for the type.</summary>
  static byte INumberBase<byte>.Zero { get; }

  /// <summary>Clamps a value to an inclusive minimum and maximum value.</summary>
  /// <param name="value">The value to clamp.</param>
  /// <param name="min">The inclusive minimum to which <paramref name="value" /> should clamp.</param>
  /// <param name="max">The inclusive maximum to which <paramref name="value" /> should clamp.</param>
  /// <returns>The result of clamping <paramref name="value" /> to the inclusive range of <paramref name="min" /> and <paramref name="max" />.</returns>
  public static byte Clamp(byte value, byte min, byte max);

  /// <summary>Compares this instance to a specified 8-bit unsigned integer and returns an indication of their relative values.</summary>
  /// <param name="value">An 8-bit unsigned integer to compare.</param>
  /// <returns>A signed integer that indicates the relative order of this instance and <paramref name="value" />.
  /// 
  /// <list type="table"><listheader><term> Return Value</term><description> Description</description></listheader><item><term> Less than zero</term><description> This instance is less than <paramref name="value" />.</description></item><item><term> Zero</term><description> This instance is equal to <paramref name="value" />.</description></item><item><term> Greater than zero</term><description> This instance is greater than <paramref name="value" />.</description></item></list></returns>
  public int CompareTo(byte value);

  /// <summary>Compares this instance to a specified object and returns an indication of their relative values.</summary>
  /// <param name="value">An object to compare, or <see langword="null" />.</param>
  /// <exception cref="T:System.ArgumentException">
  /// <paramref name="value" /> is not a <see cref="T:System.Byte" />.</exception>
  /// <returns>A signed integer that indicates the relative order of this instance and <paramref name="value" />.
  /// 
  /// <list type="table"><listheader><term> Return Value</term><description> Description</description></listheader><item><term> Less than zero</term><description> This instance is less than <paramref name="value" />.</description></item><item><term> Zero</term><description> This instance is equal to <paramref name="value" />.</description></item><item><term> Greater than zero</term><description> This instance is greater than <paramref name="value" />, or <paramref name="value" /> is <see langword="null" />.</description></item></list></returns>
  public int CompareTo(object? value);

  /// <summary>Creates an instance of the current type from a value, throwing an overflow exception for any values that fall outside the representable range of the current type.</summary>
  /// <param name="value">The value that's used to create the instance of <typeparamref name="TSelf" />.</param>
  /// <typeparam name="TOther">The type of <paramref name="value" />.</typeparam>
  /// <returns>An instance of <typeparamref name="TSelf" /> created from <paramref name="value" />.</returns>
  public static byte CreateChecked<TOther>(TOther value) where TOther : INumberBase<TOther>;

  /// <summary>Creates an instance of the current type from a value, saturating any values that fall outside the representable range of the current type.</summary>
  /// <param name="value">The value that's used to create the instance of <typeparamref name="TSelf" />.</param>
  /// <typeparam name="TOther">The type of <paramref name="value" />.</typeparam>
  /// <returns>An instance of <typeparamref name="TSelf" /> created from <paramref name="value" />, saturating if <paramref name="value" /> falls outside the representable range of <typeparamref name="TSelf" />.</returns>
  public static byte CreateSaturating<TOther>(TOther value) where TOther : INumberBase<TOther>;

  /// <summary>Creates an instance of the current type from a value, truncating any values that fall outside the representable range of the current type.</summary>
  /// <param name="value">The value that's used to create the instance of <typeparamref name="TSelf" />.</param>
  /// <typeparam name="TOther">The type of <paramref name="value" />.</typeparam>
  /// <returns>An instance of <typeparamref name="TSelf" /> created from <paramref name="value" />, truncating if <paramref name="value" /> falls outside the representable range of <typeparamref name="TSelf" />.</returns>
  public static byte CreateTruncating<TOther>(TOther value) where TOther : INumberBase<TOther>;

  /// <summary>Computes the quotient and remainder of two values.</summary>
  /// <param name="left">The value that <paramref name="right" /> divides.</param>
  /// <param name="right">The value that divides <paramref name="left" />.</param>
  /// <returns>The quotient and remainder of <paramref name="left" /> divided-by <paramref name="right" />.</returns>
  public static (byte Quotient, byte Remainder) DivRem(byte left, byte right);

  /// <summary>Returns a value indicating whether this instance and a specified <see cref="T:System.Byte" /> object represent the same value.</summary>
  /// <param name="obj">An object to compare to this instance.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="obj" /> is equal to this instance; otherwise, <see langword="false" />.</returns>
  public bool Equals(byte obj);

  /// <summary>Returns a value indicating whether this instance is equal to a specified object.</summary>
  /// <param name="obj">An object to compare with this instance, or <see langword="null" />.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="obj" /> is an instance of <see cref="T:System.Byte" /> and equals the value of this instance; otherwise, <see langword="false" />.</returns>
  public override bool Equals([NotNullWhen(true)] object? obj);

  /// <summary>Returns the hash code for this instance.</summary>
  /// <returns>A hash code for the current <see cref="T:System.Byte" />.</returns>
  public override int GetHashCode();

  /// <summary>Returns the <see cref="T:System.TypeCode" /> for value type <see cref="T:System.Byte" />.</summary>
  /// <returns>The enumerated constant, <see cref="F:System.TypeCode.Byte" />.</returns>
  public TypeCode GetTypeCode();

  /// <summary>Determines if a value represents an even integral number.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is an even integer; otherwise, <see langword="false" />.</returns>
  public static bool IsEvenInteger(byte value);

  /// <summary>Determines if a value represents an odd integral number.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is an odd integer; otherwise, <see langword="false" />.</returns>
  public static bool IsOddInteger(byte value);

  /// <summary>Determines if a value is a power of two.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is a power of two; otherwise, <see langword="false" />.</returns>
  public static bool IsPow2(byte value);

  /// <summary>Computes the number of leading zeros in a value.</summary>
  /// <param name="value">The value whose leading zeroes are to be counted.</param>
  /// <returns>The number of leading zeros in <paramref name="value" />.</returns>
  public static byte LeadingZeroCount(byte value);

  /// <summary>Computes the log2 of a value.</summary>
  /// <param name="value">The value whose log2 is to be computed.</param>
  /// <returns>The log2 of <paramref name="value" />.</returns>
  public static byte Log2(byte value);

  /// <summary>Compares two values to compute which is greater.</summary>
  /// <param name="x">The value to compare with <paramref name="y" />.</param>
  /// <param name="y">The value to compare with <paramref name="x" />.</param>
  /// <returns>
  /// <paramref name="x" /> if it is greater than <paramref name="y" />; otherwise, <paramref name="y" />.</returns>
  public static byte Max(byte x, byte y);

  /// <summary>Compares two values to compute which is lesser.</summary>
  /// <param name="x">The value to compare with <paramref name="y" />.</param>
  /// <param name="y">The value to compare with <paramref name="x" />.</param>
  /// <returns>
  /// <paramref name="x" /> if it is less than <paramref name="y" />; otherwise, <paramref name="y" />.</returns>
  public static byte Min(byte x, byte y);

  /// <summary>Parses a span of UTF-8 characters into a value.</summary>
  /// <param name="utf8Text">The span of UTF-8 characters to parse.</param>
  /// <param name="style">A bitwise combination of number styles that can be present in <paramref name="utf8Text" />.</param>
  /// <param name="provider">An object that provides culture-specific formatting information about <paramref name="utf8Text" />.</param>
  /// <returns>The result of parsing <paramref name="utf8Text" />.</returns>
  public static byte Parse(
    ReadOnlySpan<byte> utf8Text,
    NumberStyles style = NumberStyles.Integer,
    IFormatProvider? provider = null);

  /// <summary>Parses a span of UTF-8 characters into a value.</summary>
  /// <param name="utf8Text">The span of UTF-8 characters to parse.</param>
  /// <param name="provider">An object that provides culture-specific formatting information about <paramref name="utf8Text" />.</param>
  /// <returns>The result of parsing <paramref name="utf8Text" />.</returns>
  public static byte Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider);

  /// <summary>Converts the span representation of a number in a specified style and culture-specific format to its <see cref="T:System.Byte" /> equivalent.</summary>
  /// <param name="s">A span containing the characters representing the value to convert.</param>
  /// <param name="style">A bitwise combination of enumeration values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
  /// <param name="provider">An object that supplies culture-specific information about the format of <paramref name="s" />. If <paramref name="provider" /> is <see langword="null" />, the thread current culture is used.</param>
  /// <returns>A byte value that is equivalent to the number contained in <paramref name="s" />.</returns>
  public static byte Parse(ReadOnlySpan<char> s, NumberStyles style = NumberStyles.Integer, IFormatProvider? provider = null);

  /// <summary>Parses a span of characters into a value.</summary>
  /// <param name="s">The span of characters to parse.</param>
  /// <param name="provider">An object that provides culture-specific formatting information about <paramref name="s" />.</param>
  /// <returns>The result of parsing <paramref name="s" />.</returns>
  public static byte Parse(ReadOnlySpan<char> s, IFormatProvider? provider);

  /// <summary>Converts the string representation of a number to its <see cref="T:System.Byte" /> equivalent.</summary>
  /// <param name="s">A string that contains a number to convert. The string is interpreted using the <see cref="F:System.Globalization.NumberStyles.Integer" /> style.</param>
  /// <exception cref="T:System.ArgumentNullException">
  /// <paramref name="s" /> is <see langword="null" />.</exception>
  /// <exception cref="T:System.FormatException">
  /// <paramref name="s" /> is not of the correct format.</exception>
  /// <exception cref="T:System.OverflowException">
  /// <paramref name="s" /> represents a number less than <see cref="F:System.Byte.MinValue">Byte.MinValue</see> or greater than <see cref="F:System.Byte.MaxValue">Byte.MaxValue</see>.</exception>
  /// <returns>A byte value that is equivalent to the number contained in <paramref name="s" />.</returns>
  public static byte Parse(string s);

  /// <summary>Converts the string representation of a number in a specified style to its <see cref="T:System.Byte" /> equivalent.</summary>
  /// <param name="s">A string that contains a number to convert. The string is interpreted using the style specified by <paramref name="style" />.</param>
  /// <param name="style">A bitwise combination of enumeration values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
  /// <exception cref="T:System.ArgumentNullException">
  /// <paramref name="s" /> is <see langword="null" />.</exception>
  /// <exception cref="T:System.FormatException">
  /// <paramref name="s" /> is not of the correct format.</exception>
  /// <exception cref="T:System.OverflowException">
  ///        <paramref name="s" /> represents a number less than <see cref="F:System.Byte.MinValue">Byte.MinValue</see> or greater than <see cref="F:System.Byte.MaxValue">Byte.MaxValue</see>.
  /// 
  /// -or-
  /// 
  /// <paramref name="s" /> includes non-zero, fractional digits.</exception>
  /// <exception cref="T:System.ArgumentException">
  ///        <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.
  /// 
  /// -or-
  /// 
  /// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
  /// <returns>A byte value that's equivalent to the number contained in <paramref name="s" />.</returns>
  public static byte Parse(string s, NumberStyles style);

  /// <summary>Converts the string representation of a number in a specified style and culture-specific format to its <see cref="T:System.Byte" /> equivalent.</summary>
  /// <param name="s">A string that contains a number to convert. The string is interpreted using the style specified by <paramref name="style" />.</param>
  /// <param name="style">A bitwise combination of enumeration values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
  /// <param name="provider">An object that supplies culture-specific information about the format of <paramref name="s" />. If <paramref name="provider" /> is <see langword="null" />, the thread current culture is used.</param>
  /// <exception cref="T:System.ArgumentNullException">
  /// <paramref name="s" /> is <see langword="null" />.</exception>
  /// <exception cref="T:System.FormatException">
  /// <paramref name="s" /> is not of the correct format.</exception>
  /// <exception cref="T:System.OverflowException">
  ///        <paramref name="s" /> represents a number less than <see cref="F:System.Byte.MinValue">Byte.MinValue</see> or greater than <see cref="F:System.Byte.MaxValue">Byte.MaxValue</see>.
  /// 
  /// -or-
  /// 
  /// <paramref name="s" /> includes non-zero, fractional digits.</exception>
  /// <exception cref="T:System.ArgumentException">
  ///        <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.
  /// 
  /// -or-
  /// 
  /// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
  /// <returns>A byte value that is equivalent to the number contained in <paramref name="s" />.</returns>
  public static byte Parse(string s, NumberStyles style, IFormatProvider? provider);

  /// <summary>Converts the string representation of a number in a specified culture-specific format to its <see cref="T:System.Byte" /> equivalent.</summary>
  /// <param name="s">A string that contains a number to convert. The string is interpreted using the <see cref="F:System.Globalization.NumberStyles.Integer" /> style.</param>
  /// <param name="provider">An object that supplies culture-specific parsing information about <paramref name="s" />. If <paramref name="provider" /> is <see langword="null" />, the thread current culture is used.</param>
  /// <exception cref="T:System.ArgumentNullException">
  /// <paramref name="s" /> is <see langword="null" />.</exception>
  /// <exception cref="T:System.FormatException">
  /// <paramref name="s" /> is not of the correct format.</exception>
  /// <exception cref="T:System.OverflowException">
  /// <paramref name="s" /> represents a number less than <see cref="F:System.Byte.MinValue">Byte.MinValue</see> or greater than <see cref="F:System.Byte.MaxValue">Byte.MaxValue</see>.</exception>
  /// <returns>A byte value that is equivalent to the number contained in <paramref name="s" />.</returns>
  public static byte Parse(string s, IFormatProvider? provider);

  /// <summary>Computes the number of bits that are set in a value.</summary>
  /// <param name="value">The value whose set bits are to be counted.</param>
  /// <returns>The number of set bits in <paramref name="value" />.</returns>
  public static byte PopCount(byte value);

  /// <summary>Rotates a value left by a given amount.</summary>
  /// <param name="value">The value that is rotated left by <paramref name="rotateAmount" />.</param>
  /// <param name="rotateAmount">The amount by which <paramref name="value" /> is rotated left.</param>
  /// <returns>The result of rotating <paramref name="value" /> left by <paramref name="rotateAmount" />.</returns>
  public static byte RotateLeft(byte value, int rotateAmount);

  /// <summary>Rotates a value right by a given amount.</summary>
  /// <param name="value">The value that is rotated right by <paramref name="rotateAmount" />.</param>
  /// <param name="rotateAmount">The amount by which <paramref name="value" /> is rotated right.</param>
  /// <returns>The result of rotating <paramref name="value" /> right by <paramref name="rotateAmount" />.</returns>
  public static byte RotateRight(byte value, int rotateAmount);

  /// <summary>Computes the sign of a value.</summary>
  /// <param name="value">The value whose sign is to be computed.</param>
  /// <returns>A positive value if <paramref name="value" /> is positive, <see cref="P:System.Numerics.INumberBase`1.Zero" /> if <paramref name="value" /> is zero, and a negative value if <paramref name="value" /> is negative.</returns>
  public static int Sign(byte value);

  #nullable disable
  /// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToBoolean(System.IFormatProvider)" />.</summary>
  /// <param name="provider">This parameter is ignored.</param>
  /// <returns>
  /// <see langword="true" /> if the value of the current instance is not zero; otherwise, <see langword="false" />.</returns>
  bool IConvertible.ToBoolean(IFormatProvider provider);

  /// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToByte(System.IFormatProvider)" />.</summary>
  /// <param name="provider">This parameter is ignored.</param>
  /// <returns>The value of the current instance, unchanged.</returns>
  byte IConvertible.ToByte(IFormatProvider provider);

  /// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToChar(System.IFormatProvider)" />.</summary>
  /// <param name="provider">This parameter is ignored.</param>
  /// <returns>The value of the current instance, converted to a <see cref="T:System.Char" />.</returns>
  char IConvertible.ToChar(IFormatProvider provider);

  /// <summary>This conversion is not supported. Attempting to use this method throws an <see cref="T:System.InvalidCastException" />.</summary>
  /// <param name="provider">This parameter is ignored.</param>
  /// <exception cref="T:System.InvalidCastException">In all cases.</exception>
  /// <returns>This conversion is not supported. No value is returned.</returns>
  DateTime IConvertible.ToDateTime(IFormatProvider provider);

  /// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDecimal(System.IFormatProvider)" />.</summary>
  /// <param name="provider">This parameter is ignored.</param>
  /// <returns>The value of the current instance, converted to a <see cref="T:System.Decimal" />.</returns>
  Decimal IConvertible.ToDecimal(IFormatProvider provider);

  /// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToDouble(System.IFormatProvider)" />.</summary>
  /// <param name="provider">This parameter is ignored.</param>
  /// <returns>The value of the current instance, converted to a <see cref="T:System.Double" />.</returns>
  double IConvertible.ToDouble(IFormatProvider provider);

  /// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt16(System.IFormatProvider)" />.</summary>
  /// <param name="provider">This parameter is ignored.</param>
  /// <returns>The value of the current instance, converted to an <see cref="T:System.Int16" />.</returns>
  short IConvertible.ToInt16(IFormatProvider provider);

  /// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt32(System.IFormatProvider)" />.</summary>
  /// <param name="provider">This parameter is ignored.</param>
  /// <returns>The value of the current instance, converted to an <see cref="T:System.Int32" />.</returns>
  int IConvertible.ToInt32(IFormatProvider provider);

  /// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToInt64(System.IFormatProvider)" />.</summary>
  /// <param name="provider">This parameter is ignored.</param>
  /// <returns>The value of the current instance, converted to an <see cref="T:System.Int64" />.</returns>
  long IConvertible.ToInt64(IFormatProvider provider);

  /// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSByte(System.IFormatProvider)" />.</summary>
  /// <param name="provider">This parameter is ignored.</param>
  /// <returns>The value of the current instance, converted to an <see cref="T:System.SByte" />.</returns>
  sbyte IConvertible.ToSByte(IFormatProvider provider);

  /// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToSingle(System.IFormatProvider)" />.</summary>
  /// <param name="provider">This parameter is ignored.</param>
  /// <returns>The value of the current instance, converted to a <see cref="T:System.Single" />.</returns>
  float IConvertible.ToSingle(IFormatProvider provider);

  /// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToType(System.Type,System.IFormatProvider)" />.</summary>
  /// <param name="type">The type to which to convert this <see cref="T:System.Byte" /> value.</param>
  /// <param name="provider">An <see cref="T:System.IFormatProvider" /> implementation that supplies information about the format of the returned value.</param>
  /// <exception cref="T:System.ArgumentNullException">
  /// <paramref name="type" /> is <see langword="null" />.</exception>
  /// <exception cref="T:System.InvalidCastException">The requested type conversion is not supported.</exception>
  /// <returns>The value of the current instance, converted to <paramref name="type" />.</returns>
  object IConvertible.ToType(Type type, IFormatProvider provider);

  /// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt16(System.IFormatProvider)" />.</summary>
  /// <param name="provider">This parameter is ignored.</param>
  /// <returns>The value of the current instance, converted to a <see cref="T:System.UInt16" />.</returns>
  ushort IConvertible.ToUInt16(IFormatProvider provider);

  /// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt32(System.IFormatProvider)" />.</summary>
  /// <param name="provider">This parameter is ignored.</param>
  /// <returns>The value of the current instance, converted to a <see cref="T:System.UInt32" />.</returns>
  uint IConvertible.ToUInt32(IFormatProvider provider);

  /// <summary>For a description of this member, see <see cref="M:System.IConvertible.ToUInt64(System.IFormatProvider)" />.</summary>
  /// <param name="provider">This parameter is ignored.</param>
  /// <returns>The value of the current instance, converted to a <see cref="T:System.UInt64" />.</returns>
  ulong IConvertible.ToUInt64(IFormatProvider provider);

  /// <summary>Adds two values together to compute their sum.</summary>
  /// <param name="left">The value to which <paramref name="right" /> is added.</param>
  /// <param name="right">The value that's added to <paramref name="left" />.</param>
  /// <returns>The sum of <paramref name="left" /> and <paramref name="right" />.</returns>
  static byte IAdditionOperators<byte, byte, byte>.operator +(byte left, byte right);

  /// <summary>Adds two values together to compute their sum.</summary>
  /// <param name="left">The value to which <paramref name="right" /> is added.</param>
  /// <param name="right">The value that's added to <paramref name="left" />.</param>
  /// <returns>The sum of <paramref name="left" /> and <paramref name="right" />.</returns>
  static byte IAdditionOperators<byte, byte, byte>.operator checked +(byte left, byte right);

  /// <summary>Gets the number of bytes that will be written as part of <see cref="M:System.Numerics.IBinaryInteger`1.TryWriteLittleEndian(System.Span{System.Byte},System.Int32@)" />.</summary>
  /// <returns>The number of bytes that will be written as part of <see cref="M:System.Numerics.IBinaryInteger`1.TryWriteLittleEndian(System.Span{System.Byte},System.Int32@)" />.</returns>
  int IBinaryInteger<byte>.GetByteCount();

  int IBinaryInteger<byte>.GetShortestBitLength();

  /// <param name="source" />
  /// <param name="isUnsigned" />
  /// <param name="value" />
  static bool IBinaryInteger<byte>.TryReadBigEndian(
    ReadOnlySpan<byte> source,
    bool isUnsigned,
    out byte value);

  /// <param name="source" />
  /// <param name="isUnsigned" />
  /// <param name="value" />
  static bool IBinaryInteger<byte>.TryReadLittleEndian(
    ReadOnlySpan<byte> source,
    bool isUnsigned,
    out byte value);

  bool IBinaryInteger<byte>.TryWriteBigEndian(Span<byte> destination, out int bytesWritten);

  bool IBinaryInteger<byte>.TryWriteLittleEndian(Span<byte> destination, out int bytesWritten);

  /// <summary>Computes the bitwise-and of two values.</summary>
  /// <param name="left">The value to <see langword="and" /> with <paramref name="right" />.</param>
  /// <param name="right">The value to <see langword="and" /> with <paramref name="left" />.</param>
  /// <returns>The bitwise-and of <paramref name="left" /> and <paramref name="right" />.</returns>
  static byte IBitwiseOperators<byte, byte, byte>.operator &(byte left, byte right);

  /// <summary>Computes the bitwise-or of two values.</summary>
  /// <param name="left">The value to <see langword="or" /> with <paramref name="right" />.</param>
  /// <param name="right">The value to <see langword="or" /> with <paramref name="left" />.</param>
  /// <returns>The bitwise-or of <paramref name="left" /> and <paramref name="right" />.</returns>
  static byte IBitwiseOperators<byte, byte, byte>.operator |(byte left, byte right);

  /// <summary>Computes the exclusive-or of two values.</summary>
  /// <param name="left">The value to xor with <paramref name="right" />.</param>
  /// <param name="right">The value to xor with <paramref name="left" />.</param>
  /// <returns>The exclusive-or of <paramref name="left" /> and <paramref name="right" />.</returns>
  static byte IBitwiseOperators<byte, byte, byte>.operator ^(byte left, byte right);

  /// <summary>Computes the ones-complement representation of a given value.</summary>
  /// <param name="value">The value for which to compute the ones-complement.</param>
  /// <returns>The ones-complement of <paramref name="value" />.</returns>
  static byte IBitwiseOperators<byte, byte, byte>.operator ~(byte value);

  /// <summary>Compares two values to determine which is greater.</summary>
  /// <param name="left">The value to compare with <paramref name="right" />.</param>
  /// <param name="right">The value to compare with <paramref name="left" />.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="left" /> is greater than <paramref name="right" />; otherwise, <see langword="false" />.</returns>
  static bool IComparisonOperators<byte, byte, bool>.operator >(byte left, byte right);

  /// <summary>Compares two values to determine which is greater or equal.</summary>
  /// <param name="left">The value to compare with <paramref name="right" />.</param>
  /// <param name="right">The value to compare with <paramref name="left" />.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="left" /> is greater than or equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
  static bool IComparisonOperators<byte, byte, bool>.operator >=(byte left, byte right);

  /// <summary>Compares two values to determine which is less.</summary>
  /// <param name="left">The value to compare with <paramref name="right" />.</param>
  /// <param name="right">The value to compare with <paramref name="left" />.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="left" /> is less than <paramref name="right" />; otherwise, <see langword="false" />.</returns>
  static bool IComparisonOperators<byte, byte, bool>.operator <(byte left, byte right);

  /// <summary>Compares two values to determine which is less or equal.</summary>
  /// <param name="left">The value to compare with <paramref name="right" />.</param>
  /// <param name="right">The value to compare with <paramref name="left" />.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="left" /> is less than or equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
  static bool IComparisonOperators<byte, byte, bool>.operator <=(byte left, byte right);

  /// <summary>Decrements a value.</summary>
  /// <param name="value">The value to decrement.</param>
  /// <returns>The result of decrementing <paramref name="value" />.</returns>
  static byte IDecrementOperators<byte>.operator checked --(byte value);

  /// <summary>Decrements a value.</summary>
  /// <param name="value">The value to decrement.</param>
  /// <returns>The result of decrementing <paramref name="value" />.</returns>
  static byte IDecrementOperators<byte>.operator --(byte value);

  /// <summary>Divides one value by another to compute their quotient.</summary>
  /// <param name="left">The value that <paramref name="right" /> divides.</param>
  /// <param name="right">The value that divides <paramref name="left" />.</param>
  /// <returns>The quotient of <paramref name="left" /> divided by <paramref name="right" />.</returns>
  static byte IDivisionOperators<byte, byte, byte>.operator /(byte left, byte right);

  /// <summary>Compares two values to determine equality.</summary>
  /// <param name="left">The value to compare with <paramref name="right" />.</param>
  /// <param name="right">The value to compare with <paramref name="left" />.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="left" /> is equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
  static bool IEqualityOperators<byte, byte, bool>.operator ==(byte left, byte right);

  /// <summary>Compares two values to determine inequality.</summary>
  /// <param name="left">The value to compare with <paramref name="right" />.</param>
  /// <param name="right">The value to compare with <paramref name="left" />.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="left" /> is not equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
  static bool IEqualityOperators<byte, byte, bool>.operator !=(byte left, byte right);

  /// <summary>Increments a value.</summary>
  /// <param name="value">The value to increment.</param>
  /// <returns>The result of incrementing <paramref name="value" />.</returns>
  static byte IIncrementOperators<byte>.operator checked ++(byte value);

  /// <summary>Increments a value.</summary>
  /// <param name="value">The value to increment.</param>
  /// <returns>The result of incrementing <paramref name="value" />.</returns>
  static byte IIncrementOperators<byte>.operator ++(byte value);

  /// <summary>Divides two values together to compute their modulus or remainder.</summary>
  /// <param name="left">The value that <paramref name="right" /> divides.</param>
  /// <param name="right">The value that divides <paramref name="left" />.</param>
  /// <returns>The modulus or remainder of <paramref name="left" /> divided by <paramref name="right" />.</returns>
  static byte IModulusOperators<byte, byte, byte>.operator %(byte left, byte right);

  /// <summary>Multiplies two values together to compute their product.</summary>
  /// <param name="left">The value that <paramref name="right" /> multiplies.</param>
  /// <param name="right">The value that multiplies <paramref name="left" />.</param>
  /// <returns>The product of <paramref name="left" /> multiplied by <paramref name="right" />.</returns>
  static byte IMultiplyOperators<byte, byte, byte>.operator checked *(byte left, byte right);

  /// <summary>Multiplies two values together to compute their product.</summary>
  /// <param name="left">The value that <paramref name="right" /> multiplies.</param>
  /// <param name="right">The value that multiplies <paramref name="left" />.</param>
  /// <returns>The product of <paramref name="left" /> multiplied by <paramref name="right" />.</returns>
  static byte IMultiplyOperators<byte, byte, byte>.operator *(byte left, byte right);

  /// <summary>Computes the absolute of a value.</summary>
  /// <param name="value">The value for which to get its absolute.</param>
  /// <returns>The absolute of <paramref name="value" />.</returns>
  static byte INumberBase<byte>.Abs(byte value);

  /// <summary>Determines if a value is in its canonical representation.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is in its canonical representation; otherwise, <see langword="false" />.</returns>
  static bool INumberBase<byte>.IsCanonical(byte value);

  /// <summary>Determines if a value represents a complex number.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is a complex number; otherwise, <see langword="false" />.</returns>
  static bool INumberBase<byte>.IsComplexNumber(byte value);

  /// <summary>Determines if a value is finite.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is finite; otherwise, <see langword="false" />.</returns>
  static bool INumberBase<byte>.IsFinite(byte value);

  /// <summary>Determines if a value represents a pure imaginary number.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is a pure imaginary number; otherwise, <see langword="false" />.</returns>
  static bool INumberBase<byte>.IsImaginaryNumber(byte value);

  /// <summary>Determines if a value is infinite.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is infinite; otherwise, <see langword="false" />.</returns>
  static bool INumberBase<byte>.IsInfinity(byte value);

  /// <summary>Determines if a value represents an integral number.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is an integer; otherwise, <see langword="false" />.</returns>
  static bool INumberBase<byte>.IsInteger(byte value);

  /// <summary>Determines if a value is NaN.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is NaN; otherwise, <see langword="false" />.</returns>
  static bool INumberBase<byte>.IsNaN(byte value);

  /// <summary>Determines if a value is negative.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is negative; otherwise, <see langword="false" />.</returns>
  static bool INumberBase<byte>.IsNegative(byte value);

  /// <summary>Determines if a value is negative infinity.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is negative infinity; otherwise, <see langword="false" />.</returns>
  static bool INumberBase<byte>.IsNegativeInfinity(byte value);

  /// <summary>Determines if a value is normal.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is normal; otherwise, <see langword="false" />.</returns>
  static bool INumberBase<byte>.IsNormal(byte value);

  /// <summary>Determines if a value is positive.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is positive; otherwise, <see langword="false" />.</returns>
  static bool INumberBase<byte>.IsPositive(byte value);

  /// <summary>Determines if a value is positive infinity.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is positive infinity; otherwise, <see langword="false" />.</returns>
  static bool INumberBase<byte>.IsPositiveInfinity(byte value);

  /// <summary>Determines if a value represents a real number.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is a real number; otherwise, <see langword="false" />.</returns>
  static bool INumberBase<byte>.IsRealNumber(byte value);

  /// <summary>Determines if a value is subnormal.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is subnormal; otherwise, <see langword="false" />.</returns>
  static bool INumberBase<byte>.IsSubnormal(byte value);

  /// <summary>Determines if a value is zero.</summary>
  /// <param name="value">The value to be checked.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="value" /> is zero; otherwise, <see langword="false" />.</returns>
  static bool INumberBase<byte>.IsZero(byte value);

  /// <summary>Compares two values to compute which is greater.</summary>
  /// <param name="x">The value to compare with <paramref name="y" />.</param>
  /// <param name="y">The value to compare with <paramref name="x" />.</param>
  /// <returns>
  /// <paramref name="x" /> if it is greater than <paramref name="y" />; otherwise, <paramref name="y" />.</returns>
  static byte INumberBase<byte>.MaxMagnitude(byte x, byte y);

  /// <summary>Compares two values to compute which has the greater magnitude and returning the other value if an input is <c>NaN</c>.</summary>
  /// <param name="x">The value to compare with <paramref name="y" />.</param>
  /// <param name="y">The value to compare with <paramref name="x" />.</param>
  /// <returns>
  /// <paramref name="x" /> if it is greater than <paramref name="y" />; otherwise, <paramref name="y" />.</returns>
  static byte INumberBase<byte>.MaxMagnitudeNumber(byte x, byte y);

  /// <summary>Compares two values to compute which is lesser.</summary>
  /// <param name="x">The value to compare with <paramref name="y" />.</param>
  /// <param name="y">The value to compare with <paramref name="x" />.</param>
  /// <returns>
  /// <paramref name="x" /> if it is less than <paramref name="y" />; otherwise, <paramref name="y" />.</returns>
  static byte INumberBase<byte>.MinMagnitude(byte x, byte y);

  /// <summary>Compares two values to compute which has the lesser magnitude and returning the other value if an input is <c>NaN</c>.</summary>
  /// <param name="x">The value to compare with <paramref name="y" />.</param>
  /// <param name="y">The value to compare with <paramref name="x" />.</param>
  /// <returns>
  /// <paramref name="x" /> if it is less than <paramref name="y" />; otherwise, <paramref name="y" />.</returns>
  static byte INumberBase<byte>.MinMagnitudeNumber(byte x, byte y);

  /// <summary>Computes an estimate of (<paramref name="left" /> * <paramref name="right" />) + <paramref name="addend" />.</summary>
  /// <param name="left">The value to be multiplied with <paramref name="right" />.</param>
  /// <param name="right">The value to be multiplied with <paramref name="left" />.</param>
  /// <param name="addend">The value to be added to the result of <paramref name="left" /> multiplied by <paramref name="right" />.</param>
  /// <returns>An estimate of (<paramref name="left" /> * <paramref name="right" />) + <paramref name="addend" />.</returns>
  static byte INumberBase<byte>.MultiplyAddEstimate(byte left, byte right, byte addend);

  /// <param name="value" />
  /// <param name="result" />
  /// <typeparam name="TOther" />
  static bool INumberBase<byte>.TryConvertFromChecked<TOther>(TOther value, out byte result);

  /// <param name="value" />
  /// <param name="result" />
  /// <typeparam name="TOther" />
  static bool INumberBase<byte>.TryConvertFromSaturating<TOther>(TOther value, out byte result);

  /// <param name="value" />
  /// <param name="result" />
  /// <typeparam name="TOther" />
  static bool INumberBase<byte>.TryConvertFromTruncating<TOther>(TOther value, out byte result);

  /// <summary>Tries to convert an instance of the the current type to another type, throwing an overflow exception for any values that fall outside the representable range of the current type.</summary>
  /// <param name="value">The value that's used to create the instance of <typeparamref name="TOther" />.</param>
  /// <param name="result">When this method returns, contains an instance of <typeparamref name="TOther" /> converted from <paramref name="value" />.</param>
  /// <typeparam name="TOther">The type to which <paramref name="value" /> should be converted.</typeparam>
  /// <returns>
  /// <see langword="false" /> if <typeparamref name="TOther" /> is not supported; otherwise, <see langword="true" />.</returns>
  static bool INumberBase<byte>.TryConvertToChecked<TOther>(byte value, [MaybeNullWhen(false)] out TOther result);

  /// <summary>Tries to convert an instance of the the current type to another type, saturating any values that fall outside the representable range of the current type.</summary>
  /// <param name="value">The value that's used to create the instance of <typeparamref name="TOther" />.</param>
  /// <param name="result">When this method returns, contains an instance of <typeparamref name="TOther" /> converted from <paramref name="value" />.</param>
  /// <typeparam name="TOther">The type to which <paramref name="value" /> should be converted.</typeparam>
  /// <returns>
  /// <see langword="false" /> if <typeparamref name="TOther" /> is not supported; otherwise, <see langword="true" />.</returns>
  static bool INumberBase<byte>.TryConvertToSaturating<TOther>(byte value, [MaybeNullWhen(false)] out TOther result);

  /// <summary>Tries to convert an instance of the the current type to another type, truncating any values that fall outside the representable range of the current type.</summary>
  /// <param name="value">The value that's used to create the instance of <typeparamref name="TOther" />.</param>
  /// <param name="result">When this method returns, contains an instance of <typeparamref name="TOther" /> converted from <paramref name="value" />.</param>
  /// <typeparam name="TOther">The type to which <paramref name="value" /> should be converted.</typeparam>
  /// <returns>
  /// <see langword="false" /> if <typeparamref name="TOther" /> is not supported; otherwise, <see langword="true" />.</returns>
  static bool INumberBase<byte>.TryConvertToTruncating<TOther>(byte value, [MaybeNullWhen(false)] out TOther result);

  /// <summary>Copies the sign of a value to the sign of another value.</summary>
  /// <param name="value">The value whose magnitude is used in the result.</param>
  /// <param name="sign">The value whose sign is used in the result.</param>
  /// <returns>A value with the magnitude of <paramref name="value" /> and the sign of <paramref name="sign" />.</returns>
  static byte INumber<byte>.CopySign(byte value, byte sign);

  /// <summary>Compares two values to compute which is greater and returning the other value if an input is <c>NaN</c>.</summary>
  /// <param name="x">The value to compare with <paramref name="y" />.</param>
  /// <param name="y">The value to compare with <paramref name="x" />.</param>
  /// <returns>
  /// <paramref name="x" /> if it is greater than <paramref name="y" />; otherwise, <paramref name="y" />.</returns>
  static byte INumber<byte>.MaxNumber(byte x, byte y);

  /// <summary>Compares two values to compute which is lesser and returning the other value if an input is <c>NaN</c>.</summary>
  /// <param name="x">The value to compare with <paramref name="y" />.</param>
  /// <param name="y">The value to compare with <paramref name="x" />.</param>
  /// <returns>
  /// <paramref name="x" /> if it is less than <paramref name="y" />; otherwise, <paramref name="y" />.</returns>
  static byte INumber<byte>.MinNumber(byte x, byte y);

  /// <summary>Shifts a value left by a given amount.</summary>
  /// <param name="value">The value that is shifted left by <paramref name="shiftAmount" />.</param>
  /// <param name="shiftAmount">The amount by which <paramref name="value" /> is shifted left.</param>
  /// <returns>The result of shifting <paramref name="value" /> left by <paramref name="shiftAmount" />.</returns>
  static byte IShiftOperators<byte, int, byte>.operator <<(byte value, int shiftAmount);

  /// <summary>Shifts a value right by a given amount.</summary>
  /// <param name="value">The value that is shifted right by <paramref name="shiftAmount" />.</param>
  /// <param name="shiftAmount">The amount by which <paramref name="value" /> is shifted right.</param>
  /// <returns>The result of shifting <paramref name="value" /> right by <paramref name="shiftAmount" />.</returns>
  static byte IShiftOperators<byte, int, byte>.operator >>(byte value, int shiftAmount);

  /// <summary>Shifts a value right by a given amount.</summary>
  /// <param name="value">The value that is shifted right by <paramref name="shiftAmount" />.</param>
  /// <param name="shiftAmount">The amount by which <paramref name="value" /> is shifted right.</param>
  /// <returns>The result of shifting <paramref name="value" /> right by <paramref name="shiftAmount" />.</returns>
  static byte IShiftOperators<byte, int, byte>.operator >>>(byte value, int shiftAmount);

  /// <summary>Subtracts two values to compute their difference.</summary>
  /// <param name="left">The value from which <paramref name="right" /> is subtracted.</param>
  /// <param name="right">The value that's subtracted from <paramref name="left" />.</param>
  /// <returns>The value of <paramref name="right" /> subtracted from <paramref name="left" />.</returns>
  static byte ISubtractionOperators<byte, byte, byte>.operator checked -(byte left, byte right);

  /// <summary>Subtracts two values to compute their difference.</summary>
  /// <param name="left">The value from which <paramref name="right" /> is subtracted.</param>
  /// <param name="right">The value that's subtracted from <paramref name="left" />.</param>
  /// <returns>The value of <paramref name="right" /> subtracted from <paramref name="left" />.</returns>
  static byte ISubtractionOperators<byte, byte, byte>.operator -(byte left, byte right);

  /// <summary>Computes the checked unary negation of a value.</summary>
  /// <param name="value">The value for which to compute the unary negation.</param>
  /// <returns>The unary negation of <paramref name="value" />.</returns>
  static byte IUnaryNegationOperators<byte, byte>.operator checked -(byte value);

  /// <summary>Computes the unary negation of a value.</summary>
  /// <param name="value">The value for which to compute the unary negation.</param>
  /// <returns>The unary negation of <paramref name="value" />.</returns>
  static byte IUnaryNegationOperators<byte, byte>.operator -(byte value);

  /// <summary>Computes the unary plus of a value.</summary>
  /// <param name="value">The value for which to compute the unary plus.</param>
  /// <returns>The unary plus of <paramref name="value" />.</returns>
  static byte IUnaryPlusOperators<byte, byte>.operator +(byte value);

  #nullable enable
  /// <summary>Converts the value of the current <see cref="T:System.Byte" /> object to its equivalent string representation.</summary>
  /// <returns>The string representation of the value of this object, which consists of a sequence of digits that range from 0 to 9 with no leading zeroes.</returns>
  public override string ToString();

  /// <summary>Converts the numeric value of the current <see cref="T:System.Byte" /> object to its equivalent string representation using the specified culture-specific formatting information.</summary>
  /// <param name="provider">An object that supplies culture-specific formatting information.</param>
  /// <returns>The string representation of the value of this object in the format specified by the <paramref name="provider" /> parameter.</returns>
  public string ToString(IFormatProvider? provider);

  /// <summary>Converts the value of the current <see cref="T:System.Byte" /> object to its equivalent string representation using the specified format.</summary>
  /// <param name="format">A numeric format string.</param>
  /// <exception cref="T:System.FormatException">
  /// <paramref name="format" /> includes an unsupported specifier. Supported format specifiers are listed in the Remarks section.</exception>
  /// <returns>The string representation of the current <see cref="T:System.Byte" /> object, formatted as specified by the <paramref name="format" /> parameter.</returns>
  public string ToString([StringSyntax("NumericFormat")] string? format);

  /// <summary>Converts the value of the current <see cref="T:System.Byte" /> object to its equivalent string representation using the specified format and culture-specific formatting information.</summary>
  /// <param name="format">A standard or custom numeric format string.</param>
  /// <param name="provider">An object that supplies culture-specific formatting information.</param>
  /// <exception cref="T:System.FormatException">
  /// <paramref name="format" /> includes an unsupported specifier. Supported format specifiers are listed in the Remarks section.</exception>
  /// <returns>The string representation of the current <see cref="T:System.Byte" /> object, formatted as specified by the <paramref name="format" /> and <paramref name="provider" /> parameters.</returns>
  public string ToString([StringSyntax("NumericFormat")] string? format, IFormatProvider? provider);

  /// <summary>Computes the number of trailing zeros in a value.</summary>
  /// <param name="value">The value whose trailing zeroes are to be counted.</param>
  /// <returns>The number of trailing zeros in <paramref name="value" />.</returns>
  public static byte TrailingZeroCount(byte value);

  /// <summary>Tries to format the value of the current instance as UTF-8 into the provided span of bytes.</summary>
  /// <param name="utf8Destination">The span in which to write this instance's value formatted as a span of bytes.</param>
  /// <param name="bytesWritten">When this method returns, contains the number of bytes that were written in <paramref name="utf8Destination" />.</param>
  /// <param name="format">A span containing the characters that represent a standard or custom format string that defines the acceptable format for <paramref name="utf8Destination" />.</param>
  /// <param name="provider">An optional object that supplies culture-specific formatting information for <paramref name="utf8Destination" />.</param>
  /// <returns>
  /// <see langword="true" /> if the formatting was successful; otherwise, <see langword="false" />.</returns>
  public bool TryFormat(
    Span<byte> utf8Destination,
    out int bytesWritten,
    [StringSyntax("NumericFormat")] ReadOnlySpan<char> format = default (ReadOnlySpan<char>),
    IFormatProvider? provider = null);

  /// <summary>Tries to format the value of the current 8-bit unsigned integer instance into the provided span of characters.</summary>
  /// <param name="destination">The span in which to write this instance's value formatted as a span of characters.</param>
  /// <param name="charsWritten">When this method returns, the number of characters that were written in <paramref name="destination" />.</param>
  /// <param name="format">A span containing the charactes that represent a standard or custom format string that defines the acceptable format for <paramref name="destination" />.</param>
  /// <param name="provider">An optional object that supplies culture-specific formatting information for <paramref name="destination" />.</param>
  /// <returns>
  /// <see langword="true" /> if the formatting was successful; otherwise, <see langword="false" />.</returns>
  public bool TryFormat(
    Span<char> destination,
    out int charsWritten,
    [StringSyntax("NumericFormat")] ReadOnlySpan<char> format = default (ReadOnlySpan<char>),
    IFormatProvider? provider = null);

  /// <summary>Tries to convert a UTF-8 character span containing the string representation of a number to its 8-bit unsigned integer equivalent.</summary>
  /// <param name="utf8Text">A span containing the UTF-8 characters representing the number to convert.</param>
  /// <param name="result">When this method returns, contains the 8-bit unsigned integer value equivalent to the number contained in <paramref name="utf8Text" /> if the conversion succeeded, or zero if the conversion failed. This parameter is passed uninitialized; any value originally supplied in result will be overwritten.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="utf8Text" /> was converted successfully; otherwise, <see langword="false" />.</returns>
  public static bool TryParse(ReadOnlySpan<byte> utf8Text, out byte result);

  /// <summary>Tries to parse a span of UTF-8 characters into a value.</summary>
  /// <param name="utf8Text">The span of UTF-8 characters to parse.</param>
  /// <param name="style">A bitwise combination of number styles that can be present in <paramref name="utf8Text" />.</param>
  /// <param name="provider">An object that provides culture-specific formatting information about <paramref name="utf8Text" />.</param>
  /// <param name="result">On return, contains the result of successfully parsing <paramref name="utf8Text" /> or an undefined value on failure.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="utf8Text" /> was successfully parsed; otherwise, <see langword="false" />.</returns>
  public static bool TryParse(
    ReadOnlySpan<byte> utf8Text,
    NumberStyles style,
    IFormatProvider? provider,
    out byte result);

  /// <summary>Tries to parse a span of UTF-8 characters into a value.</summary>
  /// <param name="utf8Text">The span of UTF-8 characters to parse.</param>
  /// <param name="provider">An object that provides culture-specific formatting information about <paramref name="utf8Text" />.</param>
  /// <param name="result">On return, contains the result of successfully parsing <paramref name="utf8Text" /> or an undefined value on failure.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="utf8Text" /> was successfully parsed; otherwise, <see langword="false" />.</returns>
  public static bool TryParse(
    ReadOnlySpan<byte> utf8Text,
    IFormatProvider? provider,
    out byte result);

  /// <summary>Tries to convert the span representation of a number to its <see cref="T:System.Byte" /> equivalent, and returns a value that indicates whether the conversion succeeded.</summary>
  /// <param name="s">A span containing the characters representing the number to convert.</param>
  /// <param name="result">When this method returns, contains the <see cref="T:System.Byte" /> value equivalent to the number contained in <paramref name="s" /> if the conversion succeeded, or zero if the conversion failed. This parameter is passed uninitialized; any value originally supplied in <paramref name="result" /> will be overwritten.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
  public static bool TryParse(ReadOnlySpan<char> s, out byte result);

  /// <summary>Converts the span representation of a number in a specified style and culture-specific format to its <see cref="T:System.Byte" /> equivalent. A return value indicates whether the conversion succeeded or failed.</summary>
  /// <param name="s">A span containing the characters representing the number to convert. The span is interpreted using the <see cref="F:System.Globalization.NumberStyles.Integer" /> style.</param>
  /// <param name="style">A bitwise combination of enumeration values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
  /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />. If <paramref name="provider" /> is <see langword="null" />, the thread current culture is used.</param>
  /// <param name="result">When this method returns, contains the 8-bit unsigned integer value equivalent to the number contained in <paramref name="s" /> if the conversion succeeded, or zero if the conversion failed. The conversion fails if the <paramref name="s" /> parameter is <see langword="null" /> or <see cref="F:System.String.Empty" />, is not of the correct format, or represents a number less than <see cref="F:System.Byte.MinValue">Byte.MinValue</see> or greater than <see cref="F:System.Byte.MaxValue">Byte.MaxValue</see>. This parameter is passed uninitialized; any value originally supplied in <paramref name="result" /> will be overwritten.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
  public static bool TryParse(
    ReadOnlySpan<char> s,
    NumberStyles style,
    IFormatProvider? provider,
    out byte result);

  /// <summary>Tries to parse a span of characters into a value.</summary>
  /// <param name="s">The span of characters to parse.</param>
  /// <param name="provider">An object that provides culture-specific formatting information about <paramref name="s" />.</param>
  /// <param name="result">When this method returns, contains the result of successfully parsing <paramref name="s" />, or an undefined value on failure.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="s" /> was successfully parsed; otherwise, <see langword="false" />.</returns>
  public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out byte result);

  /// <summary>Tries to convert the string representation of a number to its <see cref="T:System.Byte" /> equivalent, and returns a value that indicates whether the conversion succeeded.</summary>
  /// <param name="s">A string that contains a number to convert.</param>
  /// <param name="result">When this method returns, contains the <see cref="T:System.Byte" /> value equivalent to the number contained in <paramref name="s" /> if the conversion succeeded, or zero if the conversion failed. This parameter is passed uninitialized; any value originally supplied in <paramref name="result" /> will be overwritten.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
  public static bool TryParse([NotNullWhen(true)] string? s, out byte result);

  /// <summary>Converts the string representation of a number in a specified style and culture-specific format to its <see cref="T:System.Byte" /> equivalent. A return value indicates whether the conversion succeeded or failed.</summary>
  /// <param name="s">A string containing a number to convert. The string is interpreted using the style specified by <paramref name="style" />.</param>
  /// <param name="style">A bitwise combination of enumeration values that indicates the style elements that can be present in <paramref name="s" />. A typical value to specify is <see cref="F:System.Globalization.NumberStyles.Integer" />.</param>
  /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="s" />. If <paramref name="provider" /> is <see langword="null" />, the thread current culture is used.</param>
  /// <param name="result">When this method returns, contains the 8-bit unsigned integer value equivalent to the number contained in <paramref name="s" /> if the conversion succeeded, or zero if the conversion failed. The conversion fails if the <paramref name="s" /> parameter is <see langword="null" /> or <see cref="F:System.String.Empty" />, is not of the correct format, or represents a number less than <see cref="F:System.Byte.MinValue">Byte.MinValue</see> or greater than <see cref="F:System.Byte.MaxValue">Byte.MaxValue</see>. This parameter is passed uninitialized; any value originally supplied in <paramref name="result" /> will be overwritten.</param>
  /// <exception cref="T:System.ArgumentException">
  ///        <paramref name="style" /> is not a <see cref="T:System.Globalization.NumberStyles" /> value.
  /// 
  /// -or-
  /// 
  /// <paramref name="style" /> is not a combination of <see cref="F:System.Globalization.NumberStyles.AllowHexSpecifier" /> and <see cref="F:System.Globalization.NumberStyles.HexNumber" /> values.</exception>
  /// <returns>
  /// <see langword="true" /> if <paramref name="s" /> was converted successfully; otherwise, <see langword="false" />.</returns>
  public static bool TryParse(
    [NotNullWhen(true)] string? s,
    NumberStyles style,
    IFormatProvider? provider,
    out byte result);

  /// <summary>Tries to parse a string into a value.</summary>
  /// <param name="s">The string to parse.</param>
  /// <param name="provider">An object that provides culture-specific formatting information about <paramref name="s" />.</param>
  /// <param name="result">When this method returns, contains the result of successfully parsing <paramref name="s" /> or an undefined value on failure.</param>
  /// <returns>
  /// <see langword="true" /> if <paramref name="s" /> was successfully parsed; otherwise, <see langword="false" />.</returns>
  public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out byte result);
}

