using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using iJGS0KSKPRob5vBdXYQ;
using kmDVaHMryI7Iud0MWO7;

namespace c.Json;

public class JsonParser
{
	private readonly string Abil2ACRC;

	private int CGhH8nb4e;

	internal static JsonParser q0XUZ6LwNh6bFLVoPfw;

	public JsonParser(string json)
	{
		jrtxoAM3Ka8sl6FpDcw.VABMchanGb();
		XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
		base._002Ector();
		if (json == null)
		{
			throw new ArgumentNullException("json");
		}
		Abil2ACRC = json;
		int num = 1;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_65c76282d53248ddb1c4ede658022c5d != 0)
		{
			num = 1;
		}
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 1:
				CGhH8nb4e = 0;
				num = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_08155fd7a61e4e32942ac779c904a78e == 0)
				{
					num = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	public JsonValue Parse()
	{
		xjravyL28();
		if (CGhH8nb4e >= NUZnjPLdTv8u1QfPOxE(Abil2ACRC))
		{
			throw new JsonException("Empty JSON string");
		}
		JsonValue result = XfBFYw5TU();
		xjravyL28();
		if (CGhH8nb4e < NUZnjPLdTv8u1QfPOxE(Abil2ACRC))
		{
			throw new JsonException((string)yOwGsnLEOqn0e02Kc8v("Unexpected characters after JSON value at position ", CGhH8nb4e.ToString()));
		}
		return result;
	}

	private JsonValue XfBFYw5TU()
	{
		int num = 3;
		char c = default(char);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 6:
					return mypvYNVwK();
				case 2:
					if (CGhH8nb4e < Abil2ACRC.Length)
					{
						c = Abil2ACRC[CGhH8nb4e];
						if ((uint)c <= 102u)
						{
							if (c != '"')
							{
								num = 5;
								break;
							}
							return Yvu77opH8();
						}
						goto case 7;
					}
					goto default;
				case 7:
					switch (c)
					{
					default:
						num2 = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6b3ba37cba8045438cc96cce21fb6d4b != 0)
						{
							num2 = 1;
						}
						continue;
					case 't':
						break;
					case 'n':
						return L4rsAr9jh();
					}
					goto IL_015d;
				case 1:
					if (c == '{')
					{
						return Vw1bG1PdA();
					}
					goto IL_016b;
				case 4:
					if (c != '-')
					{
						throw new JsonException((string)ugtOFOLyNapVfxKLbAi("Unexpected character '", c.ToString(), "' at position ", CGhH8nb4e.ToString()));
					}
					num2 = 6;
					continue;
				case 5:
					if (c != '[')
					{
						if (c == 'f')
						{
							goto IL_015d;
						}
						goto IL_016b;
					}
					return KevcmB6Wr();
				default:
					throw new JsonException("Unexpected end of JSON");
				case 3:
					{
						xjravyL28();
						num = 2;
						break;
					}
					IL_015d:
					return Ewf95ClhS();
					IL_016b:
					if (!yFotvmLCAsCpREoMqNn(c))
					{
						num2 = 4;
						continue;
					}
					goto case 6;
				}
				break;
			}
		}
	}

	private JsonValue Vw1bG1PdA()
	{
		Dictionary<string, JsonValue> dictionary = new Dictionary<string, JsonValue>();
		CGhH8nb4e++;
		int num = 4;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_07570a67f7c34657baabba61a1113d08 != 0)
		{
			num = 9;
		}
		string key = default(string);
		JsonValue value = default(JsonValue);
		while (true)
		{
			switch (num)
			{
			case 7:
				throw new JsonException("Expected string key at position " + CGhH8nb4e);
			case 9:
				xjravyL28();
				num = 5;
				break;
			case 5:
				if (CGhH8nb4e >= Abil2ACRC.Length)
				{
					goto default;
				}
				goto case 13;
			case 12:
				xjravyL28();
				if (CGhH8nb4e >= Abil2ACRC.Length)
				{
					throw new JsonException("Unterminated object: missing '}'");
				}
				if (Abil2ACRC[CGhH8nb4e] == '}')
				{
					num = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bd1f64f8640b43beb7d8bb55f24da443 == 0)
					{
						num = 1;
					}
					break;
				}
				if (Abil2ACRC[CGhH8nb4e] != ',')
				{
					throw new JsonException("Expected ',' or '}' at position " + CGhH8nb4e);
				}
				CGhH8nb4e++;
				num = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c536c577d2dd4cb8a10bc91b372b2160 == 0)
				{
					num = 0;
				}
				break;
			case 8:
				throw new JsonException((string)yOwGsnLEOqn0e02Kc8v("Expected ':' after key at position ", CGhH8nb4e.ToString()));
			case 2:
				return new JsonValue(dictionary);
			case 3:
				xjravyL28();
				num = 4;
				break;
			default:
				if (CGhH8nb4e >= Abil2ACRC.Length)
				{
					goto case 2;
				}
				xjravyL28();
				num = 5;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_537680a33edd4eddab2943a270917f4c == 0)
				{
					num = 10;
				}
				break;
			case 10:
				if (CGhH8nb4e < Abil2ACRC.Length)
				{
					if (WNdNIbLxwgTemHd9vmC(Abil2ACRC, CGhH8nb4e) == '"')
					{
						key = (string)yUC8sILhKot7oH8VFHW(Yvu77opH8());
						num = 3;
					}
					else
					{
						num = 7;
					}
					break;
				}
				goto case 7;
			case 4:
				if (CGhH8nb4e < NUZnjPLdTv8u1QfPOxE(Abil2ACRC))
				{
					num = 11;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_7bbd988598524750a3ec0c2b83687b12 == 0)
					{
						num = 7;
					}
					break;
				}
				goto case 8;
			case 1:
				CGhH8nb4e++;
				num = 2;
				break;
			case 6:
				dictionary[key] = value;
				num = 12;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ae02cb81ab734f7ca8b53c8d3c38b40a == 0)
				{
					num = 5;
				}
				break;
			case 13:
				if (Abil2ACRC[CGhH8nb4e] == '}')
				{
					CGhH8nb4e++;
					return new JsonValue(dictionary);
				}
				goto default;
			case 11:
				if (WNdNIbLxwgTemHd9vmC(Abil2ACRC, CGhH8nb4e) == ':')
				{
					CGhH8nb4e++;
					value = XfBFYw5TU();
					num = 6;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_097f6095eb29451384d9f57394f0cbbe == 0)
					{
						num = 5;
					}
				}
				else
				{
					num = 8;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e75b364a9cc84cb6bf86157be33c465a != 0)
					{
						num = 7;
					}
				}
				break;
			}
		}
	}

	private JsonValue KevcmB6Wr()
	{
		List<JsonValue> list = new List<JsonValue>();
		CGhH8nb4e++;
		int num = 4;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a2037e2ddb464e04b1af571f46b721d9 == 0)
		{
			num = 0;
		}
		while (true)
		{
			switch (num)
			{
			case 7:
				CGhH8nb4e++;
				num = 8;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8c04cc63d6fa45c09808165618d470e4 == 0)
				{
					num = 7;
				}
				break;
			case 2:
				throw new JsonException("Unterminated array: missing ']'");
			case 1:
				throw new JsonException("Expected ',' or ']' at position " + CGhH8nb4e);
			case 6:
				return new JsonValue(list);
			case 8:
				return new JsonValue(list);
			case 4:
				xjravyL28();
				num = 5;
				break;
			default:
				CGhH8nb4e++;
				num = 6;
				break;
			case 3:
				xjravyL28();
				if (CGhH8nb4e < Abil2ACRC.Length)
				{
					if (Abil2ACRC[CGhH8nb4e] == ']')
					{
						num = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c32a655dd7a34285baf6ce7f51b46e3a != 0)
						{
							num = 0;
						}
						break;
					}
					if (WNdNIbLxwgTemHd9vmC(Abil2ACRC, CGhH8nb4e) == ',')
					{
						CGhH8nb4e++;
						goto IL_0204;
					}
					num = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_82dddd709066400abe03a0b02fec5ef8 == 0)
					{
						num = 1;
					}
					break;
				}
				num = 2;
				break;
			case 5:
				{
					if (CGhH8nb4e >= NUZnjPLdTv8u1QfPOxE(Abil2ACRC) || Abil2ACRC[CGhH8nb4e] != ']')
					{
						goto IL_0204;
					}
					num = 7;
					break;
				}
				IL_0204:
				if (CGhH8nb4e < Abil2ACRC.Length)
				{
					JsonValue item = XfBFYw5TU();
					list.Add(item);
					num = 3;
					break;
				}
				goto case 6;
			}
		}
	}

	private JsonValue Yvu77opH8()
	{
		StringBuilder stringBuilder = new StringBuilder();
		CGhH8nb4e++;
		int num = 10;
		char c = default(char);
		string text = default(string);
		while (true)
		{
			int num2;
			switch (num)
			{
			case 10:
			case 18:
				if (CGhH8nb4e >= NUZnjPLdTv8u1QfPOxE(Abil2ACRC))
				{
					throw new JsonException("Unterminated string: missing closing quote");
				}
				goto case 14;
			case 7:
				CGhH8nb4e += 4;
				num = 22;
				break;
			case 15:
				throw new JsonException("Unterminated string: incomplete unicode escape");
			case 25:
				if (CGhH8nb4e >= NUZnjPLdTv8u1QfPOxE(Abil2ACRC))
				{
					num = 8;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1b545b0536674949bc041176e5c8d7eb == 0)
					{
						num = 7;
					}
				}
				else
				{
					c = WNdNIbLxwgTemHd9vmC(Abil2ACRC, CGhH8nb4e);
					num = 24;
				}
				break;
			case 1:
			case 2:
			case 4:
			case 5:
			case 22:
				CGhH8nb4e++;
				num = 4;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ccacbe0f81a74df5bf33a4f0778d6d7b == 0)
				{
					num = 18;
				}
				break;
			case 21:
				dW0hRALFTmaXBisg3KL(stringBuilder, '\f');
				num = 4;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e75b364a9cc84cb6bf86157be33c465a != 0)
				{
					num = 4;
				}
				break;
			case 23:
				switch (c)
				{
				case 'n':
					goto IL_02c3;
				case 't':
					goto IL_02fa;
				case 'r':
					goto IL_03fb;
				case 's':
					goto IL_0426;
				case 'u':
					goto IL_045c;
				}
				num = 19;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_88f932ab9ad24188be3507a0e0e22289 == 0)
				{
					num = 3;
				}
				break;
			case 9:
				dW0hRALFTmaXBisg3KL(stringBuilder, (char)FyL6T6LbIk1AK3FmmNZ(text, NumberStyles.HexNumber));
				num = 7;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_99ce07bc493449f0b310f60ae7f79e04 == 0)
				{
					num = 3;
				}
				break;
			case 20:
				if ((uint)c <= 102u)
				{
					if (c != 'b')
					{
						if (c == 'f')
						{
							goto case 21;
						}
						goto IL_0426;
					}
					stringBuilder.Append('\b');
					num = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a995d4a8af804d3bb6e94cbf8f5e7cc3 == 0)
					{
						num = 1;
					}
					break;
				}
				num = 23;
				break;
			case 11:
				CGhH8nb4e++;
				return new JsonValue(stringBuilder.ToString());
			case 14:
				c = Abil2ACRC[CGhH8nb4e];
				if (c != '"')
				{
					if (c == '\\')
					{
						num = 3;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d817f9350c03405487282710a4f1954c == 0)
						{
							num = 12;
						}
						break;
					}
					dW0hRALFTmaXBisg3KL(stringBuilder, c);
					goto case 1;
				}
				num = 11;
				break;
			case 16:
				goto IL_03fb;
			case 24:
				if ((uint)c > 92u)
				{
					goto case 20;
				}
				if (c != '"')
				{
					if (c != '/')
					{
						num = 11;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ccacbe0f81a74df5bf33a4f0778d6d7b == 0)
						{
							num = 13;
						}
						break;
					}
					goto case 17;
				}
				goto case 3;
			default:
				goto IL_0426;
			case 8:
				throw new JsonException("Unterminated string: escape sequence incomplete");
			case 13:
				if (c != '\\')
				{
					num = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4e5b2f2d2a2647f08b802ae3025c54f8 != 0)
					{
						num = 0;
					}
					break;
				}
				goto case 6;
			case 17:
				stringBuilder.Append('/');
				goto case 1;
			case 12:
				CGhH8nb4e++;
				num2 = 25;
				goto IL_000c;
			case 6:
				stringBuilder.Append('\\');
				goto case 1;
			case 3:
				{
					stringBuilder.Append('"');
					num2 = 2;
					goto IL_000c;
				}
				IL_045c:
				if (CGhH8nb4e + 4 < NUZnjPLdTv8u1QfPOxE(Abil2ACRC))
				{
					text = Abil2ACRC.Substring(CGhH8nb4e + 1, 4);
					num = 9;
					break;
				}
				goto case 15;
				IL_0426:
				throw new JsonException("Invalid escape sequence '\\" + c + "' at position " + CGhH8nb4e);
				IL_03fb:
				dW0hRALFTmaXBisg3KL(stringBuilder, '\r');
				goto case 1;
				IL_02fa:
				dW0hRALFTmaXBisg3KL(stringBuilder, '\t');
				num = 3;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d5c0c5558c4d4d00a5ee55f1fa092a8f != 0)
				{
					num = 5;
				}
				break;
				IL_000c:
				num = num2;
				break;
				IL_02c3:
				stringBuilder.Append('\n');
				goto case 1;
			}
		}
	}

	private JsonValue mypvYNVwK()
	{
		int num = 1;
		int num2 = num;
		string text = default(string);
		int cGhH8nb4e = default(int);
		while (true)
		{
			switch (num2)
			{
			case 5:
				CGhH8nb4e++;
				goto default;
			case 7:
				if (Abil2ACRC[CGhH8nb4e] == '+')
				{
					goto case 5;
				}
				goto IL_01ac;
			default:
				if (CGhH8nb4e < NUZnjPLdTv8u1QfPOxE(Abil2ACRC))
				{
					num2 = 2;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d105e99737da43778cb5a2490a8aa075 != 0)
					{
						num2 = 1;
					}
					break;
				}
				goto IL_01ac;
			case 2:
				if (!char.IsDigit(Abil2ACRC[CGhH8nb4e]) && WNdNIbLxwgTemHd9vmC(Abil2ACRC, CGhH8nb4e) != '-' && Abil2ACRC[CGhH8nb4e] != '.')
				{
					num2 = 6;
					break;
				}
				goto case 5;
			case 3:
				return new JsonValue(OWM9PIL7kRJnJDilaGN(text, CultureInfo.InvariantCulture));
			case 1:
				cGhH8nb4e = CGhH8nb4e;
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d105e99737da43778cb5a2490a8aa075 != 0)
				{
					num2 = 0;
				}
				break;
			case 6:
				if (Abil2ACRC[CGhH8nb4e] != 'e')
				{
					num2 = 4;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_81c45de01cdf4248b3316a1b18e0a4cd != 0)
					{
						num2 = 2;
					}
					break;
				}
				goto case 5;
			case 4:
				{
					if (Abil2ACRC[CGhH8nb4e] != 'E')
					{
						num2 = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1b545b0536674949bc041176e5c8d7eb != 0)
						{
							num2 = 7;
						}
						break;
					}
					goto case 5;
				}
				IL_01ac:
				text = Abil2ACRC.Substring(cGhH8nb4e, CGhH8nb4e - cGhH8nb4e);
				if (!IFqAUcLce92tGL1OXa2(text, ".") && !IFqAUcLce92tGL1OXa2(text, "e"))
				{
					if (text.Contains("E"))
					{
						num2 = 3;
						break;
					}
					return new JsonValue(rGLF6wLvRWJw1nekgAt(text));
				}
				goto case 3;
			}
		}
	}

	private JsonValue Ewf95ClhS()
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			case 1:
				if (!(Abil2ACRC.Substring(CGhH8nb4e, 4) == "true"))
				{
					if (!(Abil2ACRC.Substring(CGhH8nb4e, 5) == "false"))
					{
						throw new JsonException("Expected 'true' or 'false' at position " + CGhH8nb4e);
					}
					num2 = 2;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_7eea5fea1c65484982e26d7f6a0ceb69 == 0)
					{
						num2 = 1;
					}
				}
				else
				{
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_fa696acb46434152bc843d7fd4ea66e4 != 0)
					{
						num2 = 0;
					}
				}
				break;
			case 2:
				CGhH8nb4e += 5;
				return new JsonValue(false);
			default:
				CGhH8nb4e += 4;
				return new JsonValue(true);
			}
		}
	}

	private JsonValue L4rsAr9jh()
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				CGhH8nb4e += 4;
				return new JsonValue(null);
			case 1:
				if (vtinKLLsrP5V1YVq0kR(Fp8ImpL9IqaarCmPXMO(Abil2ACRC, CGhH8nb4e, 4), "null"))
				{
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4cff63ae82de48288c4cb1d60d5cdf5f == 0)
					{
						num2 = 0;
					}
					break;
				}
				throw new JsonException((string)yOwGsnLEOqn0e02Kc8v("Expected 'null' at position ", CGhH8nb4e.ToString()));
			}
		}
	}

	private void xjravyL28()
	{
		switch (2)
		{
		default:
			if (!char.IsWhiteSpace(Abil2ACRC[CGhH8nb4e]))
			{
				break;
			}
			goto case 1;
		case 2:
			if (CGhH8nb4e >= Abil2ACRC.Length)
			{
				break;
			}
			goto default;
		case 1:
			CGhH8nb4e++;
			goto case 2;
		}
	}

	internal static bool jar9fdLWgYBT7Ifrau1()
	{
		return q0XUZ6LwNh6bFLVoPfw == null;
	}

	internal static JsonParser GGBkjcLDrypivPj7uKS()
	{
		return q0XUZ6LwNh6bFLVoPfw;
	}

	internal static int NUZnjPLdTv8u1QfPOxE(object P_0)
	{
		return ((string)P_0).Length;
	}

	internal static object yOwGsnLEOqn0e02Kc8v(object P_0, object P_1)
	{
		return (string?)P_0 + (string?)P_1;
	}

	internal static bool yFotvmLCAsCpREoMqNn(char P_0)
	{
		return char.IsDigit(P_0);
	}

	internal static object ugtOFOLyNapVfxKLbAi(object P_0, object P_1, object P_2, object P_3)
	{
		return (string?)P_0 + (string?)P_1 + (string?)P_2 + (string?)P_3;
	}

	internal static char WNdNIbLxwgTemHd9vmC(object P_0, int P_1)
	{
		return ((string)P_0)[P_1];
	}

	internal static object yUC8sILhKot7oH8VFHW(object P_0)
	{
		return ((JsonValue)P_0).StringValue;
	}

	internal static object dW0hRALFTmaXBisg3KL(object P_0, char P_1)
	{
		return ((StringBuilder)P_0).Append(P_1);
	}

	internal static int FyL6T6LbIk1AK3FmmNZ(object P_0, NumberStyles P_1)
	{
		return int.Parse((string)P_0, P_1);
	}

	internal static bool IFqAUcLce92tGL1OXa2(object P_0, object P_1)
	{
		return ((string)P_0).Contains((string)P_1);
	}

	internal static double OWM9PIL7kRJnJDilaGN(object P_0, object P_1)
	{
		return double.Parse((string)P_0, (IFormatProvider?)P_1);
	}

	internal static int rGLF6wLvRWJw1nekgAt(object P_0)
	{
		return int.Parse((string)P_0);
	}

	internal static object Fp8ImpL9IqaarCmPXMO(object P_0, int P_1, int P_2)
	{
		return ((string)P_0).Substring(P_1, P_2);
	}

	internal static bool vtinKLLsrP5V1YVq0kR(object P_0, object P_1)
	{
		return (string?)P_0 == (string?)P_1;
	}
}
