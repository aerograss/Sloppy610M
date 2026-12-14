using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ABI.System;
using ABI.System.Collections;
using AWCC.FX.Core.Common;
using AWCC.FX.Core.Constant;
using AWCC.FX.Core.DevicePlugin;
using AWCC.FX.Core.Lighting;
using AWCC.FX.Core.Macro;
using AWCC.FX.Core.Metadata.Win32.Classes;
using AWCC.FX.Core.Profile;
using AWCC.FX.Core.Settings;
using AWCC.Macro.Engine.Classes;
using Alienware_Peripherals.Core.Common;
using Alienware_Peripherals.Core.Device;
using Alienware_Peripherals.Core.Lighting;
using Alienware_Peripherals.Core.Macro;
using Alienware_Peripherals.Core.Profile;
using Alienware_Peripherals_Common;
using Alienware_Peripherals_Metadata.Classes;
using Alienware_Peripherals_Metadata.Helper;
using Alienware_Peripherals_Security;
using Dell.Client.Framework.Common.Annotations;
using Dell.Client.Framework.Interfaces;
using FX.FEDevice.Resources.Localization;
using JsonSigning.Classes;
using LoggerUtility;
using LoggerUtility.Factories;
using Microsoft.Win32;
using Newtonsoft.Json;
using PeripheralsPluginFactory;
using ToastNotificationService;
using WinRT.AW620M_VID_413C_PID_302DGenericHelpers;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: AssemblyTitle("ACC Alienware Elite Gaming Mouse (AW959) Communication Library")]
[assembly: AssemblyDescription("ACC Alienware Elite Gaming Mouse (AW959) Communication Library")]
[assembly: AssemblyConfiguration("")]
[assembly: ComVisible(false)]
[assembly: Guid("310245CA-3B80-4099-995C-E6443849968F")]
[assembly: AssemblyCompany("Dell Technologies Inc.")]
[assembly: AssemblyProduct("Alienware Command Center")]
[assembly: AssemblyCopyright("Copyright 2026 Dell Technologies Inc. or its subsidiaries. All Rights Reserved.")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyFileVersion("6.10.0.0")]
[assembly: AssemblyInformationalVersion("6.10.0.0")]
[assembly: TargetFramework(".NETCoreApp,Version=v10.0", FrameworkDisplayName = ".NET 10.0")]
[assembly: AssemblyVersion("6.10.0.0")]
[module: RefSafetyRules(11)]
internal class <Module>
{
	static <Module>()
	{
		GlobalVtableLookup.InitializeGlobalVtableLookup();
	}
}
namespace WinRT.AW620M_VID_413C_PID_302DGenericHelpers
{
	internal static class GlobalVtableLookup
	{
		[ModuleInitializer]
		internal static void InitializeGlobalVtableLookup()
		{
			ComWrappersSupport.RegisterTypeComInterfaceEntriesLookup((Func<Type, ComWrappers.ComInterfaceEntry[]>)LookupVtableEntries);
			ComWrappersSupport.RegisterTypeRuntimeClassNameLookup((Func<Type, string>)LookupRuntimeClassName);
		}

		private static ComWrappers.ComInterfaceEntry[] LookupVtableEntries(Type type)
		{
			switch (type.ToString())
			{
			case "System.Collections.ObjectModel.ReadOnlyCollection`1[AWCC.FX.Core.Common.IDeviceManager]":
			case "System.Collections.Generic.List`1[AWCC.FX.Core.Common.IDeviceManager]":
				return new ComWrappers.ComInterfaceEntry[2]
				{
					new ComWrappers.ComInterfaceEntry
					{
						IID = IListMethods.IID,
						Vtable = IListMethods.AbiToProjectionVftablePtr
					},
					new ComWrappers.ComInterfaceEntry
					{
						IID = IEnumerableMethods.IID,
						Vtable = IEnumerableMethods.AbiToProjectionVftablePtr
					}
				};
			case "System.Threading.ManualResetEvent":
			case "System.Threading.AutoResetEvent":
				return new ComWrappers.ComInterfaceEntry[1]
				{
					new ComWrappers.ComInterfaceEntry
					{
						IID = IDisposableMethods.IID,
						Vtable = IDisposableMethods.AbiToProjectionVftablePtr
					}
				};
			default:
				return null;
			}
		}

		private static string LookupRuntimeClassName(Type type)
		{
			switch (type.ToString())
			{
			case "System.Collections.ObjectModel.ReadOnlyCollection`1[AWCC.FX.Core.Common.IDeviceManager]":
			case "System.Collections.Generic.List`1[AWCC.FX.Core.Common.IDeviceManager]":
				return "Microsoft.UI.Xaml.Interop.IBindableVector";
			case "System.Threading.ManualResetEvent":
			case "System.Threading.AutoResetEvent":
				return "Windows.Foundation.IClosable";
			default:
				return null;
			}
		}
	}
}
namespace JsonSigning.Classes
{
	public class SecureJson
	{
		public byte[] Signature { get; set; }

		public byte[] JsonData { get; set; }
	}
}
namespace Alienware_Peripherals
{
	[Plugin(/*Could not decode attribute arguments.*/)]
	[Descriptor(Description = "This plugin implements FX Communication plugin")]
	public class CommunicationPluginProvider : BaseAgentPlugin, ICommunicationPlugin
	{
		private const string pluginId = "A532262D-5C2A-4BB0-80CE-800AD86A7CFC";

		private const string pluginName = "FXCommunicationPlugin";

		private const string pluginVersion = "1.0";

		private const string pluginDescription = "This plugin implements FX Communication plugin";

		private readonly IAgent agent;

		public CommunicationPluginProvider(IAgent pAgent)
			: base(pAgent, "FXCommunicationPlugin")
		{
			agent = pAgent;
			AWPluginFactory.Create(agent);
		}

		public IDeviceRepository CreateDeviceRepository(DeviceMetadata deviceMetada = null)
		{
			IDeviceRepository result = null;
			LoggerFactory.Agent = agent;
			if (deviceMetada == null)
			{
				result = new DeviceRepository();
			}
			return result;
		}
	}
	public class DeviceRegisterInfo : IDeviceRegisterInfo
	{
		private DeviceMetadata _deviceMetadata;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public int SupportedInterfaces => _deviceMetadata.DeviceInfo.SupportedInterfaces;

		public int DeviceType => _deviceMetadata.DeviceInfo.DeviceType;

		public string VID => _deviceMetadata.DeviceInfo.VID;

		public string PID => _deviceMetadata.DeviceInfo.PID;

		public string Model => _deviceMetadata.DeviceInfo.Model;

		public string Description => _deviceMetadata.DeviceInfo.Name;

		public Guid Id => Guid.Parse("{A532262D-5C2A-4BB0-80CE-800AD86A7CFC}");

		public int SupportedKeyboardLayout => _deviceMetadata.DeviceInfo.SupportedKeyboardLayout;

		public object MeteData => _deviceMetadata;

		public string MarketingModel => "Alienware 620M";

		public DeviceRegisterInfo()
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("DeviceRegisterInfo Entered", ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\DeviceRegisterInfo.cs", 40);
			}
			_deviceMetadata = DeviceMetadataReader.ReadFromResource("0x302D_AW620MDongle");
			if (_deviceMetadata == null)
			{
				throw new ApplicationException("Device metedata not found");
			}
		}
	}
}
namespace Alienware_Peripherals.Core.Profile
{
	internal class ProfileManager : IProfileManager
	{
		protected DeviceManager _deviceManager;

		public ProfileManager(DeviceManager deviceManager)
		{
			_deviceManager = deviceManager;
		}

		public Result GetMaxNumberOfProfiles(out int maxNumOfProfiles)
		{
			return _deviceManager.ProfileDevice.GetMaxNumberOfProfiles(out maxNumOfProfiles);
		}

		public Result GetProfiles(out IList<AWCC.FX.Core.Profile.Profile> profiles)
		{
			return _deviceManager.ProfileDevice.GetProfiles(out profiles);
		}

		public Result SaveProfile(AWCC.FX.Core.Profile.Profile profile)
		{
			return _deviceManager.ProfileDevice.SaveProfile(profile);
		}
	}
}
namespace Alienware_Peripherals.Core.Macro
{
	internal class MacroManager : IMacroManager
	{
		protected DeviceManager _deviceManager;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public MacroManager(DeviceManager deviceManager)
		{
			_deviceManager = deviceManager;
		}

		public Result GetMacroCapabilites(out MacroCapabilities macroCapabilites)
		{
			macroCapabilites = null;
			if (_deviceManager.MetaData == null)
			{
				return Result.Failure;
			}
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In GetMacroCapabilites()", "GetMacroCapabilites", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Macro\\MacroManager.cs", 29);
			}
			try
			{
				MacroCapabilitiesInfo macroCapabilitiesInfo = _deviceManager.MetaData?.MacroInfo?.MacroCapabilities;
				if (macroCapabilitiesInfo == null)
				{
					return Result.Failure;
				}
				MinMaxValues delay = new MinMaxValues(macroCapabilitiesInfo.DelayRange.Min, macroCapabilitiesInfo.DelayRange.Max, macroCapabilitiesInfo.DelayRange.Step);
				RepetitionCapabilities repetitionCaps = new RepetitionCapabilities(_deviceManager.SettingsDevice.IsRepetitionSupported && macroCapabilitiesInfo.SupportsKeyPressRepetition, _deviceManager.SettingsDevice.IsRepetitionSupported && macroCapabilitiesInfo.SupportsWhileToggleRepetition, delay);
				macroCapabilites = new MacroCapabilities((ActionType)macroCapabilitiesInfo.SupportedActions, repetitionCaps);
				macroCapabilites.RepetitionCaps.RepeatXNumberOfTimes = _deviceManager.SettingsDevice.IsRepeatXNumberOfTimesSupported;
			}
			catch (Exception ex)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex.Message, (string)null, (string)null, "GetMacroCapabilites", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Macro\\MacroManager.cs", 44);
				}
				macroCapabilites = null;
				return Result.Failure;
			}
			return Result.Success;
		}

		public Result GetKeys(out IList<Key> keys)
		{
			keys = null;
			if (_deviceManager.MetaData == null)
			{
				return Result.Failure;
			}
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In GetKeys()", "GetKeys", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Macro\\MacroManager.cs", 58);
			}
			try
			{
				KeyInfo[] array = _deviceManager.MetaData?.MacroInfo?.Keys;
				if (array == null)
				{
					return Result.Failure;
				}
				keys = new List<Key>();
				KeyInfo[] array2 = array;
				foreach (KeyInfo keyInfo in array2)
				{
					keys.Add(new Key(keyInfo.ScanCode, keyInfo.Name, keyInfo.Flags, new KeyCapabilities((KeyConfigurationType)keyInfo.KeyConfigurationType, keyInfo.IsMacroModeAttached)));
				}
			}
			catch (Exception ex)
			{
				keys = null;
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex.Message, (string)null, (string)null, "GetKeys", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Macro\\MacroManager.cs", 72);
				}
				return Result.Failure;
			}
			return Result.Success;
		}

		public Result SetKeyActions(IList<ActionPerKey> actionsPerKey, bool isTemporal)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In SetKeyActions()", "SetKeyActions", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Macro\\MacroManager.cs", 81);
			}
			if (_deviceManager.IsConnected)
			{
				return _deviceManager.MacroDevice.SetKeyActions(actionsPerKey, isTemporal, 1);
			}
			return Result.Failure;
		}
	}
	internal class MacroManager2 : MacroManager, IMacroManager2, IMacroManager
	{
		public MacroManager2(DeviceManager deviceManager)
			: base(deviceManager)
		{
		}

		public IList<CustomAction> GetCustomActions()
		{
			return _deviceManager.SettingsDevice.GetCustomActions();
		}
	}
	internal class SettingsManager : ISettingsManager
	{
		private DeviceManager _deviceManager;

		private IDictionary<string, string> _lastAppliedsettings;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public SettingsManager(DeviceManager deviceManager)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("SettingsManager Entered", ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Settings\\SettingsManager.cs", 23);
			}
			_deviceManager = deviceManager;
			_deviceManager.Connected += _deviceManager_Connected;
		}

		private void _deviceManager_Connected(object sender)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("_deviceManager_Connected Entered", "_deviceManager_Connected", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Settings\\SettingsManager.cs", 32);
			}
			if (_lastAppliedsettings != null)
			{
				ApplySettings(_lastAppliedsettings);
			}
		}

		public void ApplySettings(IDictionary<string, string> settings)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ApplySettings Entered", "ApplySettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Settings\\SettingsManager.cs", 43);
			}
			if (!_deviceManager.IsConnected)
			{
				return;
			}
			try
			{
				if (settings != null && settings.Count > 0)
				{
					_lastAppliedsettings = settings;
					_deviceManager.SettingsDevice.UpdateSettings(settings);
				}
			}
			catch (Exception ex)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex.Message, (string)null, (string)null, "ApplySettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Settings\\SettingsManager.cs", 56);
				}
			}
		}

		public void RestoreDefaults()
		{
		}
	}
}
namespace Alienware_Peripherals.Core.Lighting
{
	internal class ColorSpec
	{
		public static uint AdjustBrightness(uint color, double brightnessLevel)
		{
			AHSB aHSB = new DoubleColor(255.0, (int)(byte)((color & 0xFF0000) >> 16), (int)(byte)((color & 0xFF00) >> 8), (int)(byte)(color & 0xFF)).ToAHSB();
			double value = brightnessLevel - (1.0 - aHSB.Brightness);
			AHSB hsb = aHSB;
			double? brightness = value;
			DoubleColor doubleColor = hsb.Alter(null, null, brightness).Double();
			byte b = (byte)Math.Round(doubleColor.A, 0);
			uint num = (byte)Math.Round(doubleColor.R, 0);
			uint num2 = (byte)Math.Round(doubleColor.G, 0);
			uint num3 = (byte)Math.Round(doubleColor.B, 0);
			return (uint)((b << 24) + (int)(num << 16) + (int)(num2 << 8)) + num3;
		}

		public static uint AdjustBrightnessToFull(uint color)
		{
			AHSB hsb = new DoubleColor(255.0, (int)(byte)((color & 0xFF0000) >> 16), (int)(byte)((color & 0xFF00) >> 8), (int)(byte)(color & 0xFF)).ToAHSB();
			double? brightness = 1.0;
			DoubleColor doubleColor = hsb.Alter(null, null, brightness).Double();
			byte b = (byte)Math.Round(doubleColor.A, 0);
			uint num = (byte)Math.Round(doubleColor.R, 0);
			uint num2 = (byte)Math.Round(doubleColor.G, 0);
			uint num3 = (byte)Math.Round(doubleColor.B, 0);
			return (uint)((b << 24) + (int)(num << 16) + (int)(num2 << 8)) + num3;
		}
	}
	internal struct DoubleColor
	{
		public static readonly DoubleColor Empty = new DoubleColor(0.0, 0.0, 0.0, 0.0);

		public static readonly DoubleColor White = new DoubleColor(255.0, 255.0, 255.0, 255.0);

		public static readonly DoubleColor Black = new DoubleColor(255.0, 0.0, 0.0, 0.0);

		private double m_hue;

		private double m_saturation;

		private double m_a;

		private double m_r;

		private double m_g;

		private double m_b;

		public double A
		{
			get
			{
				return m_a;
			}
			set
			{
				ref double a = ref m_a;
				double num;
				if (value > 255.0)
				{
					num = 255.0;
				}
				else
				{
					num = ((value < 0.0) ? 0.0 : value);
				}
				a = num;
			}
		}

		public double R
		{
			get
			{
				return m_r;
			}
			set
			{
				ref double r = ref m_r;
				double num;
				if (value > 255.0)
				{
					num = 255.0;
				}
				else
				{
					num = ((value < 0.0) ? 0.0 : value);
				}
				r = num;
			}
		}

		public double G
		{
			get
			{
				return m_g;
			}
			set
			{
				ref double g = ref m_g;
				double num;
				if (value > 255.0)
				{
					num = 255.0;
				}
				else
				{
					num = ((value < 0.0) ? 0.0 : value);
				}
				g = num;
			}
		}

		public double B
		{
			get
			{
				return m_b;
			}
			set
			{
				ref double b = ref m_b;
				double num;
				if (value > 255.0)
				{
					num = 255.0;
				}
				else
				{
					num = ((value < 0.0) ? 0.0 : value);
				}
				b = num;
			}
		}

		public double Saturation
		{
			get
			{
				if (G != 0.0 || B != 0.0 || R != 0.0)
				{
					m_saturation = ToSaturation();
				}
				return m_saturation;
			}
			set
			{
				if (R == 0.0 && G == 0.0 && B == 0.0)
				{
					m_saturation = value;
				}
			}
		}

		public double HueDegree
		{
			get
			{
				if (R != G || G != B)
				{
					m_hue = ToHueDegree();
				}
				return m_hue;
			}
			set
			{
				if (R == G && G == B)
				{
					m_hue = value;
				}
			}
		}

		public DoubleColor(double a, double r, double g, double b)
		{
			m_a = ((a > 255.0) ? 255.0 : a);
			m_r = ((r > 255.0) ? 255.0 : r);
			m_g = ((g > 255.0) ? 255.0 : g);
			m_b = ((b > 255.0) ? 255.0 : b);
			m_saturation = (m_hue = 0.0);
			m_hue = ToHueDegree();
			m_saturation = ToSaturation();
		}

		public double ToSaturation()
		{
			AHSB aHSB = this.ToAHSB();
			if (aHSB.Brightness != 0.0)
			{
				return aHSB.Saturation;
			}
			return m_saturation;
		}

		public double ToHueDegree()
		{
			if (R == G && G == B)
			{
				return m_hue;
			}
			double num = R / 255.0;
			double num2 = G / 255.0;
			double num3 = B / 255.0;
			double num4 = Math.Max(num, Math.Max(num2, num3));
			double num5 = Math.Min(num, Math.Min(num2, num3));
			if (num5 == num4)
			{
				return 0.0;
			}
			double num6;
			if (num == num5)
			{
				num6 = num2 - num3;
			}
			else
			{
				num6 = ((num3 == num5) ? (num - num2) : (num3 - num));
			}
			int num7 = ((num == num5) ? 3 : ((num3 == num5) ? 1 : 5));
			return 60.0 * ((double)num7 - num6 / (num4 - num5));
		}

		public override int GetHashCode()
		{
			return A.GetHashCode() ^ R.GetHashCode() ^ G.GetHashCode() ^ B.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (obj is DoubleColor)
			{
				return this == (DoubleColor)obj;
			}
			return false;
		}

		public static bool operator ==(DoubleColor x, DoubleColor y)
		{
			if (x.A == y.A && x.R == y.R && x.G == y.G)
			{
				return x.B == y.B;
			}
			return false;
		}

		public static bool operator !=(DoubleColor x, DoubleColor y)
		{
			return !(x == y);
		}
	}
	internal struct AHSB
	{
		private double m_alpha;

		private double m_saturation;

		private double m_brightness;

		private double m_HueDegree;

		public double HueRadians
		{
			get
			{
				return Math.PI / 180.0 * m_HueDegree;
			}
			set
			{
				m_HueDegree = 180.0 / Math.PI * value;
			}
		}

		public double HueDegree
		{
			get
			{
				return m_HueDegree;
			}
			set
			{
				value %= 360.0;
				if (value < 0.0)
				{
					value += 360.0;
				}
				m_HueDegree = value;
			}
		}

		public double Alpha
		{
			get
			{
				return m_alpha;
			}
			set
			{
				m_alpha = Fix(value);
			}
		}

		public double Saturation
		{
			get
			{
				return m_saturation;
			}
			set
			{
				m_saturation = Fix(value);
			}
		}

		public double Brightness
		{
			get
			{
				return m_brightness;
			}
			set
			{
				m_brightness = Fix(value);
			}
		}

		public byte Alpha255
		{
			get
			{
				return (byte)Math.Round(255.0 * m_alpha, 0);
			}
			set
			{
				m_alpha = Fix((double)(int)value / 255.0);
			}
		}

		public byte Saturation255
		{
			get
			{
				return (byte)Math.Round(255.0 * m_saturation, 0);
			}
			set
			{
				m_saturation = Fix((double)(int)value / 255.0);
			}
		}

		public byte Brightness255
		{
			get
			{
				return (byte)Math.Round(255.0 * m_brightness, 0);
			}
			set
			{
				m_brightness = Fix((double)(int)value / 255.0);
			}
		}

		public AHSB(double a, double h, double s, double b)
		{
			m_alpha = (m_saturation = (m_brightness = (m_HueDegree = 0.0)));
			Alpha = a;
			Saturation = s;
			Brightness = b;
			HueDegree = h;
		}

		public static double Fix(double v)
		{
			if (!(v > 1.0))
			{
				if (!(v < 0.0))
				{
					return v;
				}
				return 0.0;
			}
			return 1.0;
		}

		public static explicit operator DoubleColor(AHSB a)
		{
			return FromAHSB(a);
		}

		public static DoubleColor FromAHSB(AHSB a)
		{
			return a.Double();
		}

		public override int GetHashCode()
		{
			return m_HueDegree.GetHashCode() ^ m_saturation.GetHashCode() ^ m_brightness.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (obj is AHSB)
			{
				return this == (AHSB)obj;
			}
			return false;
		}

		public static bool operator ==(AHSB x, AHSB y)
		{
			if (x.m_alpha == y.m_alpha && x.m_brightness == y.m_brightness && x.m_HueDegree == y.m_HueDegree)
			{
				return x.m_saturation == y.m_saturation;
			}
			return false;
		}

		public static bool operator !=(AHSB x, AHSB y)
		{
			return !(x == y);
		}
	}
	internal static class ColorExt
	{
		public static DoubleColor Double(this AHSB ahsb)
		{
			double alpha = ahsb.Alpha;
			double hueDegree = ahsb.HueDegree;
			double saturation = ahsb.Saturation;
			double brightness = ahsb.Brightness;
			int num = (int)(hueDegree / 60.0) % 6;
			double num2 = hueDegree / 60.0 - (double)(int)(hueDegree / 60.0);
			double num4;
			double num3 = (num4 = brightness * 255.0);
			double num5 = num3 * (1.0 - saturation);
			double num6 = num3 * (1.0 - num2 * saturation);
			double num7 = num3 * (1.0 - (1.0 - num2) * saturation);
			DoubleColor result = num switch
			{
				0 => new DoubleColor(alpha * 255.0, num4, num7, num5), 
				1 => new DoubleColor(alpha * 255.0, num6, num4, num5), 
				2 => new DoubleColor(alpha * 255.0, num5, num4, num7), 
				3 => new DoubleColor(alpha * 255.0, num5, num6, num4), 
				4 => new DoubleColor(alpha * 255.0, num7, num5, num4), 
				_ => new DoubleColor(alpha * 255.0, num4, num5, num6), 
			};
			result.HueDegree = hueDegree;
			result.Saturation = saturation;
			return result;
		}

		public static AHSB ToAHSB(this DoubleColor c)
		{
			double a = c.A / 255.0;
			double num = c.R / 255.0;
			double num2 = c.G / 255.0;
			double num3 = c.B / 255.0;
			double num4 = Math.Max(num, Math.Max(num2, num3));
			double num5 = Math.Min(num, Math.Min(num2, num3));
			AHSB result;
			if (num5 == num4)
			{
				result = new AHSB(a, 0.0, 0.0, num5);
			}
			else
			{
				double num6;
				if (num == num5)
				{
					num6 = num2 - num3;
				}
				else
				{
					num6 = ((num3 == num5) ? (num - num2) : (num3 - num));
				}
				int num7 = ((num == num5) ? 3 : ((num3 == num5) ? 1 : 5));
				double h = 60.0 * ((double)num7 - num6 / (num4 - num5));
				double s = (num4 - num5) / num4;
				double b = num4;
				result = new AHSB(a, h, s, b);
			}
			if (result.Saturation == 0.0)
			{
				result.HueDegree = c.HueDegree;
			}
			if (result.Brightness == 0.0)
			{
				result.Saturation = c.Saturation;
			}
			return result;
		}

		public static AHSB Alter(this AHSB hsb, double? hue = null, double? saturation = null, double? brightness = null)
		{
			if (hue.HasValue)
			{
				hsb.HueDegree = hue.Value;
			}
			if (saturation.HasValue)
			{
				hsb.Saturation = saturation.Value;
			}
			if (brightness.HasValue)
			{
				hsb.Brightness = brightness.Value;
			}
			return hsb;
		}
	}
	internal class AnimationWithCustomInfo
	{
		public int profileId;

		public Animation animation;

		public bool isSave;
	}
	internal class PredefinedAnimationWithCustomInfo
	{
		public int profileId;

		public PredefinedAnimation animation;

		public bool isSave;
	}
	internal class LightingManager : ILightingManager
	{
		private DeviceManager _deviceManager;

		private Animation _lastAnimation;

		private PredefinedAnimation _lastPredefinedAnimation;

		private uint[] _lastNewColors;

		private int _globalBrightnessLevel = -1;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		internal int GlobalBrightnessLevel => _globalBrightnessLevel;

		public Result GetGroups(out IList<Group> groups)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In GetGroups()", "GetGroups", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 42);
			}
			groups = null;
			DeviceMetadata metaData = _deviceManager.MetaData;
			if (metaData == null)
			{
				return Result.Failure;
			}
			LigthingInfo ligthingInfo = metaData?.LigthingInfo;
			if (_deviceManager.CurrentConfiguration == 1)
			{
				ligthingInfo = metaData?.LigthingInfo;
			}
			else if (_deviceManager.CurrentConfiguration == 2)
			{
				ligthingInfo = metaData?.LigthingInfo2;
			}
			else if (_deviceManager.CurrentConfiguration == 3)
			{
				ligthingInfo = metaData?.LigthingInfo3;
			}
			try
			{
				Result leds = GetLeds(out var leds2);
				if (leds != Result.Success || leds2 == null)
				{
					return leds;
				}
				GroupInfo[] array = ligthingInfo?.Groups;
				if (array == null)
				{
					return Result.Failure;
				}
				groups = new List<Group>();
				GroupInfo[] array2 = array;
				foreach (GroupInfo groupInfo in array2)
				{
					List<Led> leds3 = (from led in leds2
						join ledInGroup in groupInfo.LEDs on led.ID equals ledInGroup
						select led).ToList();
					groups.Add(new Group(groupInfo.ID, groupInfo.Description, leds3));
				}
			}
			catch (Exception)
			{
				groups = null;
				return Result.Failure;
			}
			return Result.Success;
		}

		public Result GetLeds(out IList<Led> leds)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In GetLeds()", "GetLeds", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 92);
			}
			leds = null;
			DeviceMetadata metaData = _deviceManager.MetaData;
			if (metaData == null)
			{
				return Result.Failure;
			}
			LigthingInfo ligthingInfo = metaData?.LigthingInfo;
			if (_deviceManager.CurrentConfiguration == 1)
			{
				ligthingInfo = metaData?.LigthingInfo;
			}
			else if (_deviceManager.CurrentConfiguration == 2)
			{
				ligthingInfo = metaData?.LigthingInfo2;
			}
			else if (_deviceManager.CurrentConfiguration == 3)
			{
				ligthingInfo = metaData?.LigthingInfo3;
			}
			try
			{
				LedInfo[] array = ligthingInfo?.Leds;
				if (array == null)
				{
					return Result.Failure;
				}
				leds = new List<Led>();
				LedInfo[] array2 = array;
				foreach (LedInfo ledInfo in array2)
				{
					leds.Add(new Led(ledInfo.ID, ledInfo.Description, ledInfo.PseudoDeviceIndex, new LedCapabilities(ledInfo.CanBeTurnedOff, ledInfo.IsMacroModeAttached, ledInfo.IsPowerStatusLED)));
				}
			}
			catch (Exception)
			{
				leds = null;
				return Result.Failure;
			}
			return Result.Success;
		}

		public Result GetLightingCapabilites(out LightingCapabilities lightingCapabilites)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In GetLightingCapabilites()", "GetLightingCapabilites", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 132);
			}
			lightingCapabilites = null;
			DeviceMetadata metaData = _deviceManager.MetaData;
			if (metaData == null)
			{
				return Result.Failure;
			}
			LigthingInfo ligthingInfo = metaData?.LigthingInfo;
			if (_deviceManager.CurrentConfiguration == 1)
			{
				ligthingInfo = metaData?.LigthingInfo;
			}
			else if (_deviceManager.CurrentConfiguration == 2)
			{
				ligthingInfo = metaData?.LigthingInfo2;
			}
			else if (_deviceManager.CurrentConfiguration == 3)
			{
				ligthingInfo = metaData?.LigthingInfo3;
			}
			try
			{
				LightingCapabilitiesInfo lightingCapabilitiesInfo = ligthingInfo?.LightingCapabilities;
				if (lightingCapabilitiesInfo == null)
				{
					return Result.Failure;
				}
				List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>();
				KeyValuePair<string, int>[] tempo = lightingCapabilitiesInfo.Tempo;
				for (int i = 0; i < tempo.Length; i++)
				{
					KeyValuePair<string, int> keyValuePair = tempo[i];
					list.Add(new KeyValuePair<string, int>(keyValuePair.Key, keyValuePair.Value));
				}
				TextValueList tempo2 = new TextValueList(list);
				List<KeyValuePair<string, int>> list2 = new List<KeyValuePair<string, int>>();
				tempo = lightingCapabilitiesInfo.Duration;
				for (int i = 0; i < tempo.Length; i++)
				{
					KeyValuePair<string, int> keyValuePair2 = tempo[i];
					list2.Add(new KeyValuePair<string, int>(keyValuePair2.Key, keyValuePair2.Value));
				}
				TextValueList duration = new TextValueList(list2);
				MinMaxValues brightness = new MinMaxValues(lightingCapabilitiesInfo.Brightness.Min, lightingCapabilitiesInfo.Brightness.Max, lightingCapabilitiesInfo.Brightness.Step);
				MinMaxValues angle = new MinMaxValues(lightingCapabilitiesInfo.Angle.Min, lightingCapabilitiesInfo.Angle.Max, lightingCapabilitiesInfo.Angle.Step);
				lightingCapabilites = new LightingCapabilities((Effect)lightingCapabilitiesInfo.SupportedEffects, tempo2, duration, (BrightnessControlLevel)lightingCapabilitiesInfo.BrightnessControlLevel, brightness, (Direction)lightingCapabilitiesInfo.Directions, angle, lightingCapabilitiesInfo.OnKeyPressSupported, lightingCapabilitiesInfo.CanChangeBootupAnimation, (CustomAnimationSupportLevel)lightingCapabilitiesInfo.CustomAnimationsSupport);
				lightingCapabilites.IsOverlappingSupported = lightingCapabilitiesInfo.IsOverlappingSupported;
			}
			catch (Exception ex)
			{
				lightingCapabilites = null;
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex.Message, (string)null, (string)null, "GetLightingCapabilites", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 178);
				}
				return Result.Failure;
			}
			return Result.Success;
		}

		public Result GetPredefinedAnimations(out IList<PredefinedAnimation> animations)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In GetPredefinedAnimations()", "GetPredefinedAnimations", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 188);
			}
			animations = null;
			DeviceMetadata metaData = _deviceManager.MetaData;
			if (metaData == null)
			{
				return Result.Failure;
			}
			LigthingInfo ligthingInfo = metaData?.LigthingInfo;
			if (_deviceManager.CurrentConfiguration == 1)
			{
				ligthingInfo = metaData?.LigthingInfo;
			}
			else if (_deviceManager.CurrentConfiguration == 2)
			{
				ligthingInfo = metaData?.LigthingInfo2;
			}
			else if (_deviceManager.CurrentConfiguration == 3)
			{
				ligthingInfo = metaData?.LigthingInfo3;
			}
			try
			{
				AnimationInfo[] array = ligthingInfo?.Animations;
				if (array == null)
				{
					return Result.Failure;
				}
				animations = new List<PredefinedAnimation>();
				AnimationInfo[] array2 = array;
				foreach (AnimationInfo animationInfo in array2)
				{
					AnimationCapabilitiesInfo capabilities = animationInfo.Capabilities;
					AnimationCapabilities capabilities2 = new AnimationCapabilities((SupportLevel)capabilities.SupportLevel, (WorkingMode)capabilities.WorkingMode, capabilities.SupportsBrightnessCtrl, capabilities.SupportsTempoCtrl, capabilities.SupportsDurationCtrl, capabilities.NumberOfColorSupported, (Direction)capabilities.SupportedDirections, capabilities.SupportsAngleCtrl, null);
					List<Sequence> list = new List<Sequence>();
					if (animationInfo.Sequences != null)
					{
						SequenceInfo[] sequences = animationInfo.Sequences;
						foreach (SequenceInfo sequenceInfo in sequences)
						{
							List<LightingAction> list2 = new List<LightingAction>();
							ActionInfo[] actions = sequenceInfo.Actions;
							foreach (ActionInfo actionInfo in actions)
							{
								list2.Add(new LightingAction
								{
									Effect = (Effect)actionInfo.Effect,
									Duration = actionInfo.Duration,
									Tempo = actionInfo.Tempo,
									Color = actionInfo.Colors
								});
							}
							Sequence item = new Sequence
							{
								PlayOnEvent = (PlayOnEvent)sequenceInfo.PlayOnEvent,
								IsLooped = sequenceInfo.IsLooped,
								LEDs = new List<int>(sequenceInfo.LEDs),
								Actions = list2
							};
							list.Add(item);
						}
					}
					PredefinedAnimation item2 = new PredefinedAnimation(animationInfo.ID, animationInfo.Description, capabilities2, (Direction)animationInfo.Direction, animationInfo.Angle, list)
					{
						Tempo = animationInfo.Tempo,
						Duration = animationInfo.Duration,
						Brightness = animationInfo.Brightness,
						Colors = animationInfo.Colors
					};
					animations.Add(item2);
				}
			}
			catch (Exception ex)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex.Message, (string)null, (string)null, "GetPredefinedAnimations", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 244);
				}
				animations = null;
				return Result.Failure;
			}
			return Result.Success;
		}

		public Result PlayAnimation(Animation animation)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In PlayAnimation()", "PlayAnimation", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 256);
			}
			_lastAnimation = animation;
			_lastPredefinedAnimation = null;
			if (_deviceManager.IsConnected)
			{
				AnimationWithCustomInfo animationWithCustomInfo = new AnimationWithCustomInfo
				{
					animation = animation,
					profileId = 1,
					isSave = false
				};
				return _deviceManager.LightingDevice.PlayAnimation(animationWithCustomInfo);
			}
			return Result.Failure;
		}

		public Result PlayCustomizedPredifinedAnimation(PredefinedAnimation animation)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In PlayCustomizedPredifinedAnimation()", "PlayCustomizedPredifinedAnimation", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 273);
			}
			_lastPredefinedAnimation = animation;
			_lastAnimation = null;
			if (_deviceManager.IsConnected)
			{
				PredefinedAnimationWithCustomInfo predefinedAnimationWihtCustomInfo = new PredefinedAnimationWithCustomInfo
				{
					animation = animation,
					profileId = 1,
					isSave = false
				};
				return _deviceManager.LightingDevice.PlayCustomizedPredifinedAnimation(predefinedAnimationWihtCustomInfo);
			}
			return Result.Failure;
		}

		public Result SaveCustomAnimation(Animation animation)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In SaveCustomAnimation()", "SaveCustomAnimation", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 290);
			}
			return Result.Success;
		}

		public Result SetBootupAnimation(int animationId)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In SetBootupAnimation()", "SetBootupAnimation", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 298);
			}
			return Result.Success;
		}

		public Result SetColorsForMacroModes(uint[] newColors)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In SetColorsForMacroModes()", "SetColorsForMacroModes", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 308);
			}
			_lastNewColors = newColors;
			if (_deviceManager.IsConnected)
			{
				_deviceManager.LightingDevice.SetColorsForMacroModes(newColors, 1);
				return Result.Success;
			}
			return Result.Failure;
		}

		public Result SetDefaultCustomAnimation(Animation animation)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In SetDefaultCustomAnimation()", "SetDefaultCustomAnimation", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 326);
			}
			if (_lastAnimation == animation)
			{
				return Result.Success;
			}
			_lastAnimation = animation;
			_lastPredefinedAnimation = null;
			if (_deviceManager.IsConnected)
			{
				AnimationWithCustomInfo animationWithCustomInfo = new AnimationWithCustomInfo
				{
					animation = animation,
					profileId = 1,
					isSave = true
				};
				return _deviceManager.LightingDevice.PlayAnimation(animationWithCustomInfo);
			}
			return Result.Failure;
		}

		public Result SetDefaultPredefinedAnimation(PredefinedAnimation animation)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In SetDefaultPredefinedAnimation()", "SetDefaultPredefinedAnimation", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 348);
			}
			if (_lastPredefinedAnimation == animation)
			{
				return Result.Success;
			}
			_lastPredefinedAnimation = animation;
			_lastAnimation = null;
			if (_deviceManager.IsConnected)
			{
				PredefinedAnimationWithCustomInfo predefinedAnimationWihtCustomInfo = new PredefinedAnimationWithCustomInfo
				{
					animation = animation,
					profileId = 1,
					isSave = true
				};
				return _deviceManager.LightingDevice.PlayCustomizedPredifinedAnimation(predefinedAnimationWihtCustomInfo);
			}
			return Result.Failure;
		}

		public Result StartAnimation(int animationId)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In StartAnimation()", "StartAnimation", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 371);
			}
			return Result.Success;
		}

		public Result StopAnimation()
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In StopAnimation()", "StopAnimation", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 379);
			}
			return Result.Success;
		}

		public Result SetGlobalBrightnessLevel(int brightness, bool includePowerStatus = false)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In SetGlobalBrightnessLevel()", "SetGlobalBrightnessLevel", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 389);
			}
			if (brightness == 100)
			{
				_globalBrightnessLevel = -1;
			}
			else
			{
				_globalBrightnessLevel = brightness;
			}
			if (DeviceSupportsGlobalBrightness())
			{
				if (_deviceManager.IsConnected)
				{
					_deviceManager.LightingDevice.SetGlobalBrightness(brightness);
				}
			}
			else
			{
				if (_lastAnimation != null)
				{
					PlayAnimation(_lastAnimation);
				}
				else if (_lastPredefinedAnimation != null)
				{
					PlayCustomizedPredifinedAnimation(_lastPredefinedAnimation);
				}
				if (_globalBrightnessLevel != 0)
				{
					if (_deviceManager.IsConnected)
					{
						_deviceManager.LightingDevice.SetDeviceLights(goDark: false);
					}
				}
				else
				{
					if (!_deviceManager.IsConnected)
					{
						return Result.Failure;
					}
					_deviceManager.LightingDevice.SetDeviceLights(goDark: true);
				}
			}
			return Result.Success;
		}

		internal bool DeviceSupportsGlobalBrightness()
		{
			bool result = false;
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In DeviceSupportsGlobalBrightness()", "DeviceSupportsGlobalBrightness", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Lighting\\LightingManager.cs", 434);
			}
			if (_deviceManager.DeviceType == DeviceType.Keyboard && (_deviceManager.PVid == 1266 || _deviceManager.PVid == 16700) && (_deviceManager.PPid == 6192 || _deviceManager.PPid == 6193 || _deviceManager.PPid == 6504 || _deviceManager.PPid == 8486 || _deviceManager.PPid == 8484 || _deviceManager.PPid == 8472 || _deviceManager.PPid == 8476 || _deviceManager.PPid == 8477))
			{
				result = true;
			}
			return result;
		}

		internal LightingManager(DeviceManager deviceManager)
		{
			_deviceManager = deviceManager;
		}
	}
}
namespace Alienware_Peripherals.Core.Device
{
	internal static class DetectDevice
	{
		public static bool isOurDevice(ushort vid, ushort pid, out ushort connectionMode, ushort inReportSize = 0, ushort outReportSize = 0)
		{
			connectionMode = 0;
			if (vid == 16700 && (pid == 12334 || pid == 12333) && inReportSize == 65 && outReportSize == 65)
			{
				connectionMode = 1;
				return true;
			}
			return false;
		}
	}
	internal class DeviceConnectionDetector
	{
		private Timer _batteryCheckTimer;

		private bool _isConnected = true;

		private int _connectionMode = 1;

		private int _batteryLevel = 100;

		private bool _isBatteryCharging;

		private bool _isBatteryQCCharging;

		private bool _isEndurancemodeON;

		private bool _isBatteryCritical;

		private BatteryStates _batteryState = (BatteryStates)8;

		private DeviceManager _deviceManager;

		private nuint _deviceHandle;

		private MacroProcessor _macroProcessor;

		private bool _isWireless;

		public bool _batteryLevelCheckInProgress;

		private static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public bool IsWireless => _isWireless;

		public bool IsConnected
		{
			get
			{
				return _isConnected;
			}
			set
			{
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				if (value == _isConnected)
				{
					return;
				}
				_isConnected = value;
				if (!_isConnected)
				{
					_batteryState = (BatteryStates)8;
					_batteryLevel = 100;
					_isEndurancemodeON = false;
				}
				else
				{
					StopMacroEngine();
				}
				_deviceManager.ConnectionChanged(_isConnected);
				if (!_isConnected)
				{
					StartMacroEngine();
					return;
				}
				GetBatteryLevel(bReportAlways: true);
				ILogger val = logger;
				if (val != null)
				{
					val.WriteLine("Comm DLL: IsConnected:: GetBatteryLevel Battery Level = " + _batteryLevel, "IsConnected", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\DetectDevice.cs", 92);
				}
			}
		}

		public int ConnectionMode
		{
			get
			{
				return _connectionMode;
			}
			set
			{
				if (value != _connectionMode)
				{
					_connectionMode = value;
					_deviceManager.ConnectionModeChanged(_connectionMode);
				}
			}
		}

		public int BatteryLevel
		{
			get
			{
				return _batteryLevel;
			}
			set
			{
				if (value != _batteryLevel)
				{
					_batteryLevel = value;
				}
			}
		}

		public bool IsBatteryCharging
		{
			get
			{
				return _isBatteryCharging;
			}
			set
			{
				_isBatteryCharging = value;
			}
		}

		public bool IsBatteryQCCharging
		{
			get
			{
				return _isBatteryQCCharging;
			}
			set
			{
				_isBatteryQCCharging = value;
			}
		}

		public bool IsEndurancemodeON
		{
			get
			{
				return _isEndurancemodeON;
			}
			set
			{
				_isEndurancemodeON = value;
			}
		}

		public bool IsBatteryCritical
		{
			get
			{
				return _isBatteryCritical;
			}
			set
			{
				if (value != _isBatteryCritical)
				{
					_isBatteryCritical = value;
				}
			}
		}

		public DeviceConnectionDetector(DeviceManager deviceManager)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			_deviceManager = deviceManager;
			if (_deviceManager.PPid == 12333)
			{
				_isWireless = true;
				MouseDevice.GetRFConnectionStatus(_deviceManager, out _isConnected);
			}
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("IsWireless : " + _isWireless, ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\DetectDevice.cs", 190);
			}
			if (!_isWireless)
			{
				_isConnected = true;
			}
			_deviceManager.FireSendMessage("response:IsWireless:" + (_isWireless ? "true" : "false"));
		}

		public void Start()
		{
			if (_isWireless && !_isConnected)
			{
				StartMacroEngine();
			}
		}

		public void Stop()
		{
			if (_isWireless)
			{
				StopMacroEngine();
			}
		}

		public void GetBatteryLevel(bool bReportAlways)
		{
			_batteryLevelCheckInProgress = true;
			if (MouseDevice.GetRFBatteryStatus(_deviceManager, out var _, out var iBatteryLevel, out var isBatteryCharging, out var isBatteryCritical, out var isQuickCharging, out var isEnduranceMode))
			{
				iBatteryLevel = ReadBatteryLevelFromRegistry(iBatteryLevel);
				isBatteryCritical = ReadBatteryCriticalFromRegistry(isBatteryCritical);
				isBatteryCharging = ReadBatteryChargingFromRegistry(isBatteryCharging);
				if ((isQuickCharging != _isBatteryQCCharging) | bReportAlways)
				{
					_isBatteryQCCharging = isQuickCharging;
					_deviceManager.FireSendMessage("response:GetQCBatteryChargingStatus:" + (_isBatteryQCCharging ? "true" : "false"));
				}
				if ((isBatteryCharging != _isBatteryCharging) | bReportAlways)
				{
					if (!IsWireless)
					{
						_isBatteryCharging = isBatteryCharging;
					}
					else if (bReportAlways)
					{
						_isBatteryCharging = false;
					}
					_deviceManager.FireSendMessage("response:GetBatteryChargingStatus:" + (_isBatteryCharging ? "true" : "false"));
				}
				if ((isEnduranceMode != _isEndurancemodeON) | bReportAlways)
				{
					_isEndurancemodeON = isEnduranceMode;
					_deviceManager.FireSendMessage("response:EnduranceModeStarted:" + (isEnduranceMode ? "true" : "false"));
				}
				if ((iBatteryLevel != _batteryLevel) | bReportAlways)
				{
					_batteryLevel = iBatteryLevel;
					_deviceManager.FireSendMessage("response:GetBatteryLevelStatus:" + _batteryLevel);
				}
				else
				{
					logger.WriteLine($"AW620M-> iBatteryLevel: {iBatteryLevel}", "GetBatteryLevel", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\DetectDevice.cs", 264);
				}
				UpdateBatteryState();
			}
			_batteryLevelCheckInProgress = false;
		}

		public void UpdateBatteryState()
		{
			BatteryHelper.UpdateBatteryState(_batteryLevel, (bool?)_isEndurancemodeON, _deviceManager.DeviceType, "Alienware 620M", IsWireless, _deviceManager.DeviceConnectionDetector.IsBatteryCharging, ref _batteryState);
		}

		private int ReadBatteryLevelFromRegistry(int iBatteryLevel)
		{
			try
			{
				using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
				using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Alienware\\System\\AFXCapableDevices\\3.0\\{A532262D-5C2A-4BB0-80CE-800AD86A7CFC}", writable: false);
				int num = (int)registryKey2.GetValue("BatteryLevel", -1);
				if (num != -1)
				{
					iBatteryLevel = num;
				}
			}
			catch (Exception)
			{
			}
			return iBatteryLevel;
		}

		private bool ReadBatteryCriticalFromRegistry(bool bBatteryCritical)
		{
			try
			{
				using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
				using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Alienware\\System\\AFXCapableDevices\\3.0\\{A532262D-5C2A-4BB0-80CE-800AD86A7CFC}", writable: false);
				switch ((int)registryKey2.GetValue("BatteryCritical", -1))
				{
				case 1:
					bBatteryCritical = true;
					break;
				default:
					bBatteryCritical = false;
					break;
				case -1:
					break;
				}
			}
			catch (Exception)
			{
			}
			return bBatteryCritical;
		}

		private bool ReadBatteryChargingFromRegistry(bool bBatteryCharging)
		{
			try
			{
				using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
				using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Alienware\\System\\AFXCapableDevices\\3.0\\{A532262D-5C2A-4BB0-80CE-800AD86A7CFC}", writable: false);
				switch ((int)registryKey2.GetValue("BatteryCharging", -1))
				{
				case 1:
					bBatteryCharging = true;
					break;
				default:
					bBatteryCharging = false;
					break;
				case -1:
					break;
				}
			}
			catch (Exception)
			{
			}
			return bBatteryCharging;
		}

		private void StartMacroEngine()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected Obj, but got Unknown
			if (_deviceHandle != UIntPtr.Zero || !MacroEngine.Initialize())
			{
				return;
			}
			int num = 0;
			while (num < 500)
			{
				_deviceHandle = MacroEngine.FindHidDeviceHandle(_deviceManager.PVid, _deviceManager.PPid, (ushort)65, (ushort)65, (ushort)1, (ushort)65280);
				if (_deviceHandle != UIntPtr.Zero)
				{
					_macroProcessor = MacroEngine.GetMacroProcessorForDevice(_deviceHandle, (GetKeyActionCallback)null, (GetKeyActionCallbackHid)getKeyActionCallbackHid);
					ILogger val = logger;
					if (val != null)
					{
						val.WriteLine("AW620M-StartMacroEngine().GetKeyactioncallbackHid Success!!", "StartMacroEngine", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\DetectDevice.cs", 367);
					}
					break;
				}
				num++;
				Thread.Sleep(10);
			}
		}

		private void StopMacroEngine()
		{
			if (_deviceHandle != UIntPtr.Zero)
			{
				MacroEngine.RemoveMacroProcessorForDevice(_deviceHandle);
				_deviceHandle = UIntPtr.Zero;
			}
		}

		private KeyAction getKeyActionCallbackHid(byte[] hidData, long timeStamp, out ushort makeCode, out ushort flags, out ushort vKey, out uint message, out uint extraInformation)
		{
			makeCode = 0;
			flags = 0;
			vKey = 0;
			message = 0u;
			extraInformation = 0u;
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("AW620M - getKeyActionCallbackHid(DetectDevice) - hidData = " + ArrayExtention.ByteArrayToHexString(hidData), "getKeyActionCallbackHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\DetectDevice.cs", 400);
			}
			if (hidData[1] == 192 && hidData[2] == 9)
			{
				if (hidData[5] == 204)
				{
					IsConnected = true;
				}
				else
				{
					IsConnected = false;
				}
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteLine("DeviceConnectionDetector Connect/Disconnect : " + hidData[5], "getKeyActionCallbackHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\DetectDevice.cs", 408);
				}
			}
			return null;
		}
	}
	internal static class MouseDevice
	{
		public enum BacklitMode : byte
		{
			Off,
			Color,
			Breathing,
			Morphing,
			Spectrum,
			Pulse,
			ColorWave,
			StaticDefaultBlue
		}

		private enum BacklitType : byte
		{
			Static,
			KeyPress
		}

		public enum BacklitColor : byte
		{
			Off,
			Single,
			TwoColor,
			ThreeColor,
			Rainbow
		}

		public enum BacklitTempo : byte
		{
			High = 2,
			Medium = 1,
			Low = 0
		}

		public enum BacklitDuration : byte
		{
			Unlimited = 0,
			Low = 3,
			Medium = 5,
			High = 8
		}

		public enum MouseButtonFunction : byte
		{
			Disabled = 0,
			Macro = 41,
			RedfinedKey = 64,
			Change_Profile = 65,
			DpiUp = 66,
			DpiDown = 67,
			Sniper = 68,
			Fn1_key = 69,
			Fn2_key = 70,
			Default = byte.MaxValue
		}

		private enum ModifierBitMap : ushort
		{
			LeftControl = 1,
			LeftShift = 2,
			LeftMenu = 4,
			LeftWindows = 8,
			RightControl = 0x10,
			RightShift = 0x20,
			RightMenu = 0x40,
			RightWindows = 0x80
		}

		private enum KeyStrokeModifierKeys : ushort
		{
			Shift = 16,
			Control = 17,
			Menu = 18,
			LeftWindows = 91,
			RightWindows = 92,
			LeftShift = 160,
			RightShift = 161,
			LeftControl = 162,
			RightControl = 163,
			LeftMenu = 164,
			RightMenu = 165
		}

		private enum ModifierKeys : ushort
		{
			Shift = 225,
			Control = 224,
			Menu = 226,
			LeftWindows = 227,
			RightWindows = 231,
			LeftShift = Shift,
			RightShift = 229,
			LeftControl = Control,
			RightControl = 228,
			LeftMenu = Menu,
			RightMenu = 230
		}

		public enum MouseButtonNames : byte
		{
			Not_used,
			LeftButton,
			RightButton,
			WheelButton,
			SideButton1,
			SideButton2,
			ExtraButton1,
			ExtraButton2,
			ExtraButton3,
			DpiUp,
			DpiDown,
			Fn1LeftButton
		}

		public enum MacroMode : byte
		{
			Toggle = 225,
			Pressed = 224,
			NoRepeat = 0,
			UNDEFINED = byte.MaxValue
		}

		public enum MacroKeyDataType : byte
		{
			NormalKeyMake = 1,
			NormalKeyBreak = 129,
			HotKeyMake = 2,
			HotKeyBreak = 130,
			MouseButtonMake = 3,
			MouseButtonBreak = 131,
			Delay = 15,
			End = 0
		}

		public enum ReportRate : byte
		{
			MS_1,
			MS_2,
			MS_3,
			MS_4
		}

		public enum SleepTimer : byte
		{
			Disable,
			Mins_10,
			Mins_15,
			Mins_30,
			Mins_45,
			Mins_60,
			Mins_90
		}

		public enum DpiNo : byte
		{
			Dpi_1,
			Dpi_2,
			Dpi_3,
			Dpi_4,
			Dpi_5
		}

		public enum ProfileNo : byte
		{
			Default,
			Profile_1,
			Profile_2,
			Profile_3,
			Profile_4,
			Profile_5
		}

		public enum MouseSkuColor : byte
		{
			NotSupported = byte.MaxValue,
			Dark_Gray = 0,
			White = 1
		}

		public enum MouseCalibrationStatus : byte
		{
			Finished,
			Running,
			Timeout,
			Fail
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 60)]
		public struct MacroKeyNameInfo
		{
			public byte _macroSlotNumber;

			[MarshalAs(UnmanagedType.U2)]
			public ushort _languageIdString;

			public byte _stringLength;

			public byte[] _macrokeyName;
		}

		public enum MouseMacroKeyDataType : byte
		{
			Mouse,
			Keyboard,
			Consumer
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 6)]
		public struct KeyActionData
		{
			[FieldOffset(0)]
			[MarshalAs(UnmanagedType.U1)]
			public byte _totalNumOfKeyActions;

			[FieldOffset(0)]
			[MarshalAs(UnmanagedType.U1)]
			public MouseMacroKeyDataType _type;

			[FieldOffset(1)]
			public byte _dummy;

			[FieldOffset(1)]
			public byte _buttonData;

			[FieldOffset(1)]
			public byte _modifyKeyBitmap;

			[FieldOffset(1)]
			public byte _consumerkeyLowByte;

			[FieldOffset(2)]
			public uint _totalSizeOfkeyActions;

			[FieldOffset(2)]
			public byte _keyCode1;

			[FieldOffset(2)]
			public byte _consumerkeyHighByte;

			[FieldOffset(3)]
			public byte _keyCode2;

			[FieldOffset(4)]
			public byte _delay0;

			[FieldOffset(5)]
			public byte _delay1;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 65)]
		public struct MacroKeySlotDataRow
		{
			public byte _reportId;

			public byte _commandId;

			public byte _macroKeySlotIndexId;

			public byte _totalDataLengthInPage;

			public byte _pageNumber;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
			public KeyActionData[] _keyData;
		}

		public class MacroKeySlot
		{
			public bool _isSlotEmpty;

			public bool _isSlotInUse;

			public MacroKeySlotDataRow[] _macroSlotRows;

			public MacroKeySlot()
			{
				_isSlotEmpty = true;
				_isSlotInUse = false;
				_macroSlotRows = new MacroKeySlotDataRow[21];
				for (int i = 0; i < 21; i++)
				{
					_macroSlotRows[i]._keyData = new KeyActionData[10];
				}
			}
		}

		public class MacroDataTable
		{
			public MacroKeySlot[] _macroSlots;

			public MacroDataTable()
			{
				_macroSlots = new MacroKeySlot[40];
				for (int i = 0; i < 40; i++)
				{
					_macroSlots[i] = new MacroKeySlot();
				}
			}
		}

		public class MacroKeyData
		{
			[MarshalAs(UnmanagedType.U1)]
			public MacroKeyDataType _type;

			public byte _data0;

			public byte _data1;

			public void SetDelay(double delay)
			{
				_type = MacroKeyDataType.Delay;
				ushort num = (ushort)Math.Round(delay);
				_data0 = (byte)(num & 0xFF);
				_data1 = (byte)((num >> 8) & 0xFF);
			}

			public void SetEnd()
			{
				_type = MacroKeyDataType.End;
				_data0 = 0;
				_data1 = 0;
			}

			public void SetNormalKeyMake(ushort virtualKey)
			{
				_type = MacroKeyDataType.NormalKeyMake;
				if (!IsModifierKey((byte)virtualKey))
				{
					_data0 = WindowsVirtualKeyToHidTable[virtualKey];
				}
				else
				{
					_data0 = (byte)virtualKey;
				}
				_data1 = 0;
			}

			public void SetNormalKeyBreak(ushort virtualKey)
			{
				_type = MacroKeyDataType.NormalKeyBreak;
				if (!IsModifierKey((byte)virtualKey))
				{
					_data0 = WindowsVirtualKeyToHidTable[virtualKey];
				}
				else
				{
					_data0 = (byte)virtualKey;
				}
				_data1 = 0;
			}
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 1)]
		public struct MouseMacroButtonInfo
		{
			public byte _data1;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 65)]
		public struct MacroKeyMapIndexDataRow
		{
			public byte _reportId;

			public byte _commandId;

			public byte _indexId;

			public byte _reserved1;

			public byte _reserved2;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 30)]
			public MouseMacroButtonInfo[] _mouseInfoData;
		}

		public class MacroKeyMapIndexDataTable
		{
			public MacroKeyMapIndexDataRow _macrokeyMapIndexDataRow;

			public MacroKeyMapIndexDataTable()
			{
				_macrokeyMapIndexDataRow = default;
			}
		}

		public class MacroData
		{
			public byte _buttonId;

			public byte _buttonFunction;

			public byte _repeatMode;

			public byte _redefinedKeyType;

			public byte _redefinedKeyCode_1;

			public byte _redefinedKeyCode_2;

			public List<MacroKeyData> _macroKeyDataList = new List<MacroKeyData>();

			public MacroData(byte buttonId, byte buttonFunction, byte repeatMode, byte redefinedKeyType = 0, byte redefinedKeyCode_1 = 0, byte redefinedKeyCode_2 = 0)
			{
				_buttonFunction = buttonFunction;
				_repeatMode = repeatMode;
				_buttonId = buttonId;
				_redefinedKeyType = redefinedKeyType;
				_redefinedKeyCode_1 = redefinedKeyCode_1;
				_redefinedKeyCode_2 = redefinedKeyCode_2;
			}
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 65)]
		public struct MouseDeviceInfo
		{
			public byte _fwVerByte0;

			public byte _fwVerByte1;

			public byte _fwVerByte2;

			public byte _fwVerByte3;

			public byte _productId1;

			public byte _productId2;

			public byte _currentProfileNo;

			public byte _currentReportRate;

			public byte _sensorSnap;

			public byte _currentDPILevel;

			public byte _dpiLevel1LowByte;

			public byte _dpiLevel1HighByte;

			public byte _dpiLevel2LowByte;

			public byte _dpiLevel2HighByte;

			public byte _dpiLevel3LowByte;

			public byte _dpiLevel3HighByte;

			public byte _dpiLevel4LowByte;

			public byte _dpiLevel4HighByte;

			public byte _dpiLevel5LowByte;

			public byte _dpiLevel5HighByte;

			public byte _currentLODSetting;

			public byte _rfMouseFWVerByte0;

			public byte _rfMouseFWVerByte1;

			public byte _rfMouseFWVerByte2;

			public byte _rfMouseFWVerByte3;

			public byte _rfDongleFWVerByte0;

			public byte _rfDongleFWVerByte1;

			public byte _rfDongleFWVerByte2;

			public byte _rfDongleFWVerByte3;

			public byte _skucolor;

			public byte _enduranceModeStatus;

			public byte _motionDetectionStatus;
		}

		private static byte[] WindowsVirtualKeyToHidTable = new byte[256]
		{
			255, 255, 255, 255, 255, 255, 255, 255, 42, 43,
			255, 255, 255, 40, 255, 255, 225, 224, 226, 72,
			57, 255, 255, 255, 255, 255, 255, 41, 255, 255,
			255, 255, 44, 75, 78, 77, 74, 80, 82, 79,
			81, 255, 255, 255, 70, 73, 76, 255, 39, 30,
			31, 32, 33, 34, 35, 36, 37, 38, 255, 255,
			255, 255, 255, 255, 255, 4, 5, 6, 7, 8,
			9, 10, 11, 12, 13, 14, 15, 16, 17, 18,
			19, 20, 21, 22, 23, 24, 25, 26, 27, 28,
			29, 227, 231, 101, 255, 255, 98, 89, 90, 91,
			92, 93, 94, 95, 96, 97, 85, 87, 255, 86,
			99, 84, 58, 59, 60, 61, 62, 63, 64, 65,
			66, 67, 68, 69, 104, 105, 106, 107, 108, 109,
			110, 111, 112, 113, 114, 115, 255, 255, 255, 255,
			255, 255, 255, 255, 83, 71, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 51, 46, 54, 45,
			55, 56, 53, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 47,
			49, 48, 52, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
			255, 255, 255, 255, 255, 255
		};

		public static int maxRetries = 6;

		public static int maximumNumberOfProfilesSupported = 5;

		public const byte TotalNumberOfMacroKeySlots = 40;

		public const int MaxMacroKeyDataRowCount = 21;

		public const int MaxKeyActionsCount = 200;

		public const byte slotNumberOffset = 32;

		public const byte sizeOfKeyAction = 6;

		public const byte totalNumberOfKeyActionsPerRow = 10;

		public const string CustomActionDisableKeyGUID = "{2822A1FD-C63D-45AC-B7BD-BC4C0477C159}";

		public const string customActionSniperGUID = "{C2572AE1-A383-4CB5-9EFB-C673309D7495}";

		public const string customActionLeftClickGUID = "{8BA8E175-234B-4724-A91B-07CD5DC374EB}";

		public const string customActionRightClickGUID = "{E9173E4C-5BD3-4086-8EF2-C00487C981C9}";

		public const string customActionButton3GUID = "{75F21A7E-55D4-4A8C-A0D9-C799D7F15B17}";

		public const string customActionButton4GUID = "{13F734D4-3E37-4216-9102-3027B321DF5C}";

		public const string customActionButton5GUID = "{5A6A1345-E3C0-414E-BFEA-056053BA6952}";

		public const int batteryCheckTimer = 5;

		private static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private static object _deviceLock = new object();

		private static object _macroLock = new object();

		private static void convertARGBToRGBByte(uint color, out byte r, out byte g, out byte b)
		{
			r = (byte)((color & 0xFF0000) >> 16);
			g = (byte)((color & 0xFF00) >> 8);
			b = (byte)(color & 0xFF);
		}

		public static byte[] HexStringToByteArray(string hexString)
		{
			byte[] array = new byte[hexString.Length / 2];
			for (int i = 0; i < array.Length; i++)
			{
				string s = hexString.Substring(i * 2, 2);
				array[i] = byte.Parse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			}
			return array;
		}

		private static IList<byte> createCommon(byte length, byte command, byte subCommand)
		{
			return new List<byte> { 0, command, subCommand, length };
		}

		private static byte[] finlizeCommon(IList<byte> data)
		{
			byte[] array = data.ToArray();
			Array.Resize(ref array, 65);
			return array;
		}

		private static bool commonStatus(byte[] data, byte command, byte subCommand, out bool isFailed)
		{
			isFailed = false;
			if (data.Length == 65 && data[1] == command && data[2] == subCommand)
			{
				if (data[6] == 250)
				{
					isFailed = true;
					ILogger val = logger;
					if (val != null)
					{
						val.WriteError("commonStatus: Error Returned " + data[7], (string)null, (string)null, "commonStatus", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 581);
					}
				}
				return true;
			}
			return false;
		}

		private static bool sendHid(DeviceManager deviceManager, byte[] data, int sleepTime = 7)
		{
			try
			{
				for (int i = 0; i < 6; i++)
				{
					Thread.Sleep(sleepTime);
					byte[] data2;
					bool isFailed;
					if (deviceManager.HidHelper.WriteData(data))
					{
						while (deviceManager.HidHelper.ReadDataOverLapped(500, 65, out data2))
						{
							if (!commonStatus(data2, data[1], data[2], out isFailed))
							{
								ILogger val = logger;
								if (val != null)
								{
									val.WriteError("sendHid(0) read again", (string)null, (string)null, "sendHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 620);
								}
								continue;
							}
							goto IL_0047;
						}
					}
					ILogger val2 = logger;
					if (val2 != null)
					{
						val2.WriteError("sendHid(0) retry", (string)null, (string)null, "sendHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 627);
					}
					continue;
					IL_0047:
					if (isFailed)
					{
						ILogger val3 = logger;
						if (val3 != null)
						{
							val3.WriteError("sendHid(2) retry", (string)null, (string)null, "sendHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 609);
						}
						ILogger val4 = logger;
						if (val4 != null)
						{
							val4.WriteLine("sendHid Failed - inData - " + ArrayExtention.ByteArrayToHexString(data2), "sendHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 610);
						}
						continue;
					}
					return !isFailed;
				}
			}
			catch (Exception ex)
			{
				ILogger val5 = logger;
				if (val5 != null)
				{
					val5.WriteError("sendHid(0) Failed -> " + ex.Message, (string)null, (string)null, "sendHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 633);
				}
			}
			return false;
		}

		private static bool sendHid(DeviceManager deviceManager, byte[] data, out byte[] inData, int sleepTime = 7)
		{
			inData = null;
			try
			{
				for (int i = 0; i < 6; i++)
				{
					Thread.Sleep(sleepTime);
					bool isFailed;
					if (deviceManager.HidHelper.WriteData(data))
					{
						while (deviceManager.HidHelper.ReadDataOverLapped(500, 65, out inData))
						{
							if (!commonStatus(inData, data[1], data[2], out isFailed))
							{
								ILogger val = logger;
								if (val != null)
								{
									val.WriteError("sendHid(2) read again", (string)null, (string)null, "sendHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 670);
								}
								continue;
							}
							goto IL_004a;
						}
					}
					ILogger val2 = logger;
					if (val2 != null)
					{
						val2.WriteError("sendHid(2) retry", (string)null, (string)null, "sendHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 676);
					}
					continue;
					IL_004a:
					if (isFailed)
					{
						ILogger val3 = logger;
						if (val3 != null)
						{
							val3.WriteError("sendHid(2) retry", (string)null, (string)null, "sendHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 659);
						}
						ILogger val4 = logger;
						if (val4 != null)
						{
							val4.WriteLine("sendHid Failed - inData - " + ArrayExtention.ByteArrayToHexString(inData), "sendHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 660);
						}
						continue;
					}
					return !isFailed;
				}
			}
			catch (Exception ex)
			{
				ILogger val5 = logger;
				if (val5 != null)
				{
					val5.WriteError("sendHid(2) Failed -> " + ex.Message, (string)null, (string)null, "sendHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 681);
				}
			}
			return false;
		}

		public static bool SaveLEDAnimation(DeviceManager deviceManager, ProfileNo profileNo = ProfileNo.Profile_1)
		{
			bool flag = false;
			IList<byte> list = createCommon(7, 64, 96);
			list.Add(0);
			list.Add((byte)deviceManager.PPid);
			list.Add((byte)(deviceManager.PPid >> 8));
			list.Add(0);
			list.Add(1);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				return sendHid(deviceManager, data);
			}
		}

		public static bool SetLEDAnimation(DeviceManager deviceManager, int animationId, int brightness, int tempo, uint color1, uint color2, uint color3, bool bSave = false, ProfileNo profileNo = ProfileNo.Profile_1)
		{
			bool flag = false;
			IList<byte> list = createCommon(12, 64, 16);
			list.Add(0);
			list.Add((byte)animationId);
			list.Add((byte)brightness);
			list.Add((byte)tempo);
			convertARGBToRGBByte(color1, out var r, out var g, out var b);
			list.Add(r);
			list.Add(g);
			list.Add(b);
			convertARGBToRGBByte(color2, out r, out g, out b);
			list.Add(r);
			list.Add(g);
			list.Add(b);
			convertARGBToRGBByte(color3, out r, out g, out b);
			list.Add(r);
			list.Add(g);
			list.Add(b);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				flag = sendHid(deviceManager, data);
				if (flag & bSave)
				{
					flag = SaveLEDAnimation(deviceManager, profileNo);
				}
			}
			return flag;
		}

		public static bool SetLogoLEDAnimation(DeviceManager deviceManager, int animationId, int brightness, int tempo, uint color1, uint color2, uint color3, bool bSave = false, ProfileNo profileNo = ProfileNo.Profile_1)
		{
			bool flag = false;
			IList<byte> list = createCommon(12, 64, 17);
			list.Add(0);
			list.Add((byte)animationId);
			list.Add((byte)brightness);
			list.Add((byte)tempo);
			convertARGBToRGBByte(color1, out var r, out var g, out var b);
			list.Add(r);
			list.Add(g);
			list.Add(b);
			convertARGBToRGBByte(color2, out r, out g, out b);
			list.Add(r);
			list.Add(g);
			list.Add(b);
			convertARGBToRGBByte(color3, out r, out g, out b);
			list.Add(r);
			list.Add(g);
			list.Add(b);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				flag = sendHid(deviceManager, data);
				if (flag & bSave)
				{
					flag = SaveLEDAnimation(deviceManager, profileNo);
				}
			}
			return flag;
		}

		public static bool SetSideLEDAnimation(DeviceManager deviceManager, int animationId, int brightness, int tempo, uint color1, uint color2, uint color3, bool bSave = false, ProfileNo profileNo = ProfileNo.Profile_1)
		{
			bool flag = false;
			IList<byte> list = createCommon(12, 64, 18);
			list.Add(0);
			list.Add((byte)animationId);
			list.Add((byte)brightness);
			list.Add((byte)tempo);
			convertARGBToRGBByte(color1, out var r, out var g, out var b);
			list.Add(r);
			list.Add(g);
			list.Add(b);
			convertARGBToRGBByte(color2, out r, out g, out b);
			list.Add(r);
			list.Add(g);
			list.Add(b);
			convertARGBToRGBByte(color3, out r, out g, out b);
			list.Add(r);
			list.Add(g);
			list.Add(b);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				flag = sendHid(deviceManager, data);
				if (flag & bSave)
				{
					flag = SaveLEDAnimation(deviceManager, profileNo);
				}
			}
			return flag;
		}

		public static bool SetScrollBarLEDAnimation(DeviceManager deviceManager, int animationId, int brightness, int tempo, uint color1, uint color2, uint color3, bool bSave = false, ProfileNo profileNo = ProfileNo.Profile_1)
		{
			bool flag = false;
			IList<byte> list = createCommon(12, 64, 19);
			list.Add(0);
			list.Add((byte)animationId);
			list.Add((byte)brightness);
			list.Add((byte)tempo);
			convertARGBToRGBByte(color1, out var r, out var g, out var b);
			list.Add(r);
			list.Add(g);
			list.Add(b);
			convertARGBToRGBByte(color2, out r, out g, out b);
			list.Add(r);
			list.Add(g);
			list.Add(b);
			convertARGBToRGBByte(color3, out r, out g, out b);
			list.Add(r);
			list.Add(g);
			list.Add(b);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				flag = sendHid(deviceManager, data);
				if (flag & bSave)
				{
					flag = SaveLEDAnimation(deviceManager, profileNo);
				}
			}
			return flag;
		}

		public static bool SetAnimation(DeviceManager deviceManager, int brightness, uint[] colors, BacklitColor backlitColor, BacklitMode backlitMode, BacklitTempo tempo, BacklitDuration duration, bool bsave = false, ProfileNo profileNo = ProfileNo.Profile_1, IList<int> LEDs = null)
		{
			bool flag = false;
			flag = SetCurrentProfileNumber(deviceManager, profileNo);
			if (flag)
			{
				switch (backlitMode)
				{
				case BacklitMode.Off:
				case BacklitMode.Color:
				case BacklitMode.StaticDefaultBlue:
					flag = SetAnimationToRespectiveLED(deviceManager, (int)backlitMode, brightness, 0, colors[0], 0u, 0u, bsave, profileNo, LEDs);
					break;
				case BacklitMode.Breathing:
				case BacklitMode.Morphing:
				case BacklitMode.Pulse:
					flag = SetAnimationToRespectiveLED(deviceManager, (int)backlitMode, brightness, (int)tempo, colors[0], colors[1], colors[2], bsave, profileNo, LEDs);
					break;
				case BacklitMode.Spectrum:
				case BacklitMode.ColorWave:
					flag = SetAnimationToRespectiveLED(deviceManager, (int)backlitMode, brightness, (int)tempo, 0u, 0u, 0u, bsave, profileNo, LEDs);
					break;
				}
			}
			return flag;
		}

		public static bool SetAnimationToRespectiveLED(DeviceManager deviceManager, int animationId, int brightness, int tempo, uint color1, uint color2, uint color3, bool bSave = false, ProfileNo profileNo = ProfileNo.Profile_1, IList<int> LEDs = null)
		{
			bool result = false;
			if (LEDs != null)
			{
				foreach (int LED in LEDs)
				{
					switch (LED)
					{
					case 1:
						result = SetLogoLEDAnimation(deviceManager, animationId, brightness, tempo, color1, color2, color3, bSave, profileNo);
						break;
					case 2:
						result = SetSideLEDAnimation(deviceManager, animationId, brightness, tempo, color1, color2, color3, bSave, profileNo);
						break;
					case 3:
						result = SetScrollBarLEDAnimation(deviceManager, animationId, brightness, tempo, color1, color2, color3, bSave, profileNo);
						break;
					}
				}
			}
			return result;
		}

		public static bool SetCurrentProfileNumber(DeviceManager deviceManager, ProfileNo profileNo)
		{
			bool flag = false;
			IList<byte> list = createCommon(1, 64, 3);
			list.Add(0);
			list.Add((byte)profileNo);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				return sendHid(deviceManager, data);
			}
		}

		public static bool SetMacroKey(DeviceManager deviceManager, ProfileNo profileId, IList<MacroData> macroDataList)
		{
			bool flag = false;
			SetCurrentProfileNumber(deviceManager, profileId);
			if (GetKeyMapIndexTable(deviceManager, out var macrokeyMapIndexTable))
			{
				for (byte b = 1; b < 11; b++)
				{
					macrokeyMapIndexTable._macrokeyMapIndexDataRow._mouseInfoData[b - 1]._data1 = byte.MaxValue;
				}
				foreach (MacroData macroData in macroDataList)
				{
					ILogger val = logger;
					if (val != null)
					{
						val.WriteLine("SetMacroKey to FW -> macroData.buttonId : " + macroData._buttonId + ", macroData.buttonFunction = " + macroData._buttonFunction, "SetMacroKey", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 999);
					}
					lock (_macroLock)
					{
						if (!IsMacroKey(macroData._buttonFunction))
						{
							macrokeyMapIndexTable._macrokeyMapIndexDataRow._mouseInfoData[macroData._buttonId - 1]._data1 = macroData._buttonFunction;
							ILogger val2 = logger;
							if (val2 != null)
							{
								val2.WriteLine("SetMacroKey to FW -> NOT MACRO. Set button directly buttonId = " + macroData._buttonId, "SetMacroKey", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1010);
							}
							flag = SetButton(deviceManager, macroData._buttonId, macroData._buttonFunction, macroData._repeatMode, macroData._redefinedKeyType, macroData._redefinedKeyCode_1, macroData._redefinedKeyCode_2);
							flag = SaveMacroDataToMemory(deviceManager, buttondefined: true, 0, profileId);
						}
						else
						{
							if (!ConvertMacroDataToMouseMacroKeyData(macroData, out var mouseKeyActionList))
							{
								continue;
							}
							ILogger val3 = logger;
							if (val3 != null)
							{
								val3.WriteLine("SetMacroKey to FW -> ConvertMacroKeyDataToMousekeyData Done successfully ", "SetMacroKey", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1025);
							}
							byte b2 = 0;
							switch ((MouseButtonNames)macroData._buttonId)
							{
							case MouseButtonNames.LeftButton:
								b2 = 1;
								break;
							case MouseButtonNames.RightButton:
								b2 = 2;
								break;
							case MouseButtonNames.WheelButton:
								b2 = 3;
								break;
							case MouseButtonNames.SideButton1:
								b2 = 4;
								break;
							case MouseButtonNames.SideButton2:
								b2 = 5;
								break;
							case MouseButtonNames.ExtraButton1:
								b2 = 6;
								break;
							case MouseButtonNames.ExtraButton2:
								b2 = 7;
								break;
							case MouseButtonNames.ExtraButton3:
								b2 = 8;
								break;
							case MouseButtonNames.DpiUp:
								b2 = 9;
								break;
							case MouseButtonNames.DpiDown:
								b2 = 10;
								break;
							}
							if (b2 != 0)
							{
								flag = WriteMacroData(deviceManager, b2, ref mouseKeyActionList);
								macrokeyMapIndexTable._macrokeyMapIndexDataRow._mouseInfoData[macroData._buttonId - 1]._data1 = b2;
								if (flag)
								{
									ILogger val4 = logger;
									if (val4 != null)
									{
										val4.WriteLine("SetMacroKey to FW -> WriteMacroData success for Slot Number = " + b2, "SetMacroKey", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1075);
									}
									flag = SetButton(deviceManager, macroData._buttonId, b2, macroData._repeatMode, 0, 0, 0);
									flag = SaveMacroDataToMemory(deviceManager, buttondefined: true, b2, profileId);
								}
								else
								{
									ILogger val5 = logger;
									if (val5 != null)
									{
										val5.WriteError("SetMacroKey to FW -> WriteMacroData FAILED for Slot Number = " + b2, (string)null, (string)null, "SetMacroKey", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1082);
									}
								}
							}
							else
							{
								ILogger val6 = logger;
								if (val6 != null)
								{
									val6.WriteError("SetMacroKey: slotNumberAvailable == 0!!", (string)null, (string)null, "SetMacroKey", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1090);
								}
								flag = false;
							}
							continue;
						}
					}
				}
				for (byte b3 = 1; b3 < 11; b3++)
				{
					if (macrokeyMapIndexTable._macrokeyMapIndexDataRow._mouseInfoData[b3 - 1]._data1 == byte.MaxValue)
					{
						ILogger val7 = logger;
						if (val7 != null)
						{
							val7.WriteLine("SetMacroKey to FW -> NOT MACRO. Set button directly buttonId = " + b3, "SetMacroKey", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1111);
						}
						flag = SetButton(deviceManager, b3, macrokeyMapIndexTable._macrokeyMapIndexDataRow._mouseInfoData[b3 - 1]._data1, 0, 0, 0, 0);
						flag = SaveMacroDataToMemory(deviceManager, buttondefined: true, 0, profileId);
					}
				}
			}
			return flag;
		}

		public static bool WriteMacroData(DeviceManager deviceManager, byte slotNumber, ref IList<KeyActionData> mouseKeyActionList)
		{
			bool result = false;
			uint totalSizeOfkeyActions = (uint)(Enumerable.Count(mouseKeyActionList) * 6);
			byte totalNumOfKeyActions = (byte)Enumerable.Count(mouseKeyActionList);
			byte b = 0;
			byte b2 = 10;
			int num = 0;
			KeyActionData item = new KeyActionData
			{
				_totalNumOfKeyActions = totalNumOfKeyActions,
				_dummy = 0,
				_totalSizeOfkeyActions = totalSizeOfkeyActions
			};
			mouseKeyActionList.Insert(0, item);
			totalNumOfKeyActions = (byte)Enumerable.Count(mouseKeyActionList);
			byte b3 = 0;
			byte b4 = 0;
			num = totalNumOfKeyActions / 10 + 1;
			b2 = (byte)((totalNumOfKeyActions >= 10) ? 10 : totalNumOfKeyActions);
			b = 60;
			while (num > 0)
			{
				MacroKeySlot macroKeySlot = new MacroKeySlot();
				macroKeySlot._macroSlotRows[b3]._commandId = 64;
				macroKeySlot._macroSlotRows[b3]._macroKeySlotIndexId = (byte)(32 + (slotNumber - 1));
				macroKeySlot._macroSlotRows[b3]._totalDataLengthInPage = b;
				macroKeySlot._macroSlotRows[b3]._pageNumber = b3;
				for (byte b5 = 0; b5 < b2; b5++)
				{
					macroKeySlot._macroSlotRows[b3]._keyData[b5] = mouseKeyActionList[b4];
					b4++;
				}
				byte[] data = macroKeySlot._macroSlotRows[b3].ToByteArray();
				result = sendHid(deviceManager, data);
				b2 = (byte)(totalNumOfKeyActions - (b3 + 1) * b2);
				b3++;
				if (b2 >= 10)
				{
					b2 = 10;
				}
				b = (byte)(6 * b2);
				num--;
			}
			return result;
		}

		private static bool getUsedSlotsInfo(DeviceManager deviceManager, out List<byte> usedSlotNumbers)
		{
			bool flag = false;
			usedSlotNumbers = new List<byte>();
			for (byte b = 0; b <= 5; b++)
			{
				SetCurrentProfileNumber(deviceManager, (ProfileNo)b);
				IList<byte> list = createCommon(0, 192, 2);
				list.Add(0);
				byte[] data = finlizeCommon(list);
				byte[] array = Enumerable.Repeat((byte)0, 65).ToArray();
				flag = sendHid(deviceManager, data, out var inData, 5);
				if (flag)
				{
					if (inData != null && inData.Length == 65)
					{
						Array.Copy(inData, 5, array, 0, 30);
						ILogger val = logger;
						if (val != null)
						{
							val.WriteLine("get profile " + b + " buttons macro key info Success -> " + ArrayExtention.ByteArrayToHexString(inData), "getUsedSlotsInfo", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1229);
						}
						flag = true;
					}
					else
					{
						ILogger val2 = logger;
						if (val2 != null)
						{
							val2.WriteError("get profile " + b + " buttons macro key info inData Error -> ", (string)null, (string)null, "getUsedSlotsInfo", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1234);
						}
					}
				}
				for (int i = 0; i < 30; i++)
				{
					if (array[i] > 0 && array[i] <= 40)
					{
						usedSlotNumbers.Add(array[i]);
					}
				}
			}
			SetCurrentProfileNumber(deviceManager, ProfileNo.Profile_1);
			return flag;
		}

		public static bool MacroAlreadyExists(MacroData macroData, out byte slotNumber)
		{
			slotNumber = 0;
			return false;
		}

		public static bool ConvertMacroDataToMouseMacroKeyData(MacroData macroData, out IList<KeyActionData> mouseKeyActionList)
		{
			bool result = true;
			byte b = 0;
			int num = 0;
			int num2 = 0;
			mouseKeyActionList = new List<KeyActionData>();
			bool flag = false;
			bool flag2 = false;
			List<KeyActionData> list = new List<KeyActionData>();
			while (!flag)
			{
				for (int i = num; i < macroData._macroKeyDataList.Count; i++)
				{
					MacroKeyData macroKeyData = macroData._macroKeyDataList[i];
					if (macroKeyData._type == MacroKeyDataType.NormalKeyMake)
					{
						KeyActionData item = new KeyActionData
						{
							_type = MouseMacroKeyDataType.Keyboard,
							_delay0 = 0,
							_delay1 = 0
						};
						if (num2 > 0)
						{
							item._keyCode1 = list[num2 - 1]._keyCode1;
							item._keyCode2 = list[num2 - 1]._keyCode2;
							item._modifyKeyBitmap = list[num2 - 1]._modifyKeyBitmap;
						}
						if (IsModifierKey(macroKeyData._data0))
						{
							b = (item._modifyKeyBitmap = (byte)(b | (byte)GetModiferBit(macroKeyData._data0)));
						}
						else if (item._keyCode1 == 0)
						{
							item._keyCode1 = macroKeyData._data0;
						}
						else
						{
							item._keyCode2 = macroKeyData._data0;
						}
						list.Add(item);
						mouseKeyActionList.Add(item);
						num2++;
					}
					else if (macroKeyData._type == MacroKeyDataType.Delay)
					{
						if (num2 > 0)
						{
							KeyActionData item2 = new KeyActionData
							{
								_type = MouseMacroKeyDataType.Keyboard,
								_delay0 = macroKeyData._data0,
								_delay1 = macroKeyData._data1
							};
							if (num2 > 0)
							{
								item2._keyCode1 = list[num2 - 1]._keyCode1;
								item2._keyCode2 = list[num2 - 1]._keyCode2;
								item2._modifyKeyBitmap = list[num2 - 1]._modifyKeyBitmap;
								list.RemoveAt(num2 - 1);
								list.Insert(num2 - 1, item2);
								mouseKeyActionList.RemoveAt(num2 - 1);
								mouseKeyActionList.Insert(num2 - 1, item2);
							}
						}
						if (flag2)
						{
							flag2 = false;
							num = i + 1;
							break;
						}
					}
					else if (macroKeyData._type == MacroKeyDataType.NormalKeyBreak)
					{
						KeyActionData item3 = default;
						flag2 = true;
						item3._type = MouseMacroKeyDataType.Keyboard;
						item3._delay0 = 0;
						item3._delay1 = 0;
						if (num2 > 0)
						{
							item3._keyCode1 = list[num2 - 1]._keyCode1;
							item3._keyCode2 = list[num2 - 1]._keyCode2;
							item3._modifyKeyBitmap = list[num2 - 1]._modifyKeyBitmap;
							if (macroKeyData._data0 == list[num2 - 1]._keyCode1)
							{
								item3._keyCode1 = 0;
							}
							else if (macroKeyData._data0 == list[num2 - 1]._keyCode2)
							{
								item3._keyCode2 = 0;
							}
							else if (IsModifierKey(macroKeyData._data0))
							{
								byte b2 = (byte)GetModiferBit(macroKeyData._data0);
								b = (item3._modifyKeyBitmap = (byte)(b & ~b2));
							}
						}
						list.Add(item3);
						mouseKeyActionList.Add(item3);
						num2++;
					}
					else if (macroKeyData._type == MacroKeyDataType.End)
					{
						if (num2 > 0 && list[num2 - 1]._keyCode1 != 0)
						{
							KeyActionData item4 = new KeyActionData
							{
								_type = MouseMacroKeyDataType.Keyboard,
								_delay0 = 0,
								_delay1 = 0,
								_keyCode1 = 0,
								_keyCode2 = 0,
								_modifyKeyBitmap = 0
							};
							list.Add(item4);
							mouseKeyActionList.Add(item4);
							num2++;
						}
						flag = true;
					}
					if (mouseKeyActionList.Count == 199)
					{
						KeyActionData item4 = new KeyActionData
						{
							_type = MouseMacroKeyDataType.Keyboard,
							_delay0 = 0,
							_delay1 = 0,
							_keyCode1 = 0,
							_keyCode2 = 0,
							_modifyKeyBitmap = 0
						};
						list.Add(item4);
						mouseKeyActionList.Add(item4);
						num2++;
						flag = true;
						break;
					}
				}
			}
			return result;
		}

		private static ModifierBitMap GetModiferBit(ushort modifierKey)
		{
			return ((ModifierKeys)modifierKey) switch
			{
				ModifierKeys.Control => ModifierBitMap.LeftControl, 
				ModifierKeys.Menu => ModifierBitMap.LeftMenu, 
				ModifierKeys.Shift => ModifierBitMap.LeftShift, 
				ModifierKeys.LeftWindows => ModifierBitMap.LeftWindows, 
				ModifierKeys.RightControl => ModifierBitMap.RightControl, 
				ModifierKeys.RightMenu => ModifierBitMap.RightMenu, 
				ModifierKeys.RightShift => ModifierBitMap.RightShift, 
				ModifierKeys.RightWindows => ModifierBitMap.RightWindows, 
				_ => (ModifierBitMap)0, 
			};
		}

		public static bool IsKeyStrokeModifierKey(ushort virtualKey)
		{
			return Enum.IsDefined(typeof(KeyStrokeModifierKeys), virtualKey);
		}

		public static bool IsModifierKey(ushort virtualKey)
		{
			return Enum.IsDefined(typeof(ModifierKeys), virtualKey);
		}

		public static bool IsMacroKey(byte keyCode)
		{
			bool result = false;
			if (keyCode > 0 && keyCode <= 41)
			{
				result = true;
			}
			return result;
		}

		public static bool SetButton(DeviceManager deviceManager, byte buttonId, byte buttonFunction, byte repeatCounter, byte redefinedKeyType = 0, byte redefinedKeyCode_1 = 0, byte redefinedKeyCode_2 = 0)
		{
			bool result = false;
			IList<byte> list = createCommon(7, 64, 26);
			list.Add(0);
			list.Add(buttonId);
			list.Add(buttonFunction);
			list.Add(0);
			list.Add(repeatCounter);
			list.Add(redefinedKeyType);
			list.Add(redefinedKeyCode_1);
			list.Add(redefinedKeyCode_2);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				result = sendHid(deviceManager, data);
			}
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("SetButton: status : " + result + ", buttonID = " + buttonId + ", buttonFunction " + buttonFunction + ", Repeat counter = " + repeatCounter, "SetButton", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1542);
			}
			return result;
		}

		public static bool SaveMacroDataToMemory(DeviceManager deviceManager, bool buttondefined, byte slotNumber, ProfileNo profileNo)
		{
			bool result = false;
			IList<byte> list = createCommon(7, 64, 96);
			list.Add(0);
			list.Add((byte)deviceManager.PPid);
			list.Add((byte)(deviceManager.PPid >> 8));
			list.Add(0);
			list.Add(0);
			list.Add(Convert.ToByte(buttondefined));
			list.Add(slotNumber);
			list.Add(slotNumber);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				result = sendHid(deviceManager, data);
			}
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("SaveMacroDataToMemory: status = " + result + ", buttonDefined = " + buttondefined + ", slotNumber = " + slotNumber, "SaveMacroDataToMemory", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1572);
			}
			return result;
		}

		public static bool ButtonStatuRead(DeviceManager deviceManager, out bool is6Keys, out byte dpiNo)
		{
			is6Keys = false;
			dpiNo = 0;
			return false;
		}

		public static bool ButtonStatuRead(DeviceManager deviceManager, byte[] inData, out bool is6Keys, out byte dpiNo)
		{
			is6Keys = false;
			dpiNo = 0;
			return false;
		}

		public static bool ButtonVendorRead(DeviceManager deviceManager, byte[] inData, out bool isButton1, out bool isButton2, out bool isButton3, out bool isButton4, out bool isButton5, out bool isButton6, out bool isButton7, out bool isButton8, out bool isButton9, out bool isButton10)
		{
			bool result = true;
			isButton1 = false;
			isButton2 = false;
			isButton3 = false;
			isButton4 = false;
			isButton5 = false;
			isButton6 = false;
			isButton7 = false;
			isButton8 = false;
			isButton9 = false;
			isButton10 = false;
			if (inData != null && inData.Length == 65)
			{
				if (inData[5] == 176)
				{
					isButton1 = true;
				}
				else if (inData[6] == 176)
				{
					isButton2 = true;
				}
				else if (inData[7] == 176)
				{
					isButton3 = true;
				}
				else if (inData[8] == 176)
				{
					isButton4 = true;
				}
				else if (inData[9] == 176)
				{
					isButton5 = true;
				}
				else if (inData[10] == 176)
				{
					isButton6 = true;
				}
				else if (inData[11] == 176)
				{
					isButton7 = true;
				}
				else if (inData[12] == 176)
				{
					isButton8 = true;
				}
				else if (inData[13] == 176)
				{
					isButton9 = true;
				}
				else if (inData[14] == 176)
				{
					isButton10 = true;
				}
				else
				{
					result = false;
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		public static bool SetReportRate(DeviceManager deviceManager, ReportRate reportRate)
		{
			bool flag = false;
			IList<byte> list = createCommon(1, 64, 4);
			list.Add(0);
			list.Add((byte)reportRate);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				return sendHid(deviceManager, data);
			}
		}

		public static bool SetLODLevel(DeviceManager deviceManager, int lodLevel)
		{
			bool flag = false;
			IList<byte> list = createCommon(1, 64, 7);
			list.Add(0);
			list.Add((byte)lodLevel);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				return sendHid(deviceManager, data);
			}
		}

		public static bool SetDpi(DeviceManager deviceManager, byte currentDpiLevel, byte dpi1lowbyte, byte dpi1highbyte, byte dpi2lowbyte, byte dpi2highbyte, byte dpi3lowbyte, byte dpi3highbyte, byte dpi4lowbyte, byte dpi4highbyte, byte dpi5lowbyte, byte dpi5highbyte)
		{
			bool flag = false;
			IList<byte> list = createCommon(12, 64, 6);
			list.Add(0);
			list.Add(currentDpiLevel);
			list.Add(1);
			list.Add(dpi1lowbyte);
			list.Add(dpi1highbyte);
			list.Add(dpi2lowbyte);
			list.Add(dpi2highbyte);
			list.Add(dpi3lowbyte);
			list.Add(dpi3highbyte);
			list.Add(dpi4lowbyte);
			list.Add(dpi4highbyte);
			list.Add(dpi5lowbyte);
			list.Add(dpi5highbyte);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				return sendHid(deviceManager, data);
			}
		}

		public static bool ResetDefaults(DeviceManager deviceManager)
		{
			bool flag = false;
			IList<byte> list = createCommon(8, 64, 98);
			list.Add(0);
			list.Add(54);
			list.Add(49);
			list.Add(24);
			list.Add(56);
			list.Add(39);
			list.Add(152);
			list.Add(16);
			list.Add(148);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				return sendHid(deviceManager, data);
			}
		}

		public static MouseCalibrationStatus SensorCalibration(DeviceManager deviceManager)
		{
			MouseCalibrationStatus mouseCalibrationStatus = MouseCalibrationStatus.Running;
			if (initSensorCalibration(deviceManager))
			{
				while (mouseCalibrationStatus == MouseCalibrationStatus.Running)
				{
					mouseCalibrationStatus = getCalibrationStatus(deviceManager);
					ILogger val = logger;
					if (val != null)
					{
						val.WriteLine("SensorCalibration: status " + mouseCalibrationStatus, "SensorCalibration", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1780);
					}
					Thread.Sleep(1000);
				}
			}
			else
			{
				mouseCalibrationStatus = MouseCalibrationStatus.Fail;
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError("SensorCalibration: status " + mouseCalibrationStatus, (string)null, (string)null, "SensorCalibration", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1787);
				}
			}
			return mouseCalibrationStatus;
		}

		public static bool initSensorCalibration(DeviceManager deviceManager)
		{
			bool flag = false;
			IList<byte> list = createCommon(1, 64, 8);
			list.Add(0);
			list.Add(2);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				return sendHid(deviceManager, data);
			}
		}

		public static MouseCalibrationStatus getCalibrationStatus(DeviceManager deviceManager)
		{
			MouseCalibrationStatus result = MouseCalibrationStatus.Fail;
			IList<byte> list = createCommon(0, 192, 8);
			list.Add(0);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				Enumerable.Repeat((byte)0, 65).ToArray();
				if (sendHid(deviceManager, data, out var inData))
				{
					if (inData != null && inData.Length == 65)
					{
						result = (MouseCalibrationStatus)inData[5];
					}
					else
					{
						ILogger val = logger;
						if (val != null)
						{
							val.WriteError("getCalibrationStatus inData Error -> ", (string)null, (string)null, "getCalibrationStatus", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1838);
						}
					}
				}
			}
			return result;
		}

		public static bool SetDeviceInformation(DeviceManager deviceManager, MouseDeviceInfo mouseDeviceInfo, bool bProfileFunction, bool bLightingFunction, bool bButtonDefineFunction, int macroKeyData, int macroKeyName)
		{
			bool flag = false;
			IList<byte> list = createCommon(7, 64, 96);
			list.Add(0);
			list.Add((byte)deviceManager.PPid);
			list.Add((byte)(deviceManager.PPid >> 8));
			list.Add(Convert.ToByte(bProfileFunction));
			list.Add(Convert.ToByte(bLightingFunction));
			list.Add(Convert.ToByte(bButtonDefineFunction));
			list.Add(Convert.ToByte(macroKeyData));
			list.Add(Convert.ToByte(macroKeyName));
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				return sendHid(deviceManager, data);
			}
		}

		public static bool GetDeviceInformation(DeviceManager deviceManager, out MouseDeviceInfo mouseDeviceInfo)
		{
			bool flag = false;
			mouseDeviceInfo = default;
			IList<byte> list = createCommon(4, 192, 0);
			list.Add(0);
			list.Add(24);
			list.Add(37);
			list.Add(81);
			list.Add(50);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				byte[] array = Enumerable.Repeat((byte)0, 65).ToArray();
				flag = sendHid(deviceManager, data, out var inData);
				if (flag)
				{
					if (inData != null && inData.Length == 65)
					{
						Array.Copy(inData, 5, array, 0, 60);
						ILogger val = logger;
						if (val != null)
						{
							val.WriteLine("GetDeviceInformation Success -> " + ArrayExtention.ByteArrayToHexString(inData), "GetDeviceInformation", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1908);
						}
						mouseDeviceInfo = array.ToStruct<MouseDeviceInfo>();
						flag = true;
					}
					else
					{
						ILogger val2 = logger;
						if (val2 != null)
						{
							val2.WriteError("GetDeviceInformation inData Error -> ", (string)null, (string)null, "GetDeviceInformation", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1914);
						}
					}
				}
			}
			return flag;
		}

		public static bool GetBatteryStatus(DeviceManager deviceManager, out bool isConnected, out int batteryLevel)
		{
			bool flag = false;
			batteryLevel = 0;
			isConnected = false;
			IList<byte> list = createCommon(0, 192, 10);
			list.Add(0);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				flag = sendHid(deviceManager, data, out var inData);
				if (flag)
				{
					if (inData != null && inData.Length == 65)
					{
						if (inData[4] == 1)
						{
							isConnected = true;
						}
						else
						{
							isConnected = true;
						}
						batteryLevel = inData[5];
						flag = true;
					}
					else
					{
						ILogger val = logger;
						if (val != null)
						{
							val.WriteError("GetRFConnectionStatus inData Error -> ", (string)null, (string)null, "GetBatteryStatus", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1955);
						}
					}
				}
			}
			return flag;
		}

		public static bool GetRFConnectionStatus(DeviceManager deviceManager, out bool isConnected)
		{
			bool flag = false;
			isConnected = false;
			byte[] data = finlizeCommon(createCommon(0, 192, 9));
			lock (_deviceLock)
			{
				flag = sendHid(deviceManager, data, out var inData);
				if (flag)
				{
					if (inData != null && inData.Length == 65)
					{
						if (inData[5] == 204)
						{
							isConnected = true;
						}
						else
						{
							isConnected = false;
						}
						flag = true;
					}
					else
					{
						ILogger val = logger;
						if (val != null)
						{
							val.WriteError("GetRFConnectionStatus inData Error -> ", (string)null, (string)null, "GetRFConnectionStatus", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 1992);
						}
					}
				}
			}
			return flag;
		}

		public static bool GetRFBatteryStatus(DeviceManager deviceManager, out bool isConnected, out int iBatteryLevel, out bool isBatteryCharging, out bool isBatteryCritical, out bool isQuickCharging, out bool isEnduranceMode)
		{
			bool flag = false;
			iBatteryLevel = 0;
			isConnected = false;
			isBatteryCharging = false;
			isBatteryCritical = false;
			isQuickCharging = false;
			isEnduranceMode = false;
			IList<byte> list = createCommon(0, 192, 10);
			list.Add(0);
			list.Add(0);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				flag = sendHid(deviceManager, data, out var inData);
				if (flag)
				{
					if (inData != null && inData.Length == 65)
					{
						ILogger val = logger;
						if (val != null)
						{
							val.WriteLine("GetRFBatteryStatus() - 720M  inData =" + ArrayExtention.ByteArrayToHexString(inData), "GetRFBatteryStatus", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 2027);
						}
						if (inData[5] == 1)
						{
							isConnected = true;
						}
						iBatteryLevel = inData[11];
						if (inData[12] == 1)
						{
							isBatteryCharging = true;
						}
						if (inData[12] == 2 || inData[12] == 3)
						{
							isQuickCharging = true;
						}
						if (inData[13] == 1)
						{
							isEnduranceMode = true;
						}
						if (inData[8] == 1)
						{
							isBatteryCritical = true;
							iBatteryLevel = inData[11];
						}
						flag = true;
					}
					else
					{
						ILogger val2 = logger;
						if (val2 != null)
						{
							val2.WriteError("GetRFBatteryStatus inData Error -> ", (string)null, (string)null, "GetRFBatteryStatus", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 2071);
						}
					}
				}
				else if (inData != null)
				{
					ILogger val3 = logger;
					if (val3 != null)
					{
						val3.WriteLine("GetRFBatteryStatus() Failed!!inData =" + ArrayExtention.ByteArrayToHexString(inData), "GetRFBatteryStatus", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 2078);
					}
				}
			}
			return flag;
		}

		public static bool GetMacroSlotData(DeviceManager deviceManager, out byte[] inData, byte slotIndex, byte pageIndex, out bool bSlotEmpty)
		{
			bool flag = false;
			bSlotEmpty = true;
			inData = null;
			IList<byte> list = createCommon(4, 192, (byte)(slotIndex + 32));
			list.Add(0);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				flag = sendHid(deviceManager, data, out inData);
				if (flag)
				{
					if (inData != null && inData.Length == 65)
					{
						if (inData[5] != 0 && inData[5] != byte.MaxValue)
						{
							bSlotEmpty = false;
						}
						ILogger val = logger;
						if (val != null)
						{
							val.WriteLine("GetMacroSlotData Slot Index " + slotIndex + " pageIndex = " + pageIndex + " Success -> " + ArrayExtention.ByteArrayToHexString(inData), "GetMacroSlotData", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 2109);
						}
						flag = true;
					}
					else
					{
						ILogger val2 = logger;
						if (val2 != null)
						{
							val2.WriteError("GetMacroSlotData inData Error -> ", (string)null, (string)null, "GetMacroSlotData", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 2114);
						}
					}
				}
			}
			return flag;
		}

		public static bool GetMacroDataTable(DeviceManager deviceManager, out MacroDataTable macroDataTable)
		{
			macroDataTable = new MacroDataTable();
			lock (_deviceLock)
			{
				for (byte b = 0; b < 5; b++)
				{
					ILogger val = logger;
					if (val != null)
					{
						val.WriteLine("===================== START SLOT " + b + " Data ======================================", "GetMacroDataTable", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 2130);
					}
					byte b2 = 0;
					while (b2 < 21)
					{
						if (GetMacroSlotData(deviceManager, out var inData, b, b2, out var bSlotEmpty))
						{
							macroDataTable._macroSlots[b]._macroSlotRows[b2] = inData.ToStruct<MacroKeySlotDataRow>();
							macroDataTable._macroSlots[b]._isSlotEmpty = bSlotEmpty;
							b2++;
							continue;
						}
						return false;
					}
					ILogger val2 = logger;
					if (val2 != null)
					{
						val2.WriteLine("===================== END SLOT " + b + " Data ======================================", "GetMacroDataTable", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 2143);
					}
				}
			}
			return true;
		}

		private static void copyMacroKeyMapIndexDataTable(MacroKeyMapIndexDataTable srcTable, out MacroKeyMapIndexDataTable destTable)
		{
			destTable = new MacroKeyMapIndexDataTable();
			byte[] buffer = srcTable._macrokeyMapIndexDataRow.ToByteArray();
			destTable._macrokeyMapIndexDataRow = buffer.ToStruct<MacroKeyMapIndexDataRow>();
		}

		private static void copyMacroDataTable(MacroDataTable srcTable, out MacroDataTable destTable)
		{
			destTable = new MacroDataTable();
			for (int i = 0; i < srcTable._macroSlots.Length; i++)
			{
				for (int j = 0; j < srcTable._macroSlots[i]._macroSlotRows.Length; j++)
				{
					byte[] buffer = srcTable._macroSlots[i]._macroSlotRows[j].ToByteArray();
					destTable._macroSlots[i]._macroSlotRows[j] = buffer.ToStruct<MacroKeySlotDataRow>();
				}
			}
		}

		public static bool GetKeyMapIndexTable(DeviceManager deviceManager, out MacroKeyMapIndexDataTable macrokeyMapIndexTable)
		{
			bool flag = false;
			macrokeyMapIndexTable = new MacroKeyMapIndexDataTable();
			IList<byte> list = createCommon(0, 192, 2);
			list.Add(0);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				flag = sendHid(deviceManager, data, out var inData);
				if (flag)
				{
					if (inData != null && inData.Length == 65)
					{
						macrokeyMapIndexTable._macrokeyMapIndexDataRow = inData.ToStruct<MacroKeyMapIndexDataRow>();
						ILogger val = logger;
						if (val != null)
						{
							val.WriteLine("GetKeyMapIndexTable Slot Index  Success -> " + ArrayExtention.ByteArrayToHexString(inData), "GetKeyMapIndexTable", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 2199);
						}
						flag = true;
					}
					else
					{
						ILogger val2 = logger;
						if (val2 != null)
						{
							val2.WriteError("GetKeyMapIndexTable inData Error -> ", (string)null, (string)null, "GetKeyMapIndexTable", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 2204);
						}
					}
				}
			}
			return flag;
		}

		public static void LockDevice()
		{
			Monitor.Enter(_deviceLock);
		}

		public static void UnLockDevice()
		{
			Monitor.Exit(_deviceLock);
		}

		public static bool SetMotionDetectionStatus(DeviceManager deviceManager, byte motionDetectionStatus)
		{
			bool result = false;
			try
			{
				IList<byte> list = createCommon(1, 64, 22);
				list.Add(0);
				list.Add(motionDetectionStatus);
				byte[] data = finlizeCommon(list);
				lock (_deviceLock)
				{
					result = sendHid(deviceManager, data);
				}
			}
			catch (Exception)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteLine("SetMotionDetectionStatus failed", "SetMotionDetectionStatus", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 2240);
				}
			}
			return result;
		}

		public static bool SetEnduranceModeStatus(DeviceManager deviceManager, byte enduranceModeStatus)
		{
			bool result = false;
			try
			{
				IList<byte> list = createCommon(1, 64, 21);
				list.Add(0);
				list.Add(enduranceModeStatus);
				byte[] data = finlizeCommon(list);
				lock (_deviceLock)
				{
					result = sendHid(deviceManager, data);
				}
			}
			catch (Exception)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteLine("SetEnduranceModeStatus failed", "SetEnduranceModeStatus", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\MouseDevice.cs", 2264);
				}
			}
			return result;
		}

		public static bool SetDpiLevel(DeviceManager deviceManager, byte currentDpiLevel)
		{
			bool flag = false;
			IList<byte> list = createCommon(12, 64, 6);
			list.Add(0);
			list.Add(currentDpiLevel);
			list.Add(0);
			byte[] data = finlizeCommon(list);
			lock (_deviceLock)
			{
				return sendHid(deviceManager, data);
			}
		}
	}
	public static class MathExtensions
	{
		public static int Round(this int i, int nearest)
		{
			if (nearest <= 0 || nearest % 10 != 0)
			{
				return 200;
			}
			return (i + 5 * nearest / 10) / nearest * nearest;
		}
	}
	internal class SettingsDevice
	{
		[Flags]
		public enum SPIF
		{
			None = 0,
			SPIF_UPDATEINIFILE = 1,
			SPIF_SENDCHANGE = 2,
			SPIF_SENDWININICHANGE = SPIF_SENDCHANGE
		}

		public const int SM_SWAPBUTTON = 23;

		public const uint SPI_GETMOUSE = 3u;

		public const uint SPI_GETWHEELSCROLLCHARS = 108u;

		public const uint SPI_GETWHEELSCROLLLINES = 104u;

		public const uint SPI_SETMOUSE = 4u;

		public const uint SPI_SETMOUSEBUTTONSWAP = 33u;

		public const uint SPI_SETWHEELSCROLLCHARS = 109u;

		public const uint SPI_SETDOUBLECLICKTIME = 32u;

		public const uint SPI_SETWHEELSCROLLLINES = 105u;

		private static readonly ILogger logger;

		private DeviceManager _deviceManager;

		private Dictionary<string, object> _settings;

		private Dictionary<string, object> _userModeifiedOsSettings = new Dictionary<string, object>();

		private MouseDevice.MouseDeviceInfo _mouseDeviceInfo;

		private string _currentFirmwareVersion = "0.0.0.0";

		private string _currentWirelessDeviceFirmwareVersion = "0.0.0.0";

		private Action<Dictionary<string, object>> _settingsQueuer;

		private DeviceMetaDataDownloader _deviceMetaDataDownloader;

		private DeviceUpdateMetaData _deviceUpdateMetaData;

		private MacroProcessor _macroProcessor;

		private nuint _deviceHandle;

		private ushort _lastMakeCode;

		private string _extractDirectory = "";

		private string _localDownloadFilePath = "";

		private bool _isUpdateInProgress;

		public int _dpiLevel1;

		public int _dpiLevel2;

		public int _dpiLevel3;

		public int _dpiLevel4;

		public int _dpiLevel5;

		public bool _motionDetectModeStatus;

		public bool _enduranceModeStatus;

		public int currentDpiValue;

		private static X509Certificate2 PublicCert;

		internal string CurrentFirmwareVersion => _currentFirmwareVersion;

		internal string CurrentWirelessDeviceFirmwareVersion => _currentWirelessDeviceFirmwareVersion;

		internal bool IsRepetitionSupported => true;

		internal bool IsRepeatXNumberOfTimesSupported => false;

		[DllImport("user32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SystemParametersInfo(uint uiAction, uint uiParam, nint pvParam, SPIF fWinIni);

		[DllImport("user32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SystemParametersInfo(uint uiAction, uint uiParam, uint pvParam, SPIF fWinIni);

		[DllImport("user32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SystemParametersInfo(uint uiAction, uint uiParam, ref uint pvParam, SPIF fWinIni);

		[DllImport("user32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SystemParametersInfo(uint uiAction, uint uiParam, uint[] pvParam, SPIF fWinIni);

		[DllImport("user32.dll")]
		private static extern int GetSystemMetrics(int nIndex);

		[DllImport("user32.dll")]
		private static extern uint GetDoubleClickTime();

		static SettingsDevice()
		{
			logger = LoggerFactory.LoggerInstance;
		}

		public SettingsDevice(DeviceManager deviceManager)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("SettingsDevice Entered", ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 129);
			}
			_deviceManager = deviceManager;
			_settingsQueuer = _deviceManager.SynchronizedQueue.RegisterCallBack<Dictionary<string, object>>(settingsDuplicateEntryFinderCallBack, settingsEntryProcessorCallBack);
			SnowMouseFirmwareUpdater.SnowMouseFirmwareUpdaterStatusEvent += onMouseFirmwareUpdaterStatusEvent;
			SnowMouseFirmwareUpdater.SnowMouseFirmwareUpdaterProgressEvent += onMouseFirmwareUpdaterProgressEvent;
			SnowMouseFirmwareUpdater.Initialize();
			MouseWmSettingChangeNotifier.MouseWmSettingChangeUpdateEvent += onMouseWmSettingChangeUpdateEvent;
			MouseWmSettingChangeNotifier.Initialize();
		}

		private void initDefaultsSettings()
		{
			MouseWmSettingChangeNotifier.SetInterfaceName(_deviceManager.InterfaceName);
			_dpiLevel1 = _mouseDeviceInfo._dpiLevel1HighByte * 256 + _mouseDeviceInfo._dpiLevel1LowByte;
			_dpiLevel2 = _mouseDeviceInfo._dpiLevel2HighByte * 256 + _mouseDeviceInfo._dpiLevel2LowByte;
			_dpiLevel3 = _mouseDeviceInfo._dpiLevel3HighByte * 256 + _mouseDeviceInfo._dpiLevel3LowByte;
			_dpiLevel4 = _mouseDeviceInfo._dpiLevel4HighByte * 256 + _mouseDeviceInfo._dpiLevel4LowByte;
			_dpiLevel5 = _mouseDeviceInfo._dpiLevel5HighByte * 256 + _mouseDeviceInfo._dpiLevel5LowByte;
			_motionDetectModeStatus = _mouseDeviceInfo._motionDetectionStatus == 1;
			_enduranceModeStatus = _mouseDeviceInfo._enduranceModeStatus == 1;
			_settings = new Dictionary<string, object>
			{
				{ "PollingRateDelay", false },
				{ "PollingRateDelaySelectedIndex", 0 },
				{ "SleepTimer", false },
				{ "SleepTimerSelectedIndex", 0 },
				{ "LOD", _mouseDeviceInfo._currentLODSetting },
				{ "DPI1", true },
				{ "DPI2", true },
				{ "DPI3", true },
				{ "DPI4", true },
				{ "DPI5", true },
				{ "DPI1XY", _dpiLevel1 },
				{ "DPI2XY", _dpiLevel2 },
				{ "DPI3XY", _dpiLevel3 },
				{ "DPI4XY", _dpiLevel4 },
				{ "DPI5XY", _dpiLevel5 },
				{ "MotionDetectModeStatus", _motionDetectModeStatus },
				{ "EnduranceModeStatus", _enduranceModeStatus }
			};
		}

		private bool settingsDuplicateEntryFinderCallBack(Dictionary<string, object> settings, Dictionary<string, object>[] settingsToCompareArray, IEnumerable<object> allValues)
		{
			if (settings.Count > 0)
			{
				if (settingsToCompareArray.Length != 0)
				{
					foreach (Dictionary<string, object> dictionary in settingsToCompareArray)
					{
						if (settings.Count == dictionary.Count && !settings.Except(dictionary).Any())
						{
							return true;
						}
					}
				}
				return false;
			}
			return true;
		}

		private void settingsEntryProcessorCallBack(Dictionary<string, object> settings)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			bool flag7 = false;
			bool flag8 = false;
			currentDpiValue = _mouseDeviceInfo._currentDPILevel;
			try
			{
				int num = _mouseDeviceInfo._dpiLevel1HighByte * 256 + _mouseDeviceInfo._dpiLevel1LowByte;
				int num2 = _mouseDeviceInfo._dpiLevel2HighByte * 256 + _mouseDeviceInfo._dpiLevel2LowByte;
				int num3 = _mouseDeviceInfo._dpiLevel3HighByte * 256 + _mouseDeviceInfo._dpiLevel3LowByte;
				int num4 = _mouseDeviceInfo._dpiLevel4HighByte * 256 + _mouseDeviceInfo._dpiLevel4LowByte;
				int num5 = _mouseDeviceInfo._dpiLevel5HighByte * 256 + _mouseDeviceInfo._dpiLevel5LowByte;
				byte b = _mouseDeviceInfo._dpiLevel1LowByte;
				byte b2 = _mouseDeviceInfo._dpiLevel1HighByte;
				byte b3 = _mouseDeviceInfo._dpiLevel2LowByte;
				byte b4 = _mouseDeviceInfo._dpiLevel2HighByte;
				byte b5 = _mouseDeviceInfo._dpiLevel3LowByte;
				byte b6 = _mouseDeviceInfo._dpiLevel3HighByte;
				byte b7 = _mouseDeviceInfo._dpiLevel4LowByte;
				byte b8 = _mouseDeviceInfo._dpiLevel4HighByte;
				byte b9 = _mouseDeviceInfo._dpiLevel5LowByte;
				byte b10 = _mouseDeviceInfo._dpiLevel5HighByte;
				MouseDevice.SetCurrentProfileNumber(_deviceManager, MouseDevice.ProfileNo.Profile_1);
				foreach (KeyValuePair<string, object> setting in settings)
				{
					object value14;
					if (setting.Key == "PollingRateDelaySelectedIndex" || setting.Key == "PollingRateDelay")
					{
						if (!flag6)
						{
							flag6 = true;
							MouseDevice.ReportRate reportRate = MouseDevice.ReportRate.MS_1;
							if (_settings.TryGetValue("PollingRateDelay", out var value) && (bool)value && _settings.TryGetValue("PollingRateDelaySelectedIndex", out var value2))
							{
								reportRate = (MouseDevice.ReportRate)(int)value2;
							}
							if ((uint)_mouseDeviceInfo._currentReportRate != (uint)reportRate && MouseDevice.SetReportRate(_deviceManager, reportRate))
							{
								flag7 = true;
								_mouseDeviceInfo._currentReportRate = (byte)reportRate;
							}
						}
					}
					else if (setting.Key == "EnableMouseAcceleration")
					{
						if (!(bool)setting.Value)
						{
							SystemParametersInfo(4u, 0u, new uint[3], SPIF.SPIF_UPDATEINIFILE | SPIF.SPIF_SENDCHANGE);
							continue;
						}
						SystemParametersInfo(4u, 0u, new uint[3] { 6u, 10u, 1u }, SPIF.SPIF_UPDATEINIFILE | SPIF.SPIF_SENDCHANGE);
					}
					else if (setting.Key == "SwitchButtons")
					{
						bool uiParam = (bool)setting.Value;
						SystemParametersInfo(33u, uiParam ? 1u : 0u, null, SPIF.SPIF_UPDATEINIFILE | SPIF.SPIF_SENDCHANGE);
					}
					else if (setting.Key == "Tilt")
					{
						uint uiParam2 = (uint)(((int)setting.Value + 1) * 2);
						SystemParametersInfo(109u, uiParam2, null, SPIF.SPIF_UPDATEINIFILE | SPIF.SPIF_SENDCHANGE);
					}
					else if (setting.Key == "DoubleClick")
					{
						uint uiParam3 = 900u;
						if ((int)setting.Value == 1)
						{
							uiParam3 = 725u;
						}
						else if ((int)setting.Value == 2)
						{
							uiParam3 = 550u;
						}
						else if ((int)setting.Value == 3)
						{
							uiParam3 = 375u;
						}
						else if ((int)setting.Value == 4)
						{
							uiParam3 = 200u;
						}
						SystemParametersInfo(32u, uiParam3, null, SPIF.SPIF_UPDATEINIFILE | SPIF.SPIF_SENDCHANGE);
					}
					else if (setting.Key == "Scroll")
					{
						uint uiParam4 = (uint)(int)setting.Value;
						SystemParametersInfo(105u, uiParam4, null, SPIF.SPIF_UPDATEINIFILE | SPIF.SPIF_SENDCHANGE);
					}
					else if (setting.Key == "LOD")
					{
						byte b11 = 6;
						if ((int)setting.Value == 1)
						{
							b11 = 2;
						}
						if (_mouseDeviceInfo._currentLODSetting != b11 && MouseDevice.SetLODLevel(_deviceManager, b11))
						{
							_mouseDeviceInfo._currentLODSetting = b11;
							flag7 = true;
						}
					}
					else if (setting.Key == "DPI1XY")
					{
						if (flag)
						{
							continue;
						}
						int num6 = num;
						if (settings.TryGetValue("DPI1XY", out var value3))
						{
							num = ((int)value3).Round(100);
							if (num != num6)
							{
								flag8 = true;
								b = (byte)(num / 100);
								b2 = (byte)(num / 100 / 256);
							}
						}
						flag = true;
					}
					else if (setting.Key == "DPI2XY")
					{
						if (flag2)
						{
							continue;
						}
						int num7 = num2;
						if (settings.TryGetValue("DPI2XY", out var value4))
						{
							num2 = ((int)value4).Round(100);
							if (num2 != num7)
							{
								flag8 = true;
								b3 = (byte)(num2 / 100);
								b4 = (byte)(num2 / 100 / 256);
							}
						}
						flag2 = true;
					}
					else if (setting.Key == "DPI3XY")
					{
						if (flag3)
						{
							continue;
						}
						int num8 = num3;
						if (settings.TryGetValue("DPI3XY", out var value5))
						{
							num3 = ((int)value5).Round(100);
							if (num3 != num8)
							{
								flag8 = true;
								b5 = (byte)(num3 / 100);
								b6 = (byte)(num3 / 100 / 256);
							}
						}
						flag3 = true;
					}
					else if (setting.Key == "DPI4XY")
					{
						if (flag4)
						{
							continue;
						}
						int num9 = num4;
						if (settings.TryGetValue("DPI4XY", out var value6))
						{
							num4 = ((int)value6).Round(100);
							if (num4 != num9)
							{
								flag8 = true;
								b7 = (byte)(num4 / 100);
								b8 = (byte)(num4 / 100 / 256);
							}
						}
						flag4 = true;
					}
					else if (setting.Key == "DPI5XY")
					{
						if (flag5)
						{
							continue;
						}
						int num10 = num5;
						if (settings.TryGetValue("DPI5XY", out var value7))
						{
							num5 = ((int)value7).Round(100);
							if (num5 != num10)
							{
								flag8 = true;
								b9 = (byte)(num5 / 100);
								b10 = (byte)(num5 / 100 / 256);
							}
						}
						flag5 = true;
					}
					else if (setting.Key == "MotionDetectModeStatus")
					{
						byte b12 = 0;
						if (_settings.TryGetValue("MotionDetectModeStatus", out var value8))
						{
							if ((bool)value8)
							{
								b12 = 1;
							}
							if (_mouseDeviceInfo._motionDetectionStatus != b12 && MouseDevice.SetMotionDetectionStatus(_deviceManager, b12))
							{
								_mouseDeviceInfo._motionDetectionStatus = b12;
								flag7 = true;
							}
						}
					}
					else if (setting.Key == "EnduranceModeStatus")
					{
						byte b13 = 0;
						if (_settings.TryGetValue("EnduranceModeStatus", out var value9))
						{
							if ((bool)value9)
							{
								b13 = 1;
							}
							if (_mouseDeviceInfo._enduranceModeStatus != b13 && MouseDevice.SetEnduranceModeStatus(_deviceManager, b13))
							{
								_mouseDeviceInfo._enduranceModeStatus = b13;
								flag7 = true;
							}
						}
					}
					else if (setting.Key == "DPI1")
					{
						if (_settings.TryGetValue("DPI1", out var value10) && (bool)value10)
						{
							currentDpiValue = 0;
						}
					}
					else if (setting.Key == "DPI2")
					{
						if (_settings.TryGetValue("DPI2", out var value11) && (bool)value11)
						{
							currentDpiValue = 1;
						}
					}
					else if (setting.Key == "DPI3")
					{
						if (_settings.TryGetValue("DPI3", out var value12) && (bool)value12)
						{
							currentDpiValue = 2;
						}
					}
					else if (setting.Key == "DPI4")
					{
						if (_settings.TryGetValue("DPI4", out var value13) && (bool)value13)
						{
							currentDpiValue = 3;
						}
					}
					else if (setting.Key == "DPI5" && _settings.TryGetValue("DPI5", out value14) && (bool)value14)
					{
						currentDpiValue = 4;
					}
				}
				if (flag8)
				{
					flag7 = true;
					if (MouseDevice.SetDpi(_deviceManager, _mouseDeviceInfo._currentDPILevel, b, b2, b3, b4, b5, b6, b7, b8, b9, b10))
					{
						_mouseDeviceInfo._dpiLevel1LowByte = b;
						_mouseDeviceInfo._dpiLevel1HighByte = b2;
						_mouseDeviceInfo._dpiLevel2LowByte = b3;
						_mouseDeviceInfo._dpiLevel2HighByte = b4;
						_mouseDeviceInfo._dpiLevel3LowByte = b5;
						_mouseDeviceInfo._dpiLevel3HighByte = b6;
						_mouseDeviceInfo._dpiLevel4LowByte = b7;
						_mouseDeviceInfo._dpiLevel4HighByte = b8;
						_mouseDeviceInfo._dpiLevel5LowByte = b9;
						_mouseDeviceInfo._dpiLevel5HighByte = b10;
					}
				}
				if (flag7)
				{
					MouseDevice.SetDeviceInformation(_deviceManager, _mouseDeviceInfo, bProfileFunction: true, bLightingFunction: false, bButtonDefineFunction: false, 0, 0);
				}
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteLine("settingsEntryProcessorCallBack failed -> Message" + ex.Message, "settingsEntryProcessorCallBack", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 570);
				}
				if (!string.IsNullOrEmpty(ex.StackTrace))
				{
					ILogger val2 = logger;
					if (val2 != null)
					{
						val2.WriteLine("settingsEntryProcessorCallBack Failed -> StackTrace - " + ex.StackTrace, "settingsEntryProcessorCallBack", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 573);
					}
				}
			}
		}

		private void SetCurrentDpiLevel(string newDpiLevel)
		{
			MouseDevice.SetDpiLevel(_deviceManager, Convert.ToByte(newDpiLevel.ToString(), 16));
			_mouseDeviceInfo._currentDPILevel = Convert.ToByte(newDpiLevel.ToString(), 16);
		}

		private void ReadOSLevelSettings()
		{
			try
			{
				uint doubleClickTime = GetDoubleClickTime();
				if ((int)doubleClickTime <= 200)
				{
					doubleClickTime = 4u;
				}
				else if ((int)doubleClickTime <= 375)
				{
					doubleClickTime = 3u;
				}
				else
				{
					doubleClickTime = (((int)doubleClickTime <= 550) ? 2u : (((int)doubleClickTime <= 725) ? 1u : 0u));
				}
				_settings["DoubleClick"] = (int)doubleClickTime;
				_deviceManager.FireSendMessage("event:DoubleClick:" + _settings["DoubleClick"]);
				_settings["SwitchButtons"] = Convert.ToBoolean(GetSystemMetrics(23));
				_deviceManager.FireSendMessage("event:SwitchButtons:" + _settings["SwitchButtons"]);
				uint[] array = new uint[3];
				if (SystemParametersInfo(3u, 0u, array, SPIF.None))
				{
					_settings["EnableMouseAcceleration"] = Convert.ToBoolean(array[2]);
					_deviceManager.FireSendMessage("event:EnableMouseAcceleration:" + _settings["EnableMouseAcceleration"]);
				}
				if (SystemParametersInfo(108u, 0u, ref doubleClickTime, SPIF.None))
				{
					_settings["Tilt"] = (int)(doubleClickTime / 2 - 1);
					_deviceManager.FireSendMessage("event:Tilt:" + _settings["Tilt"]);
				}
				if (SystemParametersInfo(104u, 0u, ref doubleClickTime, SPIF.None))
				{
					_settings["Scroll"] = (int)doubleClickTime;
					_deviceManager.FireSendMessage("event:Scroll:" + _settings["Scroll"]);
				}
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteLine("ReadOSLevelSettings Failed -> Message - " + ex.Message, "ReadOSLevelSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 641);
				}
				if (!string.IsNullOrEmpty(ex.StackTrace))
				{
					ILogger val2 = logger;
					if (val2 != null)
					{
						val2.WriteLine("ReadOSLevelSettings Failed -> StackTrace - " + ex.StackTrace, "ReadOSLevelSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 644);
					}
				}
			}
		}

		public void UpdateSettings(IDictionary<string, string> settings)
		{
			lock (this)
			{
				try
				{
					if (settings != null)
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						foreach (KeyValuePair<string, object> setting in _settings)
						{
							switch (setting.Key)
							{
							case "EnableMouseAcceleration":
							case "SwitchButtons":
							case "Tilt":
							case "Scroll":
							case "DoubleClick":
								_deviceManager.FireSendMessage("event:" + setting.Key + ":" + setting.Value);
								continue;
							}
							if (settings.ContainsKey(setting.Key))
							{
								object obj;
								object objA = (obj = setting.Value);
								bool result2;
								if (int.TryParse(settings[setting.Key], out var result))
								{
									obj = result;
								}
								else if (bool.TryParse(settings[setting.Key], out result2))
								{
									obj = result2;
								}
								if (!object.Equals(objA, obj))
								{
									dictionary.Add(setting.Key, obj);
								}
							}
						}
						if (dictionary.Count <= 0)
						{
							return;
						}
						foreach (KeyValuePair<string, object> item in dictionary)
						{
							_settings[item.Key] = item.Value;
						}
						_settingsQueuer(dictionary);
					}
					else
					{
						initDefaultsSettings();
						_settingsQueuer(_settings);
						ReadOSLevelSettings();
					}
				}
				catch (Exception)
				{
				}
			}
		}

		public void Start()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Expected Obj, but got Unknown
			lock (this)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteLine("Start Entered", "Start", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 716);
				}
				_isUpdateInProgress = false;
				MouseDevice.GetDeviceInformation(_deviceManager, out _mouseDeviceInfo);
				parseFirmwareVersion();
				UpdateSettings(null);
				if (MacroEngine.Initialize())
				{
					int num = 0;
					while (num < 500)
					{
						_deviceHandle = MacroEngine.FindHidDeviceHandle(_deviceManager.PVid, _deviceManager.PPid, (ushort)65, (ushort)65, (ushort)1, (ushort)65280);
						if (_deviceHandle != UIntPtr.Zero)
						{
							_macroProcessor = MacroEngine.GetMacroProcessorForDevice(_deviceHandle, (GetKeyActionCallback)null, (GetKeyActionCallbackHid)getKeyActionCallbackHid);
							ILogger val2 = logger;
							if (val2 != null)
							{
								val2.WriteLine("AW620M-Start().GetKeyactioncallbackHid Success!!", "Start", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 736);
							}
							break;
						}
						num++;
						Thread.Sleep(10);
					}
				}
				_deviceMetaDataDownloader = new DeviceMetaDataDownloader(_deviceManager.PVid, _deviceManager.PPid);
				_deviceMetaDataDownloader.DownloadMetaDataCompleteEvent += onDownloadMetaDataCompleteEvent;
				_deviceMetaDataDownloader.DownloadFileProgressEvent += onDownloadFileProgressEvent;
				_deviceMetaDataDownloader.DownloadFileCompleteEvent += onDownloadFileCompleteEvent;
				_deviceMetaDataDownloader.Start();
				sendSkuColorMessage();
				sendDpiNoChangedMessage();
			}
		}

		public void Stop()
		{
			lock (this)
			{
				if (_deviceHandle != UIntPtr.Zero)
				{
					MacroEngine.RemoveMacroProcessorForDevice(_deviceHandle);
					_deviceHandle = UIntPtr.Zero;
				}
				if (_deviceMetaDataDownloader != null)
				{
					_deviceMetaDataDownloader.Stop();
					_deviceMetaDataDownloader = null;
				}
			}
		}

		private KeyAction getKeyActionCallbackHid(byte[] hidData, long timeStamp, out ushort makeCode, out ushort flags, out ushort vKey, out uint message, out uint extraInformation)
		{
			KeyAction result = null;
			makeCode = 0;
			flags = 0;
			vKey = 0;
			message = 0u;
			extraInformation = 0u;
			try
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteLine("AW620M-> hidData: " + ArrayExtention.ByteArrayToHexString(hidData), "getKeyActionCallbackHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 793);
				}
				if (hidData[6] == 250)
				{
					ILogger val2 = logger;
					if (val2 != null)
					{
						val2.WriteLine("getKeyActionCallbackHid failed - hidData = " + ArrayExtention.ByteArrayToHexString(hidData), "getKeyActionCallbackHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 797);
					}
					return result;
				}
				if (hidData[1] == 192 && hidData[2] == 7)
				{
					if (hidData[3] == 10)
					{
						MouseDevice.MouseDeviceInfo mouseDeviceInfo;
						bool isButton;
						bool isButton2;
						bool isButton3;
						bool isButton4;
						bool isButton5;
						bool isButton6;
						bool isButton7;
						bool isButton8;
						bool isButton9;
						bool isButton10;
						if (hidData[13] == 66 || hidData[13] == 71)
						{
							ILogger val3 = logger;
							if (val3 != null)
							{
								val3.WriteLine("DPI Level Changed Up ", "getKeyActionCallbackHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 808);
							}
							if (MouseDevice.GetDeviceInformation(_deviceManager, out mouseDeviceInfo))
							{
								_mouseDeviceInfo._currentDPILevel = mouseDeviceInfo._currentDPILevel;
								sendDpiNoChangedMessage();
							}
						}
						else if (hidData[14] == 67)
						{
							ILogger val4 = logger;
							if (val4 != null)
							{
								val4.WriteLine("DPI Level Changed Down ", "getKeyActionCallbackHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 818);
							}
							if (MouseDevice.GetDeviceInformation(_deviceManager, out mouseDeviceInfo))
							{
								_mouseDeviceInfo._currentDPILevel = mouseDeviceInfo._currentDPILevel;
								sendDpiNoChangedMessage();
							}
						}
						else if (MouseDevice.ButtonVendorRead(_deviceManager, hidData, out isButton, out isButton2, out isButton3, out isButton4, out isButton5, out isButton6, out isButton7, out isButton8, out isButton9, out isButton10))
						{
							if (isButton)
							{
								makeCode = 1;
							}
							else if (isButton2)
							{
								makeCode = 2;
							}
							else if (isButton3)
							{
								makeCode = 3;
							}
							else if (isButton4)
							{
								makeCode = 4;
							}
							else if (isButton5)
							{
								makeCode = 5;
							}
							else if (isButton6)
							{
								makeCode = 6;
							}
							else if (isButton7)
							{
								makeCode = 7;
							}
							else if (isButton8)
							{
								makeCode = 8;
							}
							else if (isButton9)
							{
								makeCode = 9;
							}
							else if (isButton10)
							{
								makeCode = 10;
							}
							ILogger val5 = logger;
							if (val5 != null)
							{
								val5.WriteLine("Make for Disable key pressed : Key Number : " + makeCode, "getKeyActionCallbackHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 850);
							}
							_lastMakeCode = makeCode;
							IList<ActionPerKey> currentActionsPerKey = _deviceManager.MacroDevice.CurrentActionsPerKey;
							if (currentActionsPerKey != null)
							{
								int keyId = makeCode;
								ActionPerKey actionPerKey = currentActionsPerKey.FirstOrDefault((ActionPerKey d) => d.KeyID == keyId);
								if (actionPerKey != null)
								{
									ActionPerMode actionPerMode = actionPerKey.ActionPerMode.FirstOrDefault((ActionPerMode m) => m.Macro.ActionType == ActionType.Shorcut || m.Macro.ActionType == ActionType.TextBlock);
									if (actionPerMode != null)
									{
										result = actionPerMode.Macro;
									}
								}
							}
						}
						else if (_lastMakeCode != 0)
						{
							ILogger val6 = logger;
							if (val6 != null)
							{
								val6.WriteLine("Break for Disable key pressed : Key Number : " + _lastMakeCode, "getKeyActionCallbackHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 875);
							}
							makeCode = _lastMakeCode;
							flags = 1;
							_lastMakeCode = 0;
							IList<ActionPerKey> currentActionsPerKey2 = _deviceManager.MacroDevice.CurrentActionsPerKey;
							if (currentActionsPerKey2 != null)
							{
								int keyId2 = makeCode;
								ActionPerKey actionPerKey2 = currentActionsPerKey2.FirstOrDefault((ActionPerKey d) => d.KeyID == keyId2);
								if (actionPerKey2 != null)
								{
									ActionPerMode actionPerMode2 = actionPerKey2.ActionPerMode.FirstOrDefault((ActionPerMode m) => m.Macro.ActionType == ActionType.Shorcut || m.Macro.ActionType == ActionType.TextBlock);
									if (actionPerMode2 != null)
									{
										result = actionPerMode2.Macro;
									}
								}
							}
						}
					}
				}
				else if (hidData[1] == 192 && hidData[2] == 9)
				{
					if (!_isUpdateInProgress)
					{
						if (hidData[5] == 204)
						{
							_deviceManager.ConnectionModeChanged(1);
							_deviceManager.DeviceConnectionDetector.IsConnected = true;
						}
						else
						{
							_deviceManager.DeviceConnectionDetector.IsConnected = false;
						}
					}
					ILogger val7 = logger;
					if (val7 != null)
					{
						val7.WriteLine("Setting Connect/Disconnect : " + hidData[5], "getKeyActionCallbackHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 914);
					}
				}
				else if (hidData[1] == 192 && hidData[2] == 10 && !_deviceManager.DeviceConnectionDetector._batteryLevelCheckInProgress)
				{
					int num = 0;
					bool flag = false;
					bool flag2 = false;
					bool flag3 = false;
					num = hidData[11];
					if (hidData[12] == 1)
					{
						flag = true;
					}
					if (hidData[12] == 2 || hidData[12] == 3)
					{
						flag2 = true;
					}
					if (hidData[13] == 1)
					{
						flag3 = true;
					}
					if (hidData[8] == 1)
					{
						num = hidData[11];
					}
					if (flag != _deviceManager.DeviceConnectionDetector.IsBatteryCharging)
					{
						_deviceManager.DeviceConnectionDetector.IsBatteryCharging = flag;
						if (!_deviceManager.DeviceConnectionDetector.IsWireless)
						{
							_deviceManager.FireSendMessage("response:GetBatteryChargingStatus:" + (flag ? "true" : "false"));
						}
					}
					if (flag2 != _deviceManager.DeviceConnectionDetector.IsBatteryQCCharging)
					{
						_deviceManager.DeviceConnectionDetector.IsBatteryQCCharging = flag2;
						_deviceManager.FireSendMessage("response:GetQCBatteryChargingStatus:" + (flag2 ? "true" : "false"));
					}
					bool flag4 = false;
					if (flag3 != _deviceManager.DeviceConnectionDetector.IsEndurancemodeON)
					{
						flag4 = true;
						_deviceManager.DeviceConnectionDetector.IsEndurancemodeON = flag3;
						_deviceManager.FireSendMessage("response:EnduranceModeStarted:" + (flag3 ? "true" : "false"));
					}
					if (num != _deviceManager.DeviceConnectionDetector.BatteryLevel)
					{
						flag4 = true;
						_deviceManager.DeviceConnectionDetector.BatteryLevel = num;
						_deviceManager.FireSendMessage("FW EVENT response:GetBatteryLevelStatus:" + _deviceManager.DeviceConnectionDetector.BatteryLevel);
					}
					else
					{
						ILogger val8 = logger;
						if (val8 != null)
						{
							val8.WriteLine($"AW620M-> iBatteryLevel: {num}", "getKeyActionCallbackHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 994);
						}
					}
					if (flag4)
					{
						_deviceManager.DeviceConnectionDetector.UpdateBatteryState();
					}
				}
			}
			catch (Exception)
			{
				ILogger val9 = logger;
				if (val9 != null)
				{
					val9.WriteLine("getKeyActionCallback Hid failed", "getKeyActionCallbackHid", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1002);
				}
			}
			return result;
		}

		private void sendDpiNoChangedMessage()
		{
			if (_deviceManager.ConnectionMode == DeviceConnectionMode.Usb)
			{
				_deviceManager.FireSendMessage("event:DpiNoChanged:" + (_mouseDeviceInfo._currentDPILevel + 1));
			}
		}

		public void ProcessMessage(string message)
		{
			switch (message)
			{
			case "cmd:GetDeviceColor":
				sendSkuColorMessage();
				return;
			case "cmd:IsWireless":
				_deviceManager.FireSendMessage("response:IsWireless:" + (_deviceManager.DeviceConnectionDetector.IsWireless ? "true" : "false"));
				return;
			case "cmd:GetBatteryLevelStatus":
			{
				string message2 = "FW EVENT response:GetBatteryLevelStatus:" + _deviceManager.DeviceConnectionDetector.BatteryLevel;
				_deviceManager.FireSendMessage(message2);
				ILogger val = logger;
				if (val != null)
				{
					val.WriteLine("Comm DLL: cmd:GetBatteryLevelStatus Received. Call GetBatteryLevel", "ProcessMessage", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1031);
				}
				_deviceManager.DeviceConnectionDetector.GetBatteryLevel(bReportAlways: true);
				return;
			}
			case "cmd:FireConfigurationChanged":
				_deviceManager.FireConfigurationChanged(ConfigElement.UIAssets);
				return;
			case "cmd:GetCurrentFirmwareVersion":
				_deviceManager.FireSendMessage("response:GetCurrentFirmwareVersion:" + _currentFirmwareVersion);
				_deviceManager.FireSendMessage("response:GetCurrentWirelessDeviceFirmwareVersion:" + _currentWirelessDeviceFirmwareVersion);
				return;
			case "cmd:CheckForUpdate":
				if (_deviceMetaDataDownloader != null)
				{
					_deviceMetaDataDownloader.DownloadMetaData();
				}
				return;
			case "cmd:UpdateFirmware":
				if (_deviceMetaDataDownloader != null && _deviceUpdateMetaData != null)
				{
					_isUpdateInProgress = true;
					_deviceMetaDataDownloader.DownloadFile(_deviceUpdateMetaData.BaseURL + _deviceUpdateMetaData.File);
				}
				return;
			case "cmd:UpdateFirmwareWirelessDevice":
				if (_deviceMetaDataDownloader != null && _deviceUpdateMetaData != null)
				{
					_isUpdateInProgress = true;
					_deviceMetaDataDownloader.DownloadFile(_deviceUpdateMetaData.BaseURL + _deviceUpdateMetaData.WirelessDeviceFile);
				}
				return;
			case "cmd:UpdateFirmwareDone":
				_isUpdateInProgress = false;
				_deviceManager.DeviceRepository.UnmarkDeviceForFirmwareUpdateProcess(_deviceManager, forceRemoveAndDiscover: true);
				return;
			case "cmd:ResetDevice":
				MouseDevice.ResetDefaults(_deviceManager);
				_deviceManager.FireSendMessage("response:ResetDevice:NoRestartRequired");
				return;
			case "cmd:StartCalibration":
			{
				MouseDevice.MouseCalibrationStatus mouseCalibrationStatus = MouseDevice.SensorCalibration(_deviceManager);
				if (mouseCalibrationStatus == MouseDevice.MouseCalibrationStatus.Finished)
				{
					_deviceManager.FireSendMessage("response:StartCalibration:true");
				}
				else
				{
					_deviceManager.FireSendMessage("response:StartCalibration:false:" + mouseCalibrationStatus);
				}
				return;
			}
			case "cmd:GetCurrentDPILevel":
				sendDpiNoChangedMessage();
				return;
			case "cmd:ReadOSLevelSettings":
				ReadOSLevelSettings();
				return;
			}
			if (message.Contains("cmd:SystemThemeSaved:"))
			{
				List<string> list = message.Split(':').ToList();
				if (Enumerable.Count(list) != 3)
				{
					return;
				}
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				if (Convert.ToInt32(list[2]) == 1)
				{
					foreach (KeyValuePair<string, object> userModeifiedOsSetting in _userModeifiedOsSettings)
					{
						_settings[userModeifiedOsSetting.Key] = _userModeifiedOsSettings[userModeifiedOsSetting.Key];
						dictionary.Add(userModeifiedOsSetting.Key, userModeifiedOsSetting.Value);
					}
				}
				_userModeifiedOsSettings.Clear();
				if (dictionary.Count > 0)
				{
					_settingsQueuer(dictionary);
				}
				return;
			}
			if (message.Contains("cmd:NewDpiSet:"))
			{
				List<string> list2 = message.Split(':').ToList();
				if (Enumerable.Count(list2) == 3)
				{
					string currentDpiLevel = list2[2];
					SetCurrentDpiLevel(currentDpiLevel);
				}
				return;
			}
			List<string> list3 = message.Split(':').ToList();
			if (Enumerable.Count(list3) == 3)
			{
				if (list3[1] == "EnableMouseAcceleration" || list3[1] == "SwitchButtons")
				{
					_userModeifiedOsSettings[list3[1]] = Convert.ToBoolean(list3[2]);
				}
				else if (list3[1] == "DoubleClick" || list3[1] == "Tilt" || list3[1] == "Scroll")
				{
					_userModeifiedOsSettings[list3[1]] = Convert.ToInt32(list3[2]);
				}
			}
		}

		private void parseFirmwareVersion()
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("parseFirmwareVersion Entered ", "parseFirmwareVersion", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1137);
			}
			_currentFirmwareVersion = _mouseDeviceInfo._fwVerByte0.ToString("X") + "." + _mouseDeviceInfo._fwVerByte1.ToString("X") + "." + _mouseDeviceInfo._fwVerByte2.ToString("X") + "." + _mouseDeviceInfo._fwVerByte3.ToString("X");
			_currentWirelessDeviceFirmwareVersion = _mouseDeviceInfo._rfMouseFWVerByte0.ToString("X") + "." + _mouseDeviceInfo._rfMouseFWVerByte1.ToString("X") + "." + _mouseDeviceInfo._rfMouseFWVerByte2.ToString("X") + "." + _mouseDeviceInfo._rfMouseFWVerByte3.ToString("X");
		}

		private void onDownloadMetaDataCompleteEvent(object sender, byte[] data, string errorString, HttpStatusCode httpStatusCode)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("onDownloadMetaDataCompleteEvent Entered ", "onDownloadMetaDataCompleteEvent", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1147);
			}
			if (data != null && httpStatusCode == HttpStatusCode.OK)
			{
				try
				{
					MetadataSignatureVerifier.LoadPublicCertificate(ref PublicCert);
					SecureJson secureJson = JsonConvert.DeserializeObject<SecureJson>(Encoding.UTF8.GetString(data));
					if (secureJson == null || secureJson.JsonData == null || PublicCert == null || !MetadataSignatureVerifier.ValidateSignature(secureJson.JsonData, secureJson.Signature, PublicCert))
					{
						ILogger val2 = logger;
						if (val2 != null)
						{
							val2.WriteError("Invalid JSON to decrypt", (string)null, (string)null, "onDownloadMetaDataCompleteEvent", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1167);
						}
						_deviceManager.FireSendMessage("response:UpdateFirmware:InvalidMetadataFile:" + _deviceManager.Name);
						_deviceManager.FireSendMessage("response:CheckForUpdateDone");
						return;
					}
					DeviceUpdateMetaData deviceUpdateMetaData = JsonConvert.DeserializeObject<DeviceUpdateMetaData>(Encoding.UTF8.GetString(secureJson.JsonData));
					lock (this)
					{
						_deviceUpdateMetaData = deviceUpdateMetaData;
					}
					if ((_deviceManager.ConnectionMode == DeviceConnectionMode.BootloaderWired || _deviceManager.ConnectionMode == DeviceConnectionMode.BootloaderWireless) && _deviceUpdateMetaData != null && !_isUpdateInProgress)
					{
						ILogger val3 = logger;
						if (val3 != null)
						{
							val3.WriteLine("[BOOTLOADER] onDownloadMetaDataCompleteEvent -> ConnectionMode=" + _deviceManager.ConnectionMode, "onDownloadMetaDataCompleteEvent", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1174);
						}
						string message = "cmd:UpdateFirmware";
						ProcessMessage(message);
						return;
					}
					string text = _mouseDeviceInfo._fwVerByte0 + "." + _mouseDeviceInfo._fwVerByte1 + "." + _mouseDeviceInfo._fwVerByte2 + "." + _mouseDeviceInfo._fwVerByte3;
					string[] array = _deviceUpdateMetaData.Version.Split('.');
					byte.TryParse(array[0], NumberStyles.AllowHexSpecifier, null, out var result);
					byte.TryParse(array[1], NumberStyles.AllowHexSpecifier, null, out var result2);
					byte.TryParse(array[2], NumberStyles.AllowHexSpecifier, null, out var result3);
					byte.TryParse(array[3], NumberStyles.AllowHexSpecifier, null, out var result4);
					string text2 = result + "." + result2 + "." + result3 + "." + result4;
					string text3 = _mouseDeviceInfo._rfMouseFWVerByte0 + "." + _mouseDeviceInfo._rfMouseFWVerByte1 + "." + _mouseDeviceInfo._rfMouseFWVerByte2 + "." + _mouseDeviceInfo._rfMouseFWVerByte3;
					string text4 = "0.0.0.0";
					if (!string.IsNullOrEmpty(_deviceUpdateMetaData.WirelessDeviceVersion))
					{
						string[] array2 = _deviceUpdateMetaData.WirelessDeviceVersion.Split('.');
						byte.TryParse(array2[0], NumberStyles.AllowHexSpecifier, null, out var result5);
						byte.TryParse(array2[1], NumberStyles.AllowHexSpecifier, null, out var result6);
						byte.TryParse(array2[2], NumberStyles.AllowHexSpecifier, null, out var result7);
						byte.TryParse(array2[3], NumberStyles.AllowHexSpecifier, null, out var result8);
						text4 = result5 + "." + result6 + "." + result7 + "." + result8;
					}
					if (text != text2 || text3 != text4)
					{
						if (text != "0.0.0.0")
						{
							Version version = new Version(text2);
							Version version2 = new Version(text);
							if (version > version2)
							{
								_deviceManager.FireSendMessage("response:NewFirmwareVersion:" + _deviceUpdateMetaData.Version);
							}
						}
						if (text3 != "0.0.0.0")
						{
							Version version3 = new Version(text4);
							Version version4 = new Version(text3);
							if (version3 > version4)
							{
								_deviceManager.FireSendMessage("response:NewWirelessDeviceFirmwareVersion:" + _deviceUpdateMetaData.WirelessDeviceVersion);
							}
						}
					}
				}
				catch (Exception ex)
				{
					ILogger val4 = logger;
					if (val4 != null)
					{
						val4.WriteError("onDownloadMetaDataCompleteEvent exception: " + ex, (string)null, (string)null, "onDownloadMetaDataCompleteEvent", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1261);
					}
					_deviceManager.FireSendMessage("response:UpdateFirmware:InvalidMetadataFile:" + _deviceManager.Name);
				}
			}
			_deviceManager.FireSendMessage("response:CheckForUpdateDone");
		}

		private void onDownloadFileProgressEvent(object sender, int progressPercentage)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("onDownloadFileProgressEvent Entered ", "onDownloadFileProgressEvent", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1271);
			}
			_deviceManager.FireSendMessage("response:UpdateFirmware:FileDownloadProgress:" + progressPercentage);
		}

		private void onDownloadFileCompleteEvent(object sender, string localDownloadFilePath, HttpStatusCode httpStatusCode)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("onDownloadFileCompleteEvent Entered ", "onDownloadFileCompleteEvent", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1277);
			}
			if (httpStatusCode != HttpStatusCode.OK)
			{
				DeviceManager deviceManager = _deviceManager;
				int num = (int)httpStatusCode;
				deviceManager.FireSendMessage("response:UpdateFirmware:FileDownloadError:" + num);
			}
			else if (_deviceManager.InterfaceName != null)
			{
				startUpdateProcess(localDownloadFilePath);
			}
		}

		private void startUpdateProcess(string localDownloadFilePath)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("startUpdateProcess Entered ", "startUpdateProcess", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1291);
			}
			string text = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
			_deviceManager.FireSendMessage("response:UpdateFirmware:FileExtractProgress:" + 10);
			try
			{
				ZipFile.ExtractToDirectory(localDownloadFilePath, text);
				_extractDirectory = text;
				if (!DellDigitalSignatureVerifier.Singleton.IsFolderContentDellSigned(text, "*.exe,*.dll"))
				{
					_deviceManager.FireSendMessage("response:UpdateFirmware:InvalidFirmwareFile:" + _deviceManager.Name);
					DeleteFWFiles();
					return;
				}
				_deviceManager.FireSendMessage("response:UpdateFirmware:FileExtractProgress:" + 100);
			}
			catch (Exception ex)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex.Message, (string)null, (string)null, "startUpdateProcess", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1311);
				}
				_deviceManager.FireSendMessage("response:UpdateFirmware:FileExtractError:" + ex.HResult);
				return;
			}
			MouseDevice.LockDevice();
			try
			{
				string[] files = Directory.GetFiles(text, "*.exe");
				if (files != null && files.Length != 0)
				{
					string updaterExeFullPath = files[0];
					string text2 = "";
					_deviceManager.DeviceRepository.MarkDeviceForFirmwareUpdateProcess(_deviceManager);
					if (_deviceManager.Model == "0x4ec0_GregorDongle")
					{
						text2 = "610M";
					}
					else if (_deviceManager.Model == "0x4e9e_Snow")
					{
						text2 = "510M";
					}
					else if (_deviceManager.Model == "0x4e9f_Tyrion")
					{
						text2 = "310M";
					}
					else if (_deviceManager.Model == "0x3029_AW720MDongle")
					{
						text2 = "720M";
					}
					else if (_deviceManager.Model == "0x302D_AW620MDongle")
					{
						text2 = "AW620M_BROADCAST";
					}
					if (string.IsNullOrEmpty(text2))
					{
						_deviceManager.DeviceRepository.UnmarkDeviceForFirmwareUpdateProcess(_deviceManager, forceRemoveAndDiscover: false);
						_deviceManager.FireSendMessage("response:UpdateFirmware:UpdateError:" + 7);
						DeleteFWFiles();
					}
					else if (!SnowMouseFirmwareUpdater.StartUpdater(updaterExeFullPath, text, text2, _deviceManager.InterfaceName))
					{
						_deviceManager.DeviceRepository.UnmarkDeviceForFirmwareUpdateProcess(_deviceManager, forceRemoveAndDiscover: false);
						_deviceManager.FireSendMessage("response:UpdateFirmware:UpdateError:" + 5);
						DeleteFWFiles();
					}
				}
				else
				{
					_deviceManager.DeviceRepository.UnmarkDeviceForFirmwareUpdateProcess(_deviceManager, forceRemoveAndDiscover: false);
					_deviceManager.FireSendMessage("response:UpdateFirmware:UpdateError:" + 6);
					DeleteFWFiles();
				}
			}
			catch (Exception ex2)
			{
				ILogger val3 = logger;
				if (val3 != null)
				{
					val3.WriteLine(ex2.Message, "startUpdateProcess", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1365);
				}
			}
			finally
			{
				MouseDevice.UnLockDevice();
			}
		}

		private void DeleteFWFiles()
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("DeleteFWFiles Entered ", "DeleteFWFiles", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1376);
			}
			Thread.Sleep(100);
			if (File.Exists(_localDownloadFilePath))
			{
				File.Delete(_localDownloadFilePath);
			}
			if (Directory.Exists(_extractDirectory))
			{
				Directory.Delete(_extractDirectory, recursive: true);
			}
		}

		private void onMouseWmSettingChangeUpdateEvent(string interfaceName)
		{
			if (_deviceManager.InterfaceName != null && interfaceName == _deviceManager.InterfaceName)
			{
				ReadOSLevelSettings();
			}
		}

		private void onMouseFirmwareUpdaterStatusEvent(SnowMouseFirmwareUpdaterStatus status, string interfaceName)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("onMouseFirmwareUpdaterStatusEvent Entered ", "onMouseFirmwareUpdaterStatusEvent", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1400);
			}
			if (interfaceName == _deviceManager.InterfaceName)
			{
				switch (status)
				{
				case SnowMouseFirmwareUpdaterStatus.Start:
					_deviceManager.FireSendMessage("response:UpdateFirmware:UpdateProgress:" + 0);
					break;
				case SnowMouseFirmwareUpdaterStatus.Success:
					_deviceManager.FireSendMessage("response:UpdateFirmware:UpdateDone");
					DeleteFWFiles();
					break;
				default:
				{
					DeviceManager deviceManager = _deviceManager;
					int num = (int)status;
					deviceManager.FireSendMessage("response:UpdateFirmware:UpdateError:" + num);
					DeleteFWFiles();
					break;
				}
				}
			}
		}

		private void onMouseFirmwareUpdaterProgressEvent(int progress, string interfaceName)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("onMouseFirmwareUpdaterProgressEvent Entered ", "onMouseFirmwareUpdaterProgressEvent", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1422);
			}
			if (interfaceName == _deviceManager.InterfaceName)
			{
				_deviceManager.FireSendMessage("response:UpdateFirmware:UpdateProgress:" + progress);
			}
		}

		internal IList<CustomAction> GetCustomActions()
		{
			if (_deviceManager.Model == "0x4e9d_Gregor" || _deviceManager.Model == "0x4e9e_Snow" || _deviceManager.Model == "0x4e9f_Tyrion" || _deviceManager.Model == "0x4ec0_GregorDongle" || _deviceManager.Model == "0x3029_AW720MDongle" || _deviceManager.Model == "0x3028_AW720M" || _deviceManager.Model == "0x302D_AW620MDongle" || _deviceManager.Model == "0x302E_AW620M")
			{
				List<CustomAction> list = new List<CustomAction>();
				string text = "Disable the button assigned";
				string text2 = "Sniper mode is the lowest DPI from your Mouse settings";
				string text3 = "Assign left click to any buttons other than the primary and secondary buttons";
				string text4 = "Assign right click to any buttons other than the primary and secondary buttons";
				string text5 = "Assign Button 3 to the selected button";
				string text6 = "Assign Button 4 to the selected button";
				string text7 = "Assign Button 5 to the selected button";
				CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
				string twoLetterISOLanguageName = currentUICulture.TwoLetterISOLanguageName;
				string name = currentUICulture.Name;
				name.ToLower();
				twoLetterISOLanguageName.ToLower();
				switch (twoLetterISOLanguageName)
				{
				case "ar":
					text = "تعطيل الزر";
					text2 = "وضع Sniper هو أقل DPI من إعدادات الماوس";
					text3 = "تعيين النقر بالزر الأيسر لأي أزرار غير الزرين الرئيسي والثانوي";
					text4 = "تعيين النقر بالزر الأيمن لأي أزرار غير الزرين الرئيسي والثانوي";
					text5 = "تعيين الزر 3 للزر المحدد";
					text6 = "تعيين الزر 4 للزر المحدد";
					text7 = "تعيين الزر 5 للزر المحدد";
					break;
				case "de":
					text = "Deaktivieren Sie die Schaltfläche";
					text2 = "Der Scharfschützenmodus ist die niedrigste DPI in Ihren Mauseinstellungen";
					text3 = "Linksklick einer beliebigen Taste zuweisen, die nicht die primäre oder sekundäre Maustaste ist";
					text4 = "Rechtsklick einer beliebigen Taste zuweisen, die nicht die primäre oder sekundäre Maustaste ist";
					text5 = "Taste 3 der ausgewählten Taste zuweisen";
					text6 = "Taste 4 der ausgewählten Taste zuweisen";
					text7 = "Taste 5 der ausgewählten Taste zuweisen";
					break;
				case "da":
					text = "Deaktiver knappen";
					text2 = "Sniper-tilstand er den laveste DPI fra dine Mus-indstillinger";
					text3 = "Tildel venstreklik til andre knapper end de primære og sekundære knapper";
					text4 = "Tildel højreklik til andre knapper end de primære og sekundære knapper";
					text5 = "Tildel Knap 3 til den valgte knap";
					text6 = "Tildel Knap 4 til den valgte knap";
					text7 = "Tildel Knap 5 til den valgte knap";
					break;
				case "fi":
					text = "Poista painike käytöstä";
					text2 = "Sniper-tila on alhaisin DPI hiiren asetuksista";
					text3 = "Liitä napsautus mihin tahansa muuhun painikkeeseen kuin ykkös- ja kakkospainikkeeseen";
					text4 = "Liitä napsautus kakkospainikkeella mihin tahansa muuhun painikkeeseen kuin ykkös- ja kakkospainikkeeseen";
					text5 = "Liitä painike 3 valittuun painikkeeseen";
					text6 = "Liitä painike 4 valittuun painikkeeseen";
					text7 = "Liitä painike 5 valittuun painikkeeseen";
					break;
				case "it":
					text = "Disabilita il pulsante";
					text2 = "La modalità Cecchino è il DPI più basso tra le impostazioni del mouse";
					text3 = "Assegna il clic sinistro a qualsiasi pulsante diverso dal pulsante principale e secondario";
					text4 = "Assegna il clic destro a qualsiasi pulsante diverso dal pulsante principale e secondario";
					text5 = "Assegna il pulsante 3 al pulsante selezionato";
					text6 = "Assegna il pulsante 4 al pulsante selezionato";
					text7 = "Assegna il pulsante 5 al pulsante selezionato";
					break;
				case "ja":
					text = "ボタンを無効にする";
					text2 = "スナイパーモードはマウスの設定から最も低いDPIです";
					text3 = "左クリック操作をプライマリー/セカンダリー ボタン以外のボタンに割り当てる";
					text4 = "右クリック操作をプライマリー/セカンダリー ボタン以外のボタンに割り当てる";
					text5 = "ボタン3を選択したボタンに割り当てる";
					text6 = "ボタン4を選択したボタンに割り当てる";
					text7 = "ボタン5を選択したボタンに割り当てる";
					break;
				case "fr":
					text = "Désactiver le bouton";
					text2 = "Le mode Sniper est le DPI le plus bas parmi les paramètres de votre souris.";
					text3 = "Affecter le clic gauche à n’importe quel bouton autre que les boutons primaire et secondaire";
					text4 = "Affecter le clic droit à n’importe quel bouton autre que les boutons primaire et secondaire";
					text5 = "Affecter le bouton\u00a03 au bouton sélectionné";
					text6 = "Affecter le bouton\u00a04 au bouton sélectionné";
					text7 = "Affecter le bouton\u00a05 au bouton sélectionné";
					break;
				case "el":
					text = "Απενεργοποιήστε το κουμπί";
					text2 = "Η λειτουργία Sniper είναι η χαμηλότερη τιμή DPI από τις ρυθμίσεις του ποντικιού σας";
					text3 = "Εκχωρήστε το αριστερό κλικ σε οποιαδήποτε κουμπιά εκτός από τα πρωτεύοντα και τα δευτερεύοντα κουμπιά";
					text4 = "Εκχωρήστε το δεξί κλικ σε οποιαδήποτε κουμπιά εκτός από τα πρωτεύοντα και τα δευτερεύοντα κουμπιά";
					text5 = "Εκχωρήστε το Κουμπί 3 στο επιλεγμένο κουμπί";
					text6 = "Εκχωρήστε το Κουμπί 4 στο επιλεγμένο κουμπί";
					text7 = "Εκχωρήστε το Κουμπί 5 στο επιλεγμένο κουμπί";
					break;
				case "es":
					text = "Deshabilitar el botón";
					text2 = "El modo francotirador es el DPI más bajo de la configuración de su mouse";
					text3 = "Asignar clic izquierdo a cualquier botón que no sea el botón primario o secundario";
					text4 = "Asignar clic derecho a cualquier botón que no sea el botón primario o secundario";
					text5 = "Asignar Botón 3 al botón seleccionado";
					text6 = "Asignar Botón 4 al botón seleccionado";
					text7 = "Asignar Botón 5 al botón seleccionado";
					break;
				case "ko":
					text = "할당된 버튼을 비활성화합니다";
					text2 = "스나이퍼 모드는 마우스 설정에서 가장 낮은 DPI입니다";
					text3 = "기본 및 보조 버튼 이외의 버튼에 왼쪽 클릭을 할당합니다";
					text4 = "기본 및 보조 버튼 이외의 버튼에 오른쪽 클릭을 할당합니다";
					text5 = "선택된 버튼에 버튼 3을 할당합니다";
					text6 = "선택된 버튼에 버튼 4를 할당합니다";
					text7 = "선택된 버튼에 버튼 5를 할당합니다";
					break;
				case "nb":
					text = "Deaktiver den tilordnede knappen";
					text2 = "Snikskyttermodus har den laveste DPI-en i innstillingene for musen";
					text3 = "Tildel venstreklikk til en hvilken som helst annen knapp enn primær- eller sekundærknappen";
					text4 = "Tildel høyreklikk til en hvilken som helst annen knapp enn primær- eller sekundærknappen";
					text5 = "Tilordne knapp 3 til den valgte knappen";
					text6 = "Tilordne knapp 4 til den valgte knappen";
					text7 = "Tilordne knapp 5 til den valgte knappen";
					break;
				case "nl":
					text = "De toegewezen knop uitschakelen";
					text2 = "Sluipschutter-modus is de laagste DPI in uw muisinstellingen";
					text3 = "Links klikken toewijzen aan een andere knop dan de linker- of rechtermuisknop";
					text4 = "Rechts klikken toewijzen aan een andere knop dan de linker- of rechtermuisknop";
					text5 = "Knop 3 toewijzen aan de geselecteerde knop";
					text6 = "Knop 4 toewijzen aan de geselecteerde knop";
					text7 = "Knop 5 toewijzen aan de geselecteerde knop";
					break;
				case "pl":
					text = "Wyłącz przypisany przycisk";
					text2 = "Tryb Sniper ma najniższą wartość DPI w ustawieniach myszy";
					text3 = "Przypisz lewy przycisk myszy do przycisków innych niż podstawowy lub pomocniczy";
					text4 = "Przypisz prawy przycisk myszy do przycisków innych niż podstawowy lub pomocniczy";
					text5 = "Przypisz Przycisk 3 do wybranego przycisku";
					text6 = "Przypisz Przycisk 4 do wybranego przycisku";
					text7 = "Przypisz Przycisk 5 do wybranego przycisku";
					break;
				case "pt":
					text = "Desativar o botão atribuído";
					text2 = "O modo Sniper tem o DPI mais baixo das configurações do seu mouse";
					text3 = "Atribuir clique esquerdo a qualquer botão que não seja os botões primário e secundário";
					text4 = "Atribuir clique direito a qualquer botão que não seja os botões primário e secundário";
					text5 = "Atribuir o botão 3 ao botão selecionado";
					text6 = "Atribuir o botão 4 ao botão selecionado";
					text7 = "Atribuir o botão 5 ao botão selecionado";
					break;
				case "ru":
					text = "Отключить назначенную кнопку";
					text2 = "В режиме снайпера самый низкий уровень разрешения (DPI)";
					text3 = "Назначить левый клик любым кнопкам, кроме основных и вспомогательных кнопок";
					text4 = "Назначить правый клик любым кнопкам, кроме основных и вспомогательных кнопок";
					text5 = "Назначить кнопку 3 выбранной кнопке";
					text6 = "Назначить кнопку 4 выбранной кнопке";
					text7 = "Назначить кнопку 5 выбранной кнопке";
					break;
				case "sv":
					text = "Avaktivera den tilldelade knappen";
					text2 = "Krypläge är det lägsta DPI-värdet i musinställningarna";
					text3 = "Tilldela vänsterklick till någon annan knapp än musens vänster- eller högerknapp";
					text4 = "Tilldela högerklick till någon annan knapp än musens vänster- eller högerknapp";
					text5 = "Tilldela knapp 3 till vald knapp";
					text6 = "Tilldela knapp 4 till vald knapp";
					text7 = "Tilldela knapp 5 till vald knapp";
					break;
				case "tr":
					text = "Atanmış düğmeyi devre dışı bırak";
					text2 = "Sniper modu, Fare ayarlarınızdaki en düşük DPI'ya sahip moddur";
					text3 = "Birincil ve ikincil düğme dışındaki herhangi bir düğmeye sol tıklama işlevi atayın";
					text4 = "Birincil ve ikincil düğme dışındaki herhangi bir düğmeye sağ tıklama işlevi atayın";
					text5 = "Düğme 3'ü seçili düğmeye ata";
					text6 = "Düğme 4'ü seçili düğmeye ata";
					text7 = "Düğme 5'i seçili düğmeye ata";
					break;
				case "zh":
					switch (name)
					{
					case "zh-hant":
					case "zh-cht":
						text = "禁用該按鈕";
						text2 = "狙擊模式是鼠標設置中最低的DPI";
						text3 = "指派左鍵至主要及次要按鈕以外的任何按鈕";
						text4 = "指派右鍵至主要及次要按鈕以外的任何按鈕";
						text5 = "指派按鈕 3 至選取的按鈕";
						text6 = "指派按鈕 4 至選取的按鈕";
						text7 = "指派按鈕 5 至選取的按鈕";
						break;
					default:
						text = "禁用该按钮";
						text2 = "狙击模式是鼠标设置中最低的DPI";
						text3 = "将左键单击操作分配给除主按钮和辅助按钮以外的任何按钮";
						text4 = "将右键单击操作分配给除主按钮和辅助按钮以外的任何按钮";
						text5 = "将按钮 3 分配给选中的按钮";
						text6 = "将按钮 4 分配给选中的按钮";
						text7 = "将按钮 5 分配给选中的按钮";
						break;
					}
					break;
				default:
					text = "Disable the Button assigned";
					text2 = "Sniper mode is the lowest DPI from your Mouse settings";
					text3 = "Assign left click to any buttons other than the primary and secondary buttons";
					text4 = "Assign right click to any buttons other than the primary and secondary buttons";
					text5 = "Assign Button 3 to the selected button";
					text6 = "Assign Button 4 to the selected button";
					text7 = "Assign Button 5 to the selected button";
					break;
				}
				CustomAction item = new CustomAction(new Guid("{C2572AE1-A383-4CB5-9EFB-C673309D7495}"), LocaleHelper.Instance.GetString("SniperMode.Text"), new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, text2);
				list.Add(item);
				CustomAction item2 = new CustomAction(new Guid("{2822A1FD-C63D-45AC-B7BD-BC4C0477C159}"), LocaleHelper.Instance.GetString("DisableButton.Text"), new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, text);
				list.Add(item2);
				CustomAction item3 = new CustomAction(new Guid("{8BA8E175-234B-4724-A91B-07CD5DC374EB}"), LocaleHelper.Instance.GetString("LeftClick.Text"), new int[8] { 3, 4, 5, 6, 7, 8, 9, 10 }, text3);
				list.Add(item3);
				CustomAction item4 = new CustomAction(new Guid("{E9173E4C-5BD3-4086-8EF2-C00487C981C9}"), LocaleHelper.Instance.GetString("RightClick.Text"), new int[8] { 3, 4, 5, 6, 7, 8, 9, 10 }, text4);
				list.Add(item4);
				CustomAction item5 = new CustomAction(new Guid("{75F21A7E-55D4-4A8C-A0D9-C799D7F15B17}"), LocaleHelper.Instance.GetString("MouseButton3.Text"), new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, text5);
				list.Add(item5);
				CustomAction item6 = new CustomAction(new Guid("{13F734D4-3E37-4216-9102-3027B321DF5C}"), LocaleHelper.Instance.GetString("MouseButton4.Text"), new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, text6);
				list.Add(item6);
				CustomAction item7 = new CustomAction(new Guid("{5A6A1345-E3C0-414E-BFEA-056053BA6952}"), LocaleHelper.Instance.GetString("MouseButton5.Text"), new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, text7);
				list.Add(item7);
				return list;
			}
			return null;
		}

		private void sendSkuColorMessage()
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("sendSkuColorMessage Entered ", "sendSkuColorMessage", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Device\\SettingsDevice.cs", 1710);
			}
			int skucolor = _mouseDeviceInfo._skucolor;
			string message = "response:GetDeviceColor:" + skucolor;
			_deviceManager.FireSendMessage(message);
		}
	}
	internal static class ArrayExtention
	{
		private static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public static string ByteArrayToHexString(byte[] Bytes)
		{
			StringBuilder stringBuilder = new StringBuilder(Bytes.Length * 2);
			string text = "0123456789ABCDEF";
			foreach (byte b in Bytes)
			{
				stringBuilder.Append(text[b >> 4]);
				stringBuilder.Append(text[b & 0xF]);
				stringBuilder.Append(',');
			}
			return stringBuilder.ToString();
		}

		public static byte[] ToByteArray<T>(this T structure) where T : struct
		{
			byte[] array = new byte[Marshal.SizeOf(structure)];
			GCHandle gCHandle = default;
			try
			{
				gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
				Marshal.StructureToPtr(structure, gCHandle.AddrOfPinnedObject(), fDeleteOld: false);
				return array;
			}
			finally
			{
				if (gCHandle.IsAllocated)
				{
					gCHandle.Free();
				}
			}
		}

		public static T ToStruct<T>(this byte[] buffer) where T : struct
		{
			T result = default;
			GCHandle gCHandle = default;
			try
			{
				gCHandle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
				result = Marshal.PtrToStructure<T>(gCHandle.AddrOfPinnedObject());
				return result;
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "ToStruct", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Mouse\\ProfileDevice.cs", 76);
				}
			}
			finally
			{
				if (gCHandle.IsAllocated)
				{
					gCHandle.Free();
				}
			}
			return result;
		}
	}
	internal class ProfileDevice
	{
		private DeviceManager _deviceManager;

		public ProfileDevice(DeviceManager deviceManager)
		{
			_deviceManager = deviceManager;
		}

		public void Start()
		{
		}

		public void Stop()
		{
		}

		public Result GetMaxNumberOfProfiles(out int maxNumOfProfiles)
		{
			maxNumOfProfiles = 0;
			return Result.Failure;
		}

		public Result GetProfiles(out IList<AWCC.FX.Core.Profile.Profile> profiles)
		{
			profiles = null;
			return Result.Failure;
		}

		public Result SaveProfile(AWCC.FX.Core.Profile.Profile profile)
		{
			return Result.Failure;
		}
	}
	internal class LightingDevice
	{
		private DeviceManager _deviceManager;

		private Action<AnimationWithCustomInfo> _playAnimationQueuer;

		private Action<PredefinedAnimationWithCustomInfo> _predifinedAnimationQueuer;

		private Action<bool> _setDeviceLightsQueuer;

		private const int GODIM_BRIGHTNESS_PERCENTAGE = 35;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public LightingDevice(DeviceManager deviceManager)
		{
			_deviceManager = deviceManager;
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("LightingDevice Entered", ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Mouse\\Snow\\LightingDevice.cs", 28);
			}
			if ((deviceManager.SupportedInterfaces & SupportedInterfaces.Lighting) == SupportedInterfaces.Lighting)
			{
				_playAnimationQueuer = _deviceManager.SynchronizedQueue.RegisterCallBack<AnimationWithCustomInfo>(playAnimationDuplicateEntryFinderCallBack, playAnimationEntryProcessorCallBack);
				_predifinedAnimationQueuer = _deviceManager.SynchronizedQueue.RegisterCallBack<PredefinedAnimationWithCustomInfo>(predifinedAnimationDuplicateEntryFinderCallBack, predifinedAnimationEntryProcessorCallBack);
				_setDeviceLightsQueuer = _deviceManager.SynchronizedQueue.RegisterCallBack<bool>(setDeviceLightsDuplicateEntryFinderCallBack, setDeviceLightsEntryProcessorCallBack);
			}
		}

		public void Start()
		{
		}

		public void Stop()
		{
		}

		public Result PlayAnimation(AnimationWithCustomInfo animationWithCustomInfo)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("PlayAnimation Entered", "PlayAnimation", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Mouse\\Snow\\LightingDevice.cs", 54);
			}
			if (animationWithCustomInfo != null && animationWithCustomInfo.animation?.Sequence?.Count > 0 && animationWithCustomInfo != null && animationWithCustomInfo.animation?.Sequence[0]?.Actions?.Count > 0)
			{
				_playAnimationQueuer(animationWithCustomInfo);
			}
			return Result.Success;
		}

		public Result PlayCustomizedPredifinedAnimation(PredefinedAnimationWithCustomInfo predefinedAnimationWihtCustomInfo)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("PlayCustomizedPredifinedAnimation Entered", "PlayCustomizedPredifinedAnimation", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Mouse\\Snow\\LightingDevice.cs", 66);
			}
			_predifinedAnimationQueuer(predefinedAnimationWihtCustomInfo);
			return Result.Success;
		}

		public void SetColorsForMacroModes(uint[] newColors, int profileId)
		{
		}

		public void SetDeviceLights(bool goDark)
		{
			_setDeviceLightsQueuer(goDark);
		}

		public void SetGlobalBrightness(int brightness)
		{
		}

		private bool playAnimationDuplicateEntryFinderCallBack(AnimationWithCustomInfo animationWithCustomInfo, AnimationWithCustomInfo[] animationsToCompareArray, IEnumerable<object> allValues)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("playAnimationDuplicateEntryFinderCallBack Entered ", "playAnimationDuplicateEntryFinderCallBack", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Mouse\\Snow\\LightingDevice.cs", 88);
			}
			bool result = false;
			if (animationsToCompareArray.Length != 0)
			{
				result = true;
				for (int i = 0; i < animationsToCompareArray.Length; i++)
				{
					if (animationsToCompareArray[i].isSave != animationWithCustomInfo.isSave)
					{
						result = false;
						break;
					}
				}
			}
			else if (allValues.Any((object a) => a.GetType() == typeof(PredefinedAnimationWithCustomInfo)))
			{
				result = true;
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteWarning("[Duplicate] Discarding PlayAnimation (AW PERIPHERAL DEVICE : " + _deviceManager.Model + "):" + Environment.NewLine + $"{animationWithCustomInfo.animation}", (string)null, (string)null, "playAnimationDuplicateEntryFinderCallBack", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Mouse\\Snow\\LightingDevice.cs", 108);
				}
			}
			return result;
		}

		private void playAnimationEntryProcessorCallBack(AnimationWithCustomInfo animationWithCustomInfo)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("playAnimationEntryProcessorCallBack Entered ", "playAnimationEntryProcessorCallBack", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Mouse\\Snow\\LightingDevice.cs", 117);
			}
			Animation animation = animationWithCustomInfo.animation;
			ILogger val2 = logger;
			if (val2 != null)
			{
				val2.WriteLine("Processing PlayAnimation (AW PERIPHERAL DEVICE : " + _deviceManager.Model + "):" + Environment.NewLine + $"{animation}", "playAnimationEntryProcessorCallBack", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Mouse\\Snow\\LightingDevice.cs", 121);
			}
			foreach (Sequence item in animation.Sequence)
			{
				LightingAction lightingAction = item.Actions[0];
				_deviceManager.LightingManager.GetGroups(out var _);
				_deviceManager.LightingManager.GetLeds(out var _);
				uint[] array = new uint[7];
				MouseDevice.BacklitTempo tempo = MouseDevice.BacklitTempo.Medium;
				if (lightingAction.Tempo == 0)
				{
					tempo = MouseDevice.BacklitTempo.Low;
				}
				else if (lightingAction.Tempo == 1)
				{
					tempo = MouseDevice.BacklitTempo.Medium;
				}
				else if (lightingAction.Tempo == 2)
				{
					tempo = MouseDevice.BacklitTempo.High;
				}
				MouseDevice.BacklitDuration duration = MouseDevice.BacklitDuration.Unlimited;
				MouseDevice.BacklitMode backlitMode;
				MouseDevice.BacklitColor backlitColor;
				if (lightingAction.Effect == Effect.Color)
				{
					backlitMode = MouseDevice.BacklitMode.Color;
					backlitColor = MouseDevice.BacklitColor.Single;
					uint[] color = lightingAction.Color;
					if (color != null && color.Length >= 1)
					{
						array[0] = lightingAction.Color[0];
					}
				}
				else if (lightingAction.Effect == Effect.Morph)
				{
					backlitMode = MouseDevice.BacklitMode.Morphing;
					backlitColor = MouseDevice.BacklitColor.TwoColor;
					uint[] color2 = lightingAction.Color;
					if (color2 != null && color2.Length >= 2)
					{
						array[0] = lightingAction.Color[0];
						array[1] = lightingAction.Color[1];
						array[2] = 0u;
					}
				}
				else
				{
					backlitMode = MouseDevice.BacklitMode.Pulse;
					backlitColor = MouseDevice.BacklitColor.Single;
					uint[] color3 = lightingAction.Color;
					if (color3 != null && color3.Length >= 1)
					{
						array[0] = lightingAction.Color[0];
						array[1] = 0u;
						array[2] = 0u;
					}
				}
				int globalBrightnessLevel = ((LightingManager)_deviceManager.LightingManager).GlobalBrightnessLevel;
				int num = 0;
				MouseDevice.SetAnimation(brightness: globalBrightnessLevel switch
				{
					-1 => 100 * lightingAction.Brightness / 100, 
					0 => 0, 
					_ => 35 * lightingAction.Brightness / 100, 
				}, deviceManager: _deviceManager, colors: array, backlitColor: backlitColor, backlitMode: backlitMode, tempo: tempo, duration: duration, bsave: animationWithCustomInfo.isSave, profileNo: (MouseDevice.ProfileNo)animationWithCustomInfo.profileId, LEDs: item.LEDs);
			}
		}

		private bool predifinedAnimationDuplicateEntryFinderCallBack(PredefinedAnimationWithCustomInfo animationWithCustomInfo, PredefinedAnimationWithCustomInfo[] animationsToCompareArray, IEnumerable<object> allValues)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("predifinedAnimationDuplicateEntryFinderCallBack Entered ", "predifinedAnimationDuplicateEntryFinderCallBack", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Mouse\\Snow\\LightingDevice.cs", 207);
			}
			bool result = false;
			if (animationsToCompareArray.Length != 0)
			{
				result = true;
				for (int i = 0; i < animationsToCompareArray.Length; i++)
				{
					if (animationsToCompareArray[i].isSave != animationWithCustomInfo.isSave)
					{
						result = false;
						break;
					}
				}
			}
			else if (!(_deviceManager.PID == "0x302E") && !(_deviceManager.PID == "0x302D") && allValues.Any((object a) => a.GetType() == typeof(AnimationWithCustomInfo)))
			{
				result = true;
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteWarning("[Duplicate] Discarding PlayCustomizedPredifinedAnimation (AW PERIPHERAL DEVICE : " + _deviceManager.Model + "):" + Environment.NewLine + $"{animationWithCustomInfo.animation}", (string)null, (string)null, "predifinedAnimationDuplicateEntryFinderCallBack", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Mouse\\Snow\\LightingDevice.cs", 228);
				}
			}
			return result;
		}

		private void predifinedAnimationEntryProcessorCallBack(PredefinedAnimationWithCustomInfo animationWithCustomInfo)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("predifinedAnimationEntryProcessorCallBack Entered ", "predifinedAnimationEntryProcessorCallBack", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Mouse\\Snow\\LightingDevice.cs", 238);
			}
			PredefinedAnimation animation = animationWithCustomInfo.animation;
			ILogger val2 = logger;
			if (val2 != null)
			{
				val2.WriteLine("Processing PlayCustomizedPredifinedAnimation (AW PERIPHERAL DEVICE : " + _deviceManager.Model + "): " + Environment.NewLine + $"{animation}", "predifinedAnimationEntryProcessorCallBack", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Mouse\\Snow\\LightingDevice.cs", 240);
			}
			uint[] array = new uint[7];
			MouseDevice.BacklitTempo backlitTempo = MouseDevice.BacklitTempo.Medium;
			uint num = 4278251760u;
			backlitTempo = (MouseDevice.BacklitTempo)animation.Tempo;
			MouseDevice.BacklitDuration duration = MouseDevice.BacklitDuration.Unlimited;
			MouseDevice.BacklitMode backlitMode;
			MouseDevice.BacklitColor backlitColor;
			if (animation.ID == 6)
			{
				backlitMode = MouseDevice.BacklitMode.ColorWave;
				backlitColor = MouseDevice.BacklitColor.Rainbow;
				array[0] = 0u;
				array[1] = 0u;
				array[2] = 0u;
				array[3] = 0u;
				array[4] = 0u;
				array[5] = 0u;
				array[6] = 0u;
			}
			else if (animation.ID == 7)
			{
				backlitMode = MouseDevice.BacklitMode.Breathing;
				backlitColor = MouseDevice.BacklitColor.Single;
				uint[] colors = animation.Colors;
				if (colors != null && colors.Length >= 1)
				{
					array[0] = animation.Colors[0];
					array[1] = 0u;
					array[2] = 0u;
				}
			}
			else if (animation.ID == 8)
			{
				backlitMode = MouseDevice.BacklitMode.Spectrum;
				backlitColor = MouseDevice.BacklitColor.Rainbow;
				array[0] = 0u;
				array[1] = 0u;
				array[2] = 0u;
				array[3] = 0u;
				array[4] = 0u;
				array[5] = 0u;
				array[6] = 0u;
			}
			else if (animation.ID == 19)
			{
				backlitMode = MouseDevice.BacklitMode.Color;
				backlitColor = MouseDevice.BacklitColor.Single;
				array[0] = num;
			}
			else if (animation.ID == 20)
			{
				backlitMode = MouseDevice.BacklitMode.StaticDefaultBlue;
				backlitColor = MouseDevice.BacklitColor.Single;
				array[0] = num;
			}
			else
			{
				if (animation.ID != 0)
				{
					return;
				}
				backlitMode = MouseDevice.BacklitMode.Off;
				backlitColor = MouseDevice.BacklitColor.Single;
				array[0] = 0u;
			}
			int globalBrightnessLevel = ((LightingManager)_deviceManager.LightingManager).GlobalBrightnessLevel;
			int num2 = 0;
			MouseDevice.SetAnimation(brightness: globalBrightnessLevel switch
			{
				-1 => animation.Brightness, 
				0 => 0, 
				_ => 35 * animation.Brightness / 100, 
			}, deviceManager: _deviceManager, colors: array, backlitColor: backlitColor, backlitMode: backlitMode, tempo: backlitTempo, duration: duration, bsave: animationWithCustomInfo.isSave, profileNo: (MouseDevice.ProfileNo)animationWithCustomInfo.profileId, LEDs: animation.LEDs);
		}

		private bool setDeviceLightsDuplicateEntryFinderCallBack(bool goDark, bool[] goDarkCompareArray, IEnumerable<object> allValues)
		{
			return false;
		}

		private void setDeviceLightsEntryProcessorCallBack(bool goDark)
		{
		}
	}
	internal class MacroDevice
	{
		internal class InitializeInfo
		{
		}

		private DeviceManager _deviceManager;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private Action<IList<ActionPerKey>> _setKeyActionsQueuer;

		private Action<InitializeInfo> _initializerQueuer;

		private IList<ActionPerKey> _currentActionsPerKey;

		internal IList<ActionPerKey> CurrentActionsPerKey
		{
			get
			{
				lock (this)
				{
					return _currentActionsPerKey;
				}
			}
		}

		public MacroDevice(DeviceManager deviceManager)
		{
			_deviceManager = deviceManager;
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("MacroDevice Entered ", ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Mouse\\Snow\\MacroDevice.cs", 44);
			}
			_initializerQueuer = _deviceManager.SynchronizedQueue.RegisterCallBack<InitializeInfo>(initializerDuplicateEntryFinderCallBack, initializerEntryProcessorCallBack);
			_setKeyActionsQueuer = _deviceManager.SynchronizedQueue.RegisterCallBack<IList<ActionPerKey>>(setKeyActionsDuplicateEntryFinderCallBack, setKeyActionsEntryProcessorCallBack);
		}

		public void Start()
		{
			_initializerQueuer(new InitializeInfo());
		}

		public void Stop()
		{
		}

		public Result SetKeyActions(IList<ActionPerKey> actionsPerKey, bool isTemporal, int profileId)
		{
			_setKeyActionsQueuer(actionsPerKey);
			return Result.Success;
		}

		public int GetCurrentMacroMode()
		{
			return 0;
		}

		public void SetCurrentMacroMode(int modeID)
		{
		}

		private bool initializerDuplicateEntryFinderCallBack(InitializeInfo initInfo, InitializeInfo[] initInfoArray, IEnumerable<object> allValues)
		{
			return false;
		}

		private void initializerEntryProcessorCallBack(InitializeInfo initializeInfo)
		{
			Thread.Sleep(50);
		}

		private bool setKeyActionsDuplicateEntryFinderCallBack(IList<ActionPerKey> actionsPerKey, IList<ActionPerKey>[] actionsPerKeyToCompareArray, IEnumerable<object> allValues)
		{
			if (actionsPerKeyToCompareArray.Length != 0)
			{
				return true;
			}
			return false;
		}

		private void setKeyActionsEntryProcessorCallBack(IList<ActionPerKey> actionsPerKey)
		{
			List<MouseDevice.MacroData> list = new List<MouseDevice.MacroData>();
			foreach (ActionPerKey item5 in actionsPerKey)
			{
				if (item5.ActionPerMode.Count <= 0)
				{
					continue;
				}
				ActionPerMode actionPerMode = item5.ActionPerMode[0];
				byte buttonFunction = byte.MaxValue;
				byte repeatMode = 0;
				byte redefinedKeyType = 0;
				byte redefinedKeyCode_ = 0;
				byte redefinedKeyCode_2 = 0;
				KeyAction macro = actionPerMode.Macro;
				IList<MacroEvent> list2 = null;
				if (macro.ActionType == ActionType.Shorcut || macro.ActionType == ActionType.TextBlock || (macro.ActionType == ActionType.Custom && macro.ID == new Guid("{2822A1FD-C63D-45AC-B7BD-BC4C0477C159}")))
				{
					buttonFunction = 0;
					ILogger val = logger;
					if (val != null)
					{
						val.WriteLine("buttonFunction is Disabled!!", "setKeyActionsEntryProcessorCallBack", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Mouse\\Snow\\MacroDevice.cs", 133);
					}
					if (macro.ActionType == ActionType.TextBlock)
					{
						ILogger val2 = logger;
						if (val2 != null)
						{
							val2.WriteLine("ActionType is TextBlock", "setKeyActionsEntryProcessorCallBack", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Mouse\\Snow\\MacroDevice.cs", 137);
						}
						TextBlock textBlock = (TextBlock)macro;
						if (textBlock.RepeatOption == RepeatOption.WhilePressed)
						{
							repeatMode = 224;
						}
						else
						{
							repeatMode = (byte)((textBlock.RepeatOption == RepeatOption.Toggle) ? 225 : ((textBlock.RepeatOption == RepeatOption.RepeatXNumberOfTimes) ? ((byte)textBlock.MaxRepeatCount) : 0));
						}
					}
				}
				else if (macro.ActionType == ActionType.Custom)
				{
					if (macro.ID == new Guid("{C2572AE1-A383-4CB5-9EFB-C673309D7495}"))
					{
						buttonFunction = 68;
					}
					else if (macro.ID == new Guid("{8BA8E175-234B-4724-A91B-07CD5DC374EB}"))
					{
						buttonFunction = 64;
						redefinedKeyCode_ = 1;
					}
					else if (macro.ID == new Guid("{E9173E4C-5BD3-4086-8EF2-C00487C981C9}"))
					{
						buttonFunction = 64;
						redefinedKeyCode_ = 2;
					}
					else if (macro.ID == new Guid("{75F21A7E-55D4-4A8C-A0D9-C799D7F15B17}"))
					{
						buttonFunction = 64;
						redefinedKeyCode_ = 3;
					}
					else if (macro.ID == new Guid("{13F734D4-3E37-4216-9102-3027B321DF5C}"))
					{
						buttonFunction = 64;
						redefinedKeyCode_ = 4;
					}
					else if (macro.ID == new Guid("{5A6A1345-E3C0-414E-BFEA-056053BA6952}"))
					{
						buttonFunction = 64;
						redefinedKeyCode_ = 5;
					}
				}
				else if (macro.ActionType == ActionType.Macro)
				{
					AWCC.FX.Core.Macro.Macro macro2 = (AWCC.FX.Core.Macro.Macro)macro;
					if (macro2.RepeatOption == RepeatOption.WhilePressed)
					{
						repeatMode = 224;
					}
					else
					{
						repeatMode = (byte)((macro2.RepeatOption == RepeatOption.Toggle) ? 225 : ((macro2.RepeatOption == RepeatOption.RepeatXNumberOfTimes) ? ((byte)macro2.MaxRepeatCount) : 0));
					}
					list2 = macro2.Events;
					buttonFunction = 41;
				}
				else if (macro.ActionType == ActionType.Keystroke || macro.ActionType == ActionType.Remap)
				{
					buttonFunction = 41;
					Keystroke keystroke = (Keystroke)macro;
					if (keystroke.RepeatOption == RepeatOption.WhilePressed)
					{
						repeatMode = 224;
					}
					else
					{
						repeatMode = (byte)((keystroke.RepeatOption == RepeatOption.Toggle) ? 225 : ((keystroke.RepeatOption == RepeatOption.RepeatXNumberOfTimes) ? ((byte)keystroke.MaxRepeatCount) : 0));
					}
					Keystroke keystroke2 = (Keystroke)macro;
					list2 = new List<MacroEvent>();
					List<ushort> list3 = new List<ushort>();
					List<ushort> list4 = new List<ushort>();
					foreach (MacroEvent @event in keystroke2.Events)
					{
						if (@event.Type == MacroEventType.Keyboard)
						{
							if (MouseDevice.IsKeyStrokeModifierKey(((KeyboardEvent)@event).VirtualKey))
							{
								list3.Add(((KeyboardEvent)@event).VirtualKey);
							}
							else
							{
								list4.Add(((KeyboardEvent)@event).VirtualKey);
							}
						}
					}
					foreach (ushort item6 in list3)
					{
						KeyboardEvent item = new KeyboardEvent(Guid.Empty, item6, 0, 0, 0, 0, "");
						list2.Add(item);
					}
					foreach (ushort item7 in list4)
					{
						KeyboardEvent item2 = new KeyboardEvent(Guid.Empty, item7, 0, 0, 0, 0, "");
						list2.Add(item2);
						item2 = new KeyboardEvent(Guid.Empty, item7, 0, 0, 1, 0, "");
						list2.Add(item2);
					}
					list3.Reverse();
					foreach (ushort item8 in list3)
					{
						KeyboardEvent item3 = new KeyboardEvent(Guid.Empty, item8, 0, 0, 1, 0, "");
						list2.Add(item3);
					}
					double milliseconds = keystroke2.Delay;
					if (keystroke2.Delay == 0)
					{
						milliseconds = 250.0;
					}
					TimeSpanEvent item4 = new TimeSpanEvent(Guid.Empty, milliseconds);
					list2.Add(item4);
				}
				MouseDevice.MacroData macroData = new MouseDevice.MacroData((byte)item5.KeyID, buttonFunction, repeatMode, redefinedKeyType, redefinedKeyCode_, redefinedKeyCode_2);
				list.Add(macroData);
				if (list2 == null)
				{
					continue;
				}
				foreach (MacroEvent item9 in list2)
				{
					if (item9.Type == MacroEventType.TimeSpan)
					{
						TimeSpanEvent timeSpanEvent = (TimeSpanEvent)item9;
						MouseDevice.MacroKeyData macroKeyData = new MouseDevice.MacroKeyData();
						macroData._macroKeyDataList.Add(macroKeyData);
						macroKeyData.SetDelay(timeSpanEvent.Milliseconds);
						continue;
					}
					KeyboardEvent keyboardEvent = (KeyboardEvent)item9;
					MouseDevice.MacroKeyData macroKeyData2 = new MouseDevice.MacroKeyData();
					macroData._macroKeyDataList.Add(macroKeyData2);
					if ((keyboardEvent.Flags & 1) == 0)
					{
						macroKeyData2.SetNormalKeyMake(keyboardEvent.VirtualKey);
					}
					else
					{
						macroKeyData2.SetNormalKeyBreak(keyboardEvent.VirtualKey);
					}
				}
				MouseDevice.MacroKeyData macroKeyData3 = new MouseDevice.MacroKeyData();
				macroData._macroKeyDataList.Add(macroKeyData3);
				macroKeyData3.SetEnd();
			}
			lock (this)
			{
				_currentActionsPerKey = actionsPerKey;
			}
			List<MouseDevice.MacroData> macroDataList = list.OrderBy((MouseDevice.MacroData m) => m._buttonId).ToList();
			MouseDevice.SetMacroKey(_deviceManager, MouseDevice.ProfileNo.Profile_1, macroDataList);
		}
	}
}
namespace Alienware_Peripherals.Core.Common
{
	public struct DeviceInfo
	{
		public string interfaceName;

		public ushort vid;

		public ushort pid;

		public ushort connectionMode;
	}
	public enum APICommandType
	{
		Add,
		Remove
	}
	public class APICommand
	{
		public APICommandType CommandType { get; }

		public object Parameter { get; }

		public DateTime CreationTime { get; }

		public APICommand(APICommandType commandType, object parameter)
		{
			CommandType = commandType;
			Parameter = parameter;
			CreationTime = DateTime.Now;
		}
	}
	internal class DeviceManager : IDeviceManager3, IDeviceManager2, IDeviceManager, IDisposable, IConnectionStateRefresh
	{
		private DeviceRegisterInfo _deviceRegisterInfo = new DeviceRegisterInfo();

		private DeviceMetadata _deviceMetadata;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private DeviceConnectionMode _connectionMode;

		private SettingsDevice _settingsDevice;

		private LightingDevice _lightingDevice;

		private MacroDevice _macroDevice;

		private ProfileDevice _profileDevice;

		private HidHelper _hidHelper;

		private TaskFactory _synchronizedTaskFactory = new TaskFactory(new LimitedConcurrencyLevelTaskScheduler(1));

		private ThreadedQueue _synchronizedQueue = new ThreadedQueue();

		private DeviceConnectionDetector _deviceConnectionDetector;

		private bool _isConnected;

		private string _interfaceName;

		internal DeviceRepository _deviceRepository;

		private bool _isNewFirmwareTostNotified;

		private ushort _pVid;

		private ushort _pPid;

		private static LocaleHelper localeHelper;

		private bool _disposed;

		public string Model => _deviceRegisterInfo.Model;

		public string VID => _deviceRegisterInfo.VID;

		public string PID => _deviceRegisterInfo.PID;

		public string Name => _deviceRegisterInfo.Description;

		public string FrontEndComponentDLL { get; set; }

		public DeviceType DeviceType => (DeviceType)_deviceRegisterInfo.DeviceType;

		public KeyboardLayout SupportedKeyboardLayout => (KeyboardLayout)_deviceRegisterInfo.SupportedKeyboardLayout;

		public int Instance { get; private set; }

		public IMacroModeProvider MacroModeProvider { get; private set; }

		public ILightingManager LightingManager { get; private set; }

		public IMacroManager MacroManager { get; private set; }

		public ISettingsManager SettingsManager { get; private set; }

		public IProfileManager ProfileManager { get; private set; }

		public IFWUpgradeManager FWUpgradeManager => null;

		public SupportedInterfaces SupportedInterfaces => (SupportedInterfaces)_deviceRegisterInfo.SupportedInterfaces;

		public bool ConvertPredefinedAnimation => _deviceMetadata.DeviceInfo.ConvertPredefinedAnimation;

		public DeviceConnectionMode ConnectionMode
		{
			get
			{
				return _connectionMode;
			}
			private set
			{
				if (_connectionMode != value)
				{
					_connectionMode = value;
					FireSendMessage("response:IsConnectionModeBluetooth:" + ((_connectionMode == DeviceConnectionMode.Bluetooth) ? "true" : "false"));
				}
			}
		}

		internal SettingsDevice SettingsDevice => _settingsDevice;

		internal LightingDevice LightingDevice => _lightingDevice;

		internal MacroDevice MacroDevice => _macroDevice;

		internal ProfileDevice ProfileDevice => _profileDevice;

		internal HidHelper HidHelper => _hidHelper;

		internal TaskFactory SynchronizedTaskFactory => _synchronizedTaskFactory;

		internal ThreadedQueue SynchronizedQueue => _synchronizedQueue;

		internal DeviceConnectionDetector DeviceConnectionDetector => _deviceConnectionDetector;

		public bool IsConnected
		{
			get
			{
				return _isConnected;
			}
			private set
			{
				if (_isConnected != value)
				{
					_isConnected = value;
					if (_isConnected)
					{
						_synchronizedQueue.Start();
						_settingsDevice.Start();
						_lightingDevice.Start();
						_macroDevice.Start();
						_profileDevice.Start();
						Connected?.Invoke(this);
						DeviceConnectionTracker.RegisterDevice(PID);
						if (IsConnected)
						{
							FireSendMessage("cmd:DeviceConnected");
						}
					}
					else
					{
						_synchronizedQueue.Stop();
						if (_settingsDevice != null)
						{
							_settingsDevice.Stop();
						}
						if (_lightingDevice != null)
						{
							_lightingDevice.Stop();
						}
						if (_macroDevice != null)
						{
							_macroDevice.Stop();
						}
						if (_profileDevice != null)
						{
							_profileDevice.Stop();
						}
						_isNewFirmwareTostNotified = false;
						DeviceConnectionTracker.UnregisterDevice(PID);
						Disconnected?.Invoke(this);
						FireSendMessage("cmd:DeviceDisconnected");
					}
				}
				_deviceRepository.ConnectionChanged(_isConnected);
			}
		}

		internal string InterfaceName
		{
			get
			{
				return _interfaceName;
			}
			set
			{
				if (!(value != _interfaceName))
				{
					return;
				}
				_interfaceName = value;
				if (_interfaceName != null)
				{
					_hidHelper = new HidHelper(_interfaceName);
					_deviceConnectionDetector = new DeviceConnectionDetector(this);
					IsConnected = _deviceConnectionDetector.IsConnected;
					_deviceConnectionDetector.Start();
					return;
				}
				if (_deviceConnectionDetector != null)
				{
					_deviceConnectionDetector.Stop();
				}
				IsConnected = false;
				if (_hidHelper != null)
				{
					_hidHelper.Dispose();
					_hidHelper = null;
				}
			}
		}

		internal DeviceMetadata MetaData => _deviceMetadata;

		internal int CurrentConfiguration { get; set; }

		internal DeviceRepository DeviceRepository => _deviceRepository;

		internal ushort PVid
		{
			get
			{
				return _pVid;
			}
			set
			{
				_pVid = value;
			}
		}

		internal ushort PPid
		{
			get
			{
				return _pPid;
			}
			set
			{
				_pPid = value;
			}
		}

		public event OnNotificationEvent Connected;

		public event OnNotificationEvent Disconnected;

		public event OnConfigurationChangedEvent ConfigurationChanged;

		public event OnSendMessageEvent SendMessage;

		public Result GetPredefinedAnimations(out IList<PredefinedAnimation> animations)
		{
			animations = null;
			if (LightingManager != null)
			{
				return LightingManager.GetPredefinedAnimations(out animations);
			}
			return Result.Failure;
		}

		public Result Initialize()
		{
			return Result.Success;
		}

		public Result Release()
		{
			if (_hidHelper != null)
			{
				_hidHelper.Dispose();
				_hidHelper = null;
			}
			return Result.Success;
		}

		public void MessageRecived(string message)
		{
			if (_settingsDevice != null)
			{
				_settingsDevice.ProcessMessage(message);
			}
		}

		internal DeviceManager(DeviceRepository deviceRepository, int instance)
		{
			localeHelper = LocaleHelper.Instance;
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("DeviceManager Entered", ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Core\\Common\\DeviceManager.cs", 299);
			}
			_deviceRepository = deviceRepository;
			CurrentConfiguration = 1;
			Instance = instance;
			_deviceMetadata = _deviceRegisterInfo.MeteData as DeviceMetadata;
			_settingsDevice = new SettingsDevice(this);
			_lightingDevice = new LightingDevice(this);
			_macroDevice = new MacroDevice(this);
			_profileDevice = new ProfileDevice(this);
			if ((SupportedInterfaces & SupportedInterfaces.Lighting) > (SupportedInterfaces)0)
			{
				LightingManager = new LightingManager(this);
			}
			if ((SupportedInterfaces & SupportedInterfaces.Macro) > (SupportedInterfaces)0)
			{
				MacroInfo macroInfo = _deviceMetadata?.MacroInfo;
				if (macroInfo != null && macroInfo.NumberOfModes > 0)
				{
					MacroModeProvider = new MacroModeProvider(this);
				}
				MacroManager = new MacroManager2(this);
			}
			if ((SupportedInterfaces & SupportedInterfaces.Settings) > (SupportedInterfaces)0)
			{
				SettingsManager = new SettingsManager(this);
			}
			ProfileManager = new ProfileManager(this);
		}

		internal void FireSendMessage(string message)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("AW620M-> message: " + message, "FireSendMessage", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Core\\Common\\DeviceManager.cs", 338);
			}
			try
			{
				SendMessage?.Invoke(this, message);
				if ((message.StartsWith("response:NewFirmwareVersion:") || message.StartsWith("response:NewWirelessDeviceFirmwareVersion:")) && !_isNewFirmwareTostNotified)
				{
					_isNewFirmwareTostNotified = true;
					ToastNotificationHelper.ShowFWUpdateNotification(DeviceType, _deviceRegisterInfo.MarketingModel, ToastNotificationDeviceDetails.GetDeviceDetails(PID, VID, _deviceRegisterInfo.Model));
					SendMessage?.Invoke(this, "response:NotifyNewFirmwareToast");
				}
			}
			catch (Exception ex)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex.Message, (string)null, (string)null, "FireSendMessage", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Core\\Common\\DeviceManager.cs", 357);
				}
			}
		}

		internal void FireConfigurationChanged(ConfigElement configElement)
		{
			ConfigurationChanged?.Invoke(this, configElement);
		}

		internal void ConnectionChanged(bool isConnected)
		{
			IsConnected = isConnected;
		}

		internal void ConnectionModeChanged(int connectionMode)
		{
			ConnectionMode = (DeviceConnectionMode)connectionMode;
		}

		public bool TryRefreshConnectionState(out bool isConnected)
		{
			isConnected = false;
			if (_disposed || _hidHelper == null)
			{
				return false;
			}
			if (ConnectionMode != DeviceConnectionMode.Usb)
			{
				return false;
			}
			try
			{
				return MouseDevice.GetRFConnectionStatus(this, out isConnected);
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError("TryRefreshConnectionState failed: " + ex.Message, (string)null, (string)null, "TryRefreshConnectionState", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Core\\Common\\DeviceManager.cs", 403);
				}
				return false;
			}
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
			if (!disposing)
			{
				return;
			}
			try
			{
				InterfaceName = null;
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError("DeviceManager.Dispose - InterfaceName teardown: " + ex.Message, (string)null, (string)null, "Dispose", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Core\\Common\\DeviceManager.cs", 450);
				}
			}
			try
			{
				_synchronizedQueue?.Stop();
			}
			catch (Exception ex2)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError("DeviceManager.Dispose - queue stop: " + ex2.Message, (string)null, (string)null, "Dispose", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Core\\Common\\DeviceManager.cs", 462);
				}
			}
			try
			{
				if (_hidHelper != null)
				{
					_hidHelper.Dispose();
					_hidHelper = null;
				}
			}
			catch (Exception ex3)
			{
				ILogger val3 = logger;
				if (val3 != null)
				{
					val3.WriteError("DeviceManager.Dispose - hid helper: " + ex3.Message, (string)null, (string)null, "Dispose", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Core\\Common\\DeviceManager.cs", 477);
				}
			}
			Connected = null;
			Disconnected = null;
			ConfigurationChanged = null;
			SendMessage = null;
		}
	}
	public class DeviceRepository : IDeviceRepository, IDisposable
	{
		private readonly object deviceLock = new object();

		private List<IDeviceManager> _devices = new List<IDeviceManager>();

		private Dictionary<string, IDeviceManager> _firmwareUpdateInProcessDevices = new Dictionary<string, IDeviceManager>();

		private static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private bool _disposed;

		public IList<IDeviceManager> Devices => _devices;

		public event OnNotificationEvent DeviceConnected;

		public event OnNotificationEvent DeviceDisconnected;

		public DeviceRepository()
		{
			DeviceDiscovery.DeviceInserted += DeviceDiscovery_DeviceInserted;
			DeviceDiscovery.DeviceRemoved += DeviceDiscovery_DeviceRemoved;
			DeviceDiscovery.Initialize();
			DeviceDiscovery.ForceDiscover();
			List<IDeviceManager> devices = _devices;
			if (devices != null && devices.Count == 0)
			{
				addDevice(null, 0, 0, 0);
			}
		}

		private void DeviceDiscovery_DeviceRemoved(string interfaceName)
		{
			if (!_firmwareUpdateInProcessDevices.ContainsKey(interfaceName.ToUpper()))
			{
				removeDevice(interfaceName);
			}
		}

		private void DeviceDiscovery_DeviceInserted(string interfaceName)
		{
			if (DeviceDiscovery.GetDeviceInformation(interfaceName, out var vid, out var pid, out var inReportSize, out var outReportSize, out var _, out var _) && DetectDevice.isOurDevice(vid, pid, out var connectionMode, inReportSize, outReportSize))
			{
				lock (this)
				{
					addDevice(interfaceName, vid, pid, connectionMode);
				}
			}
		}

		private void addDevice(string interfaceName, ushort pVid, ushort pPid, ushort connectionMode)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("addDevice Entered", "addDevice", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Core\\Common\\DeviceRepository.cs", 105);
			}
			lock (deviceLock)
			{
				DeviceManager deviceManager = _devices.FirstOrDefault((IDeviceManager d) => !d.IsConnected) as DeviceManager;
				if (pVid == 16700 && (pPid == 12334 || pPid == 12333) && _devices.Count > 0)
				{
					deviceManager = (DeviceManager)_devices[0];
					if (deviceManager.PPid == 12334)
					{
						return;
					}
					if (deviceManager.PPid != pPid)
					{
						deviceManager.InterfaceName = null;
					}
				}
				if (deviceManager == null)
				{
					deviceManager = new DeviceManager(this, _devices.Count);
				}
				if (interfaceName != null)
				{
					deviceManager.PVid = pVid;
					deviceManager.PPid = pPid;
					deviceManager.ConnectionModeChanged(connectionMode);
					deviceManager.InterfaceName = interfaceName;
				}
				if (!_devices.Contains(deviceManager))
				{
					_devices.Add(deviceManager);
				}
				DeviceConnected?.Invoke(this);
			}
		}

		private void removeDevice(string interfaceName, bool forceDiscover = true)
		{
			if (!(_devices?.FirstOrDefault((IDeviceManager d) => (d as DeviceManager)?.InterfaceName?.ToUpper() == interfaceName?.ToUpper()) is DeviceManager deviceManager))
			{
				return;
			}
			lock (deviceLock)
			{
				deviceManager.PVid = 0;
				deviceManager.PPid = 0;
				deviceManager.InterfaceName = null;
				DeviceDisconnected?.Invoke(this);
				if (forceDiscover)
				{
					DeviceDiscovery.ForceDiscover();
				}
			}
		}

		internal void MarkDeviceForFirmwareUpdateProcess(DeviceManager deviceManager)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("MarkDeviceForFirmwareUpdateProcess Entered", "MarkDeviceForFirmwareUpdateProcess", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Core\\Common\\DeviceRepository.cs", 177);
			}
			if (deviceManager != null && deviceManager.InterfaceName != null)
			{
				lock (deviceLock)
				{
					_firmwareUpdateInProcessDevices[deviceManager.InterfaceName.ToUpper()] = deviceManager;
				}
			}
		}

		internal void UnmarkDeviceForFirmwareUpdateProcess(DeviceManager deviceManager, bool forceRemoveAndDiscover)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("UnmarkDeviceForFirmwareUpdateProcess Entered", "UnmarkDeviceForFirmwareUpdateProcess", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Core\\Common\\DeviceRepository.cs", 189);
			}
			if (deviceManager == null || deviceManager.InterfaceName == null)
			{
				return;
			}
			lock (deviceLock)
			{
				if (_firmwareUpdateInProcessDevices.ContainsKey(deviceManager.InterfaceName.ToUpper()))
				{
					_firmwareUpdateInProcessDevices.Remove(deviceManager.InterfaceName.ToUpper());
					if (forceRemoveAndDiscover)
					{
						removeDevice(deviceManager.InterfaceName, forceRemoveAndDiscover);
					}
				}
			}
		}

		internal void ConnectionChanged(bool isConnected)
		{
			if (!isConnected)
			{
				DeviceDisconnected?.Invoke(this);
			}
			else
			{
				DeviceConnected?.Invoke(this);
			}
		}

		public void Dispose()
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
			try
			{
				DeviceDiscovery.DeviceInserted -= DeviceDiscovery_DeviceInserted;
				DeviceDiscovery.DeviceRemoved -= DeviceDiscovery_DeviceRemoved;
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError("DeviceRepository.Dispose - unsubscribe: " + ex.Message, (string)null, (string)null, "Dispose", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Core\\Common\\DeviceRepository.cs", 249);
				}
			}
			try
			{
				if (_devices != null)
				{
					foreach (IDeviceManager item in _devices.ToList())
					{
						(item as IDisposable)?.Dispose();
					}
				}
			}
			catch (Exception ex2)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError("DeviceRepository.Dispose - device teardown: " + ex2.Message, (string)null, (string)null, "Dispose", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\AW620M_VID_413C_PID_302D\\Core\\Common\\DeviceRepository.cs", 268);
				}
			}
			DeviceConnected = null;
			DeviceDisconnected = null;
			_firmwareUpdateInProcessDevices?.Clear();
		}
	}
	public delegate void DownloadMetaDataCompleteEventHandler(object sender, byte[] data, string errorString, HttpStatusCode httpStatusCode);
	public delegate void DownloadFileProgressEventHandler(object sender, int progressPercentage);
	public delegate void DownloadFileCompleteEventHandler(object sender, string localDownloadFilePath, HttpStatusCode httpStatusCode);
	internal class DeviceMetaDataDownloader
	{
		private static readonly Lazy<HttpClient> _sharedHttpClient;

		private Timer _metaDatadownloadTimer;

		private ushort _vid;

		private ushort _pid;

		private Uri _downloadAddress;

		private string _localDownloadFilePath;

		protected static readonly ILogger logger;

		public event DownloadMetaDataCompleteEventHandler DownloadMetaDataCompleteEvent;

		public event DownloadFileProgressEventHandler DownloadFileProgressEvent;

		public event DownloadFileCompleteEventHandler DownloadFileCompleteEvent;

		static DeviceMetaDataDownloader()
		{
			_sharedHttpClient = new Lazy<HttpClient>(() => CreateSecureHttpClient());
			logger = LoggerFactory.LoggerInstance;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
		}

		private static bool ValidateServerCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			if (sslPolicyErrors == SslPolicyErrors.None)
			{
				return true;
			}
			X509Certificate2 x509Certificate = new X509Certificate2(certificate);
			if (!ValidateHostname(x509Certificate, "dellupdater.dell.com"))
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError("Certificate hostname validation failed for " + x509Certificate.Subject, (string)null, (string)null, "ValidateServerCertificate", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\DeviceMetaDataDownloader.cs", 66);
				}
				return false;
			}
			if (chain != null)
			{
				chain.ChainPolicy.RevocationMode = X509RevocationMode.Online;
				chain.ChainPolicy.RevocationFlag = X509RevocationFlag.ExcludeRoot;
				chain.ChainPolicy.VerificationFlags = X509VerificationFlags.NoFlag;
				chain.ChainPolicy.VerificationTime = DateTime.Now;
				chain.ChainPolicy.UrlRetrievalTimeout = new TimeSpan(0, 0, 30);
				if (chain.Build(x509Certificate))
				{
					ILogger val2 = logger;
					if (val2 != null)
					{
						val2.WriteLine("Certificate validation: Accepted certificate for " + x509Certificate.Subject, "ValidateServerCertificate", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\DeviceMetaDataDownloader.cs", 81);
					}
					return true;
				}
			}
			ILogger val3 = logger;
			if (val3 != null)
			{
				val3.WriteError($"Certificate validation failed. SSL errors: {sslPolicyErrors}", (string)null, (string)null, "ValidateServerCertificate", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\DeviceMetaDataDownloader.cs", 86);
			}
			return false;
		}

		private static bool ValidateHostname(X509Certificate2 certificate, string expectedHostname)
		{
			string nameInfo = certificate.GetNameInfo(X509NameType.DnsName, forIssuer: false);
			if (!string.IsNullOrEmpty(nameInfo))
			{
				string[] array = nameInfo.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].Trim();
					if (string.Equals(text, expectedHostname, StringComparison.OrdinalIgnoreCase) || (text.StartsWith("*.") && expectedHostname.EndsWith(text.Substring(2))))
					{
						return true;
					}
				}
			}
			string subject = certificate.Subject;
			if (subject.Contains("CN="))
			{
				int num = subject.IndexOf("CN=") + 3;
				int num2 = subject.IndexOf(',', num);
				string text2 = ((num2 > num) ? subject.Substring(num, num2 - num) : subject.Substring(num));
				if (string.Equals(text2, expectedHostname, StringComparison.OrdinalIgnoreCase) || (text2.StartsWith("*.") && expectedHostname.EndsWith(text2.Substring(2))))
				{
					return true;
				}
			}
			return false;
		}

		private static HttpClient CreateSecureHttpClient()
		{
			return new HttpClient(new HttpClientHandler
			{
				ServerCertificateCustomValidationCallback = ValidateServerCertificate
			})
			{
				Timeout = TimeSpan.FromSeconds(30L)
			};
		}

		internal DeviceMetaDataDownloader(ushort vid, ushort pid, string releaseServerUrl = "https://dellupdater.dell.com/non_du/alienware/Peripherals/Firmwares/", string testServerUrl = "https://dellupdater.dell.com/non_du/alienware/Peripherals/FirmwaresTest/")
		{
			_vid = vid;
			_pid = pid;
			_downloadAddress = new Uri(releaseServerUrl + _vid + "_" + _pid + ".json");
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("DeviceMetaDataDownloader Entered", ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\DeviceMetaDataDownloader.cs", 144);
			}
			try
			{
				RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
				if (registryKey == null)
				{
					return;
				}
				RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Alienware\\Alienware CC Components for AWCC", writable: false);
				if (registryKey2 != null)
				{
					if ((int)registryKey2.GetValue("UseTestServer", 0) > 0)
					{
						_downloadAddress = new Uri(testServerUrl + _vid + "_" + _pid + ".json");
					}
					registryKey2.Close();
				}
				registryKey.Close();
			}
			catch (Exception ex)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex.Message, (string)null, (string)null, ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\DeviceMetaDataDownloader.cs", 164);
				}
			}
		}

		internal void Start()
		{
			lock (this)
			{
				if (_metaDatadownloadTimer == null)
				{
					_metaDatadownloadTimer = new Timer(onMetaDownloadTimerCallBack, null, TimeSpan.FromSeconds(30L), TimeSpan.FromHours(2));
				}
			}
		}

		internal void Stop()
		{
			lock (this)
			{
				if (_metaDatadownloadTimer != null)
				{
					_metaDatadownloadTimer.Dispose();
					_metaDatadownloadTimer = null;
				}
			}
		}

		private void onMetaDownloadTimerCallBack(object stateInfo)
		{
			Task.Run(async () => await DownloadMetaDataAsync());
		}

		internal bool DownloadMetaData()
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("DownloadMetaData Entered", "DownloadMetaData", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\DeviceMetaDataDownloader.cs", 200);
			}
			try
			{
				Task<bool> task = DownloadMetaDataAsync();
				task.Wait();
				return task.Result;
			}
			catch (AggregateException ex)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex.InnerException?.Message ?? ex.Message, (string)null, (string)null, "DownloadMetaData", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\DeviceMetaDataDownloader.cs", 210);
				}
				DownloadMetaDataCompleteEvent?.Invoke(this, null, ex.InnerException?.Message ?? ex.Message, HttpStatusCode.BadRequest);
			}
			catch (Exception ex2)
			{
				ILogger val3 = logger;
				if (val3 != null)
				{
					val3.WriteError(ex2.Message, (string)null, (string)null, "DownloadMetaData", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\DeviceMetaDataDownloader.cs", 215);
				}
				DownloadMetaDataCompleteEvent?.Invoke(this, null, ex2.Message, HttpStatusCode.BadRequest);
			}
			return false;
		}

		private async Task<bool> DownloadMetaDataAsync()
		{
			_ = 1;
			try
			{
				HttpResponseMessage response = await _sharedHttpClient.Value.GetAsync(_downloadAddress);
				byte[] data = await response.Content.ReadAsByteArrayAsync();
				if (response.IsSuccessStatusCode)
				{
					DownloadMetaDataCompleteEvent?.Invoke(this, data, "", response.StatusCode);
					return true;
				}
				DownloadMetaDataCompleteEvent?.Invoke(this, null, $"HTTP {response.StatusCode}", response.StatusCode);
				return false;
			}
			catch (HttpRequestException ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "DownloadMetaDataAsync", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\DeviceMetaDataDownloader.cs", 242);
				}
				DownloadMetaDataCompleteEvent?.Invoke(this, null, ex.Message, HttpStatusCode.ServiceUnavailable);
			}
			catch (Exception ex2)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex2.Message, (string)null, (string)null, "DownloadMetaDataAsync", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\DeviceMetaDataDownloader.cs", 247);
				}
				DownloadMetaDataCompleteEvent?.Invoke(this, null, ex2.Message, HttpStatusCode.BadRequest);
			}
			return false;
		}

		internal bool DownloadFile(string fileDownloadAddress)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("DownloadFile Entered", "DownloadFile", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\DeviceMetaDataDownloader.cs", 256);
			}
			_localDownloadFilePath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
			try
			{
				Task<bool> task = DownloadFileAsync(fileDownloadAddress);
				task.Wait();
				return task.Result;
			}
			catch (AggregateException ex)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex.InnerException?.Message ?? ex.Message, (string)null, (string)null, "DownloadFile", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\DeviceMetaDataDownloader.cs", 267);
				}
				DownloadFileCompleteEvent?.Invoke(this, null, HttpStatusCode.ServiceUnavailable);
			}
			catch (Exception ex2)
			{
				ILogger val3 = logger;
				if (val3 != null)
				{
					val3.WriteError(ex2.Message, (string)null, (string)null, "DownloadFile", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\DeviceMetaDataDownloader.cs", 272);
				}
				DownloadFileCompleteEvent?.Invoke(this, null, HttpStatusCode.BadRequest);
			}
			return false;
		}

		private async Task<bool> DownloadFileAsync(string fileDownloadAddress)
		{
			_ = 3;
			try
			{
				HttpResponseMessage response = await _sharedHttpClient.Value.GetAsync(fileDownloadAddress, HttpCompletionOption.ResponseHeadersRead);
				response.EnsureSuccessStatusCode();
				long totalBytes = response.Content.Headers.ContentLength.GetValueOrDefault();
				long bytesDownloaded = 0L;
				using (FileStream fileStream = new FileStream(_localDownloadFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
				{
					using Stream stream = await response.Content.ReadAsStreamAsync();
					byte[] buffer = new byte[8192];
					while (true)
					{
						int num;
						int bytesRead = (num = await stream.ReadAsync(buffer, 0, buffer.Length));
						if (num <= 0)
						{
							break;
						}
						await fileStream.WriteAsync(buffer, 0, bytesRead);
						bytesDownloaded += bytesRead;
						if (totalBytes > 0)
						{
							int progressPercentage = (int)(bytesDownloaded * 100 / totalBytes);
							DownloadFileProgressEvent?.Invoke(this, progressPercentage);
						}
					}
				}
				DownloadFileCompleteEvent?.Invoke(this, _localDownloadFilePath, response.StatusCode);
				return true;
			}
			catch (HttpRequestException ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "DownloadFileAsync", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\DeviceMetaDataDownloader.cs", 316);
				}
				DownloadFileCompleteEvent?.Invoke(this, null, HttpStatusCode.ServiceUnavailable);
			}
			catch (Exception ex2)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex2.Message, (string)null, (string)null, "DownloadFileAsync", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\DeviceMetaDataDownloader.cs", 321);
				}
				DownloadFileCompleteEvent?.Invoke(this, null, HttpStatusCode.BadRequest);
			}
			return false;
		}
	}
	public class DeviceUpdateMetaData
	{
		private string _version;

		private string _wirelessDeviceVersion;

		public string Version
		{
			get
			{
				return _version;
			}
			set
			{
				_version = value.PadLeft(4, '0');
			}
		}

		public string WirelessDeviceVersion
		{
			get
			{
				return _wirelessDeviceVersion;
			}
			set
			{
				_wirelessDeviceVersion = value.PadLeft(4, '0');
			}
		}

		public string BaseURL { get; set; }

		public string File { get; set; }

		public string WirelessDeviceFile { get; set; }

		public string VID { get; set; }

		public string PID { get; set; }

		public string Note { get; set; }

		public string DonglePairingToolFile { get; set; }
	}
	public sealed class LimitedConcurrencyLevelTaskScheduler : TaskScheduler
	{
		[ThreadStatic]
		private static bool _currentThreadIsProcessingItems;

		private readonly LinkedList<Task> _tasks = new LinkedList<Task>();

		private readonly int _maxDegreeOfParallelism;

		private int _delegatesQueuedOrRunning;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public sealed override int MaximumConcurrencyLevel => _maxDegreeOfParallelism;

		public LimitedConcurrencyLevelTaskScheduler(int maxDegreeOfParallelism)
		{
			if (maxDegreeOfParallelism < 1)
			{
				throw new ArgumentOutOfRangeException("maxDegreeOfParallelism");
			}
			_maxDegreeOfParallelism = maxDegreeOfParallelism;
		}

		protected sealed override void QueueTask(Task task)
		{
			lock (_tasks)
			{
				_tasks.AddLast(task);
				if (_delegatesQueuedOrRunning < _maxDegreeOfParallelism)
				{
					_delegatesQueuedOrRunning++;
					NotifyThreadPoolOfPendingWork();
				}
			}
		}

		private void NotifyThreadPoolOfPendingWork()
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("NotifyThreadPoolOfPendingWork Entered", "NotifyThreadPoolOfPendingWork", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\LimitedConcurrencyLevelTaskScheduler.cs", 55);
			}
			ThreadPool.UnsafeQueueUserWorkItem((object? _) =>
			{
				_currentThreadIsProcessingItems = true;
				try
				{
					while (true)
					{
						Task value;
						lock (_tasks)
						{
							if (_tasks.Count == 0)
							{
								_delegatesQueuedOrRunning--;
								break;
							}
							value = _tasks.First.Value;
							_tasks.RemoveFirst();
						}
						TryExecuteTask(value);
					}
				}
				catch (Exception ex)
				{
					ILogger val2 = logger;
					if (val2 != null)
					{
						val2.WriteError(ex.Message, (string)null, (string)null, "NotifyThreadPoolOfPendingWork", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\LimitedConcurrencyLevelTaskScheduler.cs", 88);
					}
				}
				finally
				{
					_currentThreadIsProcessingItems = false;
				}
			}, null);
		}

		protected sealed override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
		{
			if (!_currentThreadIsProcessingItems)
			{
				return false;
			}
			if (taskWasPreviouslyQueued)
			{
				if (TryDequeue(task))
				{
					return TryExecuteTask(task);
				}
				return false;
			}
			return TryExecuteTask(task);
		}

		protected sealed override bool TryDequeue(Task task)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("TryDequeue Entered", "TryDequeue", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\LimitedConcurrencyLevelTaskScheduler.cs", 115);
			}
			lock (_tasks)
			{
				return _tasks.Remove(task);
			}
		}

		protected sealed override IEnumerable<Task> GetScheduledTasks()
		{
			bool lockTaken = false;
			try
			{
				Monitor.TryEnter(_tasks, ref lockTaken);
				if (lockTaken)
				{
					return _tasks;
				}
				throw new NotSupportedException();
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "GetScheduledTasks", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\LimitedConcurrencyLevelTaskScheduler.cs", 134);
				}
				throw new Exception(ex.Message);
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(_tasks);
				}
			}
		}
	}
	public class MacroModeProvider : IMacroModeProvider
	{
		private DeviceManager _deviceManager;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public int MacroModesCount { get; }

		public int CurrentMode { get; private set; }

		public uint[] Colors { get; }

		public event OnModeChangedEvent ModeChanged;

		internal MacroModeProvider(DeviceManager deviceManager)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In MacroModeProvider() PID:" + deviceManager.PID, ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\MacroModeProvider.cs", 47);
			}
			_deviceManager = deviceManager;
			_deviceManager.Connected += _deviceManager_Connected;
			MacroInfo macroInfo = _deviceManager.MetaData?.MacroInfo;
			if (macroInfo != null)
			{
				MacroModesCount = macroInfo.NumberOfModes;
				CurrentMode = -1;
				Colors = macroInfo.Colors;
			}
		}

		private void _deviceManager_Connected(object sender)
		{
		}

		public Result SetMode(int modeID)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("In SetMode() modeID:" + modeID, "SetMode", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\MacroModeProvider.cs", 78);
			}
			if (modeID >= 1 && modeID <= MacroModesCount)
			{
				CurrentMode = modeID;
				if (_deviceManager.IsConnected)
				{
					_deviceManager.MacroDevice.SetCurrentMacroMode(modeID);
				}
				ModeChanged?.Invoke(this, CurrentMode);
				return Result.Success;
			}
			return Result.Failure;
		}
	}
	internal class ThreadedQueue
	{
		private class ValueInfo
		{
			public Guid _callBackId;

			public object _value;

			public Func<ValueInfo, IEnumerable<ValueInfo>, bool> _duplicateEntryFinderCallBack;

			public Action<ValueInfo> _entryProcessorCallBack;
		}

		public delegate bool DuplicateEntryFinderCallBack<T>(T value, T[] valuesToCompareArray, IEnumerable<object> allValues);

		public delegate void EntryProcessorCallBack<T>(T value);

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private volatile bool _isStarted;

		private Queue<ValueInfo> _itemQueue;

		private Thread _thread;

		private EventWaitHandle _queueReadyEvent;

		private EventWaitHandle _threadExitEvent;

		public ThreadedQueue()
		{
			_itemQueue = new Queue<ValueInfo>();
		}

		public Action<T> RegisterCallBack<T>(DuplicateEntryFinderCallBack<T> duplicateEntryFinderCallBack, EntryProcessorCallBack<T> entryProcessorCallBack)
		{
			Func<ValueInfo, IEnumerable<ValueInfo>, bool> duplicateEntryFinderCallBackInline = (ValueInfo value, IEnumerable<ValueInfo> valuesToCompare) =>
			{
				try
				{
					if (duplicateEntryFinderCallBack != null)
					{
						T[] valuesToCompareArray = (from i in valuesToCompare
							where i._callBackId == value._callBackId
							select i._value).ToList().Cast<T>().ToArray();
						return duplicateEntryFinderCallBack((T)value._value, valuesToCompareArray, valuesToCompare.Select((ValueInfo a) => a._value).ToList());
					}
				}
				catch (Exception ex)
				{
					ILogger val = logger;
					if (val != null)
					{
						val.WriteError(ex.Message, (string)null, (string)null, "RegisterCallBack", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\ThreadedQueue.cs", 67);
					}
					return true;
				}
				return false;
			};
			Action<ValueInfo> entryProcessorCallBackInline = (ValueInfo value) =>
			{
				try
				{
					entryProcessorCallBack?.Invoke((T)value._value);
				}
				catch (Exception ex)
				{
					ILogger val = logger;
					if (val != null)
					{
						val.WriteError(ex.Message, (string)null, (string)null, "RegisterCallBack", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXCommunicationPlugins\\Common\\Core\\Common\\ThreadedQueue.cs", 82);
					}
				}
			};
			Guid callbackId = Guid.NewGuid();
			return (T value) =>
			{
				if (value != null)
				{
					if (_isStarted && _itemQueue.Count > 15)
					{
						Thread.Sleep(10);
					}
					lock (this)
					{
						if (_isStarted)
						{
							ValueInfo item = new ValueInfo
							{
								_callBackId = callbackId,
								_duplicateEntryFinderCallBack = duplicateEntryFinderCallBackInline,
								_entryProcessorCallBack = entryProcessorCallBackInline,
								_value = value
							};
							_itemQueue.Enqueue(item);
							_queueReadyEvent.Set();
						}
					}
				}
			};
		}

		public void Start()
		{
			lock (this)
			{
				if (!_isStarted)
				{
					_isStarted = true;
					_queueReadyEvent = new AutoResetEvent(initialState: false);
					_threadExitEvent = new ManualResetEvent(initialState: false);
					_thread = new Thread(threadProc);
					_thread.IsBackground = true;
					_thread.Name = "ThreadedQueue thread";
					_thread.Start();
				}
			}
		}

		public void Stop()
		{
			bool flag = false;
			lock (this)
			{
				if (_isStarted)
				{
					_isStarted = false;
					_threadExitEvent.Set();
					flag = true;
				}
			}
			if (flag)
			{
				_thread.Join();
				_threadExitEvent.Dispose();
				_threadExitEvent = null;
				_queueReadyEvent.Dispose();
				_queueReadyEvent = null;
				_itemQueue.Clear();
			}
		}

		private void threadProc()
		{
			Queue<ValueInfo> queue = new Queue<ValueInfo>();
			WaitHandle[] array = new EventWaitHandle[2] { _threadExitEvent, _queueReadyEvent };
			WaitHandle[] waitHandles = array;
			while (_isStarted)
			{
				lock (this)
				{
					if (_itemQueue.Count > 0)
					{
						ValueInfo valueInfo = _itemQueue.Dequeue();
						while (valueInfo != null)
						{
							queue.Enqueue(valueInfo);
							if (_itemQueue.Count > 0)
							{
								valueInfo = _itemQueue.Dequeue();
								continue;
							}
							break;
						}
					}
				}
				ValueInfo valueInfo2 = null;
				while (queue.Count > 0)
				{
					valueInfo2 = queue.Dequeue();
					if (valueInfo2 == null || valueInfo2._duplicateEntryFinderCallBack == null || !valueInfo2._duplicateEntryFinderCallBack(valueInfo2, queue))
					{
						break;
					}
					valueInfo2 = null;
				}
				if (valueInfo2 != null && valueInfo2._entryProcessorCallBack != null)
				{
					valueInfo2._entryProcessorCallBack(valueInfo2);
				}
				if (queue.Count == 0 && WaitHandle.WaitAny(waitHandles) == 0)
				{
					break;
				}
			}
		}
	}
}
