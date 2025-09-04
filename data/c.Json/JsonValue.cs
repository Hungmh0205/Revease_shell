using System;
using System.Collections.Generic;
using iJGS0KSKPRob5vBdXYQ;
using kmDVaHMryI7Iud0MWO7;

namespace c.Json;

public class JsonValue
{
	private readonly object cxx6A1YkA;

	internal static JsonValue DR2HM5LaxJoGfRoLtEY;

	public bool IsObject => cxx6A1YkA is Dictionary<string, JsonValue>;

	public bool IsArray => cxx6A1YkA is List<JsonValue>;

	public bool IsString => cxx6A1YkA is string;

	public bool IsNumber
	{
		get
		{
			int num = 1;
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					return true;
				case 1:
					if (!(cxx6A1YkA is int))
					{
						return cxx6A1YkA is double;
					}
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_938cb90b2e4f4c8b886168c43f551b4d == 0)
					{
						num2 = 0;
					}
					break;
				}
			}
		}
	}

	public bool IsBoolean => cxx6A1YkA is bool;

	public bool IsNull => cxx6A1YkA == null;

	public Dictionary<string, JsonValue> ObjectValue => (cxx6A1YkA as Dictionary<string, JsonValue>) ?? throw new InvalidOperationException("Value is not an object");

	public List<JsonValue> ArrayValue => (cxx6A1YkA as List<JsonValue>) ?? throw new InvalidOperationException("Value is not an array");

	public string StringValue => (cxx6A1YkA as string) ?? throw new InvalidOperationException("Value is not a string");

	public double DoubleValue
	{
		get
		{
			object obj = cxx6A1YkA;
			if (!(obj is double))
			{
				int num2 = default(int);
				while (true)
				{
					obj = cxx6A1YkA;
					int num = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_22734a47d83541139171e7dc76c8ba33 != 0)
					{
						num = 2;
					}
					while (true)
					{
						switch (num)
						{
						case 3:
							break;
						case 2:
							if (obj is int)
							{
								num = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4e5b2f2d2a2647f08b802ae3025c54f8 == 0)
								{
									num = 1;
								}
								continue;
							}
							throw new InvalidOperationException("Value is not a number");
						case 1:
							num2 = (int)obj;
							num = 0;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ed08ec4c29f04d56a359cb000b34bd97 != 0)
							{
								num = 0;
							}
							continue;
						default:
							return num2;
						}
						break;
					}
				}
			}
			return (double)obj;
		}
	}

	public int IntValue
	{
		get
		{
			int num = 1;
			int num2 = num;
			object obj = default(object);
			while (true)
			{
				switch (num2)
				{
				default:
					if (obj is int)
					{
						return (int)obj;
					}
					goto case 2;
				case 2:
					throw new InvalidOperationException("Value is not an integer");
				case 1:
					obj = cxx6A1YkA;
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_f31902c1853d48a99e965a3f995fd286 == 0)
					{
						num2 = 0;
					}
					break;
				}
			}
		}
	}

	public bool BoolValue
	{
		get
		{
			object obj = cxx6A1YkA;
			if (obj is bool)
			{
				int num = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_502b7b184ca4464fa12144aa7f2eb1e4 != 0)
				{
					num = 0;
				}
				bool result = default(bool);
				while (true)
				{
					switch (num)
					{
					case 1:
						return result;
					}
					result = (bool)obj;
					num = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6b3ba37cba8045438cc96cce21fb6d4b == 0)
					{
						num = 0;
					}
				}
			}
			throw new InvalidOperationException("Value is not a boolean");
		}
	}

	public JsonValue this[int index]
	{
		get
		{
			if (IsArray && index >= 0)
			{
				int num = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8c04cc63d6fa45c09808165618d470e4 == 0)
				{
					num = 0;
				}
				while (true)
				{
					switch (num)
					{
					case 1:
						return ArrayValue[index];
					}
					if (index >= uduE5mL2IbVssUtVbP1(ArrayValue))
					{
						break;
					}
					num = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_097f6095eb29451384d9f57394f0cbbe != 0)
					{
						num = 1;
					}
				}
			}
			throw new IndexOutOfRangeException("Index " + index + " out of range");
		}
	}

	public JsonValue(object value)
	{
		jrtxoAM3Ka8sl6FpDcw.VABMchanGb();
		XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bc8c911f8f2346de9dd3c373f7362709 == 0)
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
				cxx6A1YkA = value;
				num = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e75b364a9cc84cb6bf86157be33c465a == 0)
				{
					num = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	public JsonValue GetProperty(string key)
	{
		if (IsObject)
		{
			if (ObjectValue.TryGetValue(key, out var value))
			{
				return value;
			}
			int num = 0;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8b27bc03e93945f9afbdd4d2b3e1912e == 0)
			{
				num = 0;
			}
			switch (num)
			{
			}
		}
		throw new KeyNotFoundException((string?)zvKHabL68EcCViLOpwJ("Property '", key, "' not found"));
	}

	public List<JsonValue> EnumerateArray()
	{
		if (!IsArray)
		{
			throw new InvalidOperationException("Value is not an array");
		}
		return ArrayValue;
	}

	public bool TryGetProperty(string key, out JsonValue value)
	{
		int num;
		if (IsObject)
		{
			if (!ObjectValue.TryGetValue(key, out value))
			{
				num = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1b545b0536674949bc041176e5c8d7eb == 0)
				{
					num = 1;
				}
				goto IL_0010;
			}
			return true;
		}
		goto IL_0071;
		IL_0071:
		value = null;
		num = 0;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d82f76cc7f65446ba4ea176f812ac2c5 != 0)
		{
			num = 0;
		}
		goto IL_0010;
		IL_0010:
		switch (num)
		{
		default:
			return false;
		case 1:
			break;
		}
		goto IL_0071;
	}

	internal static bool MGWBCFLl9b8SiiCWxve()
	{
		return DR2HM5LaxJoGfRoLtEY == null;
	}

	internal static JsonValue IHwb50LHEr4nlWoKfEN()
	{
		return DR2HM5LaxJoGfRoLtEY;
	}

	internal static object zvKHabL68EcCViLOpwJ(object P_0, object P_1, object P_2)
	{
		return (string?)P_0 + (string?)P_1 + (string?)P_2;
	}

	internal static int uduE5mL2IbVssUtVbP1(object P_0)
	{
		return ((List<JsonValue>)P_0).Count;
	}
}
