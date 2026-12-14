using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;
using System.Windows.Input;
using ABI.Microsoft.UI.Composition;
using ABI.Microsoft.UI.Xaml;
using ABI.Microsoft.UI.Xaml.Controls;
using ABI.Microsoft.UI.Xaml.Data;
using ABI.Microsoft.UI.Xaml.Markup;
using ABI.System.Collections;
using ABI.System.ComponentModel;
using ABI.System.Windows.Input;
using Common.Helpers;
using FX.DCF.Plugin.Base;
using FX.DCF.Plugin.Base.FX_DCF_Plugin_Base_XamlTypeInfo;
using FX.FEDevice.Common.Converters;
using FX.FEDevice.Common.Delegates;
using FX.FEDevice.Common.Enums;
using FX.FEDevice.Common.FX_FEDevice_Common_XamlTypeInfo;
using FX.FEDevice.Common.Helper;
using FX.FEDevice.Common.Interfaces;
using FX.FEDevice.Common.Model;
using FX.FEDevice.Common.PopupDialogs;
using FX.FEDevice.Resources.Localization;
using FX.Mouse.AW320M_0x302A;
using FX.Mouse.AW320M_0x302A.Classes;
using FX.Mouse.AW620M_0x302D;
using FX.Mouse.AW620M_0x302D.Classes;
using FX.Mouse.AW720M_0x3029;
using FX.Mouse.AW720M_0x3029.Classes;
using FX.Mouse.Common;
using FX.Mouse.GregorDongle_0x4ec0;
using FX.Mouse.GregorDongle_0x4ec0.Classes;
using FX.Mouse.MouseCommon.Enums;
using FX.Mouse.ProMouseDongle_0x2120;
using FX.Mouse.ProMouseDongle_0x2120.Classes;
using FX.Mouse.Snow_0x4E9E;
using FX.Mouse.Snow_0x4E9E.Classes;
using FX.Mouse.Tyrion_0x4E9F;
using FX.Mouse.Tyrion_0x4E9F.Classes;
using LoggerUtility;
using LoggerUtility.Factories;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Microsoft.UI.Xaml.XamlTypeInfo;
using WinRT;
using WinRT.FX_MouseGenericHelpers;
using WinRT.FX_MouseVtableClasses;
using Windows.Foundation.Metadata;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: TargetFramework(".NETCoreApp,Version=v10.0", FrameworkDisplayName = ".NET 10.0")]
[assembly: AssemblyCompany("FX.Mouse")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyCopyright("Copyright 2026 Dell Inc. or its subsidiaries. All Rights Reserved.")]
[assembly: AssemblyFileVersion("6.14.104.0")]
[assembly: AssemblyInformationalVersion("6.14.104.0+3c4174dd0ba2ca638f6b039d4344e8de8e9eafc5")]
[assembly: AssemblyProduct("Alienware Command Center")]
[assembly: AssemblyTitle("FX.Mouse")]
[assembly: TargetPlatform("Windows10.0.19041.0")]
[assembly: SupportedOSPlatform("Windows10.0.17763.0")]
[assembly: AssemblyVersion("6.14.104.0")]
[module: RefSafetyRules(11)]
internal class <Module>
{
	static <Module>()
	{
		GlobalVtableLookup.InitializeGlobalVtableLookup();
	}
}
namespace WinRT.FX_MouseGenericHelpers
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
			case "FX.FEDevice.Resources.Localization.LocaleMarkupExtension":
				return new ComWrappers.ComInterfaceEntry[1]
				{
					new ComWrappers.ComInterfaceEntry
					{
						IID = IMarkupExtensionOverridesMethods.IID,
						Vtable = IMarkupExtensionOverridesMethods.AbiToProjectionVftablePtr
					}
				};
			case "FX.FEDevice.Common.Converters.RelativePathToAbsolutePathConverter":
			case "FX.FEDevice.Common.Converters.SizeConverter":
			case "FX.FEDevice.Common.Converters.BooleanToVisibilityConverter":
				return new ComWrappers.ComInterfaceEntry[1]
				{
					new ComWrappers.ComInterfaceEntry
					{
						IID = IValueConverterMethods.IID,
						Vtable = IValueConverterMethods.AbiToProjectionVftablePtr
					}
				};
			case "FX.FEDevice.Common.Helper.FWUpdateHelper":
			case "FX.FEDevice.Common.Helper.CombinedFWUpdatePreConditionHelper":
			case "FX.FEDevice.Common.Helper.BatteryBluetoothHelper":
				return new ComWrappers.ComInterfaceEntry[1]
				{
					new ComWrappers.ComInterfaceEntry
					{
						IID = INotifyPropertyChangedMethods.IID,
						Vtable = INotifyPropertyChangedMethods.AbiToProjectionVftablePtr
					}
				};
			case "FX.FEDevice.Common.Helper.RelayCommand":
				return new ComWrappers.ComInterfaceEntry[1]
				{
					new ComWrappers.ComInterfaceEntry
					{
						IID = ICommandMethods.IID,
						Vtable = ICommandMethods.AbiToProjectionVftablePtr
					}
				};
			case "System.Collections.Specialized.SingleItemReadOnlyList":
			case "System.Collections.Specialized.ReadOnlyList":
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
			default:
				return null;
			}
		}

		private static string LookupRuntimeClassName(Type type)
		{
			switch (type.ToString())
			{
			case "FX.FEDevice.Resources.Localization.LocaleMarkupExtension":
				return "Microsoft.UI.Xaml.Markup.IMarkupExtensionOverrides";
			case "FX.FEDevice.Common.Converters.RelativePathToAbsolutePathConverter":
			case "FX.FEDevice.Common.Converters.SizeConverter":
			case "FX.FEDevice.Common.Converters.BooleanToVisibilityConverter":
				return "Microsoft.UI.Xaml.Data.IValueConverter";
			case "FX.FEDevice.Common.Helper.FWUpdateHelper":
			case "FX.FEDevice.Common.Helper.CombinedFWUpdatePreConditionHelper":
			case "FX.FEDevice.Common.Helper.BatteryBluetoothHelper":
				return "Microsoft.UI.Xaml.Data.INotifyPropertyChanged";
			case "FX.FEDevice.Common.Helper.RelayCommand":
				return "Microsoft.UI.Xaml.Input.ICommand";
			case "System.Collections.Specialized.SingleItemReadOnlyList":
			case "System.Collections.Specialized.ReadOnlyList":
				return "Microsoft.UI.Xaml.Interop.IBindableVector";
			default:
				return null;
			}
		}
	}
}
namespace WinRT.FX_MouseVtableClasses
{
	internal sealed class FX_Mouse_AW620M_0x302D_AW620M_0x302D_ModelUserControlWinRTTypeDetails : IWinRTExposedTypeDetails
	{
		public ComWrappers.ComInterfaceEntry[] GetExposedInterfaces()
		{
			return new ComWrappers.ComInterfaceEntry[8]
			{
				new ComWrappers.ComInterfaceEntry
				{
					IID = IUIElementOverridesMethods.IID,
					Vtable = IUIElementOverridesMethods.AbiToProjectionVftablePtr
				},
				new ComWrappers.ComInterfaceEntry
				{
					IID = IAnimationObjectMethods.IID,
					Vtable = IAnimationObjectMethods.AbiToProjectionVftablePtr
				},
				new ComWrappers.ComInterfaceEntry
				{
					IID = IVisualElementMethods.IID,
					Vtable = IVisualElementMethods.AbiToProjectionVftablePtr
				},
				new ComWrappers.ComInterfaceEntry
				{
					IID = IVisualElement2Methods.IID,
					Vtable = IVisualElement2Methods.AbiToProjectionVftablePtr
				},
				new ComWrappers.ComInterfaceEntry
				{
					IID = IFrameworkElementOverridesMethods.IID,
					Vtable = IFrameworkElementOverridesMethods.AbiToProjectionVftablePtr
				},
				new ComWrappers.ComInterfaceEntry
				{
					IID = IControlOverridesMethods.IID,
					Vtable = IControlOverridesMethods.AbiToProjectionVftablePtr
				},
				new ComWrappers.ComInterfaceEntry
				{
					IID = INotifyPropertyChangedMethods.IID,
					Vtable = INotifyPropertyChangedMethods.AbiToProjectionVftablePtr
				},
				new ComWrappers.ComInterfaceEntry
				{
					IID = IComponentConnectorMethods.IID,
					Vtable = IComponentConnectorMethods.AbiToProjectionVftablePtr
				}
			};
		}
	}
	internal sealed class FX_Mouse_FX_Mouse_XamlTypeInfo_XamlMetaDataProviderWinRTTypeDetails : IWinRTExposedTypeDetails
	{
		public ComWrappers.ComInterfaceEntry[] GetExposedInterfaces()
		{
			return new ComWrappers.ComInterfaceEntry[1]
			{
				new ComWrappers.ComInterfaceEntry
				{
					IID = IXamlMetadataProviderMethods.IID,
					Vtable = IXamlMetadataProviderMethods.AbiToProjectionVftablePtr
				}
			};
		}
	}
	internal sealed class FX_Mouse_FX_Mouse_XamlTypeInfo_XamlUserTypeWinRTTypeDetails : IWinRTExposedTypeDetails
	{
		public ComWrappers.ComInterfaceEntry[] GetExposedInterfaces()
		{
			return new ComWrappers.ComInterfaceEntry[1]
			{
				new ComWrappers.ComInterfaceEntry
				{
					IID = IXamlTypeMethods.IID,
					Vtable = IXamlTypeMethods.AbiToProjectionVftablePtr
				}
			};
		}
	}
	internal sealed class FX_Mouse_Common_MouseSettingsUserControl_MouseSettingsUserControl_obj1_BindingsWinRTTypeDetails : IWinRTExposedTypeDetails
	{
		public ComWrappers.ComInterfaceEntry[] GetExposedInterfaces()
		{
			return new ComWrappers.ComInterfaceEntry[1]
			{
				new ComWrappers.ComInterfaceEntry
				{
					IID = IComponentConnectorMethods.IID,
					Vtable = IComponentConnectorMethods.AbiToProjectionVftablePtr
				}
			};
		}
	}
	internal sealed class FX_Mouse_FX_Mouse_XamlTypeInfo_XamlMemberWinRTTypeDetails : IWinRTExposedTypeDetails
	{
		public ComWrappers.ComInterfaceEntry[] GetExposedInterfaces()
		{
			return new ComWrappers.ComInterfaceEntry[1]
			{
				new ComWrappers.ComInterfaceEntry
				{
					IID = IXamlMemberMethods.IID,
					Vtable = IXamlMemberMethods.AbiToProjectionVftablePtr
				}
			};
		}
	}
}
namespace Common.Helpers
{
	public class CanvasTools
	{
		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public void ShowElementsInView(UIElementCollection elements, ViewType viewType)
		{
			foreach (UIElement element in elements)
			{
				FrameworkElement val = (FrameworkElement)(object)((element is FrameworkElement) ? element : null);
				if (!(val == (FrameworkElement)null))
				{
					((UIElement)val).Visibility = (Visibility)(!val.Name.EndsWith("_" + ((object)viewType/*cast due to constrained. prefix*/).ToString(), StringComparison.CurrentCultureIgnoreCase));
				}
			}
		}

		public void ShowBackgroundImageWithColor(UIElementCollection elements, ViewType viewType, string color)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ShowBackgroundImageWithColor Entered", "ShowBackgroundImageWithColor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Common\\Helpers\\CanvasTools.cs", 36);
			}
			foreach (UIElement element in elements)
			{
				Image val2 = (Image)(object)((element is Image) ? element : null);
				if (!(val2 == (Image)null))
				{
					((UIElement)val2).Visibility = (Visibility)((!((FrameworkElement)val2).Name.StartsWith("background_" + color) || !((FrameworkElement)val2).Name.EndsWith("_" + ((object)viewType/*cast due to constrained. prefix*/).ToString())) ? 1 : 0);
				}
			}
		}

		public ViewType ShowViewFor(UIElementCollection elements, int ledID)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ShowViewFor Entered", "ShowViewFor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Common\\Helpers\\CanvasTools.cs", 49);
			}
			ViewType result = (ViewType)1;
			foreach (UIElement element in elements)
			{
				FrameworkElement val2 = (FrameworkElement)(object)((element is FrameworkElement) ? element : null);
				if (!(val2 == (FrameworkElement)null))
				{
					string name = val2.Name;
					string text = ledID.ToString().PadLeft(3, '0');
					string text2 = "maskLed" + text + "_";
					if (name.Contains(text2) && text2.Length <= name.Length)
					{
						return convertToViewType(name.Remove(0, text2.Length));
					}
				}
			}
			return result;
		}

		public ViewType convertToViewType(string value)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("convertToViewType Entered", "convertToViewType", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Common\\Helpers\\CanvasTools.cs", 69);
			}
			return value switch
			{
				"Top" => (ViewType)1, 
				"Bottom" => (ViewType)2, 
				"LeftSide" => (ViewType)4, 
				"RightSide" => (ViewType)8, 
				"Front" => (ViewType)16, 
				"Back" => (ViewType)32, 
				_ => (ViewType)64, 
			};
		}

		public void UpdateLeftRightCalloutZonesVisibility(UIElementCollection elements, bool isSystemPreset)
		{
			if (elements == null)
			{
				return;
			}
			foreach (UIElement element in elements)
			{
				Path val = (Path)(object)((element is Path) ? element : null);
				if (val != null)
				{
					switch (((FrameworkElement)val).Name)
					{
					case "key001":
					case "key002":
					case "maskKey001":
					case "maskKey002":
						((UIElement)val).Visibility = (Visibility)(isSystemPreset ? 1 : 0);
						break;
					}
				}
			}
		}
	}
	public class DoubleClickPreventer : IDisposable
	{
		private readonly Button _button;

		public DoubleClickPreventer(object sender)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			_button = (Button)sender;
			((Control)_button).IsEnabled = false;
		}

		public void Dispose()
		{
			((Control)_button).IsEnabled = true;
		}
	}
}
namespace FX.Mouse.FX_Mouse_XamlTypeInfo
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IXamlMetadataProvider")]
	[WinRTExposedType(typeof(FX_Mouse_FX_Mouse_XamlTypeInfo_XamlMetaDataProviderWinRTTypeDetails))]
	public sealed class XamlMetaDataProvider : IXamlMetadataProvider
	{
		private XamlTypeInfoProvider _provider;

		private XamlTypeInfoProvider Provider
		{
			get
			{
				if (_provider == null)
				{
					_provider = new XamlTypeInfoProvider();
				}
				return _provider;
			}
		}

		[DefaultOverload]
		public IXamlType GetXamlType(Type type)
		{
			return Provider.GetXamlTypeByType(type);
		}

		public IXamlType GetXamlType(string fullName)
		{
			return Provider.GetXamlTypeByName(fullName);
		}

		public XmlnsDefinition[] GetXmlnsDefinitions()
		{
			return new XmlnsDefinition[0];
		}
	}
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	internal class XamlTypeInfoProvider
	{
		private Dictionary<string, IXamlType> _xamlTypeCacheByName = new Dictionary<string, IXamlType>();

		private Dictionary<Type, IXamlType> _xamlTypeCacheByType = new Dictionary<Type, IXamlType>();

		private Dictionary<string, IXamlMember> _xamlMembers = new Dictionary<string, IXamlMember>();

		private string[] _typeNameTable;

		private Type[] _typeTable;

		private List<IXamlMetadataProvider> _otherProviders;

		private List<IXamlMetadataProvider> OtherProviders
		{
			get
			{
				//IL_000e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0014: Expected Obj, but got Unknown
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0021: Expected Obj, but got Unknown
				if (_otherProviders == null)
				{
					List<IXamlMetadataProvider> list = new List<IXamlMetadataProvider>();
					IXamlMetadataProvider item = (IXamlMetadataProvider)new XamlControlsXamlMetaDataProvider();
					list.Add(item);
					item = (IXamlMetadataProvider)new XamlMetaDataProvider();
					list.Add(item);
					item = (IXamlMetadataProvider)(object)new FX.FEDevice.Common.FX_FEDevice_Common_XamlTypeInfo.XamlMetaDataProvider();
					list.Add(item);
					_otherProviders = list;
				}
				return _otherProviders;
			}
		}

		public IXamlType GetXamlTypeByType(Type type)
		{
			IXamlType value;
			lock (_xamlTypeCacheByType)
			{
				if (_xamlTypeCacheByType.TryGetValue(type, out value))
				{
					return value;
				}
				int num = LookupTypeIndexByType(type);
				if (num != -1)
				{
					value = CreateXamlType(num);
				}
				XamlUserType xamlUserType = value as XamlUserType;
				if (value == null || (xamlUserType != null && xamlUserType.IsReturnTypeStub && !xamlUserType.IsLocalType))
				{
					IXamlType val = CheckOtherMetadataProvidersForType(type);
					if (val != null && (val.IsConstructible || value == null))
					{
						value = val;
					}
				}
				if (value != null)
				{
					_xamlTypeCacheByName.Add(value.FullName, value);
					_xamlTypeCacheByType.Add(value.UnderlyingType, value);
				}
			}
			return value;
		}

		public IXamlType GetXamlTypeByName(string typeName)
		{
			if (string.IsNullOrEmpty(typeName))
			{
				return null;
			}
			IXamlType value;
			lock (_xamlTypeCacheByType)
			{
				if (_xamlTypeCacheByName.TryGetValue(typeName, out value))
				{
					return value;
				}
				int num = LookupTypeIndexByName(typeName);
				if (num != -1)
				{
					value = CreateXamlType(num);
				}
				XamlUserType xamlUserType = value as XamlUserType;
				if (value == null || (xamlUserType != null && xamlUserType.IsReturnTypeStub && !xamlUserType.IsLocalType))
				{
					IXamlType val = CheckOtherMetadataProvidersForName(typeName);
					if (val != null && (val.IsConstructible || value == null))
					{
						value = val;
					}
				}
				if (value != null)
				{
					_xamlTypeCacheByName.Add(value.FullName, value);
					_xamlTypeCacheByType.Add(value.UnderlyingType, value);
				}
			}
			return value;
		}

		public IXamlMember GetMemberByLongName(string longMemberName)
		{
			if (string.IsNullOrEmpty(longMemberName))
			{
				return null;
			}
			IXamlMember value;
			lock (_xamlMembers)
			{
				if (_xamlMembers.TryGetValue(longMemberName, out value))
				{
					return value;
				}
				value = CreateXamlMember(longMemberName);
				if (value != null)
				{
					_xamlMembers.Add(longMemberName, value);
				}
			}
			return value;
		}

		private void InitTypeTables()
		{
			_typeNameTable = new string[52];
			_typeNameTable[0] = "FX.FEDevice.Common.Converters.RelativePathToAbsolutePathConverter";
			_typeNameTable[1] = "Object";
			_typeNameTable[2] = "FX.FEDevice.Common.Converters.BooleanToVisibilityConverter";
			_typeNameTable[3] = "FX.FEDevice.Resources.Localization.LocaleMarkupExtension";
			_typeNameTable[4] = "Microsoft.UI.Xaml.Markup.MarkupExtension";
			_typeNameTable[5] = "String";
			_typeNameTable[6] = "FX.Mouse.AW320M_0x302A.AW320M_0x302A_ModelUserControl";
			_typeNameTable[7] = "Microsoft.UI.Xaml.Controls.UserControl";
			_typeNameTable[8] = "Boolean";
			_typeNameTable[9] = "FX.FEDevice.Common.Converters.SizeConverter";
			_typeNameTable[10] = "FX.Mouse.AW620M_0x302D.AW620M_0x302D_ModelUserControl";
			_typeNameTable[11] = "FX.FEDevice.Common.Interfaces.IBatteryBluetoothHelper";
			_typeNameTable[12] = "FX.Mouse.AW720M_0x3029.AW720M_0x3029_ModelUserControl";
			_typeNameTable[13] = "FX.Mouse.GregorDongle_0x4ec0.GregorDongle_0x4ec0_ModelUserControl";
			_typeNameTable[14] = "Microsoft.UI.Xaml.Controls.TabView";
			_typeNameTable[15] = "Microsoft.UI.Xaml.Controls.Control";
			_typeNameTable[16] = "System.Collections.Generic.IList`1<Object>";
			_typeNameTable[17] = "System.Windows.Input.ICommand";
			_typeNameTable[18] = "Microsoft.UI.Xaml.Controls.TabViewCloseButtonOverlayMode";
			_typeNameTable[19] = "System.Enum";
			_typeNameTable[20] = "System.ValueType";
			_typeNameTable[21] = "Int32";
			_typeNameTable[22] = "Microsoft.UI.Xaml.DataTemplate";
			_typeNameTable[23] = "Microsoft.UI.Xaml.Controls.DataTemplateSelector";
			_typeNameTable[24] = "Microsoft.UI.Xaml.Controls.TabViewWidthMode";
			_typeNameTable[25] = "Microsoft.UI.Xaml.Controls.TabViewItem";
			_typeNameTable[26] = "Microsoft.UI.Xaml.Controls.ListViewItem";
			_typeNameTable[27] = "Microsoft.UI.Xaml.Controls.ContentControl";
			_typeNameTable[28] = "Microsoft.UI.Xaml.Controls.IconSource";
			_typeNameTable[29] = "Microsoft.UI.Xaml.Controls.TabViewItemTemplateSettings";
			_typeNameTable[30] = "Microsoft.UI.Xaml.DependencyObject";
			_typeNameTable[31] = "Microsoft.UI.Xaml.Controls.ProgressBar";
			_typeNameTable[32] = "Microsoft.UI.Xaml.Controls.Primitives.RangeBase";
			_typeNameTable[33] = "Microsoft.UI.Xaml.Controls.ProgressBarTemplateSettings";
			_typeNameTable[34] = "Microsoft.UI.Xaml.Controls.Slider";
			_typeNameTable[35] = "Microsoft.UI.Xaml.Controls.Primitives.Thumb";
			_typeNameTable[36] = "FX.Mouse.Common.MouseSettingsUserControl";
			_typeNameTable[37] = "System.Collections.ObjectModel.ObservableCollection`1<Int32>";
			_typeNameTable[38] = "System.Collections.ObjectModel.Collection`1<Int32>";
			_typeNameTable[39] = "System.Collections.ObjectModel.ObservableCollection`1<String>";
			_typeNameTable[40] = "System.Collections.ObjectModel.Collection`1<String>";
			_typeNameTable[41] = "System.Collections.ObjectModel.ObservableCollection`1<FX.FEDevice.Common.Model.ReportRate>";
			_typeNameTable[42] = "System.Collections.ObjectModel.Collection`1<FX.FEDevice.Common.Model.ReportRate>";
			_typeNameTable[43] = "FX.FEDevice.Common.Model.ReportRate";
			_typeNameTable[44] = "FX.DCF.Plugin.Base.BatteryStates";
			_typeNameTable[45] = "FX.FEDevice.Common.Helper.CombinedFWUpdatePreConditionHelper";
			_typeNameTable[46] = "FX.FEDevice.Common.Helper.FWUpdateHelper";
			_typeNameTable[47] = "FX.Mouse.ProMouseDongle_0x2120.ProMouseDongle_0x2120_ModelUserControl";
			_typeNameTable[48] = "FX.Mouse.Snow_0x4E9E.Snow_0x4E9E_ModelUserControl";
			_typeNameTable[49] = "FX.Mouse.Tyrion_0x4E9F.Tyrion_0x4e9f_ModelUserControl";
			_typeNameTable[50] = "Microsoft.UI.Xaml.Controls.TreeViewNode";
			_typeNameTable[51] = "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.TreeViewNode>";
			_typeTable = new Type[52];
			_typeTable[0] = typeof(RelativePathToAbsolutePathConverter);
			_typeTable[1] = typeof(object);
			_typeTable[2] = typeof(BooleanToVisibilityConverter);
			_typeTable[3] = typeof(LocaleMarkupExtension);
			_typeTable[4] = typeof(MarkupExtension);
			_typeTable[5] = typeof(string);
			_typeTable[6] = typeof(AW320M_0x302A_ModelUserControl);
			_typeTable[7] = typeof(UserControl);
			_typeTable[8] = typeof(bool);
			_typeTable[9] = typeof(SizeConverter);
			_typeTable[10] = typeof(AW620M_0x302D_ModelUserControl);
			_typeTable[11] = typeof(IBatteryBluetoothHelper);
			_typeTable[12] = typeof(AW720M_0x3029_ModelUserControl);
			_typeTable[13] = typeof(GregorDongle_0x4ec0_ModelUserControl);
			_typeTable[14] = typeof(TabView);
			_typeTable[15] = typeof(Control);
			_typeTable[16] = typeof(IList<object>);
			_typeTable[17] = typeof(ICommand);
			_typeTable[18] = typeof(TabViewCloseButtonOverlayMode);
			_typeTable[19] = typeof(Enum);
			_typeTable[20] = typeof(ValueType);
			_typeTable[21] = typeof(int);
			_typeTable[22] = typeof(DataTemplate);
			_typeTable[23] = typeof(DataTemplateSelector);
			_typeTable[24] = typeof(TabViewWidthMode);
			_typeTable[25] = typeof(TabViewItem);
			_typeTable[26] = typeof(ListViewItem);
			_typeTable[27] = typeof(ContentControl);
			_typeTable[28] = typeof(IconSource);
			_typeTable[29] = typeof(TabViewItemTemplateSettings);
			_typeTable[30] = typeof(DependencyObject);
			_typeTable[31] = typeof(ProgressBar);
			_typeTable[32] = typeof(RangeBase);
			_typeTable[33] = typeof(ProgressBarTemplateSettings);
			_typeTable[34] = typeof(Slider);
			_typeTable[35] = typeof(Thumb);
			_typeTable[36] = typeof(MouseSettingsUserControl);
			_typeTable[37] = typeof(ObservableCollection<int>);
			_typeTable[38] = typeof(Collection<int>);
			_typeTable[39] = typeof(ObservableCollection<string>);
			_typeTable[40] = typeof(Collection<string>);
			_typeTable[41] = typeof(ObservableCollection<ReportRate>);
			_typeTable[42] = typeof(Collection<ReportRate>);
			_typeTable[43] = typeof(ReportRate);
			_typeTable[44] = typeof(BatteryStates);
			_typeTable[45] = typeof(CombinedFWUpdatePreConditionHelper);
			_typeTable[46] = typeof(FWUpdateHelper);
			_typeTable[47] = typeof(ProMouseDongle_0x2120_ModelUserControl);
			_typeTable[48] = typeof(Snow_0x4E9E_ModelUserControl);
			_typeTable[49] = typeof(Tyrion_0x4e9f_ModelUserControl);
			_typeTable[50] = typeof(TreeViewNode);
			_typeTable[51] = typeof(IList<TreeViewNode>);
		}

		private int LookupTypeIndexByName(string typeName)
		{
			if (_typeNameTable == null)
			{
				InitTypeTables();
			}
			for (int i = 0; i < _typeNameTable.Length; i++)
			{
				if (string.CompareOrdinal(_typeNameTable[i], typeName) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		private int LookupTypeIndexByType(Type type)
		{
			if (_typeTable == null)
			{
				InitTypeTables();
			}
			for (int i = 0; i < _typeTable.Length; i++)
			{
				if (type == _typeTable[i])
				{
					return i;
				}
			}
			return -1;
		}

		private object Activate_0_RelativePathToAbsolutePathConverter()
		{
			return new RelativePathToAbsolutePathConverter();
		}

		private object Activate_2_BooleanToVisibilityConverter()
		{
			return new BooleanToVisibilityConverter();
		}

		private object Activate_3_LocaleMarkupExtension()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			return (object)new LocaleMarkupExtension();
		}

		private object Activate_9_SizeConverter()
		{
			return new SizeConverter();
		}

		private object Activate_14_TabView()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			return (object)new TabView();
		}

		private object Activate_25_TabViewItem()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			return (object)new TabViewItem();
		}

		private object Activate_29_TabViewItemTemplateSettings()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			return (object)new TabViewItemTemplateSettings();
		}

		private object Activate_31_ProgressBar()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			return (object)new ProgressBar();
		}

		private object Activate_37_ObservableCollection()
		{
			return new ObservableCollection<int>();
		}

		private object Activate_38_Collection()
		{
			return new Collection<int>();
		}

		private object Activate_39_ObservableCollection()
		{
			return new ObservableCollection<string>();
		}

		private object Activate_40_Collection()
		{
			return new Collection<string>();
		}

		private object Activate_41_ObservableCollection()
		{
			return new ObservableCollection<ReportRate>();
		}

		private object Activate_42_Collection()
		{
			return new Collection<ReportRate>();
		}

		private object Activate_43_ReportRate()
		{
			return new ReportRate();
		}

		private object Activate_45_CombinedFWUpdatePreConditionHelper()
		{
			return new CombinedFWUpdatePreConditionHelper();
		}

		private object Activate_46_FWUpdateHelper()
		{
			return new FWUpdateHelper();
		}

		private object Activate_50_TreeViewNode()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			return (object)new TreeViewNode();
		}

		private void StaticInitializer_0_RelativePathToAbsolutePathConverter()
		{
			RuntimeHelpers.RunClassConstructor(typeof(RelativePathToAbsolutePathConverter).TypeHandle);
		}

		private void StaticInitializer_2_BooleanToVisibilityConverter()
		{
			RuntimeHelpers.RunClassConstructor(typeof(BooleanToVisibilityConverter).TypeHandle);
		}

		private void StaticInitializer_3_LocaleMarkupExtension()
		{
			RuntimeHelpers.RunClassConstructor(typeof(LocaleMarkupExtension).TypeHandle);
		}

		private void StaticInitializer_6_AW320M_0x302A_ModelUserControl()
		{
			RuntimeHelpers.RunClassConstructor(typeof(AW320M_0x302A_ModelUserControl).TypeHandle);
		}

		private void StaticInitializer_9_SizeConverter()
		{
			RuntimeHelpers.RunClassConstructor(typeof(SizeConverter).TypeHandle);
		}

		private void StaticInitializer_10_AW620M_0x302D_ModelUserControl()
		{
			RuntimeHelpers.RunClassConstructor(typeof(AW620M_0x302D_ModelUserControl).TypeHandle);
		}

		private void StaticInitializer_11_IBatteryBluetoothHelper()
		{
			RuntimeHelpers.RunClassConstructor(typeof(IBatteryBluetoothHelper).TypeHandle);
		}

		private void StaticInitializer_12_AW720M_0x3029_ModelUserControl()
		{
			RuntimeHelpers.RunClassConstructor(typeof(AW720M_0x3029_ModelUserControl).TypeHandle);
		}

		private void StaticInitializer_13_GregorDongle_0x4ec0_ModelUserControl()
		{
			RuntimeHelpers.RunClassConstructor(typeof(GregorDongle_0x4ec0_ModelUserControl).TypeHandle);
		}

		private void StaticInitializer_14_TabView()
		{
			RuntimeHelpers.RunClassConstructor(typeof(TabView).TypeHandle);
		}

		private void StaticInitializer_16_IList()
		{
			RuntimeHelpers.RunClassConstructor(typeof(IList<object>).TypeHandle);
		}

		private void StaticInitializer_17_ICommand()
		{
			RuntimeHelpers.RunClassConstructor(typeof(ICommand).TypeHandle);
		}

		private void StaticInitializer_18_TabViewCloseButtonOverlayMode()
		{
			RuntimeHelpers.RunClassConstructor(typeof(TabViewCloseButtonOverlayMode).TypeHandle);
		}

		private void StaticInitializer_19_Enum()
		{
			RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
		}

		private void StaticInitializer_20_ValueType()
		{
			RuntimeHelpers.RunClassConstructor(typeof(ValueType).TypeHandle);
		}

		private void StaticInitializer_24_TabViewWidthMode()
		{
			RuntimeHelpers.RunClassConstructor(typeof(TabViewWidthMode).TypeHandle);
		}

		private void StaticInitializer_25_TabViewItem()
		{
			RuntimeHelpers.RunClassConstructor(typeof(TabViewItem).TypeHandle);
		}

		private void StaticInitializer_29_TabViewItemTemplateSettings()
		{
			RuntimeHelpers.RunClassConstructor(typeof(TabViewItemTemplateSettings).TypeHandle);
		}

		private void StaticInitializer_31_ProgressBar()
		{
			RuntimeHelpers.RunClassConstructor(typeof(ProgressBar).TypeHandle);
		}

		private void StaticInitializer_33_ProgressBarTemplateSettings()
		{
			RuntimeHelpers.RunClassConstructor(typeof(ProgressBarTemplateSettings).TypeHandle);
		}

		private void StaticInitializer_36_MouseSettingsUserControl()
		{
			RuntimeHelpers.RunClassConstructor(typeof(MouseSettingsUserControl).TypeHandle);
		}

		private void StaticInitializer_37_ObservableCollection()
		{
			RuntimeHelpers.RunClassConstructor(typeof(ObservableCollection<int>).TypeHandle);
		}

		private void StaticInitializer_38_Collection()
		{
			RuntimeHelpers.RunClassConstructor(typeof(Collection<int>).TypeHandle);
		}

		private void StaticInitializer_39_ObservableCollection()
		{
			RuntimeHelpers.RunClassConstructor(typeof(ObservableCollection<string>).TypeHandle);
		}

		private void StaticInitializer_40_Collection()
		{
			RuntimeHelpers.RunClassConstructor(typeof(Collection<string>).TypeHandle);
		}

		private void StaticInitializer_41_ObservableCollection()
		{
			RuntimeHelpers.RunClassConstructor(typeof(ObservableCollection<ReportRate>).TypeHandle);
		}

		private void StaticInitializer_42_Collection()
		{
			RuntimeHelpers.RunClassConstructor(typeof(Collection<ReportRate>).TypeHandle);
		}

		private void StaticInitializer_43_ReportRate()
		{
			RuntimeHelpers.RunClassConstructor(typeof(ReportRate).TypeHandle);
		}

		private void StaticInitializer_44_BatteryStates()
		{
			RuntimeHelpers.RunClassConstructor(typeof(BatteryStates).TypeHandle);
		}

		private void StaticInitializer_45_CombinedFWUpdatePreConditionHelper()
		{
			RuntimeHelpers.RunClassConstructor(typeof(CombinedFWUpdatePreConditionHelper).TypeHandle);
		}

		private void StaticInitializer_46_FWUpdateHelper()
		{
			RuntimeHelpers.RunClassConstructor(typeof(FWUpdateHelper).TypeHandle);
		}

		private void StaticInitializer_47_ProMouseDongle_0x2120_ModelUserControl()
		{
			RuntimeHelpers.RunClassConstructor(typeof(ProMouseDongle_0x2120_ModelUserControl).TypeHandle);
		}

		private void StaticInitializer_48_Snow_0x4E9E_ModelUserControl()
		{
			RuntimeHelpers.RunClassConstructor(typeof(Snow_0x4E9E_ModelUserControl).TypeHandle);
		}

		private void StaticInitializer_49_Tyrion_0x4e9f_ModelUserControl()
		{
			RuntimeHelpers.RunClassConstructor(typeof(Tyrion_0x4e9f_ModelUserControl).TypeHandle);
		}

		private void StaticInitializer_50_TreeViewNode()
		{
			RuntimeHelpers.RunClassConstructor(typeof(TreeViewNode).TypeHandle);
		}

		private void StaticInitializer_51_IList()
		{
			RuntimeHelpers.RunClassConstructor(typeof(IList<TreeViewNode>).TypeHandle);
		}

		private void VectorAdd_16_IList(object instance, object item)
		{
			((ICollection<object>)instance).Add(item);
		}

		private void VectorAdd_37_ObservableCollection(object instance, object item)
		{
			ICollection<int> collection = (ICollection<int>)instance;
			int item2 = (int)item;
			collection.Add(item2);
		}

		private void VectorAdd_38_Collection(object instance, object item)
		{
			ICollection<int> collection = (ICollection<int>)instance;
			int item2 = (int)item;
			collection.Add(item2);
		}

		private void VectorAdd_39_ObservableCollection(object instance, object item)
		{
			ICollection<string> collection = (ICollection<string>)instance;
			string item2 = (string)item;
			collection.Add(item2);
		}

		private void VectorAdd_40_Collection(object instance, object item)
		{
			ICollection<string> collection = (ICollection<string>)instance;
			string item2 = (string)item;
			collection.Add(item2);
		}

		private void VectorAdd_41_ObservableCollection(object instance, object item)
		{
			ICollection<ReportRate> collection = (ICollection<ReportRate>)instance;
			ReportRate item2 = (ReportRate)item;
			collection.Add(item2);
		}

		private void VectorAdd_42_Collection(object instance, object item)
		{
			ICollection<ReportRate> collection = (ICollection<ReportRate>)instance;
			ReportRate item2 = (ReportRate)item;
			collection.Add(item2);
		}

		private void VectorAdd_51_IList(object instance, object item)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected Obj, but got Unknown
			ICollection<TreeViewNode> collection = (ICollection<TreeViewNode>)instance;
			TreeViewNode item2 = (TreeViewNode)item;
			collection.Add(item2);
		}

		private IXamlType CreateXamlType(int typeIndex)
		{
			XamlSystemBaseType result = null;
			string fullName = _typeNameTable[typeIndex];
			Type type = _typeTable[typeIndex];
			switch (typeIndex)
			{
			case 0:
				result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
				{
					Activator = Activate_0_RelativePathToAbsolutePathConverter,
					StaticInitializer = StaticInitializer_0_RelativePathToAbsolutePathConverter
				};
				break;
			case 1:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 2:
				result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
				{
					Activator = Activate_2_BooleanToVisibilityConverter,
					StaticInitializer = StaticInitializer_2_BooleanToVisibilityConverter
				};
				break;
			case 3:
			{
				XamlUserType xamlUserType28 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Markup.MarkupExtension"));
				xamlUserType28.Activator = Activate_3_LocaleMarkupExtension;
				xamlUserType28.StaticInitializer = StaticInitializer_3_LocaleMarkupExtension;
				xamlUserType28.AddMemberName("Key");
				xamlUserType28.SetIsMarkupExtension();
				result = xamlUserType28;
				break;
			}
			case 4:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 5:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 6:
			{
				XamlUserType xamlUserType27 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
				xamlUserType27.StaticInitializer = StaticInitializer_6_AW320M_0x302A_ModelUserControl;
				xamlUserType27.AddMemberName("SwitchPrimaryButtons");
				xamlUserType27.SetIsLocalType();
				result = xamlUserType27;
				break;
			}
			case 7:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 8:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 9:
				result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
				{
					Activator = Activate_9_SizeConverter,
					StaticInitializer = StaticInitializer_9_SizeConverter
				};
				break;
			case 10:
			{
				XamlUserType xamlUserType26 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
				xamlUserType26.StaticInitializer = StaticInitializer_10_AW620M_0x302D_ModelUserControl;
				xamlUserType26.AddMemberName("SwitchPrimaryButtons");
				xamlUserType26.AddMemberName("BatteryBluetoothHelper");
				xamlUserType26.SetIsLocalType();
				result = xamlUserType26;
				break;
			}
			case 11:
			{
				XamlUserType xamlUserType25 = new XamlUserType(this, fullName, type, null);
				xamlUserType25.StaticInitializer = StaticInitializer_11_IBatteryBluetoothHelper;
				xamlUserType25.SetIsReturnTypeStub();
				result = xamlUserType25;
				break;
			}
			case 12:
			{
				XamlUserType xamlUserType24 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
				xamlUserType24.StaticInitializer = StaticInitializer_12_AW720M_0x3029_ModelUserControl;
				xamlUserType24.AddMemberName("SwitchPrimaryButtons");
				xamlUserType24.AddMemberName("BatteryStatusFontSize");
				xamlUserType24.AddMemberName("BatteryBluetoothHelper");
				xamlUserType24.SetIsLocalType();
				result = xamlUserType24;
				break;
			}
			case 13:
			{
				XamlUserType xamlUserType23 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
				xamlUserType23.StaticInitializer = StaticInitializer_13_GregorDongle_0x4ec0_ModelUserControl;
				xamlUserType23.AddMemberName("SwitchPrimaryButtons");
				xamlUserType23.AddMemberName("BatteryBluetoothHelper");
				xamlUserType23.SetIsLocalType();
				result = xamlUserType23;
				break;
			}
			case 14:
			{
				XamlUserType xamlUserType22 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
				xamlUserType22.Activator = Activate_14_TabView;
				xamlUserType22.StaticInitializer = StaticInitializer_14_TabView;
				xamlUserType22.SetContentPropertyName("Microsoft.UI.Xaml.Controls.TabView.TabItems");
				xamlUserType22.AddMemberName("TabItems");
				xamlUserType22.AddMemberName("AddTabButtonCommand");
				xamlUserType22.AddMemberName("AddTabButtonCommandParameter");
				xamlUserType22.AddMemberName("AllowDropTabs");
				xamlUserType22.AddMemberName("CanDragTabs");
				xamlUserType22.AddMemberName("CanReorderTabs");
				xamlUserType22.AddMemberName("CanTearOutTabs");
				xamlUserType22.AddMemberName("CloseButtonOverlayMode");
				xamlUserType22.AddMemberName("IsAddTabButtonVisible");
				xamlUserType22.AddMemberName("SelectedIndex");
				xamlUserType22.AddMemberName("SelectedItem");
				xamlUserType22.AddMemberName("TabItemTemplate");
				xamlUserType22.AddMemberName("TabItemTemplateSelector");
				xamlUserType22.AddMemberName("TabItemsSource");
				xamlUserType22.AddMemberName("TabStripFooter");
				xamlUserType22.AddMemberName("TabStripFooterTemplate");
				xamlUserType22.AddMemberName("TabStripHeader");
				xamlUserType22.AddMemberName("TabStripHeaderTemplate");
				xamlUserType22.AddMemberName("TabWidthMode");
				result = xamlUserType22;
				break;
			}
			case 15:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 16:
			{
				XamlUserType xamlUserType21 = new XamlUserType(this, fullName, type, null);
				xamlUserType21.StaticInitializer = StaticInitializer_16_IList;
				xamlUserType21.CollectionAdd = VectorAdd_16_IList;
				xamlUserType21.SetIsReturnTypeStub();
				result = xamlUserType21;
				break;
			}
			case 17:
			{
				XamlUserType xamlUserType20 = new XamlUserType(this, fullName, type, null);
				xamlUserType20.StaticInitializer = StaticInitializer_17_ICommand;
				xamlUserType20.SetIsReturnTypeStub();
				result = xamlUserType20;
				break;
			}
			case 18:
			{
				XamlUserType xamlUserType19 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
				xamlUserType19.StaticInitializer = StaticInitializer_18_TabViewCloseButtonOverlayMode;
				xamlUserType19.AddEnumValue("Auto", (object)(TabViewCloseButtonOverlayMode)0);
				xamlUserType19.AddEnumValue("OnPointerOver", (object)(TabViewCloseButtonOverlayMode)1);
				xamlUserType19.AddEnumValue("Always", (object)(TabViewCloseButtonOverlayMode)2);
				result = xamlUserType19;
				break;
			}
			case 19:
				result = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"))
				{
					StaticInitializer = StaticInitializer_19_Enum
				};
				break;
			case 20:
				result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
				{
					StaticInitializer = StaticInitializer_20_ValueType
				};
				break;
			case 21:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 22:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 23:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 24:
			{
				XamlUserType xamlUserType18 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
				xamlUserType18.StaticInitializer = StaticInitializer_24_TabViewWidthMode;
				xamlUserType18.AddEnumValue("Equal", (object)(TabViewWidthMode)0);
				xamlUserType18.AddEnumValue("SizeToContent", (object)(TabViewWidthMode)1);
				xamlUserType18.AddEnumValue("Compact", (object)(TabViewWidthMode)2);
				result = xamlUserType18;
				break;
			}
			case 25:
			{
				XamlUserType xamlUserType17 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ListViewItem"));
				xamlUserType17.Activator = Activate_25_TabViewItem;
				xamlUserType17.StaticInitializer = StaticInitializer_25_TabViewItem;
				xamlUserType17.AddMemberName("Header");
				xamlUserType17.AddMemberName("HeaderTemplate");
				xamlUserType17.AddMemberName("IconSource");
				xamlUserType17.AddMemberName("IsClosable");
				xamlUserType17.AddMemberName("TabViewTemplateSettings");
				result = xamlUserType17;
				break;
			}
			case 26:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 27:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 28:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 29:
			{
				XamlUserType xamlUserType16 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
				xamlUserType16.StaticInitializer = StaticInitializer_29_TabViewItemTemplateSettings;
				xamlUserType16.SetIsReturnTypeStub();
				result = xamlUserType16;
				break;
			}
			case 30:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 31:
			{
				XamlUserType xamlUserType15 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Primitives.RangeBase"));
				xamlUserType15.Activator = Activate_31_ProgressBar;
				xamlUserType15.StaticInitializer = StaticInitializer_31_ProgressBar;
				xamlUserType15.AddMemberName("IsIndeterminate");
				xamlUserType15.AddMemberName("ShowError");
				xamlUserType15.AddMemberName("ShowPaused");
				xamlUserType15.AddMemberName("TemplateSettings");
				result = xamlUserType15;
				break;
			}
			case 32:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 33:
			{
				XamlUserType xamlUserType14 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
				xamlUserType14.StaticInitializer = StaticInitializer_33_ProgressBarTemplateSettings;
				xamlUserType14.SetIsReturnTypeStub();
				result = xamlUserType14;
				break;
			}
			case 34:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 35:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 36:
			{
				XamlUserType xamlUserType13 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
				xamlUserType13.StaticInitializer = StaticInitializer_36_MouseSettingsUserControl;
				xamlUserType13.AddMemberName("RelayCommandRefreshCombinedFwUpdatePreconditions");
				xamlUserType13.AddMemberName("IsSystemThemeEditing");
				xamlUserType13.AddMemberName("DisableWindowsOSSettings");
				xamlUserType13.AddMemberName("IsBlackhandMouse");
				xamlUserType13.AddMemberName("SupportSurfaceCalib");
				xamlUserType13.AddMemberName("LODComboBoxEnabled");
				xamlUserType13.AddMemberName("LODComboBoxVisible");
				xamlUserType13.AddMemberName("FiveLevelsOfDPIVisible");
				xamlUserType13.AddMemberName("DPIEnableCheckBoxEnabled");
				xamlUserType13.AddMemberName("SupportAutoManSurfaceCalib");
				xamlUserType13.AddMemberName("SupportSingleButtonSurfaceCalib");
				xamlUserType13.AddMemberName("PollingRateDelay");
				xamlUserType13.AddMemberName("PollingRateDelayValues");
				xamlUserType13.AddMemberName("PollingRateDelaySelectedIndex");
				xamlUserType13.AddMemberName("LODValues");
				xamlUserType13.AddMemberName("ReportRate1Values");
				xamlUserType13.AddMemberName("ReportRate2Values");
				xamlUserType13.AddMemberName("ReportRate3Values");
				xamlUserType13.AddMemberName("ReportRate4Values");
				xamlUserType13.AddMemberName("ReportRate5Values");
				xamlUserType13.AddMemberName("ReportRate1RFValues");
				xamlUserType13.AddMemberName("ReportRate2RFValues");
				xamlUserType13.AddMemberName("ReportRate3RFValues");
				xamlUserType13.AddMemberName("ReportRate4RFValues");
				xamlUserType13.AddMemberName("ReportRate5RFValues");
				xamlUserType13.AddMemberName("SwitchPrimaryBtnsSettingsVisible");
				xamlUserType13.AddMemberName("LODSliderVisible");
				xamlUserType13.AddMemberName("EnableMouseAcceleration");
				xamlUserType13.AddMemberName("SwitchButtons");
				xamlUserType13.AddMemberName("SleepTimer");
				xamlUserType13.AddMemberName("SleepTimerValues");
				xamlUserType13.AddMemberName("SleepTimerSelectedIndex");
				xamlUserType13.AddMemberName("Tilt");
				xamlUserType13.AddMemberName("DoubleClick");
				xamlUserType13.AddMemberName("LOD");
				xamlUserType13.AddMemberName("LODSelectedIndex");
				xamlUserType13.AddMemberName("SelectedIndex1ReportRate");
				xamlUserType13.AddMemberName("SelectedIndex2ReportRate");
				xamlUserType13.AddMemberName("SelectedIndex3ReportRate");
				xamlUserType13.AddMemberName("SelectedIndex4ReportRate");
				xamlUserType13.AddMemberName("SelectedIndex5ReportRate");
				xamlUserType13.AddMemberName("SelectedIndex1RFReportRate");
				xamlUserType13.AddMemberName("SelectedIndex2RFReportRate");
				xamlUserType13.AddMemberName("SelectedIndex3RFReportRate");
				xamlUserType13.AddMemberName("SelectedIndex4RFReportRate");
				xamlUserType13.AddMemberName("SelectedIndex5RFReportRate");
				xamlUserType13.AddMemberName("Scroll");
				xamlUserType13.AddMemberName("DPI1");
				xamlUserType13.AddMemberName("DPI2");
				xamlUserType13.AddMemberName("DPI3");
				xamlUserType13.AddMemberName("DPI4");
				xamlUserType13.AddMemberName("DPI5");
				xamlUserType13.AddMemberName("DPI1XY");
				xamlUserType13.AddMemberName("DPI2XY");
				xamlUserType13.AddMemberName("DPI3XY");
				xamlUserType13.AddMemberName("DPI4XY");
				xamlUserType13.AddMemberName("DPI5XY");
				xamlUserType13.AddMemberName("DPI1XYSliderEnabled");
				xamlUserType13.AddMemberName("DPI2XYSliderEnabled");
				xamlUserType13.AddMemberName("DPI3XYSliderEnabled");
				xamlUserType13.AddMemberName("DPI4XYSliderEnabled");
				xamlUserType13.AddMemberName("DPI5XYSliderEnabled");
				xamlUserType13.AddMemberName("SeparateXYValues");
				xamlUserType13.AddMemberName("DPI1X");
				xamlUserType13.AddMemberName("DPI1Y");
				xamlUserType13.AddMemberName("DPIXYMAX");
				xamlUserType13.AddMemberName("DPIXYMIN");
				xamlUserType13.AddMemberName("DPI1_XYMAX");
				xamlUserType13.AddMemberName("DPI1_XYMIN");
				xamlUserType13.AddMemberName("DPI2X");
				xamlUserType13.AddMemberName("DPI2Y");
				xamlUserType13.AddMemberName("DPI3X");
				xamlUserType13.AddMemberName("DPI3Y");
				xamlUserType13.AddMemberName("DPI4X");
				xamlUserType13.AddMemberName("DPI4Y");
				xamlUserType13.AddMemberName("DPI5X");
				xamlUserType13.AddMemberName("DPI5Y");
				xamlUserType13.AddMemberName("CurrentFirmwareVersion");
				xamlUserType13.AddMemberName("NewFirmwareVersion");
				xamlUserType13.AddMemberName("IsNewFirmwareVersionAvailable");
				xamlUserType13.AddMemberName("BatteryLevel");
				xamlUserType13.AddMemberName("BatteryState");
				xamlUserType13.AddMemberName("IsWireless");
				xamlUserType13.AddMemberName("IsBatteryCharging");
				xamlUserType13.AddMemberName("CurrentWirelessDeviceFirmwareVersion");
				xamlUserType13.AddMemberName("NewWirelessDeviceFirmwareVersion");
				xamlUserType13.AddMemberName("IsNewWirelessDeviceFirmwareVersionAvailable");
				xamlUserType13.AddMemberName("MotionDetectModeStatus");
				xamlUserType13.AddMemberName("EnableLightingPowerSaving");
				xamlUserType13.AddMemberName("EnduranceModeThreshold");
				xamlUserType13.AddMemberName("EnduranceModeStatus");
				xamlUserType13.AddMemberName("EnduranceAndPowerSavingVisible");
				xamlUserType13.AddMemberName("SupportFirmwareUpdateWireless");
				xamlUserType13.AddMemberName("EnableAutoEnduranceMode");
				xamlUserType13.AddMemberName("IsBatteryChargingQCMode");
				xamlUserType13.AddMemberName("IsEnduranceModeON");
				xamlUserType13.AddMemberName("SleepModeTimer");
				xamlUserType13.AddMemberName("SleepModeWokeup");
				xamlUserType13.AddMemberName("ButtonPress");
				xamlUserType13.AddMemberName("MouseMove");
				xamlUserType13.AddMemberName("CombinedFWUpdatePreConditionHelper");
				xamlUserType13.AddMemberName("FWUpdateHelper");
				xamlUserType13.AddMemberName("IsFirmwareRequestedFromToast");
				xamlUserType13.SetIsLocalType();
				result = xamlUserType13;
				break;
			}
			case 37:
			{
				XamlUserType xamlUserType12 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Collections.ObjectModel.Collection`1<Int32>"));
				xamlUserType12.StaticInitializer = StaticInitializer_37_ObservableCollection;
				xamlUserType12.CollectionAdd = VectorAdd_37_ObservableCollection;
				xamlUserType12.SetIsReturnTypeStub();
				result = xamlUserType12;
				break;
			}
			case 38:
				result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
				{
					Activator = Activate_38_Collection,
					StaticInitializer = StaticInitializer_38_Collection,
					CollectionAdd = VectorAdd_38_Collection
				};
				break;
			case 39:
			{
				XamlUserType xamlUserType11 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Collections.ObjectModel.Collection`1<String>"));
				xamlUserType11.StaticInitializer = StaticInitializer_39_ObservableCollection;
				xamlUserType11.CollectionAdd = VectorAdd_39_ObservableCollection;
				xamlUserType11.SetIsReturnTypeStub();
				result = xamlUserType11;
				break;
			}
			case 40:
				result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
				{
					Activator = Activate_40_Collection,
					StaticInitializer = StaticInitializer_40_Collection,
					CollectionAdd = VectorAdd_40_Collection
				};
				break;
			case 41:
			{
				XamlUserType xamlUserType10 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Collections.ObjectModel.Collection`1<FX.FEDevice.Common.Model.ReportRate>"));
				xamlUserType10.StaticInitializer = StaticInitializer_41_ObservableCollection;
				xamlUserType10.CollectionAdd = VectorAdd_41_ObservableCollection;
				xamlUserType10.SetIsReturnTypeStub();
				result = xamlUserType10;
				break;
			}
			case 42:
				result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
				{
					Activator = Activate_42_Collection,
					StaticInitializer = StaticInitializer_42_Collection,
					CollectionAdd = VectorAdd_42_Collection
				};
				break;
			case 43:
			{
				XamlUserType xamlUserType9 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
				xamlUserType9.Activator = Activate_43_ReportRate;
				xamlUserType9.StaticInitializer = StaticInitializer_43_ReportRate;
				xamlUserType9.AddMemberName("ReportRateIndex");
				xamlUserType9.AddMemberName("ReportRateValue");
				result = xamlUserType9;
				break;
			}
			case 44:
			{
				XamlUserType xamlUserType8 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
				xamlUserType8.StaticInitializer = StaticInitializer_44_BatteryStates;
				xamlUserType8.AddEnumValue("Normal", (object)(BatteryStates)0);
				xamlUserType8.AddEnumValue("Low", (object)(BatteryStates)1);
				xamlUserType8.AddEnumValue("Critical", (object)(BatteryStates)2);
				result = xamlUserType8;
				break;
			}
			case 45:
			{
				XamlUserType xamlUserType7 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
				xamlUserType7.StaticInitializer = StaticInitializer_45_CombinedFWUpdatePreConditionHelper;
				xamlUserType7.SetIsReturnTypeStub();
				result = xamlUserType7;
				break;
			}
			case 46:
			{
				XamlUserType xamlUserType6 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
				xamlUserType6.StaticInitializer = StaticInitializer_46_FWUpdateHelper;
				xamlUserType6.SetIsReturnTypeStub();
				result = xamlUserType6;
				break;
			}
			case 47:
			{
				XamlUserType xamlUserType5 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
				xamlUserType5.StaticInitializer = StaticInitializer_47_ProMouseDongle_0x2120_ModelUserControl;
				xamlUserType5.AddMemberName("SwitchPrimaryButtons");
				xamlUserType5.AddMemberName("BatteryBluetoothHelper");
				xamlUserType5.SetIsLocalType();
				result = xamlUserType5;
				break;
			}
			case 48:
			{
				XamlUserType xamlUserType4 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
				xamlUserType4.StaticInitializer = StaticInitializer_48_Snow_0x4E9E_ModelUserControl;
				xamlUserType4.AddMemberName("SwitchPrimaryButtons");
				xamlUserType4.SetIsLocalType();
				result = xamlUserType4;
				break;
			}
			case 49:
			{
				XamlUserType xamlUserType3 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
				xamlUserType3.StaticInitializer = StaticInitializer_49_Tyrion_0x4e9f_ModelUserControl;
				xamlUserType3.AddMemberName("BatteryBluetoothHelper");
				xamlUserType3.AddMemberName("SwitchPrimaryButtons");
				xamlUserType3.SetIsLocalType();
				result = xamlUserType3;
				break;
			}
			case 50:
			{
				XamlUserType xamlUserType2 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
				xamlUserType2.Activator = Activate_50_TreeViewNode;
				xamlUserType2.StaticInitializer = StaticInitializer_50_TreeViewNode;
				xamlUserType2.AddMemberName("Children");
				xamlUserType2.AddMemberName("Content");
				xamlUserType2.AddMemberName("Depth");
				xamlUserType2.AddMemberName("HasChildren");
				xamlUserType2.AddMemberName("HasUnrealizedChildren");
				xamlUserType2.AddMemberName("IsExpanded");
				xamlUserType2.AddMemberName("Parent");
				xamlUserType2.SetIsBindable();
				result = xamlUserType2;
				break;
			}
			case 51:
			{
				XamlUserType xamlUserType = new XamlUserType(this, fullName, type, null);
				xamlUserType.StaticInitializer = StaticInitializer_51_IList;
				xamlUserType.CollectionAdd = VectorAdd_51_IList;
				xamlUserType.SetIsReturnTypeStub();
				result = xamlUserType;
				break;
			}
			}
			return (IXamlType)(object)result;
		}

		private IXamlType CheckOtherMetadataProvidersForName(string typeName)
		{
			IXamlType val = null;
			IXamlType result = null;
			foreach (IXamlMetadataProvider otherProvider in OtherProviders)
			{
				val = otherProvider.GetXamlType(typeName);
				if (val != null)
				{
					if (val.IsConstructible)
					{
						return val;
					}
					result = val;
				}
			}
			return result;
		}

		private IXamlType CheckOtherMetadataProvidersForType(Type type)
		{
			IXamlType val = null;
			IXamlType result = null;
			foreach (IXamlMetadataProvider otherProvider in OtherProviders)
			{
				val = otherProvider.GetXamlType(type);
				if (val != null)
				{
					if (val.IsConstructible)
					{
						return val;
					}
					result = val;
				}
			}
			return result;
		}

		private object get_0_LocaleMarkupExtension_Key(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((LocaleMarkupExtension)instance).Key;
		}

		private void set_0_LocaleMarkupExtension_Key(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((LocaleMarkupExtension)instance).Key = (string)Value;
		}

		private object get_1_AW320M_0x302A_ModelUserControl_SwitchPrimaryButtons(object instance)
		{
			return ((AW320M_0x302A_ModelUserControl)instance).SwitchPrimaryButtons;
		}

		private void set_1_AW320M_0x302A_ModelUserControl_SwitchPrimaryButtons(object instance, object Value)
		{
			((AW320M_0x302A_ModelUserControl)instance).SwitchPrimaryButtons = (bool)Value;
		}

		private object get_2_AW620M_0x302D_ModelUserControl_SwitchPrimaryButtons(object instance)
		{
			return ((AW620M_0x302D_ModelUserControl)instance).SwitchPrimaryButtons;
		}

		private void set_2_AW620M_0x302D_ModelUserControl_SwitchPrimaryButtons(object instance, object Value)
		{
			((AW620M_0x302D_ModelUserControl)instance).SwitchPrimaryButtons = (bool)Value;
		}

		private object get_3_AW620M_0x302D_ModelUserControl_BatteryBluetoothHelper(object instance)
		{
			return ((AW620M_0x302D_ModelUserControl)instance).BatteryBluetoothHelper;
		}

		private void set_3_AW620M_0x302D_ModelUserControl_BatteryBluetoothHelper(object instance, object Value)
		{
			((AW620M_0x302D_ModelUserControl)instance).BatteryBluetoothHelper = (IBatteryBluetoothHelper)Value;
		}

		private object get_4_AW720M_0x3029_ModelUserControl_SwitchPrimaryButtons(object instance)
		{
			return ((AW720M_0x3029_ModelUserControl)instance).SwitchPrimaryButtons;
		}

		private void set_4_AW720M_0x3029_ModelUserControl_SwitchPrimaryButtons(object instance, object Value)
		{
			((AW720M_0x3029_ModelUserControl)instance).SwitchPrimaryButtons = (bool)Value;
		}

		private object get_5_AW720M_0x3029_ModelUserControl_BatteryStatusFontSize(object instance)
		{
			return ((AW720M_0x3029_ModelUserControl)instance).BatteryStatusFontSize;
		}

		private void set_5_AW720M_0x3029_ModelUserControl_BatteryStatusFontSize(object instance, object Value)
		{
			((AW720M_0x3029_ModelUserControl)instance).BatteryStatusFontSize = (string)Value;
		}

		private object get_6_AW720M_0x3029_ModelUserControl_BatteryBluetoothHelper(object instance)
		{
			return ((AW720M_0x3029_ModelUserControl)instance).BatteryBluetoothHelper;
		}

		private void set_6_AW720M_0x3029_ModelUserControl_BatteryBluetoothHelper(object instance, object Value)
		{
			((AW720M_0x3029_ModelUserControl)instance).BatteryBluetoothHelper = (IBatteryBluetoothHelper)Value;
		}

		private object get_7_GregorDongle_0x4ec0_ModelUserControl_SwitchPrimaryButtons(object instance)
		{
			return ((GregorDongle_0x4ec0_ModelUserControl)instance).SwitchPrimaryButtons;
		}

		private void set_7_GregorDongle_0x4ec0_ModelUserControl_SwitchPrimaryButtons(object instance, object Value)
		{
			((GregorDongle_0x4ec0_ModelUserControl)instance).SwitchPrimaryButtons = (bool)Value;
		}

		private object get_8_GregorDongle_0x4ec0_ModelUserControl_BatteryBluetoothHelper(object instance)
		{
			return ((GregorDongle_0x4ec0_ModelUserControl)instance).BatteryBluetoothHelper;
		}

		private void set_8_GregorDongle_0x4ec0_ModelUserControl_BatteryBluetoothHelper(object instance, object Value)
		{
			((GregorDongle_0x4ec0_ModelUserControl)instance).BatteryBluetoothHelper = (IBatteryBluetoothHelper)Value;
		}

		private object get_9_TabView_TabItems(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).TabItems;
		}

		private object get_10_TabView_AddTabButtonCommand(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).AddTabButtonCommand;
		}

		private void set_10_TabView_AddTabButtonCommand(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TabView)instance).AddTabButtonCommand = (ICommand)Value;
		}

		private object get_11_TabView_AddTabButtonCommandParameter(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).AddTabButtonCommandParameter;
		}

		private void set_11_TabView_AddTabButtonCommandParameter(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TabView)instance).AddTabButtonCommandParameter = Value;
		}

		private object get_12_TabView_AllowDropTabs(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).AllowDropTabs;
		}

		private void set_12_TabView_AllowDropTabs(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TabView)instance).AllowDropTabs = (bool)Value;
		}

		private object get_13_TabView_CanDragTabs(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).CanDragTabs;
		}

		private void set_13_TabView_CanDragTabs(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TabView)instance).CanDragTabs = (bool)Value;
		}

		private object get_14_TabView_CanReorderTabs(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).CanReorderTabs;
		}

		private void set_14_TabView_CanReorderTabs(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TabView)instance).CanReorderTabs = (bool)Value;
		}

		private object get_15_TabView_CanTearOutTabs(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).CanTearOutTabs;
		}

		private void set_15_TabView_CanTearOutTabs(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TabView)instance).CanTearOutTabs = (bool)Value;
		}

		private object get_16_TabView_CloseButtonOverlayMode(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).CloseButtonOverlayMode;
		}

		private void set_16_TabView_CloseButtonOverlayMode(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			((TabView)instance).CloseButtonOverlayMode = (TabViewCloseButtonOverlayMode)Value;
		}

		private object get_17_TabView_IsAddTabButtonVisible(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).IsAddTabButtonVisible;
		}

		private void set_17_TabView_IsAddTabButtonVisible(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TabView)instance).IsAddTabButtonVisible = (bool)Value;
		}

		private object get_18_TabView_SelectedIndex(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).SelectedIndex;
		}

		private void set_18_TabView_SelectedIndex(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TabView)instance).SelectedIndex = (int)Value;
		}

		private object get_19_TabView_SelectedItem(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).SelectedItem;
		}

		private void set_19_TabView_SelectedItem(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TabView)instance).SelectedItem = Value;
		}

		private object get_20_TabView_TabItemTemplate(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).TabItemTemplate;
		}

		private void set_20_TabView_TabItemTemplate(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			((TabView)instance).TabItemTemplate = (DataTemplate)Value;
		}

		private object get_21_TabView_TabItemTemplateSelector(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).TabItemTemplateSelector;
		}

		private void set_21_TabView_TabItemTemplateSelector(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			((TabView)instance).TabItemTemplateSelector = (DataTemplateSelector)Value;
		}

		private object get_22_TabView_TabItemsSource(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).TabItemsSource;
		}

		private void set_22_TabView_TabItemsSource(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TabView)instance).TabItemsSource = Value;
		}

		private object get_23_TabView_TabStripFooter(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).TabStripFooter;
		}

		private void set_23_TabView_TabStripFooter(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TabView)instance).TabStripFooter = Value;
		}

		private object get_24_TabView_TabStripFooterTemplate(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).TabStripFooterTemplate;
		}

		private void set_24_TabView_TabStripFooterTemplate(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			((TabView)instance).TabStripFooterTemplate = (DataTemplate)Value;
		}

		private object get_25_TabView_TabStripHeader(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).TabStripHeader;
		}

		private void set_25_TabView_TabStripHeader(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TabView)instance).TabStripHeader = Value;
		}

		private object get_26_TabView_TabStripHeaderTemplate(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).TabStripHeaderTemplate;
		}

		private void set_26_TabView_TabStripHeaderTemplate(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			((TabView)instance).TabStripHeaderTemplate = (DataTemplate)Value;
		}

		private object get_27_TabView_TabWidthMode(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((TabView)instance).TabWidthMode;
		}

		private void set_27_TabView_TabWidthMode(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			((TabView)instance).TabWidthMode = (TabViewWidthMode)Value;
		}

		private object get_28_TabViewItem_Header(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabViewItem)instance).Header;
		}

		private void set_28_TabViewItem_Header(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TabViewItem)instance).Header = Value;
		}

		private object get_29_TabViewItem_HeaderTemplate(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabViewItem)instance).HeaderTemplate;
		}

		private void set_29_TabViewItem_HeaderTemplate(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			((TabViewItem)instance).HeaderTemplate = (DataTemplate)Value;
		}

		private object get_30_TabViewItem_IconSource(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabViewItem)instance).IconSource;
		}

		private void set_30_TabViewItem_IconSource(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			((TabViewItem)instance).IconSource = (IconSource)Value;
		}

		private object get_31_TabViewItem_IsClosable(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabViewItem)instance).IsClosable;
		}

		private void set_31_TabViewItem_IsClosable(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TabViewItem)instance).IsClosable = (bool)Value;
		}

		private object get_32_TabViewItem_TabViewTemplateSettings(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TabViewItem)instance).TabViewTemplateSettings;
		}

		private object get_33_ProgressBar_IsIndeterminate(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((ProgressBar)instance).IsIndeterminate;
		}

		private void set_33_ProgressBar_IsIndeterminate(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((ProgressBar)instance).IsIndeterminate = (bool)Value;
		}

		private object get_34_ProgressBar_ShowError(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((ProgressBar)instance).ShowError;
		}

		private void set_34_ProgressBar_ShowError(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((ProgressBar)instance).ShowError = (bool)Value;
		}

		private object get_35_ProgressBar_ShowPaused(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((ProgressBar)instance).ShowPaused;
		}

		private void set_35_ProgressBar_ShowPaused(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((ProgressBar)instance).ShowPaused = (bool)Value;
		}

		private object get_36_ProgressBar_TemplateSettings(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((ProgressBar)instance).TemplateSettings;
		}

		private object get_37_MouseSettingsUserControl_RelayCommandRefreshCombinedFwUpdatePreconditions(object instance)
		{
			return ((MouseSettingsUserControl)instance).RelayCommandRefreshCombinedFwUpdatePreconditions;
		}

		private object get_38_MouseSettingsUserControl_IsSystemThemeEditing(object instance)
		{
			return ((MouseSettingsUserControl)instance).IsSystemThemeEditing;
		}

		private void set_38_MouseSettingsUserControl_IsSystemThemeEditing(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).IsSystemThemeEditing = (bool)Value;
		}

		private object get_39_MouseSettingsUserControl_DisableWindowsOSSettings(object instance)
		{
			return ((MouseSettingsUserControl)instance).DisableWindowsOSSettings;
		}

		private void set_39_MouseSettingsUserControl_DisableWindowsOSSettings(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DisableWindowsOSSettings = (bool)Value;
		}

		private object get_40_MouseSettingsUserControl_IsBlackhandMouse(object instance)
		{
			return ((MouseSettingsUserControl)instance).IsBlackhandMouse;
		}

		private void set_40_MouseSettingsUserControl_IsBlackhandMouse(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).IsBlackhandMouse = (bool)Value;
		}

		private object get_41_MouseSettingsUserControl_SupportSurfaceCalib(object instance)
		{
			return ((MouseSettingsUserControl)instance).SupportSurfaceCalib;
		}

		private object get_42_MouseSettingsUserControl_LODComboBoxEnabled(object instance)
		{
			return ((MouseSettingsUserControl)instance).LODComboBoxEnabled;
		}

		private object get_43_MouseSettingsUserControl_LODComboBoxVisible(object instance)
		{
			return ((MouseSettingsUserControl)instance).LODComboBoxVisible;
		}

		private object get_44_MouseSettingsUserControl_FiveLevelsOfDPIVisible(object instance)
		{
			return ((MouseSettingsUserControl)instance).FiveLevelsOfDPIVisible;
		}

		private object get_45_MouseSettingsUserControl_DPIEnableCheckBoxEnabled(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPIEnableCheckBoxEnabled;
		}

		private object get_46_MouseSettingsUserControl_SupportAutoManSurfaceCalib(object instance)
		{
			return ((MouseSettingsUserControl)instance).SupportAutoManSurfaceCalib;
		}

		private void set_46_MouseSettingsUserControl_SupportAutoManSurfaceCalib(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SupportAutoManSurfaceCalib = (bool)Value;
		}

		private object get_47_MouseSettingsUserControl_SupportSingleButtonSurfaceCalib(object instance)
		{
			return ((MouseSettingsUserControl)instance).SupportSingleButtonSurfaceCalib;
		}

		private object get_48_MouseSettingsUserControl_PollingRateDelay(object instance)
		{
			return ((MouseSettingsUserControl)instance).PollingRateDelay;
		}

		private void set_48_MouseSettingsUserControl_PollingRateDelay(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).PollingRateDelay = (bool)Value;
		}

		private object get_49_MouseSettingsUserControl_PollingRateDelayValues(object instance)
		{
			return ((MouseSettingsUserControl)instance).PollingRateDelayValues;
		}

		private object get_50_MouseSettingsUserControl_PollingRateDelaySelectedIndex(object instance)
		{
			return ((MouseSettingsUserControl)instance).PollingRateDelaySelectedIndex;
		}

		private void set_50_MouseSettingsUserControl_PollingRateDelaySelectedIndex(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).PollingRateDelaySelectedIndex = (int)Value;
		}

		private object get_51_MouseSettingsUserControl_LODValues(object instance)
		{
			return ((MouseSettingsUserControl)instance).LODValues;
		}

		private object get_52_MouseSettingsUserControl_ReportRate1Values(object instance)
		{
			return ((MouseSettingsUserControl)instance).ReportRate1Values;
		}

		private void set_52_MouseSettingsUserControl_ReportRate1Values(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).ReportRate1Values = (ObservableCollection<ReportRate>)Value;
		}

		private object get_53_ReportRate_ReportRateIndex(object instance)
		{
			return ((ReportRate)instance).ReportRateIndex;
		}

		private void set_53_ReportRate_ReportRateIndex(object instance, object Value)
		{
			((ReportRate)instance).ReportRateIndex = (int)Value;
		}

		private object get_54_ReportRate_ReportRateValue(object instance)
		{
			return ((ReportRate)instance).ReportRateValue;
		}

		private void set_54_ReportRate_ReportRateValue(object instance, object Value)
		{
			((ReportRate)instance).ReportRateValue = (string)Value;
		}

		private object get_55_MouseSettingsUserControl_ReportRate2Values(object instance)
		{
			return ((MouseSettingsUserControl)instance).ReportRate2Values;
		}

		private void set_55_MouseSettingsUserControl_ReportRate2Values(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).ReportRate2Values = (ObservableCollection<ReportRate>)Value;
		}

		private object get_56_MouseSettingsUserControl_ReportRate3Values(object instance)
		{
			return ((MouseSettingsUserControl)instance).ReportRate3Values;
		}

		private void set_56_MouseSettingsUserControl_ReportRate3Values(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).ReportRate3Values = (ObservableCollection<ReportRate>)Value;
		}

		private object get_57_MouseSettingsUserControl_ReportRate4Values(object instance)
		{
			return ((MouseSettingsUserControl)instance).ReportRate4Values;
		}

		private void set_57_MouseSettingsUserControl_ReportRate4Values(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).ReportRate4Values = (ObservableCollection<ReportRate>)Value;
		}

		private object get_58_MouseSettingsUserControl_ReportRate5Values(object instance)
		{
			return ((MouseSettingsUserControl)instance).ReportRate5Values;
		}

		private void set_58_MouseSettingsUserControl_ReportRate5Values(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).ReportRate5Values = (ObservableCollection<ReportRate>)Value;
		}

		private object get_59_MouseSettingsUserControl_ReportRate1RFValues(object instance)
		{
			return ((MouseSettingsUserControl)instance).ReportRate1RFValues;
		}

		private void set_59_MouseSettingsUserControl_ReportRate1RFValues(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).ReportRate1RFValues = (ObservableCollection<ReportRate>)Value;
		}

		private object get_60_MouseSettingsUserControl_ReportRate2RFValues(object instance)
		{
			return ((MouseSettingsUserControl)instance).ReportRate2RFValues;
		}

		private void set_60_MouseSettingsUserControl_ReportRate2RFValues(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).ReportRate2RFValues = (ObservableCollection<ReportRate>)Value;
		}

		private object get_61_MouseSettingsUserControl_ReportRate3RFValues(object instance)
		{
			return ((MouseSettingsUserControl)instance).ReportRate3RFValues;
		}

		private void set_61_MouseSettingsUserControl_ReportRate3RFValues(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).ReportRate3RFValues = (ObservableCollection<ReportRate>)Value;
		}

		private object get_62_MouseSettingsUserControl_ReportRate4RFValues(object instance)
		{
			return ((MouseSettingsUserControl)instance).ReportRate4RFValues;
		}

		private void set_62_MouseSettingsUserControl_ReportRate4RFValues(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).ReportRate4RFValues = (ObservableCollection<ReportRate>)Value;
		}

		private object get_63_MouseSettingsUserControl_ReportRate5RFValues(object instance)
		{
			return ((MouseSettingsUserControl)instance).ReportRate5RFValues;
		}

		private void set_63_MouseSettingsUserControl_ReportRate5RFValues(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).ReportRate5RFValues = (ObservableCollection<ReportRate>)Value;
		}

		private object get_64_MouseSettingsUserControl_SwitchPrimaryBtnsSettingsVisible(object instance)
		{
			return ((MouseSettingsUserControl)instance).SwitchPrimaryBtnsSettingsVisible;
		}

		private void set_64_MouseSettingsUserControl_SwitchPrimaryBtnsSettingsVisible(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SwitchPrimaryBtnsSettingsVisible = (bool)Value;
		}

		private object get_65_MouseSettingsUserControl_LODSliderVisible(object instance)
		{
			return ((MouseSettingsUserControl)instance).LODSliderVisible;
		}

		private object get_66_MouseSettingsUserControl_EnableMouseAcceleration(object instance)
		{
			return ((MouseSettingsUserControl)instance).EnableMouseAcceleration;
		}

		private void set_66_MouseSettingsUserControl_EnableMouseAcceleration(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).EnableMouseAcceleration = (bool)Value;
		}

		private object get_67_MouseSettingsUserControl_SwitchButtons(object instance)
		{
			return ((MouseSettingsUserControl)instance).SwitchButtons;
		}

		private void set_67_MouseSettingsUserControl_SwitchButtons(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SwitchButtons = (bool)Value;
		}

		private object get_68_MouseSettingsUserControl_SleepTimer(object instance)
		{
			return ((MouseSettingsUserControl)instance).SleepTimer;
		}

		private void set_68_MouseSettingsUserControl_SleepTimer(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SleepTimer = (bool)Value;
		}

		private object get_69_MouseSettingsUserControl_SleepTimerValues(object instance)
		{
			return ((MouseSettingsUserControl)instance).SleepTimerValues;
		}

		private object get_70_MouseSettingsUserControl_SleepTimerSelectedIndex(object instance)
		{
			return ((MouseSettingsUserControl)instance).SleepTimerSelectedIndex;
		}

		private void set_70_MouseSettingsUserControl_SleepTimerSelectedIndex(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SleepTimerSelectedIndex = (int)Value;
		}

		private object get_71_MouseSettingsUserControl_Tilt(object instance)
		{
			return ((MouseSettingsUserControl)instance).Tilt;
		}

		private void set_71_MouseSettingsUserControl_Tilt(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).Tilt = (int)Value;
		}

		private object get_72_MouseSettingsUserControl_DoubleClick(object instance)
		{
			return ((MouseSettingsUserControl)instance).DoubleClick;
		}

		private void set_72_MouseSettingsUserControl_DoubleClick(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DoubleClick = (int)Value;
		}

		private object get_73_MouseSettingsUserControl_LOD(object instance)
		{
			return ((MouseSettingsUserControl)instance).LOD;
		}

		private void set_73_MouseSettingsUserControl_LOD(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).LOD = (int)Value;
		}

		private object get_74_MouseSettingsUserControl_LODSelectedIndex(object instance)
		{
			return ((MouseSettingsUserControl)instance).LODSelectedIndex;
		}

		private void set_74_MouseSettingsUserControl_LODSelectedIndex(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).LODSelectedIndex = (int)Value;
		}

		private object get_75_MouseSettingsUserControl_SelectedIndex1ReportRate(object instance)
		{
			return ((MouseSettingsUserControl)instance).SelectedIndex1ReportRate;
		}

		private void set_75_MouseSettingsUserControl_SelectedIndex1ReportRate(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SelectedIndex1ReportRate = (ReportRate)Value;
		}

		private object get_76_MouseSettingsUserControl_SelectedIndex2ReportRate(object instance)
		{
			return ((MouseSettingsUserControl)instance).SelectedIndex2ReportRate;
		}

		private void set_76_MouseSettingsUserControl_SelectedIndex2ReportRate(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SelectedIndex2ReportRate = (ReportRate)Value;
		}

		private object get_77_MouseSettingsUserControl_SelectedIndex3ReportRate(object instance)
		{
			return ((MouseSettingsUserControl)instance).SelectedIndex3ReportRate;
		}

		private void set_77_MouseSettingsUserControl_SelectedIndex3ReportRate(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SelectedIndex3ReportRate = (ReportRate)Value;
		}

		private object get_78_MouseSettingsUserControl_SelectedIndex4ReportRate(object instance)
		{
			return ((MouseSettingsUserControl)instance).SelectedIndex4ReportRate;
		}

		private void set_78_MouseSettingsUserControl_SelectedIndex4ReportRate(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SelectedIndex4ReportRate = (ReportRate)Value;
		}

		private object get_79_MouseSettingsUserControl_SelectedIndex5ReportRate(object instance)
		{
			return ((MouseSettingsUserControl)instance).SelectedIndex5ReportRate;
		}

		private void set_79_MouseSettingsUserControl_SelectedIndex5ReportRate(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SelectedIndex5ReportRate = (ReportRate)Value;
		}

		private object get_80_MouseSettingsUserControl_SelectedIndex1RFReportRate(object instance)
		{
			return ((MouseSettingsUserControl)instance).SelectedIndex1RFReportRate;
		}

		private void set_80_MouseSettingsUserControl_SelectedIndex1RFReportRate(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SelectedIndex1RFReportRate = (ReportRate)Value;
		}

		private object get_81_MouseSettingsUserControl_SelectedIndex2RFReportRate(object instance)
		{
			return ((MouseSettingsUserControl)instance).SelectedIndex2RFReportRate;
		}

		private void set_81_MouseSettingsUserControl_SelectedIndex2RFReportRate(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SelectedIndex2RFReportRate = (ReportRate)Value;
		}

		private object get_82_MouseSettingsUserControl_SelectedIndex3RFReportRate(object instance)
		{
			return ((MouseSettingsUserControl)instance).SelectedIndex3RFReportRate;
		}

		private void set_82_MouseSettingsUserControl_SelectedIndex3RFReportRate(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SelectedIndex3RFReportRate = (ReportRate)Value;
		}

		private object get_83_MouseSettingsUserControl_SelectedIndex4RFReportRate(object instance)
		{
			return ((MouseSettingsUserControl)instance).SelectedIndex4RFReportRate;
		}

		private void set_83_MouseSettingsUserControl_SelectedIndex4RFReportRate(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SelectedIndex4RFReportRate = (ReportRate)Value;
		}

		private object get_84_MouseSettingsUserControl_SelectedIndex5RFReportRate(object instance)
		{
			return ((MouseSettingsUserControl)instance).SelectedIndex5RFReportRate;
		}

		private void set_84_MouseSettingsUserControl_SelectedIndex5RFReportRate(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SelectedIndex5RFReportRate = (ReportRate)Value;
		}

		private object get_85_MouseSettingsUserControl_Scroll(object instance)
		{
			return ((MouseSettingsUserControl)instance).Scroll;
		}

		private void set_85_MouseSettingsUserControl_Scroll(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).Scroll = (int)Value;
		}

		private object get_86_MouseSettingsUserControl_DPI1(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI1;
		}

		private void set_86_MouseSettingsUserControl_DPI1(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI1 = (bool)Value;
		}

		private object get_87_MouseSettingsUserControl_DPI2(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI2;
		}

		private void set_87_MouseSettingsUserControl_DPI2(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI2 = (bool)Value;
		}

		private object get_88_MouseSettingsUserControl_DPI3(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI3;
		}

		private void set_88_MouseSettingsUserControl_DPI3(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI3 = (bool)Value;
		}

		private object get_89_MouseSettingsUserControl_DPI4(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI4;
		}

		private void set_89_MouseSettingsUserControl_DPI4(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI4 = (bool)Value;
		}

		private object get_90_MouseSettingsUserControl_DPI5(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI5;
		}

		private void set_90_MouseSettingsUserControl_DPI5(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI5 = (bool)Value;
		}

		private object get_91_MouseSettingsUserControl_DPI1XY(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI1XY;
		}

		private void set_91_MouseSettingsUserControl_DPI1XY(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI1XY = (int)Value;
		}

		private object get_92_MouseSettingsUserControl_DPI2XY(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI2XY;
		}

		private void set_92_MouseSettingsUserControl_DPI2XY(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI2XY = (int)Value;
		}

		private object get_93_MouseSettingsUserControl_DPI3XY(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI3XY;
		}

		private void set_93_MouseSettingsUserControl_DPI3XY(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI3XY = (int)Value;
		}

		private object get_94_MouseSettingsUserControl_DPI4XY(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI4XY;
		}

		private void set_94_MouseSettingsUserControl_DPI4XY(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI4XY = (int)Value;
		}

		private object get_95_MouseSettingsUserControl_DPI5XY(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI5XY;
		}

		private void set_95_MouseSettingsUserControl_DPI5XY(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI5XY = (int)Value;
		}

		private object get_96_MouseSettingsUserControl_DPI1XYSliderEnabled(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI1XYSliderEnabled;
		}

		private object get_97_MouseSettingsUserControl_DPI2XYSliderEnabled(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI2XYSliderEnabled;
		}

		private object get_98_MouseSettingsUserControl_DPI3XYSliderEnabled(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI3XYSliderEnabled;
		}

		private object get_99_MouseSettingsUserControl_DPI4XYSliderEnabled(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI4XYSliderEnabled;
		}

		private object get_100_MouseSettingsUserControl_DPI5XYSliderEnabled(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI5XYSliderEnabled;
		}

		private object get_101_MouseSettingsUserControl_SeparateXYValues(object instance)
		{
			return ((MouseSettingsUserControl)instance).SeparateXYValues;
		}

		private void set_101_MouseSettingsUserControl_SeparateXYValues(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SeparateXYValues = (bool)Value;
		}

		private object get_102_MouseSettingsUserControl_DPI1X(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI1X;
		}

		private void set_102_MouseSettingsUserControl_DPI1X(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI1X = (int)Value;
		}

		private object get_103_MouseSettingsUserControl_DPI1Y(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI1Y;
		}

		private void set_103_MouseSettingsUserControl_DPI1Y(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI1Y = (int)Value;
		}

		private object get_104_MouseSettingsUserControl_DPIXYMAX(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPIXYMAX;
		}

		private object get_105_MouseSettingsUserControl_DPIXYMIN(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPIXYMIN;
		}

		private object get_106_MouseSettingsUserControl_DPI1_XYMAX(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI1_XYMAX;
		}

		private object get_107_MouseSettingsUserControl_DPI1_XYMIN(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI1_XYMIN;
		}

		private object get_108_MouseSettingsUserControl_DPI2X(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI2X;
		}

		private void set_108_MouseSettingsUserControl_DPI2X(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI2X = (int)Value;
		}

		private object get_109_MouseSettingsUserControl_DPI2Y(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI2Y;
		}

		private void set_109_MouseSettingsUserControl_DPI2Y(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI2Y = (int)Value;
		}

		private object get_110_MouseSettingsUserControl_DPI3X(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI3X;
		}

		private void set_110_MouseSettingsUserControl_DPI3X(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI3X = (int)Value;
		}

		private object get_111_MouseSettingsUserControl_DPI3Y(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI3Y;
		}

		private void set_111_MouseSettingsUserControl_DPI3Y(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI3Y = (int)Value;
		}

		private object get_112_MouseSettingsUserControl_DPI4X(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI4X;
		}

		private void set_112_MouseSettingsUserControl_DPI4X(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI4X = (int)Value;
		}

		private object get_113_MouseSettingsUserControl_DPI4Y(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI4Y;
		}

		private void set_113_MouseSettingsUserControl_DPI4Y(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI4Y = (int)Value;
		}

		private object get_114_MouseSettingsUserControl_DPI5X(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI5X;
		}

		private void set_114_MouseSettingsUserControl_DPI5X(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI5X = (int)Value;
		}

		private object get_115_MouseSettingsUserControl_DPI5Y(object instance)
		{
			return ((MouseSettingsUserControl)instance).DPI5Y;
		}

		private void set_115_MouseSettingsUserControl_DPI5Y(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).DPI5Y = (int)Value;
		}

		private object get_116_MouseSettingsUserControl_CurrentFirmwareVersion(object instance)
		{
			return ((MouseSettingsUserControl)instance).CurrentFirmwareVersion;
		}

		private void set_116_MouseSettingsUserControl_CurrentFirmwareVersion(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).CurrentFirmwareVersion = (string)Value;
		}

		private object get_117_MouseSettingsUserControl_NewFirmwareVersion(object instance)
		{
			return ((MouseSettingsUserControl)instance).NewFirmwareVersion;
		}

		private void set_117_MouseSettingsUserControl_NewFirmwareVersion(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).NewFirmwareVersion = (string)Value;
		}

		private object get_118_MouseSettingsUserControl_IsNewFirmwareVersionAvailable(object instance)
		{
			return ((MouseSettingsUserControl)instance).IsNewFirmwareVersionAvailable;
		}

		private void set_118_MouseSettingsUserControl_IsNewFirmwareVersionAvailable(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).IsNewFirmwareVersionAvailable = (bool)Value;
		}

		private object get_119_MouseSettingsUserControl_BatteryLevel(object instance)
		{
			return ((MouseSettingsUserControl)instance).BatteryLevel;
		}

		private void set_119_MouseSettingsUserControl_BatteryLevel(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).BatteryLevel = (int)Value;
		}

		private object get_120_MouseSettingsUserControl_BatteryState(object instance)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((MouseSettingsUserControl)instance).BatteryState;
		}

		private void set_120_MouseSettingsUserControl_BatteryState(object instance, object Value)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			((MouseSettingsUserControl)instance).BatteryState = (BatteryStates)Value;
		}

		private object get_121_MouseSettingsUserControl_IsWireless(object instance)
		{
			return ((MouseSettingsUserControl)instance).IsWireless;
		}

		private void set_121_MouseSettingsUserControl_IsWireless(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).IsWireless = (bool)Value;
		}

		private object get_122_MouseSettingsUserControl_IsBatteryCharging(object instance)
		{
			return ((MouseSettingsUserControl)instance).IsBatteryCharging;
		}

		private void set_122_MouseSettingsUserControl_IsBatteryCharging(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).IsBatteryCharging = (bool)Value;
		}

		private object get_123_MouseSettingsUserControl_CurrentWirelessDeviceFirmwareVersion(object instance)
		{
			return ((MouseSettingsUserControl)instance).CurrentWirelessDeviceFirmwareVersion;
		}

		private void set_123_MouseSettingsUserControl_CurrentWirelessDeviceFirmwareVersion(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).CurrentWirelessDeviceFirmwareVersion = (string)Value;
		}

		private object get_124_MouseSettingsUserControl_NewWirelessDeviceFirmwareVersion(object instance)
		{
			return ((MouseSettingsUserControl)instance).NewWirelessDeviceFirmwareVersion;
		}

		private void set_124_MouseSettingsUserControl_NewWirelessDeviceFirmwareVersion(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).NewWirelessDeviceFirmwareVersion = (string)Value;
		}

		private object get_125_MouseSettingsUserControl_IsNewWirelessDeviceFirmwareVersionAvailable(object instance)
		{
			return ((MouseSettingsUserControl)instance).IsNewWirelessDeviceFirmwareVersionAvailable;
		}

		private void set_125_MouseSettingsUserControl_IsNewWirelessDeviceFirmwareVersionAvailable(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).IsNewWirelessDeviceFirmwareVersionAvailable = (bool)Value;
		}

		private object get_126_MouseSettingsUserControl_MotionDetectModeStatus(object instance)
		{
			return ((MouseSettingsUserControl)instance).MotionDetectModeStatus;
		}

		private void set_126_MouseSettingsUserControl_MotionDetectModeStatus(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).MotionDetectModeStatus = (bool)Value;
		}

		private object get_127_MouseSettingsUserControl_EnableLightingPowerSaving(object instance)
		{
			return ((MouseSettingsUserControl)instance).EnableLightingPowerSaving;
		}

		private void set_127_MouseSettingsUserControl_EnableLightingPowerSaving(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).EnableLightingPowerSaving = (bool)Value;
		}

		private object get_128_MouseSettingsUserControl_EnduranceModeThreshold(object instance)
		{
			return ((MouseSettingsUserControl)instance).EnduranceModeThreshold;
		}

		private void set_128_MouseSettingsUserControl_EnduranceModeThreshold(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).EnduranceModeThreshold = (int)Value;
		}

		private object get_129_MouseSettingsUserControl_EnduranceModeStatus(object instance)
		{
			return ((MouseSettingsUserControl)instance).EnduranceModeStatus;
		}

		private void set_129_MouseSettingsUserControl_EnduranceModeStatus(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).EnduranceModeStatus = (bool)Value;
		}

		private object get_130_MouseSettingsUserControl_EnduranceAndPowerSavingVisible(object instance)
		{
			return ((MouseSettingsUserControl)instance).EnduranceAndPowerSavingVisible;
		}

		private void set_130_MouseSettingsUserControl_EnduranceAndPowerSavingVisible(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).EnduranceAndPowerSavingVisible = (bool)Value;
		}

		private object get_131_MouseSettingsUserControl_SupportFirmwareUpdateWireless(object instance)
		{
			return ((MouseSettingsUserControl)instance).SupportFirmwareUpdateWireless;
		}

		private object get_132_MouseSettingsUserControl_EnableAutoEnduranceMode(object instance)
		{
			return ((MouseSettingsUserControl)instance).EnableAutoEnduranceMode;
		}

		private void set_132_MouseSettingsUserControl_EnableAutoEnduranceMode(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).EnableAutoEnduranceMode = (bool)Value;
		}

		private object get_133_MouseSettingsUserControl_IsBatteryChargingQCMode(object instance)
		{
			return ((MouseSettingsUserControl)instance).IsBatteryChargingQCMode;
		}

		private void set_133_MouseSettingsUserControl_IsBatteryChargingQCMode(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).IsBatteryChargingQCMode = (bool)Value;
		}

		private object get_134_MouseSettingsUserControl_IsEnduranceModeON(object instance)
		{
			return ((MouseSettingsUserControl)instance).IsEnduranceModeON;
		}

		private void set_134_MouseSettingsUserControl_IsEnduranceModeON(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).IsEnduranceModeON = (bool)Value;
		}

		private object get_135_MouseSettingsUserControl_SleepModeTimer(object instance)
		{
			return ((MouseSettingsUserControl)instance).SleepModeTimer;
		}

		private void set_135_MouseSettingsUserControl_SleepModeTimer(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SleepModeTimer = (int)Value;
		}

		private object get_136_MouseSettingsUserControl_SleepModeWokeup(object instance)
		{
			return ((MouseSettingsUserControl)instance).SleepModeWokeup;
		}

		private void set_136_MouseSettingsUserControl_SleepModeWokeup(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).SleepModeWokeup = (bool)Value;
		}

		private object get_137_MouseSettingsUserControl_ButtonPress(object instance)
		{
			return ((MouseSettingsUserControl)instance).ButtonPress;
		}

		private void set_137_MouseSettingsUserControl_ButtonPress(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).ButtonPress = (bool)Value;
		}

		private object get_138_MouseSettingsUserControl_MouseMove(object instance)
		{
			return ((MouseSettingsUserControl)instance).MouseMove;
		}

		private void set_138_MouseSettingsUserControl_MouseMove(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).MouseMove = (bool)Value;
		}

		private object get_139_MouseSettingsUserControl_CombinedFWUpdatePreConditionHelper(object instance)
		{
			return ((MouseSettingsUserControl)instance).CombinedFWUpdatePreConditionHelper;
		}

		private void set_139_MouseSettingsUserControl_CombinedFWUpdatePreConditionHelper(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).CombinedFWUpdatePreConditionHelper = (CombinedFWUpdatePreConditionHelper)Value;
		}

		private object get_140_MouseSettingsUserControl_FWUpdateHelper(object instance)
		{
			return ((MouseSettingsUserControl)instance).FWUpdateHelper;
		}

		private void set_140_MouseSettingsUserControl_FWUpdateHelper(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).FWUpdateHelper = (FWUpdateHelper)Value;
		}

		private object get_141_MouseSettingsUserControl_IsFirmwareRequestedFromToast(object instance)
		{
			return ((MouseSettingsUserControl)instance).IsFirmwareRequestedFromToast;
		}

		private void set_141_MouseSettingsUserControl_IsFirmwareRequestedFromToast(object instance, object Value)
		{
			((MouseSettingsUserControl)instance).IsFirmwareRequestedFromToast = (bool)Value;
		}

		private object get_142_ProMouseDongle_0x2120_ModelUserControl_SwitchPrimaryButtons(object instance)
		{
			return ((ProMouseDongle_0x2120_ModelUserControl)instance).SwitchPrimaryButtons;
		}

		private void set_142_ProMouseDongle_0x2120_ModelUserControl_SwitchPrimaryButtons(object instance, object Value)
		{
			((ProMouseDongle_0x2120_ModelUserControl)instance).SwitchPrimaryButtons = (bool)Value;
		}

		private object get_143_ProMouseDongle_0x2120_ModelUserControl_BatteryBluetoothHelper(object instance)
		{
			return ((ProMouseDongle_0x2120_ModelUserControl)instance).BatteryBluetoothHelper;
		}

		private void set_143_ProMouseDongle_0x2120_ModelUserControl_BatteryBluetoothHelper(object instance, object Value)
		{
			((ProMouseDongle_0x2120_ModelUserControl)instance).BatteryBluetoothHelper = (IBatteryBluetoothHelper)Value;
		}

		private object get_144_Snow_0x4E9E_ModelUserControl_SwitchPrimaryButtons(object instance)
		{
			return ((Snow_0x4E9E_ModelUserControl)instance).SwitchPrimaryButtons;
		}

		private void set_144_Snow_0x4E9E_ModelUserControl_SwitchPrimaryButtons(object instance, object Value)
		{
			((Snow_0x4E9E_ModelUserControl)instance).SwitchPrimaryButtons = (bool)Value;
		}

		private object get_145_Tyrion_0x4e9f_ModelUserControl_BatteryBluetoothHelper(object instance)
		{
			return ((Tyrion_0x4e9f_ModelUserControl)instance).BatteryBluetoothHelper;
		}

		private void set_145_Tyrion_0x4e9f_ModelUserControl_BatteryBluetoothHelper(object instance, object Value)
		{
			((Tyrion_0x4e9f_ModelUserControl)instance).BatteryBluetoothHelper = (IBatteryBluetoothHelper)Value;
		}

		private object get_146_Tyrion_0x4e9f_ModelUserControl_SwitchPrimaryButtons(object instance)
		{
			return ((Tyrion_0x4e9f_ModelUserControl)instance).SwitchPrimaryButtons;
		}

		private void set_146_Tyrion_0x4e9f_ModelUserControl_SwitchPrimaryButtons(object instance, object Value)
		{
			((Tyrion_0x4e9f_ModelUserControl)instance).SwitchPrimaryButtons = (bool)Value;
		}

		private object get_147_TreeViewNode_Children(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TreeViewNode)instance).Children;
		}

		private object get_148_TreeViewNode_Content(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TreeViewNode)instance).Content;
		}

		private void set_148_TreeViewNode_Content(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TreeViewNode)instance).Content = Value;
		}

		private object get_149_TreeViewNode_Depth(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TreeViewNode)instance).Depth;
		}

		private object get_150_TreeViewNode_HasChildren(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TreeViewNode)instance).HasChildren;
		}

		private object get_151_TreeViewNode_HasUnrealizedChildren(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TreeViewNode)instance).HasUnrealizedChildren;
		}

		private void set_151_TreeViewNode_HasUnrealizedChildren(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TreeViewNode)instance).HasUnrealizedChildren = (bool)Value;
		}

		private object get_152_TreeViewNode_IsExpanded(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TreeViewNode)instance).IsExpanded;
		}

		private void set_152_TreeViewNode_IsExpanded(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TreeViewNode)instance).IsExpanded = (bool)Value;
		}

		private object get_153_TreeViewNode_Parent(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TreeViewNode)instance).Parent;
		}

		private IXamlMember CreateXamlMember(string longMemberName)
		{
			XamlMember xamlMember = null;
			switch (longMemberName)
			{
			case "FX.FEDevice.Resources.Localization.LocaleMarkupExtension.Key":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.FEDevice.Resources.Localization.LocaleMarkupExtension");
				xamlMember = new XamlMember(this, "Key", "String");
				xamlMember.Getter = get_0_LocaleMarkupExtension_Key;
				xamlMember.Setter = set_0_LocaleMarkupExtension_Key;
				break;
			case "FX.Mouse.AW320M_0x302A.AW320M_0x302A_ModelUserControl.SwitchPrimaryButtons":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.AW320M_0x302A.AW320M_0x302A_ModelUserControl");
				xamlMember = new XamlMember(this, "SwitchPrimaryButtons", "Boolean");
				xamlMember.Getter = get_1_AW320M_0x302A_ModelUserControl_SwitchPrimaryButtons;
				xamlMember.Setter = set_1_AW320M_0x302A_ModelUserControl_SwitchPrimaryButtons;
				break;
			case "FX.Mouse.AW620M_0x302D.AW620M_0x302D_ModelUserControl.SwitchPrimaryButtons":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.AW620M_0x302D.AW620M_0x302D_ModelUserControl");
				xamlMember = new XamlMember(this, "SwitchPrimaryButtons", "Boolean");
				xamlMember.Getter = get_2_AW620M_0x302D_ModelUserControl_SwitchPrimaryButtons;
				xamlMember.Setter = set_2_AW620M_0x302D_ModelUserControl_SwitchPrimaryButtons;
				break;
			case "FX.Mouse.AW620M_0x302D.AW620M_0x302D_ModelUserControl.BatteryBluetoothHelper":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.AW620M_0x302D.AW620M_0x302D_ModelUserControl");
				xamlMember = new XamlMember(this, "BatteryBluetoothHelper", "FX.FEDevice.Common.Interfaces.IBatteryBluetoothHelper");
				xamlMember.Getter = get_3_AW620M_0x302D_ModelUserControl_BatteryBluetoothHelper;
				xamlMember.Setter = set_3_AW620M_0x302D_ModelUserControl_BatteryBluetoothHelper;
				break;
			case "FX.Mouse.AW720M_0x3029.AW720M_0x3029_ModelUserControl.SwitchPrimaryButtons":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.AW720M_0x3029.AW720M_0x3029_ModelUserControl");
				xamlMember = new XamlMember(this, "SwitchPrimaryButtons", "Boolean");
				xamlMember.Getter = get_4_AW720M_0x3029_ModelUserControl_SwitchPrimaryButtons;
				xamlMember.Setter = set_4_AW720M_0x3029_ModelUserControl_SwitchPrimaryButtons;
				break;
			case "FX.Mouse.AW720M_0x3029.AW720M_0x3029_ModelUserControl.BatteryStatusFontSize":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.AW720M_0x3029.AW720M_0x3029_ModelUserControl");
				xamlMember = new XamlMember(this, "BatteryStatusFontSize", "String");
				xamlMember.Getter = get_5_AW720M_0x3029_ModelUserControl_BatteryStatusFontSize;
				xamlMember.Setter = set_5_AW720M_0x3029_ModelUserControl_BatteryStatusFontSize;
				break;
			case "FX.Mouse.AW720M_0x3029.AW720M_0x3029_ModelUserControl.BatteryBluetoothHelper":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.AW720M_0x3029.AW720M_0x3029_ModelUserControl");
				xamlMember = new XamlMember(this, "BatteryBluetoothHelper", "FX.FEDevice.Common.Interfaces.IBatteryBluetoothHelper");
				xamlMember.Getter = get_6_AW720M_0x3029_ModelUserControl_BatteryBluetoothHelper;
				xamlMember.Setter = set_6_AW720M_0x3029_ModelUserControl_BatteryBluetoothHelper;
				break;
			case "FX.Mouse.GregorDongle_0x4ec0.GregorDongle_0x4ec0_ModelUserControl.SwitchPrimaryButtons":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.GregorDongle_0x4ec0.GregorDongle_0x4ec0_ModelUserControl");
				xamlMember = new XamlMember(this, "SwitchPrimaryButtons", "Boolean");
				xamlMember.Getter = get_7_GregorDongle_0x4ec0_ModelUserControl_SwitchPrimaryButtons;
				xamlMember.Setter = set_7_GregorDongle_0x4ec0_ModelUserControl_SwitchPrimaryButtons;
				break;
			case "FX.Mouse.GregorDongle_0x4ec0.GregorDongle_0x4ec0_ModelUserControl.BatteryBluetoothHelper":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.GregorDongle_0x4ec0.GregorDongle_0x4ec0_ModelUserControl");
				xamlMember = new XamlMember(this, "BatteryBluetoothHelper", "FX.FEDevice.Common.Interfaces.IBatteryBluetoothHelper");
				xamlMember.Getter = get_8_GregorDongle_0x4ec0_ModelUserControl_BatteryBluetoothHelper;
				xamlMember.Setter = set_8_GregorDongle_0x4ec0_ModelUserControl_BatteryBluetoothHelper;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.TabItems":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "TabItems", "System.Collections.Generic.IList`1<Object>");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_9_TabView_TabItems;
				xamlMember.SetIsReadOnly();
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.AddTabButtonCommand":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "AddTabButtonCommand", "System.Windows.Input.ICommand");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_10_TabView_AddTabButtonCommand;
				xamlMember.Setter = set_10_TabView_AddTabButtonCommand;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.AddTabButtonCommandParameter":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "AddTabButtonCommandParameter", "Object");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_11_TabView_AddTabButtonCommandParameter;
				xamlMember.Setter = set_11_TabView_AddTabButtonCommandParameter;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.AllowDropTabs":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "AllowDropTabs", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_12_TabView_AllowDropTabs;
				xamlMember.Setter = set_12_TabView_AllowDropTabs;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.CanDragTabs":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "CanDragTabs", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_13_TabView_CanDragTabs;
				xamlMember.Setter = set_13_TabView_CanDragTabs;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.CanReorderTabs":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "CanReorderTabs", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_14_TabView_CanReorderTabs;
				xamlMember.Setter = set_14_TabView_CanReorderTabs;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.CanTearOutTabs":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "CanTearOutTabs", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_15_TabView_CanTearOutTabs;
				xamlMember.Setter = set_15_TabView_CanTearOutTabs;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.CloseButtonOverlayMode":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "CloseButtonOverlayMode", "Microsoft.UI.Xaml.Controls.TabViewCloseButtonOverlayMode");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_16_TabView_CloseButtonOverlayMode;
				xamlMember.Setter = set_16_TabView_CloseButtonOverlayMode;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.IsAddTabButtonVisible":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "IsAddTabButtonVisible", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_17_TabView_IsAddTabButtonVisible;
				xamlMember.Setter = set_17_TabView_IsAddTabButtonVisible;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.SelectedIndex":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "SelectedIndex", "Int32");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_18_TabView_SelectedIndex;
				xamlMember.Setter = set_18_TabView_SelectedIndex;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.SelectedItem":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "SelectedItem", "Object");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_19_TabView_SelectedItem;
				xamlMember.Setter = set_19_TabView_SelectedItem;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.TabItemTemplate":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "TabItemTemplate", "Microsoft.UI.Xaml.DataTemplate");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_20_TabView_TabItemTemplate;
				xamlMember.Setter = set_20_TabView_TabItemTemplate;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.TabItemTemplateSelector":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "TabItemTemplateSelector", "Microsoft.UI.Xaml.Controls.DataTemplateSelector");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_21_TabView_TabItemTemplateSelector;
				xamlMember.Setter = set_21_TabView_TabItemTemplateSelector;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.TabItemsSource":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "TabItemsSource", "Object");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_22_TabView_TabItemsSource;
				xamlMember.Setter = set_22_TabView_TabItemsSource;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.TabStripFooter":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "TabStripFooter", "Object");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_23_TabView_TabStripFooter;
				xamlMember.Setter = set_23_TabView_TabStripFooter;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.TabStripFooterTemplate":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "TabStripFooterTemplate", "Microsoft.UI.Xaml.DataTemplate");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_24_TabView_TabStripFooterTemplate;
				xamlMember.Setter = set_24_TabView_TabStripFooterTemplate;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.TabStripHeader":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "TabStripHeader", "Object");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_25_TabView_TabStripHeader;
				xamlMember.Setter = set_25_TabView_TabStripHeader;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.TabStripHeaderTemplate":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "TabStripHeaderTemplate", "Microsoft.UI.Xaml.DataTemplate");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_26_TabView_TabStripHeaderTemplate;
				xamlMember.Setter = set_26_TabView_TabStripHeaderTemplate;
				break;
			case "Microsoft.UI.Xaml.Controls.TabView.TabWidthMode":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabView");
				xamlMember = new XamlMember(this, "TabWidthMode", "Microsoft.UI.Xaml.Controls.TabViewWidthMode");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_27_TabView_TabWidthMode;
				xamlMember.Setter = set_27_TabView_TabWidthMode;
				break;
			case "Microsoft.UI.Xaml.Controls.TabViewItem.Header":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabViewItem");
				xamlMember = new XamlMember(this, "Header", "Object");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_28_TabViewItem_Header;
				xamlMember.Setter = set_28_TabViewItem_Header;
				break;
			case "Microsoft.UI.Xaml.Controls.TabViewItem.HeaderTemplate":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabViewItem");
				xamlMember = new XamlMember(this, "HeaderTemplate", "Microsoft.UI.Xaml.DataTemplate");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_29_TabViewItem_HeaderTemplate;
				xamlMember.Setter = set_29_TabViewItem_HeaderTemplate;
				break;
			case "Microsoft.UI.Xaml.Controls.TabViewItem.IconSource":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabViewItem");
				xamlMember = new XamlMember(this, "IconSource", "Microsoft.UI.Xaml.Controls.IconSource");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_30_TabViewItem_IconSource;
				xamlMember.Setter = set_30_TabViewItem_IconSource;
				break;
			case "Microsoft.UI.Xaml.Controls.TabViewItem.IsClosable":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabViewItem");
				xamlMember = new XamlMember(this, "IsClosable", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_31_TabViewItem_IsClosable;
				xamlMember.Setter = set_31_TabViewItem_IsClosable;
				break;
			case "Microsoft.UI.Xaml.Controls.TabViewItem.TabViewTemplateSettings":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TabViewItem");
				xamlMember = new XamlMember(this, "TabViewTemplateSettings", "Microsoft.UI.Xaml.Controls.TabViewItemTemplateSettings");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_32_TabViewItem_TabViewTemplateSettings;
				xamlMember.SetIsReadOnly();
				break;
			case "Microsoft.UI.Xaml.Controls.ProgressBar.IsIndeterminate":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
				xamlMember = new XamlMember(this, "IsIndeterminate", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_33_ProgressBar_IsIndeterminate;
				xamlMember.Setter = set_33_ProgressBar_IsIndeterminate;
				break;
			case "Microsoft.UI.Xaml.Controls.ProgressBar.ShowError":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
				xamlMember = new XamlMember(this, "ShowError", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_34_ProgressBar_ShowError;
				xamlMember.Setter = set_34_ProgressBar_ShowError;
				break;
			case "Microsoft.UI.Xaml.Controls.ProgressBar.ShowPaused":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
				xamlMember = new XamlMember(this, "ShowPaused", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_35_ProgressBar_ShowPaused;
				xamlMember.Setter = set_35_ProgressBar_ShowPaused;
				break;
			case "Microsoft.UI.Xaml.Controls.ProgressBar.TemplateSettings":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
				xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.ProgressBarTemplateSettings");
				xamlMember.Getter = get_36_ProgressBar_TemplateSettings;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.RelayCommandRefreshCombinedFwUpdatePreconditions":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "RelayCommandRefreshCombinedFwUpdatePreconditions", "System.Windows.Input.ICommand");
				xamlMember.Getter = get_37_MouseSettingsUserControl_RelayCommandRefreshCombinedFwUpdatePreconditions;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.IsSystemThemeEditing":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "IsSystemThemeEditing", "Boolean");
				xamlMember.Getter = get_38_MouseSettingsUserControl_IsSystemThemeEditing;
				xamlMember.Setter = set_38_MouseSettingsUserControl_IsSystemThemeEditing;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DisableWindowsOSSettings":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DisableWindowsOSSettings", "Boolean");
				xamlMember.Getter = get_39_MouseSettingsUserControl_DisableWindowsOSSettings;
				xamlMember.Setter = set_39_MouseSettingsUserControl_DisableWindowsOSSettings;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.IsBlackhandMouse":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "IsBlackhandMouse", "Boolean");
				xamlMember.Getter = get_40_MouseSettingsUserControl_IsBlackhandMouse;
				xamlMember.Setter = set_40_MouseSettingsUserControl_IsBlackhandMouse;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SupportSurfaceCalib":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SupportSurfaceCalib", "Boolean");
				xamlMember.Getter = get_41_MouseSettingsUserControl_SupportSurfaceCalib;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.LODComboBoxEnabled":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "LODComboBoxEnabled", "Boolean");
				xamlMember.Getter = get_42_MouseSettingsUserControl_LODComboBoxEnabled;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.LODComboBoxVisible":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "LODComboBoxVisible", "Boolean");
				xamlMember.Getter = get_43_MouseSettingsUserControl_LODComboBoxVisible;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.FiveLevelsOfDPIVisible":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "FiveLevelsOfDPIVisible", "Boolean");
				xamlMember.Getter = get_44_MouseSettingsUserControl_FiveLevelsOfDPIVisible;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPIEnableCheckBoxEnabled":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPIEnableCheckBoxEnabled", "Boolean");
				xamlMember.Getter = get_45_MouseSettingsUserControl_DPIEnableCheckBoxEnabled;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SupportAutoManSurfaceCalib":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SupportAutoManSurfaceCalib", "Boolean");
				xamlMember.Getter = get_46_MouseSettingsUserControl_SupportAutoManSurfaceCalib;
				xamlMember.Setter = set_46_MouseSettingsUserControl_SupportAutoManSurfaceCalib;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SupportSingleButtonSurfaceCalib":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SupportSingleButtonSurfaceCalib", "Boolean");
				xamlMember.Getter = get_47_MouseSettingsUserControl_SupportSingleButtonSurfaceCalib;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.PollingRateDelay":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "PollingRateDelay", "Boolean");
				xamlMember.Getter = get_48_MouseSettingsUserControl_PollingRateDelay;
				xamlMember.Setter = set_48_MouseSettingsUserControl_PollingRateDelay;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.PollingRateDelayValues":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "PollingRateDelayValues", "System.Collections.ObjectModel.ObservableCollection`1<Int32>");
				xamlMember.Getter = get_49_MouseSettingsUserControl_PollingRateDelayValues;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.PollingRateDelaySelectedIndex":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "PollingRateDelaySelectedIndex", "Int32");
				xamlMember.Getter = get_50_MouseSettingsUserControl_PollingRateDelaySelectedIndex;
				xamlMember.Setter = set_50_MouseSettingsUserControl_PollingRateDelaySelectedIndex;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.LODValues":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "LODValues", "System.Collections.ObjectModel.ObservableCollection`1<String>");
				xamlMember.Getter = get_51_MouseSettingsUserControl_LODValues;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.ReportRate1Values":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "ReportRate1Values", "System.Collections.ObjectModel.ObservableCollection`1<FX.FEDevice.Common.Model.ReportRate>");
				xamlMember.Getter = get_52_MouseSettingsUserControl_ReportRate1Values;
				xamlMember.Setter = set_52_MouseSettingsUserControl_ReportRate1Values;
				break;
			case "FX.FEDevice.Common.Model.ReportRate.ReportRateIndex":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.FEDevice.Common.Model.ReportRate");
				xamlMember = new XamlMember(this, "ReportRateIndex", "Int32");
				xamlMember.Getter = get_53_ReportRate_ReportRateIndex;
				xamlMember.Setter = set_53_ReportRate_ReportRateIndex;
				break;
			case "FX.FEDevice.Common.Model.ReportRate.ReportRateValue":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.FEDevice.Common.Model.ReportRate");
				xamlMember = new XamlMember(this, "ReportRateValue", "String");
				xamlMember.Getter = get_54_ReportRate_ReportRateValue;
				xamlMember.Setter = set_54_ReportRate_ReportRateValue;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.ReportRate2Values":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "ReportRate2Values", "System.Collections.ObjectModel.ObservableCollection`1<FX.FEDevice.Common.Model.ReportRate>");
				xamlMember.Getter = get_55_MouseSettingsUserControl_ReportRate2Values;
				xamlMember.Setter = set_55_MouseSettingsUserControl_ReportRate2Values;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.ReportRate3Values":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "ReportRate3Values", "System.Collections.ObjectModel.ObservableCollection`1<FX.FEDevice.Common.Model.ReportRate>");
				xamlMember.Getter = get_56_MouseSettingsUserControl_ReportRate3Values;
				xamlMember.Setter = set_56_MouseSettingsUserControl_ReportRate3Values;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.ReportRate4Values":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "ReportRate4Values", "System.Collections.ObjectModel.ObservableCollection`1<FX.FEDevice.Common.Model.ReportRate>");
				xamlMember.Getter = get_57_MouseSettingsUserControl_ReportRate4Values;
				xamlMember.Setter = set_57_MouseSettingsUserControl_ReportRate4Values;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.ReportRate5Values":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "ReportRate5Values", "System.Collections.ObjectModel.ObservableCollection`1<FX.FEDevice.Common.Model.ReportRate>");
				xamlMember.Getter = get_58_MouseSettingsUserControl_ReportRate5Values;
				xamlMember.Setter = set_58_MouseSettingsUserControl_ReportRate5Values;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.ReportRate1RFValues":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "ReportRate1RFValues", "System.Collections.ObjectModel.ObservableCollection`1<FX.FEDevice.Common.Model.ReportRate>");
				xamlMember.Getter = get_59_MouseSettingsUserControl_ReportRate1RFValues;
				xamlMember.Setter = set_59_MouseSettingsUserControl_ReportRate1RFValues;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.ReportRate2RFValues":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "ReportRate2RFValues", "System.Collections.ObjectModel.ObservableCollection`1<FX.FEDevice.Common.Model.ReportRate>");
				xamlMember.Getter = get_60_MouseSettingsUserControl_ReportRate2RFValues;
				xamlMember.Setter = set_60_MouseSettingsUserControl_ReportRate2RFValues;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.ReportRate3RFValues":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "ReportRate3RFValues", "System.Collections.ObjectModel.ObservableCollection`1<FX.FEDevice.Common.Model.ReportRate>");
				xamlMember.Getter = get_61_MouseSettingsUserControl_ReportRate3RFValues;
				xamlMember.Setter = set_61_MouseSettingsUserControl_ReportRate3RFValues;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.ReportRate4RFValues":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "ReportRate4RFValues", "System.Collections.ObjectModel.ObservableCollection`1<FX.FEDevice.Common.Model.ReportRate>");
				xamlMember.Getter = get_62_MouseSettingsUserControl_ReportRate4RFValues;
				xamlMember.Setter = set_62_MouseSettingsUserControl_ReportRate4RFValues;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.ReportRate5RFValues":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "ReportRate5RFValues", "System.Collections.ObjectModel.ObservableCollection`1<FX.FEDevice.Common.Model.ReportRate>");
				xamlMember.Getter = get_63_MouseSettingsUserControl_ReportRate5RFValues;
				xamlMember.Setter = set_63_MouseSettingsUserControl_ReportRate5RFValues;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SwitchPrimaryBtnsSettingsVisible":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SwitchPrimaryBtnsSettingsVisible", "Boolean");
				xamlMember.Getter = get_64_MouseSettingsUserControl_SwitchPrimaryBtnsSettingsVisible;
				xamlMember.Setter = set_64_MouseSettingsUserControl_SwitchPrimaryBtnsSettingsVisible;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.LODSliderVisible":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "LODSliderVisible", "Boolean");
				xamlMember.Getter = get_65_MouseSettingsUserControl_LODSliderVisible;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.EnableMouseAcceleration":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "EnableMouseAcceleration", "Boolean");
				xamlMember.Getter = get_66_MouseSettingsUserControl_EnableMouseAcceleration;
				xamlMember.Setter = set_66_MouseSettingsUserControl_EnableMouseAcceleration;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SwitchButtons":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SwitchButtons", "Boolean");
				xamlMember.Getter = get_67_MouseSettingsUserControl_SwitchButtons;
				xamlMember.Setter = set_67_MouseSettingsUserControl_SwitchButtons;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SleepTimer":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SleepTimer", "Boolean");
				xamlMember.Getter = get_68_MouseSettingsUserControl_SleepTimer;
				xamlMember.Setter = set_68_MouseSettingsUserControl_SleepTimer;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SleepTimerValues":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SleepTimerValues", "System.Collections.ObjectModel.ObservableCollection`1<String>");
				xamlMember.Getter = get_69_MouseSettingsUserControl_SleepTimerValues;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SleepTimerSelectedIndex":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SleepTimerSelectedIndex", "Int32");
				xamlMember.Getter = get_70_MouseSettingsUserControl_SleepTimerSelectedIndex;
				xamlMember.Setter = set_70_MouseSettingsUserControl_SleepTimerSelectedIndex;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.Tilt":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "Tilt", "Int32");
				xamlMember.Getter = get_71_MouseSettingsUserControl_Tilt;
				xamlMember.Setter = set_71_MouseSettingsUserControl_Tilt;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DoubleClick":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DoubleClick", "Int32");
				xamlMember.Getter = get_72_MouseSettingsUserControl_DoubleClick;
				xamlMember.Setter = set_72_MouseSettingsUserControl_DoubleClick;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.LOD":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "LOD", "Int32");
				xamlMember.Getter = get_73_MouseSettingsUserControl_LOD;
				xamlMember.Setter = set_73_MouseSettingsUserControl_LOD;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.LODSelectedIndex":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "LODSelectedIndex", "Int32");
				xamlMember.Getter = get_74_MouseSettingsUserControl_LODSelectedIndex;
				xamlMember.Setter = set_74_MouseSettingsUserControl_LODSelectedIndex;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SelectedIndex1ReportRate":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SelectedIndex1ReportRate", "FX.FEDevice.Common.Model.ReportRate");
				xamlMember.Getter = get_75_MouseSettingsUserControl_SelectedIndex1ReportRate;
				xamlMember.Setter = set_75_MouseSettingsUserControl_SelectedIndex1ReportRate;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SelectedIndex2ReportRate":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SelectedIndex2ReportRate", "FX.FEDevice.Common.Model.ReportRate");
				xamlMember.Getter = get_76_MouseSettingsUserControl_SelectedIndex2ReportRate;
				xamlMember.Setter = set_76_MouseSettingsUserControl_SelectedIndex2ReportRate;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SelectedIndex3ReportRate":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SelectedIndex3ReportRate", "FX.FEDevice.Common.Model.ReportRate");
				xamlMember.Getter = get_77_MouseSettingsUserControl_SelectedIndex3ReportRate;
				xamlMember.Setter = set_77_MouseSettingsUserControl_SelectedIndex3ReportRate;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SelectedIndex4ReportRate":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SelectedIndex4ReportRate", "FX.FEDevice.Common.Model.ReportRate");
				xamlMember.Getter = get_78_MouseSettingsUserControl_SelectedIndex4ReportRate;
				xamlMember.Setter = set_78_MouseSettingsUserControl_SelectedIndex4ReportRate;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SelectedIndex5ReportRate":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SelectedIndex5ReportRate", "FX.FEDevice.Common.Model.ReportRate");
				xamlMember.Getter = get_79_MouseSettingsUserControl_SelectedIndex5ReportRate;
				xamlMember.Setter = set_79_MouseSettingsUserControl_SelectedIndex5ReportRate;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SelectedIndex1RFReportRate":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SelectedIndex1RFReportRate", "FX.FEDevice.Common.Model.ReportRate");
				xamlMember.Getter = get_80_MouseSettingsUserControl_SelectedIndex1RFReportRate;
				xamlMember.Setter = set_80_MouseSettingsUserControl_SelectedIndex1RFReportRate;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SelectedIndex2RFReportRate":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SelectedIndex2RFReportRate", "FX.FEDevice.Common.Model.ReportRate");
				xamlMember.Getter = get_81_MouseSettingsUserControl_SelectedIndex2RFReportRate;
				xamlMember.Setter = set_81_MouseSettingsUserControl_SelectedIndex2RFReportRate;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SelectedIndex3RFReportRate":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SelectedIndex3RFReportRate", "FX.FEDevice.Common.Model.ReportRate");
				xamlMember.Getter = get_82_MouseSettingsUserControl_SelectedIndex3RFReportRate;
				xamlMember.Setter = set_82_MouseSettingsUserControl_SelectedIndex3RFReportRate;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SelectedIndex4RFReportRate":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SelectedIndex4RFReportRate", "FX.FEDevice.Common.Model.ReportRate");
				xamlMember.Getter = get_83_MouseSettingsUserControl_SelectedIndex4RFReportRate;
				xamlMember.Setter = set_83_MouseSettingsUserControl_SelectedIndex4RFReportRate;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SelectedIndex5RFReportRate":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SelectedIndex5RFReportRate", "FX.FEDevice.Common.Model.ReportRate");
				xamlMember.Getter = get_84_MouseSettingsUserControl_SelectedIndex5RFReportRate;
				xamlMember.Setter = set_84_MouseSettingsUserControl_SelectedIndex5RFReportRate;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.Scroll":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "Scroll", "Int32");
				xamlMember.Getter = get_85_MouseSettingsUserControl_Scroll;
				xamlMember.Setter = set_85_MouseSettingsUserControl_Scroll;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI1":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI1", "Boolean");
				xamlMember.Getter = get_86_MouseSettingsUserControl_DPI1;
				xamlMember.Setter = set_86_MouseSettingsUserControl_DPI1;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI2":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI2", "Boolean");
				xamlMember.Getter = get_87_MouseSettingsUserControl_DPI2;
				xamlMember.Setter = set_87_MouseSettingsUserControl_DPI2;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI3":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI3", "Boolean");
				xamlMember.Getter = get_88_MouseSettingsUserControl_DPI3;
				xamlMember.Setter = set_88_MouseSettingsUserControl_DPI3;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI4":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI4", "Boolean");
				xamlMember.Getter = get_89_MouseSettingsUserControl_DPI4;
				xamlMember.Setter = set_89_MouseSettingsUserControl_DPI4;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI5":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI5", "Boolean");
				xamlMember.Getter = get_90_MouseSettingsUserControl_DPI5;
				xamlMember.Setter = set_90_MouseSettingsUserControl_DPI5;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI1XY":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI1XY", "Int32");
				xamlMember.Getter = get_91_MouseSettingsUserControl_DPI1XY;
				xamlMember.Setter = set_91_MouseSettingsUserControl_DPI1XY;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI2XY":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI2XY", "Int32");
				xamlMember.Getter = get_92_MouseSettingsUserControl_DPI2XY;
				xamlMember.Setter = set_92_MouseSettingsUserControl_DPI2XY;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI3XY":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI3XY", "Int32");
				xamlMember.Getter = get_93_MouseSettingsUserControl_DPI3XY;
				xamlMember.Setter = set_93_MouseSettingsUserControl_DPI3XY;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI4XY":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI4XY", "Int32");
				xamlMember.Getter = get_94_MouseSettingsUserControl_DPI4XY;
				xamlMember.Setter = set_94_MouseSettingsUserControl_DPI4XY;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI5XY":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI5XY", "Int32");
				xamlMember.Getter = get_95_MouseSettingsUserControl_DPI5XY;
				xamlMember.Setter = set_95_MouseSettingsUserControl_DPI5XY;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI1XYSliderEnabled":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI1XYSliderEnabled", "Boolean");
				xamlMember.Getter = get_96_MouseSettingsUserControl_DPI1XYSliderEnabled;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI2XYSliderEnabled":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI2XYSliderEnabled", "Boolean");
				xamlMember.Getter = get_97_MouseSettingsUserControl_DPI2XYSliderEnabled;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI3XYSliderEnabled":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI3XYSliderEnabled", "Boolean");
				xamlMember.Getter = get_98_MouseSettingsUserControl_DPI3XYSliderEnabled;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI4XYSliderEnabled":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI4XYSliderEnabled", "Boolean");
				xamlMember.Getter = get_99_MouseSettingsUserControl_DPI4XYSliderEnabled;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI5XYSliderEnabled":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI5XYSliderEnabled", "Boolean");
				xamlMember.Getter = get_100_MouseSettingsUserControl_DPI5XYSliderEnabled;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SeparateXYValues":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SeparateXYValues", "Boolean");
				xamlMember.Getter = get_101_MouseSettingsUserControl_SeparateXYValues;
				xamlMember.Setter = set_101_MouseSettingsUserControl_SeparateXYValues;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI1X":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI1X", "Int32");
				xamlMember.Getter = get_102_MouseSettingsUserControl_DPI1X;
				xamlMember.Setter = set_102_MouseSettingsUserControl_DPI1X;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI1Y":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI1Y", "Int32");
				xamlMember.Getter = get_103_MouseSettingsUserControl_DPI1Y;
				xamlMember.Setter = set_103_MouseSettingsUserControl_DPI1Y;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPIXYMAX":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPIXYMAX", "Int32");
				xamlMember.Getter = get_104_MouseSettingsUserControl_DPIXYMAX;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPIXYMIN":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPIXYMIN", "Int32");
				xamlMember.Getter = get_105_MouseSettingsUserControl_DPIXYMIN;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI1_XYMAX":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI1_XYMAX", "Int32");
				xamlMember.Getter = get_106_MouseSettingsUserControl_DPI1_XYMAX;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI1_XYMIN":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI1_XYMIN", "Int32");
				xamlMember.Getter = get_107_MouseSettingsUserControl_DPI1_XYMIN;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI2X":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI2X", "Int32");
				xamlMember.Getter = get_108_MouseSettingsUserControl_DPI2X;
				xamlMember.Setter = set_108_MouseSettingsUserControl_DPI2X;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI2Y":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI2Y", "Int32");
				xamlMember.Getter = get_109_MouseSettingsUserControl_DPI2Y;
				xamlMember.Setter = set_109_MouseSettingsUserControl_DPI2Y;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI3X":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI3X", "Int32");
				xamlMember.Getter = get_110_MouseSettingsUserControl_DPI3X;
				xamlMember.Setter = set_110_MouseSettingsUserControl_DPI3X;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI3Y":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI3Y", "Int32");
				xamlMember.Getter = get_111_MouseSettingsUserControl_DPI3Y;
				xamlMember.Setter = set_111_MouseSettingsUserControl_DPI3Y;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI4X":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI4X", "Int32");
				xamlMember.Getter = get_112_MouseSettingsUserControl_DPI4X;
				xamlMember.Setter = set_112_MouseSettingsUserControl_DPI4X;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI4Y":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI4Y", "Int32");
				xamlMember.Getter = get_113_MouseSettingsUserControl_DPI4Y;
				xamlMember.Setter = set_113_MouseSettingsUserControl_DPI4Y;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI5X":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI5X", "Int32");
				xamlMember.Getter = get_114_MouseSettingsUserControl_DPI5X;
				xamlMember.Setter = set_114_MouseSettingsUserControl_DPI5X;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.DPI5Y":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "DPI5Y", "Int32");
				xamlMember.Getter = get_115_MouseSettingsUserControl_DPI5Y;
				xamlMember.Setter = set_115_MouseSettingsUserControl_DPI5Y;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.CurrentFirmwareVersion":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "CurrentFirmwareVersion", "String");
				xamlMember.Getter = get_116_MouseSettingsUserControl_CurrentFirmwareVersion;
				xamlMember.Setter = set_116_MouseSettingsUserControl_CurrentFirmwareVersion;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.NewFirmwareVersion":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "NewFirmwareVersion", "String");
				xamlMember.Getter = get_117_MouseSettingsUserControl_NewFirmwareVersion;
				xamlMember.Setter = set_117_MouseSettingsUserControl_NewFirmwareVersion;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.IsNewFirmwareVersionAvailable":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "IsNewFirmwareVersionAvailable", "Boolean");
				xamlMember.Getter = get_118_MouseSettingsUserControl_IsNewFirmwareVersionAvailable;
				xamlMember.Setter = set_118_MouseSettingsUserControl_IsNewFirmwareVersionAvailable;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.BatteryLevel":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "BatteryLevel", "Int32");
				xamlMember.Getter = get_119_MouseSettingsUserControl_BatteryLevel;
				xamlMember.Setter = set_119_MouseSettingsUserControl_BatteryLevel;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.BatteryState":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "BatteryState", "FX.DCF.Plugin.Base.BatteryStates");
				xamlMember.Getter = get_120_MouseSettingsUserControl_BatteryState;
				xamlMember.Setter = set_120_MouseSettingsUserControl_BatteryState;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.IsWireless":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "IsWireless", "Boolean");
				xamlMember.Getter = get_121_MouseSettingsUserControl_IsWireless;
				xamlMember.Setter = set_121_MouseSettingsUserControl_IsWireless;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.IsBatteryCharging":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "IsBatteryCharging", "Boolean");
				xamlMember.Getter = get_122_MouseSettingsUserControl_IsBatteryCharging;
				xamlMember.Setter = set_122_MouseSettingsUserControl_IsBatteryCharging;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.CurrentWirelessDeviceFirmwareVersion":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "CurrentWirelessDeviceFirmwareVersion", "String");
				xamlMember.Getter = get_123_MouseSettingsUserControl_CurrentWirelessDeviceFirmwareVersion;
				xamlMember.Setter = set_123_MouseSettingsUserControl_CurrentWirelessDeviceFirmwareVersion;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.NewWirelessDeviceFirmwareVersion":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "NewWirelessDeviceFirmwareVersion", "String");
				xamlMember.Getter = get_124_MouseSettingsUserControl_NewWirelessDeviceFirmwareVersion;
				xamlMember.Setter = set_124_MouseSettingsUserControl_NewWirelessDeviceFirmwareVersion;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.IsNewWirelessDeviceFirmwareVersionAvailable":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "IsNewWirelessDeviceFirmwareVersionAvailable", "Boolean");
				xamlMember.Getter = get_125_MouseSettingsUserControl_IsNewWirelessDeviceFirmwareVersionAvailable;
				xamlMember.Setter = set_125_MouseSettingsUserControl_IsNewWirelessDeviceFirmwareVersionAvailable;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.MotionDetectModeStatus":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "MotionDetectModeStatus", "Boolean");
				xamlMember.Getter = get_126_MouseSettingsUserControl_MotionDetectModeStatus;
				xamlMember.Setter = set_126_MouseSettingsUserControl_MotionDetectModeStatus;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.EnableLightingPowerSaving":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "EnableLightingPowerSaving", "Boolean");
				xamlMember.Getter = get_127_MouseSettingsUserControl_EnableLightingPowerSaving;
				xamlMember.Setter = set_127_MouseSettingsUserControl_EnableLightingPowerSaving;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.EnduranceModeThreshold":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "EnduranceModeThreshold", "Int32");
				xamlMember.Getter = get_128_MouseSettingsUserControl_EnduranceModeThreshold;
				xamlMember.Setter = set_128_MouseSettingsUserControl_EnduranceModeThreshold;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.EnduranceModeStatus":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "EnduranceModeStatus", "Boolean");
				xamlMember.Getter = get_129_MouseSettingsUserControl_EnduranceModeStatus;
				xamlMember.Setter = set_129_MouseSettingsUserControl_EnduranceModeStatus;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.EnduranceAndPowerSavingVisible":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "EnduranceAndPowerSavingVisible", "Boolean");
				xamlMember.Getter = get_130_MouseSettingsUserControl_EnduranceAndPowerSavingVisible;
				xamlMember.Setter = set_130_MouseSettingsUserControl_EnduranceAndPowerSavingVisible;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SupportFirmwareUpdateWireless":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SupportFirmwareUpdateWireless", "Boolean");
				xamlMember.Getter = get_131_MouseSettingsUserControl_SupportFirmwareUpdateWireless;
				xamlMember.SetIsReadOnly();
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.EnableAutoEnduranceMode":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "EnableAutoEnduranceMode", "Boolean");
				xamlMember.Getter = get_132_MouseSettingsUserControl_EnableAutoEnduranceMode;
				xamlMember.Setter = set_132_MouseSettingsUserControl_EnableAutoEnduranceMode;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.IsBatteryChargingQCMode":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "IsBatteryChargingQCMode", "Boolean");
				xamlMember.Getter = get_133_MouseSettingsUserControl_IsBatteryChargingQCMode;
				xamlMember.Setter = set_133_MouseSettingsUserControl_IsBatteryChargingQCMode;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.IsEnduranceModeON":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "IsEnduranceModeON", "Boolean");
				xamlMember.Getter = get_134_MouseSettingsUserControl_IsEnduranceModeON;
				xamlMember.Setter = set_134_MouseSettingsUserControl_IsEnduranceModeON;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SleepModeTimer":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SleepModeTimer", "Int32");
				xamlMember.Getter = get_135_MouseSettingsUserControl_SleepModeTimer;
				xamlMember.Setter = set_135_MouseSettingsUserControl_SleepModeTimer;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.SleepModeWokeup":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "SleepModeWokeup", "Boolean");
				xamlMember.Getter = get_136_MouseSettingsUserControl_SleepModeWokeup;
				xamlMember.Setter = set_136_MouseSettingsUserControl_SleepModeWokeup;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.ButtonPress":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "ButtonPress", "Boolean");
				xamlMember.Getter = get_137_MouseSettingsUserControl_ButtonPress;
				xamlMember.Setter = set_137_MouseSettingsUserControl_ButtonPress;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.MouseMove":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "MouseMove", "Boolean");
				xamlMember.Getter = get_138_MouseSettingsUserControl_MouseMove;
				xamlMember.Setter = set_138_MouseSettingsUserControl_MouseMove;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.CombinedFWUpdatePreConditionHelper":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "CombinedFWUpdatePreConditionHelper", "FX.FEDevice.Common.Helper.CombinedFWUpdatePreConditionHelper");
				xamlMember.Getter = get_139_MouseSettingsUserControl_CombinedFWUpdatePreConditionHelper;
				xamlMember.Setter = set_139_MouseSettingsUserControl_CombinedFWUpdatePreConditionHelper;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.FWUpdateHelper":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "FWUpdateHelper", "FX.FEDevice.Common.Helper.FWUpdateHelper");
				xamlMember.Getter = get_140_MouseSettingsUserControl_FWUpdateHelper;
				xamlMember.Setter = set_140_MouseSettingsUserControl_FWUpdateHelper;
				break;
			case "FX.Mouse.Common.MouseSettingsUserControl.IsFirmwareRequestedFromToast":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Common.MouseSettingsUserControl");
				xamlMember = new XamlMember(this, "IsFirmwareRequestedFromToast", "Boolean");
				xamlMember.Getter = get_141_MouseSettingsUserControl_IsFirmwareRequestedFromToast;
				xamlMember.Setter = set_141_MouseSettingsUserControl_IsFirmwareRequestedFromToast;
				break;
			case "FX.Mouse.ProMouseDongle_0x2120.ProMouseDongle_0x2120_ModelUserControl.SwitchPrimaryButtons":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.ProMouseDongle_0x2120.ProMouseDongle_0x2120_ModelUserControl");
				xamlMember = new XamlMember(this, "SwitchPrimaryButtons", "Boolean");
				xamlMember.Getter = get_142_ProMouseDongle_0x2120_ModelUserControl_SwitchPrimaryButtons;
				xamlMember.Setter = set_142_ProMouseDongle_0x2120_ModelUserControl_SwitchPrimaryButtons;
				break;
			case "FX.Mouse.ProMouseDongle_0x2120.ProMouseDongle_0x2120_ModelUserControl.BatteryBluetoothHelper":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.ProMouseDongle_0x2120.ProMouseDongle_0x2120_ModelUserControl");
				xamlMember = new XamlMember(this, "BatteryBluetoothHelper", "FX.FEDevice.Common.Interfaces.IBatteryBluetoothHelper");
				xamlMember.Getter = get_143_ProMouseDongle_0x2120_ModelUserControl_BatteryBluetoothHelper;
				xamlMember.Setter = set_143_ProMouseDongle_0x2120_ModelUserControl_BatteryBluetoothHelper;
				break;
			case "FX.Mouse.Snow_0x4E9E.Snow_0x4E9E_ModelUserControl.SwitchPrimaryButtons":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Snow_0x4E9E.Snow_0x4E9E_ModelUserControl");
				xamlMember = new XamlMember(this, "SwitchPrimaryButtons", "Boolean");
				xamlMember.Getter = get_144_Snow_0x4E9E_ModelUserControl_SwitchPrimaryButtons;
				xamlMember.Setter = set_144_Snow_0x4E9E_ModelUserControl_SwitchPrimaryButtons;
				break;
			case "FX.Mouse.Tyrion_0x4E9F.Tyrion_0x4e9f_ModelUserControl.BatteryBluetoothHelper":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Tyrion_0x4E9F.Tyrion_0x4e9f_ModelUserControl");
				xamlMember = new XamlMember(this, "BatteryBluetoothHelper", "FX.FEDevice.Common.Interfaces.IBatteryBluetoothHelper");
				xamlMember.Getter = get_145_Tyrion_0x4e9f_ModelUserControl_BatteryBluetoothHelper;
				xamlMember.Setter = set_145_Tyrion_0x4e9f_ModelUserControl_BatteryBluetoothHelper;
				break;
			case "FX.Mouse.Tyrion_0x4E9F.Tyrion_0x4e9f_ModelUserControl.SwitchPrimaryButtons":
				_ = (XamlUserType)(object)GetXamlTypeByName("FX.Mouse.Tyrion_0x4E9F.Tyrion_0x4e9f_ModelUserControl");
				xamlMember = new XamlMember(this, "SwitchPrimaryButtons", "Boolean");
				xamlMember.Getter = get_146_Tyrion_0x4e9f_ModelUserControl_SwitchPrimaryButtons;
				xamlMember.Setter = set_146_Tyrion_0x4e9f_ModelUserControl_SwitchPrimaryButtons;
				break;
			case "Microsoft.UI.Xaml.Controls.TreeViewNode.Children":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember = new XamlMember(this, "Children", "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.TreeViewNode>");
				xamlMember.Getter = get_147_TreeViewNode_Children;
				xamlMember.SetIsReadOnly();
				break;
			case "Microsoft.UI.Xaml.Controls.TreeViewNode.Content":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember = new XamlMember(this, "Content", "Object");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_148_TreeViewNode_Content;
				xamlMember.Setter = set_148_TreeViewNode_Content;
				break;
			case "Microsoft.UI.Xaml.Controls.TreeViewNode.Depth":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember = new XamlMember(this, "Depth", "Int32");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_149_TreeViewNode_Depth;
				xamlMember.SetIsReadOnly();
				break;
			case "Microsoft.UI.Xaml.Controls.TreeViewNode.HasChildren":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember = new XamlMember(this, "HasChildren", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_150_TreeViewNode_HasChildren;
				xamlMember.SetIsReadOnly();
				break;
			case "Microsoft.UI.Xaml.Controls.TreeViewNode.HasUnrealizedChildren":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember = new XamlMember(this, "HasUnrealizedChildren", "Boolean");
				xamlMember.Getter = get_151_TreeViewNode_HasUnrealizedChildren;
				xamlMember.Setter = set_151_TreeViewNode_HasUnrealizedChildren;
				break;
			case "Microsoft.UI.Xaml.Controls.TreeViewNode.IsExpanded":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember = new XamlMember(this, "IsExpanded", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_152_TreeViewNode_IsExpanded;
				xamlMember.Setter = set_152_TreeViewNode_IsExpanded;
				break;
			case "Microsoft.UI.Xaml.Controls.TreeViewNode.Parent":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember = new XamlMember(this, "Parent", "Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember.Getter = get_153_TreeViewNode_Parent;
				xamlMember.SetIsReadOnly();
				break;
			}
			return (IXamlMember)(object)xamlMember;
		}
	}
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IXamlType")]
	[WinRTExposedType(typeof(FX_Mouse_FX_Mouse_XamlTypeInfo_XamlUserTypeWinRTTypeDetails))]
	internal class XamlSystemBaseType : IXamlType
	{
		private string _fullName;

		private Type _underlyingType;

		public string FullName => _fullName;

		public Type UnderlyingType => _underlyingType;

		public virtual IXamlType BaseType
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public virtual IXamlMember ContentProperty
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public virtual bool IsArray
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public virtual bool IsCollection
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public virtual bool IsConstructible
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public virtual bool IsDictionary
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public virtual bool IsMarkupExtension
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public virtual bool IsBindable
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public virtual bool IsReturnTypeStub
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public virtual bool IsLocalType
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public virtual IXamlType ItemType
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public virtual IXamlType KeyType
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public virtual IXamlType BoxedType
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public XamlSystemBaseType(string fullName, Type underlyingType)
		{
			_fullName = fullName;
			_underlyingType = underlyingType;
		}

		public virtual IXamlMember GetMember(string name)
		{
			throw new NotImplementedException();
		}

		public virtual object ActivateInstance()
		{
			throw new NotImplementedException();
		}

		public virtual void AddToMap(object instance, object key, object item)
		{
			throw new NotImplementedException();
		}

		public virtual void AddToVector(object instance, object item)
		{
			throw new NotImplementedException();
		}

		public virtual void RunInitializer()
		{
			throw new NotImplementedException();
		}

		public virtual object CreateFromString(string input)
		{
			throw new NotImplementedException();
		}
	}
	internal delegate object Activator();
	internal delegate void StaticInitializer();
	internal delegate void AddToCollection(object instance, object item);
	internal delegate void AddToDictionary(object instance, object key, object item);
	internal delegate object CreateFromStringMethod(string args);
	internal delegate object BoxInstanceMethod(object instance);
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IXamlType")]
	[WinRTExposedType(typeof(FX_Mouse_FX_Mouse_XamlTypeInfo_XamlUserTypeWinRTTypeDetails))]
	internal class XamlUserType : XamlSystemBaseType, IXamlType
	{
		private XamlTypeInfoProvider _provider;

		private IXamlType _baseType;

		private IXamlType _boxedType;

		private bool _isArray;

		private bool _isMarkupExtension;

		private bool _isBindable;

		private bool _isReturnTypeStub;

		private bool _isLocalType;

		private string _contentPropertyName;

		private string _itemTypeName;

		private string _keyTypeName;

		private Dictionary<string, string> _memberNames;

		private Dictionary<string, object> _enumValues;

		public override IXamlType BaseType => _baseType;

		public override bool IsArray => _isArray;

		public override bool IsCollection => CollectionAdd != null;

		public override bool IsConstructible => Activator != null;

		public override bool IsDictionary => DictionaryAdd != null;

		public override bool IsMarkupExtension => _isMarkupExtension;

		public override bool IsBindable => _isBindable;

		public override bool IsReturnTypeStub => _isReturnTypeStub;

		public override bool IsLocalType => _isLocalType;

		public override IXamlType BoxedType => _boxedType;

		public override IXamlMember ContentProperty => _provider.GetMemberByLongName(_contentPropertyName);

		public override IXamlType ItemType => _provider.GetXamlTypeByName(_itemTypeName);

		public override IXamlType KeyType => _provider.GetXamlTypeByName(_keyTypeName);

		public Activator Activator { get; set; }

		public StaticInitializer StaticInitializer { get; set; }

		public AddToCollection CollectionAdd { get; set; }

		public AddToDictionary DictionaryAdd { get; set; }

		public CreateFromStringMethod CreateFromStringMethod { get; set; }

		public BoxInstanceMethod BoxInstance { get; set; }

		public XamlUserType(XamlTypeInfoProvider provider, string fullName, Type fullType, IXamlType baseType)
			: base(fullName, fullType)
		{
			_provider = provider;
			_baseType = baseType;
		}

		public override IXamlMember GetMember(string name)
		{
			if (_memberNames == null)
			{
				return null;
			}
			if (_memberNames.TryGetValue(name, out var value))
			{
				return _provider.GetMemberByLongName(value);
			}
			return null;
		}

		public override object ActivateInstance()
		{
			return Activator();
		}

		public override void AddToMap(object instance, object key, object item)
		{
			DictionaryAdd(instance, key, item);
		}

		public override void AddToVector(object instance, object item)
		{
			CollectionAdd(instance, item);
		}

		public override void RunInitializer()
		{
			StaticInitializer();
		}

		public override object CreateFromString(string input)
		{
			if (BoxedType != null)
			{
				return BoxInstance(BoxedType.CreateFromString(input));
			}
			if (CreateFromStringMethod != null)
			{
				return CreateFromStringMethod(input);
			}
			if (_enumValues != null)
			{
				long num = 0L;
				string[] array = input.Split(',');
				foreach (string text in array)
				{
					long num2 = 0L;
					try
					{
						if (_enumValues.TryGetValue(text.Trim(), out var value))
						{
							num2 = Convert.ToInt64(value);
						}
						else
						{
							try
							{
								num2 = Convert.ToInt64(text.Trim());
							}
							catch (FormatException)
							{
								foreach (string key in _enumValues.Keys)
								{
									if (string.Compare(text.Trim(), key, StringComparison.OrdinalIgnoreCase) == 0 && _enumValues.TryGetValue(key.Trim(), out value))
									{
										num2 = Convert.ToInt64(value);
										break;
									}
								}
							}
						}
						num |= num2;
					}
					catch (FormatException)
					{
						throw new ArgumentException(input, FullName);
					}
				}
				return Convert.ChangeType(num, Enum.GetUnderlyingType(UnderlyingType));
			}
			throw new ArgumentException(input, FullName);
		}

		public void SetContentPropertyName(string contentPropertyName)
		{
			_contentPropertyName = contentPropertyName;
		}

		public void SetIsArray()
		{
			_isArray = true;
		}

		public void SetIsMarkupExtension()
		{
			_isMarkupExtension = true;
		}

		public void SetIsBindable()
		{
			_isBindable = true;
		}

		public void SetIsReturnTypeStub()
		{
			_isReturnTypeStub = true;
		}

		public void SetIsLocalType()
		{
			_isLocalType = true;
		}

		public void SetItemTypeName(string itemTypeName)
		{
			_itemTypeName = itemTypeName;
		}

		public void SetKeyTypeName(string keyTypeName)
		{
			_keyTypeName = keyTypeName;
		}

		public void SetBoxedType(IXamlType boxedType)
		{
			_boxedType = boxedType;
		}

		public object BoxType<T>(object instance) where T : struct
		{
			return (T)instance;
		}

		public void AddMemberName(string shortName)
		{
			if (_memberNames == null)
			{
				_memberNames = new Dictionary<string, string>();
			}
			_memberNames.Add(shortName, FullName + "." + shortName);
		}

		public void AddEnumValue(string name, object value)
		{
			if (_enumValues == null)
			{
				_enumValues = new Dictionary<string, object>();
			}
			_enumValues.Add(name, value);
		}
	}
	internal delegate object Getter(object instance);
	internal delegate void Setter(object instance, object value);
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IXamlMember")]
	[WinRTExposedType(typeof(FX_Mouse_FX_Mouse_XamlTypeInfo_XamlMemberWinRTTypeDetails))]
	internal class XamlMember : IXamlMember
	{
		private XamlTypeInfoProvider _provider;

		private string _name;

		private bool _isAttachable;

		private bool _isDependencyProperty;

		private bool _isReadOnly;

		private string _typeName;

		private string _targetTypeName;

		public string Name => _name;

		public IXamlType Type => _provider.GetXamlTypeByName(_typeName);

		public IXamlType TargetType => _provider.GetXamlTypeByName(_targetTypeName);

		public bool IsAttachable => _isAttachable;

		public bool IsDependencyProperty => _isDependencyProperty;

		public bool IsReadOnly => _isReadOnly;

		public Getter Getter { get; set; }

		public Setter Setter { get; set; }

		public XamlMember(XamlTypeInfoProvider provider, string name, string typeName)
		{
			_name = name;
			_typeName = typeName;
			_provider = provider;
		}

		public void SetTargetTypeName(string targetTypeName)
		{
			_targetTypeName = targetTypeName;
		}

		public void SetIsAttachable()
		{
			_isAttachable = true;
		}

		public void SetIsDependencyProperty()
		{
			_isDependencyProperty = true;
		}

		public void SetIsReadOnly()
		{
			_isReadOnly = true;
		}

		public object GetValue(object instance)
		{
			if (Getter != null)
			{
				return Getter(instance);
			}
			throw new InvalidOperationException("GetValue");
		}

		public void SetValue(object instance, object value)
		{
			if (Setter != null)
			{
				Setter(instance, value);
				return;
			}
			throw new InvalidOperationException("SetValue");
		}
	}
}
namespace FX.Mouse.Tyrion_0x4E9F
{
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
	[WinRTExposedType(typeof(FX_Mouse_AW620M_0x302D_AW620M_0x302D_ModelUserControlWinRTTypeDetails))]
	public sealed class Tyrion_0x4e9f_ModelUserControl : UserControl, IAFXModelUserControlV2, IAFXModelUserControl, INotifyPropertyChanged, IComponentConnector
	{
		private LocaleHelper localeHelper = LocaleHelper.Instance;

		private CanvasTools canvasTools;

		private ViewType _currentViewType;

		private IAFXModelPlugin _plugin;

		private int _instance;

		private IMessagingInternal _iMessaging;

		private ISettingsInternal _iSettings;

		private Tyrion_0x4E9f_Assets _assets;

		private int _interfaceId;

		private MouseSettingsUserControl _settingUserControl;

		private bool _switchPrimaryButtons;

		private static string codeBaseLocation = Assembly.GetExecutingAssembly().Location;

		private static UriBuilder codeBaseUri = new UriBuilder(codeBaseLocation);

		private string unescapeDataAssemblyPath = Uri.UnescapeDataString(codeBaseUri.Path);

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private readonly IBatteryBluetoothManager _batteryBluetoothManager;

		private IBatteryBluetoothHelper batteryBluetoothHelper;

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private UserControl ModelUserControl;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid BatteryStatusInformation;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid CriticalBatteryIconHoverImagePreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock CriticalBatteryIconHoverText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path CriticalBatteryHoverImage;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout_Highlight_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout_Highlight_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path Highlight_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path Highlight_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas background;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layoutLEDs;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layoutKeys;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey00011;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey00022;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBox textSwitchPrimaryButtons;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid GrdBatteryStatus;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid WireAndWirelessBatteryIconsPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path FullBattery;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelFive;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelFour;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelThree;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelTwo;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelOne;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path LowBatteryLevel;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path CriticalBatteryLevel;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock DongleConnectionText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock PipeSymbol;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock BatteryStatusText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private bool _contentLoaded;

		public IBatteryBluetoothHelper BatteryBluetoothHelper
		{
			get
			{
				return batteryBluetoothHelper;
			}
			set
			{
				batteryBluetoothHelper = value;
				OnPropertyChanged("BatteryBluetoothHelper");
			}
		}

		public bool SwitchPrimaryButtons
		{
			get
			{
				return _settingUserControl.SwitchButtons;
			}
			set
			{
				if (_switchPrimaryButtons != value)
				{
					_settingUserControl.SwitchButtons = value;
					SetProperty(ref _switchPrimaryButtons, value, "SwitchPrimaryButtons");
					highLightPrimaryButton(value);
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public Tyrion_0x4e9f_ModelUserControl(IAFXModelPlugin plugin, int instance, Tyrion_0x4E9f_Assets assets)
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			localeHelper.Initialize();
			((FrameworkElement)this).DataContext = this;
			_currentViewType = (ViewType)128;
			_plugin = plugin;
			_instance = instance;
			_iMessaging = (IMessagingInternal)_plugin.LoadMessaging(_instance);
			_iSettings = (ISettingsInternal)_plugin.LoadSettings(_instance);
			_assets = assets;
			_interfaceId = 1;
			_settingUserControl = (MouseSettingsUserControl)(object)((ISettings)_iSettings).View;
			_settingUserControl.PropertyChanged += OnSettingsPropertyChanged;
			_iMessaging.MessageRecivedEvent += OnMessageRecivedEvent;
			this.canvasTools = new CanvasTools();
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri resourceUri = GetResourceUri("/FX.Mouse/Tyrion_0x4E9F/Tyrion_0x4e9f_ModelUserControl.xaml");
				Application.LoadComponent((object)this, resourceUri, (ComponentResourceLocation)1);
				LoadBatteryBluetoothPluginDetails();
				CanvasTools canvasTools = this.canvasTools;
				Canvas val = layoutKeys;
				canvasTools.UpdateLeftRightCalloutZonesVisibility((val != null) ? ((Panel)val).Children : null, _settingUserControl.IsSystemThemeEditing);
			}
		}

		private void LoadBatteryBluetoothPluginDetails()
		{
			if (_plugin is IBatteryBluetoothManager batteryBluetoothManager)
			{
				BatteryBluetoothHelper = new BatteryBluetoothHelper();
				BatteryBluetoothHelper.SetPluginBatteryDefaults(batteryBluetoothManager.BatteryBluetoothProperties, batteryBluetoothManager.BatteryLevelStates);
				BatteryBluetoothHelper.BatteryTextIconSizes = batteryBluetoothManager.BatteryTextIconSizes;
				BatteryBluetoothHelper.CurrentBatteryLevel = _settingUserControl.BatteryLevel;
				BatteryBluetoothHelper.IsBatteryCharging = _settingUserControl.IsBatteryCharging;
				BatteryBluetoothHelper.IsWirelessConnected = _settingUserControl.IsWireless;
			}
		}

		public void SetView(ViewType viewType)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			_currentViewType = viewType;
			BatteryBluetoothHelper.ViewType = viewType;
			canvasTools.ShowElementsInView(((Panel)layoutLEDs).Children, viewType);
			UpdatePreview();
			ShowHideSwapMessage(SwitchPrimaryButtons);
		}

		private void UpdatePreview()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			if ((int)_currentViewType == 128)
			{
				((UIElement)background_Preview).Visibility = (Visibility)0;
				((UIElement)background_Top).Visibility = (Visibility)1;
			}
			else
			{
				((UIElement)background_Top).Visibility = (Visibility)0;
				((UIElement)background_Preview).Visibility = (Visibility)1;
			}
		}

		public ViewType ShowViewByLed(int led)
		{
			return (ViewType)1;
		}

		public void SetInterface(int interfaceId)
		{
			if (_interfaceId != interfaceId)
			{
				_interfaceId = interfaceId;
				ShowHideSwapMessage(SwitchPrimaryButtons, interfaceId);
			}
			BatteryBluetoothHelper.UpdateBatteryIconsVisibility();
		}

		private void ShowHideSwapMessage(bool switchButton, int interfaceId = 0)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between I4 and Unknown
			if (interfaceId == 2 && 1 == (int)_currentViewType)
			{
				if (switchButton)
				{
					((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)0;
				}
				else
				{
					((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
				}
				highLightPrimaryButton(_settingUserControl.SwitchButtons);
			}
			else
			{
				((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
			}
		}

		private void highLightPrimaryButton(bool switchButton)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			if ((UserControl)(object)_settingUserControl == (UserControl)null)
			{
				return;
			}
			foreach (UIElement child in ((Panel)layoutKeys).Children)
			{
				if (!(child is Path))
				{
					continue;
				}
				Path val = (Path)child;
				if (val == (Path)null)
				{
					continue;
				}
				if (switchButton)
				{
					if (((FrameworkElement)val).Name.EndsWith("Key0002") || ((FrameworkElement)val).Name.EndsWith("Key00022"))
					{
						((UIElement)val).Opacity = 0.5;
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey002, (object)localeHelper.GetString("Left-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey002, (PlacementMode)2);
					}
					if (((FrameworkElement)val).Name.EndsWith("Key0001") || ((FrameworkElement)val).Name.EndsWith("Key00011"))
					{
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey001, (object)localeHelper.GetString("Right-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey001, (PlacementMode)2);
					}
				}
				else
				{
					if (((FrameworkElement)val).Name.EndsWith("Key0001") || ((FrameworkElement)val).Name.EndsWith("Key00011"))
					{
						((UIElement)val).Opacity = 0.5;
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey001, (object)localeHelper.GetString("Left-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey001, (PlacementMode)2);
					}
					if (((FrameworkElement)val).Name.EndsWith("Key0002") || ((FrameworkElement)val).Name.EndsWith("Key00022"))
					{
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey002, (object)localeHelper.GetString("Right-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey002, (PlacementMode)2);
					}
				}
			}
		}

		private void OnMessageRecivedEvent(object sender, string message)
		{
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected Obj, but got Unknown
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("MessageRecived Entered - Tyrion", "OnMessageRecivedEvent", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_ModelUserControl.xaml.cs", 218);
			}
			try
			{
				dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
				{
					ProcessMessage(message);
				}));
			}
			catch (Exception ex)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex.Message, (string)null, (string)null, "OnMessageRecivedEvent", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_ModelUserControl.xaml.cs", 228);
				}
			}
		}

		private void ProcessMessage(string message)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ProcessMessage Entered - Tyrion", "ProcessMessage", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_ModelUserControl.xaml.cs", 234);
			}
			try
			{
				if (message != null && message.Contains("response:GetBatteryLevelStatus:"))
				{
					string[] array = message.Split(':');
					if (array.Length == 3)
					{
						int currentBatteryLevel = Convert.ToInt32(array[2]);
						BatteryBluetoothHelper.CurrentBatteryLevel = currentBatteryLevel;
					}
				}
				else if (message != null && message.Contains("event:SwitchButtons:"))
				{
					string[] array2 = message.Split(':');
					if (array2.Length == 3)
					{
						SwitchPrimaryButtons = Convert.ToBoolean(array2[2]);
						ShowHideSwapMessage(SwitchPrimaryButtons);
						highLightPrimaryButton(SwitchPrimaryButtons);
					}
				}
			}
			catch (Exception ex)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex.Message, (string)null, (string)null, "ProcessMessage", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_ModelUserControl.xaml.cs", 260);
				}
			}
		}

		private void OnSettingsPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("OnSettingsPropertyChanged Entered - Tyrion", "OnSettingsPropertyChanged", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_ModelUserControl.xaml.cs", 266);
			}
			switch (e.PropertyName)
			{
			case "BatteryLevel":
				BatteryBluetoothHelper.CurrentBatteryLevel = _settingUserControl.BatteryLevel;
				break;
			case "IsWireless":
				BatteryBluetoothHelper.IsWirelessConnected = _settingUserControl.IsWireless;
				break;
			case "IsSystemThemeEditing":
			{
				CanvasTools canvasTools = this.canvasTools;
				Canvas val2 = layoutKeys;
				canvasTools.UpdateLeftRightCalloutZonesVisibility((val2 != null) ? ((Panel)val2).Children : null, _settingUserControl.IsSystemThemeEditing);
				break;
			}
			}
		}

		private void BatteryIndicators_PointerEntered(object sender, PointerRoutedEventArgs e)
		{
			BatteryBluetoothHelper.ToggleBatteryVisibilityIconOnDashboardView(isHovering: true);
		}

		private void BatteryIndicators_PointerExited(object sender, PointerRoutedEventArgs e)
		{
			BatteryBluetoothHelper.ToggleBatteryVisibilityIconOnDashboardView();
		}

		private Uri GetResourceUri(string relativePath)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("GetResourceUri Entered - Tyrion", "GetResourceUri", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_ModelUserControl.xaml.cs", 310);
			}
			return new Uri("ms-appx:///" + Path.GetDirectoryName(unescapeDataAssemblyPath).Replace("\\", "/") + relativePath);
		}

		private void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("OnPropertyChanged Entered - Tyrion", "OnPropertyChanged", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_ModelUserControl.xaml.cs", 318);
			}
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		private bool SetProperty<T>(ref T originalValue, T newValue, [CallerMemberName] string propertyName = null)
		{
			if (object.Equals(originalValue, newValue))
			{
				return false;
			}
			originalValue = newValue;
			OnPropertyChanged(propertyName);
			return true;
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("ms-appx:///FX.Mouse/Tyrion_0x4E9F/Tyrion_0x4e9f_ModelUserControl.xaml");
				Application.LoadComponent((object)this, uri, (ComponentResourceLocation)1);
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void Connect(int connectionId, object target)
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Expected Obj, but got Unknown
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				ModelUserControl = CastExtensions.As<UserControl>(target);
				break;
			case 2:
			{
				Grid val = CastExtensions.As<Grid>(target);
				((UIElement)val).PointerEntered += BatteryIndicators_PointerEntered;
				((UIElement)val).PointerExited += BatteryIndicators_PointerExited;
				break;
			}
			case 3:
				BatteryStatusInformation = CastExtensions.As<Grid>(target);
				break;
			case 4:
				CriticalBatteryIconHoverImagePreview = CastExtensions.As<Grid>(target);
				break;
			case 5:
				CriticalBatteryIconHoverText = CastExtensions.As<TextBlock>(target);
				break;
			case 6:
				CriticalBatteryHoverImage = CastExtensions.As<Path>(target);
				break;
			case 7:
				layout = CastExtensions.As<Canvas>(target);
				break;
			case 8:
				layout_Highlight_Preview = CastExtensions.As<Canvas>(target);
				break;
			case 9:
				layout_Highlight_DashboardPreview = CastExtensions.As<Canvas>(target);
				break;
			case 10:
				Highlight_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 11:
				Highlight_Preview = CastExtensions.As<Path>(target);
				break;
			case 12:
				background = CastExtensions.As<Canvas>(target);
				break;
			case 13:
				layoutLEDs = CastExtensions.As<Canvas>(target);
				break;
			case 14:
				layoutKeys = CastExtensions.As<Canvas>(target);
				break;
			case 15:
				key001 = CastExtensions.As<Path>(target);
				break;
			case 16:
				key002 = CastExtensions.As<Path>(target);
				break;
			case 17:
				key003 = CastExtensions.As<Path>(target);
				break;
			case 18:
				key004 = CastExtensions.As<Path>(target);
				break;
			case 19:
				key005 = CastExtensions.As<Path>(target);
				break;
			case 20:
				key009 = CastExtensions.As<Path>(target);
				break;
			case 21:
				maskKey001 = CastExtensions.As<Path>(target);
				break;
			case 22:
				maskKey002 = CastExtensions.As<Path>(target);
				break;
			case 23:
				maskKey003 = CastExtensions.As<Path>(target);
				break;
			case 24:
				maskKey004 = CastExtensions.As<Path>(target);
				break;
			case 25:
				maskKey005 = CastExtensions.As<Path>(target);
				break;
			case 26:
				maskKey009 = CastExtensions.As<Path>(target);
				break;
			case 27:
				buttonMaskKey0001 = CastExtensions.As<Path>(target);
				break;
			case 28:
				buttonMaskKey00011 = CastExtensions.As<Path>(target);
				break;
			case 29:
				buttonMaskKey0002 = CastExtensions.As<Path>(target);
				break;
			case 30:
				buttonMaskKey00022 = CastExtensions.As<Path>(target);
				break;
			case 31:
				buttonMaskKey0003 = CastExtensions.As<Path>(target);
				break;
			case 32:
				buttonMaskKey0004 = CastExtensions.As<Path>(target);
				break;
			case 33:
				buttonMaskKey0005 = CastExtensions.As<Path>(target);
				break;
			case 34:
				buttonMaskKey0009 = CastExtensions.As<Path>(target);
				break;
			case 35:
				led001_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 36:
				maskLed001_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 37:
				led001_Top = CastExtensions.As<Path>(target);
				break;
			case 38:
				maskLed001_Top = CastExtensions.As<Path>(target);
				break;
			case 39:
				led001_Preview = CastExtensions.As<Path>(target);
				break;
			case 40:
				maskLed001_Preview = CastExtensions.As<Path>(target);
				break;
			case 41:
				background_Top = CastExtensions.As<Image>(target);
				break;
			case 42:
				background_Preview = CastExtensions.As<Image>(target);
				break;
			case 43:
				textSwitchPrimaryButtons = CastExtensions.As<TextBox>(target);
				break;
			case 44:
				GrdBatteryStatus = CastExtensions.As<Grid>(target);
				break;
			case 45:
				WireAndWirelessBatteryIconsPreview = CastExtensions.As<Grid>(target);
				break;
			case 46:
				FullBattery = CastExtensions.As<Path>(target);
				break;
			case 47:
				BatteryLevelFive = CastExtensions.As<Path>(target);
				break;
			case 48:
				BatteryLevelFour = CastExtensions.As<Path>(target);
				break;
			case 49:
				BatteryLevelThree = CastExtensions.As<Path>(target);
				break;
			case 50:
				BatteryLevelTwo = CastExtensions.As<Path>(target);
				break;
			case 51:
				BatteryLevelOne = CastExtensions.As<Path>(target);
				break;
			case 52:
				LowBatteryLevel = CastExtensions.As<Path>(target);
				break;
			case 53:
				CriticalBatteryLevel = CastExtensions.As<Path>(target);
				break;
			case 54:
				DongleConnectionText = CastExtensions.As<TextBlock>(target);
				break;
			case 55:
				PipeSymbol = CastExtensions.As<TextBlock>(target);
				break;
			case 56:
				BatteryStatusText = CastExtensions.As<TextBlock>(target);
				break;
			}
			_contentLoaded = true;
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}
	}
	public class Tyrion_0x4e9f_plugin : IAFXModelPlugin2, IAFXModelPlugin, IAFXModelActionReporter, IAFXModelPluginFirmwareNotifier, IAFXModelNotifier, IAFXModelPluginBatteryNotifier, IAFXModelNotifierInternal, IBatteryBluetoothManager
	{
		private IDictionary<int, ISettings> _iSettings;

		private IDictionary<int, IMessaging> _iMessagings;

		private bool _isSystemThemeEditing;

		private Tyrion_0x4E9f_Assets _assets;

		[CompilerGenerated]
		private OnActionRequired m_ActionRequired;

		[CompilerGenerated]
		private OnReportProgress m_ActionProgress;

		[CompilerGenerated]
		private OnActionCompleted m_ActionCompleted;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public string Model
		{
			get
			{
				return "0x4e9f_Tyrion";
			}
			set
			{
			}
		}

		public string MarketingModel
		{
			get
			{
				return "Alienware 310M";
			}
			set
			{
			}
		}

		public BatteryBluetoothProperties BatteryBluetoothProperties { get; }

		public Dictionary<BatteryLevelState, int> BatteryLevelStates { get; }

		public Dictionary<ViewType, BatteryTextIconSizeMargin> BatteryTextIconSizes { get; }

		public event OnActionRequired ActionRequired
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionRequired val = this.m_ActionRequired;
				OnActionRequired val2;
				do
				{
					val2 = val;
					OnActionRequired value2 = (OnActionRequired)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionRequired, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionRequired val = this.m_ActionRequired;
				OnActionRequired val2;
				do
				{
					val2 = val;
					OnActionRequired value2 = (OnActionRequired)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionRequired, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnReportProgress ActionProgress
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnReportProgress val = this.m_ActionProgress;
				OnReportProgress val2;
				do
				{
					val2 = val;
					OnReportProgress value2 = (OnReportProgress)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionProgress, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnReportProgress val = this.m_ActionProgress;
				OnReportProgress val2;
				do
				{
					val2 = val;
					OnReportProgress value2 = (OnReportProgress)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionProgress, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnActionCompleted ActionCompleted
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionCompleted val = this.m_ActionCompleted;
				OnActionCompleted val2;
				do
				{
					val2 = val;
					OnActionCompleted value2 = (OnActionCompleted)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionCompleted, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionCompleted val = this.m_ActionCompleted;
				OnActionCompleted val2;
				do
				{
					val2 = val;
					OnActionCompleted value2 = (OnActionCompleted)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionCompleted, value2, val2);
				}
				while (val != val2);
			}
		}

		public Tyrion_0x4e9f_plugin()
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("Tyrion_0x4e9f_plugin Entered ", ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_plugin.cs", 42);
			}
			_iSettings = new Dictionary<int, ISettings>();
			_iMessagings = new Dictionary<int, IMessaging>();
			_isSystemThemeEditing = true;
			_assets = null;
			BatteryBluetoothProperties = new BatteryBluetoothProperties(isBluetoothSupported: false, isBatteryInfoBTModeSupported: false, isBatterySaverModeSupported: false, isBatteryChargingSupported: false, isBatteryQuickChargingSupported: false, 0);
			BatteryLevelStates = new Dictionary<BatteryLevelState, int>();
			BatteryTextIconSizes = new Dictionary<ViewType, BatteryTextIconSizeMargin>();
			InitializeBatteryBluetoothManagerProperties();
		}

		public IAssets LoadAssets(int instance)
		{
			if (_assets == null)
			{
				_assets = new Tyrion_0x4E9f_Assets((IAFXModelPlugin)(object)this, instance);
			}
			return (IAssets)(object)_assets;
		}

		public ISettings LoadSettings(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("LoadSettings Entered ", "LoadSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_plugin.cs", 62);
			}
			if (!_iSettings.ContainsKey(instance))
			{
				ISettings val2 = (ISettings)(object)new Tyrion_0x4E9f_Settings((IAFXModelPlugin)(object)this, instance);
				_iSettings.Add(instance, val2);
				val2.View = (UserControl)(object)new MouseSettingsUserControl((IAFXModelPlugin)(object)this, instance, _isSystemThemeEditing);
				return val2;
			}
			_iSettings.TryGetValue(instance, out var value);
			return value;
		}

		public IMessaging LoadMessaging(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("LoadMessaging Entered ", "LoadMessaging", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_plugin.cs", 80);
			}
			if (!_iMessagings.ContainsKey(instance))
			{
				IMessaging val2 = (IMessaging)(object)new Tyrion_0x4E9f_Messaging((IAFXModelPlugin)(object)this, instance);
				_iMessagings.Add(instance, val2);
				return val2;
			}
			_iMessagings.TryGetValue(instance, out var value);
			return value;
		}

		public void ReportThemeChanged(int instance, bool isSystemTheme)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ReportThemeChanged Entered ", "ReportThemeChanged", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_plugin.cs", 96);
			}
			if (_isSystemThemeEditing != isSystemTheme)
			{
				_isSystemThemeEditing = isSystemTheme;
				if (_iSettings.ContainsKey(instance))
				{
					((MouseSettingsUserControl)(object)_iSettings[instance].View).ReportThemeChanged(_isSystemThemeEditing);
				}
			}
		}

		public void ReportAction(int instance, int action)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ReportAction Entered ", "ReportAction", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_plugin.cs", 111);
			}
			if (_iSettings.ContainsKey(instance))
			{
				((MouseSettingsUserControl)(object)_iSettings[instance].View).ReportAction(action);
			}
		}

		public string GetCurrentFirmwareVersion(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("GetCurrentFirmwareVersion Entered ", "GetCurrentFirmwareVersion", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_plugin.cs", 122);
			}
			if (_iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)_iSettings[instance].View).CurrentFirmwareVersion;
			}
			return "";
		}

		public string GetNewFirmwareVersion(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("GetNewFirmwareVersion Entered ", "GetNewFirmwareVersion", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_plugin.cs", 136);
			}
			if (_iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)_iSettings[instance].View).NewFirmwareVersion;
			}
			return "";
		}

		public int GetBatteryLevel(int instance)
		{
			if (_iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)_iSettings[instance].View).BatteryLevel;
			}
			return 100;
		}

		public BatteryStates GetBatteryState(int instance)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (_iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)_iSettings[instance].View).BatteryState;
			}
			return (BatteryStates)0;
		}

		public bool IsBatteryRechargeable(int instance)
		{
			return false;
		}

		public void FireActionRequired(int instance, int actionType)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionRequired Entered ", "FireActionRequired", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_plugin.cs", 181);
			}
			OnActionRequired val2 = this.m_ActionRequired;
			if (val2 != null)
			{
				val2.Invoke((object)this, instance, actionType);
			}
		}

		public void FireActionProgress(int instance, int actionType, int progress)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionProgress Entered ", "FireActionProgress", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_plugin.cs", 187);
			}
			this.m_ActionProgress.Invoke((object)this, instance, actionType, progress);
		}

		public void FireActionCompleted(int instance, int actionType)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionCompleted Entered ", "FireActionCompleted", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Tyrion_0x4e9f_plugin.cs", 193);
			}
			this.m_ActionCompleted.Invoke((object)this, instance, actionType);
		}

		private void InitializeBatteryBluetoothManagerProperties()
		{
			//IL_0474: Unknown result type (might be due to invalid IL or missing references)
			//IL_053a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Invalid comparison between Unknown and I4
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Invalid comparison between Unknown and I4
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Invalid comparison between Unknown and I4
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			foreach (object value in Enum.GetValues(typeof(BatteryLevelState)))
			{
				if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_ONE)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 40;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_TWO)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 60;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_THREE)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 80;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_FOUR)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 90;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_FIVE)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 99;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_FULL)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 100;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LOW)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 20;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_CRITICALLY_LOW)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 3;
				}
				else
				{
					BatteryLevelStates[(BatteryLevelState)value] = 0;
				}
			}
			foreach (object value2 in Enum.GetValues(typeof(ViewType)))
			{
				if (value2 is ViewType val)
				{
					if ((int)val == 1)
					{
						BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
						{
							TextFontSize = Convert.ToDouble("20"),
							BatteryIconHeight = 18.0,
							BatteryIconWidth = 40.0,
							BluetoothIconHeight = 0.0,
							BluetoothIconWidth = 0.0,
							BatterySaverIconHeight = 13.0,
							BatterySaverIconWidth = 31.0,
							BatteryCriticalHoveroverFontSize = 30.0,
							BatteryCriticalHoveroverHeight = 27.9,
							BatteryCriticalHoveroverWidth = 49.95,
							Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
							BatteryDetailsHeight = 50.0
						};
						continue;
					}
					if ((int)val == 64)
					{
						BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
						{
							TextFontSize = Convert.ToDouble("11"),
							BatteryIconHeight = 9.9,
							BatteryIconWidth = 22.0,
							BluetoothIconHeight = 0.0,
							BluetoothIconWidth = 0.0,
							BatterySaverIconHeight = 7.15,
							BatterySaverIconWidth = 17.05,
							BatteryCriticalHoveroverFontSize = 20.0,
							BatteryCriticalHoveroverHeight = 20.46,
							BatteryCriticalHoveroverWidth = 36.63,
							Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
							BatteryDetailsHeight = 30.0
						};
						continue;
					}
					if ((int)val == 128)
					{
						BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
						{
							TextFontSize = Convert.ToDouble("15"),
							BatteryIconHeight = 13.5,
							BatteryIconWidth = 30.0,
							BluetoothIconHeight = 0.0,
							BluetoothIconWidth = 0.0,
							BatterySaverIconHeight = 9.75,
							BatterySaverIconWidth = 23.25,
							BatteryCriticalHoveroverFontSize = 30.0,
							BatteryCriticalHoveroverHeight = 27.2,
							BatteryCriticalHoveroverWidth = 56.6,
							Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
							BatteryDetailsHeight = 40.0
						};
						continue;
					}
				}
				BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
				{
					TextFontSize = Convert.ToDouble("20"),
					BatteryIconHeight = 18.0,
					BatteryIconWidth = 40.0,
					BluetoothIconHeight = 0.0,
					BluetoothIconWidth = 0.0,
					BatterySaverIconHeight = 13.0,
					BatterySaverIconWidth = 31.0,
					BatteryCriticalHoveroverFontSize = 30.0,
					BatteryCriticalHoveroverHeight = 27.2,
					BatteryCriticalHoveroverWidth = 56.6,
					Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
					BatteryDetailsHeight = 30.0
				};
			}
		}
	}
}
namespace FX.Mouse.Tyrion_0x4E9F.Classes
{
	public class Tyrion_0x4E9f_Assets : IAssets3, IAssets2, IAssets
	{
		[CompilerGenerated]
		private OnViewChangeRequested m_ViewChangeRequested;

		[CompilerGenerated]
		private OnThumbnailChanged m_ThumbnailChanged;

		public IAFXModelPlugin Plugin { get; set; }

		public int Instance { get; set; }

		public event OnViewChangeRequested ViewChangeRequested
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnViewChangeRequested val = this.m_ViewChangeRequested;
				OnViewChangeRequested val2;
				do
				{
					val2 = val;
					OnViewChangeRequested value2 = (OnViewChangeRequested)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ViewChangeRequested, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnViewChangeRequested val = this.m_ViewChangeRequested;
				OnViewChangeRequested val2;
				do
				{
					val2 = val;
					OnViewChangeRequested value2 = (OnViewChangeRequested)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ViewChangeRequested, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnThumbnailChanged ThumbnailChanged
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnThumbnailChanged val = this.m_ThumbnailChanged;
				OnThumbnailChanged val2;
				do
				{
					val2 = val;
					OnThumbnailChanged value2 = (OnThumbnailChanged)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ThumbnailChanged, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnThumbnailChanged val = this.m_ThumbnailChanged;
				OnThumbnailChanged val2;
				do
				{
					val2 = val;
					OnThumbnailChanged value2 = (OnThumbnailChanged)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ThumbnailChanged, value2, val2);
				}
				while (val != val2);
			}
		}

		public Tyrion_0x4E9f_Assets(IAFXModelPlugin plugin, int instance)
		{
			Plugin = plugin;
			Instance = instance;
		}

		public UserControl LoadModelUserControl(KeyboardLayout keybdLayout)
		{
			return (UserControl)(object)new Tyrion_0x4e9f_ModelUserControl(Plugin, Instance, this);
		}

		public ViewType GetSupportedViewTypes()
		{
			return (ViewType)193;
		}

		public Image GetViewThumb(ViewType viewType)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Invalid comparison between Unknown and I4
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Expected Obj, but got Unknown
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected Obj, but got Unknown
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected Obj, but got Unknown
			string path = Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().Location).Path);
			string text = (((int)viewType != 1 && (int)viewType != 4 && (int)viewType != 64) ? null : ("ms-appx:///" + Path.GetDirectoryName(path).Replace("\\", "/") + "/FX.Mouse/Tyrion_0x4E9f/Assets/top_thumb.png"));
			if (text != null)
			{
				BitmapImage source = new BitmapImage(new Uri(text));
				return new Image
				{
					Source = (ImageSource)(object)source
				};
			}
			return new Image();
		}

		public void UpdateView(ViewType viewType)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			this.m_ViewChangeRequested.Invoke((object)this, viewType);
		}
	}
	public class Tyrion_0x4E9f_Messaging : IMessagingInternal, IMessaging
	{
		[CompilerGenerated]
		private OnSendMessage m_SendMessage;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		public int Instance { get; set; }

		public IAFXModelPlugin Plugin { get; set; }

		public event MessageRecivedEventHandler MessageRecivedEvent;

		public event OnSendMessage SendMessage
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSendMessage val = this.m_SendMessage;
				OnSendMessage val2;
				do
				{
					val2 = val;
					OnSendMessage value2 = (OnSendMessage)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SendMessage, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSendMessage val = this.m_SendMessage;
				OnSendMessage val2;
				do
				{
					val2 = val;
					OnSendMessage value2 = (OnSendMessage)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SendMessage, value2, val2);
				}
				while (val != val2);
			}
		}

		public Tyrion_0x4E9f_Messaging(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public void MessageRecived(string message)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			try
			{
				dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
				{
					MessageRecivedEvent(this, message);
				}));
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "MessageRecived", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Classes\\Tyrion_0x4E9f_Messaging.cs", 43);
				}
			}
		}

		public void FireSendMessage(string message)
		{
			this.m_SendMessage.Invoke((object)this, message);
		}
	}
	public class Tyrion_0x4E9f_Settings : ISettingsInternal, ISettings
	{
		[CompilerGenerated]
		private OnSettingChanged m_SettingChanged;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public IAFXModelPlugin Plugin { get; set; }

		public UserControl View { get; set; }

		public int Instance { get; set; }

		public event OnSettingChanged SettingChanged
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSettingChanged val = this.m_SettingChanged;
				OnSettingChanged val2;
				do
				{
					val2 = val;
					OnSettingChanged value2 = (OnSettingChanged)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SettingChanged, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSettingChanged val = this.m_SettingChanged;
				OnSettingChanged val2;
				do
				{
					val2 = val;
					OnSettingChanged value2 = (OnSettingChanged)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SettingChanged, value2, val2);
				}
				while (val != val2);
			}
		}

		public Tyrion_0x4E9f_Settings(IAFXModelPlugin plugin, int instance)
		{
			Plugin = plugin;
			Instance = instance;
		}

		public void LoadDefaults()
		{
			((MouseSettingsUserControl)(object)View).LoadDefaults();
		}

		public void SetSettings(IDictionary<string, string> settings)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("SetSettings Entered - Tyrion", "SetSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Classes\\Tyrion_0x4E9f_Settings.cs", 37);
			}
			((MouseSettingsUserControl)(object)View).SetSettings(settings);
		}

		public IDictionary<string, string> GetSettings()
		{
			return ((MouseSettingsUserControl)(object)View).GetSettings();
		}

		public void FireSettingChanged(IDictionary<string, string> settings)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireSettingChanged Entered - Tyrion", "FireSettingChanged", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Tyrion_0x4E9F\\Classes\\Tyrion_0x4E9f_Settings.cs", 48);
			}
			SettingsChangedEventArgs e = new SettingsChangedEventArgs
			{
				Settings = settings
			};
			OnSettingChanged val2 = this.m_SettingChanged;
			if (val2 != null)
			{
				val2.Invoke((object)this, e);
			}
		}
	}
}
namespace FX.Mouse.Snow_0x4E9E
{
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
	[WinRTExposedType(typeof(FX_Mouse_AW620M_0x302D_AW620M_0x302D_ModelUserControlWinRTTypeDetails))]
	public sealed class Snow_0x4E9E_ModelUserControl : UserControl, IAFXModelUserControlV2, IAFXModelUserControl, INotifyPropertyChanged, IComponentConnector
	{
		private LocaleHelper localeHelper = LocaleHelper.Instance;

		private ViewType _currentViewType;

		private IAFXModelPlugin _plugin;

		private int _instance;

		private IMessagingInternal _iMessaging;

		private CanvasTools canvasTools;

		private ISettingsInternal _iSettings;

		private Snow_0x4E9E_Assets _assets;

		private int _interfaceId;

		private MouseSettingsUserControl _settingUserControl;

		private bool _switchPrimaryButtons;

		private static string codeBaseLocation = Assembly.GetExecutingAssembly().Location;

		private static UriBuilder codeBaseUri = new UriBuilder(codeBaseLocation);

		private string unescapeDataAssemblyPath = Uri.UnescapeDataString(codeBaseUri.Path);

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private bool switchPrimaryButtons;

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas background;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layoutLEDs;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layoutKeys;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout_Highlight_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout_Highlight_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path Highlight_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path Highlight_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key006;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key007;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key008;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key010;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey006;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey007;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey008;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey010;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey00011;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey00022;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0006;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0007;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0008;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0010;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBox textSwitchPrimaryButtons;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private bool _contentLoaded;

		public bool SwitchPrimaryButtons
		{
			get
			{
				return _settingUserControl.SwitchButtons;
			}
			set
			{
				if (switchPrimaryButtons != value)
				{
					_settingUserControl.SwitchButtons = value;
					SetProperty(ref switchPrimaryButtons, value, "SwitchPrimaryButtons");
					highLightPrimaryButton(value);
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public Snow_0x4E9E_ModelUserControl(IAFXModelPlugin plugin, int instance, Snow_0x4E9E_Assets assets)
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			localeHelper.Initialize();
			((FrameworkElement)this).DataContext = this;
			_currentViewType = (ViewType)128;
			_plugin = plugin;
			_instance = instance;
			_iMessaging = (IMessagingInternal)_plugin.LoadMessaging(_instance);
			_iSettings = (ISettingsInternal)_plugin.LoadSettings(_instance);
			_assets = assets;
			_interfaceId = 1;
			_settingUserControl = (MouseSettingsUserControl)(object)((ISettings)_iSettings).View;
			_settingUserControl.PropertyChanged += OnSettingsPropertyChanged;
			_iMessaging.MessageRecivedEvent += OnMessageRecivedEvent;
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				this.canvasTools = new CanvasTools();
				Uri resourceUri = GetResourceUri("/FX.Mouse/Snow_0x4E9E/Snow_0x4E9E_ModelUserControl.xaml");
				Application.LoadComponent((object)this, resourceUri, (ComponentResourceLocation)1);
				CanvasTools canvasTools = this.canvasTools;
				Canvas val = layoutKeys;
				canvasTools.UpdateLeftRightCalloutZonesVisibility((val != null) ? ((Panel)val).Children : null, _settingUserControl.IsSystemThemeEditing);
			}
		}

		public void SetView(ViewType viewType)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			_currentViewType = viewType;
			canvasTools.ShowElementsInView(((Panel)layoutLEDs).Children, viewType);
			UpdatePreview();
			ShowHideSwapMessage(SwitchPrimaryButtons);
		}

		private void UpdatePreview()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Invalid comparison between Unknown and I4
			if ((int)_currentViewType == 128)
			{
				((UIElement)background_Top).Visibility = (Visibility)1;
				((UIElement)background_DashboardPreview).Visibility = (Visibility)0;
			}
			else if ((int)_currentViewType == 64)
			{
				((UIElement)background_DashboardPreview).Visibility = (Visibility)1;
				((UIElement)background_Top).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)background_DashboardPreview).Visibility = (Visibility)1;
				((UIElement)background_Top).Visibility = (Visibility)0;
			}
		}

		public ViewType ShowViewByLed(int led)
		{
			return (ViewType)1;
		}

		public void SetInterface(int interfaceId)
		{
			if (_interfaceId != interfaceId)
			{
				_interfaceId = interfaceId;
				ShowHideSwapMessage(SwitchPrimaryButtons, interfaceId);
			}
		}

		private void OnSettingsPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == "IsSystemThemeEditing")
			{
				CanvasTools canvasTools = this.canvasTools;
				Canvas val = layoutKeys;
				canvasTools.UpdateLeftRightCalloutZonesVisibility((val != null) ? ((Panel)val).Children : null, _settingUserControl.IsSystemThemeEditing);
			}
		}

		private void ShowHideSwapMessage(bool switchButton, int interfaceId = 0)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between I4 and Unknown
			if (interfaceId == 2 && 1 == (int)_currentViewType)
			{
				if (switchButton)
				{
					((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)0;
				}
				else
				{
					((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
				}
				highLightPrimaryButton(_settingUserControl.SwitchButtons);
			}
			else
			{
				((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
			}
		}

		private void highLightPrimaryButton(bool switchButton)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			if ((UserControl)(object)_settingUserControl == (UserControl)null)
			{
				return;
			}
			foreach (UIElement child in ((Panel)layoutKeys).Children)
			{
				if (!(child is Path))
				{
					continue;
				}
				Path val = (Path)child;
				if (val == (Path)null)
				{
					continue;
				}
				if (switchButton)
				{
					if (((FrameworkElement)val).Name.EndsWith("Key0002") || ((FrameworkElement)val).Name.EndsWith("Key00022"))
					{
						((UIElement)val).Opacity = 0.5;
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey002, (object)LocaleHelper.Instance.GetString("Left-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey002, (PlacementMode)2);
					}
					if (((FrameworkElement)val).Name.EndsWith("Key0001") || ((FrameworkElement)val).Name.EndsWith("Key00011"))
					{
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey001, (object)LocaleHelper.Instance.GetString("Right-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey001, (PlacementMode)2);
					}
				}
				else
				{
					if (((FrameworkElement)val).Name.EndsWith("Key0001") || ((FrameworkElement)val).Name.EndsWith("Key00011"))
					{
						((UIElement)val).Opacity = 0.5;
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey001, (object)LocaleHelper.Instance.GetString("Left-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey001, (PlacementMode)2);
					}
					if (((FrameworkElement)val).Name.EndsWith("Key0002") || ((FrameworkElement)val).Name.EndsWith("Key00022"))
					{
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey002, (object)LocaleHelper.Instance.GetString("Right-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey002, (PlacementMode)2);
					}
				}
			}
		}

		private void OnMessageRecivedEvent(object sender, string message)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			try
			{
				dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
				{
					ProcessMessage(message);
				}));
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "OnMessageRecivedEvent", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Snow_0x4E9E_ModelUserControl.xaml.cs", 228);
				}
			}
		}

		private void ProcessMessage(string message)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ProcessMessage Entered - Snow", "ProcessMessage", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Snow_0x4E9E_ModelUserControl.xaml.cs", 234);
			}
			try
			{
				if (message.Contains("event:SwitchButtons:") && message != null)
				{
					string[] array = message.Split(':');
					if (array.Length == 3)
					{
						SwitchPrimaryButtons = Convert.ToBoolean(array[2]);
						ShowHideSwapMessage(SwitchPrimaryButtons);
						highLightPrimaryButton(SwitchPrimaryButtons);
					}
				}
			}
			catch (Exception ex)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex.Message, (string)null, (string)null, "ProcessMessage", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Snow_0x4E9E_ModelUserControl.xaml.cs", 251);
				}
			}
		}

		private Uri GetResourceUri(string relativePath)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("GetResourceUri Entered - Snow", "GetResourceUri", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Snow_0x4E9E_ModelUserControl.xaml.cs", 258);
			}
			return new Uri("ms-appx:///" + Path.GetDirectoryName(unescapeDataAssemblyPath).Replace("\\", "/") + relativePath);
		}

		private void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		private bool SetProperty<T>(ref T originalValue, T newValue, [CallerMemberName] string propertyName = null)
		{
			if (object.Equals(originalValue, newValue))
			{
				return false;
			}
			originalValue = newValue;
			OnPropertyChanged(propertyName);
			return true;
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("ms-appx:///FX.Mouse/Snow_0x4E9E/Snow_0x4E9E_ModelUserControl.xaml");
				Application.LoadComponent((object)this, uri, (ComponentResourceLocation)1);
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 2:
				layout = CastExtensions.As<Canvas>(target);
				break;
			case 3:
				background = CastExtensions.As<Canvas>(target);
				break;
			case 4:
				layoutLEDs = CastExtensions.As<Canvas>(target);
				break;
			case 5:
				layoutKeys = CastExtensions.As<Canvas>(target);
				break;
			case 6:
				layout_Highlight_DashboardPreview = CastExtensions.As<Canvas>(target);
				break;
			case 7:
				layout_Highlight_Preview = CastExtensions.As<Canvas>(target);
				break;
			case 8:
				Highlight_Preview = CastExtensions.As<Path>(target);
				break;
			case 9:
				Highlight_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 10:
				key001 = CastExtensions.As<Path>(target);
				break;
			case 11:
				key002 = CastExtensions.As<Path>(target);
				break;
			case 12:
				key003 = CastExtensions.As<Path>(target);
				break;
			case 13:
				key004 = CastExtensions.As<Path>(target);
				break;
			case 14:
				key005 = CastExtensions.As<Path>(target);
				break;
			case 15:
				key006 = CastExtensions.As<Path>(target);
				break;
			case 16:
				key007 = CastExtensions.As<Path>(target);
				break;
			case 17:
				key008 = CastExtensions.As<Path>(target);
				break;
			case 18:
				key009 = CastExtensions.As<Path>(target);
				break;
			case 19:
				key010 = CastExtensions.As<Path>(target);
				break;
			case 20:
				maskKey001 = CastExtensions.As<Path>(target);
				break;
			case 21:
				maskKey002 = CastExtensions.As<Path>(target);
				break;
			case 22:
				maskKey003 = CastExtensions.As<Path>(target);
				break;
			case 23:
				maskKey004 = CastExtensions.As<Path>(target);
				break;
			case 24:
				maskKey005 = CastExtensions.As<Path>(target);
				break;
			case 25:
				maskKey006 = CastExtensions.As<Path>(target);
				break;
			case 26:
				maskKey007 = CastExtensions.As<Path>(target);
				break;
			case 27:
				maskKey008 = CastExtensions.As<Path>(target);
				break;
			case 28:
				maskKey009 = CastExtensions.As<Path>(target);
				break;
			case 29:
				maskKey010 = CastExtensions.As<Path>(target);
				break;
			case 30:
				buttonMaskKey0001 = CastExtensions.As<Path>(target);
				break;
			case 31:
				buttonMaskKey00011 = CastExtensions.As<Path>(target);
				break;
			case 32:
				buttonMaskKey0002 = CastExtensions.As<Path>(target);
				break;
			case 33:
				buttonMaskKey00022 = CastExtensions.As<Path>(target);
				break;
			case 34:
				buttonMaskKey0003 = CastExtensions.As<Path>(target);
				break;
			case 35:
				buttonMaskKey0004 = CastExtensions.As<Path>(target);
				break;
			case 36:
				buttonMaskKey0005 = CastExtensions.As<Path>(target);
				break;
			case 37:
				buttonMaskKey0006 = CastExtensions.As<Path>(target);
				break;
			case 38:
				buttonMaskKey0007 = CastExtensions.As<Path>(target);
				break;
			case 39:
				buttonMaskKey0008 = CastExtensions.As<Path>(target);
				break;
			case 40:
				buttonMaskKey0009 = CastExtensions.As<Path>(target);
				break;
			case 41:
				buttonMaskKey0010 = CastExtensions.As<Path>(target);
				break;
			case 42:
				led001_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 43:
				led001_Top = CastExtensions.As<Path>(target);
				break;
			case 44:
				led001_Preview = CastExtensions.As<Path>(target);
				break;
			case 45:
				maskLed001_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 46:
				maskLed001_Top = CastExtensions.As<Path>(target);
				break;
			case 47:
				maskLed001_Preview = CastExtensions.As<Path>(target);
				break;
			case 48:
				background_DashboardPreview = CastExtensions.As<Image>(target);
				break;
			case 49:
				background_Top = CastExtensions.As<Image>(target);
				break;
			case 50:
				textSwitchPrimaryButtons = CastExtensions.As<TextBox>(target);
				break;
			}
			_contentLoaded = true;
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}
	}
	public class Snow_0x4E9E_Plugin : IAFXModelPlugin2, IAFXModelPlugin, IAFXModelActionReporter, IAFXModelPluginFirmwareNotifier, IAFXModelNotifier, IAFXModelNotifierInternal
	{
		[CompilerGenerated]
		private OnActionRequired m_ActionRequired;

		[CompilerGenerated]
		private OnReportProgress m_ActionProgress;

		[CompilerGenerated]
		private OnActionCompleted m_ActionCompleted;

		private IDictionary<int, ISettings> _iSettings;

		private IDictionary<int, IMessaging> _iMessagings;

		private bool _isSystemThemeEditing;

		private Snow_0x4E9E_Assets _assets;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public string Model
		{
			get
			{
				return "0x4e9e_Snow";
			}
			set
			{
			}
		}

		public string MarketingModel
		{
			get
			{
				return "Alienware 510M";
			}
			set
			{
			}
		}

		public event OnActionRequired ActionRequired
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionRequired val = this.m_ActionRequired;
				OnActionRequired val2;
				do
				{
					val2 = val;
					OnActionRequired value2 = (OnActionRequired)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionRequired, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionRequired val = this.m_ActionRequired;
				OnActionRequired val2;
				do
				{
					val2 = val;
					OnActionRequired value2 = (OnActionRequired)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionRequired, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnReportProgress ActionProgress
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnReportProgress val = this.m_ActionProgress;
				OnReportProgress val2;
				do
				{
					val2 = val;
					OnReportProgress value2 = (OnReportProgress)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionProgress, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnReportProgress val = this.m_ActionProgress;
				OnReportProgress val2;
				do
				{
					val2 = val;
					OnReportProgress value2 = (OnReportProgress)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionProgress, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnActionCompleted ActionCompleted
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionCompleted val = this.m_ActionCompleted;
				OnActionCompleted val2;
				do
				{
					val2 = val;
					OnActionCompleted value2 = (OnActionCompleted)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionCompleted, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionCompleted val = this.m_ActionCompleted;
				OnActionCompleted val2;
				do
				{
					val2 = val;
					OnActionCompleted value2 = (OnActionCompleted)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionCompleted, value2, val2);
				}
				while (val != val2);
			}
		}

		public Snow_0x4E9E_Plugin()
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("Snow_0x4E9E_Plugin Entered - Snow", ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Snow_0x4E9E_Plugin.cs", 34);
			}
			_iSettings = new Dictionary<int, ISettings>();
			_iMessagings = new Dictionary<int, IMessaging>();
			_isSystemThemeEditing = true;
			_assets = null;
		}

		public IAssets LoadAssets(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("LoadAssets Entered - Snow", "LoadAssets", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Snow_0x4E9E_Plugin.cs", 43);
			}
			if (_assets == null)
			{
				_assets = new Snow_0x4E9E_Assets((IAFXModelPlugin)(object)this, instance);
			}
			return (IAssets)(object)_assets;
		}

		public ISettings LoadSettings(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("LoadSettings Entered - Snow", "LoadSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Snow_0x4E9E_Plugin.cs", 52);
			}
			if (!_iSettings.ContainsKey(instance))
			{
				ISettings val2 = (ISettings)(object)new Snow_0x4E9E_Settings((IAFXModelPlugin)(object)this, instance);
				_iSettings.Add(instance, val2);
				val2.View = (UserControl)(object)new MouseSettingsUserControl((IAFXModelPlugin)(object)this, instance, _isSystemThemeEditing);
				return val2;
			}
			_iSettings.TryGetValue(instance, out var value);
			return value;
		}

		public IMessaging LoadMessaging(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("LoadMessaging Entered - Snow", "LoadMessaging", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Snow_0x4E9E_Plugin.cs", 72);
			}
			if (!_iMessagings.ContainsKey(instance))
			{
				IMessaging val2 = (IMessaging)(object)new Snow_0x4E9E_Messaging((IAFXModelPlugin)(object)this, instance);
				_iMessagings.Add(instance, val2);
				return val2;
			}
			_iMessagings.TryGetValue(instance, out var value);
			return value;
		}

		public void ReportThemeChanged(int instance, bool isSystemTheme)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ReportThemeChanged Entered - Snow", "ReportThemeChanged", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Snow_0x4E9E_Plugin.cs", 90);
			}
			if (_isSystemThemeEditing != isSystemTheme)
			{
				_isSystemThemeEditing = isSystemTheme;
				if (_iSettings.ContainsKey(instance))
				{
					((MouseSettingsUserControl)(object)_iSettings[instance].View).ReportThemeChanged(_isSystemThemeEditing);
				}
			}
		}

		public void ReportAction(int instance, int action)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ReportAction Entered - Snow", "ReportAction", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Snow_0x4E9E_Plugin.cs", 105);
			}
			if (_iSettings.ContainsKey(instance))
			{
				((MouseSettingsUserControl)(object)_iSettings[instance].View).ReportAction(action);
			}
		}

		public string GetCurrentFirmwareVersion(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("GetCurrentFirmwareVersion Entered - Snow", "GetCurrentFirmwareVersion", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Snow_0x4E9E_Plugin.cs", 116);
			}
			if (_iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)_iSettings[instance].View).CurrentFirmwareVersion;
			}
			return "";
		}

		public string GetNewFirmwareVersion(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("GetNewFirmwareVersion Entered - Snow", "GetNewFirmwareVersion", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Snow_0x4E9E_Plugin.cs", 130);
			}
			if (_iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)_iSettings[instance].View).NewFirmwareVersion;
			}
			return "";
		}

		public void FireActionRequired(int instance, int actionType)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionRequired Entered - Snow", "FireActionRequired", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Snow_0x4E9E_Plugin.cs", 144);
			}
			OnActionRequired val2 = this.m_ActionRequired;
			if (val2 != null)
			{
				val2.Invoke((object)this, instance, actionType);
			}
		}

		public void FireActionProgress(int instance, int actionType, int progress)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionProgress Entered - Snow", "FireActionProgress", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Snow_0x4E9E_Plugin.cs", 150);
			}
			this.m_ActionProgress.Invoke((object)this, instance, actionType, progress);
		}

		public void FireActionCompleted(int instance, int actionType)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionCompleted Entered - Snow", "FireActionCompleted", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Snow_0x4E9E_Plugin.cs", 156);
			}
			this.m_ActionCompleted.Invoke((object)this, instance, actionType);
		}
	}
}
namespace FX.Mouse.Snow_0x4E9E.Classes
{
	public class Snow_0x4E9E_Assets : IAssets3, IAssets2, IAssets
	{
		[CompilerGenerated]
		private OnViewChangeRequested m_ViewChangeRequested;

		[CompilerGenerated]
		private OnThumbnailChanged m_ThumbnailChanged;

		public IAFXModelPlugin Plugin { get; set; }

		public int Instance { get; set; }

		public event OnViewChangeRequested ViewChangeRequested
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnViewChangeRequested val = this.m_ViewChangeRequested;
				OnViewChangeRequested val2;
				do
				{
					val2 = val;
					OnViewChangeRequested value2 = (OnViewChangeRequested)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ViewChangeRequested, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnViewChangeRequested val = this.m_ViewChangeRequested;
				OnViewChangeRequested val2;
				do
				{
					val2 = val;
					OnViewChangeRequested value2 = (OnViewChangeRequested)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ViewChangeRequested, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnThumbnailChanged ThumbnailChanged
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnThumbnailChanged val = this.m_ThumbnailChanged;
				OnThumbnailChanged val2;
				do
				{
					val2 = val;
					OnThumbnailChanged value2 = (OnThumbnailChanged)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ThumbnailChanged, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnThumbnailChanged val = this.m_ThumbnailChanged;
				OnThumbnailChanged val2;
				do
				{
					val2 = val;
					OnThumbnailChanged value2 = (OnThumbnailChanged)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ThumbnailChanged, value2, val2);
				}
				while (val != val2);
			}
		}

		public Snow_0x4E9E_Assets(IAFXModelPlugin plugin, int instance)
		{
			Plugin = plugin;
			Instance = instance;
		}

		public UserControl LoadModelUserControl(KeyboardLayout keybdLayout)
		{
			return (UserControl)(object)new Snow_0x4E9E_ModelUserControl(Plugin, Instance, this);
		}

		public ViewType GetSupportedViewTypes()
		{
			return (ViewType)193;
		}

		public Image GetViewThumb(ViewType viewType)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Invalid comparison between Unknown and I4
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Expected Obj, but got Unknown
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected Obj, but got Unknown
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected Obj, but got Unknown
			string path = Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().Location).Path);
			string text = (((int)viewType != 1 && (int)viewType != 4 && (int)viewType != 64) ? null : ("ms-appx:///" + Path.GetDirectoryName(path).Replace("\\", "/") + "/FX.Mouse/Snow_0x4E9E/Assets/top_thumb.png"));
			if (text != null)
			{
				BitmapImage source = new BitmapImage(new Uri(text));
				return new Image
				{
					Source = (ImageSource)(object)source
				};
			}
			return new Image();
		}

		public void UpdateView(ViewType viewType)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			this.m_ViewChangeRequested.Invoke((object)this, viewType);
		}
	}
	public class Snow_0x4E9E_Messaging : IMessagingInternal, IMessaging
	{
		[CompilerGenerated]
		private OnSendMessage m_SendMessage;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		public int Instance { get; set; }

		public IAFXModelPlugin Plugin { get; set; }

		public event MessageRecivedEventHandler MessageRecivedEvent;

		public event OnSendMessage SendMessage
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSendMessage val = this.m_SendMessage;
				OnSendMessage val2;
				do
				{
					val2 = val;
					OnSendMessage value2 = (OnSendMessage)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SendMessage, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSendMessage val = this.m_SendMessage;
				OnSendMessage val2;
				do
				{
					val2 = val;
					OnSendMessage value2 = (OnSendMessage)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SendMessage, value2, val2);
				}
				while (val != val2);
			}
		}

		public Snow_0x4E9E_Messaging(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public void MessageRecived(string message)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			try
			{
				dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
				{
					MessageRecivedEvent(this, message);
				}));
			}
			catch (Exception)
			{
			}
		}

		public void FireSendMessage(string message)
		{
			this.m_SendMessage.Invoke((object)this, message);
		}
	}
	public sealed class Snow_0x4E9E_Settings : ISettingsInternal, ISettings
	{
		[CompilerGenerated]
		private OnSettingChanged m_SettingChanged;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public IAFXModelPlugin Plugin { get; set; }

		public UserControl View { get; set; }

		public int Instance { get; set; }

		public event OnSettingChanged SettingChanged
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSettingChanged val = this.m_SettingChanged;
				OnSettingChanged val2;
				do
				{
					val2 = val;
					OnSettingChanged value2 = (OnSettingChanged)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SettingChanged, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSettingChanged val = this.m_SettingChanged;
				OnSettingChanged val2;
				do
				{
					val2 = val;
					OnSettingChanged value2 = (OnSettingChanged)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SettingChanged, value2, val2);
				}
				while (val != val2);
			}
		}

		public Snow_0x4E9E_Settings(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public void LoadDefaults()
		{
			((MouseSettingsUserControl)(object)View).LoadDefaults();
		}

		public void SetSettings(IDictionary<string, string> settings)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("SetSettings Entered - Snow", "SetSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Classes\\Snow_0x4E9E_Settings.cs", 36);
			}
			((MouseSettingsUserControl)(object)View).SetSettings(settings);
		}

		public IDictionary<string, string> GetSettings()
		{
			return ((MouseSettingsUserControl)(object)View).GetSettings();
		}

		public void FireSettingChanged(IDictionary<string, string> settings)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireSettingChanged Entered - Snow", "FireSettingChanged", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\Snow_0x4E9E\\Classes\\Snow_0x4E9E_Settings.cs", 47);
			}
			SettingsChangedEventArgs e = new SettingsChangedEventArgs
			{
				Settings = settings
			};
			OnSettingChanged val2 = this.m_SettingChanged;
			if (val2 != null)
			{
				val2.Invoke((object)this, e);
			}
		}
	}
}
namespace FX.Mouse.ProMouseDongle_0x2120
{
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
	[WinRTExposedType(typeof(FX_Mouse_AW620M_0x302D_AW620M_0x302D_ModelUserControlWinRTTypeDetails))]
	public sealed class ProMouseDongle_0x2120_ModelUserControl : UserControl, IAFXModelUserControlV2, IAFXModelUserControl, INotifyPropertyChanged, IComponentConnector
	{
		private ViewType currentViewType;

		private CanvasTools canvasTools;

		private IAFXModelPlugin plugin;

		private int instance;

		private IMessagingInternal iMessaging;

		private ISettingsInternal iSettings;

		private ProMouseDongle_0x2120_Assets assets;

		private int interfaceId;

		private MouseSettingsUserControl settingUserControl;

		private MOUSE_SKUCOLOR skuColor;

		private static string codeBaseLocation = Assembly.GetExecutingAssembly().Location;

		private static UriBuilder codeBaseUri = new UriBuilder(codeBaseLocation);

		private string unescapeDataAssemblyPath = Uri.UnescapeDataString(codeBaseUri.Path);

		private LocaleHelper localeHelper = LocaleHelper.Instance;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private bool isSkuColorResponseRecieved;

		private bool switchPrimaryButtons;

		private IBatteryBluetoothHelper batteryBluetoothHelper;

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private UserControl ModelUserControl;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid UserControlMainGrid;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid BatteryStatusInformation;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Viewbox DeviceImage;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas Canvas_image;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas call_out;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout_Highlight_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout_Highlight_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path Highlight_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path Highlight_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid CriticalBatteryIconHoverImagePreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock CriticalBatteryIconHoverText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path CriticalBatteryHoverImage;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas TextBlock;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas TextBlock1;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas TextBlock2;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas background;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layoutKeys;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey00022;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey00011;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Preview_White;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Top_White;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBox textSwitchPrimaryButtons;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid GrdBatteryStatus;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid WireAndWirelessBatteryIconsPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path FullBattery;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelFive;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelFour;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelThree;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelTwo;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelOne;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path LowBatteryLevel;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path CriticalBatteryLevel;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryChargingIndicator;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryChargingIndicatorQC;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path UsbConnectionIcon;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock DongleConnectionText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock PipeSymbol;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock BatteryStatusText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private bool _contentLoaded;

		public bool SwitchPrimaryButtons
		{
			get
			{
				return settingUserControl.SwitchButtons;
			}
			set
			{
				if (switchPrimaryButtons != value)
				{
					settingUserControl.SwitchButtons = value;
					SetProperty(ref switchPrimaryButtons, value, "SwitchPrimaryButtons");
					highLightPrimaryButton(value);
				}
			}
		}

		public IBatteryBluetoothHelper BatteryBluetoothHelper
		{
			get
			{
				return batteryBluetoothHelper;
			}
			set
			{
				batteryBluetoothHelper = value;
				NotifyPropertyChanged("BatteryBluetoothHelper");
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public ProMouseDongle_0x2120_ModelUserControl(IAFXModelPlugin plugin, int instance, ProMouseDongle_0x2120_Assets _assets)
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ProMouseDongle_0x2120_ModelUserControl Entered", ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\ProMouseDongle_0x2120\\ProMouseDongle_0x2120_ModelUserControl.xaml.cs", 51);
			}
			localeHelper.Initialize();
			((FrameworkElement)this).DataContext = this;
			currentViewType = (ViewType)128;
			this.plugin = plugin;
			this.instance = instance;
			iMessaging = (IMessagingInternal)plugin.LoadMessaging(instance);
			iSettings = (ISettingsInternal)plugin.LoadSettings(instance);
			assets = _assets;
			skuColor = MOUSE_SKUCOLOR.NotSupported;
			interfaceId = 1;
			settingUserControl = (MouseSettingsUserControl)(object)((ISettings)iSettings).View;
			this.canvasTools = new CanvasTools();
			isSkuColorResponseRecieved = false;
			settingUserControl.PropertyChanged += OnSettingsPropertyChanged;
			iMessaging.MessageRecivedEvent += OnMessageRecivedEvent;
			iMessaging.FireSendMessage("cmd:GetDeviceColor");
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri resourceUri = GetResourceUri("/FX.Mouse/ProMouseDongle_0x2120/ProMouseDongle_0x2120_ModelUserControl.xaml");
				Application.LoadComponent((object)this, resourceUri, (ComponentResourceLocation)1);
				LoadBatteryBluetoothPluginDetails();
				CanvasTools canvasTools = this.canvasTools;
				Canvas val2 = layoutKeys;
				canvasTools.UpdateLeftRightCalloutZonesVisibility((val2 != null) ? ((Panel)val2).Children : null, settingUserControl.IsSystemThemeEditing);
			}
		}

		private void BatteryIndicators_PointerEntered(object sender, PointerRoutedEventArgs e)
		{
			BatteryBluetoothHelper.ToggleBatteryVisibilityIconOnDashboardView(isHovering: true);
		}

		private void BatteryIndicators_PointerExited(object sender, PointerRoutedEventArgs e)
		{
			BatteryBluetoothHelper.ToggleBatteryVisibilityIconOnDashboardView();
		}

		public void SetView(ViewType viewType)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Invalid comparison between Unknown and I4
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Invalid comparison between Unknown and I4
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Invalid comparison between Unknown and I4
			currentViewType = viewType;
			BatteryBluetoothHelper.ViewType = viewType;
			canvasTools.ShowElementsInView(((Panel)background).Children, viewType);
			UpdateSkuColor();
			ShowHideSwapMessage(SwitchPrimaryButtons);
			double num;
			double height2;
			if ((int)viewType != 1)
			{
				if ((int)viewType == 64)
				{
					Canvas canvas_image = Canvas_image;
					Canvas val = layout;
					num = (((FrameworkElement)background).Height = ((FrameworkElement)background_Top).Height);
					height2 = (((FrameworkElement)val).Height = num);
					((FrameworkElement)canvas_image).Height = height2;
					Canvas canvas_image2 = Canvas_image;
					Canvas val2 = layout;
					num = (((FrameworkElement)background).Width = ((FrameworkElement)background_Top).Width);
					height2 = (((FrameworkElement)val2).Width = num);
					((FrameworkElement)canvas_image2).Width = height2;
					return;
				}
				if ((int)viewType == 128)
				{
					Canvas canvas_image3 = Canvas_image;
					Canvas val3 = layout;
					num = (((FrameworkElement)background).Height = ((FrameworkElement)background_Preview).Height);
					height2 = (((FrameworkElement)val3).Height = num);
					((FrameworkElement)canvas_image3).Height = height2;
					Canvas canvas_image4 = Canvas_image;
					Canvas val4 = layout;
					num = (((FrameworkElement)background).Width = ((FrameworkElement)background_Preview).Width);
					height2 = (((FrameworkElement)val4).Width = num);
					((FrameworkElement)canvas_image4).Width = height2;
					return;
				}
			}
			Canvas canvas_image5 = Canvas_image;
			Canvas val5 = layout;
			num = (((FrameworkElement)background).Height = ((FrameworkElement)background_Top).Height);
			height2 = (((FrameworkElement)val5).Height = num);
			((FrameworkElement)canvas_image5).Height = height2;
			Canvas canvas_image6 = Canvas_image;
			Canvas val6 = layout;
			num = (((FrameworkElement)background).Width = ((FrameworkElement)background_Top).Width);
			height2 = (((FrameworkElement)val6).Width = num);
			((FrameworkElement)canvas_image6).Width = height2;
		}

		public ViewType ShowViewByLed(int led)
		{
			return (ViewType)1;
		}

		public void SetInterface(int interfaceId)
		{
			if (this.interfaceId != interfaceId)
			{
				this.interfaceId = interfaceId;
				ShowHideSwapMessage(SwitchPrimaryButtons, interfaceId);
				UpdateSkuColor();
			}
			BatteryBluetoothHelper.UpdateBatteryIconsVisibility();
		}

		private void OnSettingsPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			switch (e.PropertyName)
			{
			case "BatteryLevel":
				BatteryBluetoothHelper.CurrentBatteryLevel = settingUserControl.BatteryLevel;
				break;
			case "IsWireless":
				BatteryBluetoothHelper.IsWirelessConnected = settingUserControl.IsWireless;
				if (BatteryBluetoothHelper.IsWirelessConnected)
				{
					BatteryBluetoothHelper.IsBatteryCharging = false;
					BatteryBluetoothHelper.IsBatteryQuickCharging = false;
				}
				break;
			case "IsBatteryCharging":
				BatteryBluetoothHelper.IsBatteryCharging = settingUserControl.IsBatteryCharging;
				break;
			case "IsBatteryChargingQCMode":
				BatteryBluetoothHelper.IsBatteryQuickCharging = settingUserControl.IsBatteryChargingQCMode;
				break;
			case "IsEnduranceModeON":
				BatteryBluetoothHelper.IsBatterySaverModeOn = settingUserControl.IsEnduranceModeON;
				break;
			case "IsSystemThemeEditing":
			{
				CanvasTools canvasTools = this.canvasTools;
				Canvas val = layoutKeys;
				canvasTools.UpdateLeftRightCalloutZonesVisibility((val != null) ? ((Panel)val).Children : null, settingUserControl.IsSystemThemeEditing);
				break;
			}
			}
		}

		private void OnMessageRecivedEvent(object sender, string message)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			try
			{
				dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
				{
					ProcessMessage(message);
				}));
			}
			catch (Exception)
			{
			}
		}

		private void ProcessMessage(string message)
		{
			try
			{
				if (message != null && message.Contains("response:GetDeviceColor:"))
				{
					string[] array = message.Split(':', StringSplitOptions.TrimEntries);
					if (array.Length != 3)
					{
						return;
					}
					int.TryParse(array[2], out var result);
					isSkuColorResponseRecieved = true;
					if (result == 255 || result != (int)skuColor)
					{
						bool isSkuColorWhite = false;
						skuColor = (MOUSE_SKUCOLOR)result;
						if (skuColor == MOUSE_SKUCOLOR.White)
						{
							isSkuColorWhite = true;
						}
						UpdateSkuColor();
						assets.UpdateThumb(isSkuColorWhite);
					}
				}
				else if (message != null && message.Contains("response:GetBatteryLevelStatus:"))
				{
					string[] array2 = message.Split(':');
					if (array2.Length == 3)
					{
						int currentBatteryLevel = Convert.ToInt32(array2[2]);
						BatteryBluetoothHelper.CurrentBatteryLevel = currentBatteryLevel;
					}
				}
				else if (message != null && message.Contains("event:SwitchButtons:"))
				{
					string[] array3 = message.Split(':');
					if (array3.Length == 3)
					{
						SwitchPrimaryButtons = Convert.ToBoolean(array3[2]);
						ShowHideSwapMessage(SwitchPrimaryButtons);
						highLightPrimaryButton(SwitchPrimaryButtons);
					}
				}
				else if (message.Contains("response:GetEnduranceModeStatus:"))
				{
					string[] array4 = message.Split(':');
					if (array4.Length == 3)
					{
						Convert.ToBoolean(array4[2]);
						settingUserControl.EnableAutoEnduranceMode = Convert.ToBoolean(array4[2]);
						BatteryBluetoothHelper.IsBatterySaverModeOn = settingUserControl.IsEnduranceModeON;
					}
				}
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "ProcessMessage", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\ProMouseDongle_0x2120\\ProMouseDongle_0x2120_ModelUserControl.xaml.cs", 283);
				}
			}
		}

		private void LoadBatteryBluetoothPluginDetails()
		{
			if (plugin is IBatteryBluetoothManager batteryBluetoothManager)
			{
				BatteryBluetoothHelper = new BatteryBluetoothHelper();
				BatteryBluetoothHelper.SetPluginBatteryDefaults(batteryBluetoothManager.BatteryBluetoothProperties, batteryBluetoothManager.BatteryLevelStates);
				BatteryBluetoothHelper.BatteryTextIconSizes = batteryBluetoothManager.BatteryTextIconSizes;
				BatteryBluetoothHelper.CurrentBatteryLevel = settingUserControl.BatteryLevel;
				BatteryBluetoothHelper.IsBatterySaverModeOn = settingUserControl.IsEnduranceModeON;
				BatteryBluetoothHelper.IsBatteryCharging = settingUserControl.IsBatteryCharging;
				BatteryBluetoothHelper.IsBatteryQuickCharging = settingUserControl.IsBatteryChargingQCMode;
				BatteryBluetoothHelper.IsWirelessConnected = settingUserControl.IsWireless;
			}
		}

		private void ShowHideSwapMessage(bool switchButton, int interfaceId = 0)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between I4 and Unknown
			if (interfaceId == 2 && 1 == (int)currentViewType)
			{
				if (switchButton)
				{
					((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)0;
				}
				else
				{
					((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
				}
				highLightPrimaryButton(settingUserControl.SwitchButtons);
			}
			else
			{
				((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
			}
		}

		private void highLightPrimaryButton(bool switchButton)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			if ((UserControl)(object)settingUserControl == (UserControl)null)
			{
				return;
			}
			foreach (UIElement child in ((Panel)layoutKeys).Children)
			{
				if (!(child is Path))
				{
					continue;
				}
				Path val = (Path)child;
				if (val == (Path)null)
				{
					continue;
				}
				if (switchButton)
				{
					if (((FrameworkElement)val).Name.EndsWith("Key0002") || ((FrameworkElement)val).Name.EndsWith("Key00022"))
					{
						((UIElement)val).Opacity = 0.5;
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey002, (object)localeHelper.GetString("Left-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey002, (PlacementMode)2);
					}
					if (((FrameworkElement)val).Name.EndsWith("Key0001") || ((FrameworkElement)val).Name.EndsWith("Key00011"))
					{
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey001, (object)localeHelper.GetString("Right-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey001, (PlacementMode)2);
						((UIElement)val).Opacity = 1.0;
					}
				}
				else
				{
					if (((FrameworkElement)val).Name.EndsWith("Key0001") || ((FrameworkElement)val).Name.EndsWith("Key00011"))
					{
						((UIElement)val).Opacity = 0.5;
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey001, (object)localeHelper.GetString("Left-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey001, (PlacementMode)2);
					}
					if (((FrameworkElement)val).Name.EndsWith("Key0002") || ((FrameworkElement)val).Name.EndsWith("Key00022"))
					{
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey002, (object)localeHelper.GetString("Right-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey002, (PlacementMode)2);
						((UIElement)val).Opacity = 1.0;
					}
				}
			}
		}

		private Uri GetResourceUri(string relativePath)
		{
			return new Uri("ms-appx:///" + Path.GetDirectoryName(unescapeDataAssemblyPath).Replace("\\", "/") + relativePath);
		}

		public void UpdateSkuColor()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Invalid comparison between Unknown and I4
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			if (!isSkuColorResponseRecieved)
			{
				return;
			}
			if (skuColor == MOUSE_SKUCOLOR.White)
			{
				if ((int)currentViewType == 128)
				{
					((UIElement)background_Preview_White).Visibility = (Visibility)0;
					((UIElement)background_Preview).Visibility = (Visibility)1;
					((UIElement)background_Top).Visibility = (Visibility)1;
					((UIElement)background_Top_White).Visibility = (Visibility)1;
				}
				else
				{
					((UIElement)background_Top_White).Visibility = (Visibility)0;
					((UIElement)background_Top).Visibility = (Visibility)1;
					((UIElement)background_Preview_White).Visibility = (Visibility)1;
					((UIElement)background_Preview).Visibility = (Visibility)1;
				}
			}
			else if ((int)currentViewType == 128)
			{
				((UIElement)background_Preview).Visibility = (Visibility)0;
				((UIElement)background_Preview_White).Visibility = (Visibility)1;
				((UIElement)background_Top).Visibility = (Visibility)1;
				((UIElement)background_Top_White).Visibility = (Visibility)1;
			}
			else
			{
				((UIElement)background_Top).Visibility = (Visibility)0;
				((UIElement)background_Top_White).Visibility = (Visibility)1;
				((UIElement)background_Preview).Visibility = (Visibility)1;
				((UIElement)background_Preview_White).Visibility = (Visibility)1;
			}
		}

		private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		private void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		private bool SetProperty<T>(ref T originalValue, T newValue, [CallerMemberName] string propertyName = null)
		{
			if (object.Equals(originalValue, newValue))
			{
				return false;
			}
			originalValue = newValue;
			OnPropertyChanged(propertyName);
			return true;
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("ms-appx:///FX.Mouse/ProMouseDongle_0x2120/ProMouseDongle_0x2120_ModelUserControl.xaml");
				Application.LoadComponent((object)this, uri, (ComponentResourceLocation)1);
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void Connect(int connectionId, object target)
		{
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Expected Obj, but got Unknown
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				ModelUserControl = CastExtensions.As<UserControl>(target);
				break;
			case 2:
				UserControlMainGrid = CastExtensions.As<Grid>(target);
				((UIElement)UserControlMainGrid).PointerEntered += BatteryIndicators_PointerEntered;
				((UIElement)UserControlMainGrid).PointerExited += BatteryIndicators_PointerExited;
				break;
			case 3:
				BatteryStatusInformation = CastExtensions.As<Grid>(target);
				break;
			case 4:
				DeviceImage = CastExtensions.As<Viewbox>(target);
				break;
			case 5:
				Canvas_image = CastExtensions.As<Canvas>(target);
				break;
			case 6:
				layout = CastExtensions.As<Canvas>(target);
				break;
			case 7:
				call_out = CastExtensions.As<Canvas>(target);
				break;
			case 8:
				layout_Highlight_Preview = CastExtensions.As<Canvas>(target);
				break;
			case 9:
				layout_Highlight_DashboardPreview = CastExtensions.As<Canvas>(target);
				break;
			case 10:
				Highlight_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 11:
				Highlight_Preview = CastExtensions.As<Path>(target);
				break;
			case 12:
				CriticalBatteryIconHoverImagePreview = CastExtensions.As<Grid>(target);
				break;
			case 13:
				CriticalBatteryIconHoverText = CastExtensions.As<TextBlock>(target);
				break;
			case 14:
				CriticalBatteryHoverImage = CastExtensions.As<Path>(target);
				break;
			case 15:
				TextBlock = CastExtensions.As<Canvas>(target);
				break;
			case 16:
				TextBlock1 = CastExtensions.As<Canvas>(target);
				break;
			case 17:
				TextBlock2 = CastExtensions.As<Canvas>(target);
				break;
			case 18:
				background = CastExtensions.As<Canvas>(target);
				break;
			case 19:
				layoutKeys = CastExtensions.As<Canvas>(target);
				break;
			case 20:
				key001 = CastExtensions.As<Path>(target);
				break;
			case 21:
				key002 = CastExtensions.As<Path>(target);
				break;
			case 22:
				key003 = CastExtensions.As<Path>(target);
				break;
			case 23:
				key004 = CastExtensions.As<Path>(target);
				break;
			case 24:
				key005 = CastExtensions.As<Path>(target);
				break;
			case 25:
				key009 = CastExtensions.As<Path>(target);
				break;
			case 26:
				maskKey005 = CastExtensions.As<Path>(target);
				break;
			case 27:
				maskKey001 = CastExtensions.As<Path>(target);
				break;
			case 28:
				maskKey003 = CastExtensions.As<Path>(target);
				break;
			case 29:
				maskKey004 = CastExtensions.As<Path>(target);
				break;
			case 30:
				maskKey002 = CastExtensions.As<Path>(target);
				break;
			case 31:
				maskKey009 = CastExtensions.As<Path>(target);
				break;
			case 32:
				buttonMaskKey0002 = CastExtensions.As<Path>(target);
				break;
			case 33:
				buttonMaskKey00022 = CastExtensions.As<Path>(target);
				break;
			case 34:
				buttonMaskKey0001 = CastExtensions.As<Path>(target);
				break;
			case 35:
				buttonMaskKey00011 = CastExtensions.As<Path>(target);
				break;
			case 36:
				buttonMaskKey0003 = CastExtensions.As<Path>(target);
				break;
			case 37:
				buttonMaskKey0005 = CastExtensions.As<Path>(target);
				break;
			case 38:
				buttonMaskKey0004 = CastExtensions.As<Path>(target);
				break;
			case 39:
				buttonMaskKey0009 = CastExtensions.As<Path>(target);
				break;
			case 40:
				background_Preview = CastExtensions.As<Image>(target);
				break;
			case 41:
				background_Preview_White = CastExtensions.As<Image>(target);
				break;
			case 42:
				background_Top = CastExtensions.As<Image>(target);
				break;
			case 43:
				background_Top_White = CastExtensions.As<Image>(target);
				break;
			case 44:
				textSwitchPrimaryButtons = CastExtensions.As<TextBox>(target);
				break;
			case 45:
				GrdBatteryStatus = CastExtensions.As<Grid>(target);
				break;
			case 46:
				WireAndWirelessBatteryIconsPreview = CastExtensions.As<Grid>(target);
				break;
			case 47:
				FullBattery = CastExtensions.As<Path>(target);
				break;
			case 48:
				BatteryLevelFive = CastExtensions.As<Path>(target);
				break;
			case 49:
				BatteryLevelFour = CastExtensions.As<Path>(target);
				break;
			case 50:
				BatteryLevelThree = CastExtensions.As<Path>(target);
				break;
			case 51:
				BatteryLevelTwo = CastExtensions.As<Path>(target);
				break;
			case 52:
				BatteryLevelOne = CastExtensions.As<Path>(target);
				break;
			case 53:
				LowBatteryLevel = CastExtensions.As<Path>(target);
				break;
			case 54:
				CriticalBatteryLevel = CastExtensions.As<Path>(target);
				break;
			case 55:
				BatteryChargingIndicator = CastExtensions.As<Path>(target);
				break;
			case 56:
				BatteryChargingIndicatorQC = CastExtensions.As<Path>(target);
				break;
			case 57:
				UsbConnectionIcon = CastExtensions.As<Path>(target);
				break;
			case 58:
				DongleConnectionText = CastExtensions.As<TextBlock>(target);
				break;
			case 59:
				PipeSymbol = CastExtensions.As<TextBlock>(target);
				break;
			case 60:
				BatteryStatusText = CastExtensions.As<TextBlock>(target);
				break;
			}
			_contentLoaded = true;
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}
	}
	public sealed class ProMouseDongle_0x2120_Plugin : IAFXModelPlugin2, IAFXModelPlugin, IAFXModelActionReporter, IAFXModelPluginFirmwareNotifier, IAFXModelNotifier, IAFXModelPluginBatteryNotifier, IAFXModelNotifierInternal, ICombinedFWUpdateSupport, IBatteryBluetoothManager
	{
		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private Dictionary<int, ISettings> iSettings;

		private Dictionary<int, IMessaging> iMessagings;

		private bool isSystemThemeEditing;

		private ProMouseDongle_0x2120_Assets assets;

		[CompilerGenerated]
		private OnActionRequired m_ActionRequired;

		[CompilerGenerated]
		private OnReportProgress m_ActionProgress;

		[CompilerGenerated]
		private OnActionCompleted m_ActionCompleted;

		public string Model
		{
			get
			{
				return "0x2120_ProMouseDongle";
			}
			set
			{
			}
		}

		public string MarketingModel
		{
			get
			{
				return "Alienware Pro Wireless Gaming Mouse";
			}
			set
			{
			}
		}

		public BatteryBluetoothProperties BatteryBluetoothProperties { get; }

		public Dictionary<BatteryLevelState, int> BatteryLevelStates { get; }

		public Dictionary<ViewType, BatteryTextIconSizeMargin> BatteryTextIconSizes { get; }

		public bool IsCombinedFWUpdateSupported => true;

		public event OnActionRequired ActionRequired
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionRequired val = this.m_ActionRequired;
				OnActionRequired val2;
				do
				{
					val2 = val;
					OnActionRequired value2 = (OnActionRequired)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionRequired, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionRequired val = this.m_ActionRequired;
				OnActionRequired val2;
				do
				{
					val2 = val;
					OnActionRequired value2 = (OnActionRequired)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionRequired, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnReportProgress ActionProgress
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnReportProgress val = this.m_ActionProgress;
				OnReportProgress val2;
				do
				{
					val2 = val;
					OnReportProgress value2 = (OnReportProgress)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionProgress, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnReportProgress val = this.m_ActionProgress;
				OnReportProgress val2;
				do
				{
					val2 = val;
					OnReportProgress value2 = (OnReportProgress)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionProgress, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnActionCompleted ActionCompleted
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionCompleted val = this.m_ActionCompleted;
				OnActionCompleted val2;
				do
				{
					val2 = val;
					OnActionCompleted value2 = (OnActionCompleted)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionCompleted, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionCompleted val = this.m_ActionCompleted;
				OnActionCompleted val2;
				do
				{
					val2 = val;
					OnActionCompleted value2 = (OnActionCompleted)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionCompleted, value2, val2);
				}
				while (val != val2);
			}
		}

		public ProMouseDongle_0x2120_Plugin()
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ProMouseDongle_0x2120_Plugin Entered ", ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\ProMouseDongle_0x2120\\ProMouseDongle_0x2120_Plugin.cs", 41);
			}
			iSettings = new Dictionary<int, ISettings>();
			iMessagings = new Dictionary<int, IMessaging>();
			isSystemThemeEditing = true;
			assets = null;
			BatteryBluetoothProperties = new BatteryBluetoothProperties(isBluetoothSupported: false, isBatteryInfoBTModeSupported: false, isBatterySaverModeSupported: true, isBatteryChargingSupported: true, isBatteryQuickChargingSupported: true, 0);
			BatteryLevelStates = new Dictionary<BatteryLevelState, int>();
			BatteryTextIconSizes = new Dictionary<ViewType, BatteryTextIconSizeMargin>();
			InitializeBatteryBluetoothManagerProperties();
		}

		public IAssets LoadAssets(int instance)
		{
			if (assets == null)
			{
				assets = new ProMouseDongle_0x2120_Assets((IAFXModelPlugin)(object)this, instance);
			}
			return (IAssets)(object)assets;
		}

		public IMessaging LoadMessaging(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("LoadMessaging Entered - ProMouse", "LoadMessaging", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\ProMouseDongle_0x2120\\ProMouseDongle_0x2120_Plugin.cs", 65);
			}
			if (!iMessagings.ContainsKey(instance))
			{
				IMessaging val2 = (IMessaging)(object)new ProMouseDongle_0x2120_Messaging((IAFXModelPlugin)(object)this, instance);
				iMessagings.Add(instance, val2);
				return val2;
			}
			iMessagings.TryGetValue(instance, out var value);
			return value;
		}

		public ISettings LoadSettings(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("LoadSettings Entered - ProMouse", "LoadSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\ProMouseDongle_0x2120\\ProMouseDongle_0x2120_Plugin.cs", 84);
			}
			if (!iSettings.ContainsKey(instance))
			{
				ISettings val2 = (ISettings)(object)new ProMouseDongle_0x2120_Settings((IAFXModelPlugin)(object)this, instance);
				iSettings.Add(instance, val2);
				val2.View = (UserControl)(object)new MouseSettingsUserControl((IAFXModelPlugin)(object)this, instance, isSystemThemeEditing);
				return val2;
			}
			iSettings.TryGetValue(instance, out var value);
			return value;
		}

		public void ReportAction(int instance, int action)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ReportAction Entered - ProMouse", "ReportAction", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\ProMouseDongle_0x2120\\ProMouseDongle_0x2120_Plugin.cs", 104);
			}
			if (iSettings.ContainsKey(instance))
			{
				((MouseSettingsUserControl)(object)iSettings[instance].View).ReportAction(action);
			}
		}

		public void ReportThemeChanged(int instance, bool isSystemTheme)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ReportThemeChanged Entered - ProMouse", "ReportThemeChanged", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\ProMouseDongle_0x2120\\ProMouseDongle_0x2120_Plugin.cs", 115);
			}
			if (isSystemThemeEditing != isSystemTheme)
			{
				isSystemThemeEditing = isSystemTheme;
				if (iSettings.ContainsKey(instance))
				{
					((MouseSettingsUserControl)(object)iSettings[instance].View).ReportThemeChanged(isSystemThemeEditing);
				}
			}
		}

		private void InitializeBatteryBluetoothManagerProperties()
		{
			//IL_0474: Unknown result type (might be due to invalid IL or missing references)
			//IL_053a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Invalid comparison between Unknown and I4
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Invalid comparison between Unknown and I4
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Invalid comparison between Unknown and I4
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			foreach (object value in Enum.GetValues(typeof(BatteryLevelState)))
			{
				if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_ONE)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 40;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_TWO)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 60;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_THREE)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 80;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_FOUR)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 90;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_FIVE)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 99;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_FULL)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 100;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LOW)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 20;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_CRITICALLY_LOW)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 3;
				}
				else
				{
					BatteryLevelStates[(BatteryLevelState)value] = 0;
				}
			}
			foreach (object value2 in Enum.GetValues(typeof(ViewType)))
			{
				if (value2 is ViewType val)
				{
					if ((int)val == 1)
					{
						BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
						{
							TextFontSize = Convert.ToDouble("20"),
							BatteryIconHeight = 18.0,
							BatteryIconWidth = 40.0,
							BluetoothIconHeight = 20.0,
							BluetoothIconWidth = 12.0,
							BatterySaverIconHeight = 13.0,
							BatterySaverIconWidth = 31.0,
							BatteryCriticalHoveroverFontSize = 30.0,
							BatteryCriticalHoveroverHeight = 27.9,
							BatteryCriticalHoveroverWidth = 49.95,
							Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
							BatteryDetailsHeight = 50.0
						};
						continue;
					}
					if ((int)val == 64)
					{
						BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
						{
							TextFontSize = Convert.ToDouble("11"),
							BatteryIconHeight = 9.9,
							BatteryIconWidth = 22.0,
							BluetoothIconHeight = 11.0,
							BluetoothIconWidth = 6.6,
							BatterySaverIconHeight = 7.15,
							BatterySaverIconWidth = 17.05,
							BatteryCriticalHoveroverFontSize = 20.0,
							BatteryCriticalHoveroverHeight = 20.46,
							BatteryCriticalHoveroverWidth = 36.63,
							Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
							BatteryDetailsHeight = 30.0
						};
						continue;
					}
					if ((int)val == 128)
					{
						BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
						{
							TextFontSize = Convert.ToDouble("15"),
							BatteryIconHeight = 13.5,
							BatteryIconWidth = 30.0,
							BluetoothIconHeight = 15.0,
							BluetoothIconWidth = 9.0,
							BatterySaverIconHeight = 9.75,
							BatterySaverIconWidth = 23.25,
							BatteryCriticalHoveroverFontSize = 150.0,
							BatteryCriticalHoveroverHeight = 180.0,
							BatteryCriticalHoveroverWidth = 350.0,
							Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
							BatteryDetailsHeight = 40.0
						};
						continue;
					}
				}
				BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
				{
					TextFontSize = Convert.ToDouble("20"),
					BatteryIconHeight = 18.0,
					BatteryIconWidth = 40.0,
					BluetoothIconHeight = 20.0,
					BluetoothIconWidth = 12.0,
					BatterySaverIconHeight = 13.0,
					BatterySaverIconWidth = 31.0,
					BatteryCriticalHoveroverFontSize = 30.0,
					BatteryCriticalHoveroverHeight = 37.2,
					BatteryCriticalHoveroverWidth = 66.6,
					Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
					BatteryDetailsHeight = 30.0
				};
			}
		}

		public bool IsBatteryRechargeable(int instance)
		{
			return true;
		}

		public int GetBatteryLevel(int instance)
		{
			if (iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)iSettings[instance].View).BatteryLevel;
			}
			return 100;
		}

		public BatteryStates GetBatteryState(int instance)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)iSettings[instance].View).BatteryState;
			}
			return (BatteryStates)0;
		}

		public string GetCurrentFirmwareVersion(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("GetCurrentFirmwareVersion Entered - ProMouse", "GetCurrentFirmwareVersion", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\ProMouseDongle_0x2120\\ProMouseDongle_0x2120_Plugin.cs", 267);
			}
			if (iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)iSettings[instance].View).CurrentFirmwareVersion;
			}
			return "";
		}

		public string GetNewFirmwareVersion(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("GetNewFirmwareVersion Entered - ProMouse", "GetNewFirmwareVersion", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\ProMouseDongle_0x2120\\ProMouseDongle_0x2120_Plugin.cs", 281);
			}
			if (iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)iSettings[instance].View).NewFirmwareVersion;
			}
			return "";
		}

		public void FireActionCompleted(int instance, int actionType)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionCompleted Entered - ProMouse", "FireActionCompleted", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\ProMouseDongle_0x2120\\ProMouseDongle_0x2120_Plugin.cs", 298);
			}
			this.m_ActionCompleted.Invoke((object)this, instance, actionType);
		}

		public void FireActionProgress(int instance, int actionType, int progress)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionProgress Entered - ProMouse", "FireActionProgress", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\ProMouseDongle_0x2120\\ProMouseDongle_0x2120_Plugin.cs", 304);
			}
			this.m_ActionProgress.Invoke((object)this, instance, actionType, progress);
		}

		public void FireActionRequired(int instance, int actionType)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionRequired Entered - ProMouse", "FireActionRequired", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\ProMouseDongle_0x2120\\ProMouseDongle_0x2120_Plugin.cs", 310);
			}
			OnActionRequired val2 = this.m_ActionRequired;
			if (val2 != null)
			{
				val2.Invoke((object)this, instance, actionType);
			}
		}
	}
}
namespace FX.Mouse.ProMouseDongle_0x2120.Classes
{
	public sealed class ProMouseDongle_0x2120_Assets : IAssets3, IAssets2, IAssets
	{
		private bool _isSkuColorWhite;

		[CompilerGenerated]
		private OnViewChangeRequested m_ViewChangeRequested;

		[CompilerGenerated]
		private OnThumbnailChanged m_ThumbnailChanged;

		public int Instance { get; set; }

		public IAFXModelPlugin Plugin { get; set; }

		public event OnViewChangeRequested ViewChangeRequested
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnViewChangeRequested val = this.m_ViewChangeRequested;
				OnViewChangeRequested val2;
				do
				{
					val2 = val;
					OnViewChangeRequested value2 = (OnViewChangeRequested)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ViewChangeRequested, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnViewChangeRequested val = this.m_ViewChangeRequested;
				OnViewChangeRequested val2;
				do
				{
					val2 = val;
					OnViewChangeRequested value2 = (OnViewChangeRequested)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ViewChangeRequested, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnThumbnailChanged ThumbnailChanged
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnThumbnailChanged val = this.m_ThumbnailChanged;
				OnThumbnailChanged val2;
				do
				{
					val2 = val;
					OnThumbnailChanged value2 = (OnThumbnailChanged)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ThumbnailChanged, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnThumbnailChanged val = this.m_ThumbnailChanged;
				OnThumbnailChanged val2;
				do
				{
					val2 = val;
					OnThumbnailChanged value2 = (OnThumbnailChanged)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ThumbnailChanged, value2, val2);
				}
				while (val != val2);
			}
		}

		public ProMouseDongle_0x2120_Assets(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public ViewType GetSupportedViewTypes()
		{
			return (ViewType)193;
		}

		public Image GetViewThumb(ViewType viewType)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Invalid comparison between Unknown and I4
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Expected Obj, but got Unknown
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected Obj, but got Unknown
			string path = Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().Location).Path);
			string text;
			if ((int)viewType != 1 && (int)viewType != 4 && (int)viewType != 64)
			{
				text = null;
			}
			else
			{
				text = (_isSkuColorWhite ? ("ms-appx:///" + Path.GetDirectoryName(path).Replace("\\", "/") + "/FX.Mouse/ProMouseDongle_0x2120/Assets/mouse_top_white_thumb.png") : ("ms-appx:///" + Path.GetDirectoryName(path).Replace("\\", "/") + "/FX.Mouse/ProMouseDongle_0x2120/Assets/mouse_top_thumb.png"));
			}
			if (text != null)
			{
				BitmapImage source = new BitmapImage(new Uri(text));
				return new Image
				{
					Source = (ImageSource)(object)source
				};
			}
			return new Image();
		}

		public void UpdateThumb(bool isSkuColorWhite)
		{
			if (_isSkuColorWhite != isSkuColorWhite)
			{
				_isSkuColorWhite = isSkuColorWhite;
				this.m_ThumbnailChanged.Invoke((object)this);
			}
		}

		public void UpdateView(ViewType viewType)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			this.m_ViewChangeRequested.Invoke((object)this, viewType);
		}

		public UserControl LoadModelUserControl(KeyboardLayout keybdLayout)
		{
			return (UserControl)(object)new ProMouseDongle_0x2120_ModelUserControl(Plugin, Instance, this);
		}
	}
	public sealed class ProMouseDongle_0x2120_Messaging : IMessagingInternal, IMessaging
	{
		[CompilerGenerated]
		private OnSendMessage m_SendMessage;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		public int Instance { get; set; }

		public IAFXModelPlugin Plugin { get; set; }

		public event MessageRecivedEventHandler MessageRecivedEvent;

		public event OnSendMessage SendMessage
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSendMessage val = this.m_SendMessage;
				OnSendMessage val2;
				do
				{
					val2 = val;
					OnSendMessage value2 = (OnSendMessage)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SendMessage, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSendMessage val = this.m_SendMessage;
				OnSendMessage val2;
				do
				{
					val2 = val;
					OnSendMessage value2 = (OnSendMessage)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SendMessage, value2, val2);
				}
				while (val != val2);
			}
		}

		public ProMouseDongle_0x2120_Messaging(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public void FireSendMessage(string message)
		{
			OnSendMessage val = this.m_SendMessage;
			if (val != null)
			{
				val.Invoke((object)this, message);
			}
		}

		public void MessageRecived(string message)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			try
			{
				dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
				{
					MessageRecivedEvent(this, message);
				}));
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "MessageRecived", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\ProMouseDongle_0x2120\\Classes\\ProMouseDongle_0x2120_Messaging.cs", 50);
				}
			}
		}
	}
	public sealed class ProMouseDongle_0x2120_Settings : ISettingsInternal, ISettings
	{
		[CompilerGenerated]
		private OnSettingChanged m_SettingChanged;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public UserControl View { get; set; }

		public int Instance { get; set; }

		public IAFXModelPlugin Plugin { get; set; }

		public event OnSettingChanged SettingChanged
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSettingChanged val = this.m_SettingChanged;
				OnSettingChanged val2;
				do
				{
					val2 = val;
					OnSettingChanged value2 = (OnSettingChanged)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SettingChanged, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSettingChanged val = this.m_SettingChanged;
				OnSettingChanged val2;
				do
				{
					val2 = val;
					OnSettingChanged value2 = (OnSettingChanged)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SettingChanged, value2, val2);
				}
				while (val != val2);
			}
		}

		public ProMouseDongle_0x2120_Settings(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public void FireSettingChanged(IDictionary<string, string> settings)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireSettingChanged Entered - ProMouse", "FireSettingChanged", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\ProMouseDongle_0x2120\\Classes\\ProMouseDongle_0x2120_Settings.cs", 35);
			}
			SettingsChangedEventArgs e = new SettingsChangedEventArgs
			{
				Settings = settings
			};
			OnSettingChanged val2 = this.m_SettingChanged;
			if (val2 != null)
			{
				val2.Invoke((object)this, e);
			}
		}

		public IDictionary<string, string> GetSettings()
		{
			return ((MouseSettingsUserControl)(object)View).GetSettings();
		}

		public void LoadDefaults()
		{
			((MouseSettingsUserControl)(object)View).LoadDefaults();
		}

		public void SetSettings(IDictionary<string, string> settings)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("SetSettings Entered - ProMouse", "SetSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\ProMouseDongle_0x2120\\Classes\\ProMouseDongle_0x2120_Settings.cs", 54);
			}
			((MouseSettingsUserControl)(object)View).SetSettings(settings);
		}
	}
}
namespace FX.Mouse.MouseCommon.Enums
{
	internal enum TabInterface
	{
		Macro = 2
	}
	internal enum MOUSE_SKUCOLOR
	{
		NotSupported = 255,
		Dark_Gray = 0,
		White = 1
	}
}
namespace FX.Mouse.Common
{
	public class Constants
	{
		public const int CRITICAL_BATTERY_LEVEL = 3;

		public const int LOW_BATTERY_LEVEL = 10;

		public const int OPTIMUM_BATTERY_LEVEL = 50;

		public const int FULL_BATTERY_LEVEL = 100;

		public const double BATTERY_LAYOUT_OPACITY = 0.65;

		public const int PRMY_BUTTON_HIGHLIGHT_A = 255;

		public const int PRMY_BUTTON_HIGHLIGHT_R = 0;

		public const int PRMY_BUTTON_HIGHLIGHT_G = 255;

		public const int PRMY_BUTTON_HIGHLIGHT_B = 93;

		public const string TEN = "10";

		public const string FIFTEEN = "15";

		public const string THIRTY = "30";

		public const string FOURTYFIVE = "45";

		public const string SIXTY = "60";

		public const string NINTY = "90";

		public const string POINTFIVEMM = "0.50 mm";

		public const string ONEMM = "1.00 mm";

		public const string ONRPOINTFIVEMM = "1.50 mm";

		public const string TWOMM = "2.00 mm";

		public const string ONETWOFIVE = "125 Hz";

		public const string TWOFIVEZERO = "250 Hz";

		public const string FIVEZEROZERO = "500 Hz";

		public const string ONEZEROZEROZERO = "1000 Hz";

		public const string TWOZEROZEROZERO = "2000 Hz";

		public const string FOURZEROZEROZERO = "4000 Hz";

		public const string EIGHTZEROZEROZERO = "8000 Hz";

		public const string GREGOR_MODEL = "0x4e9d_Gregor";

		public const string SNOW_MODEL = "0x4e9e_Snow";

		public const string TYRION_MODEL = "0x4e9f_Tyrion";

		public const string GREGOR_DONGLE_MODEL = "0x4ec0_GregorDongle";

		public const string GREGOR_DONGEL_MARKETING_MODEL = "Alienware 610M";

		public const string AW320M_MODEL = "0x302a_AW320M";

		public const string AW320M_MARKETING_MODEL = "Alienware 320M";

		public const string SNOW_MARKETING_MODEL = "Alienware 510M";

		public const string AW620M_MODEL = "0x302D_AW620MDongle";

		public const string AW620M_MARKETING_MODEL = "Alienware 620M";

		public const string AW720M_MODEL = "0x3029_AW720MDongle";

		public const string AW720M_MARKETING_MODEL = "Alienware 720M";

		public const string AW720M_DONGLE_MODEL = "0x3029_AW720MDongle";

		public const string PROMOUSE_MODEL = "0x2120_ProMouseDongle";

		public const string PROMOUSE_MARKETING_MODEL = "Alienware Pro Wireless Gaming Mouse";
	}
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
	[WinRTExposedType(typeof(FX_Mouse_AW620M_0x302D_AW620M_0x302D_ModelUserControlWinRTTypeDetails))]
	public sealed class MouseSettingsUserControl : UserControl, INotifyPropertyChanged, IComponentConnector
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private interface IMouseSettingsUserControl_Bindings
		{
			void Initialize();

			void Update();

			void StopTracking();

			void DisconnectUnloadedObject(int connectionId);
		}

		private interface IMouseSettingsUserControl_BindingsScopeConnector
		{
			WeakReference Parent { get; set; }

			bool ContainsElement(int connectionId);

			void RegisterForElementConnection(int connectionId, IComponentConnector connector);
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private static class XamlBindingSetters
		{
			public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
			{
				obj.IsEnabled = value;
			}

			public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				obj.Visibility = value;
			}

			public static void Set_Microsoft_UI_Xaml_Documents_Run_Text(Run obj, string value, string targetNullValue)
			{
				if (value == null && targetNullValue != null)
				{
					value = targetNullValue;
				}
				obj.Text = value ?? string.Empty;
			}

			public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(ToggleButton obj, bool? value, string targetNullValue)
			{
				if (!value.HasValue && targetNullValue != null)
				{
					value = (bool)XamlBindingHelper.ConvertValue(typeof(bool), (object)targetNullValue);
				}
				obj.IsChecked = value;
			}

			public static void Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(ToggleSwitch obj, bool value)
			{
				obj.IsOn = value;
			}

			public static void Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(RangeBase obj, double value)
			{
				obj.Value = value;
			}

			public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
			{
				if (value == null && targetNullValue != null)
				{
					value = XamlBindingHelper.ConvertValue(typeof(object), (object)targetNullValue);
				}
				obj.ItemsSource = value;
			}

			public static void Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(Selector obj, int value)
			{
				obj.SelectedIndex = value;
			}

			public static void Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Minimum(RangeBase obj, double value)
			{
				obj.Minimum = value;
			}

			public static void Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Maximum(RangeBase obj, double value)
			{
				obj.Maximum = value;
			}

			public static void Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(Selector obj, object value, string targetNullValue)
			{
				if (value == null && targetNullValue != null)
				{
					value = XamlBindingHelper.ConvertValue(typeof(object), (object)targetNullValue);
				}
				obj.SelectedItem = value;
			}

			public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
			{
				if (value == null && targetNullValue != null)
				{
					value = targetNullValue;
				}
				obj.Text = value ?? string.Empty;
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
		[WinRTExposedType(typeof(FX_Mouse_Common_MouseSettingsUserControl_MouseSettingsUserControl_obj1_BindingsWinRTTypeDetails))]
		private class MouseSettingsUserControl_obj1_Bindings : IComponentConnector, IMouseSettingsUserControl_Bindings
		{
			[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
			[DebuggerNonUserCode]
			private class MouseSettingsUserControl_obj1_BindingsTracking
			{
				private WeakReference<MouseSettingsUserControl_obj1_Bindings> weakRefToBindingObj;

				private ObservableCollection<ReportRate> cache_ReportRate2Values;

				private ObservableCollection<ReportRate> cache_ReportRate3Values;

				private ObservableCollection<ReportRate> cache_ReportRate4Values;

				private ObservableCollection<ReportRate> cache_ReportRate5Values;

				private ObservableCollection<ReportRate> cache_ReportRate2RFValues;

				private ObservableCollection<ReportRate> cache_ReportRate3RFValues;

				private ObservableCollection<ReportRate> cache_ReportRate4RFValues;

				private ObservableCollection<ReportRate> cache_ReportRate5RFValues;

				public MouseSettingsUserControl_obj1_BindingsTracking(MouseSettingsUserControl_obj1_Bindings obj)
				{
					weakRefToBindingObj = new WeakReference<MouseSettingsUserControl_obj1_Bindings>(obj);
				}

				public MouseSettingsUserControl_obj1_Bindings TryGetBindingObject()
				{
					MouseSettingsUserControl_obj1_Bindings target = null;
					if (weakRefToBindingObj != null)
					{
						weakRefToBindingObj.TryGetTarget(out target);
						if (target == null)
						{
							weakRefToBindingObj = null;
							ReleaseAllListeners();
						}
					}
					return target;
				}

				public void ReleaseAllListeners()
				{
					UpdateChildListeners_(null);
					UpdateChildListeners_ReportRate2Values(null);
					UpdateChildListeners_ReportRate3Values(null);
					UpdateChildListeners_ReportRate4Values(null);
					UpdateChildListeners_ReportRate5Values(null);
					UpdateChildListeners_ReportRate2RFValues(null);
					UpdateChildListeners_ReportRate3RFValues(null);
					UpdateChildListeners_ReportRate4RFValues(null);
					UpdateChildListeners_ReportRate5RFValues(null);
				}

				public void PropertyChanged_(object sender, PropertyChangedEventArgs e)
				{
					MouseSettingsUserControl_obj1_Bindings mouseSettingsUserControl_obj1_Bindings = TryGetBindingObject();
					if (mouseSettingsUserControl_obj1_Bindings == null)
					{
						return;
					}
					string propertyName = e.PropertyName;
					MouseSettingsUserControl mouseSettingsUserControl = sender as MouseSettingsUserControl;
					if (string.IsNullOrEmpty(propertyName))
					{
						if ((UserControl)(object)mouseSettingsUserControl != (UserControl)null)
						{
							mouseSettingsUserControl_obj1_Bindings.Update_DisableWindowsOSSettings(mouseSettingsUserControl.DisableWindowsOSSettings, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_IsSystemThemeEditing(mouseSettingsUserControl.IsSystemThemeEditing, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_IsNewFirmwareVersionAvailable(mouseSettingsUserControl.IsNewFirmwareVersionAvailable, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_NewFirmwareVersion(mouseSettingsUserControl.NewFirmwareVersion, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_CurrentFirmwareVersion(mouseSettingsUserControl.CurrentFirmwareVersion, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_IsWireless(mouseSettingsUserControl.IsWireless, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_IsNewWirelessDeviceFirmwareVersionAvailable(mouseSettingsUserControl.IsNewWirelessDeviceFirmwareVersionAvailable, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_NewWirelessDeviceFirmwareVersion(mouseSettingsUserControl.NewWirelessDeviceFirmwareVersion, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_CurrentWirelessDeviceFirmwareVersion(mouseSettingsUserControl.CurrentWirelessDeviceFirmwareVersion, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_SleepModeWokeup(mouseSettingsUserControl.SleepModeWokeup, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_MouseMove(mouseSettingsUserControl.MouseMove, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_ButtonPress(mouseSettingsUserControl.ButtonPress, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_EnduranceModeStatus(mouseSettingsUserControl.EnduranceModeStatus, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_EnduranceModeThreshold(mouseSettingsUserControl.EnduranceModeThreshold, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_SupportSurfaceCalib(mouseSettingsUserControl.SupportSurfaceCalib, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_LODSelectedIndex(mouseSettingsUserControl.LODSelectedIndex, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_SeparateXYValues(mouseSettingsUserControl.SeparateXYValues, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI1X(mouseSettingsUserControl.DPI1X, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI1Y(mouseSettingsUserControl.DPI1Y, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI2X(mouseSettingsUserControl.DPI2X, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI2Y(mouseSettingsUserControl.DPI2Y, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI3X(mouseSettingsUserControl.DPI3X, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI3Y(mouseSettingsUserControl.DPI3Y, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI4X(mouseSettingsUserControl.DPI4X, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI4Y(mouseSettingsUserControl.DPI4Y, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI5X(mouseSettingsUserControl.DPI5X, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI5Y(mouseSettingsUserControl.DPI5Y, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI1_XYMIN(mouseSettingsUserControl.DPI1_XYMIN, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI1_XYMAX(mouseSettingsUserControl.DPI1_XYMAX, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI1XYSliderEnabled(mouseSettingsUserControl.DPI1XYSliderEnabled, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI1XY(mouseSettingsUserControl.DPI1XY, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPIXYMIN(mouseSettingsUserControl.DPIXYMIN, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPIXYMAX(mouseSettingsUserControl.DPIXYMAX, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI2XYSliderEnabled(mouseSettingsUserControl.DPI2XYSliderEnabled, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI2XY(mouseSettingsUserControl.DPI2XY, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI3XYSliderEnabled(mouseSettingsUserControl.DPI3XYSliderEnabled, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI3XY(mouseSettingsUserControl.DPI3XY, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI4XYSliderEnabled(mouseSettingsUserControl.DPI4XYSliderEnabled, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI4XY(mouseSettingsUserControl.DPI4XY, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI5XYSliderEnabled(mouseSettingsUserControl.DPI5XYSliderEnabled, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI5XY(mouseSettingsUserControl.DPI5XY, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex2ReportRate(mouseSettingsUserControl.SelectedIndex2ReportRate, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_ReportRate2Values(mouseSettingsUserControl.ReportRate2Values, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex3ReportRate(mouseSettingsUserControl.SelectedIndex3ReportRate, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_ReportRate3Values(mouseSettingsUserControl.ReportRate3Values, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex4ReportRate(mouseSettingsUserControl.SelectedIndex4ReportRate, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_ReportRate4Values(mouseSettingsUserControl.ReportRate4Values, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex5ReportRate(mouseSettingsUserControl.SelectedIndex5ReportRate, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_ReportRate5Values(mouseSettingsUserControl.ReportRate5Values, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex2RFReportRate(mouseSettingsUserControl.SelectedIndex2RFReportRate, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_ReportRate2RFValues(mouseSettingsUserControl.ReportRate2RFValues, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex3RFReportRate(mouseSettingsUserControl.SelectedIndex3RFReportRate, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_ReportRate3RFValues(mouseSettingsUserControl.ReportRate3RFValues, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex4RFReportRate(mouseSettingsUserControl.SelectedIndex4RFReportRate, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_ReportRate4RFValues(mouseSettingsUserControl.ReportRate4RFValues, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex5RFReportRate(mouseSettingsUserControl.SelectedIndex5RFReportRate, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_ReportRate5RFValues(mouseSettingsUserControl.ReportRate5RFValues, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI1(mouseSettingsUserControl.DPI1, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI2(mouseSettingsUserControl.DPI2, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI3(mouseSettingsUserControl.DPI3, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI4(mouseSettingsUserControl.DPI4, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DPI5(mouseSettingsUserControl.DPI5, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_LOD(mouseSettingsUserControl.LOD, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_Scroll(mouseSettingsUserControl.Scroll, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_DoubleClick(mouseSettingsUserControl.DoubleClick, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_SleepTimer(mouseSettingsUserControl.SleepTimer, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_SleepTimerSelectedIndex(mouseSettingsUserControl.SleepTimerSelectedIndex, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_SwitchButtons(mouseSettingsUserControl.SwitchButtons, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_EnableMouseAcceleration(mouseSettingsUserControl.EnableMouseAcceleration, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_PollingRateDelay(mouseSettingsUserControl.PollingRateDelay, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_PollingRateDelaySelectedIndex(mouseSettingsUserControl.PollingRateDelaySelectedIndex, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_EnableLightingPowerSaving(mouseSettingsUserControl.EnableLightingPowerSaving, 1073741824);
							mouseSettingsUserControl_obj1_Bindings.Update_EnableAutoEnduranceMode(mouseSettingsUserControl.EnableAutoEnduranceMode, 1073741824);
						}
					}
					else
					{
						if (propertyName == null)
						{
							return;
						}
						switch (propertyName.Length)
						{
						case 24:
							switch (propertyName[13])
							{
							case 's':
								if (propertyName == "DisableWindowsOSSettings" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DisableWindowsOSSettings(mouseSettingsUserControl.DisableWindowsOSSettings, 1073741824);
								}
								break;
							case '2':
								if (propertyName == "SelectedIndex2ReportRate" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex2ReportRate(mouseSettingsUserControl.SelectedIndex2ReportRate, 1073741824);
								}
								break;
							case '3':
								if (propertyName == "SelectedIndex3ReportRate" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex3ReportRate(mouseSettingsUserControl.SelectedIndex3ReportRate, 1073741824);
								}
								break;
							case '4':
								if (propertyName == "SelectedIndex4ReportRate" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex4ReportRate(mouseSettingsUserControl.SelectedIndex4ReportRate, 1073741824);
								}
								break;
							case '5':
								if (propertyName == "SelectedIndex5ReportRate" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex5ReportRate(mouseSettingsUserControl.SelectedIndex5ReportRate, 1073741824);
								}
								break;
							}
							break;
						case 29:
							switch (propertyName[0])
							{
							case 'I':
								if (propertyName == "IsNewFirmwareVersionAvailable" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_IsNewFirmwareVersionAvailable(mouseSettingsUserControl.IsNewFirmwareVersionAvailable, 1073741824);
								}
								break;
							case 'P':
								if (propertyName == "PollingRateDelaySelectedIndex" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_PollingRateDelaySelectedIndex(mouseSettingsUserControl.PollingRateDelaySelectedIndex, 1073741824);
								}
								break;
							}
							break;
						case 22:
							switch (propertyName[0])
							{
							case 'C':
								if (propertyName == "CurrentFirmwareVersion" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_CurrentFirmwareVersion(mouseSettingsUserControl.CurrentFirmwareVersion, 1073741824);
								}
								break;
							case 'E':
								if (propertyName == "EnduranceModeThreshold" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_EnduranceModeThreshold(mouseSettingsUserControl.EnduranceModeThreshold, 1073741824);
								}
								break;
							}
							break;
						case 10:
							switch (propertyName[8])
							{
							case 's':
								if (propertyName == "IsWireless" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_IsWireless(mouseSettingsUserControl.IsWireless, 1073741824);
								}
								break;
							case 'I':
								if (propertyName == "DPI1_XYMIN" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI1_XYMIN(mouseSettingsUserControl.DPI1_XYMIN, 1073741824);
								}
								break;
							case 'A':
								if (propertyName == "DPI1_XYMAX" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI1_XYMAX(mouseSettingsUserControl.DPI1_XYMAX, 1073741824);
								}
								break;
							case 'e':
								if (propertyName == "SleepTimer" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_SleepTimer(mouseSettingsUserControl.SleepTimer, 1073741824);
								}
								break;
							}
							break;
						case 11:
							switch (propertyName[0])
							{
							case 'B':
								if (propertyName == "ButtonPress" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_ButtonPress(mouseSettingsUserControl.ButtonPress, 1073741824);
								}
								break;
							case 'D':
								if (propertyName == "DoubleClick" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DoubleClick(mouseSettingsUserControl.DoubleClick, 1073741824);
								}
								break;
							}
							break;
						case 19:
							switch (propertyName[3])
							{
							case 'u':
								if (propertyName == "EnduranceModeStatus" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_EnduranceModeStatus(mouseSettingsUserControl.EnduranceModeStatus, 1073741824);
								}
								break;
							case 'p':
								if (propertyName == "SupportSurfaceCalib" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_SupportSurfaceCalib(mouseSettingsUserControl.SupportSurfaceCalib, 1073741824);
								}
								break;
							case '1':
								if (propertyName == "DPI1XYSliderEnabled" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI1XYSliderEnabled(mouseSettingsUserControl.DPI1XYSliderEnabled, 1073741824);
								}
								break;
							case '2':
								if (propertyName == "DPI2XYSliderEnabled" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI2XYSliderEnabled(mouseSettingsUserControl.DPI2XYSliderEnabled, 1073741824);
								}
								break;
							case '3':
								if (propertyName == "DPI3XYSliderEnabled" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI3XYSliderEnabled(mouseSettingsUserControl.DPI3XYSliderEnabled, 1073741824);
								}
								break;
							case '4':
								if (propertyName == "DPI4XYSliderEnabled" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI4XYSliderEnabled(mouseSettingsUserControl.DPI4XYSliderEnabled, 1073741824);
								}
								break;
							case '5':
								if (propertyName == "DPI5XYSliderEnabled" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI5XYSliderEnabled(mouseSettingsUserControl.DPI5XYSliderEnabled, 1073741824);
								}
								break;
							case 'o':
								switch (propertyName)
								{
								case "ReportRate2RFValues":
									if ((UserControl)(object)mouseSettingsUserControl != (UserControl)null)
									{
										mouseSettingsUserControl_obj1_Bindings.Update_ReportRate2RFValues(mouseSettingsUserControl.ReportRate2RFValues, 1073741824);
									}
									break;
								case "ReportRate3RFValues":
									if ((UserControl)(object)mouseSettingsUserControl != (UserControl)null)
									{
										mouseSettingsUserControl_obj1_Bindings.Update_ReportRate3RFValues(mouseSettingsUserControl.ReportRate3RFValues, 1073741824);
									}
									break;
								case "ReportRate4RFValues":
									if ((UserControl)(object)mouseSettingsUserControl != (UserControl)null)
									{
										mouseSettingsUserControl_obj1_Bindings.Update_ReportRate4RFValues(mouseSettingsUserControl.ReportRate4RFValues, 1073741824);
									}
									break;
								case "ReportRate5RFValues":
									if ((UserControl)(object)mouseSettingsUserControl != (UserControl)null)
									{
										mouseSettingsUserControl_obj1_Bindings.Update_ReportRate5RFValues(mouseSettingsUserControl.ReportRate5RFValues, 1073741824);
									}
									break;
								}
								break;
							}
							break;
						case 16:
							switch (propertyName[0])
							{
							case 'L':
								if (propertyName == "LODSelectedIndex" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_LODSelectedIndex(mouseSettingsUserControl.LODSelectedIndex, 1073741824);
								}
								break;
							case 'S':
								if (propertyName == "SeparateXYValues" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_SeparateXYValues(mouseSettingsUserControl.SeparateXYValues, 1073741824);
								}
								break;
							case 'P':
								if (propertyName == "PollingRateDelay" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_PollingRateDelay(mouseSettingsUserControl.PollingRateDelay, 1073741824);
								}
								break;
							}
							break;
						case 5:
							switch (propertyName[3])
							{
							case '1':
								if (!(propertyName == "DPI1X"))
								{
									if (propertyName == "DPI1Y" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
									{
										mouseSettingsUserControl_obj1_Bindings.Update_DPI1Y(mouseSettingsUserControl.DPI1Y, 1073741824);
									}
								}
								else if ((UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI1X(mouseSettingsUserControl.DPI1X, 1073741824);
								}
								break;
							case '2':
								if (!(propertyName == "DPI2X"))
								{
									if (propertyName == "DPI2Y" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
									{
										mouseSettingsUserControl_obj1_Bindings.Update_DPI2Y(mouseSettingsUserControl.DPI2Y, 1073741824);
									}
								}
								else if ((UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI2X(mouseSettingsUserControl.DPI2X, 1073741824);
								}
								break;
							case '3':
								if (!(propertyName == "DPI3X"))
								{
									if (propertyName == "DPI3Y" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
									{
										mouseSettingsUserControl_obj1_Bindings.Update_DPI3Y(mouseSettingsUserControl.DPI3Y, 1073741824);
									}
								}
								else if ((UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI3X(mouseSettingsUserControl.DPI3X, 1073741824);
								}
								break;
							case '4':
								if (!(propertyName == "DPI4X"))
								{
									if (propertyName == "DPI4Y" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
									{
										mouseSettingsUserControl_obj1_Bindings.Update_DPI4Y(mouseSettingsUserControl.DPI4Y, 1073741824);
									}
								}
								else if ((UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI4X(mouseSettingsUserControl.DPI4X, 1073741824);
								}
								break;
							case '5':
								if (!(propertyName == "DPI5X"))
								{
									if (propertyName == "DPI5Y" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
									{
										mouseSettingsUserControl_obj1_Bindings.Update_DPI5Y(mouseSettingsUserControl.DPI5Y, 1073741824);
									}
								}
								else if ((UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI5X(mouseSettingsUserControl.DPI5X, 1073741824);
								}
								break;
							}
							break;
						case 6:
							switch (propertyName[3])
							{
							case '1':
								if (propertyName == "DPI1XY" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI1XY(mouseSettingsUserControl.DPI1XY, 1073741824);
								}
								break;
							case '2':
								if (propertyName == "DPI2XY" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI2XY(mouseSettingsUserControl.DPI2XY, 1073741824);
								}
								break;
							case '3':
								if (propertyName == "DPI3XY" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI3XY(mouseSettingsUserControl.DPI3XY, 1073741824);
								}
								break;
							case '4':
								if (propertyName == "DPI4XY" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI4XY(mouseSettingsUserControl.DPI4XY, 1073741824);
								}
								break;
							case '5':
								if (propertyName == "DPI5XY" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI5XY(mouseSettingsUserControl.DPI5XY, 1073741824);
								}
								break;
							case 'o':
								if (propertyName == "Scroll" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_Scroll(mouseSettingsUserControl.Scroll, 1073741824);
								}
								break;
							}
							break;
						case 8:
							switch (propertyName[6])
							{
							case 'I':
								if (propertyName == "DPIXYMIN" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPIXYMIN(mouseSettingsUserControl.DPIXYMIN, 1073741824);
								}
								break;
							case 'A':
								if (propertyName == "DPIXYMAX" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPIXYMAX(mouseSettingsUserControl.DPIXYMAX, 1073741824);
								}
								break;
							}
							break;
						case 17:
							switch (propertyName[10])
							{
							case '2':
								if (propertyName == "ReportRate2Values" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_ReportRate2Values(mouseSettingsUserControl.ReportRate2Values, 1073741824);
								}
								break;
							case '3':
								if (propertyName == "ReportRate3Values" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_ReportRate3Values(mouseSettingsUserControl.ReportRate3Values, 1073741824);
								}
								break;
							case '4':
								if (propertyName == "ReportRate4Values" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_ReportRate4Values(mouseSettingsUserControl.ReportRate4Values, 1073741824);
								}
								break;
							case '5':
								if (propertyName == "ReportRate5Values" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_ReportRate5Values(mouseSettingsUserControl.ReportRate5Values, 1073741824);
								}
								break;
							}
							break;
						case 26:
							switch (propertyName[13])
							{
							case '2':
								if (propertyName == "SelectedIndex2RFReportRate" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex2RFReportRate(mouseSettingsUserControl.SelectedIndex2RFReportRate, 1073741824);
								}
								break;
							case '3':
								if (propertyName == "SelectedIndex3RFReportRate" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex3RFReportRate(mouseSettingsUserControl.SelectedIndex3RFReportRate, 1073741824);
								}
								break;
							case '4':
								if (propertyName == "SelectedIndex4RFReportRate" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex4RFReportRate(mouseSettingsUserControl.SelectedIndex4RFReportRate, 1073741824);
								}
								break;
							case '5':
								if (propertyName == "SelectedIndex5RFReportRate" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_SelectedIndex5RFReportRate(mouseSettingsUserControl.SelectedIndex5RFReportRate, 1073741824);
								}
								break;
							}
							break;
						case 4:
							switch (propertyName[3])
							{
							case '1':
								if (propertyName == "DPI1" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI1(mouseSettingsUserControl.DPI1, 1073741824);
								}
								break;
							case '2':
								if (propertyName == "DPI2" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI2(mouseSettingsUserControl.DPI2, 1073741824);
								}
								break;
							case '3':
								if (propertyName == "DPI3" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI3(mouseSettingsUserControl.DPI3, 1073741824);
								}
								break;
							case '4':
								if (propertyName == "DPI4" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI4(mouseSettingsUserControl.DPI4, 1073741824);
								}
								break;
							case '5':
								if (propertyName == "DPI5" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_DPI5(mouseSettingsUserControl.DPI5, 1073741824);
								}
								break;
							}
							break;
						case 23:
							switch (propertyName[6])
							{
							case 'i':
								if (propertyName == "SleepTimerSelectedIndex" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_SleepTimerSelectedIndex(mouseSettingsUserControl.SleepTimerSelectedIndex, 1073741824);
								}
								break;
							case 'M':
								if (propertyName == "EnableMouseAcceleration" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_EnableMouseAcceleration(mouseSettingsUserControl.EnableMouseAcceleration, 1073741824);
								}
								break;
							case 'A':
								if (propertyName == "EnableAutoEnduranceMode" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
								{
									mouseSettingsUserControl_obj1_Bindings.Update_EnableAutoEnduranceMode(mouseSettingsUserControl.EnableAutoEnduranceMode, 1073741824);
								}
								break;
							}
							break;
						case 20:
							if (propertyName == "IsSystemThemeEditing" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
							{
								mouseSettingsUserControl_obj1_Bindings.Update_IsSystemThemeEditing(mouseSettingsUserControl.IsSystemThemeEditing, 1073741824);
							}
							break;
						case 18:
							if (propertyName == "NewFirmwareVersion" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
							{
								mouseSettingsUserControl_obj1_Bindings.Update_NewFirmwareVersion(mouseSettingsUserControl.NewFirmwareVersion, 1073741824);
							}
							break;
						case 43:
							if (propertyName == "IsNewWirelessDeviceFirmwareVersionAvailable" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
							{
								mouseSettingsUserControl_obj1_Bindings.Update_IsNewWirelessDeviceFirmwareVersionAvailable(mouseSettingsUserControl.IsNewWirelessDeviceFirmwareVersionAvailable, 1073741824);
							}
							break;
						case 32:
							if (propertyName == "NewWirelessDeviceFirmwareVersion" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
							{
								mouseSettingsUserControl_obj1_Bindings.Update_NewWirelessDeviceFirmwareVersion(mouseSettingsUserControl.NewWirelessDeviceFirmwareVersion, 1073741824);
							}
							break;
						case 36:
							if (propertyName == "CurrentWirelessDeviceFirmwareVersion" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
							{
								mouseSettingsUserControl_obj1_Bindings.Update_CurrentWirelessDeviceFirmwareVersion(mouseSettingsUserControl.CurrentWirelessDeviceFirmwareVersion, 1073741824);
							}
							break;
						case 15:
							if (propertyName == "SleepModeWokeup" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
							{
								mouseSettingsUserControl_obj1_Bindings.Update_SleepModeWokeup(mouseSettingsUserControl.SleepModeWokeup, 1073741824);
							}
							break;
						case 9:
							if (propertyName == "MouseMove" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
							{
								mouseSettingsUserControl_obj1_Bindings.Update_MouseMove(mouseSettingsUserControl.MouseMove, 1073741824);
							}
							break;
						case 3:
							if (propertyName == "LOD" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
							{
								mouseSettingsUserControl_obj1_Bindings.Update_LOD(mouseSettingsUserControl.LOD, 1073741824);
							}
							break;
						case 13:
							if (propertyName == "SwitchButtons" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
							{
								mouseSettingsUserControl_obj1_Bindings.Update_SwitchButtons(mouseSettingsUserControl.SwitchButtons, 1073741824);
							}
							break;
						case 25:
							if (propertyName == "EnableLightingPowerSaving" && (UserControl)(object)mouseSettingsUserControl != (UserControl)null)
							{
								mouseSettingsUserControl_obj1_Bindings.Update_EnableLightingPowerSaving(mouseSettingsUserControl.EnableLightingPowerSaving, 1073741824);
							}
							break;
						case 7:
						case 12:
						case 14:
						case 21:
						case 27:
						case 28:
						case 30:
						case 31:
						case 33:
						case 34:
						case 35:
						case 37:
						case 38:
						case 39:
						case 40:
						case 41:
						case 42:
							break;
						}
					}
				}

				public void UpdateChildListeners_(MouseSettingsUserControl obj)
				{
					MouseSettingsUserControl_obj1_Bindings mouseSettingsUserControl_obj1_Bindings = TryGetBindingObject();
					if (mouseSettingsUserControl_obj1_Bindings != null)
					{
						if ((UserControl)(object)mouseSettingsUserControl_obj1_Bindings.dataRoot != (UserControl)null)
						{
							((INotifyPropertyChanged)mouseSettingsUserControl_obj1_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
						}
						if ((UserControl)(object)obj != (UserControl)null)
						{
							mouseSettingsUserControl_obj1_Bindings.dataRoot = obj;
							((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
						}
					}
				}

				public void PropertyChanged_ReportRate2Values(object sender, PropertyChangedEventArgs e)
				{
					if (TryGetBindingObject() != null)
					{
						string.IsNullOrEmpty(e.PropertyName);
					}
				}

				public void CollectionChanged_ReportRate2Values(object sender, NotifyCollectionChangedEventArgs e)
				{
					TryGetBindingObject();
				}

				public void UpdateChildListeners_ReportRate2Values(ObservableCollection<ReportRate> obj)
				{
					if (obj != cache_ReportRate2Values)
					{
						if (cache_ReportRate2Values != null)
						{
							((INotifyPropertyChanged)cache_ReportRate2Values).PropertyChanged -= PropertyChanged_ReportRate2Values;
							((INotifyCollectionChanged)cache_ReportRate2Values).CollectionChanged -= CollectionChanged_ReportRate2Values;
							cache_ReportRate2Values = null;
						}
						if (obj != null)
						{
							cache_ReportRate2Values = obj;
							((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ReportRate2Values;
							((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ReportRate2Values;
						}
					}
				}

				public void PropertyChanged_ReportRate3Values(object sender, PropertyChangedEventArgs e)
				{
					if (TryGetBindingObject() != null)
					{
						string.IsNullOrEmpty(e.PropertyName);
					}
				}

				public void CollectionChanged_ReportRate3Values(object sender, NotifyCollectionChangedEventArgs e)
				{
					TryGetBindingObject();
				}

				public void UpdateChildListeners_ReportRate3Values(ObservableCollection<ReportRate> obj)
				{
					if (obj != cache_ReportRate3Values)
					{
						if (cache_ReportRate3Values != null)
						{
							((INotifyPropertyChanged)cache_ReportRate3Values).PropertyChanged -= PropertyChanged_ReportRate3Values;
							((INotifyCollectionChanged)cache_ReportRate3Values).CollectionChanged -= CollectionChanged_ReportRate3Values;
							cache_ReportRate3Values = null;
						}
						if (obj != null)
						{
							cache_ReportRate3Values = obj;
							((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ReportRate3Values;
							((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ReportRate3Values;
						}
					}
				}

				public void PropertyChanged_ReportRate4Values(object sender, PropertyChangedEventArgs e)
				{
					if (TryGetBindingObject() != null)
					{
						string.IsNullOrEmpty(e.PropertyName);
					}
				}

				public void CollectionChanged_ReportRate4Values(object sender, NotifyCollectionChangedEventArgs e)
				{
					TryGetBindingObject();
				}

				public void UpdateChildListeners_ReportRate4Values(ObservableCollection<ReportRate> obj)
				{
					if (obj != cache_ReportRate4Values)
					{
						if (cache_ReportRate4Values != null)
						{
							((INotifyPropertyChanged)cache_ReportRate4Values).PropertyChanged -= PropertyChanged_ReportRate4Values;
							((INotifyCollectionChanged)cache_ReportRate4Values).CollectionChanged -= CollectionChanged_ReportRate4Values;
							cache_ReportRate4Values = null;
						}
						if (obj != null)
						{
							cache_ReportRate4Values = obj;
							((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ReportRate4Values;
							((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ReportRate4Values;
						}
					}
				}

				public void PropertyChanged_ReportRate5Values(object sender, PropertyChangedEventArgs e)
				{
					if (TryGetBindingObject() != null)
					{
						string.IsNullOrEmpty(e.PropertyName);
					}
				}

				public void CollectionChanged_ReportRate5Values(object sender, NotifyCollectionChangedEventArgs e)
				{
					TryGetBindingObject();
				}

				public void UpdateChildListeners_ReportRate5Values(ObservableCollection<ReportRate> obj)
				{
					if (obj != cache_ReportRate5Values)
					{
						if (cache_ReportRate5Values != null)
						{
							((INotifyPropertyChanged)cache_ReportRate5Values).PropertyChanged -= PropertyChanged_ReportRate5Values;
							((INotifyCollectionChanged)cache_ReportRate5Values).CollectionChanged -= CollectionChanged_ReportRate5Values;
							cache_ReportRate5Values = null;
						}
						if (obj != null)
						{
							cache_ReportRate5Values = obj;
							((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ReportRate5Values;
							((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ReportRate5Values;
						}
					}
				}

				public void PropertyChanged_ReportRate2RFValues(object sender, PropertyChangedEventArgs e)
				{
					if (TryGetBindingObject() != null)
					{
						string.IsNullOrEmpty(e.PropertyName);
					}
				}

				public void CollectionChanged_ReportRate2RFValues(object sender, NotifyCollectionChangedEventArgs e)
				{
					TryGetBindingObject();
				}

				public void UpdateChildListeners_ReportRate2RFValues(ObservableCollection<ReportRate> obj)
				{
					if (obj != cache_ReportRate2RFValues)
					{
						if (cache_ReportRate2RFValues != null)
						{
							((INotifyPropertyChanged)cache_ReportRate2RFValues).PropertyChanged -= PropertyChanged_ReportRate2RFValues;
							((INotifyCollectionChanged)cache_ReportRate2RFValues).CollectionChanged -= CollectionChanged_ReportRate2RFValues;
							cache_ReportRate2RFValues = null;
						}
						if (obj != null)
						{
							cache_ReportRate2RFValues = obj;
							((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ReportRate2RFValues;
							((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ReportRate2RFValues;
						}
					}
				}

				public void PropertyChanged_ReportRate3RFValues(object sender, PropertyChangedEventArgs e)
				{
					if (TryGetBindingObject() != null)
					{
						string.IsNullOrEmpty(e.PropertyName);
					}
				}

				public void CollectionChanged_ReportRate3RFValues(object sender, NotifyCollectionChangedEventArgs e)
				{
					TryGetBindingObject();
				}

				public void UpdateChildListeners_ReportRate3RFValues(ObservableCollection<ReportRate> obj)
				{
					if (obj != cache_ReportRate3RFValues)
					{
						if (cache_ReportRate3RFValues != null)
						{
							((INotifyPropertyChanged)cache_ReportRate3RFValues).PropertyChanged -= PropertyChanged_ReportRate3RFValues;
							((INotifyCollectionChanged)cache_ReportRate3RFValues).CollectionChanged -= CollectionChanged_ReportRate3RFValues;
							cache_ReportRate3RFValues = null;
						}
						if (obj != null)
						{
							cache_ReportRate3RFValues = obj;
							((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ReportRate3RFValues;
							((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ReportRate3RFValues;
						}
					}
				}

				public void PropertyChanged_ReportRate4RFValues(object sender, PropertyChangedEventArgs e)
				{
					if (TryGetBindingObject() != null)
					{
						string.IsNullOrEmpty(e.PropertyName);
					}
				}

				public void CollectionChanged_ReportRate4RFValues(object sender, NotifyCollectionChangedEventArgs e)
				{
					TryGetBindingObject();
				}

				public void UpdateChildListeners_ReportRate4RFValues(ObservableCollection<ReportRate> obj)
				{
					if (obj != cache_ReportRate4RFValues)
					{
						if (cache_ReportRate4RFValues != null)
						{
							((INotifyPropertyChanged)cache_ReportRate4RFValues).PropertyChanged -= PropertyChanged_ReportRate4RFValues;
							((INotifyCollectionChanged)cache_ReportRate4RFValues).CollectionChanged -= CollectionChanged_ReportRate4RFValues;
							cache_ReportRate4RFValues = null;
						}
						if (obj != null)
						{
							cache_ReportRate4RFValues = obj;
							((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ReportRate4RFValues;
							((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ReportRate4RFValues;
						}
					}
				}

				public void PropertyChanged_ReportRate5RFValues(object sender, PropertyChangedEventArgs e)
				{
					if (TryGetBindingObject() != null)
					{
						string.IsNullOrEmpty(e.PropertyName);
					}
				}

				public void CollectionChanged_ReportRate5RFValues(object sender, NotifyCollectionChangedEventArgs e)
				{
					TryGetBindingObject();
				}

				public void UpdateChildListeners_ReportRate5RFValues(ObservableCollection<ReportRate> obj)
				{
					if (obj != cache_ReportRate5RFValues)
					{
						if (cache_ReportRate5RFValues != null)
						{
							((INotifyPropertyChanged)cache_ReportRate5RFValues).PropertyChanged -= PropertyChanged_ReportRate5RFValues;
							((INotifyCollectionChanged)cache_ReportRate5RFValues).CollectionChanged -= CollectionChanged_ReportRate5RFValues;
							cache_ReportRate5RFValues = null;
						}
						if (obj != null)
						{
							cache_ReportRate5RFValues = obj;
							((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ReportRate5RFValues;
							((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ReportRate5RFValues;
						}
					}
				}

				public void RegisterTwoWayListener_47(CheckBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_47_IsChecked();
					}));
				}

				public void RegisterTwoWayListener_48(CheckBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_48_IsChecked();
					}));
				}

				public void RegisterTwoWayListener_49(CheckBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_49_IsChecked();
					}));
				}

				public void RegisterTwoWayListener_51(ToggleSwitch sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_51_IsOn();
					}));
				}

				public void RegisterTwoWayListener_52(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_52_Value();
					}));
				}

				public void RegisterTwoWayListener_76(ComboBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_76_SelectedIndex();
					}));
				}

				public void RegisterTwoWayListener_104(CheckBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_104_IsChecked();
					}));
				}

				public void RegisterTwoWayListener_105(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_105_Value();
					}));
				}

				public void RegisterTwoWayListener_106(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_106_Value();
					}));
				}

				public void RegisterTwoWayListener_107(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_107_Value();
					}));
				}

				public void RegisterTwoWayListener_108(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_108_Value();
					}));
				}

				public void RegisterTwoWayListener_109(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_109_Value();
					}));
				}

				public void RegisterTwoWayListener_110(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_110_Value();
					}));
				}

				public void RegisterTwoWayListener_112(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_112_Value();
					}));
				}

				public void RegisterTwoWayListener_115(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_115_Value();
					}));
				}

				public void RegisterTwoWayListener_118(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_118_Value();
					}));
				}

				public void RegisterTwoWayListener_121(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_121_Value();
					}));
				}

				public void RegisterTwoWayListener_123(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_123_Value();
					}));
				}

				public void RegisterTwoWayListener_124(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_124_Value();
					}));
				}

				public void RegisterTwoWayListener_125(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_125_Value();
					}));
				}

				public void RegisterTwoWayListener_126(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_126_Value();
					}));
				}

				public void RegisterTwoWayListener_128(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_128_Value();
					}));
				}

				public void RegisterTwoWayListener_132(ComboBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_002f: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(Selector.SelectedItemProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_132_SelectedItem();
					}));
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ItemsControl.ItemsSourceProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_132_ItemsSource();
					}));
				}

				public void RegisterTwoWayListener_133(ComboBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_002f: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(Selector.SelectedItemProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_133_SelectedItem();
					}));
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ItemsControl.ItemsSourceProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_133_ItemsSource();
					}));
				}

				public void RegisterTwoWayListener_134(ComboBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_002f: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(Selector.SelectedItemProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_134_SelectedItem();
					}));
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ItemsControl.ItemsSourceProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_134_ItemsSource();
					}));
				}

				public void RegisterTwoWayListener_135(ComboBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_002f: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(Selector.SelectedItemProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_135_SelectedItem();
					}));
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ItemsControl.ItemsSourceProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_135_ItemsSource();
					}));
				}

				public void RegisterTwoWayListener_137(ComboBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_002f: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(Selector.SelectedItemProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_137_SelectedItem();
					}));
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ItemsControl.ItemsSourceProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_137_ItemsSource();
					}));
				}

				public void RegisterTwoWayListener_138(ComboBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_002f: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(Selector.SelectedItemProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_138_SelectedItem();
					}));
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ItemsControl.ItemsSourceProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_138_ItemsSource();
					}));
				}

				public void RegisterTwoWayListener_139(ComboBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_002f: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(Selector.SelectedItemProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_139_SelectedItem();
					}));
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ItemsControl.ItemsSourceProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_139_ItemsSource();
					}));
				}

				public void RegisterTwoWayListener_140(ComboBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_002f: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(Selector.SelectedItemProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_140_SelectedItem();
					}));
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ItemsControl.ItemsSourceProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_140_ItemsSource();
					}));
				}

				public void RegisterTwoWayListener_144(CheckBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_144_IsChecked();
					}));
				}

				public void RegisterTwoWayListener_146(CheckBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_146_IsChecked();
					}));
				}

				public void RegisterTwoWayListener_148(CheckBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_148_IsChecked();
					}));
				}

				public void RegisterTwoWayListener_150(CheckBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_150_IsChecked();
					}));
				}

				public void RegisterTwoWayListener_152(CheckBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_152_IsChecked();
					}));
				}

				public void RegisterTwoWayListener_161(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_161_Value();
					}));
				}

				public void RegisterTwoWayListener_163(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_163_Value();
					}));
				}

				public void RegisterTwoWayListener_164(TextBlock sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(TextBlock.TextProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_164_Text();
					}));
				}

				public void RegisterTwoWayListener_165(Slider sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(RangeBase.ValueProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_165_Value();
					}));
				}

				public void RegisterTwoWayListener_167(CheckBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_167_IsChecked();
					}));
				}

				public void RegisterTwoWayListener_168(ComboBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_168_SelectedIndex();
					}));
				}

				public void RegisterTwoWayListener_170(CheckBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_170_IsChecked();
					}));
				}

				public void RegisterTwoWayListener_173(CheckBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_173_IsChecked();
					}));
				}

				public void RegisterTwoWayListener_178(CheckBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_178_IsChecked();
					}));
				}

				public void RegisterTwoWayListener_179(ComboBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_179_SelectedIndex();
					}));
				}

				public void RegisterTwoWayListener_182(CheckBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_182_IsChecked();
					}));
				}

				public void RegisterTwoWayListener_185(CheckBox sourceObject)
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Expected Obj, but got Unknown
					((DependencyObject)sourceObject).RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, (DependencyPropertyChangedCallback)((DependencyObject sender, DependencyProperty prop) =>
					{
						TryGetBindingObject()?.UpdateTwoWay_185_IsChecked();
					}));
				}
			}

			private MouseSettingsUserControl dataRoot;

			private bool initialized;

			private const int NOT_PHASED = int.MinValue;

			private const int DATA_CHANGED = 1073741824;

			private ToolTip obj9;

			private ContentControl obj10;

			private Button obj16;

			private Button obj17;

			private StackPanel obj24;

			private StackPanel obj25;

			private TextBlock obj26;

			private Run obj28;

			private Run obj30;

			private Run obj32;

			private Run obj34;

			private StackPanel obj35;

			private StackPanel obj36;

			private StackPanel obj37;

			private Button obj39;

			private Run obj41;

			private Run obj42;

			private Run obj44;

			private Run obj46;

			private CheckBox obj47;

			private CheckBox obj48;

			private CheckBox obj49;

			private ToggleSwitch obj51;

			private Slider obj52;

			private ToolTip obj53;

			private ContentControl obj54;

			private Border obj55;

			private ContentControl obj56;

			private RadioButton obj58;

			private RadioButton obj59;

			private ContentControl obj68;

			private ContentControl obj69;

			private StackPanel obj70;

			private Button obj71;

			private StackPanel obj74;

			private TextBlock obj75;

			private ComboBox obj76;

			private CheckBox obj104;

			private Slider obj105;

			private Slider obj106;

			private Slider obj107;

			private Slider obj108;

			private Slider obj109;

			private Slider obj110;

			private TextBlock obj111;

			private Slider obj112;

			private TextBlock obj113;

			private TextBlock obj114;

			private Slider obj115;

			private TextBlock obj116;

			private TextBlock obj117;

			private Slider obj118;

			private TextBlock obj119;

			private TextBlock obj120;

			private Slider obj121;

			private TextBlock obj122;

			private Slider obj123;

			private Slider obj124;

			private Slider obj125;

			private Slider obj126;

			private TextBlock obj127;

			private Slider obj128;

			private TextBlock obj129;

			private ComboBox obj132;

			private ComboBox obj133;

			private ComboBox obj134;

			private ComboBox obj135;

			private ComboBox obj137;

			private ComboBox obj138;

			private ComboBox obj139;

			private ComboBox obj140;

			private CheckBox obj144;

			private CheckBox obj146;

			private CheckBox obj148;

			private CheckBox obj150;

			private TextBlock obj151;

			private CheckBox obj152;

			private TextBlock obj153;

			private ToolTip obj155;

			private ContentControl obj156;

			private Grid obj157;

			private Grid obj160;

			private Slider obj161;

			private Slider obj163;

			private TextBlock obj164;

			private Slider obj165;

			private CheckBox obj167;

			private ComboBox obj168;

			private TextBlock obj169;

			private CheckBox obj170;

			private CheckBox obj173;

			private Grid obj176;

			private Grid obj177;

			private CheckBox obj178;

			private ComboBox obj179;

			private CheckBox obj182;

			private CheckBox obj185;

			private MouseSettingsUserControl_obj1_BindingsTracking bindingsTracking;

			public MouseSettingsUserControl_obj1_Bindings()
			{
				bindingsTracking = new MouseSettingsUserControl_obj1_BindingsTracking(this);
			}

			public void Connect(int connectionId, object target)
			{
				switch (connectionId)
				{
				case 9:
					obj9 = CastExtensions.As<ToolTip>(target);
					break;
				case 10:
					obj10 = CastExtensions.As<ContentControl>(target);
					break;
				case 16:
					obj16 = CastExtensions.As<Button>(target);
					break;
				case 17:
					obj17 = CastExtensions.As<Button>(target);
					break;
				case 24:
					obj24 = CastExtensions.As<StackPanel>(target);
					break;
				case 25:
					obj25 = CastExtensions.As<StackPanel>(target);
					break;
				case 26:
					obj26 = CastExtensions.As<TextBlock>(target);
					break;
				case 28:
					obj28 = CastExtensions.As<Run>(target);
					break;
				case 30:
					obj30 = CastExtensions.As<Run>(target);
					break;
				case 32:
					obj32 = CastExtensions.As<Run>(target);
					break;
				case 34:
					obj34 = CastExtensions.As<Run>(target);
					break;
				case 35:
					obj35 = CastExtensions.As<StackPanel>(target);
					break;
				case 36:
					obj36 = CastExtensions.As<StackPanel>(target);
					break;
				case 37:
					obj37 = CastExtensions.As<StackPanel>(target);
					break;
				case 39:
					obj39 = CastExtensions.As<Button>(target);
					break;
				case 41:
					obj41 = CastExtensions.As<Run>(target);
					break;
				case 42:
					obj42 = CastExtensions.As<Run>(target);
					break;
				case 44:
					obj44 = CastExtensions.As<Run>(target);
					break;
				case 46:
					obj46 = CastExtensions.As<Run>(target);
					break;
				case 47:
					obj47 = CastExtensions.As<CheckBox>(target);
					bindingsTracking.RegisterTwoWayListener_47(obj47);
					break;
				case 48:
					obj48 = CastExtensions.As<CheckBox>(target);
					bindingsTracking.RegisterTwoWayListener_48(obj48);
					break;
				case 49:
					obj49 = CastExtensions.As<CheckBox>(target);
					bindingsTracking.RegisterTwoWayListener_49(obj49);
					break;
				case 51:
					obj51 = CastExtensions.As<ToggleSwitch>(target);
					bindingsTracking.RegisterTwoWayListener_51(obj51);
					break;
				case 52:
					obj52 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_52(obj52);
					break;
				case 53:
					obj53 = CastExtensions.As<ToolTip>(target);
					break;
				case 54:
					obj54 = CastExtensions.As<ContentControl>(target);
					break;
				case 55:
					obj55 = CastExtensions.As<Border>(target);
					break;
				case 56:
					obj56 = CastExtensions.As<ContentControl>(target);
					break;
				case 58:
					obj58 = CastExtensions.As<RadioButton>(target);
					break;
				case 59:
					obj59 = CastExtensions.As<RadioButton>(target);
					break;
				case 68:
					obj68 = CastExtensions.As<ContentControl>(target);
					break;
				case 69:
					obj69 = CastExtensions.As<ContentControl>(target);
					break;
				case 70:
					obj70 = CastExtensions.As<StackPanel>(target);
					break;
				case 71:
					obj71 = CastExtensions.As<Button>(target);
					break;
				case 74:
					obj74 = CastExtensions.As<StackPanel>(target);
					break;
				case 75:
					obj75 = CastExtensions.As<TextBlock>(target);
					break;
				case 76:
					obj76 = CastExtensions.As<ComboBox>(target);
					bindingsTracking.RegisterTwoWayListener_76(obj76);
					break;
				case 104:
					obj104 = CastExtensions.As<CheckBox>(target);
					bindingsTracking.RegisterTwoWayListener_104(obj104);
					break;
				case 105:
					obj105 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_105(obj105);
					break;
				case 106:
					obj106 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_106(obj106);
					break;
				case 107:
					obj107 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_107(obj107);
					break;
				case 108:
					obj108 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_108(obj108);
					break;
				case 109:
					obj109 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_109(obj109);
					break;
				case 110:
					obj110 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_110(obj110);
					break;
				case 111:
					obj111 = CastExtensions.As<TextBlock>(target);
					break;
				case 112:
					obj112 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_112(obj112);
					break;
				case 113:
					obj113 = CastExtensions.As<TextBlock>(target);
					break;
				case 114:
					obj114 = CastExtensions.As<TextBlock>(target);
					break;
				case 115:
					obj115 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_115(obj115);
					break;
				case 116:
					obj116 = CastExtensions.As<TextBlock>(target);
					break;
				case 117:
					obj117 = CastExtensions.As<TextBlock>(target);
					break;
				case 118:
					obj118 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_118(obj118);
					break;
				case 119:
					obj119 = CastExtensions.As<TextBlock>(target);
					break;
				case 120:
					obj120 = CastExtensions.As<TextBlock>(target);
					break;
				case 121:
					obj121 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_121(obj121);
					break;
				case 122:
					obj122 = CastExtensions.As<TextBlock>(target);
					break;
				case 123:
					obj123 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_123(obj123);
					break;
				case 124:
					obj124 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_124(obj124);
					break;
				case 125:
					obj125 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_125(obj125);
					break;
				case 126:
					obj126 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_126(obj126);
					break;
				case 127:
					obj127 = CastExtensions.As<TextBlock>(target);
					break;
				case 128:
					obj128 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_128(obj128);
					break;
				case 129:
					obj129 = CastExtensions.As<TextBlock>(target);
					break;
				case 132:
					obj132 = CastExtensions.As<ComboBox>(target);
					bindingsTracking.RegisterTwoWayListener_132(obj132);
					break;
				case 133:
					obj133 = CastExtensions.As<ComboBox>(target);
					bindingsTracking.RegisterTwoWayListener_133(obj133);
					break;
				case 134:
					obj134 = CastExtensions.As<ComboBox>(target);
					bindingsTracking.RegisterTwoWayListener_134(obj134);
					break;
				case 135:
					obj135 = CastExtensions.As<ComboBox>(target);
					bindingsTracking.RegisterTwoWayListener_135(obj135);
					break;
				case 137:
					obj137 = CastExtensions.As<ComboBox>(target);
					bindingsTracking.RegisterTwoWayListener_137(obj137);
					break;
				case 138:
					obj138 = CastExtensions.As<ComboBox>(target);
					bindingsTracking.RegisterTwoWayListener_138(obj138);
					break;
				case 139:
					obj139 = CastExtensions.As<ComboBox>(target);
					bindingsTracking.RegisterTwoWayListener_139(obj139);
					break;
				case 140:
					obj140 = CastExtensions.As<ComboBox>(target);
					bindingsTracking.RegisterTwoWayListener_140(obj140);
					break;
				case 144:
					obj144 = CastExtensions.As<CheckBox>(target);
					bindingsTracking.RegisterTwoWayListener_144(obj144);
					break;
				case 146:
					obj146 = CastExtensions.As<CheckBox>(target);
					bindingsTracking.RegisterTwoWayListener_146(obj146);
					break;
				case 148:
					obj148 = CastExtensions.As<CheckBox>(target);
					bindingsTracking.RegisterTwoWayListener_148(obj148);
					break;
				case 150:
					obj150 = CastExtensions.As<CheckBox>(target);
					bindingsTracking.RegisterTwoWayListener_150(obj150);
					break;
				case 151:
					obj151 = CastExtensions.As<TextBlock>(target);
					break;
				case 152:
					obj152 = CastExtensions.As<CheckBox>(target);
					bindingsTracking.RegisterTwoWayListener_152(obj152);
					break;
				case 153:
					obj153 = CastExtensions.As<TextBlock>(target);
					break;
				case 155:
					obj155 = CastExtensions.As<ToolTip>(target);
					break;
				case 156:
					obj156 = CastExtensions.As<ContentControl>(target);
					break;
				case 157:
					obj157 = CastExtensions.As<Grid>(target);
					break;
				case 160:
					obj160 = CastExtensions.As<Grid>(target);
					break;
				case 161:
					obj161 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_161(obj161);
					break;
				case 163:
					obj163 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_163(obj163);
					break;
				case 164:
					obj164 = CastExtensions.As<TextBlock>(target);
					bindingsTracking.RegisterTwoWayListener_164(obj164);
					break;
				case 165:
					obj165 = CastExtensions.As<Slider>(target);
					bindingsTracking.RegisterTwoWayListener_165(obj165);
					break;
				case 167:
					obj167 = CastExtensions.As<CheckBox>(target);
					bindingsTracking.RegisterTwoWayListener_167(obj167);
					break;
				case 168:
					obj168 = CastExtensions.As<ComboBox>(target);
					bindingsTracking.RegisterTwoWayListener_168(obj168);
					break;
				case 169:
					obj169 = CastExtensions.As<TextBlock>(target);
					break;
				case 170:
					obj170 = CastExtensions.As<CheckBox>(target);
					bindingsTracking.RegisterTwoWayListener_170(obj170);
					break;
				case 173:
					obj173 = CastExtensions.As<CheckBox>(target);
					bindingsTracking.RegisterTwoWayListener_173(obj173);
					break;
				case 176:
					obj176 = CastExtensions.As<Grid>(target);
					break;
				case 177:
					obj177 = CastExtensions.As<Grid>(target);
					break;
				case 178:
					obj178 = CastExtensions.As<CheckBox>(target);
					bindingsTracking.RegisterTwoWayListener_178(obj178);
					break;
				case 179:
					obj179 = CastExtensions.As<ComboBox>(target);
					bindingsTracking.RegisterTwoWayListener_179(obj179);
					break;
				case 182:
					obj182 = CastExtensions.As<CheckBox>(target);
					bindingsTracking.RegisterTwoWayListener_182(obj182);
					break;
				case 185:
					obj185 = CastExtensions.As<CheckBox>(target);
					bindingsTracking.RegisterTwoWayListener_185(obj185);
					break;
				case 11:
				case 12:
				case 13:
				case 14:
				case 15:
				case 18:
				case 19:
				case 20:
				case 21:
				case 22:
				case 23:
				case 27:
				case 29:
				case 31:
				case 33:
				case 38:
				case 40:
				case 43:
				case 45:
				case 50:
				case 57:
				case 60:
				case 61:
				case 62:
				case 63:
				case 64:
				case 65:
				case 66:
				case 67:
				case 72:
				case 73:
				case 77:
				case 78:
				case 79:
				case 80:
				case 81:
				case 82:
				case 83:
				case 84:
				case 85:
				case 86:
				case 87:
				case 88:
				case 89:
				case 90:
				case 91:
				case 92:
				case 93:
				case 94:
				case 95:
				case 96:
				case 97:
				case 98:
				case 99:
				case 100:
				case 101:
				case 102:
				case 103:
				case 130:
				case 131:
				case 136:
				case 141:
				case 142:
				case 143:
				case 145:
				case 147:
				case 149:
				case 154:
				case 158:
				case 159:
				case 162:
				case 166:
				case 171:
				case 172:
				case 174:
				case 175:
				case 180:
				case 181:
				case 183:
				case 184:
					break;
				}
			}

			[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
			[DebuggerNonUserCode]
			public IComponentConnector GetBindingConnector(int connectionId, object target)
			{
				return null;
			}

			public void Initialize()
			{
				if (!initialized)
				{
					Update();
				}
			}

			public void Update()
			{
				Update_(dataRoot, int.MinValue);
				initialized = true;
			}

			public void StopTracking()
			{
				bindingsTracking.ReleaseAllListeners();
				initialized = false;
			}

			public void DisconnectUnloadedObject(int connectionId)
			{
				throw new ArgumentException("No unloadable elements to disconnect.");
			}

			public bool SetDataRoot(object newDataRoot)
			{
				bindingsTracking.ReleaseAllListeners();
				if (newDataRoot != null)
				{
					dataRoot = CastExtensions.As<MouseSettingsUserControl>(newDataRoot);
					return true;
				}
				return false;
			}

			public void Activated(object obj, WindowActivatedEventArgs data)
			{
				Initialize();
			}

			public void Loading(FrameworkElement src, object data)
			{
				Initialize();
			}

			private void Update_(MouseSettingsUserControl obj, int phase)
			{
				bindingsTracking.UpdateChildListeners_(obj);
				if ((UserControl)(object)obj != (UserControl)null)
				{
					if ((phase & -1073741823) != 0)
					{
						Update_DisableWindowsOSSettings(obj.DisableWindowsOSSettings, phase);
						Update_IsSystemThemeEditing(obj.IsSystemThemeEditing, phase);
						Update_IsNewFirmwareVersionAvailable(obj.IsNewFirmwareVersionAvailable, phase);
						Update_NewFirmwareVersion(obj.NewFirmwareVersion, phase);
						Update_CurrentFirmwareVersion(obj.CurrentFirmwareVersion, phase);
						Update_IsWireless(obj.IsWireless, phase);
						Update_IsNewWirelessDeviceFirmwareVersionAvailable(obj.IsNewWirelessDeviceFirmwareVersionAvailable, phase);
						Update_NewWirelessDeviceFirmwareVersion(obj.NewWirelessDeviceFirmwareVersion, phase);
						Update_CurrentWirelessDeviceFirmwareVersion(obj.CurrentWirelessDeviceFirmwareVersion, phase);
						Update_SleepModeWokeup(obj.SleepModeWokeup, phase);
						Update_MouseMove(obj.MouseMove, phase);
						Update_ButtonPress(obj.ButtonPress, phase);
						Update_EnduranceModeStatus(obj.EnduranceModeStatus, phase);
						Update_EnduranceModeThreshold(obj.EnduranceModeThreshold, phase);
					}
					if ((phase & -2147483647) != 0)
					{
						Update_SupportAutoManSurfaceCalib(obj.SupportAutoManSurfaceCalib, phase);
						Update_IsBlackhandMouse(obj.IsBlackhandMouse, phase);
					}
					if ((phase & -1073741823) != 0)
					{
						Update_SupportSurfaceCalib(obj.SupportSurfaceCalib, phase);
					}
					if ((phase & -2147483647) != 0)
					{
						Update_SupportSingleButtonSurfaceCalib(obj.SupportSingleButtonSurfaceCalib, phase);
						Update_LODComboBoxVisible(obj.LODComboBoxVisible, phase);
						Update_LODComboBoxEnabled(obj.LODComboBoxEnabled, phase);
						Update_LODValues(obj.LODValues, phase);
					}
					if ((phase & -1073741823) != 0)
					{
						Update_LODSelectedIndex(obj.LODSelectedIndex, phase);
						Update_SeparateXYValues(obj.SeparateXYValues, phase);
						Update_DPI1X(obj.DPI1X, phase);
						Update_DPI1Y(obj.DPI1Y, phase);
						Update_DPI2X(obj.DPI2X, phase);
						Update_DPI2Y(obj.DPI2Y, phase);
						Update_DPI3X(obj.DPI3X, phase);
						Update_DPI3Y(obj.DPI3Y, phase);
						Update_DPI4X(obj.DPI4X, phase);
						Update_DPI4Y(obj.DPI4Y, phase);
						Update_DPI5X(obj.DPI5X, phase);
						Update_DPI5Y(obj.DPI5Y, phase);
						Update_DPI1_XYMIN(obj.DPI1_XYMIN, phase);
						Update_DPI1_XYMAX(obj.DPI1_XYMAX, phase);
						Update_DPI1XYSliderEnabled(obj.DPI1XYSliderEnabled, phase);
						Update_DPI1XY(obj.DPI1XY, phase);
						Update_DPIXYMIN(obj.DPIXYMIN, phase);
						Update_DPIXYMAX(obj.DPIXYMAX, phase);
						Update_DPI2XYSliderEnabled(obj.DPI2XYSliderEnabled, phase);
						Update_DPI2XY(obj.DPI2XY, phase);
						Update_DPI3XYSliderEnabled(obj.DPI3XYSliderEnabled, phase);
						Update_DPI3XY(obj.DPI3XY, phase);
						Update_DPI4XYSliderEnabled(obj.DPI4XYSliderEnabled, phase);
					}
					if ((phase & -2147483647) != 0)
					{
						Update_FiveLevelsOfDPIVisible(obj.FiveLevelsOfDPIVisible, phase);
					}
					if ((phase & -1073741823) != 0)
					{
						Update_DPI4XY(obj.DPI4XY, phase);
						Update_DPI5XYSliderEnabled(obj.DPI5XYSliderEnabled, phase);
						Update_DPI5XY(obj.DPI5XY, phase);
						Update_SelectedIndex2ReportRate(obj.SelectedIndex2ReportRate, phase);
						Update_ReportRate2Values(obj.ReportRate2Values, phase);
						Update_SelectedIndex3ReportRate(obj.SelectedIndex3ReportRate, phase);
						Update_ReportRate3Values(obj.ReportRate3Values, phase);
						Update_SelectedIndex4ReportRate(obj.SelectedIndex4ReportRate, phase);
						Update_ReportRate4Values(obj.ReportRate4Values, phase);
						Update_SelectedIndex5ReportRate(obj.SelectedIndex5ReportRate, phase);
						Update_ReportRate5Values(obj.ReportRate5Values, phase);
						Update_SelectedIndex2RFReportRate(obj.SelectedIndex2RFReportRate, phase);
						Update_ReportRate2RFValues(obj.ReportRate2RFValues, phase);
						Update_SelectedIndex3RFReportRate(obj.SelectedIndex3RFReportRate, phase);
						Update_ReportRate3RFValues(obj.ReportRate3RFValues, phase);
						Update_SelectedIndex4RFReportRate(obj.SelectedIndex4RFReportRate, phase);
						Update_ReportRate4RFValues(obj.ReportRate4RFValues, phase);
						Update_SelectedIndex5RFReportRate(obj.SelectedIndex5RFReportRate, phase);
						Update_ReportRate5RFValues(obj.ReportRate5RFValues, phase);
					}
					if ((phase & -2147483647) != 0)
					{
						Update_DPIEnableCheckBoxEnabled(obj.DPIEnableCheckBoxEnabled, phase);
					}
					if ((phase & -1073741823) != 0)
					{
						Update_DPI1(obj.DPI1, phase);
						Update_DPI2(obj.DPI2, phase);
						Update_DPI3(obj.DPI3, phase);
						Update_DPI4(obj.DPI4, phase);
						Update_DPI5(obj.DPI5, phase);
					}
					if ((phase & -2147483647) != 0)
					{
						Update_LODSliderVisible(obj.LODSliderVisible, phase);
					}
					if ((phase & -1073741823) != 0)
					{
						Update_LOD(obj.LOD, phase);
						Update_Scroll(obj.Scroll, phase);
						Update_DoubleClick(obj.DoubleClick, phase);
						Update_SleepTimer(obj.SleepTimer, phase);
					}
					if ((phase & -2147483647) != 0)
					{
						Update_SleepTimerValues(obj.SleepTimerValues, phase);
					}
					if ((phase & -1073741823) != 0)
					{
						Update_SleepTimerSelectedIndex(obj.SleepTimerSelectedIndex, phase);
						Update_SwitchButtons(obj.SwitchButtons, phase);
						Update_EnableMouseAcceleration(obj.EnableMouseAcceleration, phase);
					}
					if ((phase & -2147483647) != 0)
					{
						Update_EnduranceAndPowerSavingVisible(obj.EnduranceAndPowerSavingVisible, phase);
					}
					if ((phase & -1073741823) != 0)
					{
						Update_PollingRateDelay(obj.PollingRateDelay, phase);
					}
					if ((phase & -2147483647) != 0)
					{
						Update_PollingRateDelayValues(obj.PollingRateDelayValues, phase);
					}
					if ((phase & -1073741823) != 0)
					{
						Update_PollingRateDelaySelectedIndex(obj.PollingRateDelaySelectedIndex, phase);
						Update_EnableLightingPowerSaving(obj.EnableLightingPowerSaving, phase);
						Update_EnableAutoEnduranceMode(obj.EnableAutoEnduranceMode, phase);
					}
				}
			}

			private void Update_DisableWindowsOSSettings(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj9, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj53, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj155, obj);
				}
			}

			private void Update_IsSystemThemeEditing(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_IsSystemThemeEditing_Cast_IsSystemThemeEditing_To_Visibility((Visibility)(!obj), phase);
				}
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj10, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj16, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj17, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj39, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj54, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj56, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj156, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj167, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj170, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj173, obj);
				}
			}

			private void Update_IsNewFirmwareVersionAvailable(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_IsNewFirmwareVersionAvailable_Cast_IsNewFirmwareVersionAvailable_To_Visibility((Visibility)(!obj), phase);
				}
			}

			private void Update_IsNewFirmwareVersionAvailable_Cast_IsNewFirmwareVersionAvailable_To_Visibility(Visibility obj, int phase)
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj24, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj25, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj26, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj35, obj);
				}
			}

			private void Update_NewFirmwareVersion(string obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj28, obj, null);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj32, obj, null);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj44, obj, null);
				}
			}

			private void Update_CurrentFirmwareVersion(string obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj30, obj, null);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj34, obj, null);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj46, obj, null);
				}
			}

			private void Update_IsWireless(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_IsWireless_Cast_IsWireless_To_Visibility((Visibility)(!obj), phase);
				}
			}

			private void Update_IsWireless_Cast_IsWireless_To_Visibility(Visibility obj, int phase)
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj36, obj);
				}
			}

			private void Update_IsNewWirelessDeviceFirmwareVersionAvailable(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_IsNewWirelessDeviceFirmwareVersionAvailable_Cast_IsNewWirelessDeviceFirmwareVersionAvailable_To_Visibility((Visibility)(!obj), phase);
				}
			}

			private void Update_IsNewWirelessDeviceFirmwareVersionAvailable_Cast_IsNewWirelessDeviceFirmwareVersionAvailable_To_Visibility(Visibility obj, int phase)
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj37, obj);
				}
			}

			private void Update_NewWirelessDeviceFirmwareVersion(string obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj41, obj, null);
				}
			}

			private void Update_CurrentWirelessDeviceFirmwareVersion(string obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj42, obj, null);
				}
			}

			private void Update_SleepModeWokeup(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_SleepModeWokeup_Cast_SleepModeWokeup_To_Visibility((Visibility)(!obj), phase);
				}
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked((ToggleButton)(object)obj47, obj, null);
				}
			}

			private void Update_MouseMove(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked((ToggleButton)(object)obj48, obj, null);
				}
			}

			private void Update_SleepModeWokeup_Cast_SleepModeWokeup_To_Visibility(Visibility obj, int phase)
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj48, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj49, obj);
				}
			}

			private void Update_ButtonPress(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked((ToggleButton)(object)obj49, obj, null);
				}
			}

			private void Update_EnduranceModeStatus(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj51, obj);
				}
			}

			private void Update_EnduranceModeThreshold(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj52, obj);
				}
			}

			private void Update_SupportAutoManSurfaceCalib(bool obj, int phase)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_SupportAutoManSurfaceCalib_Cast_SupportAutoManSurfaceCalib_To_Visibility((Visibility)(!obj), phase);
				}
			}

			private void Update_SupportAutoManSurfaceCalib_Cast_SupportAutoManSurfaceCalib_To_Visibility(Visibility obj, int phase)
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj55, obj);
				}
			}

			private void Update_IsBlackhandMouse(bool obj, int phase)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_IsBlackhandMouse_Cast_IsBlackhandMouse_To_Visibility((Visibility)(!obj), phase);
				}
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj58, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj59, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj161, obj);
				}
			}

			private void Update_SupportSurfaceCalib(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj68, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj69, obj);
				}
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj71, obj);
				}
			}

			private void Update_SupportSingleButtonSurfaceCalib(bool obj, int phase)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_SupportSingleButtonSurfaceCalib_Cast_SupportSingleButtonSurfaceCalib_To_Visibility((Visibility)(!obj), phase);
				}
			}

			private void Update_SupportSingleButtonSurfaceCalib_Cast_SupportSingleButtonSurfaceCalib_To_Visibility(Visibility obj, int phase)
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj70, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj75, obj);
				}
			}

			private void Update_LODComboBoxVisible(bool obj, int phase)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_LODComboBoxVisible_Cast_LODComboBoxVisible_To_Visibility((Visibility)(!obj), phase);
				}
			}

			private void Update_LODComboBoxVisible_Cast_LODComboBoxVisible_To_Visibility(Visibility obj, int phase)
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj74, obj);
				}
			}

			private void Update_LODComboBoxEnabled(bool obj, int phase)
			{
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj76, obj);
				}
			}

			private void Update_LODValues(ObservableCollection<string> obj, int phase)
			{
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource((ItemsControl)(object)obj76, obj, null);
				}
			}

			private void Update_LODSelectedIndex(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex((Selector)(object)obj76, obj);
				}
			}

			private void Update_SeparateXYValues(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked((ToggleButton)(object)obj104, obj, null);
				}
			}

			private void Update_IsBlackhandMouse_Cast_IsBlackhandMouse_To_Visibility(Visibility obj, int phase)
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				//IL_004e: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_007e: Unknown result type (might be due to invalid IL or missing references)
				//IL_008a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0096: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj104, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj111, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj112, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj113, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj114, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj115, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj116, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj117, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj118, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj119, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj120, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj121, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj122, obj);
				}
			}

			private void Update_DPI1X(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj105, obj);
				}
			}

			private void Update_DPI1Y(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj106, obj);
				}
			}

			private void Update_DPI2X(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj107, obj);
				}
			}

			private void Update_DPI2Y(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj108, obj);
				}
			}

			private void Update_DPI3X(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj109, obj);
				}
			}

			private void Update_DPI3Y(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj110, obj);
				}
			}

			private void Update_DPI4X(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj112, obj);
				}
			}

			private void Update_DPI4Y(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj115, obj);
				}
			}

			private void Update_DPI5X(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj118, obj);
				}
			}

			private void Update_DPI5Y(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj121, obj);
				}
			}

			private void Update_DPI1_XYMIN(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Minimum((RangeBase)(object)obj123, obj);
				}
			}

			private void Update_DPI1_XYMAX(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Maximum((RangeBase)(object)obj123, obj);
				}
			}

			private void Update_DPI1XYSliderEnabled(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj123, obj);
				}
			}

			private void Update_DPI1XY(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj123, obj);
				}
			}

			private void Update_DPIXYMIN(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Minimum((RangeBase)(object)obj124, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Minimum((RangeBase)(object)obj125, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Minimum((RangeBase)(object)obj126, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Minimum((RangeBase)(object)obj128, obj);
				}
			}

			private void Update_DPIXYMAX(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Maximum((RangeBase)(object)obj124, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Maximum((RangeBase)(object)obj125, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Maximum((RangeBase)(object)obj126, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Maximum((RangeBase)(object)obj128, obj);
				}
			}

			private void Update_DPI2XYSliderEnabled(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj124, obj);
				}
			}

			private void Update_DPI2XY(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj124, obj);
				}
			}

			private void Update_DPI3XYSliderEnabled(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj125, obj);
				}
			}

			private void Update_DPI3XY(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj125, obj);
				}
			}

			private void Update_DPI4XYSliderEnabled(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj126, obj);
				}
			}

			private void Update_FiveLevelsOfDPIVisible(bool obj, int phase)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_FiveLevelsOfDPIVisible_Cast_FiveLevelsOfDPIVisible_To_Visibility((Visibility)(!obj), phase);
				}
			}

			private void Update_FiveLevelsOfDPIVisible_Cast_FiveLevelsOfDPIVisible_To_Visibility(Visibility obj, int phase)
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				//IL_0063: Unknown result type (might be due to invalid IL or missing references)
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj126, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj127, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj128, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj129, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj150, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj151, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj152, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj153, obj);
				}
			}

			private void Update_DPI4XY(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj126, obj);
				}
			}

			private void Update_DPI5XYSliderEnabled(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj128, obj);
				}
			}

			private void Update_DPI5XY(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj128, obj);
				}
			}

			private void Update_SelectedIndex2ReportRate(ReportRate obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem((Selector)(object)obj132, obj, null);
				}
			}

			private void Update_ReportRate2Values(ObservableCollection<ReportRate> obj, int phase)
			{
				bindingsTracking.UpdateChildListeners_ReportRate2Values(obj);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource((ItemsControl)(object)obj132, obj, null);
				}
			}

			private void Update_SelectedIndex3ReportRate(ReportRate obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem((Selector)(object)obj133, obj, null);
				}
			}

			private void Update_ReportRate3Values(ObservableCollection<ReportRate> obj, int phase)
			{
				bindingsTracking.UpdateChildListeners_ReportRate3Values(obj);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource((ItemsControl)(object)obj133, obj, null);
				}
			}

			private void Update_SelectedIndex4ReportRate(ReportRate obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem((Selector)(object)obj134, obj, null);
				}
			}

			private void Update_ReportRate4Values(ObservableCollection<ReportRate> obj, int phase)
			{
				bindingsTracking.UpdateChildListeners_ReportRate4Values(obj);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource((ItemsControl)(object)obj134, obj, null);
				}
			}

			private void Update_SelectedIndex5ReportRate(ReportRate obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem((Selector)(object)obj135, obj, null);
				}
			}

			private void Update_ReportRate5Values(ObservableCollection<ReportRate> obj, int phase)
			{
				bindingsTracking.UpdateChildListeners_ReportRate5Values(obj);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource((ItemsControl)(object)obj135, obj, null);
				}
			}

			private void Update_SelectedIndex2RFReportRate(ReportRate obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem((Selector)(object)obj137, obj, null);
				}
			}

			private void Update_ReportRate2RFValues(ObservableCollection<ReportRate> obj, int phase)
			{
				bindingsTracking.UpdateChildListeners_ReportRate2RFValues(obj);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource((ItemsControl)(object)obj137, obj, null);
				}
			}

			private void Update_SelectedIndex3RFReportRate(ReportRate obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem((Selector)(object)obj138, obj, null);
				}
			}

			private void Update_ReportRate3RFValues(ObservableCollection<ReportRate> obj, int phase)
			{
				bindingsTracking.UpdateChildListeners_ReportRate3RFValues(obj);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource((ItemsControl)(object)obj138, obj, null);
				}
			}

			private void Update_SelectedIndex4RFReportRate(ReportRate obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem((Selector)(object)obj139, obj, null);
				}
			}

			private void Update_ReportRate4RFValues(ObservableCollection<ReportRate> obj, int phase)
			{
				bindingsTracking.UpdateChildListeners_ReportRate4RFValues(obj);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource((ItemsControl)(object)obj139, obj, null);
				}
			}

			private void Update_SelectedIndex5RFReportRate(ReportRate obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem((Selector)(object)obj140, obj, null);
				}
			}

			private void Update_ReportRate5RFValues(ObservableCollection<ReportRate> obj, int phase)
			{
				bindingsTracking.UpdateChildListeners_ReportRate5RFValues(obj);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource((ItemsControl)(object)obj140, obj, null);
				}
			}

			private void Update_DPIEnableCheckBoxEnabled(bool obj, int phase)
			{
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj144, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj146, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj148, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj150, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled((Control)(object)obj152, obj);
				}
			}

			private void Update_DPI1(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked((ToggleButton)(object)obj144, obj, null);
				}
			}

			private void Update_DPI2(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked((ToggleButton)(object)obj146, obj, null);
				}
			}

			private void Update_DPI3(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked((ToggleButton)(object)obj148, obj, null);
				}
			}

			private void Update_DPI4(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked((ToggleButton)(object)obj150, obj, null);
				}
			}

			private void Update_DPI5(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked((ToggleButton)(object)obj152, obj, null);
				}
			}

			private void Update_LODSliderVisible(bool obj, int phase)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_LODSliderVisible_Cast_LODSliderVisible_To_Visibility((Visibility)(!obj), phase);
				}
			}

			private void Update_LODSliderVisible_Cast_LODSliderVisible_To_Visibility(Visibility obj, int phase)
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj157, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj160, obj);
				}
			}

			private void Update_LOD(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj161, obj);
				}
			}

			private void Update_Scroll(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj163, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj164, obj.ToString(), null);
				}
			}

			private void Update_DoubleClick(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value((RangeBase)(object)obj165, obj);
				}
			}

			private void Update_SleepTimer(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked((ToggleButton)(object)obj167, obj, null);
				}
			}

			private void Update_SleepTimerValues(ObservableCollection<string> obj, int phase)
			{
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource((ItemsControl)(object)obj168, obj, null);
				}
			}

			private void Update_SleepTimerSelectedIndex(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex((Selector)(object)obj168, obj);
				}
			}

			private void Update_IsSystemThemeEditing_Cast_IsSystemThemeEditing_To_Visibility(Visibility obj, int phase)
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj169, obj);
				}
			}

			private void Update_SwitchButtons(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked((ToggleButton)(object)obj170, obj, null);
				}
			}

			private void Update_EnableMouseAcceleration(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked((ToggleButton)(object)obj173, obj, null);
				}
			}

			private void Update_EnduranceAndPowerSavingVisible(bool obj, int phase)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_EnduranceAndPowerSavingVisible_Cast_EnduranceAndPowerSavingVisible_To_Visibility((Visibility)(!obj), phase);
				}
			}

			private void Update_EnduranceAndPowerSavingVisible_Cast_EnduranceAndPowerSavingVisible_To_Visibility(Visibility obj, int phase)
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj176, obj);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility((UIElement)(object)obj177, obj);
				}
			}

			private void Update_PollingRateDelay(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked((ToggleButton)(object)obj178, obj, null);
				}
			}

			private void Update_PollingRateDelayValues(ObservableCollection<int> obj, int phase)
			{
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource((ItemsControl)(object)obj179, obj, null);
				}
			}

			private void Update_PollingRateDelaySelectedIndex(int obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex((Selector)(object)obj179, obj);
				}
			}

			private void Update_EnableLightingPowerSaving(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked((ToggleButton)(object)obj182, obj, null);
				}
			}

			private void Update_EnableAutoEnduranceMode(bool obj, int phase)
			{
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked((ToggleButton)(object)obj185, obj, null);
				}
			}

			private void UpdateTwoWay_47_IsChecked()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.SleepModeWokeup = ((ToggleButton)obj47).IsChecked.Value;
				}
			}

			private void UpdateTwoWay_48_IsChecked()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.MouseMove = ((ToggleButton)obj48).IsChecked.Value;
				}
			}

			private void UpdateTwoWay_49_IsChecked()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.ButtonPress = ((ToggleButton)obj49).IsChecked.Value;
				}
			}

			private void UpdateTwoWay_51_IsOn()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.EnduranceModeStatus = obj51.IsOn;
				}
			}

			private void UpdateTwoWay_52_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.EnduranceModeThreshold = (int)((RangeBase)obj52).Value;
				}
			}

			private void UpdateTwoWay_76_SelectedIndex()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.LODSelectedIndex = ((Selector)obj76).SelectedIndex;
				}
			}

			private void UpdateTwoWay_104_IsChecked()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.SeparateXYValues = ((ToggleButton)obj104).IsChecked.Value;
				}
			}

			private void UpdateTwoWay_105_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI1X = (int)((RangeBase)obj105).Value;
				}
			}

			private void UpdateTwoWay_106_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI1Y = (int)((RangeBase)obj106).Value;
				}
			}

			private void UpdateTwoWay_107_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI2X = (int)((RangeBase)obj107).Value;
				}
			}

			private void UpdateTwoWay_108_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI2Y = (int)((RangeBase)obj108).Value;
				}
			}

			private void UpdateTwoWay_109_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI3X = (int)((RangeBase)obj109).Value;
				}
			}

			private void UpdateTwoWay_110_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI3Y = (int)((RangeBase)obj110).Value;
				}
			}

			private void UpdateTwoWay_112_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI4X = (int)((RangeBase)obj112).Value;
				}
			}

			private void UpdateTwoWay_115_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI4Y = (int)((RangeBase)obj115).Value;
				}
			}

			private void UpdateTwoWay_118_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI5X = (int)((RangeBase)obj118).Value;
				}
			}

			private void UpdateTwoWay_121_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI5Y = (int)((RangeBase)obj121).Value;
				}
			}

			private void UpdateTwoWay_123_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI1XY = (int)((RangeBase)obj123).Value;
				}
			}

			private void UpdateTwoWay_124_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI2XY = (int)((RangeBase)obj124).Value;
				}
			}

			private void UpdateTwoWay_125_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI3XY = (int)((RangeBase)obj125).Value;
				}
			}

			private void UpdateTwoWay_126_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI4XY = (int)((RangeBase)obj126).Value;
				}
			}

			private void UpdateTwoWay_128_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI5XY = (int)((RangeBase)obj128).Value;
				}
			}

			private void UpdateTwoWay_132_SelectedItem()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.SelectedIndex2ReportRate = (ReportRate)((Selector)obj132).SelectedItem;
				}
			}

			private void UpdateTwoWay_132_ItemsSource()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.ReportRate2Values = (ObservableCollection<ReportRate>)((ItemsControl)obj132).ItemsSource;
				}
			}

			private void UpdateTwoWay_133_SelectedItem()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.SelectedIndex3ReportRate = (ReportRate)((Selector)obj133).SelectedItem;
				}
			}

			private void UpdateTwoWay_133_ItemsSource()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.ReportRate3Values = (ObservableCollection<ReportRate>)((ItemsControl)obj133).ItemsSource;
				}
			}

			private void UpdateTwoWay_134_SelectedItem()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.SelectedIndex4ReportRate = (ReportRate)((Selector)obj134).SelectedItem;
				}
			}

			private void UpdateTwoWay_134_ItemsSource()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.ReportRate4Values = (ObservableCollection<ReportRate>)((ItemsControl)obj134).ItemsSource;
				}
			}

			private void UpdateTwoWay_135_SelectedItem()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.SelectedIndex5ReportRate = (ReportRate)((Selector)obj135).SelectedItem;
				}
			}

			private void UpdateTwoWay_135_ItemsSource()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.ReportRate5Values = (ObservableCollection<ReportRate>)((ItemsControl)obj135).ItemsSource;
				}
			}

			private void UpdateTwoWay_137_SelectedItem()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.SelectedIndex2RFReportRate = (ReportRate)((Selector)obj137).SelectedItem;
				}
			}

			private void UpdateTwoWay_137_ItemsSource()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.ReportRate2RFValues = (ObservableCollection<ReportRate>)((ItemsControl)obj137).ItemsSource;
				}
			}

			private void UpdateTwoWay_138_SelectedItem()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.SelectedIndex3RFReportRate = (ReportRate)((Selector)obj138).SelectedItem;
				}
			}

			private void UpdateTwoWay_138_ItemsSource()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.ReportRate3RFValues = (ObservableCollection<ReportRate>)((ItemsControl)obj138).ItemsSource;
				}
			}

			private void UpdateTwoWay_139_SelectedItem()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.SelectedIndex4RFReportRate = (ReportRate)((Selector)obj139).SelectedItem;
				}
			}

			private void UpdateTwoWay_139_ItemsSource()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.ReportRate4RFValues = (ObservableCollection<ReportRate>)((ItemsControl)obj139).ItemsSource;
				}
			}

			private void UpdateTwoWay_140_SelectedItem()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.SelectedIndex5RFReportRate = (ReportRate)((Selector)obj140).SelectedItem;
				}
			}

			private void UpdateTwoWay_140_ItemsSource()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.ReportRate5RFValues = (ObservableCollection<ReportRate>)((ItemsControl)obj140).ItemsSource;
				}
			}

			private void UpdateTwoWay_144_IsChecked()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI1 = ((ToggleButton)obj144).IsChecked.Value;
				}
			}

			private void UpdateTwoWay_146_IsChecked()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI2 = ((ToggleButton)obj146).IsChecked.Value;
				}
			}

			private void UpdateTwoWay_148_IsChecked()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI3 = ((ToggleButton)obj148).IsChecked.Value;
				}
			}

			private void UpdateTwoWay_150_IsChecked()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI4 = ((ToggleButton)obj150).IsChecked.Value;
				}
			}

			private void UpdateTwoWay_152_IsChecked()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DPI5 = ((ToggleButton)obj152).IsChecked.Value;
				}
			}

			private void UpdateTwoWay_161_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.LOD = (int)((RangeBase)obj161).Value;
				}
			}

			private void UpdateTwoWay_163_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.Scroll = (int)((RangeBase)obj163).Value;
				}
			}

			private void UpdateTwoWay_164_Text()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.Scroll = (int)XamlBindingHelper.ConvertValue(typeof(int), (object)obj164.Text);
				}
			}

			private void UpdateTwoWay_165_Value()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.DoubleClick = (int)((RangeBase)obj165).Value;
				}
			}

			private void UpdateTwoWay_167_IsChecked()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.SleepTimer = ((ToggleButton)obj167).IsChecked.Value;
				}
			}

			private void UpdateTwoWay_168_SelectedIndex()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.SleepTimerSelectedIndex = ((Selector)obj168).SelectedIndex;
				}
			}

			private void UpdateTwoWay_170_IsChecked()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.SwitchButtons = ((ToggleButton)obj170).IsChecked.Value;
				}
			}

			private void UpdateTwoWay_173_IsChecked()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.EnableMouseAcceleration = ((ToggleButton)obj173).IsChecked.Value;
				}
			}

			private void UpdateTwoWay_178_IsChecked()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.PollingRateDelay = ((ToggleButton)obj178).IsChecked.Value;
				}
			}

			private void UpdateTwoWay_179_SelectedIndex()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.PollingRateDelaySelectedIndex = ((Selector)obj179).SelectedIndex;
				}
			}

			private void UpdateTwoWay_182_IsChecked()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.EnableLightingPowerSaving = ((ToggleButton)obj182).IsChecked.Value;
				}
			}

			private void UpdateTwoWay_185_IsChecked()
			{
				if (initialized && (UserControl)(object)dataRoot != (UserControl)null)
				{
					dataRoot.EnableAutoEnduranceMode = ((ToggleButton)obj185).IsChecked.Value;
				}
			}
		}

		private LocaleHelper localeHelper = LocaleHelper.Instance;

		private IAFXModelPlugin _plugin;

		private IDictionary<string, string> _settings;

		private int _instance;

		private IMessagingInternal _iMessaging;

		private ISettingsInternal _iSettings;

		private bool _doNotFireSettingChanged;

		private bool _isBlackhandMouse;

		private bool _isPrimaxMouse;

		private bool _supportAutoManSurfaceCalib;

		private bool _pollingRateDelay;

		private bool _lodSliderVisible;

		private bool _switchPrimaryBtnsSettingsVisible;

		private bool _lodComboBoxVisible;

		private bool _lodComboBoxEnabled;

		private bool _fiveLevelsOfDPIVisible;

		private bool _supportSurfaceCalib;

		private ObservableCollection<int> _pollingRateDelayValues;

		private int _pollingRateDelayIndexMax;

		private int _pollingRateDelaySelectedIndex;

		private bool _enableMouseAcceleration;

		private bool _switchButtons;

		private bool _sleepTimer;

		private ObservableCollection<string> _sleepTimerValues;

		private int _sleepTimerSelectedIndex;

		private ObservableCollection<string> _lodValues;

		private ObservableCollection<ReportRate> _reportRate1Values;

		private ObservableCollection<ReportRate> _reportRate2Values;

		private ObservableCollection<ReportRate> _reportRate3Values;

		private ObservableCollection<ReportRate> _reportRate4Values;

		private ObservableCollection<ReportRate> _reportRate5Values;

		private ObservableCollection<ReportRate> _reportRate1RFValues;

		private ObservableCollection<ReportRate> _reportRate2RFValues;

		private ObservableCollection<ReportRate> _reportRate3RFValues;

		private ObservableCollection<ReportRate> _reportRate4RFValues;

		private ObservableCollection<ReportRate> _reportRate5RFValues;

		private int _tilt;

		private int _doubleClick;

		private int _lod;

		private int _scroll;

		private bool _dpi1;

		private bool _dpi2;

		private bool _dpi3;

		private bool _dpi4;

		private bool _dpi5;

		private int _dpi1xy;

		private int _dpi2xy;

		private int _dpi3xy;

		private int _dpi4xy;

		private int _dpi5xy;

		private int _dpi1x;

		private int _dpi1y;

		private int _dpi2x;

		private int _dpi2y;

		private int _dpi3x;

		private int _dpi3y;

		private int _dpi4x;

		private int _dpi4y;

		private int _dpi5x;

		private int _dpi5y;

		private int _dpiXyMax;

		private int _dpiXyMin;

		private int _dpi1_XyMin;

		private int _dpi1_XyMax;

		private bool _separateXYValues;

		private string _currentFirmwareVersion;

		private string _newFirmwareVersion;

		private string _currentWirelessDeviceFirmwareVersion;

		private string _newWirelessDeviceFirmwareVersion;

		private bool _isNewFirmwareVersionAvailable;

		private bool _isNewWirelessDeviceFirmwareVersionAvailable;

		private bool _isSystemThemeEditing;

		private bool _disableWindowsOSSettings;

		private int _batteryLevel;

		private BatteryStates _batteryState;

		private bool _isWireless;

		private bool _isBatteryCharging;

		private int _dpiLevel;

		private bool _supportFirmwareUpdateWireless;

		private bool _enableLightingPowerSaving;

		private bool _motionDetectModeStatus;

		private bool _isEnduranceAndPowerSavingVisible;

		private bool _enableAutoEnduranceMode;

		private bool _isBatteryChargingQCMode;

		private bool _isEnduranceModeON;

		private bool _invalidMetaData;

		private int currentDpiLevel;

		private bool dpiButtonPressed;

		private string _deviceName;

		private bool _enduranceModeStatus;

		private int _enduranceModeThreshold;

		private int _sleepModeTimer;

		private bool _sleepModeWokeup;

		private bool _mouseMove;

		private bool _buttonPress;

		private int _lodSelectedIndex;

		private ReportRate _selectedIndex1ReportRate;

		private ReportRate _selectedIndex2ReportRate;

		private ReportRate _selectedIndex3ReportRate;

		private ReportRate _selectedIndex4ReportRate;

		private ReportRate _selectedIndex5ReportRate;

		private ReportRate _selectedIndex1RFReportRate;

		private ReportRate _selectedIndex2RFReportRate;

		private ReportRate _selectedIndex3RFReportRate;

		private ReportRate _selectedIndex4RFReportRate;

		private ReportRate _selectedIndex5RFReportRate;

		private bool _dPI2XYSliderEnabled;

		private bool _dPI3XYSliderEnabled;

		private bool _dPI4XYSliderEnabled;

		private bool _dPI5XYSliderEnabled;

		private static string codeBaseLocation = Assembly.GetExecutingAssembly().Location;

		private static UriBuilder codeBaseUri = new UriBuilder(codeBaseLocation);

		private string unescapeDataAssemblyPath = Uri.UnescapeDataString(codeBaseUri.Path);

		private bool isCombinedFWUpdateSupported;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		private CombinedFWUpdatePreConditionHelper _combinedFWUpdatePreConditionHelper;

		private FWUpdateHelper _fWUpdateHelper;

		private bool _isFirmwareRequestedFromToast;

		private bool allowUncheck;

		private CheckBox CurrentDPI;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid SettingsTab;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TabView SettingsTabView;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TabViewItem SettingsTabViewItem;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TabViewItem DPITabViewItem;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TabViewItem SurfaceCalibrationTabViewItem;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TabViewItem BatteryTabViewItem;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TabViewItem UpdateTabViewItem;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ContentControl UpdateControls;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private StackPanel IndivisualFwUpdate;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private StackPanel CombinedFwUpdate;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockFirmareUpdateMessage;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock txtInvalidMetadata;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Button buttonRefreshPreConditions;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Button buttonUpdateFirmware;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Button buttonFactoryReset;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock cableConnectedText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock dongleConnectedText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path dongleConnectedPath;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path dongleNotConnectedPath;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path cableConnectedPath;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path cableNotConnectedPath;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock NewMouseVersion;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock CurrentMouseVersion;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock NewDongleVersion;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock CurrentDongleVersion;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockWirelessDeviceFirmareUpdateMessage;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Button buttonUpdateWirelessFirmware;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockWirelessDeviceFirmareUpdateWarningMessage;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock NewVersion;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock CurrentVersion;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private CheckBox SleepModewokeup;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private CheckBox Mousemovement;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private CheckBox Buttonpress;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider lowSleepMode;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ToggleSwitch EnduranceModeSwitch;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider lowBatteryThreshold;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock txtBlockSurfaceCalibrationHeading;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private RadioButton radioButtonAutoCalibration;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private RadioButton radioButtonManualCalibration;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockCalibrationHelp;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image imageCalibration;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private StackPanel stackPanelCalibrationProgress;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private StackPanel stackPanelRestartCalibration;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Button buttonRestartCalibration;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Ellipse ellipseCalibrationNumber3;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Ellipse ellipseCalibrationNumber2;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Ellipse ellipseCalibrationNumber1;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private StackPanel stackPanelStartCalibration;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Button buttonStartCalibration;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock txtBlockCalibrationStatus;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ProgressBar progressBarCalibrationStatus;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock txtBlockLODCalibrationHelpText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ComboBox comboBoxLOD;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private StackPanel DPIsettingspanel;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid gridBothXYValuesHeader;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid gridBothXYValues;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid gridseparateXYValues;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private CheckBox checkBoxSeparateXYValues;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDPI1X;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDPI1Y;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDPI2X;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDPI2Y;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDPI3X;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDPI3Y;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDPI4X;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDPI4Y;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDPI5X;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDPI5Y;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDPI1XY;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDPI2XY;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDPI3XY;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDPI4XY;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDPI5XY;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid PollingRatePanel;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ComboBox PR1;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ComboBox PR2;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ComboBox PR3;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ComboBox PR4;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ComboBox PR5;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ComboBox PR1RF;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ComboBox PR2RF;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ComboBox PR3RF;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ComboBox PR4RF;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ComboBox PR5RF;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Ellipse PollingRateTooltipEllipse;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path PollingRateTooltip;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private StackPanel Sensitivity;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private CheckBox checkBoxDPI1XY;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock dpi1;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private CheckBox checkBoxDPI2XY;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock dpi2;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private CheckBox checkBoxDPI3XY;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock dpi3;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private CheckBox checkBoxDPI4XY;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock dpi4;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private CheckBox checkBoxDPI5XY;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock dpi5;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ContentControl MouseSettingsDeviceLevelControls;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ContentControl MouseSettingsOSLevelControls;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid slidersGrid;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock txtBlockMouseSettingsOSLevelHelpText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderLod;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockLod;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderScroll;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockScroll;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Slider sliderDoubleClick;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockDoubleClick;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private CheckBox checkBoxSleepTimer;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ComboBox comboBoxSleepTimer;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock Minutes;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private CheckBox checkBoxSwitchButtons;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Ellipse SwitchprimaryandsecondaryToolTipEllipse;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path SwitchprimaryandsecondaryToolTip;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private CheckBox checkBoxEnableMouseAcceleration;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Ellipse EnableMouseAccelerationToolTipEllipse;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path EnableMouseAccelerationToolTip;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private CheckBox checkBoxPollingRateDelay;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ComboBox comboBoxPollingRateDelay;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Ellipse PollingRateDelayToolTipEllipse;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path PollingRateDelayToolTip;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private CheckBox EnableLightingPowerSavingCheckbox;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Ellipse EnableLightingPowerSavingToolTipEllipse;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path EnableLightingPowerSavingToolTip;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private CheckBox EnableEnduranceModeCheckbox;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Ellipse EnableEnduranceModeToolTipEllipse;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path EnableEnduranceModeToolTip;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private bool _contentLoaded;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private IMouseSettingsUserControl_Bindings Bindings;

		public ICommand RelayCommandRefreshCombinedFwUpdatePreconditions { get; }

		public bool IsSystemThemeEditing
		{
			get
			{
				return _isSystemThemeEditing;
			}
			set
			{
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Expected Obj, but got Unknown
				if (_isSystemThemeEditing != value)
				{
					_isSystemThemeEditing = value;
					dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
					{
						PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSystemThemeEditing"));
					}));
				}
			}
		}

		public bool DisableWindowsOSSettings
		{
			get
			{
				return _disableWindowsOSSettings;
			}
			set
			{
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Expected Obj, but got Unknown
				if (_disableWindowsOSSettings != value)
				{
					_disableWindowsOSSettings = value;
					dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
					{
						PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("DisableWindowsOSSettings"));
					}));
				}
			}
		}

		public bool IsBlackhandMouse
		{
			get
			{
				return _isBlackhandMouse;
			}
			set
			{
				SetProperty(ref _isBlackhandMouse, value, "IsBlackhandMouse");
			}
		}

		public bool SupportSurfaceCalib
		{
			get
			{
				if (_supportSurfaceCalib)
				{
					return true;
				}
				return false;
			}
		}

		public bool LODComboBoxEnabled => _lodComboBoxEnabled;

		public bool LODComboBoxVisible => _lodComboBoxVisible;

		public bool FiveLevelsOfDPIVisible => _fiveLevelsOfDPIVisible;

		public bool DPIEnableCheckBoxEnabled
		{
			get
			{
				bool result = true;
				if (_isPrimaxMouse)
				{
					result = false;
				}
				if (_plugin.Model == "0x302D_AW620MDongle" || _plugin.Model == "0x2120_ProMouseDongle")
				{
					result = true;
				}
				return result;
			}
		}

		public bool SupportAutoManSurfaceCalib
		{
			get
			{
				return _supportAutoManSurfaceCalib;
			}
			set
			{
				if (_supportAutoManSurfaceCalib != value)
				{
					_supportAutoManSurfaceCalib = value;
					SetProperty(ref _supportAutoManSurfaceCalib, value, "SupportAutoManSurfaceCalib");
				}
			}
		}

		public bool SupportSingleButtonSurfaceCalib
		{
			get
			{
				if (_plugin.Model == "0x3029_AW720MDongle" || _plugin.Model == "0x302a_AW320M" || _plugin.Model == "0x302D_AW620MDongle" || _plugin.Model == "0x2120_ProMouseDongle")
				{
					return false;
				}
				return _isPrimaxMouse;
			}
		}

		public bool PollingRateDelay
		{
			get
			{
				return _pollingRateDelay;
			}
			set
			{
				if (value != _pollingRateDelay)
				{
					SaveSettings("PollingRateDelay", value);
					SetProperty(ref _pollingRateDelay, value, "PollingRateDelay");
				}
			}
		}

		public ObservableCollection<int> PollingRateDelayValues => _pollingRateDelayValues;

		public int PollingRateDelaySelectedIndex
		{
			get
			{
				return _pollingRateDelaySelectedIndex;
			}
			set
			{
				if (value != _pollingRateDelaySelectedIndex)
				{
					if (_pollingRateDelaySelectedIndex != -1)
					{
						SaveSettings("PollingRateDelaySelectedIndex", value);
					}
					SetProperty(ref _pollingRateDelaySelectedIndex, value, "PollingRateDelaySelectedIndex");
				}
			}
		}

		public ObservableCollection<string> LODValues => _lodValues;

		public ObservableCollection<ReportRate> ReportRate1Values
		{
			get
			{
				return _reportRate1Values;
			}
			set
			{
				if (_reportRate1Values != value)
				{
					SetProperty(ref _reportRate1Values, value, "ReportRate1Values");
				}
			}
		}

		public ObservableCollection<ReportRate> ReportRate2Values
		{
			get
			{
				return _reportRate2Values;
			}
			set
			{
				if (_reportRate2Values != value)
				{
					SetProperty(ref _reportRate2Values, value, "ReportRate2Values");
				}
			}
		}

		public ObservableCollection<ReportRate> ReportRate3Values
		{
			get
			{
				return _reportRate3Values;
			}
			set
			{
				if (_reportRate3Values != value)
				{
					SetProperty(ref _reportRate3Values, value, "ReportRate3Values");
				}
			}
		}

		public ObservableCollection<ReportRate> ReportRate4Values
		{
			get
			{
				return _reportRate4Values;
			}
			set
			{
				if (_reportRate4Values != value)
				{
					SetProperty(ref _reportRate4Values, value, "ReportRate4Values");
				}
			}
		}

		public ObservableCollection<ReportRate> ReportRate5Values
		{
			get
			{
				return _reportRate5Values;
			}
			set
			{
				if (_reportRate5Values != value)
				{
					SetProperty(ref _reportRate5Values, value, "ReportRate5Values");
				}
			}
		}

		public ObservableCollection<ReportRate> ReportRate1RFValues
		{
			get
			{
				return _reportRate1RFValues;
			}
			set
			{
				if (_reportRate1RFValues != value)
				{
					SetProperty(ref _reportRate1RFValues, value, "ReportRate1RFValues");
				}
			}
		}

		public ObservableCollection<ReportRate> ReportRate2RFValues
		{
			get
			{
				return _reportRate2RFValues;
			}
			set
			{
				if (_reportRate2RFValues != value)
				{
					SetProperty(ref _reportRate2RFValues, value, "ReportRate2RFValues");
				}
			}
		}

		public ObservableCollection<ReportRate> ReportRate3RFValues
		{
			get
			{
				return _reportRate3RFValues;
			}
			set
			{
				if (_reportRate3RFValues != value)
				{
					SetProperty(ref _reportRate3RFValues, value, "ReportRate3RFValues");
				}
			}
		}

		public ObservableCollection<ReportRate> ReportRate4RFValues
		{
			get
			{
				return _reportRate4RFValues;
			}
			set
			{
				if (_reportRate4RFValues != value)
				{
					SetProperty(ref _reportRate4RFValues, value, "ReportRate4RFValues");
				}
			}
		}

		public ObservableCollection<ReportRate> ReportRate5RFValues
		{
			get
			{
				return _reportRate5RFValues;
			}
			set
			{
				if (_reportRate5RFValues != value)
				{
					SetProperty(ref _reportRate5RFValues, value, "ReportRate5RFValues");
				}
			}
		}

		public bool SwitchPrimaryBtnsSettingsVisible
		{
			get
			{
				return _switchPrimaryBtnsSettingsVisible;
			}
			set
			{
				if (_switchPrimaryBtnsSettingsVisible != value)
				{
					SetProperty(ref _switchPrimaryBtnsSettingsVisible, value, "SwitchPrimaryBtnsSettingsVisible");
				}
			}
		}

		public bool LODSliderVisible => _lodSliderVisible;

		public bool EnableMouseAcceleration
		{
			get
			{
				return _enableMouseAcceleration;
			}
			set
			{
				if (_enableMouseAcceleration != value)
				{
					SaveSettings("EnableMouseAcceleration", value);
					SetProperty(ref _enableMouseAcceleration, value, "EnableMouseAcceleration");
				}
			}
		}

		public bool SwitchButtons
		{
			get
			{
				return _switchButtons;
			}
			set
			{
				if (_switchButtons != value)
				{
					SaveSettings("SwitchButtons", value);
					SetProperty(ref _switchButtons, value, "SwitchButtons");
				}
			}
		}

		public bool SleepTimer
		{
			get
			{
				return _sleepTimer;
			}
			set
			{
				if (_sleepTimer != value)
				{
					SaveSettings("SleepTimer", value);
					SetProperty(ref _sleepTimer, value, "SleepTimer");
				}
			}
		}

		public ObservableCollection<string> SleepTimerValues => _sleepTimerValues;

		public int SleepTimerSelectedIndex
		{
			get
			{
				return _sleepTimerSelectedIndex;
			}
			set
			{
				if (SleepTimerSelectedIndex != value)
				{
					if (_sleepTimerSelectedIndex != -1)
					{
						SaveSettings("SleepTimerSelectedIndex", value);
					}
					SetProperty(ref _sleepTimerSelectedIndex, value, "SleepTimerSelectedIndex");
				}
			}
		}

		public int Tilt
		{
			get
			{
				return _tilt;
			}
			set
			{
				if (_tilt != value)
				{
					UpdateTexts();
					SaveSettings("Tilt", value);
					SetProperty(ref _tilt, value, "Tilt");
				}
			}
		}

		public int DoubleClick
		{
			get
			{
				return _doubleClick;
			}
			set
			{
				if (_doubleClick != value)
				{
					SaveSettings("DoubleClick", value);
					SetProperty(ref _doubleClick, value, "DoubleClick");
					UpdateTexts();
				}
			}
		}

		public int LOD
		{
			get
			{
				return _lod;
			}
			set
			{
				if (_lod != value)
				{
					UpdateTexts();
					SaveSettings("LOD", value);
					SetProperty(ref _lod, value, "LOD");
				}
			}
		}

		public int LODSelectedIndex
		{
			get
			{
				return _lodSelectedIndex;
			}
			set
			{
				if (LODComboBoxVisible && _lodSelectedIndex != value)
				{
					UpdateTexts();
					SaveSettings("LOD", value);
					SetProperty(ref _lodSelectedIndex, value, "LODSelectedIndex");
				}
			}
		}

		public ReportRate SelectedIndex1ReportRate
		{
			get
			{
				return _selectedIndex1ReportRate;
			}
			set
			{
				if (value != null && value != _selectedIndex1ReportRate)
				{
					SaveSettings("DPI1ReportRate", value.ReportRateIndex);
					SetProperty(ref _selectedIndex1ReportRate, value, "SelectedIndex1ReportRate");
				}
			}
		}

		public ReportRate SelectedIndex2ReportRate
		{
			get
			{
				return _selectedIndex2ReportRate;
			}
			set
			{
				if (value != null && value != _selectedIndex2ReportRate)
				{
					SaveSettings("DPI2ReportRate", value.ReportRateIndex);
					SetProperty(ref _selectedIndex2ReportRate, value, "SelectedIndex2ReportRate");
				}
			}
		}

		public ReportRate SelectedIndex3ReportRate
		{
			get
			{
				return _selectedIndex3ReportRate;
			}
			set
			{
				if (value != null && value != _selectedIndex3ReportRate)
				{
					SaveSettings("DPI3ReportRate", value.ReportRateIndex);
					SetProperty(ref _selectedIndex3ReportRate, value, "SelectedIndex3ReportRate");
				}
			}
		}

		public ReportRate SelectedIndex4ReportRate
		{
			get
			{
				return _selectedIndex4ReportRate;
			}
			set
			{
				if (value != null && value != _selectedIndex4ReportRate)
				{
					SaveSettings("DPI4ReportRate", value.ReportRateIndex);
					SetProperty(ref _selectedIndex4ReportRate, value, "SelectedIndex4ReportRate");
				}
			}
		}

		public ReportRate SelectedIndex5ReportRate
		{
			get
			{
				return _selectedIndex5ReportRate;
			}
			set
			{
				if (value != null && value != _selectedIndex5ReportRate)
				{
					SaveSettings("DPI5ReportRate", value.ReportRateIndex);
					SetProperty(ref _selectedIndex5ReportRate, value, "SelectedIndex5ReportRate");
				}
			}
		}

		public ReportRate SelectedIndex1RFReportRate
		{
			get
			{
				return _selectedIndex1RFReportRate;
			}
			set
			{
				if (value != null && value != _selectedIndex1RFReportRate)
				{
					SaveSettings("DPI1ReportRate", value.ReportRateIndex);
					SetProperty(ref _selectedIndex1RFReportRate, value, "SelectedIndex1RFReportRate");
				}
			}
		}

		public ReportRate SelectedIndex2RFReportRate
		{
			get
			{
				return _selectedIndex2RFReportRate;
			}
			set
			{
				if (value != null && value != _selectedIndex2RFReportRate)
				{
					SaveSettings("DPI2ReportRate", value.ReportRateIndex);
					SetProperty(ref _selectedIndex2RFReportRate, value, "SelectedIndex2RFReportRate");
				}
			}
		}

		public ReportRate SelectedIndex3RFReportRate
		{
			get
			{
				return _selectedIndex3RFReportRate;
			}
			set
			{
				if (value != null && value != _selectedIndex3RFReportRate)
				{
					SaveSettings("DPI3ReportRate", value.ReportRateIndex);
					SetProperty(ref _selectedIndex3RFReportRate, value, "SelectedIndex3RFReportRate");
				}
			}
		}

		public ReportRate SelectedIndex4RFReportRate
		{
			get
			{
				return _selectedIndex4RFReportRate;
			}
			set
			{
				if (value != null && value != _selectedIndex4RFReportRate)
				{
					SaveSettings("DPI4ReportRate", value.ReportRateIndex);
					SetProperty(ref _selectedIndex4RFReportRate, value, "SelectedIndex4RFReportRate");
				}
			}
		}

		public ReportRate SelectedIndex5RFReportRate
		{
			get
			{
				return _selectedIndex5RFReportRate;
			}
			set
			{
				if (value != null && value != _selectedIndex5RFReportRate)
				{
					SaveSettings("DPI5ReportRate", value.ReportRateIndex);
					SetProperty(ref _selectedIndex5RFReportRate, value, "SelectedIndex5RFReportRate");
				}
			}
		}

		public int Scroll
		{
			get
			{
				return _scroll;
			}
			set
			{
				if (_scroll != value)
				{
					SaveSettings("Scroll", value);
					SetProperty(ref _scroll, value, "Scroll");
				}
			}
		}

		public bool DPI1
		{
			get
			{
				return _dpi1;
			}
			set
			{
				if (_dpi1 != value)
				{
					SetProperty(ref _dpi1, value, "DPI1");
				}
			}
		}

		public bool DPI2
		{
			get
			{
				return _dpi2;
			}
			set
			{
				if (_dpi2 != value)
				{
					SetProperty(ref _dpi2, value, "DPI2");
					SetProperty(ref _dPI2XYSliderEnabled, value, "DPI2XYSliderEnabled");
				}
			}
		}

		public bool DPI3
		{
			get
			{
				return _dpi3;
			}
			set
			{
				if (_dpi3 != value)
				{
					SetProperty(ref _dpi3, value, "DPI3");
					SetProperty(ref _dPI3XYSliderEnabled, value, "DPI3XYSliderEnabled");
				}
			}
		}

		public bool DPI4
		{
			get
			{
				return _dpi4;
			}
			set
			{
				if (_dpi4 != value)
				{
					SetProperty(ref _dpi4, value, "DPI4");
					SetProperty(ref _dPI4XYSliderEnabled, value, "DPI4XYSliderEnabled");
				}
			}
		}

		public bool DPI5
		{
			get
			{
				return _dpi5;
			}
			set
			{
				if (_dpi5 != value)
				{
					SetProperty(ref _dpi5, value, "DPI5");
					SetProperty(ref _dPI5XYSliderEnabled, value, "DPI5XYSliderEnabled");
				}
			}
		}

		public int DPI1XY
		{
			get
			{
				return _dpi1xy;
			}
			set
			{
				if (_dpi1x != value)
				{
					SaveSettings("DPI1XY", value);
					SetProperty(ref _dpi1xy, value, "DPI1XY");
				}
			}
		}

		public int DPI2XY
		{
			get
			{
				return _dpi2xy;
			}
			set
			{
				if (_dpi2xy != value)
				{
					SaveSettings("DPI2XY", value);
					SetDPICheckBoxAbility(2, value != 0);
					SetProperty(ref _dpi2xy, value, "DPI2XY");
				}
			}
		}

		public int DPI3XY
		{
			get
			{
				return _dpi3xy;
			}
			set
			{
				if (_dpi3xy != value)
				{
					SaveSettings("DPI3XY", value);
					SetDPICheckBoxAbility(3, value != 0);
					SetProperty(ref _dpi3xy, value, "DPI3XY");
				}
			}
		}

		public int DPI4XY
		{
			get
			{
				return _dpi4xy;
			}
			set
			{
				if (_dpi4xy != value)
				{
					SaveSettings("DPI4XY", value);
					SetDPICheckBoxAbility(4, value != 0);
					SetProperty(ref _dpi4xy, value, "DPI4XY");
				}
			}
		}

		public int DPI5XY
		{
			get
			{
				return _dpi5xy;
			}
			set
			{
				if (_dpi5xy != value)
				{
					SaveSettings("DPI5XY", value);
					SetDPICheckBoxAbility(5, value != 0);
					SetProperty(ref _dpi5xy, value, "DPI5XY");
				}
			}
		}

		public bool DPI1XYSliderEnabled
		{
			get
			{
				bool result = false;
				if (_isPrimaxMouse)
				{
					result = true;
				}
				else if (DPI1)
				{
					result = true;
				}
				return result;
			}
		}

		public bool DPI2XYSliderEnabled
		{
			get
			{
				bool result = false;
				if (_isPrimaxMouse)
				{
					result = true;
				}
				else if (DPI2)
				{
					result = true;
				}
				return result;
			}
		}

		public bool DPI3XYSliderEnabled
		{
			get
			{
				bool result = false;
				if (_isPrimaxMouse)
				{
					result = true;
				}
				else if (DPI4)
				{
					result = true;
				}
				return result;
			}
		}

		public bool DPI4XYSliderEnabled
		{
			get
			{
				bool result = false;
				if (_isPrimaxMouse)
				{
					result = true;
				}
				else if (DPI4)
				{
					result = true;
				}
				return result;
			}
		}

		public bool DPI5XYSliderEnabled
		{
			get
			{
				bool result = false;
				if (_isPrimaxMouse)
				{
					result = true;
				}
				else if (DPI5)
				{
					result = true;
				}
				return result;
			}
		}

		public bool SeparateXYValues
		{
			get
			{
				return _separateXYValues;
			}
			set
			{
				if (_separateXYValues != value)
				{
					SaveSettings("SeparateXYValues", value);
					SetProperty(ref _separateXYValues, value, "SeparateXYValues");
					if (gridBothXYValues != (Grid)null)
					{
						((UIElement)gridBothXYValues).Visibility = (Visibility)(_separateXYValues ? 1 : 0);
					}
					if (gridseparateXYValues != (Grid)null)
					{
						((UIElement)gridseparateXYValues).Visibility = (Visibility)(!_separateXYValues);
					}
				}
			}
		}

		public int DPI1X
		{
			get
			{
				return _dpi1x;
			}
			set
			{
				if (_dpi1x != value)
				{
					SaveSettings("DPI1X", value);
					SetProperty(ref _dpi1x, value, "DPI1X");
				}
			}
		}

		public int DPI1Y
		{
			get
			{
				return _dpi1y;
			}
			set
			{
				if (_dpi1y != value)
				{
					SaveSettings("DPI1Y", value);
					SetProperty(ref _dpi1y, value, "DPI1Y");
				}
			}
		}

		public int DPIXYMAX => _dpiXyMax;

		public int DPIXYMIN => _dpiXyMin;

		public int DPI1_XYMAX => _dpi1_XyMax;

		public int DPI1_XYMIN => _dpi1_XyMin;

		public int DPI2X
		{
			get
			{
				return _dpi2x;
			}
			set
			{
				if (_dpi2x != value)
				{
					SaveSettings("DPI2X", value);
					SetProperty(ref _dpi2x, value, "DPI2X");
				}
			}
		}

		public int DPI2Y
		{
			get
			{
				return _dpi2y;
			}
			set
			{
				if (_dpi2y != value)
				{
					SaveSettings("DPI2Y", value);
					SetProperty(ref _dpi2y, value, "DPI2Y");
				}
			}
		}

		public int DPI3X
		{
			get
			{
				return _dpi3x;
			}
			set
			{
				if (_dpi3x != value)
				{
					SaveSettings("DPI3X", value);
					SetProperty(ref _dpi3x, value, "DPI3X");
				}
			}
		}

		public int DPI3Y
		{
			get
			{
				return _dpi3y;
			}
			set
			{
				if (_dpi3y != value)
				{
					SaveSettings("DPI3Y", value);
					SetProperty(ref _dpi3y, value, "DPI3Y");
				}
			}
		}

		public int DPI4X
		{
			get
			{
				return _dpi4x;
			}
			set
			{
				if (_dpi4x != value)
				{
					SaveSettings("DPI4X", value);
					SetProperty(ref _dpi4x, value, "DPI4X");
				}
			}
		}

		public int DPI4Y
		{
			get
			{
				return _dpi4y;
			}
			set
			{
				if (_dpi4y != value)
				{
					SaveSettings("DPI4Y", value);
					SetProperty(ref _dpi4y, value, "DPI4Y");
				}
			}
		}

		public int DPI5X
		{
			get
			{
				return _dpi5x;
			}
			set
			{
				if (_dpi5x != value)
				{
					SaveSettings("DPI5X", value);
					SetProperty(ref _dpi5x, value, "DPI5X");
				}
			}
		}

		public int DPI5Y
		{
			get
			{
				return _dpi5y;
			}
			set
			{
				if (_dpi5y != value)
				{
					SaveSettings("DPI5Y", value);
					SetProperty(ref _dpi5y, value, "DPI5Y");
				}
			}
		}

		public string CurrentFirmwareVersion
		{
			get
			{
				return _currentFirmwareVersion;
			}
			set
			{
				if (_currentFirmwareVersion != value)
				{
					SetProperty(ref _currentFirmwareVersion, value, "CurrentFirmwareVersion");
				}
			}
		}

		public string NewFirmwareVersion
		{
			get
			{
				return _newFirmwareVersion;
			}
			set
			{
				if (_newFirmwareVersion != value)
				{
					SetProperty(ref _newFirmwareVersion, value, "NewFirmwareVersion");
				}
			}
		}

		public bool IsNewFirmwareVersionAvailable
		{
			get
			{
				return _isNewFirmwareVersionAvailable;
			}
			set
			{
				if (_isNewFirmwareVersionAvailable != value)
				{
					SetProperty(ref _isNewFirmwareVersionAvailable, value, "IsNewFirmwareVersionAvailable");
					((IAFXModelNotifierInternal)_plugin)?.FireActionRequired(_instance, 5);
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
				if (_batteryLevel != value)
				{
					SetProperty(ref _batteryLevel, value, "BatteryLevel");
					((IAFXModelNotifierInternal)_plugin)?.FireActionRequired(_instance, 5);
				}
			}
		}

		public BatteryStates BatteryState
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _batteryState;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				if (_batteryState != value)
				{
					SetProperty(ref _batteryState, value, "BatteryState");
				}
			}
		}

		public bool IsWireless
		{
			get
			{
				return _isWireless;
			}
			set
			{
				if (_isWireless != value)
				{
					SetProperty(ref _isWireless, value, "IsWireless");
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
				if (_isBatteryCharging != value)
				{
					SetProperty(ref _isBatteryCharging, value, "IsBatteryCharging");
				}
			}
		}

		public string CurrentWirelessDeviceFirmwareVersion
		{
			get
			{
				return _currentWirelessDeviceFirmwareVersion;
			}
			set
			{
				if (_currentWirelessDeviceFirmwareVersion != value)
				{
					SetProperty(ref _currentWirelessDeviceFirmwareVersion, value, "CurrentWirelessDeviceFirmwareVersion");
				}
			}
		}

		public string NewWirelessDeviceFirmwareVersion
		{
			get
			{
				return _newWirelessDeviceFirmwareVersion;
			}
			set
			{
				if (_newWirelessDeviceFirmwareVersion != value)
				{
					SetProperty(ref _newWirelessDeviceFirmwareVersion, value, "NewWirelessDeviceFirmwareVersion");
				}
			}
		}

		public bool IsNewWirelessDeviceFirmwareVersionAvailable
		{
			get
			{
				return _isNewWirelessDeviceFirmwareVersionAvailable;
			}
			set
			{
				if (_isNewWirelessDeviceFirmwareVersionAvailable != value)
				{
					SetProperty(ref _isNewWirelessDeviceFirmwareVersionAvailable, value, "IsNewWirelessDeviceFirmwareVersionAvailable");
					((IAFXModelNotifierInternal)_plugin)?.FireActionRequired(_instance, 5);
				}
			}
		}

		public bool MotionDetectModeStatus
		{
			get
			{
				return _motionDetectModeStatus;
			}
			set
			{
				_motionDetectModeStatus = value;
			}
		}

		public bool EnableLightingPowerSaving
		{
			get
			{
				return _enableLightingPowerSaving;
			}
			set
			{
				if (_enableLightingPowerSaving != value)
				{
					_enableLightingPowerSaving = value;
					SaveSettings("MotionDetectModeStatus", value);
					SetProperty(ref _motionDetectModeStatus, value, "EnableLightingPowerSaving");
				}
			}
		}

		public int EnduranceModeThreshold
		{
			get
			{
				return _enduranceModeThreshold;
			}
			set
			{
				if (_enduranceModeThreshold != value)
				{
					SaveSettings("EnduranceModeThreshold", value);
					SetProperty(ref _enduranceModeThreshold, value, "EnduranceModeThreshold");
				}
			}
		}

		public bool EnduranceModeStatus
		{
			get
			{
				return _enduranceModeStatus;
			}
			set
			{
				if (_enduranceModeStatus != value)
				{
					SaveSettings("EnduranceModeStatus", value);
					SetProperty(ref _enduranceModeStatus, value, "EnduranceModeStatus");
				}
			}
		}

		public bool EnduranceAndPowerSavingVisible
		{
			get
			{
				return _isEnduranceAndPowerSavingVisible;
			}
			set
			{
				if (_isEnduranceAndPowerSavingVisible != value)
				{
					SaveSettings("EnduranceModeStatus", value);
					SetProperty(ref _enduranceModeStatus, value, "EnduranceAndPowerSavingVisible");
				}
			}
		}

		public bool SupportFirmwareUpdateWireless => _supportFirmwareUpdateWireless;

		public bool EnableAutoEnduranceMode
		{
			get
			{
				return _enableAutoEnduranceMode;
			}
			set
			{
				if (_enableAutoEnduranceMode != value)
				{
					_enableAutoEnduranceMode = value;
					SaveSettings("EnduranceModeStatus", value);
					SetProperty(ref _enduranceModeStatus, value, "EnableAutoEnduranceMode");
				}
			}
		}

		public bool IsBatteryChargingQCMode
		{
			get
			{
				return _isBatteryChargingQCMode;
			}
			set
			{
				if (_isBatteryChargingQCMode != value)
				{
					SetProperty(ref _isBatteryChargingQCMode, value, "IsBatteryChargingQCMode");
				}
			}
		}

		public bool IsEnduranceModeON
		{
			get
			{
				return _isEnduranceModeON;
			}
			set
			{
				if (_isEnduranceModeON != value)
				{
					EnableAutoEnduranceMode = value;
					SetProperty(ref _isEnduranceModeON, value, "IsEnduranceModeON");
				}
			}
		}

		public int SleepModeTimer
		{
			get
			{
				return _sleepModeTimer;
			}
			set
			{
				if (_sleepModeTimer != value)
				{
					SaveSettings("SleepModeTimer", value);
					SetProperty(ref _sleepModeTimer, value, "SleepModeTimer");
				}
			}
		}

		public bool SleepModeWokeup
		{
			get
			{
				return _sleepModeWokeup;
			}
			set
			{
				if (_sleepModeWokeup != value)
				{
					if (!value)
					{
						ButtonPress = false;
						MouseMove = false;
					}
					SaveSettings("SleepModeWokeup", value);
					SetProperty(ref _sleepModeWokeup, value, "SleepModeWokeup");
				}
			}
		}

		public bool ButtonPress
		{
			get
			{
				return _buttonPress;
			}
			set
			{
				if (_buttonPress != value)
				{
					SaveSettings("ButtonPress", value);
					SetProperty(ref _buttonPress, value, "ButtonPress");
				}
			}
		}

		public bool MouseMove
		{
			get
			{
				return _mouseMove;
			}
			set
			{
				if (_mouseMove != value)
				{
					SaveSettings("MouseMove", value);
					SetProperty(ref _mouseMove, value, "MouseMove");
				}
			}
		}

		public CombinedFWUpdatePreConditionHelper CombinedFWUpdatePreConditionHelper
		{
			get
			{
				return _combinedFWUpdatePreConditionHelper;
			}
			set
			{
				if (_combinedFWUpdatePreConditionHelper != value)
				{
					_combinedFWUpdatePreConditionHelper = value;
					SetProperty(ref _combinedFWUpdatePreConditionHelper, value, "CombinedFWUpdatePreConditionHelper");
				}
			}
		}

		public FWUpdateHelper FWUpdateHelper
		{
			get
			{
				return _fWUpdateHelper;
			}
			set
			{
				if (_fWUpdateHelper != value)
				{
					_fWUpdateHelper = value;
					SetProperty(ref _fWUpdateHelper, value, "FWUpdateHelper");
				}
			}
		}

		public bool IsFirmwareRequestedFromToast
		{
			get
			{
				return _isFirmwareRequestedFromToast;
			}
			set
			{
				if (_isFirmwareRequestedFromToast != value)
				{
					_isFirmwareRequestedFromToast = value;
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public MouseSettingsUserControl(IAFXModelPlugin plugin, int instance, bool isSystemThemeEditing)
		{
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("MouseSettingsUserControl Entered ", ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 168);
			}
			localeHelper.Initialize();
			if (!_contentLoaded)
			{
				((FrameworkElement)this).DataContext = this;
				_plugin = plugin;
				_instance = instance;
				_isSystemThemeEditing = isSystemThemeEditing;
				_disableWindowsOSSettings = !isSystemThemeEditing;
				_settings = new Dictionary<string, string>();
				_iMessaging = (IMessagingInternal)_plugin.LoadMessaging(_instance);
				_iSettings = (ISettingsInternal)_plugin.LoadSettings(_instance);
				_isBlackhandMouse = false;
				_isPrimaxMouse = false;
				_supportAutoManSurfaceCalib = true;
				_pollingRateDelayIndexMax = 8;
				_lodSliderVisible = true;
				_switchPrimaryBtnsSettingsVisible = true;
				_lodComboBoxVisible = false;
				_lodComboBoxEnabled = false;
				_fiveLevelsOfDPIVisible = false;
				_batteryLevel = 100;
				_batteryState = (BatteryStates)0;
				_isWireless = false;
				_isBatteryCharging = false;
				_dpiLevel = 0;
				_supportFirmwareUpdateWireless = false;
				_isBatteryChargingQCMode = false;
				_invalidMetaData = false;
				currentDpiLevel = 0;
				dpiButtonPressed = false;
				FWUpdateHelper = new FWUpdateHelper();
				_iMessaging.MessageRecivedEvent += OnMessageRecivedEvent;
				CombinedFWUpdatePreConditionHelper = new CombinedFWUpdatePreConditionHelper();
				RelayCommandRefreshCombinedFwUpdatePreconditions = new RelayCommand(RefreshCombinedFwUpdatePreconditions);
				isCombinedFWUpdateSupported = GetCombinedFWUpdateSupported();
				_sleepTimerValues = GetDefaultSleepTimerValues();
				_lodValues = GetDefaultLodValues();
				SetModelSpecificDefaultValues(_plugin.Model);
				_lodSelectedIndex = _lodValues.IndexOf("2.00 mm");
				_pollingRateDelayValues = GetDefaultPollingRateDelayValues();
				_currentFirmwareVersion = "";
				_newFirmwareVersion = "";
				_currentWirelessDeviceFirmwareVersion = "";
				_newWirelessDeviceFirmwareVersion = "";
				_isNewFirmwareVersionAvailable = false;
				_isNewWirelessDeviceFirmwareVersionAvailable = false;
				LoadDefaults();
				_contentLoaded = true;
				Uri resourceUri = GetResourceUri("/FX.Mouse/MouseCommon/MouseSettingsUserControl.xaml");
				Application.LoadComponent((object)this, resourceUri, (ComponentResourceLocation)1);
				SetLodUI();
				SetDpiSliderUI();
				Refresh();
				UpdateProMouseUI();
				InitializeReportRate();
				UpdateTheme();
				ThemeUpdateHelper.Instance.ThemeChanged -= CurrentThemeChanged;
				ThemeUpdateHelper.Instance.ThemeChanged += CurrentThemeChanged;
			}
		}

		private void UpdateTheme()
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				((FrameworkElement)SettingsTab).RequestedTheme = ThemeUpdateHelper.Instance.CurrentAppTheme;
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "UpdateTheme", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 246);
				}
			}
		}

		private void CurrentThemeChanged(object sender, ElementTheme currentTheme)
		{
			UpdateTheme();
		}

		private void InitializeReportRate()
		{
			ReportRate1Values = GetDefaultReportRateValues();
			ReportRate2Values = GetDefaultReportRateValues();
			ReportRate3Values = GetDefaultReportRateValues();
			ReportRate4Values = GetDefaultReportRateValues();
			ReportRate5Values = GetDefaultReportRateValues();
			ReportRate1RFValues = GetDefaultReportRateRFValues();
			ReportRate2RFValues = GetDefaultReportRateRFValues();
			ReportRate3RFValues = GetDefaultReportRateRFValues();
			ReportRate4RFValues = GetDefaultReportRateRFValues();
			ReportRate5RFValues = GetDefaultReportRateRFValues();
			UpdateReportRateLists(0, 1);
			UpdateReportRateLists(0, 2);
			UpdateReportRateLists(0, 3);
			UpdateReportRateLists(0, 4);
			UpdateReportRateLists(0, 5);
			UpdateReportRateRFLists(0, 1);
			UpdateReportRateRFLists(0, 2);
			UpdateReportRateRFLists(0, 3);
			UpdateReportRateRFLists(0, 4);
			UpdateReportRateRFLists(0, 5);
		}

		private ObservableCollection<string> GetDefaultSleepTimerValues()
		{
			return new ObservableCollection<string> { "10", "15", "30", "45", "60", "90" };
		}

		private ObservableCollection<string> GetDefaultLodValues()
		{
			return new ObservableCollection<string> { "0.50 mm", "1.00 mm", "1.50 mm", "2.00 mm" };
		}

		private ObservableCollection<ReportRate> GetDefaultReportRateValues()
		{
			return new ObservableCollection<ReportRate>
			{
				new ReportRate
				{
					ReportRateIndex = 4,
					ReportRateValue = "8000 Hz"
				},
				new ReportRate
				{
					ReportRateIndex = 5,
					ReportRateValue = "4000 Hz"
				},
				new ReportRate
				{
					ReportRateIndex = 6,
					ReportRateValue = "2000 Hz"
				},
				new ReportRate
				{
					ReportRateIndex = 0,
					ReportRateValue = "1000 Hz"
				},
				new ReportRate
				{
					ReportRateIndex = 1,
					ReportRateValue = "500 Hz"
				},
				new ReportRate
				{
					ReportRateIndex = 2,
					ReportRateValue = "250 Hz"
				},
				new ReportRate
				{
					ReportRateIndex = 3,
					ReportRateValue = "125 Hz"
				}
			};
		}

		private ObservableCollection<ReportRate> GetDefaultReportRateRFValues()
		{
			return new ObservableCollection<ReportRate>
			{
				new ReportRate
				{
					ReportRateIndex = 5,
					ReportRateValue = "4000 Hz"
				},
				new ReportRate
				{
					ReportRateIndex = 6,
					ReportRateValue = "2000 Hz"
				},
				new ReportRate
				{
					ReportRateIndex = 0,
					ReportRateValue = "1000 Hz"
				},
				new ReportRate
				{
					ReportRateIndex = 1,
					ReportRateValue = "500 Hz"
				},
				new ReportRate
				{
					ReportRateIndex = 2,
					ReportRateValue = "250 Hz"
				},
				new ReportRate
				{
					ReportRateIndex = 3,
					ReportRateValue = "125 Hz"
				}
			};
		}

		private void SetModelSpecificDefaultValues(string deviceModel)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("SetModelSpecificDefaultValues Entered ", "SetModelSpecificDefaultValues", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 333);
			}
			if (!(_plugin.Model == "0x4e9d_Gregor") && !(_plugin.Model == "0x4e9e_Snow") && !(_plugin.Model == "0x4e9f_Tyrion") && !(_plugin.Model == "0x4ec0_GregorDongle") && !(_plugin.Model == "0x3029_AW720MDongle") && !(_plugin.Model == "0x302a_AW320M") && !(_plugin.Model == "0x302D_AW620MDongle") && !(_plugin.Model == "0x2120_ProMouseDongle"))
			{
				return;
			}
			_isPrimaxMouse = true;
			_supportAutoManSurfaceCalib = false;
			_pollingRateDelayIndexMax = 4;
			_lodSliderVisible = false;
			_lodComboBoxVisible = true;
			_lodComboBoxEnabled = true;
			_supportSurfaceCalib = true;
			_switchPrimaryBtnsSettingsVisible = false;
			if (_plugin.Model != "0x4e9f_Tyrion")
			{
				_fiveLevelsOfDPIVisible = true;
				if (_plugin.Model == "0x302D_AW620MDongle" || _plugin.Model == "0x3029_AW720MDongle" || _plugin.Model == "0x302a_AW320M" || _plugin.Model == "0x2120_ProMouseDongle")
				{
					_lodValues.Clear();
					if (_plugin.Model == "0x2120_ProMouseDongle")
					{
						_lodValues.Add("1.00 mm");
						_lodValues.Add("2.00 mm");
					}
					else
					{
						_lodValues.Add("2.00 mm");
						_lodValues.Add("1.00 mm");
					}
				}
			}
			else
			{
				_supportSurfaceCalib = false;
				_supportFirmwareUpdateWireless = true;
				_lodComboBoxEnabled = false;
			}
		}

		private ObservableCollection<int> GetDefaultPollingRateDelayValues()
		{
			ObservableCollection<int> observableCollection = new ObservableCollection<int>();
			for (int i = 1; i <= _pollingRateDelayIndexMax; i++)
			{
				observableCollection.Add(i);
			}
			return observableCollection;
		}

		private void SetLodUI()
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("SetLodUI Entered ", "SetLodUI", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 390);
			}
			try
			{
				if (_isPrimaxMouse && !_supportSurfaceCalib)
				{
					int num = SettingsTabView.TabItems.IndexOf(SurfaceCalibrationTabViewItem);
					if (num >= 0)
					{
						SettingsTabView.TabItems.RemoveAt(num);
					}
				}
			}
			catch (Exception ex)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex.Message, (string)null, (string)null, "SetLodUI", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 402);
				}
			}
		}

		private void SetDpiSliderUI()
		{
			if (!_isBlackhandMouse && !_isPrimaxMouse)
			{
				((RangeBase)sliderDPI1XY).Minimum = 200.0;
				((RangeBase)sliderDPI1XY).Maximum = 5000.0;
				((RangeBase)sliderDPI2XY).Minimum = 200.0;
				((RangeBase)sliderDPI2XY).Maximum = 5000.0;
				((RangeBase)sliderDPI3XY).Minimum = 200.0;
				((RangeBase)sliderDPI3XY).Maximum = 5000.0;
				((RangeBase)sliderDPI4XY).Minimum = 200.0;
				((RangeBase)sliderDPI4XY).Maximum = 5000.0;
				((RangeBase)sliderDPI5XY).Minimum = 200.0;
				((RangeBase)sliderDPI5XY).Maximum = 5000.0;
				((RangeBase)sliderDPI1X).Minimum = 200.0;
				((RangeBase)sliderDPI1X).Maximum = 5000.0;
				((RangeBase)sliderDPI1Y).Minimum = 200.0;
				((RangeBase)sliderDPI1Y).Maximum = 5000.0;
				((RangeBase)sliderDPI2X).Minimum = 200.0;
				((RangeBase)sliderDPI2X).Maximum = 5000.0;
				((RangeBase)sliderDPI2Y).Minimum = 200.0;
				((RangeBase)sliderDPI2Y).Maximum = 5000.0;
				((RangeBase)sliderDPI3X).Minimum = 200.0;
				((RangeBase)sliderDPI3X).Maximum = 5000.0;
				((RangeBase)sliderDPI3Y).Minimum = 200.0;
				((RangeBase)sliderDPI3Y).Maximum = 5000.0;
				((RangeBase)sliderDPI4X).Minimum = 200.0;
				((RangeBase)sliderDPI4X).Maximum = 5000.0;
				((RangeBase)sliderDPI4Y).Minimum = 200.0;
				((RangeBase)sliderDPI4Y).Maximum = 5000.0;
				((RangeBase)sliderDPI5X).Minimum = 200.0;
				((RangeBase)sliderDPI5X).Maximum = 5000.0;
				((RangeBase)sliderDPI5Y).Minimum = 200.0;
				((RangeBase)sliderDPI5Y).Maximum = 5000.0;
			}
		}

		public void LoadDefaults()
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("LoadDefaults Entered ", "LoadDefaults", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 454);
			}
			_doNotFireSettingChanged = true;
			_pollingRateDelay = false;
			SaveSettings("PollingRateDelay", _pollingRateDelay);
			_pollingRateDelaySelectedIndex = 0;
			SaveSettings("PollingRateDelaySelectedIndex", _pollingRateDelaySelectedIndex);
			_sleepTimer = false;
			SaveSettings("SleepTimer", _sleepTimer);
			_enduranceModeStatus = false;
			SaveSettings("EnduranceModeStatus", _enduranceModeStatus);
			_motionDetectModeStatus = false;
			SaveSettings("MotionDetectModeStatus", _motionDetectModeStatus);
			_enduranceModeThreshold = 10;
			SaveSettings("EnduranceModeThreshold", _enduranceModeThreshold);
			_sleepModeTimer = 3;
			SaveSettings("SleepModeTimer", _sleepModeTimer);
			_sleepModeWokeup = true;
			SaveSettings("SleepModeWokeup", _sleepModeWokeup);
			_mouseMove = true;
			SaveSettings("MouseMove", _mouseMove);
			_buttonPress = true;
			SaveSettings("ButtonPress", _buttonPress);
			_sleepTimerSelectedIndex = 0;
			_enableLightingPowerSaving = false;
			_isEnduranceAndPowerSavingVisible = false;
			_enableAutoEnduranceMode = false;
			SaveSettings("DPI1ReportRate", 0);
			SaveSettings("DPI2ReportRate", 0);
			SaveSettings("DPI3ReportRate", 0);
			SaveSettings("DPI4ReportRate", 0);
			SaveSettings("DPI5ReportRate", 0);
			SaveSettings("SleepTimerSelectedIndex", _sleepTimerSelectedIndex);
			if (_plugin.Model == "0x302a_AW320M")
			{
				_lod = 0;
			}
			else if (_plugin.Model == "0x3029_AW720MDongle" || _plugin.Model == "0x302D_AW620MDongle" || _plugin.Model == "0x2120_ProMouseDongle")
			{
				_lod = 0;
				_isEnduranceAndPowerSavingVisible = true;
			}
			else if (_isPrimaxMouse)
			{
				_lod = 3;
			}
			else
			{
				_lod = 2;
			}
			SaveSettings("LOD", _lod);
			_separateXYValues = false;
			SaveSettings("SeparateXYValues", _separateXYValues);
			if (!_isPrimaxMouse)
			{
				_dpiXyMax = 12000;
				_dpiXyMin = 100;
				_dpi1_XyMin = _dpiXyMin;
				_dpi1_XyMax = _dpiXyMax;
				_dpi1 = true;
				SaveSettings("DPI1", _dpi1);
				_dpi2 = true;
				SaveSettings("DPI2", _dpi2);
				_dpi3 = true;
				SaveSettings("DPI3", _dpi3);
				_dpi4 = true;
				SaveSettings("DPI4", _dpi4);
				_dpi5 = true;
				SaveSettings("DPI5", _dpi5);
				if (!_isBlackhandMouse)
				{
					_dpiXyMin = 200;
					_dpiXyMax = 5000;
					_dpi1_XyMin = _dpiXyMin;
					_dpi1_XyMax = _dpiXyMax;
					_dpi1xy = 800;
					SaveSettings("DPI1XY", _dpi1xy);
					_dpi2xy = 1600;
					SaveSettings("DPI2XY", _dpi2xy);
					_dpi3xy = 3200;
					SaveSettings("DPI3XY", _dpi3xy);
					_dpi1x = 800;
					SaveSettings("DPI1X", _dpi1x);
					_dpi1y = 800;
					SaveSettings("DPI1Y", _dpi1y);
					_dpi2x = 1600;
					SaveSettings("DPI2X", _dpi2x);
					_dpi2y = 1600;
					SaveSettings("DPI2Y", _dpi2y);
					_dpi3x = 3200;
					SaveSettings("DPI3X", _dpi3x);
					_dpi3y = 3200;
					SaveSettings("DPI3Y", _dpi3y);
				}
				else
				{
					_dpi1xy = 1100;
					SaveSettings("DPI1XY", _dpi1xy);
					_dpi2xy = 3500;
					SaveSettings("DPI2XY", _dpi2xy);
					_dpi3xy = 6000;
					SaveSettings("DPI3XY", _dpi3xy);
					_dpi4xy = 9000;
					SaveSettings("DPI4XY", _dpi4xy);
					_dpi5xy = 12000;
					SaveSettings("DPI5XY", _dpi5xy);
					_dpi1x = 1100;
					SaveSettings("DPI1X", _dpi1x);
					_dpi1y = 1100;
					SaveSettings("DPI1Y", _dpi1y);
					_dpi2x = 3500;
					SaveSettings("DPI2X", _dpi2x);
					_dpi2y = 3500;
					SaveSettings("DPI2Y", _dpi2y);
					_dpi3x = 6000;
					SaveSettings("DPI3X", _dpi3x);
					_dpi3y = 6000;
					SaveSettings("DPI3Y", _dpi3y);
					_dpi4x = 9000;
					SaveSettings("DPI4X", _dpi4x);
					_dpi4y = 9000;
					SaveSettings("DPI4Y", _dpi4y);
					_dpi5x = 12000;
					SaveSettings("DPI5X", _dpi5x);
					_dpi5y = 12000;
					SaveSettings("DPI5Y", _dpi5y);
				}
			}
			else
			{
				int num = 16000;
				if (_plugin.Model == "0x302a_AW320M")
				{
					num = 19000;
				}
				if (_plugin.Model == "0x3029_AW720MDongle" || _plugin.Model == "0x302D_AW620MDongle" || _plugin.Model == "0x2120_ProMouseDongle")
				{
					num = 26000;
				}
				_dpiXyMax = (_fiveLevelsOfDPIVisible ? num : 12000);
				_dpiXyMin = 0;
				_dpi1_XyMin = 100;
				_dpi1_XyMax = _dpiXyMax;
				if (_plugin.Model == "0x2120_ProMouseDongle")
				{
					_dpi1xy = 400;
					SaveSettings("DPI1XY", _dpi1xy);
					_dpi2xy = 800;
					SaveSettings("DPI2XY", _dpi2xy);
					_dpi3xy = 1200;
					SaveSettings("DPI3XY", _dpi3xy);
					_dpi4xy = 1600;
					SaveSettings("DPI4XY", _dpi4xy);
					_dpi5xy = 2400;
					SaveSettings("DPI5XY", _dpi5xy);
				}
				else
				{
					_dpi1xy = 800;
					SaveSettings("DPI1XY", _dpi1xy);
					ref int dpi2xy = ref _dpi2xy;
					int num2;
					if (_fiveLevelsOfDPIVisible)
					{
						num2 = ((_plugin.Model == "0x3029_AW720MDongle" || _plugin.Model == "0x302a_AW320M" || _plugin.Model == "0x302D_AW620MDongle") ? 1200 : 1800);
					}
					else
					{
						num2 = 3500;
					}
					dpi2xy = num2;
					SaveSettings("DPI2XY", _dpi2xy);
					ref int dpi3xy = ref _dpi3xy;
					int num3;
					if (_fiveLevelsOfDPIVisible)
					{
						num3 = ((_plugin.Model == "0x3029_AW720MDongle" || _plugin.Model == "0x302a_AW320M" || _plugin.Model == "0x302D_AW620MDongle") ? 1600 : 3500);
					}
					else
					{
						num3 = 12000;
					}
					dpi3xy = num3;
					SaveSettings("DPI3XY", _dpi3xy);
					_dpi4xy = ((_plugin.Model == "0x3029_AW720MDongle" || _plugin.Model == "0x302a_AW320M" || _plugin.Model == "0x302D_AW620MDongle") ? 2400 : 9000);
					SaveSettings("DPI4XY", _dpi4xy);
					_dpi5xy = ((_plugin.Model == "0x3029_AW720MDongle" || _plugin.Model == "0x302a_AW320M" || _plugin.Model == "0x302D_AW620MDongle") ? 3200 : 16000);
					SaveSettings("DPI5XY", _dpi5xy);
				}
			}
			UpdateTexts();
			_doNotFireSettingChanged = false;
			_iSettings.FireSettingChanged(_settings);
		}

		private void SaveSettings(string name, object value)
		{
			if (_settings.ContainsKey(name))
			{
				_settings.TryGetValue(name, out var value2);
				if (value2 == Convert.ToString(value))
				{
					return;
				}
				_settings[name] = Convert.ToString(value);
			}
			else
			{
				_settings.Add(name, Convert.ToString(value));
			}
			if (!_doNotFireSettingChanged)
			{
				_iMessaging.FireSendMessage("cmd:" + name + ":" + value);
				_iSettings.FireSettingChanged(_settings);
			}
		}

		private void UpdateTexts()
		{
			if (textBlockDoubleClick != (TextBlock)null)
			{
				if (_doubleClick == 0)
				{
					textBlockDoubleClick.Text = localeHelper.GetString("Slowest");
				}
				else if (_doubleClick == 1)
				{
					textBlockDoubleClick.Text = localeHelper.GetString("Slow");
				}
				else if (_doubleClick == 2)
				{
					textBlockDoubleClick.Text = localeHelper.GetString("Medium");
				}
				else if (_doubleClick == 3)
				{
					textBlockDoubleClick.Text = localeHelper.GetString("Fast");
				}
				else
				{
					textBlockDoubleClick.Text = localeHelper.GetString("Fastest");
				}
			}
			if (textBlockLod != (TextBlock)null)
			{
				if (_lod == 0)
				{
					textBlockLod.Text = "+1mm";
				}
				else if (_lod == 1)
				{
					textBlockLod.Text = "+2mm";
				}
				else
				{
					textBlockLod.Text = "+3mm";
				}
			}
			if (textBlockFirmareUpdateMessage != (TextBlock)null)
			{
				FWUpdateHelper.UpdateButtonVisibility = (Visibility)((!IsNewFirmwareVersionAvailable && !IsNewWirelessDeviceFirmwareVersionAvailable) ? 1 : 0);
				if (IsNewFirmwareVersionAvailable)
				{
					if (isCombinedFWUpdateSupported)
					{
						LoadCombinedFWUpdateUI();
					}
					else
					{
						textBlockFirmareUpdateMessage.Text = localeHelper.GetString("Newfirmwareisavailable.Text");
					}
				}
				else
				{
					CombinedFWUpdatePreConditionHelper.IsCombinedFWUpdatePreconditionUIVisible = false;
					CombinedFWUpdatePreConditionHelper.RefreshButtonVisibility = (Visibility)1;
					FWUpdateHelper.UpdateButtonVisibility = (Visibility)1;
					textBlockFirmareUpdateMessage.Text = localeHelper.GetString("Youareusingthelatestfirmware.Text");
				}
			}
			if (textBlockWirelessDeviceFirmareUpdateMessage != (TextBlock)null && textBlockWirelessDeviceFirmareUpdateWarningMessage != (TextBlock)null)
			{
				if (IsNewWirelessDeviceFirmwareVersionAvailable)
				{
					if (isCombinedFWUpdateSupported)
					{
						LoadCombinedFWUpdateUI();
					}
					((UIElement)textBlockWirelessDeviceFirmareUpdateMessage).Visibility = (Visibility)0;
					if (SupportFirmwareUpdateWireless)
					{
						textBlockWirelessDeviceFirmareUpdateMessage.Text = localeHelper.GetString("Newfirmwareisavailable.Text");
						((UIElement)buttonUpdateWirelessFirmware).Visibility = (Visibility)0;
						((UIElement)textBlockWirelessDeviceFirmareUpdateWarningMessage).Visibility = (Visibility)0;
						textBlockWirelessDeviceFirmareUpdateWarningMessage.Text = localeHelper.GetString("WirelessDeviceFirmareUpdateWarningMessage.Text");
					}
					else
					{
						textBlockWirelessDeviceFirmareUpdateMessage.Text = localeHelper.GetString("Newfirmwareisavailablewirelessusbmouse.Text");
						((UIElement)buttonUpdateWirelessFirmware).Visibility = (Visibility)1;
						((UIElement)textBlockWirelessDeviceFirmareUpdateWarningMessage).Visibility = (Visibility)1;
					}
				}
				else
				{
					textBlockWirelessDeviceFirmareUpdateMessage.Text = localeHelper.GetString("Youareusingthelatestfirmware.Text");
					((UIElement)buttonUpdateWirelessFirmware).Visibility = (Visibility)1;
					((UIElement)textBlockWirelessDeviceFirmareUpdateWarningMessage).Visibility = (Visibility)1;
					((UIElement)textBlockWirelessDeviceFirmareUpdateMessage).Visibility = (Visibility)1;
				}
			}
			if (txtBlockCalibrationStatus != (TextBlock)null)
			{
				((UIElement)txtBlockCalibrationStatus).Visibility = (Visibility)1;
			}
			if (_invalidMetaData)
			{
				IsNewFirmwareVersionAvailable = false;
				((UIElement)txtInvalidMetadata).Visibility = (Visibility)0;
				txtInvalidMetadata.Text = string.Format(localeHelper.GetString("InvalidMetadataFile"), _deviceName);
				((UIElement)buttonUpdateWirelessFirmware).Visibility = (Visibility)1;
				((UIElement)textBlockWirelessDeviceFirmareUpdateWarningMessage).Visibility = (Visibility)1;
				((UIElement)textBlockFirmareUpdateMessage).Visibility = (Visibility)1;
				CombinedFWUpdatePreConditionHelper.IsCombinedFWUpdatePreconditionUIVisible = false;
				CombinedFWUpdatePreConditionHelper.RefreshButtonVisibility = (Visibility)1;
				FWUpdateHelper.UpdateButtonVisibility = (Visibility)1;
			}
		}

		public void SetSettings(IDictionary<string, string> settings)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("SetSettings Entered ", "SetSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 787);
			}
			try
			{
				if (settings == null)
				{
					return;
				}
				_settings = settings;
				_doNotFireSettingChanged = true;
				foreach (KeyValuePair<string, string> setting in _settings)
				{
					if (setting.Key == "PollingRateDelay")
					{
						_pollingRateDelay = Convert.ToBoolean(setting.Value);
					}
					else if (setting.Key == "PollingRateDelaySelectedIndex")
					{
						_pollingRateDelaySelectedIndex = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "SleepTimer")
					{
						_sleepTimer = Convert.ToBoolean(setting.Value);
					}
					else if (setting.Key == "SleepTimerSelectedIndex")
					{
						_sleepTimerSelectedIndex = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "LOD")
					{
						_lod = Convert.ToInt32(setting.Value);
						LODSelectedIndex = _lod;
					}
					else if (setting.Key == "DPI1" && !_isPrimaxMouse)
					{
						_dpi1 = Convert.ToBoolean(setting.Value);
					}
					else if (setting.Key == "DPI2" && !_isPrimaxMouse)
					{
						_dpi2 = Convert.ToBoolean(setting.Value);
					}
					else if (setting.Key == "DPI3" && !_isPrimaxMouse)
					{
						_dpi3 = Convert.ToBoolean(setting.Value);
					}
					else if (setting.Key == "DPI4" && !_isPrimaxMouse)
					{
						_dpi4 = Convert.ToBoolean(setting.Value);
					}
					else if (setting.Key == "DPI5" && !_isPrimaxMouse)
					{
						_dpi5 = Convert.ToBoolean(setting.Value);
					}
					else if (setting.Key == "DPI1XY")
					{
						_dpi1xy = Convert.ToInt32(setting.Value);
						SetDPICheckBoxAbility(1, _dpi1xy != 0);
					}
					else if (setting.Key == "DPI2XY")
					{
						_dpi2xy = Convert.ToInt32(setting.Value);
						SetDPICheckBoxAbility(2, _dpi2xy != 0);
					}
					else if (setting.Key == "DPI3XY")
					{
						_dpi3xy = Convert.ToInt32(setting.Value);
						SetDPICheckBoxAbility(3, _dpi3xy != 0);
					}
					else if (setting.Key == "DPI4XY")
					{
						_dpi4xy = Convert.ToInt32(setting.Value);
						SetDPICheckBoxAbility(4, _dpi4xy != 0);
					}
					else if (setting.Key == "DPI5XY")
					{
						_dpi5xy = Convert.ToInt32(setting.Value);
						SetDPICheckBoxAbility(5, _dpi5xy != 0);
					}
					else if (setting.Key == "SeparateXYValues")
					{
						_separateXYValues = Convert.ToBoolean(setting.Value);
					}
					else if (setting.Key == "DPI1X")
					{
						_dpi1x = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "DPI1Y")
					{
						_dpi1y = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "DPI2X")
					{
						_dpi2x = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "DPI2Y")
					{
						_dpi2y = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "DPI3X")
					{
						_dpi3x = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "DPI3Y")
					{
						_dpi3y = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "DPI4X")
					{
						_dpi4x = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "DPI4Y")
					{
						_dpi4y = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "DPI5X")
					{
						_dpi5x = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "DPI5Y")
					{
						_dpi5y = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "MotionDetectModeStatus")
					{
						_enableLightingPowerSaving = Convert.ToBoolean(setting.Value);
						OnPropertyChanged("EnableLightingPowerSaving");
					}
					else if (setting.Key == "EnduranceModeStatus")
					{
						_enableAutoEnduranceMode = Convert.ToBoolean(setting.Value);
						OnPropertyChanged("EnableAutoEnduranceMode");
					}
					else if (setting.Key == "CurrentDPILevel")
					{
						currentDpiLevel = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "SwitchButtons")
					{
						_switchButtons = Convert.ToBoolean(setting.Value);
					}
					else if (setting.Key == "DoubleClick")
					{
						_doubleClick = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "Scroll")
					{
						_scroll = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "EnableMouseAcceleration")
					{
						_enableMouseAcceleration = Convert.ToBoolean(setting.Value);
					}
					else if (setting.Key == "EnduranceModeThreshold")
					{
						_enduranceModeThreshold = Convert.ToInt32(setting.Value);
					}
					else if (setting.Key == "DPI1ReportRate")
					{
						if (!IsWireless)
						{
							UpdateReportRateLists(Convert.ToInt32(setting.Value), 1);
						}
						else
						{
							UpdateReportRateRFLists(Convert.ToInt32(setting.Value), 1);
						}
					}
					else if (setting.Key == "DPI2ReportRate")
					{
						if (!IsWireless)
						{
							UpdateReportRateLists(Convert.ToInt32(setting.Value), 2);
						}
						else
						{
							UpdateReportRateRFLists(Convert.ToInt32(setting.Value), 2);
						}
					}
					else if (setting.Key == "DPI3ReportRate")
					{
						if (!IsWireless)
						{
							UpdateReportRateLists(Convert.ToInt32(setting.Value), 3);
						}
						else
						{
							UpdateReportRateRFLists(Convert.ToInt32(setting.Value), 3);
						}
					}
					else if (setting.Key == "DPI4ReportRate")
					{
						if (!IsWireless)
						{
							UpdateReportRateLists(Convert.ToInt32(setting.Value), 4);
						}
						else
						{
							UpdateReportRateRFLists(Convert.ToInt32(setting.Value), 4);
						}
					}
					else if (setting.Key == "DPI5ReportRate")
					{
						if (!IsWireless)
						{
							UpdateReportRateLists(Convert.ToInt32(setting.Value), 5);
						}
						else
						{
							UpdateReportRateRFLists(Convert.ToInt32(setting.Value), 5);
						}
					}
					else if (setting.Key == "SleepModeTimer")
					{
						_sleepModeTimer = int.Parse(setting.Value);
					}
					else if (setting.Key == "SleepModeWokeup")
					{
						_sleepModeWokeup = bool.Parse(setting.Value);
					}
					else if (setting.Key == "MouseMove")
					{
						_mouseMove = bool.Parse(setting.Value);
					}
					else if (setting.Key == "ButtonPress")
					{
						_buttonPress = bool.Parse(setting.Value);
					}
					if (_plugin.Model == "0x2120_ProMouseDongle" && setting.Key == "EnduranceModeStatus")
					{
						_enduranceModeStatus = Convert.ToBoolean(setting.Value);
					}
					if (setting.Key == "DEVICE_ACTION_ID")
					{
						SetTabItem(setting.Value);
					}
					OnPropertyChanged(setting.Key);
					_iMessaging.FireSendMessage("cmd:ReadOSLevelSettings");
				}
				if (gridBothXYValues != (Grid)null)
				{
					((UIElement)gridBothXYValues).Visibility = (Visibility)(_separateXYValues ? 1 : 0);
				}
				if (gridseparateXYValues != (Grid)null)
				{
					((UIElement)gridseparateXYValues).Visibility = (Visibility)(!_separateXYValues);
				}
				UpdateTexts();
				_doNotFireSettingChanged = false;
			}
			catch (Exception ex)
			{
				ILogger val2 = logger;
				if (val2 != null)
				{
					val2.WriteError(ex.Message, (string)null, (string)null, "SetSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 968);
				}
			}
		}

		private void SetTabItem(string tabName)
		{
			if (!string.IsNullOrEmpty(tabName) && tabName == "UpdateTab")
			{
				SettingsTabView.SelectedItem = UpdateTabViewItem;
			}
		}

		public IDictionary<string, string> GetSettings()
		{
			return _settings;
		}

		public void LoadSettings()
		{
		}

		public void ReportThemeChanged(bool isSystemThemeEditing)
		{
			IsSystemThemeEditing = isSystemThemeEditing;
			DisableWindowsOSSettings = !isSystemThemeEditing;
		}

		public void ReportAction(int action)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ReportAction Entered ", "ReportAction", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 1002);
			}
			_iMessaging.FireSendMessage("cmd:SystemThemeSaved:" + action);
		}

		private void OnMessageRecivedEvent(object sender, string message)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			try
			{
				dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
				{
					ProcessMessage(message);
				}));
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "OnMessageRecivedEvent", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 1020);
				}
			}
		}

		private void ProcessMessage(string message)
		{
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			bool flag = true;
			try
			{
				if (message.Contains("response:UpdateFirmware:InvalidMetadataFile:"))
				{
					_invalidMetaData = true;
					message.Replace("response:UpdateFirmware:InvalidMetadataFile:", string.Empty);
					string[] array = message.Split(':');
					_deviceName = ((array.Length == 4) ? array[3] : string.Empty);
				}
				else if (message.Contains("response:GetCurrentFirmwareVersion:"))
				{
					CurrentFirmwareVersion = SplitResponseAndGetValueAtIndex(message, 3, 2);
				}
				else if (message.Contains("response:GetCurrentWirelessDeviceFirmwareVersion:"))
				{
					CurrentWirelessDeviceFirmwareVersion = SplitResponseAndGetValueAtIndex(message, 3, 2);
				}
				else if (message.Contains("response:NewFirmwareVersion:"))
				{
					NewFirmwareVersion = SplitResponseAndGetValueAtIndex(message, 3, 2);
				}
				else if (message.Contains("response:NewWirelessDeviceFirmwareVersion:"))
				{
					NewWirelessDeviceFirmwareVersion = SplitResponseAndGetValueAtIndex(message, 3, 2);
				}
				else if (message.Contains("cmd:DeviceConnected"))
				{
					Refresh();
				}
				else if (message.Contains("cmd:DeviceDisconnected"))
				{
					_newFirmwareVersion = "";
					_currentFirmwareVersion = "";
					_batteryLevel = 100;
					_batteryState = (BatteryStates)0;
					_isBatteryChargingQCMode = false;
				}
				else if (message.Contains("response:StartCalibration:"))
				{
					CalibrationDone(Convert.ToBoolean(SplitResponseAndGetValueAtIndex(message, 3, 2)));
					SingleButtonCalibrationDone(Convert.ToBoolean(SplitResponseAndGetValueAtIndex(message, 3, 2)));
					flag = false;
				}
				else if (message.Contains("response:GetBatteryLevelStatus:"))
				{
					BatteryLevel = Convert.ToInt32(SplitResponseAndGetValueAtIndex(message, 3, 2));
				}
				else if (message.Contains("response:GetBatteryChargingStatus:"))
				{
					IsBatteryCharging = Convert.ToBoolean(SplitResponseAndGetValueAtIndex(message, 3, 2));
				}
				else if (message.Contains("response:GetQCBatteryChargingStatus:"))
				{
					IsBatteryChargingQCMode = Convert.ToBoolean(SplitResponseAndGetValueAtIndex(message, 3, 2));
				}
				else if (message.Contains("response:EnduranceModeStarted:"))
				{
					IsEnduranceModeON = Convert.ToBoolean(SplitResponseAndGetValueAtIndex(message, 3, 2));
				}
				else if (message.Contains("response:NotifyBatteryStateToast:"))
				{
					BatteryState = (BatteryStates)Convert.ToInt32(SplitResponseAndGetValueAtIndex(message, 3, 2));
				}
				else if (message.Contains("response:IsWireless:"))
				{
					IsWireless = Convert.ToBoolean(SplitResponseAndGetValueAtIndex(message, 3, 2));
					flag = true;
					if (IsWireless)
					{
						CombinedFWUpdatePreConditionHelper.IsDeviceWireConnected = false;
						CombinedFWUpdatePreConditionHelper.IsDeviceDongleConnected = true;
					}
					else if (!IsWireless)
					{
						CombinedFWUpdatePreConditionHelper.IsDeviceWireConnected = true;
					}
					UpdateVersionLabels();
					UpdateProMouseReportRateComboBoxVisibility();
				}
				else if (message.Contains("response:IsDongleConnected:"))
				{
					string[] array2 = message.Split(':');
					if (array2.Length == 3)
					{
						flag = true;
						bool isDeviceDongleConnected = Convert.ToBoolean(array2[2]);
						CombinedFWUpdatePreConditionHelper.IsDeviceDongleConnected = isDeviceDongleConnected;
					}
					UpdateVersionLabels();
				}
				else if (message.Contains("event:DpiNoChanged:"))
				{
					dpiButtonPressed = true;
					int num = Convert.ToInt32(SplitResponseAndGetValueAtIndex(message, 3, 2));
					if (_dpiLevel != num)
					{
						_dpiLevel = num;
						UpdateDPISettings();
					}
					dpiButtonPressed = false;
				}
				_doNotFireSettingChanged = true;
				if (message.Contains("event:SwitchButtons:"))
				{
					bool switchButtons = Convert.ToBoolean(SplitResponseAndGetValueAtIndex(message, 3, 2));
					SwitchButtons = switchButtons;
				}
				else if (message.Contains("event:EnableMouseAcceleration:"))
				{
					bool enableMouseAcceleration = Convert.ToBoolean(SplitResponseAndGetValueAtIndex(message, 3, 2));
					EnableMouseAcceleration = enableMouseAcceleration;
				}
				else if (message.Contains("event:DoubleClick:"))
				{
					DoubleClick = Convert.ToInt32(SplitResponseAndGetValueAtIndex(message, 3, 2));
				}
				else if (message.Contains("event:Tilt:"))
				{
					Tilt = Convert.ToInt32(SplitResponseAndGetValueAtIndex(message, 3, 2));
				}
				else if (message.Contains("event:Scroll:"))
				{
					Scroll = Convert.ToInt32(SplitResponseAndGetValueAtIndex(message, 3, 2));
				}
				_doNotFireSettingChanged = false;
				if (_newFirmwareVersion != "" && _currentFirmwareVersion != _newFirmwareVersion && _currentFirmwareVersion != "0.0.0.0")
				{
					IsNewFirmwareVersionAvailable = true;
				}
				else
				{
					IsNewFirmwareVersionAvailable = false;
				}
				if (_newWirelessDeviceFirmwareVersion != "" && _currentWirelessDeviceFirmwareVersion != _newWirelessDeviceFirmwareVersion && _currentWirelessDeviceFirmwareVersion != "0.0.0.0")
				{
					IsNewWirelessDeviceFirmwareVersionAvailable = true;
				}
				else
				{
					IsNewWirelessDeviceFirmwareVersionAvailable = false;
				}
				if (flag)
				{
					UpdateTexts();
				}
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "ProcessMessage", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 1195);
				}
			}
		}

		private void Refresh()
		{
			_iMessaging.FireSendMessage("cmd:IsFirmwareUpdateRequestedFromToast");
			_iMessaging.FireSendMessage("cmd:IsWireless");
			_iMessaging.FireSendMessage("cmd:GetCurrentFirmwareVersion");
			_iMessaging.FireSendMessage("cmd:CheckForUpdate");
			_iMessaging.FireSendMessage("cmd:GetCurrentDPILevel");
			_iMessaging.FireSendMessage("cmd:GetBatteryLevelStatus");
			if (isCombinedFWUpdateSupported)
			{
				_iMessaging.FireSendMessage("cmd:GetDongleUsbConnectionStatus");
			}
			if (!IsWireless)
			{
				IsBatteryCharging = false;
			}
			((ToggleButton)radioButtonAutoCalibration).IsChecked = true;
			UpdateVersionLabels();
		}

		private void UpdateVersionLabels()
		{
			if (!IsWireless)
			{
				CurrentVersion.Text = localeHelper.GetString("CurrentMouseVersion.Text");
				NewVersion.Text = localeHelper.GetString("NewMouseVersion.Text");
			}
			else
			{
				CurrentVersion.Text = localeHelper.GetString("CurrentDongleVersion.Text");
				NewVersion.Text = localeHelper.GetString("NewDongleVersion.Text");
			}
		}

		private void CalibrationDone(bool isSucceeded)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected Obj, but got Unknown
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Expected Obj, but got Unknown
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Expected Obj, but got Unknown
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Expected Obj, but got Unknown
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Expected Obj, but got Unknown
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("CalibrationDone Entered ", "CalibrationDone", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 1239);
			}
			((Shape)ellipseCalibrationNumber1).Fill = (Brush)new SolidColorBrush(Colors.Gray);
			((Shape)ellipseCalibrationNumber2).Fill = (Brush)new SolidColorBrush(Colors.Gray);
			((UIElement)stackPanelRestartCalibration).Visibility = (Visibility)0;
			((UIElement)stackPanelCalibrationProgress).Visibility = (Visibility)1;
			if (isSucceeded)
			{
				((Shape)ellipseCalibrationNumber3).Fill = (Brush)new SolidColorBrush(Colors.LawnGreen);
				textBlockCalibrationHelp.Text = localeHelper.GetString("Completed");
				Uri resourceUri = GetResourceUri("/FX.Mouse/MouseCommon/Assets/mouse_calibration_done.png");
				imageCalibration.Source = (ImageSource)new BitmapImage(resourceUri);
			}
			else
			{
				((Shape)ellipseCalibrationNumber3).Fill = (Brush)new SolidColorBrush(Colors.Red);
				textBlockCalibrationHelp.Text = localeHelper.GetString("Mousecalibrationaborted");
				Uri resourceUri2 = GetResourceUri("/FX.Mouse/MouseCommon/Assets/mouse_calibration_fail.png");
				imageCalibration.Source = (ImageSource)new BitmapImage(resourceUri2);
			}
		}

		private Uri GetResourceUri(string relativePath)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("GetResourceUri Entered ", "GetResourceUri", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 1270);
			}
			return new Uri("ms-appx:///" + Path.GetDirectoryName(unescapeDataAssemblyPath).Replace("\\", "/") + relativePath);
		}

		private string SplitResponseAndGetValueAtIndex(string message, int length, int index)
		{
			string result = string.Empty;
			if (message != null && message != string.Empty)
			{
				string[] array = message.Split(':', StringSplitOptions.TrimEntries);
				if (array.Length == length)
				{
					result = array[index];
				}
			}
			return result;
		}

		private void UpdateDPISettings()
		{
			if (_isPrimaxMouse)
			{
				switch (_dpiLevel)
				{
				case 1:
					DPI1 = true;
					DPI2 = false;
					DPI3 = false;
					DPI4 = false;
					DPI5 = false;
					break;
				case 2:
					DPI1 = false;
					DPI2 = true;
					DPI3 = false;
					DPI4 = false;
					DPI5 = false;
					break;
				case 3:
					DPI1 = false;
					DPI2 = false;
					DPI3 = true;
					DPI4 = false;
					DPI5 = false;
					break;
				case 4:
					DPI1 = false;
					DPI2 = false;
					DPI3 = false;
					DPI4 = true;
					DPI5 = false;
					break;
				case 5:
					DPI1 = false;
					DPI2 = false;
					DPI3 = false;
					DPI4 = false;
					DPI5 = true;
					break;
				}
			}
		}

		private async void buttonUpdateFirmware_Click(object sender, RoutedEventArgs e)
		{
			using (new DoubleClickPreventer(sender))
			{
				FirmwareUpdateContentDialog firmwareUpdateContentDialog = new FirmwareUpdateContentDialog(_iMessaging, isUpdatingWirelessDevice: false);
				((UIElement)firmwareUpdateContentDialog).HighContrastAdjustment = (ElementHighContrastAdjustment)0;
				((FrameworkElement)firmwareUpdateContentDialog).RequestedTheme = ThemeUpdateHelper.Instance.CurrentAppTheme;
				((UIElement)firmwareUpdateContentDialog).XamlRoot = ((UserControl)this).Content.XamlRoot;
				((ContentDialog)firmwareUpdateContentDialog).Closing += FirmwareUpdateContentDialog_Closing;
				((Control)buttonFactoryReset).IsEnabled = false;
				TaskAwaiter<ContentDialogResult> taskAwaiter = WindowsRuntimeSystemExtensions.GetAwaiter<ContentDialogResult>(((ContentDialog)firmwareUpdateContentDialog).ShowAsync());
				if (!taskAwaiter.IsCompleted)
				{
					await taskAwaiter;
					TaskAwaiter<ContentDialogResult> taskAwaiter2 = default;
					taskAwaiter = taskAwaiter2;
				}
				taskAwaiter.GetResult();
			}
		}

		private async void ButtonUpdateWirelessFirmware_Click(object sender, RoutedEventArgs e)
		{
			using (new DoubleClickPreventer(sender))
			{
				FirmwareUpdateContentDialog firmwareUpdateContentDialog = new FirmwareUpdateContentDialog(_iMessaging, isUpdatingWirelessDevice: false);
				((UIElement)firmwareUpdateContentDialog).HighContrastAdjustment = (ElementHighContrastAdjustment)0;
				((FrameworkElement)firmwareUpdateContentDialog).RequestedTheme = ThemeUpdateHelper.Instance.CurrentAppTheme;
				((UIElement)firmwareUpdateContentDialog).XamlRoot = ((UserControl)this).Content.XamlRoot;
				((ContentDialog)firmwareUpdateContentDialog).Closing += FirmwareUpdateContentDialog_Closing;
				((Control)buttonFactoryReset).IsEnabled = false;
				TaskAwaiter<ContentDialogResult> taskAwaiter = WindowsRuntimeSystemExtensions.GetAwaiter<ContentDialogResult>(((ContentDialog)firmwareUpdateContentDialog).ShowAsync());
				if (!taskAwaiter.IsCompleted)
				{
					await taskAwaiter;
					TaskAwaiter<ContentDialogResult> taskAwaiter2 = default;
					taskAwaiter = taskAwaiter2;
				}
				taskAwaiter.GetResult();
			}
		}

		private void FirmwareUpdateContentDialog_Closing(ContentDialog sender, ContentDialogClosingEventArgs args)
		{
			((Control)buttonFactoryReset).IsEnabled = IsSystemThemeEditing;
		}

		private async void buttonFactoryReset_Click(object sender, RoutedEventArgs e)
		{
			using (new DoubleClickPreventer(sender))
			{
				FactoryResetContentDialog factoryResetContentDialog = new FactoryResetContentDialog(_iMessaging, bShowResetCompleteMsg: false);
				((UIElement)factoryResetContentDialog).HighContrastAdjustment = (ElementHighContrastAdjustment)0;
				((FrameworkElement)factoryResetContentDialog).RequestedTheme = ThemeUpdateHelper.Instance.CurrentAppTheme;
				((UIElement)factoryResetContentDialog).XamlRoot = ((UserControl)this).Content.XamlRoot;
				TaskAwaiter<ContentDialogResult> taskAwaiter = WindowsRuntimeSystemExtensions.GetAwaiter<ContentDialogResult>(((ContentDialog)factoryResetContentDialog).ShowAsync());
				if (!taskAwaiter.IsCompleted)
				{
					await taskAwaiter;
					TaskAwaiter<ContentDialogResult> taskAwaiter2 = default;
					taskAwaiter = taskAwaiter2;
				}
				taskAwaiter.GetResult();
			}
		}

		private void InitCalibration()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected Obj, but got Unknown
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected Obj, but got Unknown
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected Obj, but got Unknown
			((Shape)ellipseCalibrationNumber1).Fill = (Brush)new SolidColorBrush(Colors.LawnGreen);
			((Shape)ellipseCalibrationNumber2).Fill = (Brush)new SolidColorBrush(Colors.Gray);
			((Shape)ellipseCalibrationNumber3).Fill = (Brush)new SolidColorBrush(Colors.Gray);
			Uri resourceUri = GetResourceUri("/FX.Mouse/MouseCommon/Assets/mouse_calibration.png");
			imageCalibration.Source = (ImageSource)new BitmapImage(resourceUri);
			textBlockCalibrationHelp.Text = localeHelper.GetString("Tostartclickonthemouseiconbelow");
			((UIElement)stackPanelRestartCalibration).Visibility = (Visibility)1;
			((UIElement)stackPanelCalibrationProgress).Visibility = (Visibility)1;
		}

		private void InitSingleButtonCalibration()
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("InitSingleButtonCalibration Entered ", "InitSingleButtonCalibration", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 1405);
			}
			((Control)buttonStartCalibration).IsEnabled = false;
			txtBlockCalibrationStatus.Text = localeHelper.GetString("CalibrationInProgress");
			((UIElement)txtBlockCalibrationStatus).Visibility = (Visibility)0;
			((UIElement)progressBarCalibrationStatus).Visibility = (Visibility)0;
			_iMessaging.FireSendMessage("cmd:StartCalibration");
		}

		private void SingleButtonCalibrationDone(bool isSucceeded)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("SingleButtonCalibrationDone Entered ", "SingleButtonCalibrationDone", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 1417);
			}
			((Control)buttonStartCalibration).IsEnabled = true;
			((UIElement)progressBarCalibrationStatus).Visibility = (Visibility)1;
			if (isSucceeded)
			{
				txtBlockCalibrationStatus.Text = localeHelper.GetString("CalibrationSuccess");
			}
			else
			{
				txtBlockCalibrationStatus.Text = localeHelper.GetString("CalibrationError");
			}
		}

		private void radioButtonManualCalibration_Checked(object sender, RoutedEventArgs e)
		{
			if (Convert.ToBoolean(((ToggleButton)radioButtonManualCalibration).IsChecked))
			{
				InitCalibration();
			}
		}

		private void imageCalibration_PointerPressed(object sender, PointerRoutedEventArgs e)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Invalid comparison between Unknown and I4
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Invalid comparison between Unknown and I4
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Expected Obj, but got Unknown
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Expected Obj, but got Unknown
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Expected Obj, but got Unknown
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Expected Obj, but got Unknown
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("imageCalibration_PointerPressed Entered ", "imageCalibration_PointerPressed", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\MouseCommon\\MouseSettingsUserControl.xaml.cs", 1448);
			}
			if ((int)((UIElement)stackPanelRestartCalibration).Visibility == 1 && (int)e.Pointer.PointerDeviceType == 2 && e.GetCurrentPoint((UIElement)(object)imageCalibration).Properties.IsLeftButtonPressed)
			{
				((Shape)ellipseCalibrationNumber1).Fill = (Brush)new SolidColorBrush(Colors.Gray);
				((Shape)ellipseCalibrationNumber2).Fill = (Brush)new SolidColorBrush(Colors.LawnGreen);
				((Shape)ellipseCalibrationNumber3).Fill = (Brush)new SolidColorBrush(Colors.Gray);
				textBlockCalibrationHelp.Text = localeHelper.GetString("Moveyourmouseinacounterclockwise");
				Uri resourceUri = GetResourceUri("/FX.Mouse/MouseCommon/Assets/mouse_calibration_start.png");
				imageCalibration.Source = (ImageSource)new BitmapImage(resourceUri);
				_iMessaging.FireSendMessage("cmd:StartCalibration");
				((UIElement)stackPanelCalibrationProgress).Visibility = (Visibility)0;
			}
		}

		private void buttonRestartCalibration_Click(object sender, RoutedEventArgs e)
		{
			InitCalibration();
		}

		private void buttonStartCalibration_Click(object sender, RoutedEventArgs e)
		{
			InitSingleButtonCalibration();
		}

		private void CheckBoxDPI_Checked(object sender, RoutedEventArgs e)
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			if (_plugin.Model == "0x302D_AW620MDongle" || _plugin.Model == "0x2120_ProMouseDongle")
			{
				int num = 0;
				CheckBox val = (CheckBox)sender;
				allowUncheck = true;
				if (((FrameworkElement)val).Name == "checkBoxDPI1XY")
				{
					num = 0;
					((ToggleButton)checkBoxDPI1XY).IsChecked = true;
					((UIElement)checkBoxDPI1XY).IsTapEnabled = false;
					((ToggleButton)checkBoxDPI2XY).IsChecked = false;
					((ToggleButton)checkBoxDPI3XY).IsChecked = false;
					((ToggleButton)checkBoxDPI4XY).IsChecked = false;
					((ToggleButton)checkBoxDPI5XY).IsChecked = false;
				}
				else if (((FrameworkElement)val).Name == "checkBoxDPI2XY")
				{
					num = 1;
					((ToggleButton)checkBoxDPI1XY).IsChecked = false;
					((ToggleButton)checkBoxDPI2XY).IsChecked = true;
					((ToggleButton)checkBoxDPI3XY).IsChecked = false;
					((ToggleButton)checkBoxDPI4XY).IsChecked = false;
					((ToggleButton)checkBoxDPI5XY).IsChecked = false;
				}
				else if (((FrameworkElement)val).Name == "checkBoxDPI3XY")
				{
					num = 2;
					((ToggleButton)checkBoxDPI1XY).IsChecked = false;
					((ToggleButton)checkBoxDPI2XY).IsChecked = false;
					((ToggleButton)checkBoxDPI3XY).IsChecked = true;
					((ToggleButton)checkBoxDPI4XY).IsChecked = false;
					((ToggleButton)checkBoxDPI5XY).IsChecked = false;
				}
				else if (((FrameworkElement)val).Name == "checkBoxDPI4XY")
				{
					num = 3;
					((ToggleButton)checkBoxDPI1XY).IsChecked = false;
					((ToggleButton)checkBoxDPI2XY).IsChecked = false;
					((ToggleButton)checkBoxDPI3XY).IsChecked = false;
					((ToggleButton)checkBoxDPI4XY).IsChecked = true;
					((ToggleButton)checkBoxDPI5XY).IsChecked = false;
				}
				else if (((FrameworkElement)val).Name == "checkBoxDPI5XY")
				{
					num = 4;
					((ToggleButton)checkBoxDPI1XY).IsChecked = false;
					((ToggleButton)checkBoxDPI2XY).IsChecked = false;
					((ToggleButton)checkBoxDPI3XY).IsChecked = false;
					((ToggleButton)checkBoxDPI4XY).IsChecked = false;
					((ToggleButton)checkBoxDPI5XY).IsChecked = true;
				}
				allowUncheck = false;
				CurrentDPI = val;
				if (!dpiButtonPressed)
				{
					_iMessaging.FireSendMessage("cmd:NewDpiSet:" + num);
				}
			}
		}

		private void CheckBoxDPI_Unchecked(object sender, RoutedEventArgs e)
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected Obj, but got Unknown
			if (_plugin.Model == "0x302D_AW620MDongle" || _plugin.Model == "0x2120_ProMouseDongle")
			{
				CheckBox val = (CheckBox)sender;
				if (CurrentDPI == val && !allowUncheck)
				{
					((ToggleButton)val).IsChecked = true;
				}
			}
		}

		private void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		private bool SetProperty<T>(ref T originalValue, T newValue, [CallerMemberName] string propertyName = null)
		{
			if (object.Equals(originalValue, newValue))
			{
				return false;
			}
			originalValue = newValue;
			OnPropertyChanged(propertyName);
			return true;
		}

		private void SetDPICheckBoxAbility(int dpilevel, bool value)
		{
			if (_plugin.Model == "0x302D_AW620MDongle" || _plugin.Model == "0x2120_ProMouseDongle")
			{
				switch (dpilevel)
				{
				case 2:
					((Control)checkBoxDPI2XY).IsEnabled = value;
					break;
				case 3:
					((Control)checkBoxDPI3XY).IsEnabled = value;
					break;
				case 4:
					((Control)checkBoxDPI4XY).IsEnabled = value;
					break;
				case 5:
					((Control)checkBoxDPI5XY).IsEnabled = value;
					break;
				}
			}
		}

		private void UpdateProMouseUI()
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Expected Obj, but got Unknown
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Expected Obj, but got Unknown
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			if (_plugin.Model == "0x2120_ProMouseDongle")
			{
				Thickness margin = new Thickness(0.0, 0.0, 0.0, 0.0);
				((FrameworkElement)DPIsettingspanel).Margin = margin;
				((UIElement)Sensitivity).Visibility = (Visibility)0;
				((DependencyObject)checkBoxDPI1XY).SetValue(Grid.RowProperty, (object)1);
				((DependencyObject)dpi1).SetValue(Grid.RowProperty, (object)2);
				((DependencyObject)checkBoxDPI2XY).SetValue(Grid.RowProperty, (object)1);
				((DependencyObject)dpi2).SetValue(Grid.RowProperty, (object)2);
				((DependencyObject)checkBoxDPI3XY).SetValue(Grid.RowProperty, (object)1);
				((DependencyObject)dpi3).SetValue(Grid.RowProperty, (object)2);
				((DependencyObject)checkBoxDPI4XY).SetValue(Grid.RowProperty, (object)1);
				((DependencyObject)dpi4).SetValue(Grid.RowProperty, (object)2);
				((DependencyObject)checkBoxDPI5XY).SetValue(Grid.RowProperty, (object)1);
				((DependencyObject)dpi5).SetValue(Grid.RowProperty, (object)2);
				((FrameworkElement)gridBothXYValues).Margin = margin;
				RowDefinition val = new RowDefinition();
				val.Height = GridLength.Auto;
				gridBothXYValues.RowDefinitions.Add(val);
				RowDefinition val2 = new RowDefinition();
				val2.Height = GridLength.Auto;
				gridBothXYValues.RowDefinitions.Add(val2);
				((UIElement)PollingRatePanel).Visibility = (Visibility)0;
				((UIElement)PR1).Visibility = (Visibility)0;
				((UIElement)PR2).Visibility = (Visibility)0;
				((UIElement)PR3).Visibility = (Visibility)0;
				((UIElement)PR4).Visibility = (Visibility)0;
				((UIElement)PR5).Visibility = (Visibility)0;
				((UIElement)UpdateTabViewItem).TabIndex = 4;
				((FrameworkElement)SettingsTab).Width = 550.0;
				((UIElement)MouseSettingsDeviceLevelControls).Visibility = (Visibility)1;
				((UIElement)CombinedFwUpdate).Visibility = (Visibility)0;
				((UIElement)IndivisualFwUpdate).Visibility = (Visibility)1;
			}
			else
			{
				int index = SettingsTabView.TabItems.IndexOf(BatteryTabViewItem);
				SettingsTabView.TabItems.RemoveAt(index);
				((UIElement)CombinedFwUpdate).Visibility = (Visibility)1;
				((UIElement)IndivisualFwUpdate).Visibility = (Visibility)0;
			}
		}

		private void UpdateProMouseReportRateComboBoxVisibility()
		{
			if (_plugin.Model == "0x2120_ProMouseDongle")
			{
				if (IsWireless)
				{
					((UIElement)PR1).Visibility = (Visibility)1;
					((UIElement)PR2).Visibility = (Visibility)1;
					((UIElement)PR3).Visibility = (Visibility)1;
					((UIElement)PR4).Visibility = (Visibility)1;
					((UIElement)PR5).Visibility = (Visibility)1;
					((UIElement)PR1RF).Visibility = (Visibility)0;
					((UIElement)PR2RF).Visibility = (Visibility)0;
					((UIElement)PR3RF).Visibility = (Visibility)0;
					((UIElement)PR4RF).Visibility = (Visibility)0;
					((UIElement)PR5RF).Visibility = (Visibility)0;
					((UIElement)PollingRateTooltip).Visibility = (Visibility)0;
				}
				else
				{
					((UIElement)PR1).Visibility = (Visibility)0;
					((UIElement)PR2).Visibility = (Visibility)0;
					((UIElement)PR3).Visibility = (Visibility)0;
					((UIElement)PR4).Visibility = (Visibility)0;
					((UIElement)PR5).Visibility = (Visibility)0;
					((UIElement)PR1RF).Visibility = (Visibility)1;
					((UIElement)PR2RF).Visibility = (Visibility)1;
					((UIElement)PR3RF).Visibility = (Visibility)1;
					((UIElement)PR4RF).Visibility = (Visibility)1;
					((UIElement)PR5RF).Visibility = (Visibility)1;
					((UIElement)PollingRateTooltip).Visibility = (Visibility)1;
				}
			}
		}

		private void UpdateReportRateLists(int reportRateIndex, int reportRateListId)
		{
			switch (reportRateListId)
			{
			case 1:
			{
				foreach (ReportRate reportRate1Value in _reportRate1Values)
				{
					if (reportRate1Value.ReportRateIndex == reportRateIndex)
					{
						SelectedIndex1ReportRate = reportRate1Value;
					}
				}
				break;
			}
			case 2:
			{
				foreach (ReportRate reportRate2Value in _reportRate2Values)
				{
					if (reportRate2Value.ReportRateIndex == reportRateIndex)
					{
						SelectedIndex2ReportRate = reportRate2Value;
					}
				}
				break;
			}
			case 3:
			{
				foreach (ReportRate reportRate3Value in _reportRate3Values)
				{
					if (reportRate3Value.ReportRateIndex == reportRateIndex)
					{
						SelectedIndex3ReportRate = reportRate3Value;
					}
				}
				break;
			}
			case 4:
			{
				foreach (ReportRate reportRate4Value in _reportRate4Values)
				{
					if (reportRate4Value.ReportRateIndex == reportRateIndex)
					{
						SelectedIndex4ReportRate = reportRate4Value;
					}
				}
				break;
			}
			case 5:
			{
				foreach (ReportRate reportRate5Value in _reportRate5Values)
				{
					if (reportRate5Value.ReportRateIndex == reportRateIndex)
					{
						SelectedIndex5ReportRate = reportRate5Value;
					}
				}
				break;
			}
			}
		}

		private void UpdateReportRateRFLists(int reportRateIndex, int reportRateListId)
		{
			int num = ((reportRateIndex == 4) ? 5 : reportRateIndex);
			switch (reportRateListId)
			{
			case 1:
			{
				foreach (ReportRate reportRate1RFValue in _reportRate1RFValues)
				{
					if (reportRate1RFValue.ReportRateIndex == num)
					{
						SelectedIndex1RFReportRate = reportRate1RFValue;
					}
				}
				break;
			}
			case 2:
			{
				foreach (ReportRate reportRate2RFValue in _reportRate2RFValues)
				{
					if (reportRate2RFValue.ReportRateIndex == num)
					{
						SelectedIndex2RFReportRate = reportRate2RFValue;
					}
				}
				break;
			}
			case 3:
			{
				foreach (ReportRate reportRate3RFValue in _reportRate3RFValues)
				{
					if (reportRate3RFValue.ReportRateIndex == num)
					{
						SelectedIndex3RFReportRate = reportRate3RFValue;
					}
				}
				break;
			}
			case 4:
			{
				foreach (ReportRate reportRate4RFValue in _reportRate4RFValues)
				{
					if (reportRate4RFValue.ReportRateIndex == num)
					{
						SelectedIndex4RFReportRate = reportRate4RFValue;
					}
				}
				break;
			}
			case 5:
			{
				foreach (ReportRate reportRate5RFValue in _reportRate5RFValues)
				{
					if (reportRate5RFValue.ReportRateIndex == num)
					{
						SelectedIndex5RFReportRate = reportRate5RFValue;
					}
				}
				break;
			}
			}
		}

		private void LoadCombinedFWUpdateUI()
		{
			if (CombinedFWUpdatePreConditionHelper.IsDeviceDongleConnected && !CombinedFWUpdatePreConditionHelper.IsDeviceWireConnected)
			{
				textBlockFirmareUpdateMessage.Text = localeHelper.GetString("DeviceConnectedViaDongleOnlyCombinedFWKeyboardMouseText");
				CombinedFWUpdatePreConditionHelper.IsCombinedFWUpdatePreconditionUIVisible = false;
				FWUpdateHelper.UpdateButtonVisibility = (Visibility)1;
				CombinedFWUpdatePreConditionHelper.RefreshButtonVisibility = (Visibility)1;
			}
			else if (CombinedFWUpdatePreConditionHelper.IsDeviceWireConnected)
			{
				textBlockFirmareUpdateMessage.Text = localeHelper.GetString("DeviceConnectedViaWireCombinedFWKeyboardMouseText");
				CombinedFWUpdatePreConditionHelper.IsCombinedFWUpdatePreconditionUIVisible = true;
				FWUpdateHelper.UpdateButtonVisibility = (Visibility)1;
				CombinedFWUpdatePreConditionHelper.RefreshButtonVisibility = (Visibility)0;
			}
			if (CombinedFWUpdatePreConditionHelper.IsCombinedFWUpdatePreconditionMet())
			{
				CombinedFWUpdatePreConditionHelper.RefreshButtonVisibility = (Visibility)1;
				FWUpdateHelper.UpdateButtonVisibility = (Visibility)0;
			}
		}

		private bool GetCombinedFWUpdateSupported()
		{
			ICombinedFWUpdateSupport combinedFWUpdateSupport = _plugin as ICombinedFWUpdateSupport;
			bool result = false;
			if (combinedFWUpdateSupport != null)
			{
				result = combinedFWUpdateSupport.IsCombinedFWUpdateSupported;
			}
			return result;
		}

		private void RefreshCombinedFwUpdatePreconditions()
		{
			_iMessaging.FireSendMessage("cmd:GetDongleUsbConnectionStatus");
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("ms-appx:///FX.Mouse/MouseCommon/MouseSettingsUserControl.xaml");
				Application.LoadComponent((object)this, uri, (ComponentResourceLocation)1);
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void Connect(int connectionId, object target)
		{
			//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f5: Expected Obj, but got Unknown
			//IL_0413: Unknown result type (might be due to invalid IL or missing references)
			//IL_041d: Expected Obj, but got Unknown
			//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0500: Expected Obj, but got Unknown
			//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e3: Expected Obj, but got Unknown
			//IL_0612: Unknown result type (might be due to invalid IL or missing references)
			//IL_061c: Expected Obj, but got Unknown
			//IL_065c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0666: Expected Obj, but got Unknown
			//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d2: Expected Obj, but got Unknown
			//IL_0976: Unknown result type (might be due to invalid IL or missing references)
			//IL_0980: Expected Obj, but got Unknown
			//IL_098d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0997: Expected Obj, but got Unknown
			//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_09d0: Expected Obj, but got Unknown
			//IL_09dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_09e7: Expected Obj, but got Unknown
			//IL_0a16: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a20: Expected Obj, but got Unknown
			//IL_0a2d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a37: Expected Obj, but got Unknown
			//IL_0a66: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a70: Expected Obj, but got Unknown
			//IL_0a7d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a87: Expected Obj, but got Unknown
			//IL_0ab6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ac0: Expected Obj, but got Unknown
			//IL_0acd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ad7: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 2:
				SettingsTab = CastExtensions.As<Grid>(target);
				break;
			case 3:
				SettingsTabView = CastExtensions.As<TabView>(target);
				break;
			case 4:
				SettingsTabViewItem = CastExtensions.As<TabViewItem>(target);
				break;
			case 5:
				DPITabViewItem = CastExtensions.As<TabViewItem>(target);
				break;
			case 6:
				SurfaceCalibrationTabViewItem = CastExtensions.As<TabViewItem>(target);
				break;
			case 7:
				BatteryTabViewItem = CastExtensions.As<TabViewItem>(target);
				break;
			case 8:
				UpdateTabViewItem = CastExtensions.As<TabViewItem>(target);
				break;
			case 10:
				UpdateControls = CastExtensions.As<ContentControl>(target);
				break;
			case 11:
				IndivisualFwUpdate = CastExtensions.As<StackPanel>(target);
				break;
			case 12:
				CombinedFwUpdate = CastExtensions.As<StackPanel>(target);
				break;
			case 13:
				textBlockFirmareUpdateMessage = CastExtensions.As<TextBlock>(target);
				break;
			case 14:
				txtInvalidMetadata = CastExtensions.As<TextBlock>(target);
				break;
			case 15:
				buttonRefreshPreConditions = CastExtensions.As<Button>(target);
				break;
			case 16:
				buttonUpdateFirmware = CastExtensions.As<Button>(target);
				((ButtonBase)buttonUpdateFirmware).Click += buttonUpdateFirmware_Click;
				break;
			case 17:
				buttonFactoryReset = CastExtensions.As<Button>(target);
				((ButtonBase)buttonFactoryReset).Click += buttonFactoryReset_Click;
				break;
			case 18:
				cableConnectedText = CastExtensions.As<TextBlock>(target);
				break;
			case 19:
				dongleConnectedText = CastExtensions.As<TextBlock>(target);
				break;
			case 20:
				dongleConnectedPath = CastExtensions.As<Path>(target);
				break;
			case 21:
				dongleNotConnectedPath = CastExtensions.As<Path>(target);
				break;
			case 22:
				cableConnectedPath = CastExtensions.As<Path>(target);
				break;
			case 23:
				cableNotConnectedPath = CastExtensions.As<Path>(target);
				break;
			case 27:
				NewMouseVersion = CastExtensions.As<TextBlock>(target);
				break;
			case 29:
				CurrentMouseVersion = CastExtensions.As<TextBlock>(target);
				break;
			case 31:
				NewDongleVersion = CastExtensions.As<TextBlock>(target);
				break;
			case 33:
				CurrentDongleVersion = CastExtensions.As<TextBlock>(target);
				break;
			case 38:
				textBlockWirelessDeviceFirmareUpdateMessage = CastExtensions.As<TextBlock>(target);
				break;
			case 39:
				buttonUpdateWirelessFirmware = CastExtensions.As<Button>(target);
				((ButtonBase)buttonUpdateWirelessFirmware).Click += ButtonUpdateWirelessFirmware_Click;
				break;
			case 40:
				textBlockWirelessDeviceFirmareUpdateWarningMessage = CastExtensions.As<TextBlock>(target);
				break;
			case 43:
				NewVersion = CastExtensions.As<TextBlock>(target);
				break;
			case 45:
				CurrentVersion = CastExtensions.As<TextBlock>(target);
				break;
			case 47:
				SleepModewokeup = CastExtensions.As<CheckBox>(target);
				break;
			case 48:
				Mousemovement = CastExtensions.As<CheckBox>(target);
				break;
			case 49:
				Buttonpress = CastExtensions.As<CheckBox>(target);
				break;
			case 50:
				lowSleepMode = CastExtensions.As<Slider>(target);
				break;
			case 51:
				EnduranceModeSwitch = CastExtensions.As<ToggleSwitch>(target);
				break;
			case 52:
				lowBatteryThreshold = CastExtensions.As<Slider>(target);
				break;
			case 57:
				txtBlockSurfaceCalibrationHeading = CastExtensions.As<TextBlock>(target);
				break;
			case 58:
				radioButtonAutoCalibration = CastExtensions.As<RadioButton>(target);
				break;
			case 59:
				radioButtonManualCalibration = CastExtensions.As<RadioButton>(target);
				((ToggleButton)radioButtonManualCalibration).Checked += radioButtonManualCalibration_Checked;
				break;
			case 60:
				textBlockCalibrationHelp = CastExtensions.As<TextBlock>(target);
				break;
			case 61:
				imageCalibration = CastExtensions.As<Image>(target);
				((UIElement)imageCalibration).PointerPressed += imageCalibration_PointerPressed;
				break;
			case 62:
				stackPanelCalibrationProgress = CastExtensions.As<StackPanel>(target);
				break;
			case 63:
				stackPanelRestartCalibration = CastExtensions.As<StackPanel>(target);
				break;
			case 64:
				buttonRestartCalibration = CastExtensions.As<Button>(target);
				((ButtonBase)buttonRestartCalibration).Click += buttonRestartCalibration_Click;
				break;
			case 65:
				ellipseCalibrationNumber3 = CastExtensions.As<Ellipse>(target);
				break;
			case 66:
				ellipseCalibrationNumber2 = CastExtensions.As<Ellipse>(target);
				break;
			case 67:
				ellipseCalibrationNumber1 = CastExtensions.As<Ellipse>(target);
				break;
			case 70:
				stackPanelStartCalibration = CastExtensions.As<StackPanel>(target);
				break;
			case 71:
				buttonStartCalibration = CastExtensions.As<Button>(target);
				((ButtonBase)buttonStartCalibration).Click += buttonStartCalibration_Click;
				break;
			case 72:
				txtBlockCalibrationStatus = CastExtensions.As<TextBlock>(target);
				break;
			case 73:
				progressBarCalibrationStatus = CastExtensions.As<ProgressBar>(target);
				break;
			case 75:
				txtBlockLODCalibrationHelpText = CastExtensions.As<TextBlock>(target);
				break;
			case 76:
				comboBoxLOD = CastExtensions.As<ComboBox>(target);
				break;
			case 100:
				DPIsettingspanel = CastExtensions.As<StackPanel>(target);
				break;
			case 101:
				gridBothXYValuesHeader = CastExtensions.As<Grid>(target);
				break;
			case 102:
				gridBothXYValues = CastExtensions.As<Grid>(target);
				break;
			case 103:
				gridseparateXYValues = CastExtensions.As<Grid>(target);
				break;
			case 104:
				checkBoxSeparateXYValues = CastExtensions.As<CheckBox>(target);
				break;
			case 105:
				sliderDPI1X = CastExtensions.As<Slider>(target);
				break;
			case 106:
				sliderDPI1Y = CastExtensions.As<Slider>(target);
				break;
			case 107:
				sliderDPI2X = CastExtensions.As<Slider>(target);
				break;
			case 108:
				sliderDPI2Y = CastExtensions.As<Slider>(target);
				break;
			case 109:
				sliderDPI3X = CastExtensions.As<Slider>(target);
				break;
			case 110:
				sliderDPI3Y = CastExtensions.As<Slider>(target);
				break;
			case 112:
				sliderDPI4X = CastExtensions.As<Slider>(target);
				break;
			case 115:
				sliderDPI4Y = CastExtensions.As<Slider>(target);
				break;
			case 118:
				sliderDPI5X = CastExtensions.As<Slider>(target);
				break;
			case 121:
				sliderDPI5Y = CastExtensions.As<Slider>(target);
				break;
			case 123:
				sliderDPI1XY = CastExtensions.As<Slider>(target);
				break;
			case 124:
				sliderDPI2XY = CastExtensions.As<Slider>(target);
				break;
			case 125:
				sliderDPI3XY = CastExtensions.As<Slider>(target);
				break;
			case 126:
				sliderDPI4XY = CastExtensions.As<Slider>(target);
				break;
			case 128:
				sliderDPI5XY = CastExtensions.As<Slider>(target);
				break;
			case 130:
				PollingRatePanel = CastExtensions.As<Grid>(target);
				break;
			case 131:
				PR1 = CastExtensions.As<ComboBox>(target);
				break;
			case 132:
				PR2 = CastExtensions.As<ComboBox>(target);
				break;
			case 133:
				PR3 = CastExtensions.As<ComboBox>(target);
				break;
			case 134:
				PR4 = CastExtensions.As<ComboBox>(target);
				break;
			case 135:
				PR5 = CastExtensions.As<ComboBox>(target);
				break;
			case 136:
				PR1RF = CastExtensions.As<ComboBox>(target);
				break;
			case 137:
				PR2RF = CastExtensions.As<ComboBox>(target);
				break;
			case 138:
				PR3RF = CastExtensions.As<ComboBox>(target);
				break;
			case 139:
				PR4RF = CastExtensions.As<ComboBox>(target);
				break;
			case 140:
				PR5RF = CastExtensions.As<ComboBox>(target);
				break;
			case 141:
				PollingRateTooltipEllipse = CastExtensions.As<Ellipse>(target);
				break;
			case 142:
				PollingRateTooltip = CastExtensions.As<Path>(target);
				break;
			case 143:
				Sensitivity = CastExtensions.As<StackPanel>(target);
				break;
			case 144:
				checkBoxDPI1XY = CastExtensions.As<CheckBox>(target);
				((ToggleButton)checkBoxDPI1XY).Checked += CheckBoxDPI_Checked;
				((ToggleButton)checkBoxDPI1XY).Unchecked += CheckBoxDPI_Unchecked;
				break;
			case 145:
				dpi1 = CastExtensions.As<TextBlock>(target);
				break;
			case 146:
				checkBoxDPI2XY = CastExtensions.As<CheckBox>(target);
				((ToggleButton)checkBoxDPI2XY).Checked += CheckBoxDPI_Checked;
				((ToggleButton)checkBoxDPI2XY).Unchecked += CheckBoxDPI_Unchecked;
				break;
			case 147:
				dpi2 = CastExtensions.As<TextBlock>(target);
				break;
			case 148:
				checkBoxDPI3XY = CastExtensions.As<CheckBox>(target);
				((ToggleButton)checkBoxDPI3XY).Checked += CheckBoxDPI_Checked;
				((ToggleButton)checkBoxDPI3XY).Unchecked += CheckBoxDPI_Unchecked;
				break;
			case 149:
				dpi3 = CastExtensions.As<TextBlock>(target);
				break;
			case 150:
				checkBoxDPI4XY = CastExtensions.As<CheckBox>(target);
				((ToggleButton)checkBoxDPI4XY).Checked += CheckBoxDPI_Checked;
				((ToggleButton)checkBoxDPI4XY).Unchecked += CheckBoxDPI_Unchecked;
				break;
			case 151:
				dpi4 = CastExtensions.As<TextBlock>(target);
				break;
			case 152:
				checkBoxDPI5XY = CastExtensions.As<CheckBox>(target);
				((ToggleButton)checkBoxDPI5XY).Checked += CheckBoxDPI_Checked;
				((ToggleButton)checkBoxDPI5XY).Unchecked += CheckBoxDPI_Unchecked;
				break;
			case 153:
				dpi5 = CastExtensions.As<TextBlock>(target);
				break;
			case 154:
				MouseSettingsDeviceLevelControls = CastExtensions.As<ContentControl>(target);
				break;
			case 156:
				MouseSettingsOSLevelControls = CastExtensions.As<ContentControl>(target);
				break;
			case 158:
				slidersGrid = CastExtensions.As<Grid>(target);
				break;
			case 159:
				txtBlockMouseSettingsOSLevelHelpText = CastExtensions.As<TextBlock>(target);
				break;
			case 161:
				sliderLod = CastExtensions.As<Slider>(target);
				break;
			case 162:
				textBlockLod = CastExtensions.As<TextBlock>(target);
				break;
			case 163:
				sliderScroll = CastExtensions.As<Slider>(target);
				break;
			case 164:
				textBlockScroll = CastExtensions.As<TextBlock>(target);
				break;
			case 165:
				sliderDoubleClick = CastExtensions.As<Slider>(target);
				break;
			case 166:
				textBlockDoubleClick = CastExtensions.As<TextBlock>(target);
				break;
			case 167:
				checkBoxSleepTimer = CastExtensions.As<CheckBox>(target);
				break;
			case 168:
				comboBoxSleepTimer = CastExtensions.As<ComboBox>(target);
				break;
			case 169:
				Minutes = CastExtensions.As<TextBlock>(target);
				break;
			case 170:
				checkBoxSwitchButtons = CastExtensions.As<CheckBox>(target);
				break;
			case 171:
				SwitchprimaryandsecondaryToolTipEllipse = CastExtensions.As<Ellipse>(target);
				break;
			case 172:
				SwitchprimaryandsecondaryToolTip = CastExtensions.As<Path>(target);
				break;
			case 173:
				checkBoxEnableMouseAcceleration = CastExtensions.As<CheckBox>(target);
				break;
			case 174:
				EnableMouseAccelerationToolTipEllipse = CastExtensions.As<Ellipse>(target);
				break;
			case 175:
				EnableMouseAccelerationToolTip = CastExtensions.As<Path>(target);
				break;
			case 178:
				checkBoxPollingRateDelay = CastExtensions.As<CheckBox>(target);
				break;
			case 179:
				comboBoxPollingRateDelay = CastExtensions.As<ComboBox>(target);
				break;
			case 180:
				PollingRateDelayToolTipEllipse = CastExtensions.As<Ellipse>(target);
				break;
			case 181:
				PollingRateDelayToolTip = CastExtensions.As<Path>(target);
				break;
			case 182:
				EnableLightingPowerSavingCheckbox = CastExtensions.As<CheckBox>(target);
				break;
			case 183:
				EnableLightingPowerSavingToolTipEllipse = CastExtensions.As<Ellipse>(target);
				break;
			case 184:
				EnableLightingPowerSavingToolTip = CastExtensions.As<Path>(target);
				break;
			case 185:
				EnableEnduranceModeCheckbox = CastExtensions.As<CheckBox>(target);
				break;
			case 186:
				EnableEnduranceModeToolTipEllipse = CastExtensions.As<Ellipse>(target);
				break;
			case 187:
				EnableEnduranceModeToolTip = CastExtensions.As<Path>(target);
				break;
			}
			_contentLoaded = true;
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			IComponentConnector result = null;
			if (connectionId == 1)
			{
				UserControl val = (UserControl)target;
				MouseSettingsUserControl_obj1_Bindings mouseSettingsUserControl_obj1_Bindings = new MouseSettingsUserControl_obj1_Bindings();
				result = (IComponentConnector)(object)mouseSettingsUserControl_obj1_Bindings;
				mouseSettingsUserControl_obj1_Bindings.SetDataRoot(this);
				Bindings = mouseSettingsUserControl_obj1_Bindings;
				((FrameworkElement)val).Loading += mouseSettingsUserControl_obj1_Bindings.Loading;
			}
			return result;
		}
	}
}
namespace FX.Mouse.GregorDongle_0x4ec0
{
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
	[WinRTExposedType(typeof(FX_Mouse_AW620M_0x302D_AW620M_0x302D_ModelUserControlWinRTTypeDetails))]
	public sealed class GregorDongle_0x4ec0_ModelUserControl : UserControl, IAFXModelUserControlV2, IAFXModelUserControl, INotifyPropertyChanged, IComponentConnector
	{
		private LocaleHelper localeHelper = LocaleHelper.Instance;

		private ViewType _currentViewType;

		private IAFXModelPlugin _plugin;

		private int _instance;

		private IMessagingInternal _iMessaging;

		private CanvasTools canvasTools;

		private ISettingsInternal _iSettings;

		private GregorDongle_0x4ec0_Assets _assets;

		private MOUSE_SKUCOLOR _skuColor;

		private int _interfaceId;

		private MouseSettingsUserControl _settingUserControl;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private bool switchPrimaryButtons;

		private IBatteryBluetoothHelper batteryBluetoothHelper;

		private Thickness topMargin = new Thickness(0.0, 0.0, 5.0, 4.0);

		private Thickness previewMargin = new Thickness(0.0, -1.0, 5.0, 0.0);

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private UserControl ModelUserControl;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid UserControlMainGrid;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid BatteryStatusInformation;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid CriticalBatteryIconHoverImagePreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock CriticalBatteryIconHoverText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path CriticalBatteryHoverImage;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout_Highlight_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout_Highlight_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path Highlight_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path Highlight_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas background;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layoutLEDs;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layoutKeys;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey00011;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey00022;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0010;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key010;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey010;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Preview_White;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Top_White;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBox textSwitchPrimaryButtons;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid GrdBatteryStatus;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid WireAndWirelessBatteryIconsPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path FullBattery;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelFive;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelFour;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelThree;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelTwo;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelOne;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path LowBatteryLevel;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path CriticalBatteryLevel;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path batteryChargingIndicator;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path UsbConnectionIcon;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock DongleConnectionText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock PipeSymbol;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock BatteryStatusText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private bool _contentLoaded;

		public bool SwitchPrimaryButtons
		{
			get
			{
				return _settingUserControl.SwitchButtons;
			}
			set
			{
				if (switchPrimaryButtons != value)
				{
					_settingUserControl.SwitchButtons = value;
					SetProperty(ref switchPrimaryButtons, value, "SwitchPrimaryButtons");
					highLightPrimaryButton(value);
				}
			}
		}

		public IBatteryBluetoothHelper BatteryBluetoothHelper
		{
			get
			{
				return batteryBluetoothHelper;
			}
			set
			{
				batteryBluetoothHelper = value;
				NotifyPropertyChanged("BatteryBluetoothHelper");
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public GregorDongle_0x4ec0_ModelUserControl(IAFXModelPlugin plugin, int instance, GregorDongle_0x4ec0_Assets assets)
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			localeHelper.Initialize();
			((FrameworkElement)this).DataContext = this;
			_currentViewType = (ViewType)128;
			_plugin = plugin;
			_instance = instance;
			_iMessaging = (IMessagingInternal)_plugin.LoadMessaging(_instance);
			_iSettings = (ISettingsInternal)_plugin.LoadSettings(_instance);
			_assets = assets;
			_skuColor = MOUSE_SKUCOLOR.Dark_Gray;
			_interfaceId = 1;
			_settingUserControl = (MouseSettingsUserControl)(object)((ISettings)_iSettings).View;
			_settingUserControl.PropertyChanged += OnSettingsPropertyChanged;
			_iMessaging.MessageRecivedEvent += OnMessageRecivedEvent;
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				UriBuilder uriBuilder = new UriBuilder(Assembly.GetExecutingAssembly().Location);
				this.canvasTools = new CanvasTools();
				string path = Uri.UnescapeDataString(uriBuilder.Path);
				Uri uri = new Uri("ms-appx:///" + Path.GetDirectoryName(path).Replace("\\", "/") + "/FX.Mouse/GregorDongle_0x4ec0/GregorDongle_0x4ec0_ModelUserControl.xaml");
				Application.LoadComponent((object)this, uri, (ComponentResourceLocation)1);
				_iMessaging.FireSendMessage("cmd:GetDeviceColor");
				LoadBatteryBluetoothPluginDetails();
				CanvasTools canvasTools = this.canvasTools;
				Canvas val = layoutKeys;
				canvasTools.UpdateLeftRightCalloutZonesVisibility((val != null) ? ((Panel)val).Children : null, _settingUserControl.IsSystemThemeEditing);
			}
		}

		private void LoadBatteryBluetoothPluginDetails()
		{
			if (_plugin is IBatteryBluetoothManager batteryBluetoothManager)
			{
				BatteryBluetoothHelper = new BatteryBluetoothHelper();
				BatteryBluetoothHelper.SetPluginBatteryDefaults(batteryBluetoothManager.BatteryBluetoothProperties, batteryBluetoothManager.BatteryLevelStates);
				BatteryBluetoothHelper.BatteryTextIconSizes = batteryBluetoothManager.BatteryTextIconSizes;
				BatteryBluetoothHelper.CurrentBatteryLevel = _settingUserControl.BatteryLevel;
				BatteryBluetoothHelper.IsBatteryCharging = _settingUserControl.IsBatteryCharging;
				BatteryBluetoothHelper.IsWirelessConnected = _settingUserControl.IsWireless;
			}
		}

		private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		public void SetView(ViewType viewType)
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("SetView Entered", "SetView", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\GregorDongle_0x4ec0\\GregorDongle_0x4ec0_ModelUserControl.xaml.cs", 139);
			}
			_currentViewType = viewType;
			BatteryBluetoothHelper.ViewType = viewType;
			canvasTools.ShowElementsInView(((Panel)layoutLEDs).Children, viewType);
			UpdateSkuColor();
			ShowHideSwapMessage(SwitchPrimaryButtons);
		}

		public ViewType ShowViewByLed(int led)
		{
			return (ViewType)1;
		}

		public void SetInterface(int interfaceId)
		{
			if (_interfaceId != interfaceId)
			{
				_interfaceId = interfaceId;
				ShowHideSwapMessage(SwitchPrimaryButtons, interfaceId);
				UpdateSkuColor();
			}
			BatteryBluetoothHelper.UpdateBatteryIconsVisibility();
		}

		private void ShowHideSwapMessage(bool switchButton, int interfaceId = 0)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between I4 and Unknown
			if (interfaceId == 2 && 1 == (int)_currentViewType)
			{
				if (switchButton)
				{
					((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)0;
				}
				else
				{
					((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
				}
				highLightPrimaryButton(_settingUserControl.SwitchButtons);
			}
			else
			{
				((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
			}
		}

		private void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		private bool SetProperty<T>(ref T originalValue, T newValue, [CallerMemberName] string propertyName = null)
		{
			if (object.Equals(originalValue, newValue))
			{
				return false;
			}
			originalValue = newValue;
			OnPropertyChanged(propertyName);
			return true;
		}

		private void highLightPrimaryButton(bool switchButton)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			if ((UserControl)(object)_settingUserControl == (UserControl)null)
			{
				return;
			}
			foreach (UIElement child in ((Panel)layoutKeys).Children)
			{
				if (!(child is Path))
				{
					continue;
				}
				Path val = (Path)child;
				if (val == (Path)null)
				{
					continue;
				}
				if (switchButton)
				{
					if (((FrameworkElement)val).Name.EndsWith("Key0002") || ((FrameworkElement)val).Name.EndsWith("Key00022"))
					{
						((UIElement)val).Opacity = 0.5;
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey002, (object)localeHelper.GetString("Left-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey002, (PlacementMode)2);
					}
					if (((FrameworkElement)val).Name.EndsWith("Key0001") || ((FrameworkElement)val).Name.EndsWith("Key00011"))
					{
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey001, (object)localeHelper.GetString("Right-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey001, (PlacementMode)2);
					}
				}
				else
				{
					if (((FrameworkElement)val).Name.EndsWith("Key0001") || ((FrameworkElement)val).Name.EndsWith("Key00011"))
					{
						((UIElement)val).Opacity = 0.5;
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey001, (object)localeHelper.GetString("Left-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey001, (PlacementMode)2);
					}
					if (((FrameworkElement)val).Name.EndsWith("Key0002") || ((FrameworkElement)val).Name.EndsWith("Key00022"))
					{
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey002, (object)localeHelper.GetString("Right-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey002, (PlacementMode)2);
					}
				}
			}
		}

		private void OnMessageRecivedEvent(object sender, string message)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			try
			{
				dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
				{
					ProcessMessage(message);
				}));
			}
			catch (Exception)
			{
			}
		}

		private void ProcessMessage(string message)
		{
			if (message != null && message.Contains("response:GetDeviceColor:"))
			{
				string[] array = message.Split(':');
				if (array.Length != 3)
				{
					return;
				}
				int num = Convert.ToInt32(array[2]);
				if (num != 255 && num != (int)_skuColor)
				{
					bool isSkuColorWhite = false;
					_skuColor = (MOUSE_SKUCOLOR)num;
					if (_skuColor == MOUSE_SKUCOLOR.White)
					{
						isSkuColorWhite = true;
					}
					UpdateSkuColor();
					_assets.UpdateThumb(isSkuColorWhite);
				}
			}
			else if (message != null && message.Contains("response:GetBatteryLevelStatus:"))
			{
				string[] array2 = message.Split(':');
				if (array2.Length == 3)
				{
					int currentBatteryLevel = Convert.ToInt32(array2[2]);
					BatteryBluetoothHelper.CurrentBatteryLevel = currentBatteryLevel;
				}
			}
			else if (message != null && message.Contains("event:SwitchButtons:"))
			{
				string[] array3 = message.Split(':');
				if (array3.Length == 3)
				{
					SwitchPrimaryButtons = Convert.ToBoolean(array3[2]);
					ShowHideSwapMessage(SwitchPrimaryButtons);
					highLightPrimaryButton(SwitchPrimaryButtons);
				}
			}
		}

		private void OnSettingsPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			switch (e.PropertyName)
			{
			case "BatteryLevel":
				BatteryBluetoothHelper.CurrentBatteryLevel = _settingUserControl.BatteryLevel;
				break;
			case "IsWireless":
				BatteryBluetoothHelper.IsWirelessConnected = _settingUserControl.IsWireless;
				if (BatteryBluetoothHelper.IsWirelessConnected)
				{
					BatteryBluetoothHelper.IsBatteryCharging = false;
					BatteryBluetoothHelper.IsBatteryQuickCharging = false;
				}
				break;
			case "IsBatteryCharging":
				BatteryBluetoothHelper.IsBatteryCharging = _settingUserControl.IsBatteryCharging;
				break;
			case "IsSystemThemeEditing":
			{
				CanvasTools canvasTools = this.canvasTools;
				Canvas val = layoutKeys;
				canvasTools.UpdateLeftRightCalloutZonesVisibility((val != null) ? ((Panel)val).Children : null, _settingUserControl.IsSystemThemeEditing);
				break;
			}
			}
		}

		private void UpdateSkuColor()
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Invalid comparison between Unknown and I4
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Invalid comparison between Unknown and I4
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Invalid comparison between Unknown and I4
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Invalid comparison between Unknown and I4
			if (_skuColor == MOUSE_SKUCOLOR.White)
			{
				if ((int)_currentViewType == 128)
				{
					((UIElement)background_Preview_White).Visibility = (Visibility)0;
					((UIElement)background_Preview).Visibility = (Visibility)1;
					((UIElement)background_Top_White).Visibility = (Visibility)1;
					((UIElement)background_Top).Visibility = (Visibility)1;
				}
				else if ((int)_currentViewType == 64)
				{
					((UIElement)background_Preview_White).Visibility = (Visibility)1;
					((UIElement)background_Preview).Visibility = (Visibility)1;
					((UIElement)background_Top_White).Visibility = (Visibility)0;
					((UIElement)background_Top).Visibility = (Visibility)1;
				}
				else
				{
					((UIElement)background_Preview_White).Visibility = (Visibility)1;
					((UIElement)background_Preview).Visibility = (Visibility)1;
					((UIElement)background_Top_White).Visibility = (Visibility)0;
					((UIElement)background_Top).Visibility = (Visibility)1;
				}
			}
			else if ((int)_currentViewType == 128)
			{
				((UIElement)background_Preview).Visibility = (Visibility)0;
				((UIElement)background_Preview_White).Visibility = (Visibility)1;
				((UIElement)background_Top_White).Visibility = (Visibility)1;
				((UIElement)background_Top).Visibility = (Visibility)1;
			}
			else if ((int)_currentViewType == 64)
			{
				((UIElement)background_Preview).Visibility = (Visibility)1;
				((UIElement)background_Preview_White).Visibility = (Visibility)1;
				((UIElement)background_Top).Visibility = (Visibility)0;
				((UIElement)background_Top_White).Visibility = (Visibility)1;
			}
			else
			{
				((UIElement)background_Preview).Visibility = (Visibility)1;
				((UIElement)background_Preview_White).Visibility = (Visibility)1;
				((UIElement)background_Top).Visibility = (Visibility)0;
				((UIElement)background_Top_White).Visibility = (Visibility)1;
			}
		}

		private void BatteryIndicators_PointerEntered(object sender, PointerRoutedEventArgs e)
		{
			BatteryBluetoothHelper.ToggleBatteryVisibilityIconOnDashboardView(isHovering: true);
		}

		private void BatteryIndicators_PointerExited(object sender, PointerRoutedEventArgs e)
		{
			BatteryBluetoothHelper.ToggleBatteryVisibilityIconOnDashboardView();
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("ms-appx:///FX.Mouse/GregorDongle_0x4ec0/GregorDongle_0x4ec0_ModelUserControl.xaml");
				Application.LoadComponent((object)this, uri, (ComponentResourceLocation)1);
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void Connect(int connectionId, object target)
		{
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Expected Obj, but got Unknown
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				ModelUserControl = CastExtensions.As<UserControl>(target);
				break;
			case 2:
				UserControlMainGrid = CastExtensions.As<Grid>(target);
				((UIElement)UserControlMainGrid).PointerEntered += BatteryIndicators_PointerEntered;
				((UIElement)UserControlMainGrid).PointerExited += BatteryIndicators_PointerExited;
				break;
			case 3:
				BatteryStatusInformation = CastExtensions.As<Grid>(target);
				break;
			case 4:
				CriticalBatteryIconHoverImagePreview = CastExtensions.As<Grid>(target);
				break;
			case 5:
				CriticalBatteryIconHoverText = CastExtensions.As<TextBlock>(target);
				break;
			case 6:
				CriticalBatteryHoverImage = CastExtensions.As<Path>(target);
				break;
			case 7:
				layout = CastExtensions.As<Canvas>(target);
				break;
			case 8:
				layout_Highlight_DashboardPreview = CastExtensions.As<Canvas>(target);
				break;
			case 9:
				layout_Highlight_Preview = CastExtensions.As<Canvas>(target);
				break;
			case 10:
				Highlight_Preview = CastExtensions.As<Path>(target);
				break;
			case 11:
				Highlight_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 12:
				background = CastExtensions.As<Canvas>(target);
				break;
			case 13:
				layoutLEDs = CastExtensions.As<Canvas>(target);
				break;
			case 14:
				layoutKeys = CastExtensions.As<Canvas>(target);
				break;
			case 15:
				buttonMaskKey0005 = CastExtensions.As<Path>(target);
				break;
			case 16:
				buttonMaskKey0004 = CastExtensions.As<Path>(target);
				break;
			case 17:
				buttonMaskKey0001 = CastExtensions.As<Path>(target);
				break;
			case 18:
				buttonMaskKey00011 = CastExtensions.As<Path>(target);
				break;
			case 19:
				buttonMaskKey0002 = CastExtensions.As<Path>(target);
				break;
			case 20:
				buttonMaskKey00022 = CastExtensions.As<Path>(target);
				break;
			case 21:
				buttonMaskKey0003 = CastExtensions.As<Path>(target);
				break;
			case 22:
				buttonMaskKey0010 = CastExtensions.As<Path>(target);
				break;
			case 23:
				buttonMaskKey0009 = CastExtensions.As<Path>(target);
				break;
			case 24:
				key005 = CastExtensions.As<Path>(target);
				break;
			case 25:
				key004 = CastExtensions.As<Path>(target);
				break;
			case 26:
				key001 = CastExtensions.As<Path>(target);
				break;
			case 27:
				key002 = CastExtensions.As<Path>(target);
				break;
			case 28:
				key003 = CastExtensions.As<Path>(target);
				break;
			case 29:
				key010 = CastExtensions.As<Path>(target);
				break;
			case 30:
				key009 = CastExtensions.As<Path>(target);
				break;
			case 31:
				maskKey005 = CastExtensions.As<Path>(target);
				break;
			case 32:
				maskKey004 = CastExtensions.As<Path>(target);
				break;
			case 33:
				maskKey001 = CastExtensions.As<Path>(target);
				break;
			case 34:
				maskKey002 = CastExtensions.As<Path>(target);
				break;
			case 35:
				maskKey003 = CastExtensions.As<Path>(target);
				break;
			case 36:
				maskKey010 = CastExtensions.As<Path>(target);
				break;
			case 37:
				maskKey009 = CastExtensions.As<Path>(target);
				break;
			case 38:
				led001_Top = CastExtensions.As<Path>(target);
				break;
			case 39:
				maskLed001_Top = CastExtensions.As<Path>(target);
				break;
			case 40:
				led001_Preview = CastExtensions.As<Path>(target);
				break;
			case 41:
				maskLed001_Preview = CastExtensions.As<Path>(target);
				break;
			case 42:
				led001_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 43:
				maskLed001_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 44:
				background_Preview = CastExtensions.As<Image>(target);
				break;
			case 45:
				background_Preview_White = CastExtensions.As<Image>(target);
				break;
			case 46:
				background_Top = CastExtensions.As<Image>(target);
				break;
			case 47:
				background_Top_White = CastExtensions.As<Image>(target);
				break;
			case 48:
				textSwitchPrimaryButtons = CastExtensions.As<TextBox>(target);
				break;
			case 49:
				GrdBatteryStatus = CastExtensions.As<Grid>(target);
				break;
			case 50:
				WireAndWirelessBatteryIconsPreview = CastExtensions.As<Grid>(target);
				break;
			case 51:
				FullBattery = CastExtensions.As<Path>(target);
				break;
			case 52:
				BatteryLevelFive = CastExtensions.As<Path>(target);
				break;
			case 53:
				BatteryLevelFour = CastExtensions.As<Path>(target);
				break;
			case 54:
				BatteryLevelThree = CastExtensions.As<Path>(target);
				break;
			case 55:
				BatteryLevelTwo = CastExtensions.As<Path>(target);
				break;
			case 56:
				BatteryLevelOne = CastExtensions.As<Path>(target);
				break;
			case 57:
				LowBatteryLevel = CastExtensions.As<Path>(target);
				break;
			case 58:
				CriticalBatteryLevel = CastExtensions.As<Path>(target);
				break;
			case 59:
				batteryChargingIndicator = CastExtensions.As<Path>(target);
				break;
			case 60:
				UsbConnectionIcon = CastExtensions.As<Path>(target);
				break;
			case 61:
				DongleConnectionText = CastExtensions.As<TextBlock>(target);
				break;
			case 62:
				PipeSymbol = CastExtensions.As<TextBlock>(target);
				break;
			case 63:
				BatteryStatusText = CastExtensions.As<TextBlock>(target);
				break;
			}
			_contentLoaded = true;
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}
	}
	public class GregorDongle_0x4ec0_Plugin : IAFXModelPlugin2, IAFXModelPlugin, IAFXModelActionReporter, IAFXModelPluginFirmwareNotifier, IAFXModelNotifier, IAFXModelPluginBatteryNotifier, IAFXModelNotifierInternal, IBatteryBluetoothManager
	{
		[CompilerGenerated]
		private OnActionRequired m_ActionRequired;

		[CompilerGenerated]
		private OnReportProgress m_ActionProgress;

		[CompilerGenerated]
		private OnActionCompleted m_ActionCompleted;

		private IDictionary<int, ISettings> _iSettings;

		private IDictionary<int, IMessaging> _iMessagings;

		private bool _isSystemThemeEditing;

		private GregorDongle_0x4ec0_Assets _assets;

		public string Model
		{
			get
			{
				return "0x4ec0_GregorDongle";
			}
			set
			{
			}
		}

		public string MarketingModel
		{
			get
			{
				return "Alienware 610M";
			}
			set
			{
			}
		}

		public BatteryBluetoothProperties BatteryBluetoothProperties { get; }

		public Dictionary<BatteryLevelState, int> BatteryLevelStates { get; }

		public Dictionary<ViewType, BatteryTextIconSizeMargin> BatteryTextIconSizes { get; }

		public event OnActionRequired ActionRequired
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionRequired val = this.m_ActionRequired;
				OnActionRequired val2;
				do
				{
					val2 = val;
					OnActionRequired value2 = (OnActionRequired)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionRequired, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionRequired val = this.m_ActionRequired;
				OnActionRequired val2;
				do
				{
					val2 = val;
					OnActionRequired value2 = (OnActionRequired)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionRequired, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnReportProgress ActionProgress
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnReportProgress val = this.m_ActionProgress;
				OnReportProgress val2;
				do
				{
					val2 = val;
					OnReportProgress value2 = (OnReportProgress)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionProgress, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnReportProgress val = this.m_ActionProgress;
				OnReportProgress val2;
				do
				{
					val2 = val;
					OnReportProgress value2 = (OnReportProgress)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionProgress, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnActionCompleted ActionCompleted
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionCompleted val = this.m_ActionCompleted;
				OnActionCompleted val2;
				do
				{
					val2 = val;
					OnActionCompleted value2 = (OnActionCompleted)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionCompleted, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionCompleted val = this.m_ActionCompleted;
				OnActionCompleted val2;
				do
				{
					val2 = val;
					OnActionCompleted value2 = (OnActionCompleted)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionCompleted, value2, val2);
				}
				while (val != val2);
			}
		}

		public GregorDongle_0x4ec0_Plugin()
		{
			_iSettings = new Dictionary<int, ISettings>();
			_iMessagings = new Dictionary<int, IMessaging>();
			_isSystemThemeEditing = true;
			_assets = null;
			BatteryBluetoothProperties = new BatteryBluetoothProperties(isBluetoothSupported: false, isBatteryInfoBTModeSupported: false, isBatterySaverModeSupported: false, isBatteryChargingSupported: true, isBatteryQuickChargingSupported: false, 0);
			BatteryLevelStates = new Dictionary<BatteryLevelState, int>();
			BatteryTextIconSizes = new Dictionary<ViewType, BatteryTextIconSizeMargin>();
			InitializeBatteryBluetoothManagerProperties();
		}

		public IAssets LoadAssets(int instance)
		{
			if (_assets == null)
			{
				_assets = new GregorDongle_0x4ec0_Assets((IAFXModelPlugin)(object)this, instance);
			}
			return (IAssets)(object)_assets;
		}

		public ISettings LoadSettings(int instance)
		{
			if (!_iSettings.ContainsKey(instance))
			{
				ISettings val = (ISettings)(object)new GregorDongle_0x4ec0_Settings((IAFXModelPlugin)(object)this, instance);
				_iSettings.Add(instance, val);
				val.View = (UserControl)(object)new MouseSettingsUserControl((IAFXModelPlugin)(object)this, instance, _isSystemThemeEditing);
				return val;
			}
			_iSettings.TryGetValue(instance, out var value);
			return value;
		}

		public IMessaging LoadMessaging(int instance)
		{
			if (!_iMessagings.ContainsKey(instance))
			{
				IMessaging val = (IMessaging)(object)new GregorDongle_0x4ec0_Messaging((IAFXModelPlugin)(object)this, instance);
				_iMessagings.Add(instance, val);
				return val;
			}
			_iMessagings.TryGetValue(instance, out var value);
			return value;
		}

		public void ReportThemeChanged(int instance, bool isSystemTheme)
		{
			if (_isSystemThemeEditing != isSystemTheme)
			{
				_isSystemThemeEditing = isSystemTheme;
				if (_iSettings.ContainsKey(instance))
				{
					((MouseSettingsUserControl)(object)_iSettings[instance].View).ReportThemeChanged(_isSystemThemeEditing);
				}
			}
		}

		public void ReportAction(int instance, int action)
		{
			if (_iSettings.ContainsKey(instance))
			{
				((MouseSettingsUserControl)(object)_iSettings[instance].View).ReportAction(action);
			}
		}

		public string GetCurrentFirmwareVersion(int instance)
		{
			if (_iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)_iSettings[instance].View).CurrentFirmwareVersion;
			}
			return "";
		}

		public string GetNewFirmwareVersion(int instance)
		{
			if (_iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)_iSettings[instance].View).NewFirmwareVersion;
			}
			return "";
		}

		public int GetBatteryLevel(int instance)
		{
			if (_iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)_iSettings[instance].View).BatteryLevel;
			}
			return 100;
		}

		public BatteryStates GetBatteryState(int instance)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (_iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)_iSettings[instance].View).BatteryState;
			}
			return (BatteryStates)0;
		}

		public bool IsBatteryRechargeable(int instance)
		{
			return true;
		}

		public void FireActionRequired(int instance, int actionType)
		{
			OnActionRequired val = this.m_ActionRequired;
			if (val != null)
			{
				val.Invoke((object)this, instance, actionType);
			}
		}

		public void FireActionProgress(int instance, int actionType, int progress)
		{
			this.m_ActionProgress.Invoke((object)this, instance, actionType, progress);
		}

		public void FireActionCompleted(int instance, int actionType)
		{
			this.m_ActionCompleted.Invoke((object)this, instance, actionType);
		}

		private void InitializeBatteryBluetoothManagerProperties()
		{
			//IL_0474: Unknown result type (might be due to invalid IL or missing references)
			//IL_053a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Invalid comparison between Unknown and I4
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Invalid comparison between Unknown and I4
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Invalid comparison between Unknown and I4
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			foreach (object value in Enum.GetValues(typeof(BatteryLevelState)))
			{
				if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_ONE)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 40;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_TWO)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 60;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_THREE)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 80;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_FOUR)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 90;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_FIVE)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 99;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_FULL)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 100;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LOW)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 20;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_CRITICALLY_LOW)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 3;
				}
				else
				{
					BatteryLevelStates[(BatteryLevelState)value] = 0;
				}
			}
			foreach (object value2 in Enum.GetValues(typeof(ViewType)))
			{
				if (value2 is ViewType val)
				{
					if ((int)val == 1)
					{
						BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
						{
							TextFontSize = Convert.ToDouble("20"),
							BatteryIconHeight = 18.0,
							BatteryIconWidth = 40.0,
							BluetoothIconHeight = 0.0,
							BluetoothIconWidth = 0.0,
							BatterySaverIconHeight = 13.0,
							BatterySaverIconWidth = 31.0,
							BatteryCriticalHoveroverFontSize = 30.0,
							BatteryCriticalHoveroverHeight = 27.9,
							BatteryCriticalHoveroverWidth = 49.95,
							Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
							BatteryDetailsHeight = 50.0
						};
						continue;
					}
					if ((int)val == 64)
					{
						BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
						{
							TextFontSize = Convert.ToDouble("11"),
							BatteryIconHeight = 9.9,
							BatteryIconWidth = 22.0,
							BluetoothIconHeight = 0.0,
							BluetoothIconWidth = 0.0,
							BatterySaverIconHeight = 7.15,
							BatterySaverIconWidth = 17.05,
							BatteryCriticalHoveroverFontSize = 20.0,
							BatteryCriticalHoveroverHeight = 20.46,
							BatteryCriticalHoveroverWidth = 36.63,
							Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
							BatteryDetailsHeight = 30.0
						};
						continue;
					}
					if ((int)val == 128)
					{
						BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
						{
							TextFontSize = Convert.ToDouble("15"),
							BatteryIconHeight = 13.5,
							BatteryIconWidth = 30.0,
							BluetoothIconHeight = 0.0,
							BluetoothIconWidth = 0.0,
							BatterySaverIconHeight = 9.75,
							BatterySaverIconWidth = 23.25,
							BatteryCriticalHoveroverFontSize = 30.0,
							BatteryCriticalHoveroverHeight = 27.2,
							BatteryCriticalHoveroverWidth = 56.6,
							Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
							BatteryDetailsHeight = 40.0
						};
						continue;
					}
				}
				BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
				{
					TextFontSize = Convert.ToDouble("20"),
					BatteryIconHeight = 18.0,
					BatteryIconWidth = 40.0,
					BluetoothIconHeight = 0.0,
					BluetoothIconWidth = 0.0,
					BatterySaverIconHeight = 13.0,
					BatterySaverIconWidth = 31.0,
					BatteryCriticalHoveroverFontSize = 30.0,
					BatteryCriticalHoveroverHeight = 27.2,
					BatteryCriticalHoveroverWidth = 56.6,
					Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
					BatteryDetailsHeight = 30.0
				};
			}
		}
	}
}
namespace FX.Mouse.GregorDongle_0x4ec0.Classes
{
	public class GregorDongle_0x4ec0_Assets : IAssets3, IAssets2, IAssets
	{
		[CompilerGenerated]
		private OnThumbnailChanged m_ThumbnailChanged;

		[CompilerGenerated]
		private OnViewChangeRequested m_ViewChangeRequested;

		private IAFXModelPlugin Plugin;

		private bool _isSkuColorWhite;

		public int Instance { get; set; }

		public event OnThumbnailChanged ThumbnailChanged
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnThumbnailChanged val = this.m_ThumbnailChanged;
				OnThumbnailChanged val2;
				do
				{
					val2 = val;
					OnThumbnailChanged value2 = (OnThumbnailChanged)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ThumbnailChanged, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnThumbnailChanged val = this.m_ThumbnailChanged;
				OnThumbnailChanged val2;
				do
				{
					val2 = val;
					OnThumbnailChanged value2 = (OnThumbnailChanged)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ThumbnailChanged, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnViewChangeRequested ViewChangeRequested
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnViewChangeRequested val = this.m_ViewChangeRequested;
				OnViewChangeRequested val2;
				do
				{
					val2 = val;
					OnViewChangeRequested value2 = (OnViewChangeRequested)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ViewChangeRequested, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnViewChangeRequested val = this.m_ViewChangeRequested;
				OnViewChangeRequested val2;
				do
				{
					val2 = val;
					OnViewChangeRequested value2 = (OnViewChangeRequested)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ViewChangeRequested, value2, val2);
				}
				while (val != val2);
			}
		}

		public GregorDongle_0x4ec0_Assets(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
			_isSkuColorWhite = false;
		}

		public UserControl LoadModelUserControl(KeyboardLayout keybdLayout)
		{
			return (UserControl)(object)new GregorDongle_0x4ec0_ModelUserControl(Plugin, Instance, this);
		}

		public ViewType GetSupportedViewTypes()
		{
			return (ViewType)193;
		}

		public Image GetViewThumb(ViewType viewType)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Invalid comparison between Unknown and I4
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected Obj, but got Unknown
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Expected Obj, but got Unknown
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected Obj, but got Unknown
			string path = Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().Location).Path);
			string text;
			if ((int)viewType != 1 && (int)viewType != 4 && (int)viewType != 64)
			{
				text = null;
			}
			else
			{
				text = (_isSkuColorWhite ? ("ms-appx:///" + Path.GetDirectoryName(path).Replace("\\", "/") + "/FX.Mouse/GregorDongle_0x4ec0/Assets/top_thumb.png") : ("ms-appx:///" + Path.GetDirectoryName(path).Replace("\\", "/") + "/FX.Mouse/GregorDongle_0x4ec0/Assets/top_white_thumb.png"));
			}
			if (text != null)
			{
				BitmapImage source = new BitmapImage(new Uri(text));
				return new Image
				{
					Source = (ImageSource)(object)source
				};
			}
			return new Image();
		}

		public void UpdateThumb(bool isSkuColorWhite)
		{
			if (_isSkuColorWhite != isSkuColorWhite)
			{
				_isSkuColorWhite = isSkuColorWhite;
				this.m_ThumbnailChanged.Invoke((object)this);
			}
		}

		public void UpdateView(ViewType viewType)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			this.m_ViewChangeRequested.Invoke((object)this, viewType);
		}
	}
	public class GregorDongle_0x4ec0_Messaging : IMessagingInternal, IMessaging
	{
		[CompilerGenerated]
		private OnSendMessage m_SendMessage;

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		public int Instance { get; set; }

		public IAFXModelPlugin Plugin { get; set; }

		public event OnSendMessage SendMessage
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSendMessage val = this.m_SendMessage;
				OnSendMessage val2;
				do
				{
					val2 = val;
					OnSendMessage value2 = (OnSendMessage)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SendMessage, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSendMessage val = this.m_SendMessage;
				OnSendMessage val2;
				do
				{
					val2 = val;
					OnSendMessage value2 = (OnSendMessage)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SendMessage, value2, val2);
				}
				while (val != val2);
			}
		}

		public event MessageRecivedEventHandler MessageRecivedEvent;

		public GregorDongle_0x4ec0_Messaging(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public void MessageRecived(string message)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			try
			{
				dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
				{
					MessageRecivedEvent(this, message);
				}));
			}
			catch (Exception)
			{
			}
		}

		public void FireSendMessage(string message)
		{
			this.m_SendMessage.Invoke((object)this, message);
		}
	}
	public class GregorDongle_0x4ec0_Settings : ISettingsInternal, ISettings
	{
		[CompilerGenerated]
		private OnSettingChanged m_SettingChanged;

		public IAFXModelPlugin Plugin { get; set; }

		public UserControl View { get; set; }

		public int Instance { get; set; }

		public event OnSettingChanged SettingChanged
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSettingChanged val = this.m_SettingChanged;
				OnSettingChanged val2;
				do
				{
					val2 = val;
					OnSettingChanged value2 = (OnSettingChanged)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SettingChanged, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSettingChanged val = this.m_SettingChanged;
				OnSettingChanged val2;
				do
				{
					val2 = val;
					OnSettingChanged value2 = (OnSettingChanged)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SettingChanged, value2, val2);
				}
				while (val != val2);
			}
		}

		public GregorDongle_0x4ec0_Settings(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public void LoadDefaults()
		{
			((MouseSettingsUserControl)(object)View).LoadDefaults();
		}

		public void SetSettings(IDictionary<string, string> settings)
		{
			((MouseSettingsUserControl)(object)View).SetSettings(settings);
		}

		public IDictionary<string, string> GetSettings()
		{
			return ((MouseSettingsUserControl)(object)View).GetSettings();
		}

		public void FireSettingChanged(IDictionary<string, string> settings)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			SettingsChangedEventArgs e = new SettingsChangedEventArgs
			{
				Settings = settings
			};
			OnSettingChanged val = this.m_SettingChanged;
			if (val != null)
			{
				val.Invoke((object)this, e);
			}
		}
	}
}
namespace FX.Mouse.AW720M_0x3029
{
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
	[WinRTExposedType(typeof(FX_Mouse_AW620M_0x302D_AW620M_0x302D_ModelUserControlWinRTTypeDetails))]
	public sealed class AW720M_0x3029_ModelUserControl : UserControl, IAFXModelUserControlV2, IAFXModelUserControl, INotifyPropertyChanged, IComponentConnector
	{
		private LocaleHelper localeHelper = LocaleHelper.Instance;

		private CanvasTools canvasTools;

		private ViewType _currentViewType;

		private IAFXModelPlugin _plugin;

		private readonly IBatteryBluetoothManager _batteryBluetoothManager;

		private int _instance;

		private IMessagingInternal _iMessaging;

		private ISettingsInternal _iSettings;

		private AW720M_0x3029_Assets _assets;

		private MOUSE_SKUCOLOR _skuColor;

		private int _interfaceId;

		private MouseSettingsUserControl _settingUserControl;

		private bool _isConnectionModeBluetooth;

		private static string codeBaseLocation = Assembly.GetExecutingAssembly().Location;

		private static UriBuilder codeBaseUri = new UriBuilder(codeBaseLocation);

		private string unescapeDataAssemblyPath = Uri.UnescapeDataString(codeBaseUri.Path);

		private bool switchPrimaryButtons;

		private string _batteryStatusFontSize;

		private IBatteryBluetoothHelper batteryBluetoothHelper;

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private UserControl ModelUserControl;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid batterystatus;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid CriticalBatteryIconHoverImagePreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock CriticalBatteryIconHoverText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path CriticalBatteryHoverImage;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout_Highlight_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout_Highlight_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path Highlight_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path Highlight_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas background;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layoutLEDs;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layoutKeys;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key006;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key007;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey006;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey007;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey00011;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey00022;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0006;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0007;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_White_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_White_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid background_Grey;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path background_Grey_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path background_Grey_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBox textSwitchPrimaryButtons;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid GrdBatteryStatus;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid WireAndWirelessBatteryIconsPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path FullBattery;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelFive;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelFour;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelThree;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelTwo;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelOne;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path LowBatteryLevel;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path CriticalBatteryLevel;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path batteryChargingIndicator;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path batteryChargingIndicatorQC;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path bluetoothIndicatorIcon;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path UsbConnectionIcon;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock DongleConnectionText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock PipeSymbol;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock batteryPreviewIndicatorText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private bool _contentLoaded;

		public bool SwitchPrimaryButtons
		{
			get
			{
				return _settingUserControl.SwitchButtons;
			}
			set
			{
				if (switchPrimaryButtons != value)
				{
					_settingUserControl.SwitchButtons = value;
					SetProperty(ref switchPrimaryButtons, value, "SwitchPrimaryButtons");
					highLightPrimaryButton(value);
				}
			}
		}

		public string BatteryStatusFontSize
		{
			get
			{
				return _batteryStatusFontSize;
			}
			set
			{
				_batteryStatusFontSize = value;
				NotifyPropertyChanged("BatteryStatusFontSize");
			}
		}

		public IBatteryBluetoothHelper BatteryBluetoothHelper
		{
			get
			{
				return batteryBluetoothHelper;
			}
			set
			{
				batteryBluetoothHelper = value;
				NotifyPropertyChanged("BatteryBluetoothHelper");
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public AW720M_0x3029_ModelUserControl(IAFXModelPlugin plugin, int instance, AW720M_0x3029_Assets assets)
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Expected Obj, but got Unknown
			((FrameworkElement)this).DataContext = this;
			localeHelper.Initialize();
			_plugin = plugin;
			_batteryBluetoothManager = _plugin as IBatteryBluetoothManager;
			_instance = instance;
			_iMessaging = (IMessagingInternal)_plugin.LoadMessaging(_instance);
			_iSettings = (ISettingsInternal)_plugin.LoadSettings(_instance);
			_assets = assets;
			_skuColor = MOUSE_SKUCOLOR.Dark_Gray;
			_currentViewType = (ViewType)128;
			_interfaceId = 1;
			_settingUserControl = (MouseSettingsUserControl)(object)((ISettings)_iSettings).View;
			_isConnectionModeBluetooth = false;
			_settingUserControl.PropertyChanged += OnSettingsPropertyChanged;
			_iMessaging.MessageRecivedEvent += OnMessageRecivedEvent;
			this.canvasTools = new CanvasTools();
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri resourceUri = GetResourceUri("/FX.Mouse/AW720M_0x3029/AW720M_0x3029_ModelUserControl.xaml");
				Application.LoadComponent((object)this, resourceUri, (ComponentResourceLocation)1);
				_iMessaging.FireSendMessage("cmd:GetDeviceColor");
				_iMessaging.FireSendMessage("cmd:IsConnectionModeBluetooth");
				LoadBatteryBluetoothPluginDetails();
				ShowHideBluetoothIndicator();
				ToggleUIDisabling();
				CanvasTools canvasTools = this.canvasTools;
				Canvas val = layoutKeys;
				canvasTools.UpdateLeftRightCalloutZonesVisibility((val != null) ? ((Panel)val).Children : null, _settingUserControl.IsSystemThemeEditing);
				((DependencyObject)layoutKeys).RegisterPropertyChangedCallback(UIElement.VisibilityProperty, (DependencyPropertyChangedCallback)OnLayoutKeysVisibilityChanged);
			}
		}

		private Uri GetResourceUri(string relativePath)
		{
			return new Uri("ms-appx:///" + Path.GetDirectoryName(unescapeDataAssemblyPath).Replace("\\", "/") + relativePath);
		}

		public void SetView(ViewType viewType)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			_currentViewType = viewType;
			BatteryBluetoothHelper.ViewType = viewType;
			canvasTools.ShowElementsInView(((Panel)layoutLEDs).Children, viewType);
			UpdateSkuColor();
			ShowHideSwapMessage(SwitchPrimaryButtons);
			ShowHideBluetoothIndicator();
			ToggleUIDisabling();
		}

		public ViewType ShowViewByLed(int led)
		{
			return (ViewType)1;
		}

		public void SetInterface(int interfaceId)
		{
			if (_interfaceId != interfaceId)
			{
				_interfaceId = interfaceId;
				ShowHideSwapMessage(SwitchPrimaryButtons, interfaceId);
				UpdateSkuColor();
			}
			BatteryBluetoothHelper.UpdateBatteryIconsVisibility();
			ShowHideBluetoothIndicator();
			ToggleUIDisabling();
		}

		private void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		private bool SetProperty<T>(ref T originalValue, T newValue, [CallerMemberName] string propertyName = null)
		{
			if (object.Equals(originalValue, newValue))
			{
				return false;
			}
			originalValue = newValue;
			OnPropertyChanged(propertyName);
			return true;
		}

		private void ShowHideSwapMessage(bool switchButton, int interfaceId = 0)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between I4 and Unknown
			if (interfaceId == 2 && 1 == (int)_currentViewType)
			{
				if (switchButton)
				{
					((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)0;
				}
				else
				{
					((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
				}
				highLightPrimaryButton(_settingUserControl.SwitchButtons);
			}
			else
			{
				((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
			}
		}

		private void highLightPrimaryButton(bool switchButton)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			if ((UserControl)(object)_settingUserControl == (UserControl)null)
			{
				return;
			}
			foreach (UIElement child in ((Panel)layoutKeys).Children)
			{
				if (!(child is Path))
				{
					continue;
				}
				Path val = (Path)child;
				if (val == (Path)null)
				{
					continue;
				}
				if (switchButton)
				{
					if (((FrameworkElement)val).Name.EndsWith("Key0002") || ((FrameworkElement)val).Name.EndsWith("Key00022"))
					{
						((UIElement)val).Opacity = 0.5;
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey002, (object)localeHelper.GetString("Left-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey002, (PlacementMode)2);
					}
					if (((FrameworkElement)val).Name.EndsWith("Key0001") || ((FrameworkElement)val).Name.EndsWith("Key00011"))
					{
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey001, (object)localeHelper.GetString("Right-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey001, (PlacementMode)2);
					}
				}
				else
				{
					if (((FrameworkElement)val).Name.EndsWith("Key0001") || ((FrameworkElement)val).Name.EndsWith("Key00011"))
					{
						((UIElement)val).Opacity = 0.5;
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey001, (object)localeHelper.GetString("Left-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey001, (PlacementMode)2);
					}
					if (((FrameworkElement)val).Name.EndsWith("Key0002") || ((FrameworkElement)val).Name.EndsWith("Key00022"))
					{
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey002, (object)localeHelper.GetString("Right-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey002, (PlacementMode)2);
					}
				}
			}
		}

		private void OnMessageRecivedEvent(object sender, string message)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			try
			{
				dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
				{
					ProcessMessage(message);
				}));
			}
			catch (Exception)
			{
			}
		}

		private void ProcessMessage(string message)
		{
			if (message != null && message.Contains("response:GetDeviceColor:"))
			{
				string[] array = message.Split(':');
				if (array.Length != 3)
				{
					return;
				}
				int num = Convert.ToInt32(array[2]);
				if (num != 255 && num != (int)_skuColor)
				{
					bool isSkuColorWhite = false;
					_skuColor = (MOUSE_SKUCOLOR)num;
					if (_skuColor == MOUSE_SKUCOLOR.White)
					{
						isSkuColorWhite = true;
					}
					UpdateSkuColor();
					_assets.UpdateThumb(isSkuColorWhite);
				}
			}
			else if (message != null && message.Contains("response:GetBatteryLevelStatus:"))
			{
				string[] array2 = message.Split(':');
				if (array2.Length == 3)
				{
					int currentBatteryLevel = Convert.ToInt32(array2[2]);
					BatteryBluetoothHelper.CurrentBatteryLevel = currentBatteryLevel;
				}
			}
			else if (message != null && message.Contains("event:SwitchButtons:"))
			{
				string[] array3 = message.Split(':');
				if (array3.Length == 3)
				{
					SwitchPrimaryButtons = Convert.ToBoolean(array3[2]);
					ShowHideSwapMessage(SwitchPrimaryButtons);
					highLightPrimaryButton(SwitchPrimaryButtons);
				}
			}
			else if (message != null && message.Contains("response:IsConnectionModeBluetooth:"))
			{
				string[] array4 = message.Split(':');
				if (array4.Length == 3)
				{
					_isConnectionModeBluetooth = Convert.ToBoolean(array4[2]);
					BatteryBluetoothHelper.IsBluetoothConnected = _isConnectionModeBluetooth;
					ShowHideBluetoothIndicator();
					ToggleUIDisabling();
				}
			}
			else if (message.Contains("response:GetEnduranceModeStatus:"))
			{
				string[] array5 = message.Split(':');
				if (array5.Length == 3)
				{
					bool flag = Convert.ToBoolean(array5[2]);
					_settingUserControl.IsEnduranceModeON = flag;
					BatteryBluetoothHelper.IsBatterySaverModeOn = flag;
					_settingUserControl.EnableAutoEnduranceMode = Convert.ToBoolean(array5[2]);
				}
			}
		}

		private void OnSettingsPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			switch (e.PropertyName)
			{
			case "BatteryLevel":
				BatteryBluetoothHelper.CurrentBatteryLevel = _settingUserControl.BatteryLevel;
				break;
			case "IsWireless":
				BatteryBluetoothHelper.IsWirelessConnected = _settingUserControl.IsWireless;
				if (BatteryBluetoothHelper.IsWirelessConnected)
				{
					BatteryBluetoothHelper.IsBatteryCharging = false;
					BatteryBluetoothHelper.IsBatteryQuickCharging = false;
				}
				break;
			case "IsBatteryCharging":
				BatteryBluetoothHelper.IsBatteryCharging = _settingUserControl.IsBatteryCharging;
				break;
			case "IsBatteryChargingQCMode":
				BatteryBluetoothHelper.IsBatteryQuickCharging = _settingUserControl.IsBatteryChargingQCMode;
				break;
			case "IsEnduranceModeON":
				BatteryBluetoothHelper.IsBatterySaverModeOn = _settingUserControl.IsEnduranceModeON;
				break;
			case "IsSystemThemeEditing":
			{
				CanvasTools canvasTools = this.canvasTools;
				Canvas val = layoutKeys;
				canvasTools.UpdateLeftRightCalloutZonesVisibility((val != null) ? ((Panel)val).Children : null, _settingUserControl.IsSystemThemeEditing);
				break;
			}
			}
		}

		public void UpdateSkuColor()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Invalid comparison between Unknown and I4
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if (_skuColor == MOUSE_SKUCOLOR.White)
			{
				if ((int)_currentViewType == 128)
				{
					((UIElement)background_White_Preview).Visibility = (Visibility)0;
					((UIElement)background_Preview).Visibility = (Visibility)1;
					((UIElement)background_Top).Visibility = (Visibility)1;
					((UIElement)background_White_Top).Visibility = (Visibility)1;
				}
				else
				{
					((UIElement)background_White_Top).Visibility = (Visibility)0;
					((UIElement)background_Top).Visibility = (Visibility)1;
					((UIElement)background_White_Preview).Visibility = (Visibility)1;
					((UIElement)background_Preview).Visibility = (Visibility)1;
				}
			}
			else if ((int)_currentViewType == 128)
			{
				((UIElement)background_Preview).Visibility = (Visibility)0;
				((UIElement)background_White_Preview).Visibility = (Visibility)1;
				((UIElement)background_Top).Visibility = (Visibility)1;
				((UIElement)background_White_Top).Visibility = (Visibility)1;
			}
			else
			{
				((UIElement)background_Top).Visibility = (Visibility)0;
				((UIElement)background_White_Top).Visibility = (Visibility)1;
				((UIElement)background_Preview).Visibility = (Visibility)1;
				((UIElement)background_White_Preview).Visibility = (Visibility)1;
			}
		}

		private void ShowHideBluetoothIndicator()
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Invalid comparison between Unknown and I4
			if (_isConnectionModeBluetooth)
			{
				if ((int)_currentViewType == 128)
				{
					((UIElement)background_Grey_Preview).Visibility = (Visibility)0;
					((UIElement)background_Grey_Top).Visibility = (Visibility)1;
				}
				else
				{
					((UIElement)background_Grey_Preview).Visibility = (Visibility)1;
					((UIElement)background_Grey_Top).Visibility = (Visibility)0;
				}
			}
			else
			{
				((UIElement)background_Grey_Preview).Visibility = (Visibility)1;
				((UIElement)background_Grey_Top).Visibility = (Visibility)1;
			}
		}

		private void OnLayoutKeysVisibilityChanged(DependencyObject sender, DependencyProperty dp)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if ((int)((UIElement)layoutKeys).Visibility == 0)
			{
				ToggleUIDisabling();
			}
		}

		private void ToggleUIDisabling()
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Invalid comparison between Unknown and I4
			if (_settingUserControl.IsWireless && _interfaceId == 2 && (int)_currentViewType == 1 && _isConnectionModeBluetooth)
			{
				((UIElement)background_Grey_Top).Visibility = (Visibility)0;
				((UIElement)layoutKeys).Visibility = (Visibility)1;
			}
		}

		private void NotifyPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		private void layout_PointerEntered(object sender, PointerRoutedEventArgs e)
		{
			BatteryBluetoothHelper.ToggleBatteryVisibilityIconOnDashboardView(isHovering: true);
		}

		private void layout_PointerExited(object sender, PointerRoutedEventArgs e)
		{
			BatteryBluetoothHelper.ToggleBatteryVisibilityIconOnDashboardView();
		}

		private void LoadBatteryBluetoothPluginDetails()
		{
			if (_batteryBluetoothManager != null)
			{
				BatteryBluetoothHelper = new BatteryBluetoothHelper();
				BatteryBluetoothHelper.SetPluginBatteryDefaults(_batteryBluetoothManager.BatteryBluetoothProperties, _batteryBluetoothManager.BatteryLevelStates);
				BatteryBluetoothHelper.BatteryTextIconSizes = _batteryBluetoothManager.BatteryTextIconSizes;
				BatteryBluetoothHelper.IsBluetoothConnected = _isConnectionModeBluetooth;
				BatteryBluetoothHelper.CurrentBatteryLevel = _settingUserControl.BatteryLevel;
				BatteryBluetoothHelper.IsBatterySaverModeOn = _settingUserControl.IsEnduranceModeON;
				BatteryBluetoothHelper.IsBatteryCharging = _settingUserControl.IsBatteryCharging;
				BatteryBluetoothHelper.IsBatteryQuickCharging = _settingUserControl.IsBatteryChargingQCMode;
				BatteryBluetoothHelper.IsWirelessConnected = _settingUserControl.IsWireless;
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("ms-appx:///FX.Mouse/AW720M_0x3029/AW720M_0x3029_ModelUserControl.xaml");
				Application.LoadComponent((object)this, uri, (ComponentResourceLocation)1);
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void Connect(int connectionId, object target)
		{
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Expected Obj, but got Unknown
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				ModelUserControl = CastExtensions.As<UserControl>(target);
				break;
			case 2:
			{
				Grid val = CastExtensions.As<Grid>(target);
				((UIElement)val).PointerEntered += layout_PointerEntered;
				((UIElement)val).PointerExited += layout_PointerExited;
				break;
			}
			case 3:
				batterystatus = CastExtensions.As<Grid>(target);
				break;
			case 4:
				CriticalBatteryIconHoverImagePreview = CastExtensions.As<Grid>(target);
				break;
			case 5:
				CriticalBatteryIconHoverText = CastExtensions.As<TextBlock>(target);
				break;
			case 6:
				CriticalBatteryHoverImage = CastExtensions.As<Path>(target);
				break;
			case 7:
				layout = CastExtensions.As<Canvas>(target);
				break;
			case 8:
				layout_Highlight_Preview = CastExtensions.As<Canvas>(target);
				break;
			case 9:
				layout_Highlight_DashboardPreview = CastExtensions.As<Canvas>(target);
				break;
			case 10:
				Highlight_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 11:
				Highlight_Preview = CastExtensions.As<Path>(target);
				break;
			case 12:
				background = CastExtensions.As<Canvas>(target);
				break;
			case 13:
				layoutLEDs = CastExtensions.As<Canvas>(target);
				break;
			case 14:
				layoutKeys = CastExtensions.As<Canvas>(target);
				break;
			case 15:
				key001 = CastExtensions.As<Path>(target);
				break;
			case 16:
				key002 = CastExtensions.As<Path>(target);
				break;
			case 17:
				key003 = CastExtensions.As<Path>(target);
				break;
			case 18:
				key004 = CastExtensions.As<Path>(target);
				break;
			case 19:
				key005 = CastExtensions.As<Path>(target);
				break;
			case 20:
				key006 = CastExtensions.As<Path>(target);
				break;
			case 21:
				key007 = CastExtensions.As<Path>(target);
				break;
			case 22:
				key009 = CastExtensions.As<Path>(target);
				break;
			case 23:
				maskKey001 = CastExtensions.As<Path>(target);
				break;
			case 24:
				maskKey002 = CastExtensions.As<Path>(target);
				break;
			case 25:
				maskKey003 = CastExtensions.As<Path>(target);
				break;
			case 26:
				maskKey004 = CastExtensions.As<Path>(target);
				break;
			case 27:
				maskKey005 = CastExtensions.As<Path>(target);
				break;
			case 28:
				maskKey006 = CastExtensions.As<Path>(target);
				break;
			case 29:
				maskKey007 = CastExtensions.As<Path>(target);
				break;
			case 30:
				maskKey009 = CastExtensions.As<Path>(target);
				break;
			case 31:
				buttonMaskKey0001 = CastExtensions.As<Path>(target);
				break;
			case 32:
				buttonMaskKey00011 = CastExtensions.As<Path>(target);
				break;
			case 33:
				buttonMaskKey0002 = CastExtensions.As<Path>(target);
				break;
			case 34:
				buttonMaskKey00022 = CastExtensions.As<Path>(target);
				break;
			case 35:
				buttonMaskKey0003 = CastExtensions.As<Path>(target);
				break;
			case 36:
				buttonMaskKey0004 = CastExtensions.As<Path>(target);
				break;
			case 37:
				buttonMaskKey0005 = CastExtensions.As<Path>(target);
				break;
			case 38:
				buttonMaskKey0006 = CastExtensions.As<Path>(target);
				break;
			case 39:
				buttonMaskKey0007 = CastExtensions.As<Path>(target);
				break;
			case 40:
				buttonMaskKey0009 = CastExtensions.As<Path>(target);
				break;
			case 41:
				led001_Top = CastExtensions.As<Path>(target);
				break;
			case 42:
				maskLed001_Top = CastExtensions.As<Path>(target);
				break;
			case 43:
				led001_Preview = CastExtensions.As<Path>(target);
				break;
			case 44:
				maskLed001_Preview = CastExtensions.As<Path>(target);
				break;
			case 45:
				led001_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 46:
				maskLed001_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 47:
				background_Preview = CastExtensions.As<Image>(target);
				break;
			case 48:
				background_White_Preview = CastExtensions.As<Image>(target);
				break;
			case 49:
				background_Top = CastExtensions.As<Image>(target);
				break;
			case 50:
				background_White_Top = CastExtensions.As<Image>(target);
				break;
			case 51:
				background_Grey = CastExtensions.As<Grid>(target);
				break;
			case 52:
				background_Grey_Top = CastExtensions.As<Path>(target);
				break;
			case 53:
				background_Grey_Preview = CastExtensions.As<Path>(target);
				break;
			case 54:
				textSwitchPrimaryButtons = CastExtensions.As<TextBox>(target);
				break;
			case 55:
				GrdBatteryStatus = CastExtensions.As<Grid>(target);
				break;
			case 56:
				WireAndWirelessBatteryIconsPreview = CastExtensions.As<Grid>(target);
				break;
			case 57:
				FullBattery = CastExtensions.As<Path>(target);
				break;
			case 58:
				BatteryLevelFive = CastExtensions.As<Path>(target);
				break;
			case 59:
				BatteryLevelFour = CastExtensions.As<Path>(target);
				break;
			case 60:
				BatteryLevelThree = CastExtensions.As<Path>(target);
				break;
			case 61:
				BatteryLevelTwo = CastExtensions.As<Path>(target);
				break;
			case 62:
				BatteryLevelOne = CastExtensions.As<Path>(target);
				break;
			case 63:
				LowBatteryLevel = CastExtensions.As<Path>(target);
				break;
			case 64:
				CriticalBatteryLevel = CastExtensions.As<Path>(target);
				break;
			case 65:
				batteryChargingIndicator = CastExtensions.As<Path>(target);
				break;
			case 66:
				batteryChargingIndicatorQC = CastExtensions.As<Path>(target);
				break;
			case 67:
				bluetoothIndicatorIcon = CastExtensions.As<Path>(target);
				break;
			case 68:
				UsbConnectionIcon = CastExtensions.As<Path>(target);
				break;
			case 69:
				DongleConnectionText = CastExtensions.As<TextBlock>(target);
				break;
			case 70:
				PipeSymbol = CastExtensions.As<TextBlock>(target);
				break;
			case 71:
				batteryPreviewIndicatorText = CastExtensions.As<TextBlock>(target);
				break;
			}
			_contentLoaded = true;
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}
	}
	public class AW720M_0x3029_Plugin : IAFXModelPlugin2, IAFXModelPlugin, IAFXModelActionReporter, IAFXModelPluginFirmwareNotifier, IAFXModelNotifier, IAFXModelPluginBatteryNotifier, IAFXModelNotifierInternal, IBatteryBluetoothManager
	{
		private IDictionary<int, ISettings> _iSettings;

		private IDictionary<int, IMessaging> _iMessagings;

		private bool _isSystemThemeEditing;

		private AW720M_0x3029_Assets _assets;

		[CompilerGenerated]
		private OnActionRequired m_ActionRequired;

		[CompilerGenerated]
		private OnReportProgress m_ActionProgress;

		[CompilerGenerated]
		private OnActionCompleted m_ActionCompleted;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public string Model
		{
			get
			{
				return "0x3029_AW720MDongle";
			}
			set
			{
			}
		}

		public string MarketingModel
		{
			get
			{
				return "Alienware 720M";
			}
			set
			{
			}
		}

		public BatteryBluetoothProperties BatteryBluetoothProperties { get; }

		public Dictionary<BatteryLevelState, int> BatteryLevelStates { get; }

		public Dictionary<ViewType, BatteryTextIconSizeMargin> BatteryTextIconSizes { get; }

		public event OnActionRequired ActionRequired
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionRequired val = this.m_ActionRequired;
				OnActionRequired val2;
				do
				{
					val2 = val;
					OnActionRequired value2 = (OnActionRequired)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionRequired, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionRequired val = this.m_ActionRequired;
				OnActionRequired val2;
				do
				{
					val2 = val;
					OnActionRequired value2 = (OnActionRequired)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionRequired, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnReportProgress ActionProgress
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnReportProgress val = this.m_ActionProgress;
				OnReportProgress val2;
				do
				{
					val2 = val;
					OnReportProgress value2 = (OnReportProgress)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionProgress, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnReportProgress val = this.m_ActionProgress;
				OnReportProgress val2;
				do
				{
					val2 = val;
					OnReportProgress value2 = (OnReportProgress)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionProgress, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnActionCompleted ActionCompleted
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionCompleted val = this.m_ActionCompleted;
				OnActionCompleted val2;
				do
				{
					val2 = val;
					OnActionCompleted value2 = (OnActionCompleted)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionCompleted, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionCompleted val = this.m_ActionCompleted;
				OnActionCompleted val2;
				do
				{
					val2 = val;
					OnActionCompleted value2 = (OnActionCompleted)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionCompleted, value2, val2);
				}
				while (val != val2);
			}
		}

		public AW720M_0x3029_Plugin()
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("AW720M_0x3029_Plugin Entered ", ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW720M_0x3029\\AW720M_0x3029_Plugin.cs", 41);
			}
			_iSettings = new Dictionary<int, ISettings>();
			_iMessagings = new Dictionary<int, IMessaging>();
			_isSystemThemeEditing = true;
			_assets = null;
			BatteryBluetoothProperties = new BatteryBluetoothProperties(isBluetoothSupported: true, isBatteryInfoBTModeSupported: true, isBatterySaverModeSupported: true, isBatteryChargingSupported: true, isBatteryQuickChargingSupported: true, 10);
			BatteryLevelStates = new Dictionary<BatteryLevelState, int>();
			BatteryTextIconSizes = new Dictionary<ViewType, BatteryTextIconSizeMargin>();
			InitializeBatteryBluetoothManagerProperties();
		}

		private void InitializeBatteryBluetoothManagerProperties()
		{
			//IL_0474: Unknown result type (might be due to invalid IL or missing references)
			//IL_053a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Invalid comparison between Unknown and I4
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Invalid comparison between Unknown and I4
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Invalid comparison between Unknown and I4
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			foreach (object value in Enum.GetValues(typeof(BatteryLevelState)))
			{
				if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_ONE)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 40;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_TWO)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 60;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_THREE)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 80;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_FOUR)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 90;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_FIVE)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 99;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_FULL)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 100;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LOW)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 20;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_CRITICALLY_LOW)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 3;
				}
				else
				{
					BatteryLevelStates[(BatteryLevelState)value] = 0;
				}
			}
			foreach (object value2 in Enum.GetValues(typeof(ViewType)))
			{
				if (value2 is ViewType val)
				{
					if ((int)val == 1)
					{
						BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
						{
							TextFontSize = Convert.ToDouble("20"),
							BatteryIconHeight = 18.0,
							BatteryIconWidth = 40.0,
							BluetoothIconHeight = 20.0,
							BluetoothIconWidth = 12.0,
							BatterySaverIconHeight = 13.0,
							BatterySaverIconWidth = 31.0,
							BatteryCriticalHoveroverFontSize = 30.0,
							BatteryCriticalHoveroverHeight = 27.9,
							BatteryCriticalHoveroverWidth = 49.95,
							Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
							BatteryDetailsHeight = 50.0
						};
						continue;
					}
					if ((int)val == 64)
					{
						BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
						{
							TextFontSize = Convert.ToDouble("11"),
							BatteryIconHeight = 9.9,
							BatteryIconWidth = 22.0,
							BluetoothIconHeight = 11.0,
							BluetoothIconWidth = 6.6,
							BatterySaverIconHeight = 7.15,
							BatterySaverIconWidth = 17.05,
							BatteryCriticalHoveroverFontSize = 20.0,
							BatteryCriticalHoveroverHeight = 20.46,
							BatteryCriticalHoveroverWidth = 36.63,
							Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
							BatteryDetailsHeight = 30.0
						};
						continue;
					}
					if ((int)val == 128)
					{
						BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
						{
							TextFontSize = Convert.ToDouble("15"),
							BatteryIconHeight = 13.5,
							BatteryIconWidth = 30.0,
							BluetoothIconHeight = 15.0,
							BluetoothIconWidth = 9.0,
							BatterySaverIconHeight = 9.75,
							BatterySaverIconWidth = 23.25,
							BatteryCriticalHoveroverFontSize = 20.0,
							BatteryCriticalHoveroverHeight = 37.2,
							BatteryCriticalHoveroverWidth = 66.6,
							Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
							BatteryDetailsHeight = 40.0
						};
						continue;
					}
				}
				BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
				{
					TextFontSize = Convert.ToDouble("20"),
					BatteryIconHeight = 18.0,
					BatteryIconWidth = 40.0,
					BluetoothIconHeight = 20.0,
					BluetoothIconWidth = 12.0,
					BatterySaverIconHeight = 13.0,
					BatterySaverIconWidth = 31.0,
					BatteryCriticalHoveroverFontSize = 30.0,
					BatteryCriticalHoveroverHeight = 20.46,
					BatteryCriticalHoveroverWidth = 36.63,
					Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
					BatteryDetailsHeight = 30.0
				};
			}
		}

		public IAssets LoadAssets(int instance)
		{
			if (_assets == null)
			{
				_assets = new AW720M_0x3029_Assets((IAFXModelPlugin)(object)this, instance);
			}
			return (IAssets)(object)_assets;
		}

		public ISettings LoadSettings(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("LoadSettings Entered - AW720M", "LoadSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW720M_0x3029\\AW720M_0x3029_Plugin.cs", 162);
			}
			if (!_iSettings.ContainsKey(instance))
			{
				ISettings val2 = (ISettings)(object)new AW720M_0x3029_Settings((IAFXModelPlugin)(object)this, instance);
				_iSettings.Add(instance, val2);
				val2.View = (UserControl)(object)new MouseSettingsUserControl((IAFXModelPlugin)(object)this, instance, _isSystemThemeEditing);
				return val2;
			}
			_iSettings.TryGetValue(instance, out var value);
			return value;
		}

		public IMessaging LoadMessaging(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("LoadMessaging Entered - AW720M", "LoadMessaging", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW720M_0x3029\\AW720M_0x3029_Plugin.cs", 179);
			}
			if (!_iMessagings.ContainsKey(instance))
			{
				IMessaging val2 = (IMessaging)(object)new AW720M_0x3029_Messaging((IAFXModelPlugin)(object)this, instance);
				_iMessagings.Add(instance, val2);
				return val2;
			}
			_iMessagings.TryGetValue(instance, out var value);
			return value;
		}

		public void ReportThemeChanged(int instance, bool isSystemTheme)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ReportThemeChanged Entered - AW720M", "ReportThemeChanged", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW720M_0x3029\\AW720M_0x3029_Plugin.cs", 195);
			}
			if (_isSystemThemeEditing != isSystemTheme)
			{
				_isSystemThemeEditing = isSystemTheme;
				if (_iSettings.ContainsKey(instance))
				{
					((MouseSettingsUserControl)(object)_iSettings[instance].View).ReportThemeChanged(_isSystemThemeEditing);
				}
			}
		}

		public void ReportAction(int instance, int action)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ReportAction Entered - AW720M", "ReportAction", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW720M_0x3029\\AW720M_0x3029_Plugin.cs", 210);
			}
			if (_iSettings.ContainsKey(instance))
			{
				((MouseSettingsUserControl)(object)_iSettings[instance].View).ReportAction(action);
			}
		}

		public string GetCurrentFirmwareVersion(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("GetCurrentFirmwareVersion Entered - AW720M", "GetCurrentFirmwareVersion", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW720M_0x3029\\AW720M_0x3029_Plugin.cs", 221);
			}
			if (_iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)_iSettings[instance].View).CurrentFirmwareVersion;
			}
			return "";
		}

		public string GetNewFirmwareVersion(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("GetNewFirmwareVersion Entered - AW720M", "GetNewFirmwareVersion", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW720M_0x3029\\AW720M_0x3029_Plugin.cs", 235);
			}
			if (_iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)_iSettings[instance].View).NewFirmwareVersion;
			}
			return "";
		}

		public int GetBatteryLevel(int instance)
		{
			if (_iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)_iSettings[instance].View).BatteryLevel;
			}
			return 100;
		}

		public BatteryStates GetBatteryState(int instance)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (_iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)_iSettings[instance].View).BatteryState;
			}
			return (BatteryStates)0;
		}

		public bool IsBatteryRechargeable(int instance)
		{
			return true;
		}

		public void FireActionRequired(int instance, int actionType)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionRequired Entered - AW720M", "FireActionRequired", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW720M_0x3029\\AW720M_0x3029_Plugin.cs", 280);
			}
			OnActionRequired val2 = this.m_ActionRequired;
			if (val2 != null)
			{
				val2.Invoke((object)this, instance, actionType);
			}
		}

		public void FireActionProgress(int instance, int actionType, int progress)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionProgress Entered - AW720M", "FireActionProgress", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW720M_0x3029\\AW720M_0x3029_Plugin.cs", 286);
			}
			OnReportProgress val2 = this.m_ActionProgress;
			if (val2 != null)
			{
				val2.Invoke((object)this, instance, actionType, progress);
			}
		}

		public void FireActionCompleted(int instance, int actionType)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionCompleted Entered - AW720M", "FireActionCompleted", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW720M_0x3029\\AW720M_0x3029_Plugin.cs", 292);
			}
			OnActionCompleted val2 = this.m_ActionCompleted;
			if (val2 != null)
			{
				val2.Invoke((object)this, instance, actionType);
			}
		}
	}
}
namespace FX.Mouse.AW720M_0x3029.Classes
{
	public sealed class AW720M_0x3029_Assets : IAssets3, IAssets2, IAssets
	{
		private bool _isSkuColorWhite;

		[CompilerGenerated]
		private OnViewChangeRequested m_ViewChangeRequested;

		[CompilerGenerated]
		private OnThumbnailChanged m_ThumbnailChanged;

		public IAFXModelPlugin Plugin { get; set; }

		public int Instance { get; set; }

		public event OnViewChangeRequested ViewChangeRequested
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnViewChangeRequested val = this.m_ViewChangeRequested;
				OnViewChangeRequested val2;
				do
				{
					val2 = val;
					OnViewChangeRequested value2 = (OnViewChangeRequested)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ViewChangeRequested, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnViewChangeRequested val = this.m_ViewChangeRequested;
				OnViewChangeRequested val2;
				do
				{
					val2 = val;
					OnViewChangeRequested value2 = (OnViewChangeRequested)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ViewChangeRequested, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnThumbnailChanged ThumbnailChanged
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnThumbnailChanged val = this.m_ThumbnailChanged;
				OnThumbnailChanged val2;
				do
				{
					val2 = val;
					OnThumbnailChanged value2 = (OnThumbnailChanged)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ThumbnailChanged, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnThumbnailChanged val = this.m_ThumbnailChanged;
				OnThumbnailChanged val2;
				do
				{
					val2 = val;
					OnThumbnailChanged value2 = (OnThumbnailChanged)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ThumbnailChanged, value2, val2);
				}
				while (val != val2);
			}
		}

		public AW720M_0x3029_Assets(IAFXModelPlugin plugin, int instance)
		{
			Plugin = plugin;
			Instance = instance;
			_isSkuColorWhite = false;
		}

		public UserControl LoadModelUserControl(KeyboardLayout keybdLayout)
		{
			return (UserControl)(object)new AW720M_0x3029_ModelUserControl(Plugin, Instance, this);
		}

		public ViewType GetSupportedViewTypes()
		{
			return (ViewType)193;
		}

		public Image GetViewThumb(ViewType viewType)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Invalid comparison between Unknown and I4
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected Obj, but got Unknown
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Expected Obj, but got Unknown
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected Obj, but got Unknown
			string path = Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().Location).Path);
			string text;
			if ((int)viewType != 1 && (int)viewType != 4 && (int)viewType != 64)
			{
				text = null;
			}
			else
			{
				text = (_isSkuColorWhite ? ("ms-appx:///" + Path.GetDirectoryName(path).Replace("\\", "/") + "/FX.Mouse/AW720M_0x3029/Assets/mouse_top_thumb.png") : ("ms-appx:///" + Path.GetDirectoryName(path).Replace("\\", "/") + "/FX.Mouse/AW720M_0x3029/Assets/mouse_top_white_thumb.png"));
			}
			if (text != null)
			{
				BitmapImage source = new BitmapImage(new Uri(text));
				return new Image
				{
					Source = (ImageSource)(object)source
				};
			}
			return new Image();
		}

		public void UpdateThumb(bool isSkuColorWhite)
		{
			if (_isSkuColorWhite != isSkuColorWhite)
			{
				_isSkuColorWhite = isSkuColorWhite;
				this.m_ThumbnailChanged.Invoke((object)this);
			}
		}

		public void UpdateView(ViewType viewType)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			this.m_ViewChangeRequested.Invoke((object)this, viewType);
		}
	}
	public sealed class AW720M_0x3029_Messaging : IMessagingInternal, IMessaging
	{
		[CompilerGenerated]
		private OnSendMessage m_SendMessage;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		public int Instance { get; set; }

		public IAFXModelPlugin Plugin { get; set; }

		public event OnSendMessage SendMessage
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSendMessage val = this.m_SendMessage;
				OnSendMessage val2;
				do
				{
					val2 = val;
					OnSendMessage value2 = (OnSendMessage)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SendMessage, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSendMessage val = this.m_SendMessage;
				OnSendMessage val2;
				do
				{
					val2 = val;
					OnSendMessage value2 = (OnSendMessage)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SendMessage, value2, val2);
				}
				while (val != val2);
			}
		}

		public event MessageRecivedEventHandler MessageRecivedEvent;

		public AW720M_0x3029_Messaging(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public void MessageRecived(string message)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			try
			{
				dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
				{
					MessageRecivedEvent(this, message);
				}));
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "MessageRecived", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW720M_0x3029\\Classes\\AW720M_0x3029_Messaging.cs", 42);
				}
			}
		}

		public void FireSendMessage(string message)
		{
			this.m_SendMessage.Invoke((object)this, message);
		}
	}
	public sealed class AW720M_0x3029_Settings : ISettingsInternal, ISettings
	{
		[CompilerGenerated]
		private OnSettingChanged m_SettingChanged;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public IAFXModelPlugin Plugin { get; set; }

		public UserControl View { get; set; }

		public int Instance { get; set; }

		public event OnSettingChanged SettingChanged
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSettingChanged val = this.m_SettingChanged;
				OnSettingChanged val2;
				do
				{
					val2 = val;
					OnSettingChanged value2 = (OnSettingChanged)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SettingChanged, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSettingChanged val = this.m_SettingChanged;
				OnSettingChanged val2;
				do
				{
					val2 = val;
					OnSettingChanged value2 = (OnSettingChanged)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SettingChanged, value2, val2);
				}
				while (val != val2);
			}
		}

		public AW720M_0x3029_Settings(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public void LoadDefaults()
		{
			((MouseSettingsUserControl)(object)View).LoadDefaults();
		}

		public void SetSettings(IDictionary<string, string> settings)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("SetSettings Entered - AW720M", "SetSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW720M_0x3029\\Classes\\AW720M_0x3029_Settings.cs", 36);
			}
			((MouseSettingsUserControl)(object)View).SetSettings(settings);
		}

		public IDictionary<string, string> GetSettings()
		{
			return ((MouseSettingsUserControl)(object)View).GetSettings();
		}

		public void FireSettingChanged(IDictionary<string, string> settings)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireSettingChanged Entered - AW720M", "FireSettingChanged", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW720M_0x3029\\Classes\\AW720M_0x3029_Settings.cs", 47);
			}
			SettingsChangedEventArgs e = new SettingsChangedEventArgs
			{
				Settings = settings
			};
			OnSettingChanged val2 = this.m_SettingChanged;
			if (val2 != null)
			{
				val2.Invoke((object)this, e);
			}
		}
	}
}
namespace FX.Mouse.AW620M_0x302D
{
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
	[WinRTExposedType(typeof(FX_Mouse_AW620M_0x302D_AW620M_0x302D_ModelUserControlWinRTTypeDetails))]
	public sealed class AW620M_0x302D_ModelUserControl : UserControl, IAFXModelUserControlV2, IAFXModelUserControl, INotifyPropertyChanged, IComponentConnector
	{
		private LocaleHelper localeHelper = LocaleHelper.Instance;

		private ViewType currentViewType;

		private CanvasTools canvasTools;

		private IAFXModelPlugin plugin;

		private int instance;

		private IMessagingInternal iMessaging;

		private ISettingsInternal iSettings;

		private AW620M_0x302D_Assets assets;

		private int interfaceId;

		private MouseSettingsUserControl settingUserControl;

		private MOUSE_SKUCOLOR skuColor;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private static string codeBaseLocation = Assembly.GetExecutingAssembly().Location;

		private static UriBuilder codeBaseUri = new UriBuilder(codeBaseLocation);

		private string unescapeDataAssemblyPath = Uri.UnescapeDataString(codeBaseUri.Path);

		private bool switchPrimaryButtons;

		private IBatteryBluetoothHelper batteryBluetoothHelper;

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private UserControl ModelUserControl;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid BatteryStatusInformation;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid CriticalBatteryIconHoverImagePreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock CriticalBatteryIconHoverText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path CriticalBatteryHoverImage;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas Canvas_image;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas call_out;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout_Highlight_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout_Highlight_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path Highlight_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path Highlight_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas TextBlock;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas TextBlock1;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas TextBlock2;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas background;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layoutLEDs;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layoutKeys;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key010;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey010;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey00011;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey00022;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0010;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led002_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed002_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led003_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed003_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led002_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed002_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led003_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed003_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led002_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed002_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led003_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed003_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Preview_White;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Top_White;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBox textSwitchPrimaryButtons;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid GrdBatteryStatus;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid WireAndWirelessBatteryIconsPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path FullBattery;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelFive;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelFour;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelThree;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelTwo;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path BatteryLevelOne;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path LowBatteryLevel;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path CriticalBatteryLevel;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path batteryChargingIndicator;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path UsbConnectionIcon;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock DongleConnectionText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock PipeSymbol;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock BatteryStatusText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private bool _contentLoaded;

		public bool SwitchPrimaryButtons
		{
			get
			{
				return settingUserControl.SwitchButtons;
			}
			set
			{
				if (switchPrimaryButtons != value)
				{
					settingUserControl.SwitchButtons = value;
					SetProperty(ref switchPrimaryButtons, value, "SwitchPrimaryButtons");
					highLightPrimaryButton(value);
				}
			}
		}

		public IBatteryBluetoothHelper BatteryBluetoothHelper
		{
			get
			{
				return batteryBluetoothHelper;
			}
			set
			{
				batteryBluetoothHelper = value;
				NotifyPropertyChanged("BatteryBluetoothHelper");
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public AW620M_0x302D_ModelUserControl(IAFXModelPlugin plugin, int instance, AW620M_0x302D_Assets _assets)
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("AW620M_0x302D_ModelUserControl Entered", ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW620M_0x302D\\AW620M_0x302D_ModelUserControl.xaml.cs", 50);
			}
			localeHelper.Initialize();
			((FrameworkElement)this).DataContext = this;
			currentViewType = (ViewType)128;
			this.plugin = plugin;
			this.instance = instance;
			iMessaging = (IMessagingInternal)plugin.LoadMessaging(instance);
			iSettings = (ISettingsInternal)plugin.LoadSettings(instance);
			assets = _assets;
			skuColor = MOUSE_SKUCOLOR.Dark_Gray;
			interfaceId = 1;
			settingUserControl = (MouseSettingsUserControl)(object)((ISettings)iSettings).View;
			this.canvasTools = new CanvasTools();
			settingUserControl.PropertyChanged += OnSettingsPropertyChanged;
			iMessaging.MessageRecivedEvent += OnMessageRecivedEvent;
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri resourceUri = GetResourceUri("/FX.Mouse/AW620M_0x302D/AW620M_0x302D_ModelUserControl.xaml");
				Application.LoadComponent((object)this, resourceUri, (ComponentResourceLocation)1);
				iMessaging.FireSendMessage("cmd:GetDeviceColor");
				LoadBatteryBluetoothPluginDetails();
				CanvasTools canvasTools = this.canvasTools;
				Canvas val2 = layoutKeys;
				canvasTools.UpdateLeftRightCalloutZonesVisibility((val2 != null) ? ((Panel)val2).Children : null, isSystemPreset: true);
			}
		}

		private void LoadBatteryBluetoothPluginDetails()
		{
			if (plugin is IBatteryBluetoothManager batteryBluetoothManager)
			{
				BatteryBluetoothHelper = new BatteryBluetoothHelper();
				BatteryBluetoothHelper.SetPluginBatteryDefaults(batteryBluetoothManager.BatteryBluetoothProperties, batteryBluetoothManager.BatteryLevelStates);
				BatteryBluetoothHelper.BatteryTextIconSizes = batteryBluetoothManager.BatteryTextIconSizes;
				BatteryBluetoothHelper.CurrentBatteryLevel = settingUserControl.BatteryLevel;
				BatteryBluetoothHelper.IsBatterySaverModeOn = settingUserControl.IsEnduranceModeON;
				BatteryBluetoothHelper.IsBatteryCharging = settingUserControl.IsBatteryCharging;
				BatteryBluetoothHelper.IsBatteryQuickCharging = settingUserControl.IsBatteryChargingQCMode;
				BatteryBluetoothHelper.IsWirelessConnected = settingUserControl.IsWireless;
			}
		}

		private void BatteryIndicators_PointerEntered(object sender, PointerRoutedEventArgs e)
		{
			BatteryBluetoothHelper.ToggleBatteryVisibilityIconOnDashboardView(isHovering: true);
		}

		private void BatteryIndicators_PointerExited(object sender, PointerRoutedEventArgs e)
		{
			BatteryBluetoothHelper.ToggleBatteryVisibilityIconOnDashboardView();
		}

		public void SetView(ViewType viewType)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Invalid comparison between Unknown and I4
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Invalid comparison between Unknown and I4
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Invalid comparison between Unknown and I4
			currentViewType = viewType;
			BatteryBluetoothHelper.ViewType = viewType;
			canvasTools.ShowElementsInView(((Panel)background).Children, viewType);
			canvasTools.ShowElementsInView(((Panel)layoutLEDs).Children, viewType);
			UpdateSkuColor();
			ShowHideSwapMessage(SwitchPrimaryButtons);
			double num;
			double height2;
			if ((int)viewType != 1)
			{
				if ((int)viewType == 64)
				{
					Canvas canvas_image = Canvas_image;
					Canvas val = layout;
					num = (((FrameworkElement)background).Height = ((FrameworkElement)background_Top).Height);
					height2 = (((FrameworkElement)val).Height = num);
					((FrameworkElement)canvas_image).Height = height2;
					Canvas canvas_image2 = Canvas_image;
					Canvas val2 = layout;
					num = (((FrameworkElement)background).Width = ((FrameworkElement)background_Top).Width);
					height2 = (((FrameworkElement)val2).Width = num);
					((FrameworkElement)canvas_image2).Width = height2;
					return;
				}
				if ((int)viewType == 128)
				{
					Canvas canvas_image3 = Canvas_image;
					Canvas val3 = layout;
					num = (((FrameworkElement)background).Height = ((FrameworkElement)background_Preview).Height);
					height2 = (((FrameworkElement)val3).Height = num);
					((FrameworkElement)canvas_image3).Height = height2;
					Canvas canvas_image4 = Canvas_image;
					Canvas val4 = layout;
					num = (((FrameworkElement)background).Width = ((FrameworkElement)background_Preview).Width);
					height2 = (((FrameworkElement)val4).Width = num);
					((FrameworkElement)canvas_image4).Width = height2;
					return;
				}
			}
			Canvas canvas_image5 = Canvas_image;
			Canvas val5 = layout;
			num = (((FrameworkElement)background).Height = ((FrameworkElement)background_Top).Height);
			height2 = (((FrameworkElement)val5).Height = num);
			((FrameworkElement)canvas_image5).Height = height2;
			Canvas canvas_image6 = Canvas_image;
			Canvas val6 = layout;
			num = (((FrameworkElement)background).Width = ((FrameworkElement)background_Top).Width);
			height2 = (((FrameworkElement)val6).Width = num);
			((FrameworkElement)canvas_image6).Width = height2;
		}

		public void SetInterface(int interfaceId)
		{
			if (this.interfaceId != interfaceId)
			{
				this.interfaceId = interfaceId;
				ShowHideSwapMessage(SwitchPrimaryButtons, interfaceId);
				UpdateSkuColor();
			}
			BatteryBluetoothHelper.UpdateBatteryIconsVisibility();
		}

		private void OnSettingsPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			switch (e.PropertyName)
			{
			case "BatteryLevel":
				BatteryBluetoothHelper.CurrentBatteryLevel = settingUserControl.BatteryLevel;
				break;
			case "IsWireless":
				BatteryBluetoothHelper.IsWirelessConnected = settingUserControl.IsWireless;
				if (BatteryBluetoothHelper.IsWirelessConnected)
				{
					BatteryBluetoothHelper.IsBatteryCharging = false;
					BatteryBluetoothHelper.IsBatteryQuickCharging = false;
				}
				break;
			case "IsBatteryCharging":
				BatteryBluetoothHelper.IsBatteryCharging = settingUserControl.IsBatteryCharging;
				break;
			case "IsBatteryChargingQCMode":
				BatteryBluetoothHelper.IsBatteryQuickCharging = settingUserControl.IsBatteryChargingQCMode;
				break;
			case "IsEnduranceModeON":
				BatteryBluetoothHelper.IsBatterySaverModeOn = settingUserControl.IsEnduranceModeON;
				break;
			case "IsSystemThemeEditing":
			{
				CanvasTools canvasTools = this.canvasTools;
				Canvas val = layoutKeys;
				canvasTools.UpdateLeftRightCalloutZonesVisibility((val != null) ? ((Panel)val).Children : null, settingUserControl.IsSystemThemeEditing);
				break;
			}
			}
		}

		private void OnMessageRecivedEvent(object sender, string message)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			try
			{
				dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
				{
					ProcessMessage(message);
				}));
			}
			catch (Exception)
			{
			}
		}

		private void ProcessMessage(string message)
		{
			try
			{
				if (message != null && message.Contains("response:GetDeviceColor:"))
				{
					string[] array = message.Split(':');
					if (array.Length != 3)
					{
						return;
					}
					int num = Convert.ToInt32(array[2]);
					if (num != 255 && num != (int)skuColor)
					{
						bool isSkuColorWhite = false;
						skuColor = (MOUSE_SKUCOLOR)num;
						if (skuColor == MOUSE_SKUCOLOR.White)
						{
							isSkuColorWhite = true;
						}
						UpdateSkuColor();
						assets.UpdateThumb(isSkuColorWhite);
					}
				}
				else if (message != null && message.Contains("response:GetBatteryLevelStatus:"))
				{
					string[] array2 = message.Split(':');
					if (array2.Length == 3)
					{
						int currentBatteryLevel = Convert.ToInt32(array2[2]);
						BatteryBluetoothHelper.CurrentBatteryLevel = currentBatteryLevel;
					}
				}
				else if (message != null && message.Contains("event:SwitchButtons:"))
				{
					string[] array3 = message.Split(':');
					if (array3.Length == 3)
					{
						SwitchPrimaryButtons = Convert.ToBoolean(array3[2]);
						ShowHideSwapMessage(SwitchPrimaryButtons);
						highLightPrimaryButton(SwitchPrimaryButtons);
					}
				}
				else if (message.Contains("response:GetEnduranceModeStatus:"))
				{
					string[] array4 = message.Split(':');
					if (array4.Length == 3)
					{
						Convert.ToBoolean(array4[2]);
						settingUserControl.EnableAutoEnduranceMode = Convert.ToBoolean(array4[2]);
						BatteryBluetoothHelper.IsBatterySaverModeOn = settingUserControl.IsEnduranceModeON;
					}
				}
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "ProcessMessage", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW620M_0x302D\\AW620M_0x302D_ModelUserControl.xaml.cs", 295);
				}
			}
		}

		private void ShowHideSwapMessage(bool switchButton, int interfaceId = 0)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between I4 and Unknown
			if (interfaceId == 2 && 1 == (int)currentViewType)
			{
				if (switchButton)
				{
					((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)0;
				}
				else
				{
					((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
				}
				highLightPrimaryButton(settingUserControl.SwitchButtons);
			}
			else
			{
				((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
			}
		}

		private void highLightPrimaryButton(bool switchButton)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			if ((UserControl)(object)settingUserControl == (UserControl)null)
			{
				return;
			}
			foreach (UIElement child in ((Panel)layoutKeys).Children)
			{
				if (!(child is Path))
				{
					continue;
				}
				Path val = (Path)child;
				if (val == (Path)null)
				{
					continue;
				}
				if (switchButton)
				{
					if (((FrameworkElement)val).Name.EndsWith("Key0002") || ((FrameworkElement)val).Name.EndsWith("Key00022"))
					{
						((UIElement)val).Opacity = 0.5;
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey002, (object)localeHelper.GetString("Left-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey002, (PlacementMode)2);
					}
					if (((FrameworkElement)val).Name.EndsWith("Key0001") || ((FrameworkElement)val).Name.EndsWith("Key00011"))
					{
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey001, (object)localeHelper.GetString("Right-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey001, (PlacementMode)2);
						((UIElement)val).Opacity = 1.0;
					}
				}
				else
				{
					if (((FrameworkElement)val).Name.EndsWith("Key0001") || ((FrameworkElement)val).Name.EndsWith("Key00011"))
					{
						((UIElement)val).Opacity = 0.5;
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey001, (object)localeHelper.GetString("Left-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey001, (PlacementMode)2);
					}
					if (((FrameworkElement)val).Name.EndsWith("Key0002") || ((FrameworkElement)val).Name.EndsWith("Key00022"))
					{
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey002, (object)localeHelper.GetString("Right-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey002, (PlacementMode)2);
						((UIElement)val).Opacity = 1.0;
					}
				}
			}
		}

		private Uri GetResourceUri(string relativePath)
		{
			return new Uri("ms-appx:///" + Path.GetDirectoryName(unescapeDataAssemblyPath).Replace("\\", "/") + relativePath);
		}

		public ViewType ShowViewByLed(int led)
		{
			return (ViewType)1;
		}

		public void UpdateSkuColor()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Invalid comparison between Unknown and I4
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if (skuColor == MOUSE_SKUCOLOR.White)
			{
				if ((int)currentViewType == 128)
				{
					((UIElement)background_Preview_White).Visibility = (Visibility)0;
					((UIElement)background_Preview).Visibility = (Visibility)1;
					((UIElement)background_Top).Visibility = (Visibility)1;
					((UIElement)background_Top_White).Visibility = (Visibility)1;
				}
				else
				{
					((UIElement)background_Top_White).Visibility = (Visibility)0;
					((UIElement)background_Top).Visibility = (Visibility)1;
					((UIElement)background_Preview_White).Visibility = (Visibility)1;
					((UIElement)background_Preview).Visibility = (Visibility)1;
				}
			}
			else if ((int)currentViewType == 128)
			{
				((UIElement)background_Preview).Visibility = (Visibility)0;
				((UIElement)background_Preview_White).Visibility = (Visibility)1;
				((UIElement)background_Top).Visibility = (Visibility)1;
				((UIElement)background_Top_White).Visibility = (Visibility)1;
			}
			else
			{
				((UIElement)background_Top).Visibility = (Visibility)0;
				((UIElement)background_Top_White).Visibility = (Visibility)1;
				((UIElement)background_Preview).Visibility = (Visibility)1;
				((UIElement)background_Preview_White).Visibility = (Visibility)1;
			}
		}

		private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		private void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		private bool SetProperty<T>(ref T originalValue, T newValue, [CallerMemberName] string propertyName = null)
		{
			if (object.Equals(originalValue, newValue))
			{
				return false;
			}
			originalValue = newValue;
			OnPropertyChanged(propertyName);
			return true;
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("ms-appx:///FX.Mouse/AW620M_0x302D/AW620M_0x302D_ModelUserControl.xaml");
				Application.LoadComponent((object)this, uri, (ComponentResourceLocation)1);
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void Connect(int connectionId, object target)
		{
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Expected Obj, but got Unknown
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 1:
				ModelUserControl = CastExtensions.As<UserControl>(target);
				break;
			case 2:
			{
				Grid val = CastExtensions.As<Grid>(target);
				((UIElement)val).PointerEntered += BatteryIndicators_PointerEntered;
				((UIElement)val).PointerExited += BatteryIndicators_PointerExited;
				break;
			}
			case 3:
				BatteryStatusInformation = CastExtensions.As<Grid>(target);
				break;
			case 4:
				CriticalBatteryIconHoverImagePreview = CastExtensions.As<Grid>(target);
				break;
			case 5:
				CriticalBatteryIconHoverText = CastExtensions.As<TextBlock>(target);
				break;
			case 6:
				CriticalBatteryHoverImage = CastExtensions.As<Path>(target);
				break;
			case 7:
				Canvas_image = CastExtensions.As<Canvas>(target);
				break;
			case 8:
				layout = CastExtensions.As<Canvas>(target);
				break;
			case 9:
				call_out = CastExtensions.As<Canvas>(target);
				break;
			case 10:
				layout_Highlight_Preview = CastExtensions.As<Canvas>(target);
				break;
			case 11:
				layout_Highlight_DashboardPreview = CastExtensions.As<Canvas>(target);
				break;
			case 12:
				Highlight_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 13:
				Highlight_Preview = CastExtensions.As<Path>(target);
				break;
			case 14:
				TextBlock = CastExtensions.As<Canvas>(target);
				break;
			case 15:
				TextBlock1 = CastExtensions.As<Canvas>(target);
				break;
			case 16:
				TextBlock2 = CastExtensions.As<Canvas>(target);
				break;
			case 17:
				background = CastExtensions.As<Canvas>(target);
				break;
			case 18:
				layoutLEDs = CastExtensions.As<Canvas>(target);
				break;
			case 19:
				layoutKeys = CastExtensions.As<Canvas>(target);
				break;
			case 20:
				key001 = CastExtensions.As<Path>(target);
				break;
			case 21:
				key002 = CastExtensions.As<Path>(target);
				break;
			case 22:
				key003 = CastExtensions.As<Path>(target);
				break;
			case 23:
				key004 = CastExtensions.As<Path>(target);
				break;
			case 24:
				key005 = CastExtensions.As<Path>(target);
				break;
			case 25:
				key009 = CastExtensions.As<Path>(target);
				break;
			case 26:
				key010 = CastExtensions.As<Path>(target);
				break;
			case 27:
				maskKey001 = CastExtensions.As<Path>(target);
				break;
			case 28:
				maskKey002 = CastExtensions.As<Path>(target);
				break;
			case 29:
				maskKey003 = CastExtensions.As<Path>(target);
				break;
			case 30:
				maskKey004 = CastExtensions.As<Path>(target);
				break;
			case 31:
				maskKey005 = CastExtensions.As<Path>(target);
				break;
			case 32:
				maskKey009 = CastExtensions.As<Path>(target);
				break;
			case 33:
				maskKey010 = CastExtensions.As<Path>(target);
				break;
			case 34:
				buttonMaskKey0001 = CastExtensions.As<Path>(target);
				break;
			case 35:
				buttonMaskKey00011 = CastExtensions.As<Path>(target);
				break;
			case 36:
				buttonMaskKey0002 = CastExtensions.As<Path>(target);
				break;
			case 37:
				buttonMaskKey00022 = CastExtensions.As<Path>(target);
				break;
			case 38:
				buttonMaskKey0003 = CastExtensions.As<Path>(target);
				break;
			case 39:
				buttonMaskKey0004 = CastExtensions.As<Path>(target);
				break;
			case 40:
				buttonMaskKey0005 = CastExtensions.As<Path>(target);
				break;
			case 41:
				buttonMaskKey0009 = CastExtensions.As<Path>(target);
				break;
			case 42:
				buttonMaskKey0010 = CastExtensions.As<Path>(target);
				break;
			case 43:
				led001_Top = CastExtensions.As<Path>(target);
				break;
			case 44:
				maskLed001_Top = CastExtensions.As<Path>(target);
				break;
			case 45:
				led002_Top = CastExtensions.As<Path>(target);
				break;
			case 46:
				maskLed002_Top = CastExtensions.As<Path>(target);
				break;
			case 47:
				led003_Top = CastExtensions.As<Path>(target);
				break;
			case 48:
				maskLed003_Top = CastExtensions.As<Path>(target);
				break;
			case 49:
				led001_Preview = CastExtensions.As<Path>(target);
				break;
			case 50:
				maskLed001_Preview = CastExtensions.As<Path>(target);
				break;
			case 51:
				led002_Preview = CastExtensions.As<Path>(target);
				break;
			case 52:
				maskLed002_Preview = CastExtensions.As<Path>(target);
				break;
			case 53:
				led003_Preview = CastExtensions.As<Path>(target);
				break;
			case 54:
				maskLed003_Preview = CastExtensions.As<Path>(target);
				break;
			case 55:
				led001_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 56:
				maskLed001_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 57:
				led002_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 58:
				maskLed002_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 59:
				led003_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 60:
				maskLed003_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 61:
				background_Preview = CastExtensions.As<Image>(target);
				break;
			case 62:
				background_Preview_White = CastExtensions.As<Image>(target);
				break;
			case 63:
				background_Top = CastExtensions.As<Image>(target);
				break;
			case 64:
				background_Top_White = CastExtensions.As<Image>(target);
				break;
			case 65:
				textSwitchPrimaryButtons = CastExtensions.As<TextBox>(target);
				break;
			case 66:
				GrdBatteryStatus = CastExtensions.As<Grid>(target);
				break;
			case 67:
				WireAndWirelessBatteryIconsPreview = CastExtensions.As<Grid>(target);
				break;
			case 68:
				FullBattery = CastExtensions.As<Path>(target);
				break;
			case 69:
				BatteryLevelFive = CastExtensions.As<Path>(target);
				break;
			case 70:
				BatteryLevelFour = CastExtensions.As<Path>(target);
				break;
			case 71:
				BatteryLevelThree = CastExtensions.As<Path>(target);
				break;
			case 72:
				BatteryLevelTwo = CastExtensions.As<Path>(target);
				break;
			case 73:
				BatteryLevelOne = CastExtensions.As<Path>(target);
				break;
			case 74:
				LowBatteryLevel = CastExtensions.As<Path>(target);
				break;
			case 75:
				CriticalBatteryLevel = CastExtensions.As<Path>(target);
				break;
			case 76:
				batteryChargingIndicator = CastExtensions.As<Path>(target);
				break;
			case 77:
				UsbConnectionIcon = CastExtensions.As<Path>(target);
				break;
			case 78:
				DongleConnectionText = CastExtensions.As<TextBlock>(target);
				break;
			case 79:
				PipeSymbol = CastExtensions.As<TextBlock>(target);
				break;
			case 80:
				BatteryStatusText = CastExtensions.As<TextBlock>(target);
				break;
			}
			_contentLoaded = true;
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}
	}
	public sealed class AW620M_0x302D_Plugin : IAFXModelPlugin2, IAFXModelPlugin, IAFXModelActionReporter, IAFXModelPluginFirmwareNotifier, IAFXModelNotifier, IAFXModelPluginBatteryNotifier, IAFXModelNotifierInternal, IBatteryBluetoothManager
	{
		private Dictionary<int, ISettings> iSettings;

		private Dictionary<int, IMessaging> iMessagings;

		private bool isSystemThemeEditing;

		private AW620M_0x302D_Assets assets;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		[CompilerGenerated]
		private OnActionRequired m_ActionRequired;

		[CompilerGenerated]
		private OnReportProgress m_ActionProgress;

		[CompilerGenerated]
		private OnActionCompleted m_ActionCompleted;

		public string Model
		{
			get
			{
				return "0x302D_AW620MDongle";
			}
			set
			{
			}
		}

		public string MarketingModel
		{
			get
			{
				return "Alienware 620M";
			}
			set
			{
			}
		}

		public BatteryBluetoothProperties BatteryBluetoothProperties { get; }

		public Dictionary<BatteryLevelState, int> BatteryLevelStates { get; }

		public Dictionary<ViewType, BatteryTextIconSizeMargin> BatteryTextIconSizes { get; }

		public event OnActionRequired ActionRequired
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionRequired val = this.m_ActionRequired;
				OnActionRequired val2;
				do
				{
					val2 = val;
					OnActionRequired value2 = (OnActionRequired)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionRequired, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionRequired val = this.m_ActionRequired;
				OnActionRequired val2;
				do
				{
					val2 = val;
					OnActionRequired value2 = (OnActionRequired)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionRequired, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnReportProgress ActionProgress
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnReportProgress val = this.m_ActionProgress;
				OnReportProgress val2;
				do
				{
					val2 = val;
					OnReportProgress value2 = (OnReportProgress)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionProgress, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnReportProgress val = this.m_ActionProgress;
				OnReportProgress val2;
				do
				{
					val2 = val;
					OnReportProgress value2 = (OnReportProgress)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionProgress, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnActionCompleted ActionCompleted
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionCompleted val = this.m_ActionCompleted;
				OnActionCompleted val2;
				do
				{
					val2 = val;
					OnActionCompleted value2 = (OnActionCompleted)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionCompleted, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionCompleted val = this.m_ActionCompleted;
				OnActionCompleted val2;
				do
				{
					val2 = val;
					OnActionCompleted value2 = (OnActionCompleted)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionCompleted, value2, val2);
				}
				while (val != val2);
			}
		}

		public AW620M_0x302D_Plugin()
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("AW620M_0x302D_Plugin Entered ", ".ctor", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW620M_0x302D\\AW620M_0x302D_Plugin.cs", 39);
			}
			iSettings = new Dictionary<int, ISettings>();
			iMessagings = new Dictionary<int, IMessaging>();
			isSystemThemeEditing = true;
			assets = null;
			BatteryBluetoothProperties = new BatteryBluetoothProperties(isBluetoothSupported: false, isBatteryInfoBTModeSupported: false, isBatterySaverModeSupported: true, isBatteryChargingSupported: true, isBatteryQuickChargingSupported: false, 0);
			BatteryLevelStates = new Dictionary<BatteryLevelState, int>();
			BatteryTextIconSizes = new Dictionary<ViewType, BatteryTextIconSizeMargin>();
			InitializeBatteryBluetoothManagerProperties();
		}

		public void FireActionCompleted(int instance, int actionType)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionCompleted Entered - AW620M", "FireActionCompleted", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW620M_0x302D\\AW620M_0x302D_Plugin.cs", 52);
			}
			this.m_ActionCompleted.Invoke((object)this, instance, actionType);
		}

		public void FireActionProgress(int instance, int actionType, int progress)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionProgress Entered - AW620M", "FireActionProgress", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW620M_0x302D\\AW620M_0x302D_Plugin.cs", 58);
			}
			this.m_ActionProgress.Invoke((object)this, instance, actionType, progress);
		}

		public void FireActionRequired(int instance, int actionType)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionRequired Entered - AW620M", "FireActionRequired", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW620M_0x302D\\AW620M_0x302D_Plugin.cs", 64);
			}
			OnActionRequired val2 = this.m_ActionRequired;
			if (val2 != null)
			{
				val2.Invoke((object)this, instance, actionType);
			}
		}

		public int GetBatteryLevel(int instance)
		{
			if (iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)iSettings[instance].View).BatteryLevel;
			}
			return 100;
		}

		public BatteryStates GetBatteryState(int instance)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)iSettings[instance].View).BatteryState;
			}
			return (BatteryStates)0;
		}

		public string GetCurrentFirmwareVersion(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("GetCurrentFirmwareVersion Entered - AW620M", "GetCurrentFirmwareVersion", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW620M_0x302D\\AW620M_0x302D_Plugin.cs", 96);
			}
			if (iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)iSettings[instance].View).CurrentFirmwareVersion;
			}
			return "";
		}

		public string GetNewFirmwareVersion(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("GetNewFirmwareVersion Entered - AW620M", "GetNewFirmwareVersion", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW620M_0x302D\\AW620M_0x302D_Plugin.cs", 110);
			}
			if (iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)iSettings[instance].View).NewFirmwareVersion;
			}
			return "";
		}

		public bool IsBatteryRechargeable(int instance)
		{
			return true;
		}

		public IAssets LoadAssets(int instance)
		{
			if (assets == null)
			{
				assets = new AW620M_0x302D_Assets((IAFXModelPlugin)(object)this, instance);
			}
			return (IAssets)(object)assets;
		}

		public IMessaging LoadMessaging(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("LoadMessaging Entered - AW620M", "LoadMessaging", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW620M_0x302D\\AW620M_0x302D_Plugin.cs", 138);
			}
			if (!iMessagings.ContainsKey(instance))
			{
				IMessaging val2 = (IMessaging)(object)new AW620M_0x302D_Messaging((IAFXModelPlugin)(object)this, instance);
				iMessagings.Add(instance, val2);
				return val2;
			}
			iMessagings.TryGetValue(instance, out var value);
			return value;
		}

		public ISettings LoadSettings(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("LoadSettings Entered - AW620M", "LoadSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW620M_0x302D\\AW620M_0x302D_Plugin.cs", 157);
			}
			if (!iSettings.ContainsKey(instance))
			{
				ISettings val2 = (ISettings)(object)new AW620M_0x302D_Settings((IAFXModelPlugin)(object)this, instance);
				iSettings.Add(instance, val2);
				val2.View = (UserControl)(object)new MouseSettingsUserControl((IAFXModelPlugin)(object)this, instance, isSystemThemeEditing);
				return val2;
			}
			iSettings.TryGetValue(instance, out var value);
			return value;
		}

		public void ReportAction(int instance, int action)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ReportAction Entered - AW620M", "ReportAction", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW620M_0x302D\\AW620M_0x302D_Plugin.cs", 177);
			}
			if (iSettings.ContainsKey(instance))
			{
				((MouseSettingsUserControl)(object)iSettings[instance].View).ReportAction(action);
			}
		}

		public void ReportThemeChanged(int instance, bool isSystemTheme)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ReportThemeChanged Entered - AW620M", "ReportThemeChanged", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW620M_0x302D\\AW620M_0x302D_Plugin.cs", 188);
			}
			if (isSystemThemeEditing != isSystemTheme)
			{
				isSystemThemeEditing = isSystemTheme;
				if (iSettings.ContainsKey(instance))
				{
					((MouseSettingsUserControl)(object)iSettings[instance].View).ReportThemeChanged(isSystemThemeEditing);
				}
			}
		}

		private void InitializeBatteryBluetoothManagerProperties()
		{
			//IL_0474: Unknown result type (might be due to invalid IL or missing references)
			//IL_053a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Invalid comparison between Unknown and I4
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Invalid comparison between Unknown and I4
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Invalid comparison between Unknown and I4
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			foreach (object value in Enum.GetValues(typeof(BatteryLevelState)))
			{
				if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_ONE)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 40;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_TWO)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 60;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_THREE)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 80;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_FOUR)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 90;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LEVEL_FIVE)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 99;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_FULL)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 100;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_LOW)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 20;
				}
				else if ((BatteryLevelState)value == BatteryLevelState.BATTERY_CRITICALLY_LOW)
				{
					BatteryLevelStates[(BatteryLevelState)value] = 3;
				}
				else
				{
					BatteryLevelStates[(BatteryLevelState)value] = 0;
				}
			}
			foreach (object value2 in Enum.GetValues(typeof(ViewType)))
			{
				if (value2 is ViewType val)
				{
					if ((int)val == 1)
					{
						BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
						{
							TextFontSize = Convert.ToDouble("20"),
							BatteryIconHeight = 18.0,
							BatteryIconWidth = 40.0,
							BluetoothIconHeight = 20.0,
							BluetoothIconWidth = 12.0,
							BatterySaverIconHeight = 13.0,
							BatterySaverIconWidth = 31.0,
							BatteryCriticalHoveroverFontSize = 30.0,
							BatteryCriticalHoveroverHeight = 27.9,
							BatteryCriticalHoveroverWidth = 49.95,
							Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
							BatteryDetailsHeight = 50.0
						};
						continue;
					}
					if ((int)val == 64)
					{
						BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
						{
							TextFontSize = Convert.ToDouble("11"),
							BatteryIconHeight = 9.9,
							BatteryIconWidth = 22.0,
							BluetoothIconHeight = 11.0,
							BluetoothIconWidth = 6.6,
							BatterySaverIconHeight = 7.15,
							BatterySaverIconWidth = 17.05,
							BatteryCriticalHoveroverFontSize = 20.0,
							BatteryCriticalHoveroverHeight = 20.46,
							BatteryCriticalHoveroverWidth = 36.63,
							Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
							BatteryDetailsHeight = 30.0
						};
						continue;
					}
					if ((int)val == 128)
					{
						BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
						{
							TextFontSize = Convert.ToDouble("15"),
							BatteryIconHeight = 13.5,
							BatteryIconWidth = 30.0,
							BluetoothIconHeight = 15.0,
							BluetoothIconWidth = 9.0,
							BatterySaverIconHeight = 9.75,
							BatterySaverIconWidth = 23.25,
							BatteryCriticalHoveroverFontSize = 20.0,
							BatteryCriticalHoveroverHeight = 18.0,
							BatteryCriticalHoveroverWidth = 33.0,
							Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
							BatteryDetailsHeight = 40.0
						};
						continue;
					}
				}
				BatteryTextIconSizes[(ViewType)value2] = new BatteryTextIconSizeMargin
				{
					TextFontSize = Convert.ToDouble("20"),
					BatteryIconHeight = 18.0,
					BatteryIconWidth = 40.0,
					BluetoothIconHeight = 20.0,
					BluetoothIconWidth = 12.0,
					BatterySaverIconHeight = 13.0,
					BatterySaverIconWidth = 31.0,
					BatteryCriticalHoveroverFontSize = 30.0,
					BatteryCriticalHoveroverHeight = 37.2,
					BatteryCriticalHoveroverWidth = 66.6,
					Margin = new Thickness(5.0, 5.0, 5.0, 5.0),
					BatteryDetailsHeight = 30.0
				};
			}
		}
	}
}
namespace FX.Mouse.AW620M_0x302D.Classes
{
	public sealed class AW620M_0x302D_Assets : IAssets3, IAssets2, IAssets
	{
		private bool _isSkuColorWhite;

		[CompilerGenerated]
		private OnViewChangeRequested m_ViewChangeRequested;

		[CompilerGenerated]
		private OnThumbnailChanged m_ThumbnailChanged;

		public int Instance { get; set; }

		public IAFXModelPlugin Plugin { get; set; }

		public event OnViewChangeRequested ViewChangeRequested
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnViewChangeRequested val = this.m_ViewChangeRequested;
				OnViewChangeRequested val2;
				do
				{
					val2 = val;
					OnViewChangeRequested value2 = (OnViewChangeRequested)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ViewChangeRequested, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnViewChangeRequested val = this.m_ViewChangeRequested;
				OnViewChangeRequested val2;
				do
				{
					val2 = val;
					OnViewChangeRequested value2 = (OnViewChangeRequested)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ViewChangeRequested, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnThumbnailChanged ThumbnailChanged
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnThumbnailChanged val = this.m_ThumbnailChanged;
				OnThumbnailChanged val2;
				do
				{
					val2 = val;
					OnThumbnailChanged value2 = (OnThumbnailChanged)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ThumbnailChanged, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnThumbnailChanged val = this.m_ThumbnailChanged;
				OnThumbnailChanged val2;
				do
				{
					val2 = val;
					OnThumbnailChanged value2 = (OnThumbnailChanged)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ThumbnailChanged, value2, val2);
				}
				while (val != val2);
			}
		}

		public AW620M_0x302D_Assets(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public ViewType GetSupportedViewTypes()
		{
			return (ViewType)193;
		}

		public Image GetViewThumb(ViewType viewType)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Invalid comparison between Unknown and I4
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected Obj, but got Unknown
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Expected Obj, but got Unknown
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected Obj, but got Unknown
			string path = Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().Location).Path);
			string text;
			if ((int)viewType != 1 && (int)viewType != 4 && (int)viewType != 64)
			{
				text = null;
			}
			else
			{
				text = (_isSkuColorWhite ? ("ms-appx:///" + Path.GetDirectoryName(path).Replace("\\", "/") + "/FX.Mouse/AW620M_0x302D/Assets/mouse_top_white_thumb.png") : ("ms-appx:///" + Path.GetDirectoryName(path).Replace("\\", "/") + "/FX.Mouse/AW620M_0x302D/Assets/mouse_top_thumb.png"));
			}
			if (text != null)
			{
				BitmapImage source = new BitmapImage(new Uri(text));
				return new Image
				{
					Source = (ImageSource)(object)source
				};
			}
			return new Image();
		}

		public void UpdateThumb(bool isSkuColorWhite)
		{
			if (_isSkuColorWhite != isSkuColorWhite)
			{
				_isSkuColorWhite = isSkuColorWhite;
				this.m_ThumbnailChanged.Invoke((object)this);
			}
		}

		public void UpdateView(ViewType viewType)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			this.m_ViewChangeRequested.Invoke((object)this, viewType);
		}

		public UserControl LoadModelUserControl(KeyboardLayout keybdLayout)
		{
			return (UserControl)(object)new AW620M_0x302D_ModelUserControl(Plugin, Instance, this);
		}
	}
	public sealed class AW620M_0x302D_Messaging : IMessagingInternal, IMessaging
	{
		[CompilerGenerated]
		private OnSendMessage m_SendMessage;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		public int Instance { get; set; }

		public IAFXModelPlugin Plugin { get; set; }

		public event MessageRecivedEventHandler MessageRecivedEvent;

		public event OnSendMessage SendMessage
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSendMessage val = this.m_SendMessage;
				OnSendMessage val2;
				do
				{
					val2 = val;
					OnSendMessage value2 = (OnSendMessage)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SendMessage, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSendMessage val = this.m_SendMessage;
				OnSendMessage val2;
				do
				{
					val2 = val;
					OnSendMessage value2 = (OnSendMessage)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SendMessage, value2, val2);
				}
				while (val != val2);
			}
		}

		public AW620M_0x302D_Messaging(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public void FireSendMessage(string message)
		{
			OnSendMessage val = this.m_SendMessage;
			if (val != null)
			{
				val.Invoke((object)this, message);
			}
		}

		public void MessageRecived(string message)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			try
			{
				dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
				{
					MessageRecivedEvent(this, message);
				}));
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "MessageRecived", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW620M_0x302D\\Classes\\AW620M_0x302D_Messaging.cs", 50);
				}
			}
		}
	}
	public sealed class AW620M_0x302D_Settings : ISettingsInternal, ISettings
	{
		[CompilerGenerated]
		private OnSettingChanged m_SettingChanged;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public UserControl View { get; set; }

		public int Instance { get; set; }

		public IAFXModelPlugin Plugin { get; set; }

		public event OnSettingChanged SettingChanged
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSettingChanged val = this.m_SettingChanged;
				OnSettingChanged val2;
				do
				{
					val2 = val;
					OnSettingChanged value2 = (OnSettingChanged)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SettingChanged, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSettingChanged val = this.m_SettingChanged;
				OnSettingChanged val2;
				do
				{
					val2 = val;
					OnSettingChanged value2 = (OnSettingChanged)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SettingChanged, value2, val2);
				}
				while (val != val2);
			}
		}

		public AW620M_0x302D_Settings(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public void FireSettingChanged(IDictionary<string, string> settings)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireSettingChanged Entered - AW620M", "FireSettingChanged", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW620M_0x302D\\Classes\\AW620M_0x302D_Settings.cs", 35);
			}
			SettingsChangedEventArgs e = new SettingsChangedEventArgs
			{
				Settings = settings
			};
			OnSettingChanged val2 = this.m_SettingChanged;
			if (val2 != null)
			{
				val2.Invoke((object)this, e);
			}
		}

		public IDictionary<string, string> GetSettings()
		{
			return ((MouseSettingsUserControl)(object)View).GetSettings();
		}

		public void LoadDefaults()
		{
			((MouseSettingsUserControl)(object)View).LoadDefaults();
		}

		public void SetSettings(IDictionary<string, string> settings)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("SetSettings Entered - AW620M", "SetSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW620M_0x302D\\Classes\\AW620M_0x302D_Settings.cs", 54);
			}
			((MouseSettingsUserControl)(object)View).SetSettings(settings);
		}
	}
}
namespace FX.Mouse.AW320M_0x302A
{
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
	[WinRTExposedType(typeof(FX_Mouse_AW620M_0x302D_AW620M_0x302D_ModelUserControlWinRTTypeDetails))]
	public sealed class AW320M_0x302A_ModelUserControl : UserControl, IAFXModelUserControlV2, IAFXModelUserControl, INotifyPropertyChanged, IComponentConnector
	{
		private LocaleHelper localeHelper = LocaleHelper.Instance;

		private ViewType currentViewType;

		private IAFXModelPlugin plugin;

		private CanvasTools canvasTools;

		private int instance;

		private IMessagingInternal iMessaging;

		private ISettingsInternal iSettings;

		private AW320M_0x302A_Assets assets;

		private int interfaceId;

		private MouseSettingsUserControl settingUserControl;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private bool switchPrimaryButtons;

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas mainCanvas;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image background;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layoutLEDs;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layoutKeys;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout_Highlight_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Canvas layout_Highlight_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path Highlight_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path Highlight_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path key009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskKey009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0001;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey00011;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0002;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey00022;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0003;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0004;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0005;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path buttonMaskKey0009;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBox textSwitchPrimaryButtons;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_Top;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_Preview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path led001_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Path maskLed001_DashboardPreview;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private bool _contentLoaded;

		public bool SwitchPrimaryButtons
		{
			get
			{
				return settingUserControl.SwitchButtons;
			}
			set
			{
				if (switchPrimaryButtons != value)
				{
					settingUserControl.SwitchButtons = value;
					SetProperty(ref switchPrimaryButtons, value, "SwitchPrimaryButtons");
					highLightPrimaryButton(value);
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public AW320M_0x302A_ModelUserControl(IAFXModelPlugin plugin, int instance, AW320M_0x302A_Assets _assets)
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			localeHelper.Initialize();
			((FrameworkElement)this).DataContext = this;
			currentViewType = (ViewType)128;
			this.plugin = plugin;
			this.instance = instance;
			iMessaging = (IMessagingInternal)plugin.LoadMessaging(instance);
			iSettings = (ISettingsInternal)plugin.LoadSettings(instance);
			assets = _assets;
			interfaceId = 1;
			iMessaging.MessageRecivedEvent += OnMessageRecivedEvent;
			this.canvasTools = new CanvasTools();
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				string path = Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().Location).Path);
				Uri uri = new Uri("ms-appx:///" + Path.GetDirectoryName(path).Replace("\\", "/") + "/FX.Mouse/AW320M_0x302A/AW320M_0x302A_ModelUserControl.xaml");
				Application.LoadComponent((object)this, uri, (ComponentResourceLocation)1);
				settingUserControl = (MouseSettingsUserControl)(object)((ISettings)iSettings).View;
				CanvasTools canvasTools = this.canvasTools;
				Canvas val = layoutKeys;
				canvasTools.UpdateLeftRightCalloutZonesVisibility((val != null) ? ((Panel)val).Children : null, settingUserControl.IsSystemThemeEditing);
				settingUserControl.PropertyChanged += OnSettingsPropertyChanged;
			}
		}

		public void SetView(ViewType viewType)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Invalid comparison between Unknown and I4
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Invalid comparison between Unknown and I4
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Invalid comparison between Unknown and I4
			if (currentViewType != viewType)
			{
				currentViewType = viewType;
				canvasTools.ShowElementsInView(((Panel)layoutLEDs).Children, viewType);
				UpdatePreview();
			}
			if ((int)viewType != 1 && (int)viewType != 64)
			{
				if ((int)viewType == 128)
				{
					Canvas val = layout;
					double height = (((FrameworkElement)mainCanvas).Height = ((FrameworkElement)background_Preview).Height);
					((FrameworkElement)val).Height = height;
					Canvas val2 = layout;
					height = (((FrameworkElement)mainCanvas).Width = ((FrameworkElement)background_Preview).Width);
					((FrameworkElement)val2).Width = height;
				}
			}
			else
			{
				Canvas val3 = layout;
				double height = (((FrameworkElement)mainCanvas).Height = ((FrameworkElement)background).Height);
				((FrameworkElement)val3).Height = height;
				Canvas val4 = layout;
				height = (((FrameworkElement)mainCanvas).Width = ((FrameworkElement)background).Width);
				((FrameworkElement)val4).Width = height;
			}
		}

		public ViewType ShowViewByLed(int led)
		{
			return (ViewType)1;
		}

		public void SetInterface(int _interfaceId)
		{
			if (interfaceId == _interfaceId)
			{
				return;
			}
			interfaceId = _interfaceId;
			if (interfaceId == 2)
			{
				if (SwitchPrimaryButtons)
				{
					((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)0;
				}
				else
				{
					((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
				}
				highLightPrimaryButton(settingUserControl.SwitchButtons);
			}
			else
			{
				((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
			}
			UpdatePreview();
		}

		private void OnSettingsPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == "IsSystemThemeEditing")
			{
				CanvasTools canvasTools = this.canvasTools;
				Canvas val = layoutKeys;
				canvasTools.UpdateLeftRightCalloutZonesVisibility((val != null) ? ((Panel)val).Children : null, settingUserControl.IsSystemThemeEditing);
			}
		}

		private void highLightPrimaryButton(bool switchButton)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			if ((UserControl)(object)settingUserControl == (UserControl)null)
			{
				return;
			}
			foreach (UIElement child in ((Panel)layoutKeys).Children)
			{
				if (!(child is Path))
				{
					continue;
				}
				Path val = (Path)child;
				if (val == (Path)null)
				{
					continue;
				}
				if (switchButton)
				{
					if (((FrameworkElement)val).Name.EndsWith("Key0002") || ((FrameworkElement)val).Name.EndsWith("Key00022"))
					{
						((UIElement)val).Opacity = 0.5;
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey002, (object)localeHelper.GetString("Left-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey002, (PlacementMode)2);
					}
					if (((FrameworkElement)val).Name.EndsWith("Key0001") || ((FrameworkElement)val).Name.EndsWith("Key00011"))
					{
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey001, (object)localeHelper.GetString("Right-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey001, (PlacementMode)2);
					}
				}
				else
				{
					if (((FrameworkElement)val).Name.EndsWith("Key0001") || ((FrameworkElement)val).Name.EndsWith("Key00011"))
					{
						((UIElement)val).Opacity = 0.5;
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey001, (object)localeHelper.GetString("Left-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey001, (PlacementMode)2);
					}
					if (((FrameworkElement)val).Name.EndsWith("Key0002") || ((FrameworkElement)val).Name.EndsWith("Key00022"))
					{
						ToolTipService.SetToolTip((DependencyObject)(object)maskKey002, (object)localeHelper.GetString("Right-Mouse-Button"));
						ToolTipService.SetPlacement((DependencyObject)(object)maskKey002, (PlacementMode)2);
					}
				}
			}
		}

		private void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		private bool SetProperty<T>(ref T originalValue, T newValue, [CallerMemberName] string propertyName = null)
		{
			if (object.Equals(originalValue, newValue))
			{
				return false;
			}
			originalValue = newValue;
			OnPropertyChanged(propertyName);
			return true;
		}

		private void UpdatePreview()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			if ((int)currentViewType == 128)
			{
				((UIElement)background_Preview).Visibility = (Visibility)0;
				((UIElement)background).Visibility = (Visibility)1;
			}
			else
			{
				((UIElement)background).Visibility = (Visibility)0;
				((UIElement)background_Preview).Visibility = (Visibility)1;
			}
		}

		private void OnMessageRecivedEvent(object sender, string message)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			try
			{
				dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
				{
					ProcessMessage(message);
				}));
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "OnMessageRecivedEvent", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW320M_0x302A\\AW320M_0x302A_ModelUserControl.xaml.cs", 261);
				}
			}
		}

		private void ProcessMessage(string message)
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Invalid comparison between Unknown and I4
			try
			{
				if (!message.Contains("event:SwitchButtons:") || message == null)
				{
					return;
				}
				string[] array = message.Split(':');
				if (array.Length != 3)
				{
					return;
				}
				bool flag = Convert.ToBoolean(array[2]);
				if (flag)
				{
					if ((int)currentViewType == 128)
					{
						((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
					}
					else if (interfaceId == 2)
					{
						((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)0;
					}
				}
				else
				{
					((UIElement)textSwitchPrimaryButtons).Visibility = (Visibility)1;
				}
				highLightPrimaryButton(flag);
				UpdatePreview();
			}
			catch (Exception ex)
			{
				logger.WriteError(ex.Message, (string)null, (string)null, "ProcessMessage", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW320M_0x302A\\AW320M_0x302A_ModelUserControl.xaml.cs", 298);
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("ms-appx:///FX.Mouse/AW320M_0x302A/AW320M_0x302A_ModelUserControl.xaml");
				Application.LoadComponent((object)this, uri, (ComponentResourceLocation)1);
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 2:
				mainCanvas = CastExtensions.As<Canvas>(target);
				break;
			case 3:
				layout = CastExtensions.As<Canvas>(target);
				break;
			case 4:
				background_Preview = CastExtensions.As<Image>(target);
				break;
			case 5:
				background = CastExtensions.As<Image>(target);
				break;
			case 6:
				layoutLEDs = CastExtensions.As<Canvas>(target);
				break;
			case 7:
				layoutKeys = CastExtensions.As<Canvas>(target);
				break;
			case 8:
				layout_Highlight_Preview = CastExtensions.As<Canvas>(target);
				break;
			case 9:
				layout_Highlight_DashboardPreview = CastExtensions.As<Canvas>(target);
				break;
			case 10:
				Highlight_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 11:
				Highlight_Preview = CastExtensions.As<Path>(target);
				break;
			case 12:
				key001 = CastExtensions.As<Path>(target);
				break;
			case 13:
				key002 = CastExtensions.As<Path>(target);
				break;
			case 14:
				key003 = CastExtensions.As<Path>(target);
				break;
			case 15:
				key004 = CastExtensions.As<Path>(target);
				break;
			case 16:
				key005 = CastExtensions.As<Path>(target);
				break;
			case 17:
				key009 = CastExtensions.As<Path>(target);
				break;
			case 18:
				maskKey001 = CastExtensions.As<Path>(target);
				break;
			case 19:
				maskKey002 = CastExtensions.As<Path>(target);
				break;
			case 20:
				maskKey003 = CastExtensions.As<Path>(target);
				break;
			case 21:
				maskKey004 = CastExtensions.As<Path>(target);
				break;
			case 22:
				maskKey005 = CastExtensions.As<Path>(target);
				break;
			case 23:
				maskKey009 = CastExtensions.As<Path>(target);
				break;
			case 24:
				buttonMaskKey0001 = CastExtensions.As<Path>(target);
				break;
			case 25:
				buttonMaskKey00011 = CastExtensions.As<Path>(target);
				break;
			case 26:
				buttonMaskKey0002 = CastExtensions.As<Path>(target);
				break;
			case 27:
				buttonMaskKey00022 = CastExtensions.As<Path>(target);
				break;
			case 28:
				buttonMaskKey0003 = CastExtensions.As<Path>(target);
				break;
			case 29:
				buttonMaskKey0004 = CastExtensions.As<Path>(target);
				break;
			case 30:
				buttonMaskKey0005 = CastExtensions.As<Path>(target);
				break;
			case 31:
				buttonMaskKey0009 = CastExtensions.As<Path>(target);
				break;
			case 32:
				textSwitchPrimaryButtons = CastExtensions.As<TextBox>(target);
				break;
			case 33:
				led001_Top = CastExtensions.As<Path>(target);
				break;
			case 34:
				maskLed001_Top = CastExtensions.As<Path>(target);
				break;
			case 35:
				led001_Preview = CastExtensions.As<Path>(target);
				break;
			case 36:
				maskLed001_Preview = CastExtensions.As<Path>(target);
				break;
			case 37:
				led001_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			case 38:
				maskLed001_DashboardPreview = CastExtensions.As<Path>(target);
				break;
			}
			_contentLoaded = true;
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}
	}
	public sealed class AW320M_0x302A_Plugin : IAFXModelPlugin2, IAFXModelPlugin, IAFXModelActionReporter, IAFXModelPluginFirmwareNotifier, IAFXModelNotifier, IAFXModelNotifierInternal
	{
		private Dictionary<int, ISettings> iSettings;

		private Dictionary<int, IMessaging> iMessagings;

		private bool isSystemThemeEditing;

		private AW320M_0x302A_Assets assets;

		[CompilerGenerated]
		private OnActionRequired m_ActionRequired;

		[CompilerGenerated]
		private OnReportProgress m_ActionProgress;

		[CompilerGenerated]
		private OnActionCompleted m_ActionCompleted;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public string Model
		{
			get
			{
				return "0x302a_AW320M";
			}
			set
			{
			}
		}

		public string MarketingModel
		{
			get
			{
				return "Alienware 320M";
			}
			set
			{
			}
		}

		public event OnActionRequired ActionRequired
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionRequired val = this.m_ActionRequired;
				OnActionRequired val2;
				do
				{
					val2 = val;
					OnActionRequired value2 = (OnActionRequired)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionRequired, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionRequired val = this.m_ActionRequired;
				OnActionRequired val2;
				do
				{
					val2 = val;
					OnActionRequired value2 = (OnActionRequired)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionRequired, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnReportProgress ActionProgress
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnReportProgress val = this.m_ActionProgress;
				OnReportProgress val2;
				do
				{
					val2 = val;
					OnReportProgress value2 = (OnReportProgress)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionProgress, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnReportProgress val = this.m_ActionProgress;
				OnReportProgress val2;
				do
				{
					val2 = val;
					OnReportProgress value2 = (OnReportProgress)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionProgress, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnActionCompleted ActionCompleted
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionCompleted val = this.m_ActionCompleted;
				OnActionCompleted val2;
				do
				{
					val2 = val;
					OnActionCompleted value2 = (OnActionCompleted)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionCompleted, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnActionCompleted val = this.m_ActionCompleted;
				OnActionCompleted val2;
				do
				{
					val2 = val;
					OnActionCompleted value2 = (OnActionCompleted)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ActionCompleted, value2, val2);
				}
				while (val != val2);
			}
		}

		public AW320M_0x302A_Plugin()
		{
			iSettings = new Dictionary<int, ISettings>();
			iMessagings = new Dictionary<int, IMessaging>();
			isSystemThemeEditing = true;
			assets = null;
		}

		public void FireActionCompleted(int instance, int actionType)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionCompleted Entered - AW320M", "FireActionCompleted", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW320M_0x302A\\AW320M_0x302A_Plugin.cs", 40);
			}
			this.m_ActionCompleted.Invoke((object)this, instance, actionType);
		}

		public void FireActionProgress(int instance, int actionType, int progress)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionProgress Entered - AW320M", "FireActionProgress", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW320M_0x302A\\AW320M_0x302A_Plugin.cs", 46);
			}
			this.m_ActionProgress.Invoke((object)this, instance, actionType, progress);
		}

		public void FireActionRequired(int instance, int actionType)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireActionRequired Entered - AW320M", "FireActionRequired", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW320M_0x302A\\AW320M_0x302A_Plugin.cs", 52);
			}
			OnActionRequired val2 = this.m_ActionRequired;
			if (val2 != null)
			{
				val2.Invoke((object)this, instance, actionType);
			}
		}

		public string GetCurrentFirmwareVersion(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("GetCurrentFirmwareVersion Entered - AW320M", "GetCurrentFirmwareVersion", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW320M_0x302A\\AW320M_0x302A_Plugin.cs", 58);
			}
			if (iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)iSettings[instance].View).CurrentFirmwareVersion;
			}
			return "";
		}

		public string GetNewFirmwareVersion(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("GetNewFirmwareVersion Entered - AW320M", "GetNewFirmwareVersion", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW320M_0x302A\\AW320M_0x302A_Plugin.cs", 72);
			}
			if (iSettings.ContainsKey(instance))
			{
				return ((MouseSettingsUserControl)(object)iSettings[instance].View).NewFirmwareVersion;
			}
			return "";
		}

		public IAssets LoadAssets(int instance)
		{
			if (assets == null)
			{
				assets = new AW320M_0x302A_Assets((IAFXModelPlugin)(object)this, instance);
			}
			return (IAssets)(object)assets;
		}

		public IMessaging LoadMessaging(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("LoadMessaging Entered - AW320M", "LoadMessaging", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW320M_0x302A\\AW320M_0x302A_Plugin.cs", 96);
			}
			if (!iMessagings.ContainsKey(instance))
			{
				IMessaging val2 = (IMessaging)(object)new AW320M_0x302A_Messaging((IAFXModelPlugin)(object)this, instance);
				iMessagings.Add(instance, val2);
				return val2;
			}
			iMessagings.TryGetValue(instance, out var value);
			return value;
		}

		public ISettings LoadSettings(int instance)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("LoadSettings Entered - AW320M", "LoadSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW320M_0x302A\\AW320M_0x302A_Plugin.cs", 115);
			}
			if (!iSettings.ContainsKey(instance))
			{
				ISettings val2 = (ISettings)(object)new AW320M_0x302A_Settings((IAFXModelPlugin)(object)this, instance);
				iSettings.Add(instance, val2);
				val2.View = (UserControl)(object)new MouseSettingsUserControl((IAFXModelPlugin)(object)this, instance, isSystemThemeEditing);
				return val2;
			}
			iSettings.TryGetValue(instance, out var value);
			return value;
		}

		public void ReportAction(int instance, int action)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ReportAction Entered - AW320M", "ReportAction", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW320M_0x302A\\AW320M_0x302A_Plugin.cs", 135);
			}
			if (iSettings.ContainsKey(instance))
			{
				((MouseSettingsUserControl)(object)iSettings[instance].View).ReportAction(action);
			}
		}

		public void ReportThemeChanged(int instance, bool isSystemTheme)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("ReportThemeChanged Entered - AW320M", "ReportThemeChanged", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW320M_0x302A\\AW320M_0x302A_Plugin.cs", 146);
			}
			if (isSystemThemeEditing != isSystemTheme)
			{
				isSystemThemeEditing = isSystemTheme;
				if (iSettings.ContainsKey(instance))
				{
					((MouseSettingsUserControl)(object)iSettings[instance].View).ReportThemeChanged(isSystemThemeEditing);
				}
			}
		}
	}
}
namespace FX.Mouse.AW320M_0x302A.Classes
{
	public sealed class AW320M_0x302A_Assets : IAssets3, IAssets2, IAssets
	{
		[CompilerGenerated]
		private OnThumbnailChanged m_ThumbnailChanged;

		[CompilerGenerated]
		private OnViewChangeRequested m_ViewChangeRequested;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public int Instance { get; set; }

		public IAFXModelPlugin Plugin { get; set; }

		public event OnThumbnailChanged ThumbnailChanged
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnThumbnailChanged val = this.m_ThumbnailChanged;
				OnThumbnailChanged val2;
				do
				{
					val2 = val;
					OnThumbnailChanged value2 = (OnThumbnailChanged)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ThumbnailChanged, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnThumbnailChanged val = this.m_ThumbnailChanged;
				OnThumbnailChanged val2;
				do
				{
					val2 = val;
					OnThumbnailChanged value2 = (OnThumbnailChanged)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ThumbnailChanged, value2, val2);
				}
				while (val != val2);
			}
		}

		public event OnViewChangeRequested ViewChangeRequested
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnViewChangeRequested val = this.m_ViewChangeRequested;
				OnViewChangeRequested val2;
				do
				{
					val2 = val;
					OnViewChangeRequested value2 = (OnViewChangeRequested)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ViewChangeRequested, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnViewChangeRequested val = this.m_ViewChangeRequested;
				OnViewChangeRequested val2;
				do
				{
					val2 = val;
					OnViewChangeRequested value2 = (OnViewChangeRequested)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_ViewChangeRequested, value2, val2);
				}
				while (val != val2);
			}
		}

		public AW320M_0x302A_Assets(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public UserControl LoadModelUserControl(KeyboardLayout keybdLayout)
		{
			return (UserControl)(object)new AW320M_0x302A_ModelUserControl(Plugin, Instance, this);
		}

		public ViewType GetSupportedViewTypes()
		{
			return (ViewType)193;
		}

		public Image GetViewThumb(ViewType viewType)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Invalid comparison between Unknown and I4
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Expected Obj, but got Unknown
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected Obj, but got Unknown
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected Obj, but got Unknown
			string path = Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().Location).Path);
			string text = (((int)viewType != 1 && (int)viewType != 4 && (int)viewType != 64) ? null : ("ms-appx:///" + Path.GetDirectoryName(path).Replace("\\", "/") + "/FX.Mouse/AW320M_0x302A/Assets/top_thumb.png"));
			if (text != null)
			{
				BitmapImage source = new BitmapImage(new Uri(text));
				return new Image
				{
					Source = (ImageSource)(object)source
				};
			}
			return new Image();
		}

		public void UpdateView(ViewType viewType)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			this.m_ViewChangeRequested.Invoke((object)this, viewType);
		}
	}
	public sealed class AW320M_0x302A_Messaging : IMessagingInternal, IMessaging
	{
		[CompilerGenerated]
		private OnSendMessage m_SendMessage;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		public int Instance { get; set; }

		public IAFXModelPlugin Plugin { get; set; }

		public event MessageRecivedEventHandler MessageRecivedEvent;

		public event OnSendMessage SendMessage
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSendMessage val = this.m_SendMessage;
				OnSendMessage val2;
				do
				{
					val2 = val;
					OnSendMessage value2 = (OnSendMessage)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SendMessage, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSendMessage val = this.m_SendMessage;
				OnSendMessage val2;
				do
				{
					val2 = val;
					OnSendMessage value2 = (OnSendMessage)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SendMessage, value2, val2);
				}
				while (val != val2);
			}
		}

		public AW320M_0x302A_Messaging(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public void FireSendMessage(string message)
		{
			this.m_SendMessage.Invoke((object)this, message);
		}

		public void MessageRecived(string message)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			try
			{
				dispatcherQueue.TryEnqueue((DispatcherQueueHandler)(() =>
				{
					MessageRecivedEvent(this, message);
				}));
			}
			catch (Exception ex)
			{
				ILogger val = logger;
				if (val != null)
				{
					val.WriteError(ex.Message, (string)null, (string)null, "MessageRecived", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW320M_0x302A\\Classes\\AW320M_0x302A_Messaging.cs", 48);
				}
			}
		}
	}
	public sealed class AW320M_0x302A_Settings : ISettingsInternal, ISettings
	{
		[CompilerGenerated]
		private OnSettingChanged m_SettingChanged;

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		public UserControl View { get; set; }

		public int Instance { get; set; }

		public IAFXModelPlugin Plugin { get; set; }

		public event OnSettingChanged SettingChanged
		{
			[CompilerGenerated]
			add
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSettingChanged val = this.m_SettingChanged;
				OnSettingChanged val2;
				do
				{
					val2 = val;
					OnSettingChanged value2 = (OnSettingChanged)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SettingChanged, value2, val2);
				}
				while (val != val2);
			}
			[CompilerGenerated]
			remove
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected Obj, but got Unknown
				OnSettingChanged val = this.m_SettingChanged;
				OnSettingChanged val2;
				do
				{
					val2 = val;
					OnSettingChanged value2 = (OnSettingChanged)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
					val = Interlocked.CompareExchange(ref this.m_SettingChanged, value2, val2);
				}
				while (val != val2);
			}
		}

		public AW320M_0x302A_Settings(IAFXModelPlugin plugin, int instance)
		{
			Instance = instance;
			Plugin = plugin;
		}

		public void FireSettingChanged(IDictionary<string, string> settings)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FireSettingChanged Entered - AW320M", "FireSettingChanged", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW320M_0x302A\\Classes\\AW320M_0x302A_Settings.cs", 34);
			}
			SettingsChangedEventArgs e = new SettingsChangedEventArgs
			{
				Settings = settings
			};
			OnSettingChanged val2 = this.m_SettingChanged;
			if (val2 != null)
			{
				val2.Invoke((object)this, e);
			}
		}

		public IDictionary<string, string> GetSettings()
		{
			return ((MouseSettingsUserControl)(object)View).GetSettings();
		}

		public void LoadDefaults()
		{
			((MouseSettingsUserControl)(object)View).LoadDefaults();
		}

		public void SetSettings(IDictionary<string, string> settings)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("SetSettings Entered - AW320M", "SetSettings", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Mouse\\FX.Mouse\\AW320M_0x302A\\Classes\\AW320M_0x302A_Settings.cs", 53);
			}
			((MouseSettingsUserControl)(object)View).SetSettings(settings);
		}
	}
}
