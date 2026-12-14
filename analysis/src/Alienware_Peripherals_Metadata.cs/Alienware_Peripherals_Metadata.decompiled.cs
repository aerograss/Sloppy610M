#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Alienware_Peripherals_Metadata.Classes;
using Newtonsoft.Json;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: AssemblyTitle("ACC Device Metadata Library")]
[assembly: AssemblyDescription("ACC Device Metadata Library")]
[assembly: AssemblyConfiguration("")]
[assembly: ComVisible(false)]
[assembly: Guid("c77f9f02-a8b5-4ad3-8e8b-61b4aea815f3")]
[assembly: AssemblyCompany("Dell Technologies Inc.")]
[assembly: AssemblyProduct("Alienware Command Center")]
[assembly: AssemblyCopyright("Copyright 2026 Dell Technologies Inc. or its subsidiaries. All Rights Reserved.")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyFileVersion("6.10.0.0")]
[assembly: AssemblyInformationalVersion("6.10.0.0")]
[assembly: TargetFramework(".NETCoreApp,Version=v10.0", FrameworkDisplayName = ".NET 10.0")]
[assembly: AssemblyVersion("6.10.0.0")]
[module: RefSafetyRules(11)]
namespace Alienware_Peripherals_Metadata.Helper
{
	public static class DeviceMetadataReader
	{
		private const string METADATA_FILENAME = "DeviceMetadata.json";

		public static DeviceMetadata ReadFromResource(string model)
		{
			try
			{
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				string text = executingAssembly.GetManifestResourceNames().FirstOrDefault((string x) => x.EndsWith(model + ".DeviceMetadata.json"));
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				DeviceMetadata result = null;
				string text2 = "";
				using (Stream stream = executingAssembly.GetManifestResourceStream(text))
				{
					if (stream != null)
					{
						using StreamReader streamReader = new StreamReader(stream);
						text2 = streamReader.ReadToEnd();
					}
				}
				if (!string.IsNullOrEmpty(text2))
				{
					result = JsonConvert.DeserializeObject<DeviceMetadata>(text2);
				}
				return result;
			}
			catch (Exception value)
			{
				Trace.TraceError($"DeviceMetadataReader.ReadFromResource failed for model '{model}': {value}");
			}
			return null;
		}
	}
}
namespace Alienware_Peripherals_Metadata.Classes
{
	public class ActionInfo
	{
		public int Effect { get; set; }

		public int Tempo { get; set; }

		public int Duration { get; set; }

		public uint[] Colors { get; set; }
	}
	public class AnimationCapabilitiesInfo
	{
		public int SupportLevel { get; set; }

		public int WorkingMode { get; set; }

		public bool SupportsBrightnessCtrl { get; set; }

		public bool SupportsTempoCtrl { get; set; }

		public bool SupportsDurationCtrl { get; set; }

		public int[] SupportedDurations { get; set; }

		public int NumberOfColorSupported { get; set; }

		public int SupportedDirections { get; set; }

		public bool SupportsAngleCtrl { get; set; }
	}
	public class AnimationInfo
	{
		public int ID { get; set; }

		public string Description { get; set; }

		public AnimationCapabilitiesInfo Capabilities { get; set; }

		public int Brightness { get; set; }

		public int Tempo { get; set; }

		public int Duration { get; set; }

		public uint[] Colors { get; set; }

		public int Direction { get; set; }

		public int Angle { get; set; }

		public SequenceInfo[] Sequences { get; set; }
	}
	public class Constants
	{
		public const string AW920H_MARKETING_MODEL = "Alienware 920H";

		public const string AW720H_MARKETING_MODEL = "Alienware 720H";

		public const string AW520H_MARKETING_MODEL = "Alienware 520H";

		public const string AWPROHEADSET_MARKETING_MODEL = "Alienware Pro Gaming Headset";

		public const string AW725H_MARKETING_MODEL = "Alienware 725H";

		public const string AW510K_MARKETING_MODEL = "Alienware 510K";

		public const string AW420K_MARKETING_MODEL = "Alienware 420K";

		public const string AW768_MARKETING_MODEL = "Alienware AW768";

		public const string AW568_MARKETING_MODEL = "Alienware AW568";

		public const string AW410K_MARKETING_MODEL = "Alienware 410K";

		public const string AW310K_MARKETING_MODEL = "Alienware 310K";

		public const string AW920K_MARKETING_MODEL = "Alienware 920K";

		public const string PROKB_MARKETING_MODEL = "Alienware Pro Gaming Keyboard";

		public const string GREGOR_DONGEL_MARKETING_MODEL = "Alienware 610M";

		public const string AW320M_MARKETING_MODEL = "Alienware 320M";

		public const string SNOW_MARKETING_MODEL = "Alienware 510M";

		public const string AW620M_MARKETING_MODEL = "Alienware 620M";

		public const string AW720M_MARKETING_MODEL = "Alienware 720M";

		public const string TYRION_MARKETING_MODEL = "Alienware 310M";

		public const string PROMOUSE_MARKETING_MODEL = "Alienware Pro Wireless Gaming Mouse";
	}
	public class DeviceInfo
	{
		public string VID { get; set; }

		public string PID { get; set; }

		public string Model { get; set; }

		public string Name { get; set; }

		public int DeviceType { get; set; }

		public int SupportedInterfaces { get; set; }

		public int SupportedKeyboardLayout { get; set; }

		public bool ConvertPredefinedAnimation { get; set; }

		public int AudioDeviceCapability { get; set; }
	}
	public class DeviceMetadata
	{
		public DeviceInfo DeviceInfo { get; set; }

		public LigthingInfo LigthingInfo { get; set; }

		public LigthingInfo LigthingInfo2 { get; set; }

		public LigthingInfo LigthingInfo3 { get; set; }

		public MacroInfo MacroInfo { get; set; }
	}
	public class GroupInfo
	{
		public int ID { get; set; }

		public string Description { get; set; }

		public int[] LEDs { get; set; }
	}
	public class KeyInfo
	{
		public int ScanCode { get; set; }

		public string Name { get; set; }

		public int Flags { get; set; }

		public bool IsMacroModeAttached { get; set; }

		public int KeyConfigurationType { get; set; }
	}
	public class LedInfo
	{
		public int ID { get; set; }

		public string Description { get; set; }

		public bool CanBeTurnedOff { get; set; }

		public bool IsPowerStatusLED { get; set; }

		public bool IsMacroModeAttached { get; set; }

		public int PseudoDeviceIndex { get; set; }
	}
	public class LightingCapabilitiesInfo
	{
		public int SupportedEffects { get; set; }

		public KeyValuePair<string, int>[] Tempo { get; set; }

		public KeyValuePair<string, int>[] Duration { get; set; }

		public int BrightnessControlLevel { get; set; }

		public MinMaxValuesInfo Brightness { get; set; }

		public int Directions { get; set; }

		public MinMaxValuesInfo Angle { get; set; }

		public bool OnKeyPressSupported { get; set; }

		public bool CanChangeBootupAnimation { get; set; }

		public int CustomAnimationsSupport { get; set; }

		public bool IsOverlappingSupported { get; set; }
	}
	public class LigthingInfo
	{
		public int MainLedID { get; set; }

		public LedInfo[] Leds { get; set; }

		public GroupInfo[] Groups { get; set; }

		public AnimationInfo[] Animations { get; set; }

		public LightingCapabilitiesInfo LightingCapabilities { get; set; }
	}
	public class MacroCapabilitiesInfo
	{
		public int SupportedActions { get; set; }

		public bool SupportsKeyPressRepetition { get; set; }

		public bool SupportsWhileToggleRepetition { get; set; }

		public MinMaxValuesInfo DelayRange { get; set; }
	}
	public class MacroInfo
	{
		public int NumberOfModes { get; set; }

		public uint[] Colors { get; set; }

		public KeyInfo[] Keys { get; set; }

		public MacroCapabilitiesInfo MacroCapabilities { get; set; }
	}
	public class MinMaxValuesInfo
	{
		public int Min { get; set; }

		public int Max { get; set; }

		public int Step { get; set; }
	}
	public class SequenceInfo
	{
		public bool IsLooped { get; set; }

		public int PlayOnEvent { get; set; }

		public int[] LEDs { get; set; }

		public ActionInfo[] Actions { get; set; }
	}
}
