using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using System.Windows.Input;
using ABI.Microsoft.UI.Composition;
using ABI.Microsoft.UI.Xaml;
using ABI.Microsoft.UI.Xaml.Controls;
using ABI.Microsoft.UI.Xaml.Markup;
using AWCC.Resources.AWCC_Resources_XamlTypeInfo;
using AWCC.Resources.Helpers;
using AWCC.Resources.ThemePropagation;
using FX.DCF.Plugin.Base;
using FX.DCF.Plugin.Base.FX_DCF_Plugin_Base_XamlTypeInfo;
using FX.FEDevice.Common.Delegates;
using FX.FEDevice.Common.Enums;
using FX.FEDevice.Common.Interfaces;
using FX.FEDevice.Common.Model;
using FX.FEDevice.Common.PopupDialogs;
using FX.FEDevice.Resources.Localization;
using LoggerUtility;
using LoggerUtility.Factories;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.XamlTypeInfo;
using WinRT;
using WinRT.FX_FEDevice_CommonGenericHelpers;
using WinRT.FX_FEDevice_CommonVtableClasses;
using Windows.Foundation;
using Windows.Foundation.Metadata;
using Windows.UI;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: TargetFramework(".NETCoreApp,Version=v10.0", FrameworkDisplayName = ".NET 10.0")]
[assembly: AssemblyCompany("FX.FEDevice.Common")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyCopyright("Copyright 2026 Dell Inc. or its subsidiaries. All Rights Reserved.")]
[assembly: AssemblyFileVersion("6.14.104.0")]
[assembly: AssemblyInformationalVersion("6.14.104.0+3c4174dd0ba2ca638f6b039d4344e8de8e9eafc5")]
[assembly: AssemblyProduct("Alienware Command Center")]
[assembly: AssemblyTitle("FX.FEDevice.Common")]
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
namespace WinRT.FX_FEDevice_CommonGenericHelpers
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
			if (type.ToString() == "FX.FEDevice.Resources.Localization.LocaleMarkupExtension")
			{
				return new ComWrappers.ComInterfaceEntry[1]
				{
					new ComWrappers.ComInterfaceEntry
					{
						IID = IMarkupExtensionOverridesMethods.IID,
						Vtable = IMarkupExtensionOverridesMethods.AbiToProjectionVftablePtr
					}
				};
			}
			return null;
		}

		private static string LookupRuntimeClassName(Type type)
		{
			if (type.ToString() == "FX.FEDevice.Resources.Localization.LocaleMarkupExtension")
			{
				return "Microsoft.UI.Xaml.Markup.IMarkupExtensionOverrides";
			}
			return null;
		}
	}
}
namespace WinRT.FX_FEDevice_CommonVtableClasses
{
	internal sealed class FX_FEDevice_Common_PopupDialogs_FactoryResetContentDialogWinRTTypeDetails : IWinRTExposedTypeDetails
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
					IID = IContentControlOverridesMethods.IID,
					Vtable = IContentControlOverridesMethods.AbiToProjectionVftablePtr
				},
				new ComWrappers.ComInterfaceEntry
				{
					IID = IComponentConnectorMethods.IID,
					Vtable = IComponentConnectorMethods.AbiToProjectionVftablePtr
				}
			};
		}
	}
	internal sealed class FX_FEDevice_Common_FX_FEDevice_Common_XamlTypeInfo_XamlMemberWinRTTypeDetails : IWinRTExposedTypeDetails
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
	internal sealed class FX_FEDevice_Common_FX_FEDevice_Common_XamlTypeInfo_XamlSystemBaseTypeWinRTTypeDetails : IWinRTExposedTypeDetails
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
	internal sealed class FX_FEDevice_Common_FX_FEDevice_Common_XamlTypeInfo_XamlMetaDataProviderWinRTTypeDetails : IWinRTExposedTypeDetails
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
}
namespace FX.FEDevice.Common.FX_FEDevice_Common_XamlTypeInfo
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IXamlMetadataProvider")]
	[WinRTExposedType(typeof(FX_FEDevice_Common_FX_FEDevice_Common_XamlTypeInfo_XamlMetaDataProviderWinRTTypeDetails))]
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
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Expected Obj, but got Unknown
				if (_otherProviders == null)
				{
					List<IXamlMetadataProvider> list = new List<IXamlMetadataProvider>();
					IXamlMetadataProvider item = (IXamlMetadataProvider)new XamlControlsXamlMetaDataProvider();
					list.Add(item);
					item = (IXamlMetadataProvider)new XamlMetaDataProvider();
					list.Add(item);
					item = (IXamlMetadataProvider)new XamlMetaDataProvider();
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
			_typeNameTable = new string[21];
			_typeNameTable[0] = "FX.FEDevice.Resources.Localization.LocaleMarkupExtension";
			_typeNameTable[1] = "Microsoft.UI.Xaml.Markup.MarkupExtension";
			_typeNameTable[2] = "String";
			_typeNameTable[3] = "Microsoft.UI.Xaml.Controls.ProgressRing";
			_typeNameTable[4] = "Microsoft.UI.Xaml.Controls.Control";
			_typeNameTable[5] = "Boolean";
			_typeNameTable[6] = "Double";
			_typeNameTable[7] = "Microsoft.UI.Xaml.Controls.ProgressRingTemplateSettings";
			_typeNameTable[8] = "Microsoft.UI.Xaml.DependencyObject";
			_typeNameTable[9] = "Microsoft.UI.Xaml.Controls.ProgressBar";
			_typeNameTable[10] = "Microsoft.UI.Xaml.Controls.Primitives.RangeBase";
			_typeNameTable[11] = "Microsoft.UI.Xaml.Controls.ProgressBarTemplateSettings";
			_typeNameTable[12] = "FX.FEDevice.Common.PopupDialogs.DonglePairingContentDialog";
			_typeNameTable[13] = "Microsoft.UI.Xaml.Controls.ContentDialog";
			_typeNameTable[14] = "Microsoft.UI.Xaml.Controls.ContentControl";
			_typeNameTable[15] = "FX.FEDevice.Common.PopupDialogs.FactoryResetContentDialog";
			_typeNameTable[16] = "FX.FEDevice.Common.PopupDialogs.FirmwareUpdateContentDialog";
			_typeNameTable[17] = "Microsoft.UI.Xaml.Controls.TreeViewNode";
			_typeNameTable[18] = "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.TreeViewNode>";
			_typeNameTable[19] = "Object";
			_typeNameTable[20] = "Int32";
			_typeTable = new Type[21];
			_typeTable[0] = typeof(LocaleMarkupExtension);
			_typeTable[1] = typeof(MarkupExtension);
			_typeTable[2] = typeof(string);
			_typeTable[3] = typeof(ProgressRing);
			_typeTable[4] = typeof(Control);
			_typeTable[5] = typeof(bool);
			_typeTable[6] = typeof(double);
			_typeTable[7] = typeof(ProgressRingTemplateSettings);
			_typeTable[8] = typeof(DependencyObject);
			_typeTable[9] = typeof(ProgressBar);
			_typeTable[10] = typeof(RangeBase);
			_typeTable[11] = typeof(ProgressBarTemplateSettings);
			_typeTable[12] = typeof(DonglePairingContentDialog);
			_typeTable[13] = typeof(ContentDialog);
			_typeTable[14] = typeof(ContentControl);
			_typeTable[15] = typeof(FactoryResetContentDialog);
			_typeTable[16] = typeof(FirmwareUpdateContentDialog);
			_typeTable[17] = typeof(TreeViewNode);
			_typeTable[18] = typeof(IList<TreeViewNode>);
			_typeTable[19] = typeof(object);
			_typeTable[20] = typeof(int);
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

		private object Activate_0_LocaleMarkupExtension()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			return (object)new LocaleMarkupExtension();
		}

		private object Activate_3_ProgressRing()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			return (object)new ProgressRing();
		}

		private object Activate_9_ProgressBar()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			return (object)new ProgressBar();
		}

		private object Activate_17_TreeViewNode()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			return (object)new TreeViewNode();
		}

		private void StaticInitializer_0_LocaleMarkupExtension()
		{
			RuntimeHelpers.RunClassConstructor(typeof(LocaleMarkupExtension).TypeHandle);
		}

		private void StaticInitializer_3_ProgressRing()
		{
			RuntimeHelpers.RunClassConstructor(typeof(ProgressRing).TypeHandle);
		}

		private void StaticInitializer_7_ProgressRingTemplateSettings()
		{
			RuntimeHelpers.RunClassConstructor(typeof(ProgressRingTemplateSettings).TypeHandle);
		}

		private void StaticInitializer_9_ProgressBar()
		{
			RuntimeHelpers.RunClassConstructor(typeof(ProgressBar).TypeHandle);
		}

		private void StaticInitializer_11_ProgressBarTemplateSettings()
		{
			RuntimeHelpers.RunClassConstructor(typeof(ProgressBarTemplateSettings).TypeHandle);
		}

		private void StaticInitializer_12_DonglePairingContentDialog()
		{
			RuntimeHelpers.RunClassConstructor(typeof(DonglePairingContentDialog).TypeHandle);
		}

		private void StaticInitializer_15_FactoryResetContentDialog()
		{
			RuntimeHelpers.RunClassConstructor(typeof(FactoryResetContentDialog).TypeHandle);
		}

		private void StaticInitializer_16_FirmwareUpdateContentDialog()
		{
			RuntimeHelpers.RunClassConstructor(typeof(FirmwareUpdateContentDialog).TypeHandle);
		}

		private void StaticInitializer_17_TreeViewNode()
		{
			RuntimeHelpers.RunClassConstructor(typeof(TreeViewNode).TypeHandle);
		}

		private void StaticInitializer_18_IList()
		{
			RuntimeHelpers.RunClassConstructor(typeof(IList<TreeViewNode>).TypeHandle);
		}

		private void VectorAdd_18_IList(object instance, object item)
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
			{
				XamlUserType xamlUserType10 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Markup.MarkupExtension"));
				xamlUserType10.Activator = Activate_0_LocaleMarkupExtension;
				xamlUserType10.StaticInitializer = StaticInitializer_0_LocaleMarkupExtension;
				xamlUserType10.AddMemberName("Key");
				xamlUserType10.SetIsMarkupExtension();
				result = xamlUserType10;
				break;
			}
			case 1:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 2:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 3:
			{
				XamlUserType xamlUserType9 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
				xamlUserType9.Activator = Activate_3_ProgressRing;
				xamlUserType9.StaticInitializer = StaticInitializer_3_ProgressRing;
				xamlUserType9.AddMemberName("IsActive");
				xamlUserType9.AddMemberName("IsIndeterminate");
				xamlUserType9.AddMemberName("Maximum");
				xamlUserType9.AddMemberName("Minimum");
				xamlUserType9.AddMemberName("TemplateSettings");
				xamlUserType9.AddMemberName("Value");
				result = xamlUserType9;
				break;
			}
			case 4:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 5:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 6:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 7:
			{
				XamlUserType xamlUserType8 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
				xamlUserType8.StaticInitializer = StaticInitializer_7_ProgressRingTemplateSettings;
				xamlUserType8.SetIsReturnTypeStub();
				result = xamlUserType8;
				break;
			}
			case 8:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 9:
			{
				XamlUserType xamlUserType7 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Primitives.RangeBase"));
				xamlUserType7.Activator = Activate_9_ProgressBar;
				xamlUserType7.StaticInitializer = StaticInitializer_9_ProgressBar;
				xamlUserType7.AddMemberName("IsIndeterminate");
				xamlUserType7.AddMemberName("ShowError");
				xamlUserType7.AddMemberName("ShowPaused");
				xamlUserType7.AddMemberName("TemplateSettings");
				result = xamlUserType7;
				break;
			}
			case 10:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 11:
			{
				XamlUserType xamlUserType6 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
				xamlUserType6.StaticInitializer = StaticInitializer_11_ProgressBarTemplateSettings;
				xamlUserType6.SetIsReturnTypeStub();
				result = xamlUserType6;
				break;
			}
			case 12:
			{
				XamlUserType xamlUserType5 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ContentDialog"));
				xamlUserType5.StaticInitializer = StaticInitializer_12_DonglePairingContentDialog;
				xamlUserType5.SetIsLocalType();
				result = xamlUserType5;
				break;
			}
			case 13:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 14:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 15:
			{
				XamlUserType xamlUserType4 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ContentDialog"));
				xamlUserType4.StaticInitializer = StaticInitializer_15_FactoryResetContentDialog;
				xamlUserType4.SetIsLocalType();
				result = xamlUserType4;
				break;
			}
			case 16:
			{
				XamlUserType xamlUserType3 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ContentDialog"));
				xamlUserType3.StaticInitializer = StaticInitializer_16_FirmwareUpdateContentDialog;
				xamlUserType3.SetIsLocalType();
				result = xamlUserType3;
				break;
			}
			case 17:
			{
				XamlUserType xamlUserType2 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
				xamlUserType2.Activator = Activate_17_TreeViewNode;
				xamlUserType2.StaticInitializer = StaticInitializer_17_TreeViewNode;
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
			case 18:
			{
				XamlUserType xamlUserType = new XamlUserType(this, fullName, type, null);
				xamlUserType.StaticInitializer = StaticInitializer_18_IList;
				xamlUserType.CollectionAdd = VectorAdd_18_IList;
				xamlUserType.SetIsReturnTypeStub();
				result = xamlUserType;
				break;
			}
			case 19:
				result = new XamlSystemBaseType(fullName, type);
				break;
			case 20:
				result = new XamlSystemBaseType(fullName, type);
				break;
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

		private object get_1_ProgressRing_IsActive(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((ProgressRing)instance).IsActive;
		}

		private void set_1_ProgressRing_IsActive(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((ProgressRing)instance).IsActive = (bool)Value;
		}

		private object get_2_ProgressRing_IsIndeterminate(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((ProgressRing)instance).IsIndeterminate;
		}

		private void set_2_ProgressRing_IsIndeterminate(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((ProgressRing)instance).IsIndeterminate = (bool)Value;
		}

		private object get_3_ProgressRing_Maximum(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((ProgressRing)instance).Maximum;
		}

		private void set_3_ProgressRing_Maximum(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((ProgressRing)instance).Maximum = (double)Value;
		}

		private object get_4_ProgressRing_Minimum(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((ProgressRing)instance).Minimum;
		}

		private void set_4_ProgressRing_Minimum(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((ProgressRing)instance).Minimum = (double)Value;
		}

		private object get_5_ProgressRing_TemplateSettings(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((ProgressRing)instance).TemplateSettings;
		}

		private object get_6_ProgressRing_Value(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((ProgressRing)instance).Value;
		}

		private void set_6_ProgressRing_Value(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((ProgressRing)instance).Value = (double)Value;
		}

		private object get_7_ProgressBar_IsIndeterminate(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((ProgressBar)instance).IsIndeterminate;
		}

		private void set_7_ProgressBar_IsIndeterminate(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((ProgressBar)instance).IsIndeterminate = (bool)Value;
		}

		private object get_8_ProgressBar_ShowError(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((ProgressBar)instance).ShowError;
		}

		private void set_8_ProgressBar_ShowError(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((ProgressBar)instance).ShowError = (bool)Value;
		}

		private object get_9_ProgressBar_ShowPaused(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((ProgressBar)instance).ShowPaused;
		}

		private void set_9_ProgressBar_ShowPaused(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((ProgressBar)instance).ShowPaused = (bool)Value;
		}

		private object get_10_ProgressBar_TemplateSettings(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((ProgressBar)instance).TemplateSettings;
		}

		private object get_11_TreeViewNode_Children(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TreeViewNode)instance).Children;
		}

		private object get_12_TreeViewNode_Content(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TreeViewNode)instance).Content;
		}

		private void set_12_TreeViewNode_Content(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TreeViewNode)instance).Content = Value;
		}

		private object get_13_TreeViewNode_Depth(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TreeViewNode)instance).Depth;
		}

		private object get_14_TreeViewNode_HasChildren(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TreeViewNode)instance).HasChildren;
		}

		private object get_15_TreeViewNode_HasUnrealizedChildren(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TreeViewNode)instance).HasUnrealizedChildren;
		}

		private void set_15_TreeViewNode_HasUnrealizedChildren(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TreeViewNode)instance).HasUnrealizedChildren = (bool)Value;
		}

		private object get_16_TreeViewNode_IsExpanded(object instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TreeViewNode)instance).IsExpanded;
		}

		private void set_16_TreeViewNode_IsExpanded(object instance, object Value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TreeViewNode)instance).IsExpanded = (bool)Value;
		}

		private object get_17_TreeViewNode_Parent(object instance)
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
			case "Microsoft.UI.Xaml.Controls.ProgressRing.IsActive":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
				xamlMember = new XamlMember(this, "IsActive", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_1_ProgressRing_IsActive;
				xamlMember.Setter = set_1_ProgressRing_IsActive;
				break;
			case "Microsoft.UI.Xaml.Controls.ProgressRing.IsIndeterminate":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
				xamlMember = new XamlMember(this, "IsIndeterminate", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_2_ProgressRing_IsIndeterminate;
				xamlMember.Setter = set_2_ProgressRing_IsIndeterminate;
				break;
			case "Microsoft.UI.Xaml.Controls.ProgressRing.Maximum":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
				xamlMember = new XamlMember(this, "Maximum", "Double");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_3_ProgressRing_Maximum;
				xamlMember.Setter = set_3_ProgressRing_Maximum;
				break;
			case "Microsoft.UI.Xaml.Controls.ProgressRing.Minimum":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
				xamlMember = new XamlMember(this, "Minimum", "Double");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_4_ProgressRing_Minimum;
				xamlMember.Setter = set_4_ProgressRing_Minimum;
				break;
			case "Microsoft.UI.Xaml.Controls.ProgressRing.TemplateSettings":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
				xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.ProgressRingTemplateSettings");
				xamlMember.Getter = get_5_ProgressRing_TemplateSettings;
				xamlMember.SetIsReadOnly();
				break;
			case "Microsoft.UI.Xaml.Controls.ProgressRing.Value":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
				xamlMember = new XamlMember(this, "Value", "Double");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_6_ProgressRing_Value;
				xamlMember.Setter = set_6_ProgressRing_Value;
				break;
			case "Microsoft.UI.Xaml.Controls.ProgressBar.IsIndeterminate":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
				xamlMember = new XamlMember(this, "IsIndeterminate", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_7_ProgressBar_IsIndeterminate;
				xamlMember.Setter = set_7_ProgressBar_IsIndeterminate;
				break;
			case "Microsoft.UI.Xaml.Controls.ProgressBar.ShowError":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
				xamlMember = new XamlMember(this, "ShowError", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_8_ProgressBar_ShowError;
				xamlMember.Setter = set_8_ProgressBar_ShowError;
				break;
			case "Microsoft.UI.Xaml.Controls.ProgressBar.ShowPaused":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
				xamlMember = new XamlMember(this, "ShowPaused", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_9_ProgressBar_ShowPaused;
				xamlMember.Setter = set_9_ProgressBar_ShowPaused;
				break;
			case "Microsoft.UI.Xaml.Controls.ProgressBar.TemplateSettings":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
				xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.ProgressBarTemplateSettings");
				xamlMember.Getter = get_10_ProgressBar_TemplateSettings;
				xamlMember.SetIsReadOnly();
				break;
			case "Microsoft.UI.Xaml.Controls.TreeViewNode.Children":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember = new XamlMember(this, "Children", "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.TreeViewNode>");
				xamlMember.Getter = get_11_TreeViewNode_Children;
				xamlMember.SetIsReadOnly();
				break;
			case "Microsoft.UI.Xaml.Controls.TreeViewNode.Content":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember = new XamlMember(this, "Content", "Object");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_12_TreeViewNode_Content;
				xamlMember.Setter = set_12_TreeViewNode_Content;
				break;
			case "Microsoft.UI.Xaml.Controls.TreeViewNode.Depth":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember = new XamlMember(this, "Depth", "Int32");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_13_TreeViewNode_Depth;
				xamlMember.SetIsReadOnly();
				break;
			case "Microsoft.UI.Xaml.Controls.TreeViewNode.HasChildren":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember = new XamlMember(this, "HasChildren", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_14_TreeViewNode_HasChildren;
				xamlMember.SetIsReadOnly();
				break;
			case "Microsoft.UI.Xaml.Controls.TreeViewNode.HasUnrealizedChildren":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember = new XamlMember(this, "HasUnrealizedChildren", "Boolean");
				xamlMember.Getter = get_15_TreeViewNode_HasUnrealizedChildren;
				xamlMember.Setter = set_15_TreeViewNode_HasUnrealizedChildren;
				break;
			case "Microsoft.UI.Xaml.Controls.TreeViewNode.IsExpanded":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember = new XamlMember(this, "IsExpanded", "Boolean");
				xamlMember.SetIsDependencyProperty();
				xamlMember.Getter = get_16_TreeViewNode_IsExpanded;
				xamlMember.Setter = set_16_TreeViewNode_IsExpanded;
				break;
			case "Microsoft.UI.Xaml.Controls.TreeViewNode.Parent":
				_ = (XamlUserType)(object)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember = new XamlMember(this, "Parent", "Microsoft.UI.Xaml.Controls.TreeViewNode");
				xamlMember.Getter = get_17_TreeViewNode_Parent;
				xamlMember.SetIsReadOnly();
				break;
			}
			return (IXamlMember)(object)xamlMember;
		}
	}
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IXamlType")]
	[WinRTExposedType(typeof(FX_FEDevice_Common_FX_FEDevice_Common_XamlTypeInfo_XamlSystemBaseTypeWinRTTypeDetails))]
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
	[WinRTExposedType(typeof(FX_FEDevice_Common_FX_FEDevice_Common_XamlTypeInfo_XamlSystemBaseTypeWinRTTypeDetails))]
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
	[WinRTExposedType(typeof(FX_FEDevice_Common_FX_FEDevice_Common_XamlTypeInfo_XamlMemberWinRTTypeDetails))]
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
namespace FX.FEDevice.Common.PopupDialogs
{
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
	[WinRTExposedType(typeof(FX_FEDevice_Common_PopupDialogs_FactoryResetContentDialogWinRTTypeDetails))]
	public sealed class DonglePairingContentDialog : ContentDialog, IComponentConnector
	{
		private LocaleHelper localeHelper = LocaleHelper.Instance;

		private IMessagingInternal _iMessaging;

		private static string codeBaseLocation = Assembly.GetExecutingAssembly().Location;

		private static UriBuilder codeBaseUri = new UriBuilder(codeBaseLocation);

		private string unescapeDataAssemblyPath = Uri.UnescapeDataString(codeBaseUri.Path);

		private DispatcherQueue dispatcherQueue = DispatcherQueue.GetForCurrentThread();

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Button BackButton;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Button NextButton;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Button CancelButton;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Button FinishButton;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock Step1Text;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock Step2Text;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image Step1Image;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Image Step2Image;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Grid StartPairingProcess;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock PairingCompletedText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock PairingProcessText;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Button PairingButton;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ProgressRing progressRing;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ProgressBar progressBarUpdateProgress;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockUpdateProgress;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockUpdatestatus;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockUpdateError;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockUpdateDone;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private bool _contentLoaded;

		public DonglePairingContentDialog(IMessagingInternal iMessaging)
		{
			localeHelper.Initialize();
			_iMessaging = iMessaging;
			_contentLoaded = true;
			Uri resourceUri = GetResourceUri("/FX.FEDevice.Common/PopupDialogs/DonglePairingContentDialog.xaml");
			Application.LoadComponent((object)this, resourceUri, (ComponentResourceLocation)1);
			((ContentDialog)this).Opened += OnOpened;
		}

		private Uri GetResourceUri(string relativePath)
		{
			return new Uri("ms-appx:///" + Path.GetDirectoryName(unescapeDataAssemblyPath).Replace("\\", "/") + relativePath);
		}

		private void OnOpened(ContentDialog sender, ContentDialogOpenedEventArgs args)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			if (((UIElement)this).XamlRoot != (XamlRoot)null)
			{
				Size size = ((UIElement)this).XamlRoot.Size;
				((FrameworkElement)this).Width = size.Width;
				size = ((UIElement)this).XamlRoot.Size;
				((FrameworkElement)this).Height = size.Height;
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
					if (message.Contains("response:UpdateFirmware:FileDownloadProgress:"))
					{
						SplitResponseAndUpdateValues(message, "Downloadingdonglefilefromserver", "PROGRESS");
					}
					else if (message.Contains("response:UpdateFirmware:FileExtractProgress:"))
					{
						SplitResponseAndUpdateValues(message, "Preparingfiles", "PROGRESS");
					}
					else if (message.Contains("response:UpdateFirmware:UpdateProgress:"))
					{
						SplitResponseAndUpdateValues(message, "UpdatingDonglePairingProgress", "PROGRESS");
					}
					else if (message.Contains("response:UpdateFirmware:UpdateDone"))
					{
						SplitResponseAndUpdateValues(message, "PairingCompletedText", "DONE");
						((UIElement)FinishButton).Visibility = (Visibility)0;
					}
					else if (message.Contains("response:UpdateFirmware:FileDownloadError:"))
					{
						SplitResponseAndUpdateValues(message, "Downloadfailed", "ERROR");
						((UIElement)FinishButton).Visibility = (Visibility)0;
					}
					else if (message.Contains("response:UpdateFirmware:FileExtractError:"))
					{
						SplitResponseAndUpdateValues(message, "Filespreparationfailed", "ERROR");
						((UIElement)FinishButton).Visibility = (Visibility)0;
					}
					else if (message.Contains("response:UpdateFirmware:UpdateError:"))
					{
						SplitResponseAndUpdateValues(message, "Firmwareupdatefailed", "ERROR");
						((UIElement)FinishButton).Visibility = (Visibility)0;
					}
					else if (message.Contains("response:DongleRemoved:PairingFailed"))
					{
						SplitResponseAndUpdateValues(message, "DongleRemovedPairingFailed", "ERROR");
						((UIElement)FinishButton).Visibility = (Visibility)0;
					}
					else if (message.Contains("response:HeadsetRemoved:PairingFailed"))
					{
						SplitResponseAndUpdateValues(message, "HeadsetRemovedPairingFailed", "ERROR");
						((UIElement)FinishButton).Visibility = (Visibility)0;
					}
					else if (message.Contains("response:HeadsetNotFound:PairingFailed"))
					{
						SplitResponseAndUpdateValues(message, "HeadsetNotFoundPairingFailed", "ERROR");
						((UIElement)FinishButton).Visibility = (Visibility)0;
					}
					else if (message.Contains("response:DonglePairingFailed:PairingFailed"))
					{
						SplitResponseAndUpdateValues(message, "DonglePairingFailed", "ERROR");
						((UIElement)FinishButton).Visibility = (Visibility)0;
					}
					else if (message.Contains("cmd:DeviceConnected") || message.Contains("cmd:DeviceDisconnected"))
					{
						_iMessaging.MessageRecivedEvent -= OnMessageRecivedEvent;
						((ContentDialog)this).Hide();
					}
				}));
			}
			catch (Exception)
			{
			}
		}

		private void SplitResponseAndUpdateValues(string message, string stringKey, string typeOfResponse)
		{
			string[] array = message.Split(':', StringSplitOptions.TrimEntries);
			if (array.Length == 4 && progressRing.IsActive && typeOfResponse.Contains("PROGRESS"))
			{
				((UIElement)textBlockUpdatestatus).Visibility = (Visibility)0;
				textBlockUpdatestatus.Text = localeHelper.GetString(stringKey);
				double num = Convert.ToInt32(array[3]);
				if (((RangeBase)progressBarUpdateProgress).Value >= 100.0 && num < 100.0)
				{
					((RangeBase)progressBarUpdateProgress).Value = 0.0;
				}
				if (num > ((RangeBase)progressBarUpdateProgress).Value)
				{
					((RangeBase)progressBarUpdateProgress).Value = num;
				}
			}
			else if (array.Length == 3 && typeOfResponse.Contains("ERROR"))
			{
				UpdateControlVisibilityAndStatus();
				((UIElement)textBlockUpdateDone).Visibility = (Visibility)1;
				((UIElement)textBlockUpdateError).Visibility = (Visibility)0;
				textBlockUpdateError.Text = localeHelper.GetString(stringKey);
			}
			else if (array.Length == 3 && typeOfResponse.Contains("DONE"))
			{
				UpdateControlVisibilityAndStatus();
				((UIElement)textBlockUpdateDone).Visibility = (Visibility)0;
				textBlockUpdateDone.Text = localeHelper.GetString(stringKey);
			}
		}

		private void UpdateControlVisibilityAndStatus()
		{
			progressRing.IsActive = false;
			((UIElement)progressRing).Visibility = (Visibility)1;
			((UIElement)progressBarUpdateProgress).Visibility = (Visibility)1;
			((UIElement)textBlockUpdateProgress).Visibility = (Visibility)1;
			((UIElement)textBlockUpdatestatus).Visibility = (Visibility)1;
			((ContentDialog)this).IsPrimaryButtonEnabled = true;
		}

		private void FinishClick(object sender, RoutedEventArgs e)
		{
			_iMessaging.FireSendMessage("cmd:DonglePairingFinished");
			((ContentDialog)this).Hide();
		}

		private void StartPairingClick(object sender, RoutedEventArgs e)
		{
			((UIElement)PairingProcessText).Visibility = (Visibility)1;
			((UIElement)PairingButton).Visibility = (Visibility)1;
			((UIElement)BackButton).Visibility = (Visibility)1;
			((UIElement)NextButton).Visibility = (Visibility)1;
			((UIElement)CancelButton).Visibility = (Visibility)1;
			((UIElement)progressRing).Visibility = (Visibility)0;
			((UIElement)progressBarUpdateProgress).Visibility = (Visibility)0;
			((UIElement)textBlockUpdateProgress).Visibility = (Visibility)0;
			((UIElement)textBlockUpdatestatus).Visibility = (Visibility)0;
			((UIElement)textBlockUpdateError).Visibility = (Visibility)0;
			((UIElement)textBlockUpdateDone).Visibility = (Visibility)0;
			_iMessaging.MessageRecivedEvent += OnMessageRecivedEvent;
			_iMessaging.FireSendMessage("cmd:PerformDonglePairing");
		}

		private void BackClick(object sender, RoutedEventArgs e)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			if ((int)((UIElement)Step2Image).Visibility == 0)
			{
				((UIElement)Step2Image).Visibility = (Visibility)1;
				((UIElement)Step2Text).Visibility = (Visibility)1;
				((UIElement)Step1Image).Visibility = (Visibility)0;
				((UIElement)Step1Text).Visibility = (Visibility)0;
				((Control)BackButton).IsEnabled = false;
				((UIElement)BackButton).Opacity = 0.5;
			}
			else if ((int)((UIElement)StartPairingProcess).Visibility == 0)
			{
				((UIElement)StartPairingProcess).Visibility = (Visibility)1;
				((UIElement)Step2Image).Visibility = (Visibility)0;
				((UIElement)Step2Text).Visibility = (Visibility)0;
				((Control)NextButton).IsEnabled = true;
				((UIElement)NextButton).Opacity = 1.0;
			}
		}

		private void NextClick(object sender, RoutedEventArgs e)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			if ((int)((UIElement)Step1Image).Visibility == 0)
			{
				((UIElement)Step1Image).Visibility = (Visibility)1;
				((UIElement)Step1Text).Visibility = (Visibility)1;
				((UIElement)Step2Image).Visibility = (Visibility)0;
				((UIElement)Step2Text).Visibility = (Visibility)0;
				((Control)BackButton).IsEnabled = true;
				((UIElement)BackButton).Opacity = 1.0;
			}
			else if ((int)((UIElement)Step2Image).Visibility == 0)
			{
				((UIElement)Step2Image).Visibility = (Visibility)1;
				((UIElement)Step2Text).Visibility = (Visibility)1;
				((UIElement)StartPairingProcess).Visibility = (Visibility)0;
				((Control)NextButton).IsEnabled = false;
				((UIElement)NextButton).Opacity = 0.5;
			}
		}

		private void CancelClick(object sender, RoutedEventArgs e)
		{
			((ContentDialog)this).Hide();
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("ms-appx:///FX.FEDevice.Common/PopupDialogs/DonglePairingContentDialog.xaml");
				Application.LoadComponent((object)this, uri, (ComponentResourceLocation)1);
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void Connect(int connectionId, object target)
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Expected Obj, but got Unknown
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Expected Obj, but got Unknown
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Expected Obj, but got Unknown
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Expected Obj, but got Unknown
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Expected Obj, but got Unknown
			switch (connectionId)
			{
			case 2:
				BackButton = CastExtensions.As<Button>(target);
				((ButtonBase)BackButton).Click += BackClick;
				break;
			case 3:
				NextButton = CastExtensions.As<Button>(target);
				((ButtonBase)NextButton).Click += NextClick;
				break;
			case 4:
				CancelButton = CastExtensions.As<Button>(target);
				((ButtonBase)CancelButton).Click += CancelClick;
				break;
			case 5:
				FinishButton = CastExtensions.As<Button>(target);
				((ButtonBase)FinishButton).Click += FinishClick;
				break;
			case 6:
				Step1Text = CastExtensions.As<TextBlock>(target);
				break;
			case 7:
				Step2Text = CastExtensions.As<TextBlock>(target);
				break;
			case 8:
				Step1Image = CastExtensions.As<Image>(target);
				break;
			case 9:
				Step2Image = CastExtensions.As<Image>(target);
				break;
			case 10:
				StartPairingProcess = CastExtensions.As<Grid>(target);
				break;
			case 11:
				PairingCompletedText = CastExtensions.As<TextBlock>(target);
				break;
			case 12:
				PairingProcessText = CastExtensions.As<TextBlock>(target);
				break;
			case 13:
				PairingButton = CastExtensions.As<Button>(target);
				((ButtonBase)PairingButton).Click += StartPairingClick;
				break;
			case 14:
				progressRing = CastExtensions.As<ProgressRing>(target);
				break;
			case 15:
				progressBarUpdateProgress = CastExtensions.As<ProgressBar>(target);
				break;
			case 16:
				textBlockUpdateProgress = CastExtensions.As<TextBlock>(target);
				break;
			case 17:
				textBlockUpdatestatus = CastExtensions.As<TextBlock>(target);
				break;
			case 18:
				textBlockUpdateError = CastExtensions.As<TextBlock>(target);
				break;
			case 19:
				textBlockUpdateDone = CastExtensions.As<TextBlock>(target);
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
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
	[WinRTExposedType(typeof(FX_FEDevice_Common_PopupDialogs_FactoryResetContentDialogWinRTTypeDetails))]
	public sealed class FactoryResetContentDialog : ContentDialog, IComponentConnector
	{
		private LocaleHelper localeHelper = LocaleHelper.Instance;

		private IMessagingInternal _iMessaging;

		private bool _bShowResetCompleteMsg;

		private static string codeBaseLocation = Assembly.GetExecutingAssembly().Location;

		private static UriBuilder codeBaseUri = new UriBuilder(codeBaseLocation);

		private string unescapeDataAssemblyPath = Uri.UnescapeDataString(codeBaseUri.Path);

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockStatusLine;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private bool _contentLoaded;

		public FactoryResetContentDialog(IMessagingInternal iMessaging, bool bShowResetCompleteMsg)
		{
			localeHelper.Initialize();
			_iMessaging = iMessaging;
			_bShowResetCompleteMsg = bShowResetCompleteMsg;
			_iMessaging.MessageRecivedEvent += OnMessageRecivedEvent;
			((ContentDialog)this).Closing += OnClosing;
			((ContentDialog)this).Opened += OnOpened;
			_contentLoaded = true;
			Uri resourceUri = GetResourceUri("/FX.FEDevice.Common/PopupDialogs/FactoryResetContentDialog.xaml");
			Application.LoadComponent((object)this, resourceUri, (ComponentResourceLocation)1);
			((ContentDialog)this).Title = localeHelper.GetString("RestoreFactoryDefaults.Content");
			((ContentDialog)this).PrimaryButtonText = localeHelper.GetString("OK");
			((ContentDialog)this).SecondaryButtonText = localeHelper.GetString("Cancel");
			textBlockStatusLine.Text = localeHelper.GetString("RestoreFactoryDefaultsConform");
		}

		private Uri GetResourceUri(string relativePath)
		{
			return new Uri("ms-appx:///" + Path.GetDirectoryName(unescapeDataAssemblyPath).Replace("\\", "/") + relativePath);
		}

		private void OnOpened(ContentDialog sender, ContentDialogOpenedEventArgs args)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			if (((UIElement)this).XamlRoot != (XamlRoot)null)
			{
				Size size = ((UIElement)this).XamlRoot.Size;
				((FrameworkElement)this).Width = size.Width;
				size = ((UIElement)this).XamlRoot.Size;
				((FrameworkElement)this).Height = size.Height;
			}
		}

		private void OnMessageRecivedEvent(object sender, string message)
		{
			if (message.Contains("cmd:DeviceConnected") || message.Contains("cmd:DeviceDisconnected"))
			{
				CloseDialog();
			}
			else
			{
				if (!message.Contains("response:ResetDevice"))
				{
					return;
				}
				if (_bShowResetCompleteMsg)
				{
					((ContentDialog)this).IsSecondaryButtonEnabled = false;
					if (!message.Contains("NoRestartRequired"))
					{
						textBlockStatusLine.Text = localeHelper.GetString("RestoreFactoryDefaultsComplete");
					}
					else
					{
						textBlockStatusLine.Text = localeHelper.GetString("RestoreFactoryDefaultsCompleted");
					}
					((ContentDialog)this).IsPrimaryButtonEnabled = true;
				}
				else
				{
					CloseDialog();
				}
			}
		}

		private void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
		{
			if (((ContentDialog)this).IsSecondaryButtonEnabled)
			{
				((ContentDialog)this).SecondaryButtonText = "";
				((ContentDialog)this).IsPrimaryButtonEnabled = false;
				_iMessaging.FireSendMessage("cmd:ResetDevice");
			}
			else
			{
				CloseDialog();
			}
		}

		private void ContentDialog_SecondaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
		{
			CloseDialog();
		}

		private void OnClosing(ContentDialog sender, ContentDialogClosingEventArgs args)
		{
			if (((ContentDialog)this).IsSecondaryButtonEnabled)
			{
				args.Cancel = true;
			}
			else
			{
				_iMessaging.MessageRecivedEvent -= OnMessageRecivedEvent;
			}
		}

		private void CloseDialog()
		{
			((ContentDialog)this).IsSecondaryButtonEnabled = false;
			((ContentDialog)this).Hide();
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("ms-appx:///FX.FEDevice.Common/PopupDialogs/FactoryResetContentDialog.xaml");
				Application.LoadComponent((object)this, uri, (ComponentResourceLocation)1);
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 1:
			{
				ContentDialog val = CastExtensions.As<ContentDialog>(target);
				val.PrimaryButtonClick += ContentDialog_PrimaryButtonClick;
				val.SecondaryButtonClick += ContentDialog_SecondaryButtonClick;
				break;
			}
			case 16:
				textBlockStatusLine = CastExtensions.As<TextBlock>(target);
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
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
	[WinRTExposedType(typeof(FX_FEDevice_Common_PopupDialogs_FactoryResetContentDialogWinRTTypeDetails))]
	public sealed class FirmwareUpdateContentDialog : ContentDialog, IComponentConnector
	{
		private enum COMBINED_FW_EXIT_CODE
		{
			DONGLE_NOT_CONNECTED = 12,
			DEVICE_NOT_CONNECTED,
			DEVICE_AND_DONGLE_NOT_CONNECTED,
			DONGLE_UNPLUGGED,
			DEVICE_UNPLUGGED,
			DONGLE_FW_UPDATE_FAILED_UNKNOWN,
			DEVICE_FE_UPDATE_FAILED_UNKNOWN,
			DEVICE_NOT_POWEREDOFF
		}

		private LocaleHelper localeHelper = LocaleHelper.Instance;

		private IMessagingInternal _iMessaging;

		private static string codeBaseLocation = Assembly.GetExecutingAssembly().Location;

		private static UriBuilder codeBaseUri = new UriBuilder(codeBaseLocation);

		private string unescapeDataAssemblyPath = Uri.UnescapeDataString(codeBaseUri.Path);

		private bool _isUpdatingWirelessDevice;

		private readonly string _modelType;

		private const string ProHDeviceModelName = "0xA529_AWProHeadsetDongle";

		private const string String_Empty = "";

		private const string InvalidFirmwareFile = "InvalidFirmwareFile";

		protected static readonly ILogger logger = LoggerFactory.LoggerInstance;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ProgressRing progressRing;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private Border borderUpdateProgress;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockUpdateProgress;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockUpdatestatus;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockUpdateError;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private TextBlock textBlockUpdateDone;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private ProgressBar progressBarUpdateProgress;

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		private bool _contentLoaded;

		public FirmwareUpdateContentDialog(IMessagingInternal iMessaging, bool isUpdatingWirelessDevice, string modelType = "")
		{
			localeHelper.Initialize();
			_iMessaging = iMessaging;
			_isUpdatingWirelessDevice = isUpdatingWirelessDevice;
			_modelType = modelType;
			_iMessaging.MessageRecivedEvent += OnMessageRecivedEvent;
			((ContentDialog)this).Opened += onOpened;
			_contentLoaded = true;
			Uri resourceUri = GetResourceUri("/FX.FEDevice.Common/PopupDialogs/FirmwareUpdateContentDialog.xaml");
			Application.LoadComponent((object)this, resourceUri, (ComponentResourceLocation)1);
			((ContentDialog)this).Title = localeHelper.GetString("Updatingfirmware");
			((ContentDialog)this).PrimaryButtonText = localeHelper.GetString("OK");
			((ContentDialog)this).IsPrimaryButtonEnabled = false;
		}

		private Uri GetResourceUri(string relativePath)
		{
			return new Uri("ms-appx:///" + Path.GetDirectoryName(unescapeDataAssemblyPath).Replace("\\", "/") + relativePath);
		}

		private void OnMessageRecivedEvent(object sender, string message)
		{
			if (message.Contains("response:UpdateFirmware:FileDownloadProgress:"))
			{
				SplitResponseAndUpdateValues(message, "Downloadingfirmwarefilefromserver", "PROGRESS");
			}
			else if (message.Contains("response:UpdateFirmware:FileExtractProgress:"))
			{
				SplitResponseAndUpdateValues(message, "Preparingfiles", "PROGRESS");
			}
			else if (message.Contains("response:UpdateFirmware:UpdateProgress:"))
			{
				if (_modelType == "0xA529_AWProHeadsetDongle")
				{
					SplitResponseAndUpdateValues(message, "UpdatingfirmwareProgressProH", "PROGRESS");
				}
				else
				{
					SplitResponseAndUpdateValues(message, "UpdatingfirmwareProgress", "PROGRESS");
				}
			}
			else if (message.Contains("response:UpdateFirmware:UpdateDone"))
			{
				SplitResponseAndUpdateValues(message, "Firmwareupdatedsuccessfully", "DONE");
			}
			else if (message.Contains("response:UpdateFirmware:FileDownloadError:"))
			{
				SplitResponseAndUpdateValues(message, "Downloadfailed", "ERROR");
			}
			else if (message.Contains("response:UpdateFirmware:FileExtractError:"))
			{
				SplitResponseAndUpdateValues(message, "Filespreparationfailed", "ERROR");
			}
			else if (message.Contains("response:UpdateFirmware:UpdateError:"))
			{
				SplitResponseAndUpdateValues(message, "Firmwareupdatefailed", "ERROR");
			}
			else if (message.Contains("response:UpdateFirmware:InvalidFirmwareFile:"))
			{
				SplitResponseAndUpdateValues(message, "InvalidFirmwareFile", "ERROR");
				((ContentDialog)this).Title = localeHelper.GetString("FirmwareUpdateFailedHeader");
			}
			else if (message.Contains("cmd:DeviceConnected") || message.Contains("cmd:DeviceDisconnected"))
			{
				_iMessaging.MessageRecivedEvent -= OnMessageRecivedEvent;
				((ContentDialog)this).Hide();
			}
			else if (message.Contains("response:UpdateFirmware:DeviceNotPoweredOff:") && message.Split(":").Length == 4)
			{
				SplitResponseAndUpdateValues(message, "CombinedFWDeviceIsNotPoweredOff", "ERROR");
			}
		}

		private void SplitResponseAndUpdateValues(string message, string stringKey, string typeOfResponse)
		{
			string[] array = message.Split(':', StringSplitOptions.TrimEntries);
			if (array.Length == 4 && progressRing.IsActive && typeOfResponse.Contains("PROGRESS"))
			{
				((UIElement)textBlockUpdatestatus).Visibility = (Visibility)0;
				textBlockUpdatestatus.Text = localeHelper.GetString(stringKey);
				double num = Convert.ToInt32(array[3]);
				if (((RangeBase)progressBarUpdateProgress).Value >= 100.0 && num < 100.0)
				{
					((RangeBase)progressBarUpdateProgress).Value = 0.0;
				}
				if (num > ((RangeBase)progressBarUpdateProgress).Value)
				{
					((RangeBase)progressBarUpdateProgress).Value = num;
				}
			}
			else if (array.Length == 4 && typeOfResponse.Contains("ERROR"))
			{
				UpdateControlVisibilityAndStatus();
				((UIElement)textBlockUpdateDone).Visibility = (Visibility)1;
				((UIElement)textBlockUpdateError).Visibility = (Visibility)0;
				if (stringKey == "InvalidFirmwareFile")
				{
					textBlockUpdateError.Text = UpdateFWErrorMsgAsPerErrorCode(string.Format(localeHelper.GetString(stringKey), array[3]), string.Empty);
				}
				else
				{
					textBlockUpdateError.Text = UpdateFWErrorMsgAsPerErrorCode(localeHelper.GetString(stringKey) + array[3], array[3]);
				}
			}
			else if (array.Length == 3 && typeOfResponse.Contains("DONE"))
			{
				UpdateControlVisibilityAndStatus();
				((UIElement)textBlockUpdateDone).Visibility = (Visibility)0;
				textBlockUpdateDone.Text = localeHelper.GetString(stringKey);
			}
		}

		private string UpdateFWErrorMsgAsPerErrorCode(string orignalMsg, string errorCode)
		{
			ILogger val = logger;
			if (val != null)
			{
				val.WriteLine("FirmwareUpdateContentDialog -> UpdateFWErrorMsgAsPerErrorCode -> orignalMsg : " + orignalMsg + " exitCode : " + errorCode, "UpdateFWErrorMsgAsPerErrorCode", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Common\\FX.FEDevice.Common\\PopupDialogs\\FirmwareUpdateContentDialog.xaml.cs", 171);
			}
			string text = orignalMsg;
			try
			{
				if (int.TryParse(errorCode, out var result))
				{
					switch ((COMBINED_FW_EXIT_CODE)result)
					{
					case COMBINED_FW_EXIT_CODE.DONGLE_NOT_CONNECTED:
						text = localeHelper.GetString("CombinedFWDongleNotConnected") + errorCode;
						break;
					case COMBINED_FW_EXIT_CODE.DEVICE_UNPLUGGED:
						text = localeHelper.GetString("CombinedFWDeviceUnplugged") + errorCode;
						break;
					case COMBINED_FW_EXIT_CODE.DEVICE_NOT_CONNECTED:
						text = localeHelper.GetString("CombinedFWDeviceNotConnected") + errorCode;
						break;
					case COMBINED_FW_EXIT_CODE.DEVICE_AND_DONGLE_NOT_CONNECTED:
						text = localeHelper.GetString("CombinedFWDeviceAndDongleNotConnected") + errorCode;
						break;
					case COMBINED_FW_EXIT_CODE.DONGLE_UNPLUGGED:
						text = localeHelper.GetString("CombinedFWDongleUnplugged") + errorCode;
						break;
					case COMBINED_FW_EXIT_CODE.DONGLE_FW_UPDATE_FAILED_UNKNOWN:
					case COMBINED_FW_EXIT_CODE.DEVICE_FE_UPDATE_FAILED_UNKNOWN:
						text = localeHelper.GetString("CombinedFWUpdateFailedUnknown") + errorCode;
						break;
					case COMBINED_FW_EXIT_CODE.DEVICE_NOT_POWEREDOFF:
						text = localeHelper.GetString("CombinedFWDeviceIsNotPoweredOff") + errorCode;
						break;
					}
					ILogger val2 = logger;
					if (val2 != null)
					{
						val2.WriteLine("FirmwareUpdateContentDialog -> UpdateFWErrorMsgAsPerErrorCode -> updatedMsg : " + text + " exitCode : " + result, "UpdateFWErrorMsgAsPerErrorCode", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Common\\FX.FEDevice.Common\\PopupDialogs\\FirmwareUpdateContentDialog.xaml.cs", 205);
					}
				}
			}
			catch (Exception ex)
			{
				ILogger val3 = logger;
				if (val3 != null)
				{
					val3.WriteError("FirmwareUpdateContentDialog -> UpdateFWErrorMsgAsPerErrorCode -> Exception.Message : " + ex.Message, (string)null, (string)null, "UpdateFWErrorMsgAsPerErrorCode", "C:\\home\\runner\\_work\\archon-peripherals\\archon-peripherals\\Archon-Peripherals\\FXFrontEndPlugins\\Common\\FX.FEDevice.Common\\PopupDialogs\\FirmwareUpdateContentDialog.xaml.cs", 210);
				}
			}
			return text;
		}

		private void UpdateControlVisibilityAndStatus()
		{
			progressRing.IsActive = false;
			((UIElement)progressRing).Visibility = (Visibility)1;
			((UIElement)progressBarUpdateProgress).Visibility = (Visibility)1;
			((UIElement)textBlockUpdateProgress).Visibility = (Visibility)1;
			((UIElement)textBlockUpdatestatus).Visibility = (Visibility)1;
			((ContentDialog)this).IsPrimaryButtonEnabled = true;
		}

		private void onOpened(ContentDialog sender, ContentDialogOpenedEventArgs args)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			if (((UIElement)this).XamlRoot != (XamlRoot)null)
			{
				Size size = ((UIElement)this).XamlRoot.Size;
				((FrameworkElement)this).Width = size.Width;
				size = ((UIElement)this).XamlRoot.Size;
				((FrameworkElement)this).Height = size.Height;
			}
			if (_isUpdatingWirelessDevice)
			{
				_iMessaging.FireSendMessage("cmd:UpdateFirmwareWirelessDevice");
			}
			else
			{
				_iMessaging.FireSendMessage("cmd:UpdateFirmware");
			}
		}

		private void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
		{
			_iMessaging.MessageRecivedEvent -= OnMessageRecivedEvent;
			_iMessaging.FireSendMessage("cmd:UpdateFirmwareDone");
			((ContentDialog)this).Hide();
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void InitializeComponent()
		{
			if (!_contentLoaded)
			{
				_contentLoaded = true;
				Uri uri = new Uri("ms-appx:///FX.FEDevice.Common/PopupDialogs/FirmwareUpdateContentDialog.xaml");
				Application.LoadComponent((object)this, uri, (ComponentResourceLocation)1);
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 1:
				CastExtensions.As<ContentDialog>(target).PrimaryButtonClick += ContentDialog_PrimaryButtonClick;
				break;
			case 16:
				progressRing = CastExtensions.As<ProgressRing>(target);
				break;
			case 17:
				borderUpdateProgress = CastExtensions.As<Border>(target);
				break;
			case 18:
				textBlockUpdateProgress = CastExtensions.As<TextBlock>(target);
				break;
			case 19:
				textBlockUpdatestatus = CastExtensions.As<TextBlock>(target);
				break;
			case 20:
				textBlockUpdateError = CastExtensions.As<TextBlock>(target);
				break;
			case 21:
				textBlockUpdateDone = CastExtensions.As<TextBlock>(target);
				break;
			case 22:
				progressBarUpdateProgress = CastExtensions.As<ProgressBar>(target);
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
}
namespace FX.FEDevice.Common.Model
{
	public class BatteryBluetoothProperties
	{
		public bool IsBluetoothSupported { get; }

		public bool IsBatteryInfoBTModeSupported { get; }

		public bool IsBatterySaverModeSupported { get; }

		public bool IsBatteryChargingSupported { get; }

		public bool IsBatteryQuickChargingSupported { get; }

		public int BatterySaverModeDefaultThreshold { get; set; }

		public BatteryBluetoothProperties(bool isBluetoothSupported, bool isBatteryInfoBTModeSupported, bool isBatterySaverModeSupported, bool isBatteryChargingSupported, bool isBatteryQuickChargingSupported, int batterySaverModeDefaultThreshold)
		{
			IsBluetoothSupported = isBluetoothSupported;
			IsBatteryInfoBTModeSupported = isBatteryInfoBTModeSupported;
			IsBatterySaverModeSupported = isBatterySaverModeSupported;
			IsBatteryChargingSupported = isBatteryChargingSupported;
			IsBatteryQuickChargingSupported = isBatteryQuickChargingSupported;
			BatterySaverModeDefaultThreshold = batterySaverModeDefaultThreshold;
		}
	}
	public class BatteryTextIconSizeMargin
	{
		public double TextFontSize { get; set; }

		public double BatteryIconHeight { get; set; }

		public double BatteryIconWidth { get; set; }

		public double BluetoothIconHeight { get; set; }

		public double BluetoothIconWidth { get; set; }

		public double BatterySaverIconHeight { get; set; }

		public double BatterySaverIconWidth { get; set; }

		public double BatteryCriticalHoveroverFontSize { get; set; }

		public double BatteryCriticalHoveroverHeight { get; set; }

		public double BatteryCriticalHoveroverWidth { get; set; }

		public Thickness Margin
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

		public double BatteryDetailsHeight { get; set; }
	}
	public class ReportRate
	{
		public int ReportRateIndex { get; set; }

		public string ReportRateValue { get; set; }
	}
}
namespace FX.FEDevice.Common.Interfaces
{
	public interface IAFXModelNotifierInternal
	{
		void FireActionRequired(int instance, int actionType);

		void FireActionProgress(int instance, int actionType, int progress);

		void FireActionCompleted(int instance, int actionType);
	}
	public interface IBatteryBluetoothHelper
	{
		Visibility BatteryStatusTextVisibility { get; set; }

		Visibility BatteryLevelOneIconVisibility { get; set; }

		Visibility BatteryLevelTwoIconVisibility { get; set; }

		Visibility BatteryLevelThreeIconVisibility { get; set; }

		Visibility BatteryLevelFourIconVisibility { get; set; }

		Visibility BatteryLevelFiveIconVisibility { get; set; }

		Visibility BatteryFullIconVisibility { get; set; }

		Visibility BatteryLowIconVisibility { get; set; }

		Visibility BatteryCriticalIconVisibility { get; set; }

		Visibility BatteryChargingIconVisibility { get; set; }

		Visibility BatteryQuickChargingIconVisibility { get; set; }

		Visibility BatteryCriticalHoveroverIconVisibility { get; set; }

		Visibility BatterySaverIconVisibility { get; set; }

		Visibility BlueToothIconVisibility { get; set; }

		Visibility DongleConnectionIconVisibility { get; set; }

		Visibility WiredConnectionTextVisibility { get; set; }

		double BatterySaverIconHeight { get; set; }

		double BatterySaverIconWidth { get; set; }

		string BatteryPercentage { get; set; }

		Brush ToolTipBackgroundColor { get; set; }

		Brush ToolTipForegroundColor { get; set; }

		Brush QuickChargingBatteryIconColor { get; set; }

		double BatteryTextFontSize { get; set; }

		double BatteryIconHeight { get; set; }

		double BatteryDetailsHeight { get; set; }

		double BatteryIconWidth { get; set; }

		double BluetoothIconHeight { get; set; }

		double BluetoothIconWidth { get; set; }

		string BlueToothToolTipContent { get; set; }

		bool EnableBluetoothIconTooltip { get; set; }

		double BatteryCriticalHoveroverFontSize { get; set; }

		double BatteryCriticalHoveroverHeight { get; set; }

		double BatteryCriticalHoveroverWidth { get; set; }

		ViewType ViewType { get; set; }

		bool IsWirelessConnected { get; set; }

		int CurrentBatteryLevel { get; set; }

		bool IsBatteryCharging { get; set; }

		bool IsBatteryQuickCharging { get; set; }

		bool IsBatterySaverModeOn { get; set; }

		bool IsBluetoothConnected { get; set; }

		BatteryBluetoothProperties BatteryBluetoothProperties { get; set; }

		Dictionary<BatteryLevelState, int> BatteryLevelStates { get; set; }

		Dictionary<ViewType, BatteryTextIconSizeMargin> BatteryTextIconSizes { get; set; }

		void SetTextBTAndBatterySizeAndMargin();

		void SetPluginBatteryDefaults(BatteryBluetoothProperties batteryBluetoothProperties, Dictionary<BatteryLevelState, int> batteryLevelStates);

		BatteryLevelState GetBatteryLevelState();

		void MakeAllIconsVisibilityCollapsed();

		void UpdateBatteryIconsVisibility();

		void UpdateBluetoothIconsVisibility();

		void UpdateWirelessBatteryIconsVisibility();

		void UpdateBatteryChargingIconsVisibility();

		void UpdateBatteryQuickChargingIconsVisibility();

		void UpdateBatterySaverIconsVisibility();

		void UpdateVisibilityHoveroverIcon();

		void ToggleBatteryVisibilityIconOnDashboardView(bool isHovering = false);

		void UpdateToolTip();

		void UpdateConnectionIconVisibility(Visibility visibility);
	}
	public interface IBatteryBluetoothManager
	{
		BatteryBluetoothProperties BatteryBluetoothProperties { get; }

		Dictionary<BatteryLevelState, int> BatteryLevelStates { get; }

		Dictionary<ViewType, BatteryTextIconSizeMargin> BatteryTextIconSizes { get; }
	}
	public interface IBoomMicManager
	{
		double supportedFWVersion { get; }

		double GetSupportedFws();
	}
	public interface ICombinedFWUpdatePowerButtonPreConditionHelper
	{
		bool PowerButtonStatusPreconditionVisibility { get; set; }
	}
	public interface ICombinedFWUpdatePowerButtonSupport
	{
		bool IsFWUpdatePowerOffStatusSupported { get; }
	}
	internal interface ICombinedFWUpdatePreConditionHelper
	{
		bool IsDeviceWireConnected { get; set; }

		bool IsDeviceDongleConnected { get; set; }

		bool IsCombinedFWUpdatePreconditionUIVisible { get; set; }

		Visibility RefreshButtonVisibility { get; set; }

		bool IsCombinedFWUpdatePreconditionMet();
	}
	public interface ICombinedFWUpdateSupport
	{
		bool IsCombinedFWUpdateSupported { get; }
	}
	internal interface IFWUpdateHelper
	{
		Visibility UpdateButtonVisibility { get; set; }
	}
	public interface IMessagingInternal : IMessaging
	{
		event MessageRecivedEventHandler MessageRecivedEvent;

		void FireSendMessage(string message);
	}
	public interface ISettingsInternal : ISettings
	{
		void FireSettingChanged(IDictionary<string, string> settings);
	}
	public interface ISettingsInternalForHeadSet : ISettingSet, ISettings
	{
		void FireSettingChanged(IDictionary<string, string> settings);
	}
}
namespace FX.FEDevice.Common.Helper
{
	public class AsyncRelayCommand : ICommand
	{
		private readonly Func<Task> _execute;

		private readonly Func<bool> _canExecute;

		private bool _isExecuting;

		public event EventHandler CanExecuteChanged;

		public AsyncRelayCommand(Func<Task> execute, Func<bool> canExecute = null)
		{
			_execute = execute;
			_canExecute = canExecute;
		}

		public bool CanExecute(object parameter)
		{
			if (!_isExecuting)
			{
				if (_canExecute != null)
				{
					return _canExecute();
				}
				return true;
			}
			return false;
		}

		public async void Execute(object parameter)
		{
			_isExecuting = true;
			RaiseCanExecuteChanged();
			try
			{
				await _execute();
			}
			finally
			{
				_isExecuting = false;
				RaiseCanExecuteChanged();
			}
		}

		public void RaiseCanExecuteChanged()
		{
			CanExecuteChanged?.Invoke(this, EventArgs.Empty);
		}
	}
	public class BatteryBluetoothHelper : IBatteryBluetoothHelper, INotifyPropertyChanged
	{
		private LocaleHelper localeHelper = LocaleHelper.Instance;

		private const string blueColor = "#FF5CACDF";

		private const string greenColor = "#FF17C952";

		private const string redColor = "#FFEC2226";

		private const string abmerColor = "#FFFBB03B";

		private const string whiteColor = "#FFDEDEDE";

		private bool lastHoverStatus;

		private Visibility _batteryStatusTextVisibility;

		private Visibility _batteryFullIconVisibility;

		private Visibility _batteryLevelFiveIconVisibility;

		private Visibility _batteryLevelFourIconVisibility;

		private Visibility _batteryLevelThreeIconVisibility;

		private Visibility _batteryLevelTwoIconVisibility;

		private Visibility _batteryLevelOneIconVisibility;

		private Visibility _batteryLowIconVisibility;

		private Visibility _batteryCriticalIconVisibility;

		private Visibility _batteryChargingIconVisibility;

		private Visibility _batteryQuickChargingIconVisibility;

		private Visibility _batteryCriticalHoveroverIconVisibility = (Visibility)1;

		private Visibility _batterySaverIconVisibility;

		private Visibility _blueToothIconVisibility;

		private Visibility _dongleConnectionIconVisibility;

		private Visibility _wiredConnectionTextVisibility;

		private string _batteryPercentage;

		private Brush _toolTipBackgroundColor;

		private Brush _toolTipForegroundColor;

		private Brush _quickChargingBatteryIconColor;

		private double _batteryTextFontSize;

		private double _batteryIconHeight;

		private double _batteryDetailsHeight;

		private double _batteryIconWidth;

		private double _bluetoothIconHeight;

		private double _bluetoothIconWidth;

		private string _blueToothToolTipContent;

		private bool _enableBluetoothIconTooltip = true;

		private double _batteryCriticalHoveroverFontSize;

		private double _batteryCriticalHoveroverHeight;

		private double _batteryCriticalHoveroverWidth;

		private Thickness _margin;

		private bool _isWirelessConnected;

		private int _currentBatteryLevel;

		private bool _isBatteryCharging;

		private bool _isBatteryQuickCharging;

		private bool _isBatterySaverModeOn;

		private double _batterySaverIconHeight;

		private double _batterySaverIconWidth;

		private bool _isBluetoothConnected;

		private ViewType _viewType;

		private Visibility _batteryDetailsVisibility;

		public Visibility BatteryStatusTextVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _batteryStatusTextVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				_batteryStatusTextVisibility = value;
				UpdateConnectionIconVisibility(value);
				NotifyPropertyChanged("BatteryStatusTextVisibility");
			}
		}

		public Visibility BatteryFullIconVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _batteryFullIconVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_batteryFullIconVisibility = value;
				NotifyPropertyChanged("BatteryFullIconVisibility");
			}
		}

		public Visibility BatteryLevelFiveIconVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _batteryLevelFiveIconVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_batteryLevelFiveIconVisibility = value;
				NotifyPropertyChanged("BatteryLevelFiveIconVisibility");
			}
		}

		public Visibility BatteryLevelFourIconVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _batteryLevelFourIconVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_batteryLevelFourIconVisibility = value;
				NotifyPropertyChanged("BatteryLevelFourIconVisibility");
			}
		}

		public Visibility BatteryLevelThreeIconVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _batteryLevelThreeIconVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_batteryLevelThreeIconVisibility = value;
				NotifyPropertyChanged("BatteryLevelThreeIconVisibility");
			}
		}

		public Visibility BatteryLevelTwoIconVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _batteryLevelTwoIconVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_batteryLevelTwoIconVisibility = value;
				NotifyPropertyChanged("BatteryLevelTwoIconVisibility");
			}
		}

		public Visibility BatteryLevelOneIconVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _batteryLevelOneIconVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_batteryLevelOneIconVisibility = value;
				NotifyPropertyChanged("BatteryLevelOneIconVisibility");
			}
		}

		public Visibility BatteryLowIconVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _batteryLowIconVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_batteryLowIconVisibility = value;
				NotifyPropertyChanged("BatteryLowIconVisibility");
			}
		}

		public Visibility BatteryCriticalIconVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _batteryCriticalIconVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_batteryCriticalIconVisibility = value;
				NotifyPropertyChanged("BatteryCriticalIconVisibility");
			}
		}

		public Visibility BatteryChargingIconVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _batteryChargingIconVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_batteryChargingIconVisibility = value;
				NotifyPropertyChanged("BatteryChargingIconVisibility");
			}
		}

		public Visibility BatteryQuickChargingIconVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _batteryQuickChargingIconVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_batteryQuickChargingIconVisibility = value;
				NotifyPropertyChanged("BatteryQuickChargingIconVisibility");
			}
		}

		public Visibility BatteryCriticalHoveroverIconVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _batteryCriticalHoveroverIconVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_batteryCriticalHoveroverIconVisibility = value;
				NotifyPropertyChanged("BatteryCriticalHoveroverIconVisibility");
			}
		}

		public Visibility BatterySaverIconVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _batterySaverIconVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_batterySaverIconVisibility = value;
				NotifyPropertyChanged("BatterySaverIconVisibility");
			}
		}

		public Visibility BlueToothIconVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _blueToothIconVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_blueToothIconVisibility = value;
				NotifyPropertyChanged("BlueToothIconVisibility");
			}
		}

		public Visibility DongleConnectionIconVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _dongleConnectionIconVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_dongleConnectionIconVisibility = value;
				NotifyPropertyChanged("DongleConnectionIconVisibility");
			}
		}

		public Visibility WiredConnectionTextVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _wiredConnectionTextVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_wiredConnectionTextVisibility = value;
				NotifyPropertyChanged("WiredConnectionTextVisibility");
			}
		}

		public string BatteryPercentage
		{
			get
			{
				return _batteryPercentage;
			}
			set
			{
				_batteryPercentage = value;
				NotifyPropertyChanged("BatteryPercentage");
			}
		}

		public Brush ToolTipBackgroundColor
		{
			get
			{
				return _toolTipBackgroundColor;
			}
			set
			{
				_toolTipBackgroundColor = value;
				NotifyPropertyChanged("ToolTipBackgroundColor");
			}
		}

		public Brush ToolTipForegroundColor
		{
			get
			{
				return _toolTipForegroundColor;
			}
			set
			{
				_toolTipForegroundColor = value;
				NotifyPropertyChanged("ToolTipForegroundColor");
			}
		}

		public Brush QuickChargingBatteryIconColor
		{
			get
			{
				return _quickChargingBatteryIconColor;
			}
			set
			{
				_quickChargingBatteryIconColor = value;
				NotifyPropertyChanged("QuickChargingBatteryIconColor");
			}
		}

		public double BatteryTextFontSize
		{
			get
			{
				return _batteryTextFontSize;
			}
			set
			{
				_batteryTextFontSize = value;
				NotifyPropertyChanged("BatteryTextFontSize");
			}
		}

		public double BatteryIconHeight
		{
			get
			{
				return _batteryIconHeight;
			}
			set
			{
				_batteryIconHeight = value;
				NotifyPropertyChanged("BatteryIconHeight");
			}
		}

		public double BatteryDetailsHeight
		{
			get
			{
				return _batteryDetailsHeight;
			}
			set
			{
				_batteryDetailsHeight = value;
				NotifyPropertyChanged("BatteryDetailsHeight");
			}
		}

		public double BatteryIconWidth
		{
			get
			{
				return _batteryIconWidth;
			}
			set
			{
				_batteryIconWidth = value;
				NotifyPropertyChanged("BatteryIconWidth");
			}
		}

		public double BluetoothIconHeight
		{
			get
			{
				return _bluetoothIconHeight;
			}
			set
			{
				_bluetoothIconHeight = value;
				NotifyPropertyChanged("BluetoothIconHeight");
			}
		}

		public double BluetoothIconWidth
		{
			get
			{
				return _bluetoothIconWidth;
			}
			set
			{
				_bluetoothIconWidth = value;
				NotifyPropertyChanged("BluetoothIconWidth");
			}
		}

		public string BlueToothToolTipContent
		{
			get
			{
				return _blueToothToolTipContent;
			}
			set
			{
				_blueToothToolTipContent = value;
				NotifyPropertyChanged("BlueToothToolTipContent");
			}
		}

		public bool EnableBluetoothIconTooltip
		{
			get
			{
				return _enableBluetoothIconTooltip;
			}
			set
			{
				_enableBluetoothIconTooltip = value;
				NotifyPropertyChanged("EnableBluetoothIconTooltip");
			}
		}

		public double BatteryCriticalHoveroverFontSize
		{
			get
			{
				return _batteryCriticalHoveroverFontSize;
			}
			set
			{
				_batteryCriticalHoveroverFontSize = value;
				NotifyPropertyChanged("BatteryCriticalHoveroverFontSize");
			}
		}

		public double BatteryCriticalHoveroverHeight
		{
			get
			{
				return _batteryCriticalHoveroverHeight;
			}
			set
			{
				_batteryCriticalHoveroverHeight = value;
				NotifyPropertyChanged("BatteryCriticalHoveroverHeight");
			}
		}

		public double BatteryCriticalHoveroverWidth
		{
			get
			{
				return _batteryCriticalHoveroverWidth;
			}
			set
			{
				_batteryCriticalHoveroverWidth = value;
				NotifyPropertyChanged("BatteryCriticalHoveroverWidth");
			}
		}

		public Thickness Margin
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _margin;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_margin = value;
				NotifyPropertyChanged("Margin");
			}
		}

		public bool IsWirelessConnected
		{
			get
			{
				return _isWirelessConnected;
			}
			set
			{
				_isWirelessConnected = value;
				ToggleBatteryVisibilityIconOnDashboardView();
			}
		}

		public int CurrentBatteryLevel
		{
			get
			{
				return _currentBatteryLevel;
			}
			set
			{
				_currentBatteryLevel = value;
				ToggleBatteryVisibilityIconOnDashboardView(lastHoverStatus);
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
				ToggleBatteryVisibilityIconOnDashboardView();
			}
		}

		public bool IsBatteryQuickCharging
		{
			get
			{
				return _isBatteryQuickCharging;
			}
			set
			{
				_isBatteryQuickCharging = value;
				ToggleBatteryVisibilityIconOnDashboardView();
			}
		}

		public bool IsBatterySaverModeOn
		{
			get
			{
				return _isBatterySaverModeOn;
			}
			set
			{
				_isBatterySaverModeOn = value;
				ToggleBatteryVisibilityIconOnDashboardView();
			}
		}

		public double BatterySaverIconHeight
		{
			get
			{
				return _batterySaverIconHeight;
			}
			set
			{
				_batterySaverIconHeight = value;
				NotifyPropertyChanged("BatterySaverIconHeight");
			}
		}

		public double BatterySaverIconWidth
		{
			get
			{
				return _batterySaverIconWidth;
			}
			set
			{
				_batterySaverIconWidth = value;
				NotifyPropertyChanged("BatterySaverIconWidth");
			}
		}

		public bool IsBluetoothConnected
		{
			get
			{
				return _isBluetoothConnected;
			}
			set
			{
				_isBluetoothConnected = value;
				ToggleBatteryVisibilityIconOnDashboardView();
			}
		}

		public ViewType ViewType
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _viewType;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_viewType = value;
				SetTextBTAndBatterySizeAndMargin();
				ToggleBatteryVisibilityIconOnDashboardView();
			}
		}

		public Visibility BatteryDetailsVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _batteryDetailsVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_batteryDetailsVisibility = value;
				NotifyPropertyChanged("BatteryDetailsVisibility");
			}
		}

		public BatteryBluetoothProperties BatteryBluetoothProperties { get; set; }

		public Dictionary<BatteryLevelState, int> BatteryLevelStates { get; set; }

		public Dictionary<ViewType, BatteryTextIconSizeMargin> BatteryTextIconSizes { get; set; }

		public event PropertyChangedEventHandler PropertyChanged;

		public void SetPluginBatteryDefaults(BatteryBluetoothProperties batteryBluetoothProperties, Dictionary<BatteryLevelState, int> batteryLevelStates)
		{
			BatteryBluetoothProperties = batteryBluetoothProperties;
			BatteryLevelStates = batteryLevelStates;
			EnableBluetoothIconTooltip = !BatteryBluetoothProperties.IsBatteryInfoBTModeSupported;
		}

		public void SetTextBTAndBatterySizeAndMargin()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			BatteryTextIconSizeMargin batteryTextIconSizeMargin = BatteryTextIconSizes[ViewType];
			BatteryTextFontSize = batteryTextIconSizeMargin.TextFontSize;
			BatteryIconHeight = batteryTextIconSizeMargin.BatteryIconHeight;
			BatteryIconWidth = batteryTextIconSizeMargin.BatteryIconWidth;
			BluetoothIconHeight = batteryTextIconSizeMargin.BluetoothIconHeight;
			BluetoothIconWidth = batteryTextIconSizeMargin.BluetoothIconWidth;
			BatterySaverIconHeight = batteryTextIconSizeMargin.BatterySaverIconHeight;
			BatterySaverIconWidth = batteryTextIconSizeMargin.BatterySaverIconWidth;
			BatteryCriticalHoveroverFontSize = batteryTextIconSizeMargin.BatteryCriticalHoveroverFontSize;
			BatteryCriticalHoveroverHeight = batteryTextIconSizeMargin.BatteryCriticalHoveroverHeight;
			BatteryCriticalHoveroverWidth = batteryTextIconSizeMargin.BatteryCriticalHoveroverWidth;
			Margin = batteryTextIconSizeMargin.Margin;
			BatteryDetailsHeight = batteryTextIconSizeMargin.BatteryDetailsHeight;
		}

		public void MakeAllIconsVisibilityCollapsed()
		{
			BatteryStatusTextVisibility = (Visibility)1;
			WiredConnectionTextVisibility = (Visibility)1;
			DongleConnectionIconVisibility = (Visibility)1;
			BatteryLevelOneIconVisibility = (Visibility)1;
			BatteryLevelTwoIconVisibility = (Visibility)1;
			BatteryLevelThreeIconVisibility = (Visibility)1;
			BatteryLevelFourIconVisibility = (Visibility)1;
			BatteryLevelFiveIconVisibility = (Visibility)1;
			BatteryFullIconVisibility = (Visibility)1;
			BatteryLowIconVisibility = (Visibility)1;
			BatteryCriticalIconVisibility = (Visibility)1;
			BatteryChargingIconVisibility = (Visibility)1;
			BatteryQuickChargingIconVisibility = (Visibility)1;
			BatteryCriticalHoveroverIconVisibility = (Visibility)1;
			BatterySaverIconVisibility = (Visibility)1;
			BlueToothIconVisibility = (Visibility)1;
		}

		public BatteryLevelState GetBatteryLevelState()
		{
			if (CurrentBatteryLevel <= BatteryLevelStates[BatteryLevelState.BATTERY_CRITICALLY_LOW])
			{
				return BatteryLevelState.BATTERY_CRITICALLY_LOW;
			}
			_ = CurrentBatteryLevel;
			if (CurrentBatteryLevel < BatteryLevelStates[BatteryLevelState.BATTERY_LOW])
			{
				return BatteryLevelState.BATTERY_LOW;
			}
			if (BatteryLevelStates[BatteryLevelState.BATTERY_LOW] <= CurrentBatteryLevel && CurrentBatteryLevel < BatteryLevelStates[BatteryLevelState.BATTERY_LEVEL_ONE])
			{
				return BatteryLevelState.BATTERY_LEVEL_ONE;
			}
			if (BatteryLevelStates[BatteryLevelState.BATTERY_LEVEL_ONE] <= CurrentBatteryLevel && CurrentBatteryLevel < BatteryLevelStates[BatteryLevelState.BATTERY_LEVEL_TWO])
			{
				return BatteryLevelState.BATTERY_LEVEL_TWO;
			}
			if (BatteryLevelStates[BatteryLevelState.BATTERY_LEVEL_TWO] <= CurrentBatteryLevel && CurrentBatteryLevel < BatteryLevelStates[BatteryLevelState.BATTERY_LEVEL_THREE])
			{
				return BatteryLevelState.BATTERY_LEVEL_THREE;
			}
			if (BatteryLevelStates[BatteryLevelState.BATTERY_LEVEL_THREE] <= CurrentBatteryLevel && CurrentBatteryLevel < BatteryLevelStates[BatteryLevelState.BATTERY_LEVEL_FOUR])
			{
				return BatteryLevelState.BATTERY_LEVEL_FOUR;
			}
			if (BatteryLevelStates[BatteryLevelState.BATTERY_LEVEL_FOUR] <= CurrentBatteryLevel && CurrentBatteryLevel <= BatteryLevelStates[BatteryLevelState.BATTERY_LEVEL_FIVE])
			{
				return BatteryLevelState.BATTERY_LEVEL_FIVE;
			}
			if (CurrentBatteryLevel == BatteryLevelStates[BatteryLevelState.BATTERY_FULL])
			{
				return BatteryLevelState.BATTERY_FULL;
			}
			return BatteryLevelState.BATTERY_UNKNOWN;
		}

		public void UpdateBatteryChargingIconsVisibility()
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			if (IsBatteryCharging && BatteryBluetoothProperties.IsBatteryChargingSupported)
			{
				MakeAllIconsVisibilityCollapsed();
				Visibility batteryStatusTextVisibility = (Visibility)0;
				BatteryChargingIconVisibility = (Visibility)0;
				BatteryStatusTextVisibility = batteryStatusTextVisibility;
				if (CurrentBatteryLevel == BatteryLevelStates[BatteryLevelState.BATTERY_FULL])
				{
					BatteryFullIconVisibility = (Visibility)0;
					BatteryChargingIconVisibility = (Visibility)1;
				}
			}
		}

		public void UpdateBatteryQuickChargingIconsVisibility()
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			if (IsBatteryQuickCharging && BatteryBluetoothProperties.IsBatteryQuickChargingSupported)
			{
				MakeAllIconsVisibilityCollapsed();
				Visibility batteryStatusTextVisibility = (Visibility)0;
				BatteryQuickChargingIconVisibility = (Visibility)0;
				BatteryStatusTextVisibility = batteryStatusTextVisibility;
				if (CurrentBatteryLevel == BatteryLevelStates[BatteryLevelState.BATTERY_FULL])
				{
					BatteryFullIconVisibility = (Visibility)0;
					BatteryQuickChargingIconVisibility = (Visibility)1;
				}
			}
		}

		public void UpdateBatterySaverIconsVisibility()
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			if (IsBatterySaverModeOn && BatteryBluetoothProperties.IsBatterySaverModeSupported)
			{
				MakeAllIconsVisibilityCollapsed();
				Visibility batteryStatusTextVisibility = (Visibility)0;
				BatterySaverIconVisibility = (Visibility)0;
				BatteryStatusTextVisibility = batteryStatusTextVisibility;
			}
		}

		public void UpdateBluetoothIconsVisibility()
		{
			if (IsBluetoothConnected && BatteryBluetoothProperties.IsBluetoothSupported)
			{
				MakeAllIconsVisibilityCollapsed();
				if (BatteryBluetoothProperties.IsBatteryInfoBTModeSupported)
				{
					UpdateWirelessBatteryIconsVisibility();
				}
				BlueToothIconVisibility = (Visibility)0;
			}
		}

		public void UpdateWirelessBatteryIconsVisibility()
		{
			MakeAllIconsVisibilityCollapsed();
			if (IsWirelessConnected)
			{
				BatteryLevelState batteryLevelState = GetBatteryLevelState();
				BatteryStatusTextVisibility = (Visibility)0;
				switch (batteryLevelState)
				{
				case BatteryLevelState.BATTERY_LEVEL_ONE:
					BatteryLevelOneIconVisibility = (Visibility)0;
					break;
				case BatteryLevelState.BATTERY_LEVEL_TWO:
					BatteryLevelTwoIconVisibility = (Visibility)0;
					break;
				case BatteryLevelState.BATTERY_LEVEL_THREE:
					BatteryLevelThreeIconVisibility = (Visibility)0;
					break;
				case BatteryLevelState.BATTERY_LEVEL_FOUR:
					BatteryLevelFourIconVisibility = (Visibility)0;
					break;
				case BatteryLevelState.BATTERY_LEVEL_FIVE:
					BatteryLevelFiveIconVisibility = (Visibility)0;
					break;
				case BatteryLevelState.BATTERY_FULL:
					BatteryFullIconVisibility = (Visibility)0;
					break;
				case BatteryLevelState.BATTERY_LOW:
					BatteryLowIconVisibility = (Visibility)0;
					break;
				case BatteryLevelState.BATTERY_CRITICALLY_LOW:
					BatteryCriticalIconVisibility = (Visibility)0;
					break;
				case BatteryLevelState.BATTERY_UNKNOWN:
					MakeAllIconsVisibilityCollapsed();
					break;
				}
			}
		}

		public void ToggleBatteryVisibilityIconOnDashboardView(bool isHovering = false)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Invalid comparison between Unknown and I4
			if ((int)ViewType != 128 || (((int)ViewType == 128) & isHovering))
			{
				UpdateBatteryIconsVisibility();
				ShowBatteryInformation();
			}
			else if ((int)ViewType == 128 && !isHovering)
			{
				BatteryDetailsVisibility = (Visibility)1;
				MakeAllIconsVisibilityCollapsed();
			}
			lastHoverStatus = isHovering;
		}

		private void ShowBatteryInformation()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			if ((int)BatteryStatusTextVisibility == 0 || (int)BlueToothIconVisibility == 0)
			{
				BatteryDetailsVisibility = (Visibility)0;
			}
			else
			{
				BatteryDetailsVisibility = (Visibility)1;
			}
		}

		public void UpdateToolTip()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Expected Obj, but got Unknown
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Expected Obj, but got Unknown
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Expected Obj, but got Unknown
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Expected Obj, but got Unknown
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Expected Obj, but got Unknown
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Expected Obj, but got Unknown
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Expected Obj, but got Unknown
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Expected Obj, but got Unknown
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Expected Obj, but got Unknown
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Expected Obj, but got Unknown
			BatteryPercentage = $"{CurrentBatteryLevel}%";
			if (!IsWirelessConnected)
			{
				if (CurrentBatteryLevel == BatteryLevelStates[BatteryLevelState.BATTERY_FULL])
				{
					ToolTipBackgroundColor = (Brush)new SolidColorBrush(GetSolidColorBrush("#FF17C952").Color);
					MakeAllIconsVisibilityCollapsed();
					Visibility batteryStatusTextVisibility = (Visibility)0;
					BatteryFullIconVisibility = (Visibility)0;
					BatteryStatusTextVisibility = batteryStatusTextVisibility;
				}
				else
				{
					if (IsBatteryQuickCharging)
					{
						if (CurrentBatteryLevel <= BatteryLevelStates[BatteryLevelState.BATTERY_LOW])
						{
							QuickChargingBatteryIconColor = (Brush)new SolidColorBrush(GetSolidColorBrush("#FFFBB03B").Color);
						}
						else
						{
							QuickChargingBatteryIconColor = (Brush)new SolidColorBrush(GetSolidColorBrush("#FF17C952").Color);
						}
					}
					ToolTipBackgroundColor = (Brush)new SolidColorBrush(GetSolidColorBrush("#FF5CACDF").Color);
				}
			}
			else if (IsWirelessConnected && IsBatterySaverModeOn && !IsBluetoothConnected)
			{
				ToolTipBackgroundColor = (Brush)new SolidColorBrush(GetSolidColorBrush("#FF5CACDF").Color);
			}
			else if (IsWirelessConnected && IsBluetoothConnected && BatteryBluetoothProperties.IsBluetoothSupported && !BatteryBluetoothProperties.IsBatteryInfoBTModeSupported)
			{
				ToolTipBackgroundColor = (Brush)new SolidColorBrush(GetSolidColorBrush("#FF5CACDF").Color);
				BlueToothToolTipContent = (EnableBluetoothIconTooltip ? localeHelper.GetString("BatteryLevelUnavailableText") : null);
			}
			else if (CurrentBatteryLevel == BatteryLevelStates[BatteryLevelState.BATTERY_FULL])
			{
				ToolTipBackgroundColor = (Brush)new SolidColorBrush(GetSolidColorBrush("#FF17C952").Color);
			}
			else if (CurrentBatteryLevel <= BatteryLevelStates[BatteryLevelState.BATTERY_LOW])
			{
				ToolTipBackgroundColor = (Brush)new SolidColorBrush(GetSolidColorBrush("#FFEC2226").Color);
			}
			else
			{
				ToolTipBackgroundColor = (Brush)new SolidColorBrush(GetSolidColorBrush("#FF5CACDF").Color);
			}
			ToolTipForegroundColor = (Brush)new SolidColorBrush(GetSolidColorBrush("#FFDEDEDE").Color);
		}

		public void UpdateVisibilityHoveroverIcon()
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Invalid comparison between Unknown and I4
			if (CurrentBatteryLevel <= BatteryLevelStates[BatteryLevelState.BATTERY_CRITICALLY_LOW])
			{
				if (!IsWirelessConnected)
				{
					BatteryCriticalHoveroverIconVisibility = (Visibility)1;
				}
				else if (IsBluetoothConnected || IsBatterySaverModeOn)
				{
					BatteryCriticalHoveroverIconVisibility = (Visibility)1;
				}
				else if ((int)ViewType != 128)
				{
					BatteryCriticalHoveroverIconVisibility = (Visibility)1;
				}
				else
				{
					BatteryCriticalHoveroverIconVisibility = (Visibility)0;
				}
			}
			else
			{
				BatteryCriticalHoveroverIconVisibility = (Visibility)1;
			}
		}

		public void UpdateBatteryIconsVisibility()
		{
			if (IsWirelessConnected)
			{
				if (IsBluetoothConnected)
				{
					UpdateBluetoothIconsVisibility();
				}
				else if (IsBatterySaverModeOn)
				{
					UpdateBatterySaverIconsVisibility();
				}
				else if (IsBatteryCharging)
				{
					UpdateBatteryChargingIconsVisibility();
				}
				else if (IsBatteryQuickCharging)
				{
					UpdateBatteryQuickChargingIconsVisibility();
				}
				else
				{
					UpdateWirelessBatteryIconsVisibility();
				}
			}
			else if (IsBatteryCharging)
			{
				UpdateBatteryChargingIconsVisibility();
			}
			else if (IsBatteryQuickCharging)
			{
				UpdateBatteryQuickChargingIconsVisibility();
			}
			UpdateVisibilityHoveroverIcon();
			UpdateToolTip();
		}

		public void UpdateConnectionIconVisibility(Visibility visibility)
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			DongleConnectionIconVisibility = (Visibility)((!IsWirelessConnected || IsBluetoothConnected) ? 1 : ((int)visibility));
			WiredConnectionTextVisibility = (Visibility)((IsWirelessConnected || IsBluetoothConnected) ? 1 : ((int)visibility));
		}

		private SolidColorBrush GetSolidColorBrush(string hex)
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected Obj, but got Unknown
			hex = hex.Replace("#", string.Empty);
			byte b = (byte)Convert.ToUInt32(hex.Substring(0, 2), 16);
			byte b2 = (byte)Convert.ToUInt32(hex.Substring(2, 2), 16);
			byte b3 = (byte)Convert.ToUInt32(hex.Substring(4, 2), 16);
			byte b4 = (byte)Convert.ToUInt32(hex.Substring(6, 2), 16);
			return new SolidColorBrush(Color.FromArgb(b, b2, b3, b4));
		}

		public void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		public BatteryBluetoothHelper()
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		}
	}
	public class CombinedFWUpdatePowerButtonPreConditionHelper : ICombinedFWUpdatePowerButtonPreConditionHelper, INotifyPropertyChanged
	{
		private bool powerButtonStatusPreconditionVisibility;

		public bool PowerButtonStatusPreconditionVisibility
		{
			get
			{
				return powerButtonStatusPreconditionVisibility;
			}
			set
			{
				powerButtonStatusPreconditionVisibility = value;
				NotifyPropertyChanged("PowerButtonStatusPreconditionVisibility");
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}
	public class CombinedFWUpdatePreConditionHelper : ICombinedFWUpdatePreConditionHelper, INotifyPropertyChanged
	{
		private Visibility _refreshButtonVisibility = (Visibility)1;

		private bool _isDeviceWireConnected;

		private bool _isDeviceDongleConnected;

		private bool _isCombinedFWUpdatePreconditionUIVisible;

		public Visibility RefreshButtonVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _refreshButtonVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_refreshButtonVisibility = value;
				NotifyPropertyChanged("RefreshButtonVisibility");
			}
		}

		public bool IsDeviceWireConnected
		{
			get
			{
				return _isDeviceWireConnected;
			}
			set
			{
				_isDeviceWireConnected = value;
				NotifyPropertyChanged("IsDeviceWireConnected");
			}
		}

		public bool IsDeviceDongleConnected
		{
			get
			{
				return _isDeviceDongleConnected;
			}
			set
			{
				_isDeviceDongleConnected = value;
				NotifyPropertyChanged("IsDeviceDongleConnected");
			}
		}

		public bool IsCombinedFWUpdatePreconditionUIVisible
		{
			get
			{
				return _isCombinedFWUpdatePreconditionUIVisible;
			}
			set
			{
				_isCombinedFWUpdatePreconditionUIVisible = value;
				NotifyPropertyChanged("IsCombinedFWUpdatePreconditionUIVisible");
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public bool IsCombinedFWUpdatePreconditionMet()
		{
			if (IsDeviceDongleConnected)
			{
				return IsDeviceWireConnected;
			}
			return false;
		}

		public void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		public CombinedFWUpdatePreConditionHelper()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		}
	}
	public class FWUpdateHelper : IFWUpdateHelper, INotifyPropertyChanged
	{
		private Visibility _updateButtonVisibility = (Visibility)1;

		public Visibility UpdateButtonVisibility
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _updateButtonVisibility;
			}
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_updateButtonVisibility = value;
				NotifyPropertyChanged("UpdateButtonVisibility");
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		public FWUpdateHelper()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		}
	}
	public class RelayCommand : ICommand
	{
		private readonly Action _execute;

		private readonly Func<bool> _canExecute;

		public event EventHandler CanExecuteChanged;

		public RelayCommand(Action execute, Func<bool> canExecute = null)
		{
			_execute = execute;
			_canExecute = canExecute;
		}

		public bool CanExecute(object parameter)
		{
			if (_canExecute != null)
			{
				return _canExecute();
			}
			return true;
		}

		public void Execute(object parameter)
		{
			_execute();
		}

		public void RaiseCanExecuteChanged()
		{
			CanExecuteChanged?.Invoke(this, EventArgs.Empty);
		}
	}
	public class ThemeUpdateHelper
	{
		private static readonly Lazy<ThemeUpdateHelper> _instance = new Lazy<ThemeUpdateHelper>(() => new ThemeUpdateHelper());

		public static ThemeUpdateHelper Instance => _instance.Value;

		public ElementTheme CurrentAppTheme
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

		public event EventHandler<ElementTheme> ThemeChanged;

		private ThemeUpdateHelper()
		{
			ThemeEventPropogator.Instance.ThemeChanged += Instance_ThemeChanged;
			UpdateTheme();
		}

		private void Instance_ThemeChanged(object sender, AppTheme e)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Invalid comparison between Unknown and I4
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			if ((int)e != 0)
			{
				if ((int)e == 1)
				{
					CurrentAppTheme = (ElementTheme)1;
				}
				else
				{
					CurrentAppTheme = (ElementTheme)0;
				}
			}
			else
			{
				CurrentAppTheme = (ElementTheme)2;
			}
			ThemeChanged?.Invoke(this, CurrentAppTheme);
		}

		private void UpdateTheme()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and I4
			AppTheme currentTheme = ThemeEventPropogator.Instance.CurrentTheme;
			if ((int)currentTheme != 0)
			{
				if ((int)currentTheme == 1)
				{
					CurrentAppTheme = (ElementTheme)1;
				}
				else
				{
					CurrentAppTheme = (ElementTheme)0;
				}
			}
			else
			{
				CurrentAppTheme = (ElementTheme)2;
			}
		}
	}
}
namespace FX.FEDevice.Common.Enums
{
	public enum BatteryLevelState
	{
		BATTERY_UNKNOWN,
		BATTERY_LEVEL_ONE,
		BATTERY_LEVEL_TWO,
		BATTERY_LEVEL_THREE,
		BATTERY_LEVEL_FOUR,
		BATTERY_LEVEL_FIVE,
		BATTERY_FULL,
		BATTERY_LOW,
		BATTERY_CRITICALLY_LOW
	}
}
namespace FX.FEDevice.Common.Delegates
{
	public delegate void MessageRecivedEventHandler(object sender, string message);
}
namespace FX.FEDevice.Common.Converters
{
	public class BooleanToVisibilityConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
			bool flag = false;
			if (value is bool)
			{
				flag = (bool)value;
			}
			if (parameter?.ToString() == "Inverse")
			{
				return (object)(Visibility)(flag ? 1 : 0);
			}
			return (object)(Visibility)(!flag);
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			return null;
		}
	}
	public class ColorConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected Obj, but got Unknown
			SolidColorBrush result = new SolidColorBrush();
			if ((bool)value)
			{
				result = new SolidColorBrush(Colors.White);
			}
			else if (parameter.GetType() == typeof(string))
			{
				result = new SolidColorBrush((Color)XamlBindingHelper.ConvertValue(typeof(Color), parameter));
			}
			return result;
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
	public class RelativePathToAbsolutePathConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
			string text = (parameter as string).Remove(0, 11);
			string path = Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().Location).Path);
			return "ms-appx:///" + Path.GetDirectoryName(path).Replace("\\", "/") + "/" + text;
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
	public class SizeConverter : IValueConverter
	{
		object IValueConverter.Convert(object value, Type targetType, object parameter, string language)
		{
			try
			{
				double num = Convert.ToDouble(parameter, CultureInfo.InvariantCulture);
				return (Convert.ToDouble(value, CultureInfo.InvariantCulture) * num).ToString();
			}
			catch (Exception)
			{
				return value;
			}
		}

		object IValueConverter.ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
}
namespace FX.FEDevice.Common.Constants
{
	public class CommonConstants
	{
		public const string BATTERY_STATUS_FONTSIZE_DB = "15";

		public const string BATTERY_STATUS_FONTSIZE_PREVIEW = "11";

		public const string BATTERY_STATUS_FONTSIZE_TOP = "20";
	}
}
