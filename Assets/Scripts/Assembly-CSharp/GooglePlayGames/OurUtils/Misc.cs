using System;

namespace GooglePlayGames.OurUtils
{
	public static class Misc
	{
		public static bool BuffersAreIdentical(byte[] a, byte[] b)
		{
			if (a != b)
			{
				if (a == null)
				{
					return false;
				}
				if (b == null)
				{
					return false;
				}
				int num = a.Length;
				if (num != b.Length)
				{
					return false;
				}
				int num2 = num + -1;
				if (num >= 1)
				{
					int num3 = num2;
					int num4 = 0;
					bool result;
					while (true)
					{
						int num5 = num4 + 1;
						int num6 = num3 + -1;
						bool flag = 1u <= (uint)num3;
						byte b2 = a[num4];
						byte b3 = b[num4];
						result = b2 == b3;
						if (b2 == b3)
						{
							if (!flag)
							{
								break;
							}
							num3 = num6;
							num4 = num5;
							continue;
						}
						return result;
					}
					return result;
				}
			}
			return true;
		}

		public static byte[] GetSubsetBytes(byte[] array, int offset, int length)
		{
			ArgumentOutOfRangeException ex;
			if (array != null)
			{
				string paramName;
				if (offset >= 0)
				{
					int num = array.Length;
					int num2 = num - offset;
					if (num > offset)
					{
						if (length >= 0 && num2 >= length)
						{
							if (offset != 0 || num != length)
							{
								byte[] array2 = new byte[length];
								Array.Copy(array, offset, array2, 0, length);
								return array2;
							}
							return array;
						}
						paramName = "length";
						ex = new ArgumentOutOfRangeException(paramName);
						goto IL_008f;
					}
				}
				paramName = "offset";
				ex = new ArgumentOutOfRangeException(paramName);
				goto IL_008f;
			}
			ArgumentNullException ex2 = new ArgumentNullException("array");
			ArgumentException ex3 = ex2;
			goto IL_0092;
			IL_008f:
			ex3 = ex;
			goto IL_0092;
			IL_0092:
			throw ex3;
		}

		public static T CheckNotNull<T>(T value)
		{
			__Rewind.Note("3 part(s) of this method were not recovered: runtime helper WouldBoxToNonNull not translated; Klass value used as data (%220 Load); Alloca value used as data (%231 Sub)");
			long num = __Rewind.Opaque<long>("__WouldBoxToNonNull(__klass(), __alloca())");
			if (((int)num & 1) != 0)
			{
				return value;
			}
			ArgumentNullException ex = new ArgumentNullException();
			throw ex;
		}

		public static T CheckNotNull<T>(T value, string paramName)
		{
			__Rewind.Note("3 part(s) of this method were not recovered: runtime helper WouldBoxToNonNull not translated; Klass value used as data (%227 Load); Alloca value used as data (%238 Sub)");
			long num = __Rewind.Opaque<long>("__WouldBoxToNonNull(__klass(), __alloca())");
			if (((int)num & 1) != 0)
			{
				return value;
			}
			ArgumentNullException ex = new ArgumentNullException(paramName);
			throw ex;
		}
	}
}
