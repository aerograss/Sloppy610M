using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AWCC.FX.Core.Common;
using AWCC.FX.Core.Constant;
using AWCC.FX.Core.Lighting;
using AWCC.FX.Core.Macro;
using AWCC.FX.Core.Metadata.Win32.Classes;
using AWCC.FX.Core.Profile;
using AWCC.FX.Core.Settings;
using Dell.Client.DTHUtility;
using Dell.Client.Framework.Agent;
using Dell.Client.Framework.Common;
using Dell.Client.Framework.Interfaces;
using Microsoft.UI.Xaml.Controls;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using Windows.Foundation;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: TargetFramework(".NETCoreApp,Version=v10.0", FrameworkDisplayName = ".NET 10.0")]
[assembly: AssemblyCompany("AWCC.FX.Core")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyCopyright("Copyright 2026 Dell Inc. or its subsidiaries. All Rights Reserved.")]
[assembly: AssemblyFileVersion("6.14.104.0")]
[assembly: AssemblyInformationalVersion("6.14.104.0")]
[assembly: AssemblyProduct("Alienware Command Center")]
[assembly: AssemblyTitle("AWCC.FX.Core")]
[assembly: TargetPlatform("Windows10.0.19041.0")]
[assembly: SupportedOSPlatform("Windows10.0.17763.0")]
[assembly: AssemblyVersion("6.14.104.0")]
[module: RefSafetyRules(11)]
namespace AWCC.FX.Core.Settings
{
	public interface ISettingsManager
	{
		void ApplySettings(IDictionary<string, string> settings);

		void RestoreDefaults();
	}
}
namespace AWCC.FX.Core.Profile
{
	public interface IPreconditionRequirements
	{
		Dictionary<PreConditionType, object> Precondition { get; set; }
	}
	public interface IProfileManager
	{
		Result GetMaxNumberOfProfiles(out int maxNumOfProfiles);

		Result GetProfiles(out IList<Profile> profiles);

		Result SaveProfile(Profile profile);
	}
	public interface IProfileManager2 : IProfileManager
	{
		bool DeleteProfileCapability { get; }

		IStatusOnboardMemorySupport StatusOnboardMemorySupport { get; }

		Result GetPreConditionRequirementsForOnboardMemoryStorage(out IPreconditionRequirements PreconditionRequirements);

		Result DeletePreset(int profileID);
	}
	public interface IStatusOnboardMemorySupport
	{
		bool Enabled { get; set; }

		string ErrorMessage { get; set; }
	}
	public sealed class LightingProfile
	{
		public Animation Animation { get; set; }

		public PredefinedAnimation PredefinedAnimation { get; set; }
	}
	public sealed class MacroProfile
	{
		public IList<ActionPerKey> KeyActions { get; set; }
	}
	public class PreconditionRequirements : IPreconditionRequirements
	{
		private Dictionary<PreConditionType, object> _precondition;

		public Dictionary<PreConditionType, object> Precondition
		{
			get
			{
				return _precondition;
			}
			set
			{
				_precondition = value;
			}
		}
	}
	public sealed class Profile
	{
		public int ID { get; }

		public string Name { get; set; }

		public byte[] Image { get; set; }

		public LightingProfile LightingProfile { get; set; }

		public MacroProfile MacroProfile { get; set; }

		public SettingProfile SettingProfile { get; set; }

		public uint[] MacroModesColors { get; set; }

		public Profile(int id, string name, byte[] image, LightingProfile lightingProfile, MacroProfile macroProfile, SettingProfile settingProfile, uint[] macroModesColors)
		{
			ID = id;
			Name = name;
			LightingProfile = lightingProfile;
			MacroProfile = macroProfile;
			SettingProfile = settingProfile;
			Image = image;
			MacroModesColors = macroModesColors;
		}
	}
	public sealed class SettingProfile
	{
		public IDictionary<string, string> DeviceSettings { get; set; }
	}
	public class StatusOnboardMemorySupport : IStatusOnboardMemorySupport
	{
		private bool _enabled;

		private string _errorMessage;

		public bool Enabled
		{
			get
			{
				return _enabled;
			}
			set
			{
				_enabled = value;
			}
		}

		public string ErrorMessage
		{
			get
			{
				return _errorMessage;
			}
			set
			{
				_errorMessage = value;
			}
		}
	}
}
namespace AWCC.FX.Core.Macro
{
	public sealed class ActionPerKey
	{
		public int KeyID { get; set; }

		public IList<ActionPerMode> ActionPerMode { get; set; }
	}
	public sealed class ActionPerMode
	{
		public int ModeID { get; set; }

		[JsonProperty(/*Could not decode attribute arguments.*/)]
		public KeyAction Macro { get; set; }
	}
	public sealed class CustomAction : KeyAction
	{
		public override Guid ID { get; }

		public override string Name { get; }

		public override ActionType ActionType { get; }

		public IList<int> TargetKeys { get; }

		public string Description { get; }

		public DialRockerAction DialRockerAction { get; set; }

		public CustomAction(Guid id, string name, IList<int> targetKeys, string description, DialRockerAction _dialRockerAction = DialRockerAction.Default)
		{
			ID = id;
			Name = name;
			ActionType = ActionType.Custom;
			TargetKeys = targetKeys;
			Description = description;
			DialRockerAction = _dialRockerAction;
		}
	}
	public interface IMacroFolder
	{
		Guid ID { get; }

		string Name { get; set; }

		bool IsDefault { get; }

		bool CanDelete { get; }

		ReadOnlyObservableCollection<KeyAction> KeyActions { get; }
	}
	public interface IMacroManager
	{
		Result GetMacroCapabilites(out MacroCapabilities macroCapabilites);

		Result GetKeys(out IList<Key> keys);

		Result SetKeyActions(IList<ActionPerKey> actionsPerKey, bool isTemporal);
	}
	public interface IMacroManager2 : IMacroManager
	{
		IList<CustomAction> GetCustomActions();
	}
	public interface IMacroManager3 : IMacroManager
	{
		IList<ActionPerKey> LastActionsPerKey { get; }
	}
	public interface IMacroManager4 : IMacroManager
	{
		Result SetKeyActions(IList<ActionPerKey> actionsPerKey, bool isTemporal, bool isSwitch);
	}
	public interface IMacroRepository
	{
		ReadOnlyObservableCollection<IMacroFolder> AllFolders { get; }

		Guid MyMacroFolderId { get; }

		Guid AllMacroFolderId { get; }

		Guid NewFolderId { get; }

		Task<bool> AddKeyActionAsync(KeyAction keyAction, IMacroFolder macroFolder);

		Task<bool> RemoveKeyActionAsync(KeyAction keyAction, bool removeFromRepository = true);

		Task<IMacroFolder> CreateNewFolderAsync(string folderName);

		Task<bool> RemoveFolderAsync(IMacroFolder macroFolder);

		Task<IMacroFolder> CreateNewTempFolderAsync(string folderName);

		Task<bool> RemoveTempFolderAsync(IMacroFolder macroFolder);

		KeyAction FindKeyAction(Guid id);

		Task<bool> AddCustomActionsAsync(IList<CustomAction> customActions);
	}
	public sealed class Key
	{
		public int ID { get; }

		public string Name { get; }

		public int Flags { get; }

		public KeyCapabilities Capabilities { get; }

		public Key(int id, string name, int flags, KeyCapabilities capabilities)
		{
			ID = id;
			Name = name;
			Flags = flags;
			Capabilities = capabilities;
		}
	}
	public class KeyAction
	{
		public virtual Guid ID { get; }

		public virtual string Name { get; }

		public virtual ActionType ActionType { get; }
	}
	public sealed class KeyActionSerializationBinder : ISerializationBinder
	{
		private static readonly Dictionary<string, Type> AllowedTypes = CreateAllowedTypes();

		private static Dictionary<string, Type> CreateAllowedTypes()
		{
			Dictionary<string, Type> dictionary = new Dictionary<string, Type>(StringComparer.Ordinal);
			Type[] array = new Type[9]
			{
				typeof(KeyAction),
				typeof(Keystroke),
				typeof(Macro),
				typeof(Shortcut),
				typeof(TextBlock),
				typeof(CustomAction),
				typeof(MacroEvent),
				typeof(TimeSpanEvent),
				typeof(KeyboardEvent)
			};
			foreach (Type type in array)
			{
				dictionary[type.FullName] = type;
			}
			return dictionary;
		}

		public Type BindToType(string assemblyName, string typeName)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (typeName != null && AllowedTypes.TryGetValue(typeName, out var value))
			{
				return value;
			}
			throw new JsonSerializationException("Rejected type '" + typeName + "' while reading the keybind store: it is not one of the known keybind types.");
		}

		public void BindToName(Type serializedType, out string assemblyName, out string typeName)
		{
			assemblyName = serializedType?.Assembly?.FullName;
			typeName = serializedType?.FullName;
		}
	}
	public sealed class KeyboardEvent : MacroEvent
	{
		public override Guid ID { get; }

		public override MacroEventType Type { get; }

		public ushort VirtualKey { get; }

		public int Msg { get; }

		public short ScanCode { get; }

		public ushort Flags { get; }

		public int Extra { get; }

		public string KeyName { get; }

		[JsonConstructor]
		public KeyboardEvent(Guid id, ushort virtualKey, int msg, short scanCode, ushort flags, int extra, string keyName)
		{
			ID = id;
			Type = MacroEventType.Keyboard;
			VirtualKey = virtualKey;
			Msg = msg;
			ScanCode = scanCode;
			Flags = flags;
			Extra = extra;
			KeyName = keyName;
		}
	}
	public sealed class KeyCapabilities
	{
		public KeyConfigurationType KeyType { get; }

		public bool IsMacroModeAttached { get; }

		public KeyCapabilities(KeyConfigurationType keyType, bool isMacroModeAttached)
		{
			KeyType = keyType;
			IsMacroModeAttached = isMacroModeAttached;
		}
	}
	public sealed class Keystroke : KeyAction
	{
		public override Guid ID { get; }

		public override string Name { get; }

		public override ActionType ActionType { get; }

		public IList<MacroEvent> Events { get; }

		public RepeatOption RepeatOption { get; }

		public int Delay { get; }

		public int MaxRepeatCount { get; set; }

		[JsonConstructor]
		public Keystroke(Guid id, string name, ActionType actionType, RepeatOption repeatOption, int delay, IList<MacroEvent> events)
		{
			ID = id;
			Name = name;
			ActionType = actionType;
			RepeatOption = repeatOption;
			Delay = delay;
			Events = events;
		}
	}
	public sealed class Macro : KeyAction
	{
		public override Guid ID { get; }

		public override string Name { get; }

		public override ActionType ActionType { get; }

		public bool RecordDelay { get; set; }

		public bool RecordDefaultDelay { get; set; }

		public bool RecordNoDelay { get; set; }

		public IList<MacroEvent> Events { get; set; }

		public RepeatOption RepeatOption { get; }

		public int Delay { get; }

		public int MaxRepeatCount { get; set; }

		[JsonConstructor]
		public Macro(Guid id, string name, ActionType actionType, bool recordDelay, bool recordDefaultDelay, bool recordNoDelay, RepeatOption repeatOption, int delay, IList<MacroEvent> events)
		{
			ID = id;
			Name = name;
			ActionType = actionType;
			RecordDelay = recordDelay;
			RecordDefaultDelay = recordDefaultDelay;
			RecordNoDelay = recordNoDelay;
			RepeatOption = repeatOption;
			Delay = delay;
			Events = events;
		}
	}
	public sealed class MacroCapabilities
	{
		public ActionType SupportedActions { get; }

		public RepetitionCapabilities RepetitionCaps { get; }

		public MacroCapabilities(ActionType supportedActions, RepetitionCapabilities repetitionCaps)
		{
			SupportedActions = supportedActions;
			RepetitionCaps = repetitionCaps;
		}
	}
	[JsonConverter(typeof(MacroEventConverter))]
	public class MacroEvent
	{
		public virtual Guid ID { get; }

		public virtual MacroEventType Type { get; }
	}
	public class MacroEventConverter : JsonConverter
	{
		public override bool CanWrite => false;

		public override bool CanConvert(Type objectType)
		{
			return typeof(MacroEvent).IsAssignableFrom(objectType);
		}

		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			JObject val = JObject.Load(reader);
			JToken val2 = val["Type"];
			if (val2 == null)
			{
				return null;
			}
			MacroEventType result;
			if ((int)val2.Type == 6)
			{
				result = (MacroEventType)Extensions.Value<int>((IEnumerable<JToken>)val2);
			}
			else if (!Enum.TryParse<MacroEventType>(Extensions.Value<string>((IEnumerable<JToken>)val2), ignoreCase: true, out result))
			{
				return null;
			}
			switch (result)
			{
			case MacroEventType.TimeSpan:
			{
				JToken val10 = val["ID"];
				Guid id2 = ((val10 != null) ? val10.ToObject<Guid>() : Guid.Empty);
				JToken val11 = val["Milliseconds"];
				return new TimeSpanEvent(id2, (val11 != null) ? Extensions.Value<double>((IEnumerable<JToken>)val11) : 0.0);
			}
			case MacroEventType.Keyboard:
			{
				JToken val3 = val["ID"];
				Guid id = ((val3 != null) ? val3.ToObject<Guid>() : Guid.Empty);
				JToken val4 = val["VirtualKey"];
				int virtualKey = ((val4 != null) ? Extensions.Value<ushort>((IEnumerable<JToken>)val4) : 0);
				JToken val5 = val["Msg"];
				int msg = ((val5 != null) ? Extensions.Value<int>((IEnumerable<JToken>)val5) : 0);
				JToken val6 = val["ScanCode"];
				int scanCode = ((val6 != null) ? Extensions.Value<short>((IEnumerable<JToken>)val6) : 0);
				JToken val7 = val["Flags"];
				int flags = ((val7 != null) ? Extensions.Value<ushort>((IEnumerable<JToken>)val7) : 0);
				JToken val8 = val["Extra"];
				int extra = ((val8 != null) ? Extensions.Value<int>((IEnumerable<JToken>)val8) : 0);
				JToken val9 = val["KeyName"];
				return new KeyboardEvent(id, (ushort)virtualKey, msg, (short)scanCode, (ushort)flags, extra, (val9 != null) ? Extensions.Value<string>((IEnumerable<JToken>)val9) : null);
			}
			default:
				return null;
			}
		}

		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			throw new NotImplementedException();
		}
	}
	public sealed class RepetitionCapabilities
	{
		public bool KeyPress { get; }

		public bool Toggling { get; }

		public MinMaxValues Delay { get; }

		public bool RepeatXNumberOfTimes { get; set; }

		public RepetitionCapabilities(bool keyPress, bool toggling, MinMaxValues delay)
		{
			KeyPress = keyPress;
			Toggling = toggling;
			Delay = delay;
		}
	}
	public sealed class Shortcut : KeyAction
	{
		public override Guid ID { get; }

		public override string Name { get; }

		public override ActionType ActionType { get; }

		public string Path { get; }

		public Shortcut(Guid id, string name, ActionType actionType, string path)
		{
			ID = id;
			Name = name;
			ActionType = actionType;
			Path = path;
		}
	}
	public sealed class TextBlock : KeyAction
	{
		public override Guid ID { get; }

		public override string Name { get; }

		public override ActionType ActionType { get; }

		public string Text { get; }

		public RepeatOption RepeatOption { get; }

		public int Delay { get; }

		public int MaxRepeatCount { get; set; }

		public TextBlock(Guid id, string name, ActionType actionType, RepeatOption repeatOption, int delay, string text)
		{
			ID = id;
			Name = name;
			ActionType = actionType;
			RepeatOption = repeatOption;
			Delay = delay;
			Text = text;
		}
	}
	public sealed class TimeSpanEvent : MacroEvent
	{
		public override Guid ID { get; }

		public override MacroEventType Type { get; }

		public double Milliseconds { get; set; }

		[JsonConstructor]
		public TimeSpanEvent(Guid id, double milliseconds)
		{
			ID = id;
			Type = MacroEventType.TimeSpan;
			Milliseconds = milliseconds;
		}
	}
}
namespace AWCC.FX.Core.Lighting
{
	public sealed class Animation
	{
		public int ID { get; set; }

		public string Name { get; set; }

		public IList<Sequence> Sequence { get; set; }

		public uint[] Colors { get; set; }

		public int Brightness { get; set; }

		public int Duration { get; set; }

		public Effect Effect { get; set; }

		public Direction Direction { get; set; }

		public Animation(int id, string name)
		{
			ID = id;
			Name = name;
		}

		public Animation()
		{
			Sequence = new List<Sequence>();
		}

		public override string ToString()
		{
			string empty = string.Empty;
			try
			{
				string text = $"Animation => ID={ID} Description={Name}";
				empty = empty + text + Environment.NewLine;
				empty = empty + new string('-', text.Length) + Environment.NewLine;
				foreach (Sequence item in Sequence)
				{
					empty = empty + "Sequence:" + Environment.NewLine;
					empty = empty + $"\tIsLooped={item.IsLooped}" + Environment.NewLine;
					empty = empty + $"\tPlayOnEvent={item.PlayOnEvent}" + Environment.NewLine;
					string text2 = item.LEDs?.Aggregate(string.Empty, (string text4, int l) => text4 + l + " ") ?? string.Empty;
					empty = string.Concat(empty, "\tLEDs:" + text2, Environment.NewLine);
					empty += Environment.NewLine;
					foreach (LightingAction action in item.Actions)
					{
						int brightness = action.Brightness;
						int tempo = action.Tempo;
						int duration = action.Duration;
						empty = empty + "\tAction:" + Environment.NewLine;
						empty = empty + $"\t\tEffect:{action.Effect}" + Environment.NewLine;
						empty = empty + $"\t\tBrightness:{brightness}" + Environment.NewLine;
						empty = empty + $"\t\tDuration:{duration}" + Environment.NewLine;
						empty = empty + $"\t\tTempo:{tempo}" + Environment.NewLine;
						string text3 = string.Empty;
						IEnumerable<uint> color = action.Color;
						foreach (uint item2 in color ?? Enumerable.Empty<uint>())
						{
							text3 += $"0x{item2:X8} ";
						}
						empty = string.Concat(empty, "\t\tColors:" + text3, Environment.NewLine);
						empty += Environment.NewLine;
					}
				}
			}
			catch
			{
				empty = string.Empty;
			}
			return empty;
		}
	}
	public sealed class ZoneDirectionConstraint
	{
		public int GroupID { get; }

		public Direction SupportedDirections { get; }

		public ZoneDirectionConstraint(int groupId, Direction supportedDirections)
		{
			GroupID = groupId;
			SupportedDirections = supportedDirections;
		}
	}
	public sealed class AnimationCapabilities
	{
		public SupportLevel SupportLevel { get; }

		public WorkingMode WorkingMode { get; }

		public bool SupportsBrightnessCtrl { get; }

		public bool SupportsTempoCtrl { get; }

		public bool SupportsDurationCtrl { get; }

		public int NumberOfColorSupported { get; }

		public Direction SupportedDirections { get; }

		public bool SupportsAngleCtrl { get; }

		public int[] SupportedDurations { get; }

		public ZoneDirectionConstraint[] ZoneDirectionConstraints { get; }

		public AnimationCapabilities(SupportLevel supportLevel, WorkingMode workingMode, bool supportsBrightnessCtrl, bool supportsTempoCtrl, bool supportsDurationCtrl, int numberOfColorSupported, Direction supportedDirections, bool supportsAngleCtrl, int[] supportedDurations, ZoneDirectionConstraint[] zoneDirectionConstraints = null)
		{
			SupportLevel = supportLevel;
			WorkingMode = workingMode;
			SupportsBrightnessCtrl = supportsBrightnessCtrl;
			SupportsTempoCtrl = supportsTempoCtrl;
			SupportsDurationCtrl = supportsDurationCtrl;
			NumberOfColorSupported = numberOfColorSupported;
			SupportedDirections = supportedDirections;
			SupportsAngleCtrl = supportsAngleCtrl;
			SupportedDurations = supportedDurations;
			ZoneDirectionConstraints = zoneDirectionConstraints;
		}

		public Direction GetEffectiveSupportedDirections(IList<int> selectedGroupIds, bool allZonesSelected)
		{
			if (ZoneDirectionConstraints == null || ZoneDirectionConstraints.Length == 0)
			{
				return SupportedDirections;
			}
			if (allZonesSelected)
			{
				return ZoneDirectionConstraints.Select((ZoneDirectionConstraint c) => c.SupportedDirections).Aggregate((Direction a, Direction b) => a | b);
			}
			if (selectedGroupIds == null || selectedGroupIds.Count == 0)
			{
				return SupportedDirections;
			}
			HashSet<int> selectedGroupIdSet = new HashSet<int>(selectedGroupIds);
			List<Direction> list = (from c in ZoneDirectionConstraints
				where selectedGroupIdSet.Contains(c.GroupID)
				select c.SupportedDirections).ToList();
			if (list.Count == 0)
			{
				return SupportedDirections;
			}
			return list.Aggregate((Direction a, Direction b) => a & b);
		}
	}
	public class DeviceLightingModeStatus
	{
		public DeviceLightingInterfaceMode DesiredMode { get; set; }

		public DeviceLightingInterfaceMode FirmwareReportedMode { get; set; }

		public bool IsLampArrayHidPresent { get; set; }

		public DeviceLightingModeStatus()
		{
		}

		public DeviceLightingModeStatus(DeviceLightingInterfaceMode desiredMode, DeviceLightingInterfaceMode firmwareReportedMode, bool isLampArrayHidPresent)
		{
			DesiredMode = desiredMode;
			FirmwareReportedMode = firmwareReportedMode;
			IsLampArrayHidPresent = isLampArrayHidPresent;
		}
	}
	public enum OrchestratorState
	{
		Init,
		Enumerating,
		Validating,
		VendorActive,
		LampArrayActive,
		DesyncFwLampArray,
		DesyncEnumLampArray,
		RecoveryPending,
		RecoveryValidating,
		Quarantined
	}
	public enum EnumerationCause
	{
		FwReboot,
		UserReconnect,
		Unknown
	}
	public class DeviceSession
	{
		public string DeviceId { get; }

		public int Instance { get; }

		public DeviceLightingInterfaceMode DesiredMode { get; set; }

		public DeviceLightingInterfaceMode ReportedFirmwareMode { get; set; }

		public bool IsLampArrayHidPresent { get; set; }

		public OrchestratorState OrchestratorState { get; set; }

		public DateTime? LastModeCommandTime { get; set; }

		public bool RecoveryActive { get; set; }

		public int RecoveryAttempts { get; set; }

		public DateTime? RecoveryStartTime { get; set; }

		public DateTime? LastAttemptTime { get; set; }

		public OrchestratorState ExpectedState { get; set; }

		public OrchestratorState LastObservedState { get; set; }

		public string LastFailureSignature { get; set; }

		public DeviceSession(string deviceId, int instance = 0)
		{
			DeviceId = deviceId ?? throw new ArgumentNullException("deviceId");
			Instance = instance;
		}

		public static string BuildDeviceId(string vid, string pid, string model, int instance)
		{
			return $"{vid}:{pid}:{model}:{instance}";
		}

		public static string ComputeFailureSignature(OrchestratorState expected, OrchestratorState observed)
		{
			string s = $"{expected}:{observed}";
			using SHA256 sHA = SHA256.Create();
			return Convert.ToBase64String(sHA.ComputeHash(Encoding.UTF8.GetBytes(s)), 0, 12);
		}

		public static OrchestratorState DeriveState(DeviceLightingInterfaceMode firmwareMode, bool isLampArrayHidPresent)
		{
			if (firmwareMode == DeviceLightingInterfaceMode.AlienFX && !isLampArrayHidPresent)
			{
				return OrchestratorState.VendorActive;
			}
			if ((firmwareMode == DeviceLightingInterfaceMode.LampArray) & isLampArrayHidPresent)
			{
				return OrchestratorState.LampArrayActive;
			}
			if (firmwareMode == DeviceLightingInterfaceMode.LampArray && !isLampArrayHidPresent)
			{
				return OrchestratorState.DesyncFwLampArray;
			}
			return OrchestratorState.DesyncEnumLampArray;
		}

		public DeviceLightingModeStatus GetModeStatus()
		{
			return new DeviceLightingModeStatus(DesiredMode, ReportedFirmwareMode, IsLampArrayHidPresent);
		}

		public void ResetRecovery()
		{
			RecoveryActive = false;
			RecoveryAttempts = 0;
			RecoveryStartTime = null;
			LastAttemptTime = null;
			LastFailureSignature = null;
		}
	}
	public sealed class Group
	{
		public int ID { get; }

		public string Name { get; set; }

		public IList<Led> LEDs { get; }

		public Group(int id, string name, IList<Led> leds)
		{
			ID = id;
			Name = name;
			LEDs = leds;
		}
	}
	public class DeviceLightingStateChanged : EventArgs
	{
		public string DeviceId { get; }

		public OrchestratorState PreviousState { get; }

		public OrchestratorState NewState { get; }

		public DeviceLightingModeStatus ModeStatus { get; }

		public DeviceLightingStateChanged(string deviceId, OrchestratorState previousState, OrchestratorState newState, DeviceLightingModeStatus modeStatus)
		{
			DeviceId = deviceId;
			PreviousState = previousState;
			NewState = newState;
			ModeStatus = modeStatus;
		}
	}
	public interface IDeviceLightingModeOrchestrator
	{
		event EventHandler<DeviceLightingStateChanged> DeviceStateChanged;

		void OnDeviceEnumerated(IDeviceManager deviceManager);

		void OnDeviceDisconnected(IDeviceManager deviceManager);

		Result RequestModeSwitch(IDeviceManager deviceManager, DeviceLightingInterfaceMode desiredMode);

		Result RequestModeSwitchAll(DeviceLightingInterfaceMode desiredMode, IEnumerable<IDeviceManager> allDevices);

		DeviceSession GetSession(IDeviceManager deviceManager);

		DeviceSession GetSession(string deviceId);

		DeviceLightingModeStatus GetModeStatus(IDeviceManager deviceManager);

		DeviceLightingModeStatus GetModeStatus(string deviceId);

		Task SaveAllSessionsAsync();
	}
	public interface ILightingManager
	{
		Result GetLightingCapabilites(out LightingCapabilities lightingCapabilities);

		Result GetLeds(out IList<Led> leds);

		Result GetGroups(out IList<Group> groups);

		Result GetPredefinedAnimations(out IList<PredefinedAnimation> animations);

		Result StartAnimation(int animationId);

		Result StopAnimation();

		Result SetDefaultCustomAnimation(Animation animation);

		Result SetDefaultPredefinedAnimation(PredefinedAnimation animation);

		Result PlayAnimation(Animation animation);

		Result PlayCustomizedPredifinedAnimation(PredefinedAnimation animation);

		Result SetBootupAnimation(int animationId);

		Result SetColorsForMacroModes(uint[] newColors);

		Result SetGlobalBrightnessLevel(int brightness, bool includePowerStatus = false);
	}
	public interface ILightingManager2 : ILightingManager
	{
		event EventHandler<DeviceLightingInterfaceModeChanged> DeviceLightingModeChanged;

		bool IsLampArrayCapable();

		DeviceLightingInterfaceModePair GetLightingMode();

		Result SetLightingMode(DeviceLightingInterfaceMode lightingMode);

		Result ReadFirmwareLightingMode();

		bool IsLampArrayHidPresent();
	}
	public interface ILightingManagerSave : ILightingManager
	{
		Result SaveDeviceLightingAnimation();
	}
	public sealed class Led
	{
		public int ID { get; }

		public string Name { get; set; }

		public LedCapabilities Capabilities { get; }

		public int PseudoDeviceIndex { get; }

		public uint Location { get; set; }

		public uint[] Position { get; set; }

		public Led(int id, string name, int pseudoDeviceIndex, LedCapabilities capabilities)
		{
			ID = id;
			Name = name;
			Capabilities = capabilities;
			PseudoDeviceIndex = pseudoDeviceIndex;
		}

		[JsonConstructor]
		public Led(int id, string name, int pseudoDeviceIndex, LedCapabilities capabilities, uint location = 134217727u, uint[] position = null)
		{
			ID = id;
			Name = name;
			Capabilities = capabilities;
			PseudoDeviceIndex = pseudoDeviceIndex;
			Location = location;
			Position = position;
		}
	}
	public sealed class LedCapabilities
	{
		public bool CanBeTurnedOff { get; }

		public bool IsMacroModeAttached { get; }

		public bool IsPowerStatusLED { get; }

		public bool IsMainLED { get; set; }

		public LedCapabilities(bool canBeTurnedOff, bool isMacroModeAttached, bool isPowerStatusLED)
		{
			CanBeTurnedOff = canBeTurnedOff;
			IsMacroModeAttached = isMacroModeAttached;
			IsPowerStatusLED = isPowerStatusLED;
		}
	}
	public sealed class LightingAction
	{
		public Effect Effect { get; set; }

		public int Brightness { get; set; }

		public uint[] Color { get; set; }

		public int Tempo { get; set; }

		public int Duration { get; set; }

		public int Direction { get; set; }
	}
	public sealed class LightingCapabilities
	{
		public Effect SupportedEffects { get; }

		public TextValueList Tempo { get; }

		public TextValueList Duration { get; }

		public BrightnessControlLevel BrightnessControlLevel { get; }

		public MinMaxValues Brightness { get; }

		public Direction Directions { get; }

		public MinMaxValues Angle { get; }

		public bool OnKeyPressSupported { get; }

		public bool CanChangeBootupAnimation { get; }

		public CustomAnimationSupportLevel CustomAnimationsSupport { get; }

		public bool IsOverlappingSupported { get; set; }

		public LightingCapabilities(Effect supportedEffects, TextValueList tempo, TextValueList duration, BrightnessControlLevel brightnessControlLevel, MinMaxValues brightness, Direction directions, MinMaxValues angle, bool onKeyPressSupported, bool canChangeBootupAnimation, CustomAnimationSupportLevel customAnimationsSupport)
		{
			SupportedEffects = supportedEffects;
			Tempo = tempo;
			Duration = duration;
			BrightnessControlLevel = brightnessControlLevel;
			Brightness = brightness;
			Directions = directions;
			Angle = angle;
			OnKeyPressSupported = onKeyPressSupported;
			CanChangeBootupAnimation = canChangeBootupAnimation;
			CustomAnimationsSupport = customAnimationsSupport;
		}
	}
	public enum DeviceLightingInterfaceMode
	{
		AlienFX,
		LampArray
	}
	public class DeviceLightingInterfaceModePair
	{
		public DeviceLightingInterfaceMode CurrentMode { get; set; }

		public DeviceLightingInterfaceMode[] AvailableModes { get; set; }

		public DeviceLightingInterfaceModePair()
		{
			AvailableModes = new DeviceLightingInterfaceMode[2]
			{
				DeviceLightingInterfaceMode.AlienFX,
				DeviceLightingInterfaceMode.LampArray
			};
		}

		public DeviceLightingInterfaceModePair(DeviceLightingInterfaceMode currentMode)
			: this()
		{
			CurrentMode = currentMode;
		}
	}
	public class DeviceLightingInterfaceModeChanged : EventArgs
	{
		public DeviceLightingInterfaceMode PreviousMode { get; set; }

		public DeviceLightingInterfaceMode NewMode { get; set; }

		public DeviceLightingInterfaceModeChanged(DeviceLightingInterfaceMode previousMode, DeviceLightingInterfaceMode newMode)
		{
			PreviousMode = previousMode;
			NewMode = newMode;
		}
	}
	public sealed class PredefinedAnimation
	{
		public int ID { get; }

		public string Name { get; set; }

		public AnimationCapabilities Capabilities { get; }

		public PlayOnEvent PlayOnEvent { get; set; }

		public IList<int> LEDs { get; set; }

		public int Brightness { get; set; }

		public int Tempo { get; set; }

		public int Duration { get; set; }

		public uint[] Colors { get; set; }

		public Direction Direction { get; set; }

		public int Angle { get; set; }

		public IList<Sequence> Preview { get; set; }

		public PredefinedAnimation(int id, string name, AnimationCapabilities capabilities, Direction direction, int angle, IList<Sequence> preview)
		{
			ID = id;
			Name = name;
			Capabilities = capabilities;
			Direction = direction;
			Angle = angle;
			Preview = preview;
		}

		public override string ToString()
		{
			return Name ?? string.Empty;
		}

		public string ToFullString()
		{
			string empty = string.Empty;
			try
			{
				int tempo = Tempo;
				int duration = Duration;
				string text = LEDs?.Aggregate(string.Empty, (string current, int l) => current + l + " ") ?? string.Empty;
				string text2 = Colors?.Aggregate(string.Empty, (string current, uint c) => current + c + " ") ?? string.Empty;
				string text3 = $"Animation => ID={ID} Description={Name}";
				empty = empty + text3 + Environment.NewLine;
				empty = empty + new string('-', text3.Length) + Environment.NewLine;
				empty = empty + $"PlayOnEvent: {PlayOnEvent}" + Environment.NewLine;
				empty = string.Concat(empty, "LEDs: " + text, Environment.NewLine);
				empty = string.Concat(empty, "Colors: " + text2, Environment.NewLine);
				empty = empty + $"Brightness: {Brightness}" + Environment.NewLine;
				empty = empty + $"Tempo: {tempo}" + Environment.NewLine;
				empty = empty + $"Duration: {duration}" + Environment.NewLine;
				empty = empty + $"Direction: {Direction}" + Environment.NewLine;
				return empty + $"Angle: {Angle}" + Environment.NewLine;
			}
			catch
			{
				return string.Empty;
			}
		}
	}
	public sealed class Sequence
	{
		public PlayOnEvent PlayOnEvent { get; set; }

		public bool IsLooped { get; set; }

		public IList<int> LEDs { get; set; }

		public IList<LightingAction> Actions { get; set; }
	}
}
namespace AWCC.FX.Core.Facade
{
	public interface IAFXDeviceDiscoveryFacade : IFrameworkPlugin
	{
		event EventHandler<FXMessage> DeviceAddOrRemoved;

		Task<List<DeviceDetails>> GetAllDevices();

		Task Discover();

		Task<string> GetAuthorizedDeviceInfo();
	}
	public interface ILightingFacade : IFrameworkPlugin
	{
		event EventHandler<DeviceLightingStateChanged> LightingModeStateChanged;

		Task<LightingCapabilities> GetLightingCapabilites(string ID);

		Task<IList<Led>> GetLeds(string ID);

		Task<IList<Group>> GetGroups(string ID);

		Task<IList<PredefinedAnimation>> GetPredefinedAnimations(string ID);

		Task<Result> StartAnimation(string ID, int animationId);

		Task<Result> StopAnimation(string ID);

		Task<Result> SetDefaultCustomAnimation(string ID, Animation animation);

		Task<Result> SetDefaultPredefinedAnimation(string ID, PredefinedAnimation animation);

		Task<Result> PlayAnimation(string ID, Animation animation);

		Task<Result> PlayCustomizedPredefinedAnimation(string ID, PredefinedAnimation animation);

		Task<Result> SetBootupAnimation(string ID, int animationId);

		Task<Result> SetColorsForMacroModes(string ID, uint[] newColors);

		Task<Result> SetGlobalBrightnessLevel(string ID, int brightness, bool includePowerStatus = false);

		Task<Result> RequestLightingModeSwitch(string deviceId, byte desiredMode);

		Task<Result> RequestLightingModeSwitchAll(byte desiredMode);

		Task<DeviceLightingModeStatus> GetLightingModeStatus(string deviceId);

		Task<OrchestratorState> GetOrchestratorState(string deviceId);
	}
	public interface IMacroFacade : IFrameworkPlugin
	{
		Task<MacroCapabilities> GetMacroCapabilities(string ID);

		Task<IList<Key>> GetKeys(string ID);

		Task<Result> SetKeyActions(string ID, IList<ActionPerKey> actionsPerKey, bool isTemporal);

		Task<List<CustomAction>> GetCustomActions(string ID);

		Task<Result> SetKeyActions(string ID, IList<ActionPerKey> actionsPerKey, bool isTemporal, bool isSwitch);

		Task<IList<ActionPerKey>> GetLastActionsPerKey(string ID);
	}
	public interface IMacroModeFacade : IFrameworkPlugin
	{
		event EventHandler<OnModeChangedEvent> ModeChanged;

		Task<int> GetMacroModesCount(string ID);

		Task<int> GetCurrentMode(string ID);

		Task<uint[]> GetDefaultColors(string ID);

		Task<Result> SetMode(string ID, int modeID);
	}
	public interface IMessageDispatcher : IFrameworkPlugin
	{
		event EventHandler<FXDeviceMessage> DeviceMessageReceived;
	}
	public interface IProfileFacade : IFrameworkPlugin
	{
		Task<int> GetMaxNumberOfProfiles(string ID);

		Task<IList<AWCC.FX.Core.Profile.Profile>> GetProfiles(string ID);

		Task<Result> SaveProfile(string ID, AWCC.FX.Core.Profile.Profile profile);

		Task<bool> GetDeleteProfileCapability(string ID);

		Task<StatusOnboardMemorySupport> GetStatusOnboardMemorySupport(string ID);

		Task<PreconditionRequirements> GetPreConditionRequirementsForOnboardMemoryStorage(string ID);

		Task<Result> DeletePreset(string ID, int profileID);
	}
	public interface ISettingFacade : IFrameworkPlugin
	{
		Task ApplySettings(string ID, IDictionary<string, string> settings);

		Task RestoreDefaults(string ID);

		Task SendMessageToDevice(string ID, string message);
	}
}
namespace AWCC.FX.Core.DevicePlugin
{
	public interface ICommunicationPlugin
	{
		IDeviceRepository CreateDeviceRepository(DeviceMetadata deviceMetada = null);
	}
}
namespace AWCC.FX.Core.Constant
{
	public enum Result
	{
		Success,
		Failure,
		ErrorNoInit
	}
	public enum DeviceType
	{
		Chassis = 1,
		Keyboard = 2,
		Mouse = 3,
		Monitor = 4,
		Headset = 5,
		InternalKeyboard = 6,
		GraphicAmplifier = 7,
		ChassisTower = 8,
		Ram = 9,
		Custom = 99
	}
	[Flags]
	public enum SupportedInterfaces
	{
		Lighting = 1,
		Macro = 2,
		Settings = 4,
		FWUpgrade = 8,
		OnKeyPressLighting = 0x10,
		LampArray = 0x20
	}
	[Flags]
	public enum Effect
	{
		Morph = 1,
		Pulse = 2,
		Color = 4,
		Aurora = 0x18,
		Gradient = 0x20
	}
	[Flags]
	public enum BrightnessControlLevel
	{
		LED = 1,
		Global = 2
	}
	public enum PlayOnEvent
	{
		Static,
		OnKeyPress,
		OnKeyRelease
	}
	[Flags]
	public enum WorkingMode
	{
		None = 0,
		Static = 1,
		Dynamic = 2
	}
	public enum ConfigElement
	{
		GroupingMode,
		UIAssets,
		WorkingMode
	}
	[Flags]
	public enum SupportLevel
	{
		LED = 1,
		Device = 2,
		Power = 4,
		Default = 8
	}
	[Flags]
	public enum Direction
	{
		None = 0,
		LeftToRight = 1,
		RightToLeft = 2,
		DownToUp = 4,
		UpToDown = 8,
		Clockwise = 0x10,
		CounterClockwise = 0x20,
		LeftToRightThenRightToLeft = 0x40,
		RightToLeftThenLeftToRight = 0x80
	}
	public enum MacroEventType
	{
		TimeSpan,
		Keyboard
	}
	public enum ReportActionType
	{
		SystemThemeSaved = 1,
		SystemThemeLoaded
	}
	[Flags]
	public enum ActionType
	{
		Keystroke = 1,
		Macro = 2,
		Shorcut = 4,
		TextBlock = 8,
		Custom = 0x10,
		Remap = 0x20
	}
	[Flags]
	public enum KeyConfigurationType
	{
		Macro = 1,
		KeyReplacement = 2,
		MacroModeController = 4,
		MacroRestrictedInSystemTheme = 8,
		OnlyInTargetKeyList = 0x10,
		UserDefinedKeybindRestricted = 0x20
	}
	public enum RepeatOption
	{
		None,
		Toggle,
		WhilePressed,
		RepeatXNumberOfTimes
	}
	[Flags]
	public enum KeyModifiers
	{
		None = 0,
		Shift = 1,
		Ctrl = 2,
		Alt = 4,
		Win = 8
	}
	[Flags]
	public enum KeyboardLayout
	{
		None = 0,
		EnglishUK = 1,
		EnglishUS = 2,
		EnglishInternational = 4,
		Japanese = 8,
		CanadianBilingual = 0x10,
		FrenchEuropean = 0x20,
		German = 0x40,
		Nordic = 0x80,
		SpanishLatinAmerican = 0x100,
		Korean = 0x200,
		Russian = 0x400,
		Arabic = 0x800,
		BrazilianPortuguese = 0x1000,
		Brazalian = 0x2000
	}
	[Flags]
	public enum CustomAnimationSupportLevel
	{
		None = 0,
		Save = 1,
		Play = 2
	}
	[Flags]
	public enum DevicesLayoutType
	{
		Unknown = 0,
		Chassis = 1,
		Laptop = 2,
		Keyboard = 4,
		Mouse = 8,
		Monitor = 0x10,
		Headset = 0x20,
		DualMonitor = 0x40,
		InternalKeyboard = 0x80,
		GraphicAmplifier = 0x100,
		Ram = 0x200
	}
	[Flags]
	public enum DeviceConnectionMode
	{
		None = 0,
		Usb = 1,
		Bluetooth = 2,
		BootloaderWired = Usb | Bluetooth,
		BootloaderWireless = 4,
		DonglePairing = Usb | BootloaderWireless,
		USBRestricted = Bluetooth | BootloaderWireless,
		NoUpstreamCableConnected = BootloaderWired | BootloaderWireless
	}
	[Flags]
	public enum AudioDevCapability
	{
		None = 0,
		Dolby = 1,
		Nahimic = 2
	}
	public enum DialRockerAction
	{
		Pressed = 1,
		RightRotated = 2,
		LeftRotated = 4,
		Default = 0
	}
	public enum PreConditionType
	{
		Keybind,
		Lighting,
		Setting
	}
	public enum FXMessageType
	{
		DeviceDiscoveryCompleted,
		GlobalBrightnessUpdated,
		PresetUpdated,
		DeviceAddedOrRemoved,
		DeviceDisconnected,
		DeviceConnected,
		DeviceConfigUpdated,
		MessagePublished,
		LightingModeStateChanged
	}
	public enum FXNotificationMessage
	{
		Started,
		StatusUpdated,
		Completed
	}
	public static class PowerStatesFlags
	{
		public enum PowerStates
		{
			ResetFlag,
			ResumedFromSleep
		}

		public static PowerStates isResumedFromSleep;
	}
	public class ViewNavigatorConstants
	{
		public const string ADDITIONAL_PARAMS = "ADDITIONAL_PARAMS";

		public const string VID = "VID";

		public const string PID = "PID";

		public const string DEVICE_NAME = "DEVICE_NAME";

		public const string DEVICE_TYPE = "DEVICE_TYPE";

		public const string DEVICE_MODEL = "DEVICE_MODEL";

		public const string CONTENT = "CONTENT";

		public const string DEVICE_ACTION_ID = "DEVICE_ACTION_ID";

		public const string STARTUPVIEWID = "STARTUPVIEWID";

		public const string FX_MAIN_VIEW_ID = "2CEFF7BF-BE08-4726-9C7F-EF47DB56260F";
	}
}
namespace AWCC.FX.Core.Common
{
	public sealed class AuthorizedDevice
	{
		public string VID { get; set; }

		public string PID { get; set; }

		public string Model { get; set; }

		public string OPStoreID { get; set; }

		public bool MetadataRequired { get; set; } = true;

		public string Version { get; set; }
	}
	public sealed class AuthorizedDeviceInfo
	{
		public IList<AuthorizedDevice> AuthorizedDevices { get; set; }
	}
	public class CanvasDeviceDataModel : DeviceDataModel
	{
		public int ZIndex { get; set; }

		public int CanvasTop { get; set; }

		public int CanvasLeft { get; set; }

		public int Height { get; set; }

		public int Width { get; set; }

		public Point PosXY
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}
	}
	public delegate void OnConfigurationChangedEvent(object sender, ConfigElement arg);
	public delegate void OnModeChangedEvent(object sender, int arg);
	public delegate void OnShortcutNotFoundEvent(object sender);
	public delegate void OnNotificationEvent(object sender);
	public delegate void OnProgressChangedEvent(object sender, int percent);
	public delegate void OnSendMessageEvent(object sender, string message);
	public class DeviceDataModel : INotifyPropertyChanged
	{
		private UserControl device;

		public IDeviceManager DeviceInfo { get; set; }

		public UserControl Device
		{
			get
			{
				return device;
			}
			set
			{
				if (value != device)
				{
					device = value;
					PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Device"));
				}
			}
		}

		public bool NewFirmwareAvailable { get; set; }

		public object BatteryState { get; set; }

		public bool SupportsLampArray
		{
			get
			{
				if (DeviceInfo != null)
				{
					return (DeviceInfo.SupportedInterfaces & SupportedInterfaces.LampArray) == SupportedInterfaces.LampArray;
				}
				return false;
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;
	}
	public class DeviceDetails
	{
		private string _model;

		private string _vid;

		private string _pid;

		private string _name;

		private string _frontEndDll;

		private DeviceType _deviceType;

		private KeyboardLayout _keyboardLayout;

		private int _instance;

		private bool _isConnected;

		private SupportedInterfaces _supportedInterfaces;

		private bool _convertPredefinedAnimation;

		private DeviceConnectionMode _connectionMode;

		private AudioDevCapability _audioDeviceCapability;

		public string Model
		{
			get
			{
				return _model;
			}
			set
			{
				_model = value;
			}
		}

		public string Vid
		{
			get
			{
				return _vid;
			}
			set
			{
				_vid = value;
			}
		}

		public string Pid
		{
			get
			{
				return _pid;
			}
			set
			{
				_pid = value;
			}
		}

		public string Name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
			}
		}

		public string FrontEndDll
		{
			get
			{
				return _frontEndDll;
			}
			set
			{
				_frontEndDll = value;
			}
		}

		public DeviceType DeviceType
		{
			get
			{
				return _deviceType;
			}
			set
			{
				_deviceType = value;
			}
		}

		public KeyboardLayout KeyboardLayout
		{
			get
			{
				return _keyboardLayout;
			}
			set
			{
				_keyboardLayout = value;
			}
		}

		public int Instance
		{
			get
			{
				return _instance;
			}
			set
			{
				_instance = value;
			}
		}

		public bool IsConnected
		{
			get
			{
				return _isConnected;
			}
			set
			{
				_isConnected = value;
			}
		}

		public SupportedInterfaces SupportedInterfaces
		{
			get
			{
				return _supportedInterfaces;
			}
			set
			{
				_supportedInterfaces = value;
			}
		}

		public bool ConvertPredefinedAnimation
		{
			get
			{
				return _convertPredefinedAnimation;
			}
			set
			{
				_convertPredefinedAnimation = value;
			}
		}

		public DeviceConnectionMode ConnectionMode
		{
			get
			{
				return _connectionMode;
			}
			set
			{
				_connectionMode = value;
			}
		}

		public AudioDevCapability AudioDeviceCapability
		{
			get
			{
				return _audioDeviceCapability;
			}
			set
			{
				_audioDeviceCapability = value;
			}
		}
	}
	public static class DeviceIdHelper
	{
		public static string CreateId(string vid, string pid, string model, int instance, DeviceType deviceType)
		{
			string value = NormalizeVidPid(vid);
			string value2 = NormalizeVidPid(pid);
			string text = $"{value}:{value2}:{instance}";
			if (deviceType == DeviceType.Chassis || deviceType == DeviceType.ChassisTower || deviceType == DeviceType.InternalKeyboard)
			{
				text = text + ":" + (model ?? string.Empty).ToUpperInvariant();
			}
			return text;
		}

		public static string CreateId(IDeviceManager device)
		{
			if (device == null)
			{
				return string.Empty;
			}
			return CreateId(device.VID, device.PID, device.Model, device.Instance, device.DeviceType);
		}

		public static string CreateId(DeviceDetails device)
		{
			if (device == null)
			{
				return string.Empty;
			}
			return CreateId(device.Vid, device.Pid, device.Model, device.Instance, device.DeviceType);
		}

		private static string NormalizeVidPid(string value)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return "0000";
			}
			string text = value.Trim();
			if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(2);
			}
			else if (text.StartsWith("0X", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(2);
			}
			if (ushort.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
			{
				return result.ToString("X4", CultureInfo.InvariantCulture);
			}
			return text.ToUpperInvariant();
		}
	}
	public class FXMessage : IFXMessage
	{
		public FXMessageType MessageType { get; set; }

		public string Message { get; set; }
	}
	public class FXDeviceMessage : IFXMessage
	{
		public string DeviceId { get; set; }

		public FXMessageType MessageType { get; set; }

		public string Message { get; set; }
	}
	public class FXPluginResolver
	{
		private static readonly object _lock = new object();

		private PluginFactory _pluginFactory;

		public static FXPluginResolver Instance { get; private set; }

		public static FXPluginResolver Create(IAgent agent)
		{
			if (Instance == null)
			{
				lock (_lock)
				{
					if (Instance == null)
					{
						Instance = new FXPluginResolver(agent);
					}
				}
			}
			return Instance;
		}

		private FXPluginResolver(IAgent agent)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected Obj, but got Unknown
			_pluginFactory = new PluginFactory((IAgentManager)new AgentManager
			{
				Agent = (Agent)(object)((agent is Agent) ? agent : null)
			});
		}

		public async Task<TPluginType> GetAsync<TPluginType>(PluginResolution pluginResolution) where TPluginType : IFrameworkPlugin
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			return await _pluginFactory.GetAsync<TPluginType>(pluginResolution);
		}
	}
	public interface IAvailableDevices
	{
		List<IDeviceManager> GetAvailableDevices();
	}
	public interface IConnectionStateRefresh
	{
		bool TryRefreshConnectionState(out bool isConnected);
	}
	public interface IDeviceManager
	{
		string Model { get; }

		string VID { get; }

		string PID { get; }

		string Name { get; }

		string FrontEndComponentDLL { get; set; }

		DeviceType DeviceType { get; }

		KeyboardLayout SupportedKeyboardLayout { get; }

		int Instance { get; }

		bool IsConnected { get; }

		IMacroModeProvider MacroModeProvider { get; }

		ILightingManager LightingManager { get; }

		IMacroManager MacroManager { get; }

		ISettingsManager SettingsManager { get; }

		SupportedInterfaces SupportedInterfaces { get; }

		bool ConvertPredefinedAnimation { get; }

		event OnNotificationEvent Connected;

		event OnNotificationEvent Disconnected;

		event OnConfigurationChangedEvent ConfigurationChanged;

		event OnSendMessageEvent SendMessage;

		Result Initialize();

		Result Release();

		Result GetPredefinedAnimations(out IList<PredefinedAnimation> animations);

		void MessageRecived(string message);
	}
	public interface IDeviceManager2 : IDeviceManager
	{
		IProfileManager ProfileManager { get; }
	}
	public interface IDeviceManager3 : IDeviceManager2, IDeviceManager
	{
		DeviceConnectionMode ConnectionMode { get; }
	}
	public interface IDeviceManager4 : IDeviceManager3, IDeviceManager2, IDeviceManager
	{
		AudioDevCapability AudioDeviceCapability { get; }
	}
	public interface IDeviceRepository
	{
		IList<IDeviceManager> Devices { get; }

		event OnNotificationEvent DeviceConnected;

		event OnNotificationEvent DeviceDisconnected;
	}
	public interface IFWUpgradeManager
	{
		event OnProgressChangedEvent OnProgressChanged;

		Result GetFWVersion(out string version);

		Result IsFWUpgradeRequired(string filename, out bool isUpgradeRequired);

		Result FlashFW(string filename, out bool rebootRequired);
	}
	public interface IFXMessage
	{
		FXMessageType MessageType { get; set; }

		string Message { get; set; }
	}
	public interface IFXNotifier : IFrameworkPlugin
	{
		event EventHandler<FXMessage> OnNotify;

		Task<FXMessage> GetStatus(FXMessageType type);

		Task<bool> UpdateStatus(IFXMessage message);

		Task<bool> IsAWCCRunning();

		Task<Guid> GetUIContext();

		Task<bool> SetUIContext(Guid uiContext);
	}
	public interface IMacroModeProvider
	{
		int MacroModesCount { get; }

		int CurrentMode { get; }

		uint[] Colors { get; }

		event OnModeChangedEvent ModeChanged;

		Result SetMode(int modeID);
	}
	public interface IViewNavigation
	{
		event EventHandler<NavigationArgs> Navigation;
	}
	public class KeyboardFlags
	{
		[Flags]
		public enum RawKeyboardFlags : ushort
		{
			KeyMake = 0,
			KeyBreak = 1,
			KeyE0 = 2,
			KeyE1 = 4,
			TerminalServerSetLED = 8,
			TerminalServerShadow = 0x10
		}

		public enum UnavailableKeysForRemap : ushort
		{
			Mute = 173,
			VolumeDown = 174,
			VolumeUp = 175,
			Next = 176,
			Previous = 177,
			Stop = 178,
			Pause = 179,
			Shift = 16,
			Ctrl = 17,
			Alt = 18,
			M1 = 255
		}

		public enum SpecialVirtualKeys : ushort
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
	}
	public sealed class MinMaxValues
	{
		public int Min { get; }

		public int Max { get; }

		public int Step { get; }

		public MinMaxValues(int min, int max, int steps)
		{
			Min = min;
			Max = max;
			Step = steps;
		}
	}
	public class NavigationArgs : EventArgs
	{
		public Guid ViewId { get; set; }

		public object ViewParam { get; set; }
	}
	public sealed class TextValueList
	{
		public IList<KeyValuePair<string, int>> Values { get; }

		public TextValueList(IList<KeyValuePair<string, int>> values)
		{
			Values = values;
		}
	}
}
