using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace c.Json;

public static class JsonWrapper
{
	private static JsonWrapper Y60Le5LjHMMxJ5i9Fvo;

	public static JsonValue Parse(string jsonString)
	{
		return new JsonParser(jsonString).Parse();
	}

	public static string Serialize(object obj)
	{
		if (obj == null)
		{
			return "null";
		}
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		IList list = default(IList);
		int num2;
		StringBuilder stringBuilder = default(StringBuilder);
		if (dictionary == null)
		{
			list = obj as IList;
			int num = 7;
			num2 = num;
		}
		else
		{
			stringBuilder = new StringBuilder();
			num2 = 0;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ab0c9c71a89142dab1bfa949567faaa4 != 0)
			{
				num2 = 12;
			}
		}
		Dictionary<string, object>.Enumerator enumerator2 = default(Dictionary<string, object>.Enumerator);
		StringBuilder stringBuilder3 = default(StringBuilder);
		Dictionary<string, string> dictionary2 = default(Dictionary<string, string>);
		KeyValuePair<string, string> current3 = default(KeyValuePair<string, string>);
		KeyValuePair<string, object> current2 = default(KeyValuePair<string, object>);
		bool flag2 = default(bool);
		string text = default(string);
		bool flag = default(bool);
		StringBuilder stringBuilder2 = default(StringBuilder);
		bool flag3 = default(bool);
		while (true)
		{
			switch (num2)
			{
			case 2:
				enumerator2 = dictionary.GetEnumerator();
				num2 = 6;
				break;
			case 18:
				if (obj is float)
				{
					num2 = 19;
					break;
				}
				goto case 3;
			case 9:
			{
				stringBuilder3 = new StringBuilder();
				stringBuilder3.Append("{");
				bool flag4 = true;
				using (Dictionary<string, string>.Enumerator enumerator3 = dictionary2.GetEnumerator())
				{
					while (true)
					{
						IL_04b8:
						int num6;
						if (!enumerator3.MoveNext())
						{
							num6 = 1;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_32a0acd33c194fc19bcf3385586eaf76 == 0)
							{
								num6 = 1;
							}
						}
						else
						{
							current3 = enumerator3.Current;
							if (!flag4)
							{
								moZWRhL3p9uM0HyjqNH(stringBuilder3, ",");
								goto IL_0439;
							}
							num6 = 0;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d817f9350c03405487282710a4f1954c == 0)
							{
								num6 = 0;
							}
						}
						goto IL_040d;
						IL_0439:
						flag4 = false;
						num6 = 1;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ec852cee07534237959d31147e6e610b != 0)
						{
							num6 = 2;
						}
						goto IL_040d;
						IL_040d:
						while (true)
						{
							switch (num6)
							{
							case 2:
								stringBuilder3.Append((string?)dK1Z0eLq7UxQIjQsWbu(new string[5]
								{
									"\"",
									gOShfTkep(current3.Key),
									"\":\"",
									gOShfTkep(current3.Value),
									"\""
								}));
								num6 = 3;
								continue;
							case 3:
								goto IL_04b8;
							case 1:
								goto end_IL_04b8;
							}
							break;
						}
						goto IL_0439;
						continue;
						end_IL_04b8:
						break;
					}
				}
				goto case 5;
			}
			case 14:
			case 19:
				return obj.ToString();
			case 12:
				moZWRhL3p9uM0HyjqNH(stringBuilder, "{");
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_65c76282d53248ddb1c4ede658022c5d == 0)
				{
					num2 = 0;
				}
				break;
			case 6:
				try
				{
					while (true)
					{
						IL_029f:
						int num5;
						if (enumerator2.MoveNext())
						{
							current2 = enumerator2.Current;
							num5 = 0;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_3917a116a02d48d1875b5fd9d8d7bb3c == 0)
							{
								num5 = 0;
							}
						}
						else
						{
							num5 = 1;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_898275628a3b43838501573598b6b1fd != 0)
							{
								num5 = 2;
							}
						}
						while (true)
						{
							switch (num5)
							{
							default:
								if (!flag2)
								{
									moZWRhL3p9uM0HyjqNH(stringBuilder, ",");
								}
								flag2 = false;
								num5 = 1;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c536c577d2dd4cb8a10bc91b372b2160 == 0)
								{
									num5 = 0;
								}
								continue;
							case 1:
								moZWRhL3p9uM0HyjqNH(stringBuilder, "\"" + (string?)u3LNwLLrFQxooYHZcKY(current2.Key) + "\":");
								num5 = 3;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0da315849de54ed684f9b65d215cef82 != 0)
								{
									num5 = 2;
								}
								continue;
							case 3:
								break;
							case 2:
								goto end_IL_01c2;
							}
							stringBuilder.Append((string?)ceF2EPL0Ty4TGQGC2Nd(current2.Value));
							goto IL_029f;
							continue;
							end_IL_01c2:
							break;
						}
						break;
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
				goto case 17;
			case 3:
				if (!(obj is long))
				{
					if (!(obj is bool))
					{
						throw new ArgumentException($"Unsupported type: {obj.GetType()}");
					}
					num2 = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0d5dd75b5ee44c77aca560eb33dc532d != 0)
					{
						num2 = 10;
					}
				}
				else
				{
					num2 = 14;
				}
				break;
			case 1:
				if (text != null)
				{
					num2 = 13;
					break;
				}
				if (!(obj is int))
				{
					num2 = 4;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_833ce51a6cb04c33bf143f6377223088 == 0)
					{
						num2 = 4;
					}
					break;
				}
				goto case 14;
			case 8:
				if (!flag)
				{
					return "false";
				}
				return "true";
			case 13:
				return (string)VV7Re6Lk8OlIsyYdELi("\"", u3LNwLLrFQxooYHZcKY(text), "\"");
			case 7:
				if (list != null)
				{
					stringBuilder2 = new StringBuilder();
					stringBuilder2.Append("[");
					flag3 = true;
					num2 = 15;
					break;
				}
				dictionary2 = obj as Dictionary<string, string>;
				if (dictionary2 == null)
				{
					text = obj as string;
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9e71c73daa7044aaabfed909d2785f28 == 0)
					{
						num2 = 1;
					}
					break;
				}
				goto case 9;
			case 4:
				if (!(obj is double))
				{
					goto case 18;
				}
				goto case 14;
			case 5:
				stringBuilder3.Append("}");
				return stringBuilder3.ToString();
			case 17:
				moZWRhL3p9uM0HyjqNH(stringBuilder, "}");
				return stringBuilder.ToString();
			case 16:
				stringBuilder2.Append("]");
				num2 = 11;
				break;
			case 15:
			{
				IEnumerator enumerator = (IEnumerator)KJepqOLoS73PDyA8IAX(list);
				try
				{
					while (enumerator.MoveNext())
					{
						object current = enumerator.Current;
						int num3;
						if (!flag3)
						{
							num3 = 1;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6469278c15814696ac48335a22eea3f3 == 0)
							{
								num3 = 1;
							}
							goto IL_0556;
						}
						goto IL_0598;
						IL_0556:
						while (true)
						{
							switch (num3)
							{
							case 1:
								moZWRhL3p9uM0HyjqNH(stringBuilder2, ",");
								num3 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e9dfee1e65d042e48cbd938650e0e4a5 == 0)
								{
									num3 = 0;
								}
								continue;
							case 2:
								goto end_IL_0556;
							}
							goto IL_0598;
							continue;
							end_IL_0556:
							break;
						}
						stringBuilder2.Append((string?)ceF2EPL0Ty4TGQGC2Nd(current));
						continue;
						IL_0598:
						flag3 = false;
						num3 = 2;
						goto IL_0556;
					}
				}
				finally
				{
					IDisposable disposable = enumerator as IDisposable;
					int num4 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6469278c15814696ac48335a22eea3f3 == 0)
					{
						num4 = 0;
					}
					while (true)
					{
						switch (num4)
						{
						default:
							if (disposable == null)
							{
								break;
							}
							disposable.Dispose();
							num4 = 1;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1cf707a306354b369d4e8615759843cd != 0)
							{
								num4 = 1;
							}
							continue;
						case 1:
							break;
						}
						break;
					}
				}
				goto case 16;
			}
			case 11:
				return stringBuilder2.ToString();
			default:
				flag2 = true;
				num2 = 2;
				break;
			case 10:
				flag = (bool)obj;
				num2 = 6;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_537680a33edd4eddab2943a270917f4c == 0)
				{
					num2 = 8;
				}
				break;
			}
		}
	}

	internal static string gOShfTkep(string P_0)
	{
		if (P_0 != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 11;
			string text = default(string);
			int num2 = default(int);
			char c = default(char);
			while (true)
			{
				switch (num)
				{
				case 11:
					text = P_0;
					num = 4;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9ba120a1cd824217a1d28ab782973e99 == 0)
					{
						num = 8;
					}
					continue;
				case 4:
				case 10:
					num2++;
					goto case 9;
				case 8:
					num2 = 0;
					num = 9;
					continue;
				case 3:
					break;
				case 7:
				case 12:
					goto IL_0123;
				case 6:
					goto IL_014b;
				case 9:
					if (num2 < puM6nILeWtxlIBI07S2(text))
					{
						num = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_670e789375a6460ea74bb17ecb5fbcdb == 0)
						{
							num = 1;
						}
						continue;
					}
					return stringBuilder.ToString();
				case 5:
					if (c != '"')
					{
						if (c != '\\')
						{
							num = 7;
							continue;
						}
						stringBuilder.Append("\\\\");
						num = 4;
						continue;
					}
					stringBuilder.Append("\\\"");
					goto case 4;
				case 2:
					switch (c)
					{
					case '\t':
						break;
					case '\v':
					case '\f':
						goto IL_0123;
					case '\r':
						goto IL_014b;
					case '\n':
						goto IL_018a;
					default:
						goto IL_01ec;
					}
					stringBuilder.Append("\\t");
					goto case 4;
				default:
					{
						c = ooOFWPLPwLmKoTukbvN(text, num2);
						num = 2;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6469278c15814696ac48335a22eea3f3 == 0)
						{
							num = 0;
						}
						continue;
					}
					IL_014b:
					moZWRhL3p9uM0HyjqNH(stringBuilder, "\\r");
					goto case 4;
					IL_01ec:
					num = 5;
					continue;
					IL_018a:
					stringBuilder.Append("\\n");
					goto case 4;
					IL_0123:
					QgdFSiLV6EUuvlQVaMn(stringBuilder, c);
					num = 10;
					continue;
				}
				break;
			}
		}
		return "";
	}

	internal static bool LPpL9tLYJF81qlgsQyJ()
	{
		return Y60Le5LjHMMxJ5i9Fvo == null;
	}

	internal static JsonWrapper lJx050LfKfWnpFkVRuP()
	{
		return Y60Le5LjHMMxJ5i9Fvo;
	}

	internal static object moZWRhL3p9uM0HyjqNH(object P_0, object P_1)
	{
		return ((StringBuilder)P_0).Append((string?)P_1);
	}

	internal static object u3LNwLLrFQxooYHZcKY(object P_0)
	{
		return gOShfTkep((string)P_0);
	}

	internal static object ceF2EPL0Ty4TGQGC2Nd(object P_0)
	{
		return Serialize(P_0);
	}

	internal static object KJepqOLoS73PDyA8IAX(object P_0)
	{
		return ((IEnumerable)P_0).GetEnumerator();
	}

	internal static object dK1Z0eLq7UxQIjQsWbu(object P_0)
	{
		return string.Concat((string?[])P_0);
	}

	internal static object VV7Re6Lk8OlIsyYdELi(object P_0, object P_1, object P_2)
	{
		return (string?)P_0 + (string?)P_1 + (string?)P_2;
	}

	internal static char ooOFWPLPwLmKoTukbvN(object P_0, int P_1)
	{
		return ((string)P_0)[P_1];
	}

	internal static object QgdFSiLV6EUuvlQVaMn(object P_0, char P_1)
	{
		return ((StringBuilder)P_0).Append(P_1);
	}

	internal static int puM6nILeWtxlIBI07S2(object P_0)
	{
		return ((string)P_0).Length;
	}
}
