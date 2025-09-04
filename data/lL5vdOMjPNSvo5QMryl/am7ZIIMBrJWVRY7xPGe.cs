using System;
using System.Reflection;
using iJGS0KSKPRob5vBdXYQ;
using kmDVaHMryI7Iud0MWO7;

namespace lL5vdOMjPNSvo5QMryl;

internal class am7ZIIMBrJWVRY7xPGe
{
	internal delegate void EytZ6OMf8FB9r3biQO1(object o);

	internal static Module EjcMYnHcb6;

	internal static am7ZIIMBrJWVRY7xPGe JkiKDVqqjiEB6sRv8p8;

	internal static void NFbPiQCKhD(int typemdt)
	{
		Type type = EjcMYnHcb6.ResolveType(33554432 + typemdt);
		FieldInfo[] fields = type.GetFields();
		int num = 3;
		int num2 = default(int);
		FieldInfo fieldInfo = default(FieldInfo);
		while (true)
		{
			switch (num)
			{
			case 1:
				num2++;
				goto case 2;
			case 4:
				fieldInfo = fields[num2];
				num = 0;
				if (yj4HJJqPc4JT7xkByS0() == null)
				{
					num = 0;
				}
				continue;
			case 2:
				if (num2 >= fields.Length)
				{
					return;
				}
				goto case 4;
			case 3:
				num2 = 0;
				num = 2;
				if (yj4HJJqPc4JT7xkByS0() != null)
				{
					num = 0;
				}
				continue;
			}
			MethodInfo methodInfo = (MethodInfo)EjcMYnHcb6.ResolveMethod(fieldInfo.MetadataToken + 100663296);
			fieldInfo.SetValue(null, (MulticastDelegate)ghIgpDqVdJGNyp5gvVA(type, methodInfo));
			num = 1;
			if (yj4HJJqPc4JT7xkByS0() != null)
			{
				num = 0;
			}
		}
	}

	public am7ZIIMBrJWVRY7xPGe()
	{
		HmKNS1qefMhf3pRfOPn();
		XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
		base._002Ector();
		int num = 0;
		if (false)
		{
			num = 0;
		}
		switch (num)
		{
		case 0:
			break;
		}
	}

	static am7ZIIMBrJWVRY7xPGe()
	{
		HmKNS1qefMhf3pRfOPn();
		XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
		EjcMYnHcb6 = typeof(am7ZIIMBrJWVRY7xPGe).Assembly.ManifestModule;
		int num = 0;
		if (true)
		{
			num = 0;
		}
		switch (num)
		{
		case 0:
			break;
		}
	}

	internal static object ghIgpDqVdJGNyp5gvVA(Type P_0, object P_1)
	{
		return Delegate.CreateDelegate(P_0, (MethodInfo)P_1);
	}

	internal static bool YSJm16qkZghLogH22XS()
	{
		return JkiKDVqqjiEB6sRv8p8 == null;
	}

	internal static am7ZIIMBrJWVRY7xPGe yj4HJJqPc4JT7xkByS0()
	{
		return JkiKDVqqjiEB6sRv8p8;
	}

	internal static void HmKNS1qefMhf3pRfOPn()
	{
		jrtxoAM3Ka8sl6FpDcw.VABMchanGb();
	}
}
