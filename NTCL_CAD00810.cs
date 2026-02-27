using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using System.Xml;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.ApplicationServices.Core;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Interop;
using Autodesk.AutoCAD.PlottingServices;
using MadMilkman.Ini;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.WindowsAPICodePack.Dialogs;
using NTCL.My.Resources;
using NTCL.ThisDrawing;

namespace NTCL
{
	// Token: 0x0200004B RID: 75
	[DesignerGenerated]
	public partial class NTCL_CAD00810 : Form
	{
		// Token: 0x06000201 RID: 513 RVA: 0x0001D408 File Offset: 0x0001B608
		public NTCL_CAD00810()
		{
			base.Load += this.NTCL_Form_Load;
			base.Deactivate += this.NTCL_Form_Deactivate;
			base.FormClosing += new FormClosingEventHandler(this.NTCL_Form_Closing);
			base.FormClosed += new FormClosedEventHandler(this.NTCL_Form_Closed);
			this.Form_strAppCode = Encoding.UTF8.GetString(Convert.FromBase64String(<Module>.smethod_3<string>(1833447150)));
			this.intMaxDrawingNo = 999999;
			this.intMaxFrameNo = 999999;
			this.DisabledByLicenseType = false;
			this.myLicenseTypeConst = <Module>.smethod_5<string>(-1752806579);
			this.intFreeMode = 0;
			this.current_Language = <Module>.smethod_6<string>(1054409372);
			this.current_LanguageCode = "";
			this.LanguageCodeArray = new List<string>(new string[]
			{
				"",
				<Module>.smethod_2<string>(1508406438),
				<Module>.smethod_6<string>(-1325167266),
				<Module>.smethod_5<string>(-1907117383),
				<Module>.smethod_5<string>(1646303563),
				<Module>.smethod_3<string>(1644883530),
				<Module>.smethod_3<string>(1626027168),
				<Module>.smethod_3<string>(1748593521)
			});
			this.Form_ExtendedStatus = false;
			this.XMLDoc = new XmlDocument();
			this.SheetNodeList = new List<XmlNode>();
			this.SheetNodeDic = new Dictionary<string, XmlNode>();
			this.strAppXLCaption = <Module>.smethod_2<string>(534568353);
			this.strHKLMKeyPath = <Module>.smethod_4<string>(-685445113);
			this.Form_Control_List = new List<Control>();
			this.Form_Control_List_FontSize = new List<float>();
			this.Form_ToolStripItem_List = new List<ToolStripItem>();
			this.Form_ToolStripItem_List_FontSize = new List<float>();
			this.Form_Container_List = new List<Control>();
			this.strSingleSheetCellA1Prefix = <Module>.smethod_2<string>(15188041);
			this.Worksheetname = <Module>.smethod_6<string>(-279501830);
			this.Form_BaseCaption = "";
			this.Form_BaseCaptionArray = new string[]
			{
				<Module>.smethod_2<string>(-634037349),
				<Module>.smethod_2<string>(-893727505),
				<Module>.smethod_5<string>(-1724935136),
				<Module>.smethod_5<string>(345393110),
				<Module>.smethod_2<string>(1993103377),
				<Module>.smethod_3<string>(-821016652),
				<Module>.smethod_5<string>(36771502)
			};
			this.PaperListDic = new Dictionary<string, List<string>>();
			this.AllPaperBoundListDic = new Dictionary<string, Dictionary<string, MediaBounds>>();
			this.SinglePaperBoundListDic = new Dictionary<string, MediaBounds>();
			this.newPrinterUnitDic = new Dictionary<string, PlotPaperUnit>();
			this.DefaultPaperList = new List<string>();
			this.currentSessionDeviceList = new List<string>();
			this.currentSessionDevicePlotToFile = new Dictionary<string, bool>(StringComparer.InvariantCultureIgnoreCase);
			this.currentSessionCTB_PlotStyles = new List<string>();
			this.currentSessionCTB_PlotStyles_Shorten = new List<string>();
			this.currentSessionSTB_PlotStyles = new List<string>();
			this.currentSessionSTB_PlotStyles_Shorten = new List<string>();
			this.currentSessionAutoCADPDFDevice = new List<string>();
			this.PageSetupDic = new Dictionary<string, PlotSettings>();
			this.strAppVersion = <Module>.smethod_6<string>(-157220430);
			this.Form_LicenseStatusCaption = "";
			this.strVirtualMachine = "";
			this.Form_Load_Finished = false;
			this.Form_Required_BlockName_Init = true;
			this.Form_Required_Layer_Init = true;
			this.Form_Required_TextStyle_Init = true;
			this.Load_intermediate_TempFile = false;
			this.AdvancedOptions = new NTCL_CAD00810.AdvancedOptions_Class();
			this.DefaultPlotAreaBlockName = <Module>.smethod_3<string>(-1000152091);
			this.NorthBlockDrawingName = <Module>.smethod_5<string>(1766334243);
			this.PrintAreaDrawingName = <Module>.smethod_4<string>(-454724791);
			this.PairedLayoutName = "";
			this.TemplateFullPath = "";
			this.LayoutSourcePath = null;
			this.strViewportLayer = <Module>.smethod_4<string>(528242751);
			this.strLAFrameLayer = <Module>.smethod_6<string>(1264660879);
			this.strTitleBlockLayer = <Module>.smethod_5<string>(-426160910);
			this.strNorthBlockLayer = <Module>.smethod_3<string>(-1311282064);
			this.ViewportCenterDic = new SortedDictionary<int, Point3d>();
			this.ViewportSizeScaleDic = new SortedDictionary<int, Point3d>();
			this.ViewportBoundDicDic = new SortedDictionary<int, SortedDictionary<int, Extents3d>>();
			this.LastMode = 1;
			this.InitializeComponent();
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00024320 File Offset: 0x00022520
		// (set) Token: 0x06000205 RID: 517 RVA: 0x00024334 File Offset: 0x00022534
		internal virtual GroupBox GroupBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000206 RID: 518 RVA: 0x00024348 File Offset: 0x00022548
		// (set) Token: 0x06000207 RID: 519 RVA: 0x0002435C File Offset: 0x0002255C
		internal virtual CheckBox CheckBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000208 RID: 520 RVA: 0x00024370 File Offset: 0x00022570
		// (set) Token: 0x06000209 RID: 521 RVA: 0x00024384 File Offset: 0x00022584
		internal virtual ComboBox ComboBox3
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBox3_MouseEnter);
				ComboBox comboBox = this._ComboBox3;
				if (comboBox != null)
				{
					comboBox.MouseEnter -= eventHandler;
				}
				this._ComboBox3 = value;
				comboBox = this._ComboBox3;
				if (comboBox != null)
				{
					comboBox.MouseEnter += eventHandler;
				}
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600020A RID: 522 RVA: 0x000243C8 File Offset: 0x000225C8
		// (set) Token: 0x0600020B RID: 523 RVA: 0x000243DC File Offset: 0x000225DC
		internal virtual Button Button1
		{
			[CompilerGenerated]
			get
			{
				return this._Button1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button1_Click);
				Button button = this._Button1;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button1 = value;
				button = this._Button1;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600020C RID: 524 RVA: 0x00024420 File Offset: 0x00022620
		// (set) Token: 0x0600020D RID: 525 RVA: 0x00024434 File Offset: 0x00022634
		internal virtual Button Button2
		{
			[CompilerGenerated]
			get
			{
				return this._Button2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button2_Click);
				Button button = this._Button2;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button2 = value;
				button = this._Button2;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00024478 File Offset: 0x00022678
		// (set) Token: 0x0600020F RID: 527 RVA: 0x0002448C File Offset: 0x0002268C
		internal virtual TextBox TextBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000210 RID: 528 RVA: 0x000244A0 File Offset: 0x000226A0
		// (set) Token: 0x06000211 RID: 529 RVA: 0x000244B4 File Offset: 0x000226B4
		internal virtual ToolTip ToolTip1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000212 RID: 530 RVA: 0x000244C8 File Offset: 0x000226C8
		// (set) Token: 0x06000213 RID: 531 RVA: 0x000244DC File Offset: 0x000226DC
		internal virtual Button Button4
		{
			[CompilerGenerated]
			get
			{
				return this._Button4;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button4_Click);
				Button button = this._Button4;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button4 = value;
				button = this._Button4;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00024520 File Offset: 0x00022720
		// (set) Token: 0x06000215 RID: 533 RVA: 0x00024534 File Offset: 0x00022734
		internal virtual Button Button55
		{
			[CompilerGenerated]
			get
			{
				return this._Button55;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button55_Click);
				Button button = this._Button55;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button55 = value;
				button = this._Button55;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00024578 File Offset: 0x00022778
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0002458C File Offset: 0x0002278C
		internal virtual ProgressBar ProgressBar1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000218 RID: 536 RVA: 0x000245A0 File Offset: 0x000227A0
		// (set) Token: 0x06000219 RID: 537 RVA: 0x000245B4 File Offset: 0x000227B4
		internal virtual ComboBox ComboBox4
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox4;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBox3_MouseEnter);
				ComboBox comboBox = this._ComboBox4;
				if (comboBox != null)
				{
					comboBox.MouseEnter -= eventHandler;
				}
				this._ComboBox4 = value;
				comboBox = this._ComboBox4;
				if (comboBox != null)
				{
					comboBox.MouseEnter += eventHandler;
				}
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600021A RID: 538 RVA: 0x000245F8 File Offset: 0x000227F8
		// (set) Token: 0x0600021B RID: 539 RVA: 0x0002460C File Offset: 0x0002280C
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600021C RID: 540 RVA: 0x00024620 File Offset: 0x00022820
		// (set) Token: 0x0600021D RID: 541 RVA: 0x00024634 File Offset: 0x00022834
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600021E RID: 542 RVA: 0x00024648 File Offset: 0x00022848
		// (set) Token: 0x0600021F RID: 543 RVA: 0x0002465C File Offset: 0x0002285C
		internal virtual Button Button3
		{
			[CompilerGenerated]
			get
			{
				return this._Button3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button4_Click);
				Button button = this._Button3;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button3 = value;
				button = this._Button3;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000220 RID: 544 RVA: 0x000246A0 File Offset: 0x000228A0
		// (set) Token: 0x06000221 RID: 545 RVA: 0x000246B4 File Offset: 0x000228B4
		internal virtual GroupBox GroupBox2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000222 RID: 546 RVA: 0x000246C8 File Offset: 0x000228C8
		// (set) Token: 0x06000223 RID: 547 RVA: 0x000246DC File Offset: 0x000228DC
		internal virtual TabControl TabControl_Lang
		{
			[CompilerGenerated]
			get
			{
				return this._TabControl_Lang;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.TabControl_Lang_SelectedIndexChanged);
				DrawItemEventHandler drawItemEventHandler = new DrawItemEventHandler(this.TabControl_Lang_DrawItem);
				TabControl tabControl = this._TabControl_Lang;
				if (tabControl != null)
				{
					tabControl.SelectedIndexChanged -= eventHandler;
					tabControl.DrawItem -= drawItemEventHandler;
				}
				this._TabControl_Lang = value;
				tabControl = this._TabControl_Lang;
				if (tabControl != null)
				{
					tabControl.SelectedIndexChanged += eventHandler;
					tabControl.DrawItem += drawItemEventHandler;
				}
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000224 RID: 548 RVA: 0x0002473C File Offset: 0x0002293C
		// (set) Token: 0x06000225 RID: 549 RVA: 0x00024750 File Offset: 0x00022950
		internal virtual TabPage TabPage_Lang02
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00024764 File Offset: 0x00022964
		// (set) Token: 0x06000227 RID: 551 RVA: 0x00024778 File Offset: 0x00022978
		internal virtual TabPage TabPage_Lang03
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000228 RID: 552 RVA: 0x0002478C File Offset: 0x0002298C
		// (set) Token: 0x06000229 RID: 553 RVA: 0x000247A0 File Offset: 0x000229A0
		internal virtual TabPage TabPage_Lang04
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600022A RID: 554 RVA: 0x000247B4 File Offset: 0x000229B4
		// (set) Token: 0x0600022B RID: 555 RVA: 0x000247C8 File Offset: 0x000229C8
		internal virtual TabPage TabPage_Lang05
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600022C RID: 556 RVA: 0x000247DC File Offset: 0x000229DC
		// (set) Token: 0x0600022D RID: 557 RVA: 0x000247F0 File Offset: 0x000229F0
		internal virtual TabPage TabPage_Lang06
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00024804 File Offset: 0x00022A04
		// (set) Token: 0x0600022F RID: 559 RVA: 0x00024818 File Offset: 0x00022A18
		internal virtual TabPage TabPage_Lang07
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0002482C File Offset: 0x00022A2C
		// (set) Token: 0x06000231 RID: 561 RVA: 0x00024840 File Offset: 0x00022A40
		internal virtual Button Button33
		{
			[CompilerGenerated]
			get
			{
				return this._Button33;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button33_Click);
				Button button = this._Button33;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button33 = value;
				button = this._Button33;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00024884 File Offset: 0x00022A84
		// (set) Token: 0x06000233 RID: 563 RVA: 0x00024898 File Offset: 0x00022A98
		internal virtual CheckBox CheckBox2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000234 RID: 564 RVA: 0x000248AC File Offset: 0x00022AAC
		// (set) Token: 0x06000235 RID: 565 RVA: 0x000248C0 File Offset: 0x00022AC0
		internal virtual CheckBox CheckBox3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000236 RID: 566 RVA: 0x000248D4 File Offset: 0x00022AD4
		// (set) Token: 0x06000237 RID: 567 RVA: 0x000248E8 File Offset: 0x00022AE8
		internal virtual CheckBox CheckBox4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000238 RID: 568 RVA: 0x000248FC File Offset: 0x00022AFC
		// (set) Token: 0x06000239 RID: 569 RVA: 0x00024910 File Offset: 0x00022B10
		internal virtual CheckBox CheckBox5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00024924 File Offset: 0x00022B24
		// (set) Token: 0x0600023B RID: 571 RVA: 0x00024938 File Offset: 0x00022B38
		internal virtual CheckBox CheckBox6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0002494C File Offset: 0x00022B4C
		// (set) Token: 0x0600023D RID: 573 RVA: 0x00024960 File Offset: 0x00022B60
		internal virtual GroupBox GroupBox3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00024974 File Offset: 0x00022B74
		// (set) Token: 0x0600023F RID: 575 RVA: 0x00024988 File Offset: 0x00022B88
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0002499C File Offset: 0x00022B9C
		// (set) Token: 0x06000241 RID: 577 RVA: 0x000249B0 File Offset: 0x00022BB0
		internal virtual ComboBox ComboBox2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000242 RID: 578 RVA: 0x000249C4 File Offset: 0x00022BC4
		// (set) Token: 0x06000243 RID: 579 RVA: 0x000249D8 File Offset: 0x00022BD8
		internal virtual ComboBox ComboBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000244 RID: 580 RVA: 0x000249EC File Offset: 0x00022BEC
		// (set) Token: 0x06000245 RID: 581 RVA: 0x00024A00 File Offset: 0x00022C00
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00024A14 File Offset: 0x00022C14
		// (set) Token: 0x06000247 RID: 583 RVA: 0x00024A28 File Offset: 0x00022C28
		internal virtual Button Button5
		{
			[CompilerGenerated]
			get
			{
				return this._Button5;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button5_Click);
				Button button = this._Button5;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button5 = value;
				button = this._Button5;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00024A6C File Offset: 0x00022C6C
		// (set) Token: 0x06000249 RID: 585 RVA: 0x00024A80 File Offset: 0x00022C80
		internal virtual Button Button6
		{
			[CompilerGenerated]
			get
			{
				return this._Button6;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button5_Click);
				Button button = this._Button6;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button6 = value;
				button = this._Button6;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600024A RID: 586 RVA: 0x00024AC4 File Offset: 0x00022CC4
		// (set) Token: 0x0600024B RID: 587 RVA: 0x00024AD8 File Offset: 0x00022CD8
		internal virtual GroupBox GroupBox4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600024C RID: 588 RVA: 0x00024AEC File Offset: 0x00022CEC
		// (set) Token: 0x0600024D RID: 589 RVA: 0x00024B00 File Offset: 0x00022D00
		internal virtual Label Label38
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600024E RID: 590 RVA: 0x00024B14 File Offset: 0x00022D14
		// (set) Token: 0x0600024F RID: 591 RVA: 0x00024B28 File Offset: 0x00022D28
		internal virtual Label Label15
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000250 RID: 592 RVA: 0x00024B3C File Offset: 0x00022D3C
		// (set) Token: 0x06000251 RID: 593 RVA: 0x00024B50 File Offset: 0x00022D50
		internal virtual ComboBox ComboBox11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000252 RID: 594 RVA: 0x00024B64 File Offset: 0x00022D64
		// (set) Token: 0x06000253 RID: 595 RVA: 0x00024B78 File Offset: 0x00022D78
		internal virtual ComboBox ComboBox02
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox02;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler keyPressEventHandler = new KeyPressEventHandler(this.ComboBox2_KeyPress);
				EventHandler eventHandler = new EventHandler(this.Combobox02_TextChanged);
				ComboBox comboBox = this._ComboBox02;
				if (comboBox != null)
				{
					comboBox.KeyPress -= keyPressEventHandler;
					comboBox.TextChanged -= eventHandler;
				}
				this._ComboBox02 = value;
				comboBox = this._ComboBox02;
				if (comboBox != null)
				{
					comboBox.KeyPress += keyPressEventHandler;
					comboBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000254 RID: 596 RVA: 0x00024BD8 File Offset: 0x00022DD8
		// (set) Token: 0x06000255 RID: 597 RVA: 0x00024BEC File Offset: 0x00022DEC
		internal virtual ComboBox ComboBox10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000256 RID: 598 RVA: 0x00024C00 File Offset: 0x00022E00
		// (set) Token: 0x06000257 RID: 599 RVA: 0x00024C14 File Offset: 0x00022E14
		internal virtual Label Label14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00024C28 File Offset: 0x00022E28
		// (set) Token: 0x06000259 RID: 601 RVA: 0x00024C3C File Offset: 0x00022E3C
		internal virtual Label Label19
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00024C50 File Offset: 0x00022E50
		// (set) Token: 0x0600025B RID: 603 RVA: 0x00024C64 File Offset: 0x00022E64
		internal virtual ComboBox ComboBox04
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox04;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Combobox04_SelectedIndexChanged);
				EventHandler eventHandler2 = new EventHandler(this.Combobox04_SelectedValueChanged);
				ComboBox comboBox = this._ComboBox04;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
					comboBox.SelectedValueChanged -= eventHandler2;
				}
				this._ComboBox04 = value;
				comboBox = this._ComboBox04;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
					comboBox.SelectedValueChanged += eventHandler2;
				}
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00024CC4 File Offset: 0x00022EC4
		// (set) Token: 0x0600025D RID: 605 RVA: 0x00024CD8 File Offset: 0x00022ED8
		internal virtual Button Button7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00024CEC File Offset: 0x00022EEC
		// (set) Token: 0x0600025F RID: 607 RVA: 0x00024D00 File Offset: 0x00022F00
		internal virtual ComboBox ComboBox9
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox9;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBox9_MouseEnter);
				ComboBox comboBox = this._ComboBox9;
				if (comboBox != null)
				{
					comboBox.MouseEnter -= eventHandler;
				}
				this._ComboBox9 = value;
				comboBox = this._ComboBox9;
				if (comboBox != null)
				{
					comboBox.MouseEnter += eventHandler;
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00024D44 File Offset: 0x00022F44
		// (set) Token: 0x06000261 RID: 609 RVA: 0x00024D58 File Offset: 0x00022F58
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000262 RID: 610 RVA: 0x00024D6C File Offset: 0x00022F6C
		// (set) Token: 0x06000263 RID: 611 RVA: 0x00024D80 File Offset: 0x00022F80
		internal virtual TabPage TabPage_Lang01
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00024D94 File Offset: 0x00022F94
		// (set) Token: 0x06000265 RID: 613 RVA: 0x00024DA8 File Offset: 0x00022FA8
		internal virtual Button Button8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00024DBC File Offset: 0x00022FBC
		// (set) Token: 0x06000267 RID: 615 RVA: 0x00024DD0 File Offset: 0x00022FD0
		internal virtual Button Button9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000268 RID: 616 RVA: 0x00024DE4 File Offset: 0x00022FE4
		// (set) Token: 0x06000269 RID: 617 RVA: 0x00024DF8 File Offset: 0x00022FF8
		internal virtual Label Label6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600026A RID: 618 RVA: 0x00024E0C File Offset: 0x0002300C
		// (set) Token: 0x0600026B RID: 619 RVA: 0x00024E20 File Offset: 0x00023020
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600026C RID: 620 RVA: 0x00024E34 File Offset: 0x00023034
		// (set) Token: 0x0600026D RID: 621 RVA: 0x00024E48 File Offset: 0x00023048
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00024E5C File Offset: 0x0002305C
		// (set) Token: 0x0600026F RID: 623 RVA: 0x00024E70 File Offset: 0x00023070
		internal virtual ComboBox ComboBox5_2
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox5_2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler keyPressEventHandler = new KeyPressEventHandler(this.ComboBox2_KeyPress);
				EventHandler eventHandler = new EventHandler(this.Combobox5_2_TextChanged);
				ComboBox comboBox = this._ComboBox5_2;
				if (comboBox != null)
				{
					comboBox.KeyPress -= keyPressEventHandler;
					comboBox.TextChanged -= eventHandler;
				}
				this._ComboBox5_2 = value;
				comboBox = this._ComboBox5_2;
				if (comboBox != null)
				{
					comboBox.KeyPress += keyPressEventHandler;
					comboBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000270 RID: 624 RVA: 0x00024ED0 File Offset: 0x000230D0
		// (set) Token: 0x06000271 RID: 625 RVA: 0x00024EE4 File Offset: 0x000230E4
		internal virtual GroupBox GroupBox0
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00024EF8 File Offset: 0x000230F8
		// (set) Token: 0x06000273 RID: 627 RVA: 0x00024F0C File Offset: 0x0002310C
		internal virtual ToolStrip ToolStrip1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000274 RID: 628 RVA: 0x00024F20 File Offset: 0x00023120
		// (set) Token: 0x06000275 RID: 629 RVA: 0x00024F34 File Offset: 0x00023134
		internal virtual ToolStripDropDownButton ToolStrip1_DropDown
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000276 RID: 630 RVA: 0x00024F48 File Offset: 0x00023148
		// (set) Token: 0x06000277 RID: 631 RVA: 0x00024F5C File Offset: 0x0002315C
		internal virtual ToolStripMenuItem ToolStrip1_Other
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000278 RID: 632 RVA: 0x00024F70 File Offset: 0x00023170
		// (set) Token: 0x06000279 RID: 633 RVA: 0x00024F84 File Offset: 0x00023184
		internal virtual ToolStripMenuItem ToolStrip1_COGO
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600027A RID: 634 RVA: 0x00024F98 File Offset: 0x00023198
		// (set) Token: 0x0600027B RID: 635 RVA: 0x00024FAC File Offset: 0x000231AC
		internal virtual ToolStripMenuItem ToolStrip1_Alignment
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600027C RID: 636 RVA: 0x00024FC0 File Offset: 0x000231C0
		// (set) Token: 0x0600027D RID: 637 RVA: 0x00024FD4 File Offset: 0x000231D4
		internal virtual ToolStripMenuItem ToolStrip1_Surface
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600027E RID: 638 RVA: 0x00024FE8 File Offset: 0x000231E8
		// (set) Token: 0x0600027F RID: 639 RVA: 0x00024FFC File Offset: 0x000231FC
		internal virtual ToolStripMenuItem ToolStrip1_Corridor
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000280 RID: 640 RVA: 0x00025010 File Offset: 0x00023210
		// (set) Token: 0x06000281 RID: 641 RVA: 0x00025024 File Offset: 0x00023224
		internal virtual Label Label9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000282 RID: 642 RVA: 0x00025038 File Offset: 0x00023238
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0002504C File Offset: 0x0002324C
		internal virtual Label Label10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000284 RID: 644 RVA: 0x00025060 File Offset: 0x00023260
		// (set) Token: 0x06000285 RID: 645 RVA: 0x00025074 File Offset: 0x00023274
		internal virtual ComboBox ComboBox5
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox5;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler keyPressEventHandler = new KeyPressEventHandler(this.ComboBox2_KeyPress);
				EventHandler eventHandler = new EventHandler(this.Combobox5_TextChanged);
				ComboBox comboBox = this._ComboBox5;
				if (comboBox != null)
				{
					comboBox.KeyPress -= keyPressEventHandler;
					comboBox.TextChanged -= eventHandler;
				}
				this._ComboBox5 = value;
				comboBox = this._ComboBox5;
				if (comboBox != null)
				{
					comboBox.KeyPress += keyPressEventHandler;
					comboBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000286 RID: 646 RVA: 0x000250D4 File Offset: 0x000232D4
		// (set) Token: 0x06000287 RID: 647 RVA: 0x000250E8 File Offset: 0x000232E8
		internal virtual CheckBox CheckBox01
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000288 RID: 648 RVA: 0x000250FC File Offset: 0x000232FC
		// (set) Token: 0x06000289 RID: 649 RVA: 0x00025110 File Offset: 0x00023310
		internal virtual CheckBox CheckBox02
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600028A RID: 650 RVA: 0x00025124 File Offset: 0x00023324
		// (set) Token: 0x0600028B RID: 651 RVA: 0x00025138 File Offset: 0x00023338
		internal virtual CheckBox CheckBox04
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0002514C File Offset: 0x0002334C
		// (set) Token: 0x0600028D RID: 653 RVA: 0x00025160 File Offset: 0x00023360
		internal virtual CheckBox CheckBox03
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600028E RID: 654 RVA: 0x00025174 File Offset: 0x00023374
		// (set) Token: 0x0600028F RID: 655 RVA: 0x00025188 File Offset: 0x00023388
		internal virtual CheckBox CheckBox05
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0002519C File Offset: 0x0002339C
		// (set) Token: 0x06000291 RID: 657 RVA: 0x000251B0 File Offset: 0x000233B0
		internal virtual Button Button10
		{
			[CompilerGenerated]
			get
			{
				return this._Button10;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button1_Click);
				Button button = this._Button10;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button10 = value;
				button = this._Button10;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000292 RID: 658 RVA: 0x000251F4 File Offset: 0x000233F4
		// (set) Token: 0x06000293 RID: 659 RVA: 0x00025208 File Offset: 0x00023408
		internal virtual ComboBox ComboBox12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0002521C File Offset: 0x0002341C
		// (set) Token: 0x06000295 RID: 661 RVA: 0x00025230 File Offset: 0x00023430
		internal virtual Label Label11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000296 RID: 662 RVA: 0x00025244 File Offset: 0x00023444
		// (set) Token: 0x06000297 RID: 663 RVA: 0x00025258 File Offset: 0x00023458
		internal virtual Label Label12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0002526C File Offset: 0x0002346C
		// (set) Token: 0x06000299 RID: 665 RVA: 0x00025280 File Offset: 0x00023480
		internal virtual ComboBox ComboBox13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600029A RID: 666 RVA: 0x00025294 File Offset: 0x00023494
		// (set) Token: 0x0600029B RID: 667 RVA: 0x000252A8 File Offset: 0x000234A8
		internal virtual CheckBox CheckBox7
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBox7;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBox7_CheckedChanged);
				CheckBox checkBox = this._CheckBox7;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBox7 = value;
				checkBox = this._CheckBox7;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600029C RID: 668 RVA: 0x000252EC File Offset: 0x000234EC
		// (set) Token: 0x0600029D RID: 669 RVA: 0x00025300 File Offset: 0x00023500
		internal virtual ComboBox ComboBox6
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox6;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBox9_MouseEnter);
				ComboBox comboBox = this._ComboBox6;
				if (comboBox != null)
				{
					comboBox.MouseEnter -= eventHandler;
				}
				this._ComboBox6 = value;
				comboBox = this._ComboBox6;
				if (comboBox != null)
				{
					comboBox.MouseEnter += eventHandler;
				}
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600029E RID: 670 RVA: 0x00025344 File Offset: 0x00023544
		// (set) Token: 0x0600029F RID: 671 RVA: 0x00025358 File Offset: 0x00023558
		internal virtual TabControl TabControl1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0002536C File Offset: 0x0002356C
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x00025380 File Offset: 0x00023580
		internal virtual Label Label13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x00025394 File Offset: 0x00023594
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x000253A8 File Offset: 0x000235A8
		internal virtual ComboBox ComboBox03
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox03;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBox03_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBox03;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._ComboBox03 = value;
				comboBox = this._ComboBox03;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x000253EC File Offset: 0x000235EC
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x00025400 File Offset: 0x00023600
		internal virtual TextBox TextBox_Gap_Top
		{
			[CompilerGenerated]
			get
			{
				return this._TextBox_Gap_Top;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler keyPressEventHandler = new KeyPressEventHandler(this.TextBox_Gap_Top_KeyPress);
				EventHandler eventHandler = new EventHandler(this.TextBox_Gap_Top_TextChanged);
				TextBox textBox = this._TextBox_Gap_Top;
				if (textBox != null)
				{
					textBox.KeyPress -= keyPressEventHandler;
					textBox.Validated -= eventHandler;
				}
				this._TextBox_Gap_Top = value;
				textBox = this._TextBox_Gap_Top;
				if (textBox != null)
				{
					textBox.KeyPress += keyPressEventHandler;
					textBox.Validated += eventHandler;
				}
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x00025460 File Offset: 0x00023660
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x00025474 File Offset: 0x00023674
		internal virtual TextBox TextBox_Gap_Bottom
		{
			[CompilerGenerated]
			get
			{
				return this._TextBox_Gap_Bottom;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler keyPressEventHandler = new KeyPressEventHandler(this.TextBox_Gap_Top_KeyPress);
				EventHandler eventHandler = new EventHandler(this.TextBox_Gap_Top_TextChanged);
				TextBox textBox = this._TextBox_Gap_Bottom;
				if (textBox != null)
				{
					textBox.KeyPress -= keyPressEventHandler;
					textBox.Validated -= eventHandler;
				}
				this._TextBox_Gap_Bottom = value;
				textBox = this._TextBox_Gap_Bottom;
				if (textBox != null)
				{
					textBox.KeyPress += keyPressEventHandler;
					textBox.Validated += eventHandler;
				}
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x000254D4 File Offset: 0x000236D4
		// (set) Token: 0x060002A9 RID: 681 RVA: 0x000254E8 File Offset: 0x000236E8
		internal virtual TextBox TextBox_Gap_Left
		{
			[CompilerGenerated]
			get
			{
				return this._TextBox_Gap_Left;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler keyPressEventHandler = new KeyPressEventHandler(this.TextBox_Gap_Top_KeyPress);
				EventHandler eventHandler = new EventHandler(this.TextBox_Gap_Top_TextChanged);
				TextBox textBox = this._TextBox_Gap_Left;
				if (textBox != null)
				{
					textBox.KeyPress -= keyPressEventHandler;
					textBox.Validated -= eventHandler;
				}
				this._TextBox_Gap_Left = value;
				textBox = this._TextBox_Gap_Left;
				if (textBox != null)
				{
					textBox.KeyPress += keyPressEventHandler;
					textBox.Validated += eventHandler;
				}
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060002AA RID: 682 RVA: 0x00025548 File Offset: 0x00023748
		// (set) Token: 0x060002AB RID: 683 RVA: 0x0002555C File Offset: 0x0002375C
		internal virtual TextBox TextBox_Gap_Right
		{
			[CompilerGenerated]
			get
			{
				return this._TextBox_Gap_Right;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler keyPressEventHandler = new KeyPressEventHandler(this.TextBox_Gap_Top_KeyPress);
				EventHandler eventHandler = new EventHandler(this.TextBox_Gap_Top_TextChanged);
				TextBox textBox = this._TextBox_Gap_Right;
				if (textBox != null)
				{
					textBox.KeyPress -= keyPressEventHandler;
					textBox.Validated -= eventHandler;
				}
				this._TextBox_Gap_Right = value;
				textBox = this._TextBox_Gap_Right;
				if (textBox != null)
				{
					textBox.KeyPress += keyPressEventHandler;
					textBox.Validated += eventHandler;
				}
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060002AC RID: 684 RVA: 0x000255BC File Offset: 0x000237BC
		// (set) Token: 0x060002AD RID: 685 RVA: 0x000255D0 File Offset: 0x000237D0
		internal virtual Button Button_Paper_LandScape
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060002AE RID: 686 RVA: 0x000255E4 File Offset: 0x000237E4
		// (set) Token: 0x060002AF RID: 687 RVA: 0x000255F8 File Offset: 0x000237F8
		internal virtual GroupBox GroupBox5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0002560C File Offset: 0x0002380C
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x00025620 File Offset: 0x00023820
		internal virtual ComboBox ComboBox05
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x00025634 File Offset: 0x00023834
		// (set) Token: 0x060002B3 RID: 691 RVA: 0x00025648 File Offset: 0x00023848
		internal virtual Label Label16
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0002565C File Offset: 0x0002385C
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x00025670 File Offset: 0x00023870
		internal virtual CheckBox CheckBox8
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBox8;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBox8_CheckedChanged);
				CheckBox checkBox = this._CheckBox8;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBox8 = value;
				checkBox = this._CheckBox8;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x000256B4 File Offset: 0x000238B4
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x000256C8 File Offset: 0x000238C8
		internal virtual ComboBox ComboBox06
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox06;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBox06_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBox06;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._ComboBox06 = value;
				comboBox = this._ComboBox06;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0002570C File Offset: 0x0002390C
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x00025720 File Offset: 0x00023920
		internal virtual Label Label17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002BA RID: 698 RVA: 0x00025734 File Offset: 0x00023934
		// (set) Token: 0x060002BB RID: 699 RVA: 0x00025748 File Offset: 0x00023948
		internal virtual Button Button_Paper_Portrait
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0002575C File Offset: 0x0002395C
		// (set) Token: 0x060002BD RID: 701 RVA: 0x00025770 File Offset: 0x00023970
		internal virtual Button Button12
		{
			[CompilerGenerated]
			get
			{
				return this._Button12;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button12_Click);
				EventHandler eventHandler2 = new EventHandler(this.Button12_MouseEnter);
				Button button = this._Button12;
				if (button != null)
				{
					button.Click -= eventHandler;
					button.MouseEnter -= eventHandler2;
				}
				this._Button12 = value;
				button = this._Button12;
				if (button != null)
				{
					button.Click += eventHandler;
					button.MouseEnter += eventHandler2;
				}
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002BE RID: 702 RVA: 0x000257D0 File Offset: 0x000239D0
		// (set) Token: 0x060002BF RID: 703 RVA: 0x000257E4 File Offset: 0x000239E4
		internal virtual Button Button13
		{
			[CompilerGenerated]
			get
			{
				return this._Button13;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = delegate(object sender, EventArgs e)
				{
					this.Button13_Click(RuntimeHelpers.GetObjectValue(sender), e, "");
				};
				EventHandler eventHandler2 = new EventHandler(this.Button13_Click);
				Button button = this._Button13;
				if (button != null)
				{
					button.Click -= eventHandler;
					button.Click -= eventHandler2;
				}
				this._Button13 = value;
				button = this._Button13;
				if (button != null)
				{
					button.Click += eventHandler;
					button.Click += eventHandler2;
				}
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x00025844 File Offset: 0x00023A44
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x00025858 File Offset: 0x00023A58
		internal virtual ComboBox ComboBox01
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox01;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBox01_Click);
				EventHandler eventHandler2 = new EventHandler(this.ComboBox01_MouseEnter);
				EventHandler eventHandler3 = new EventHandler(this.ComboBox01_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBox01;
				if (comboBox != null)
				{
					comboBox.Click -= eventHandler;
					comboBox.MouseEnter -= eventHandler2;
					comboBox.SelectedIndexChanged -= eventHandler3;
				}
				this._ComboBox01 = value;
				comboBox = this._ComboBox01;
				if (comboBox != null)
				{
					comboBox.Click += eventHandler;
					comboBox.MouseEnter += eventHandler2;
					comboBox.SelectedIndexChanged += eventHandler3;
				}
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x000258D4 File Offset: 0x00023AD4
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x000258E8 File Offset: 0x00023AE8
		internal virtual RadioButton RadioButton2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x000258FC File Offset: 0x00023AFC
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x00025910 File Offset: 0x00023B10
		internal virtual RadioButton RadioButton1
		{
			[CompilerGenerated]
			get
			{
				return this._RadioButton1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.RadioButton1_CheckedChanged);
				RadioButton radioButton = this._RadioButton1;
				if (radioButton != null)
				{
					radioButton.CheckedChanged -= eventHandler;
				}
				this._RadioButton1 = value;
				radioButton = this._RadioButton1;
				if (radioButton != null)
				{
					radioButton.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x00025954 File Offset: 0x00023B54
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x00025968 File Offset: 0x00023B68
		internal virtual Button Button16
		{
			[CompilerGenerated]
			get
			{
				return this._Button16;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button16_Click);
				Button button = this._Button16;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button16 = value;
				button = this._Button16;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x000259AC File Offset: 0x00023BAC
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x000259C0 File Offset: 0x00023BC0
		internal virtual TabPage TabPage1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002CA RID: 714 RVA: 0x000259D4 File Offset: 0x00023BD4
		// (set) Token: 0x060002CB RID: 715 RVA: 0x000259E8 File Offset: 0x00023BE8
		internal virtual ToolStrip ToolStrip3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002CC RID: 716 RVA: 0x000259FC File Offset: 0x00023BFC
		// (set) Token: 0x060002CD RID: 717 RVA: 0x00025A10 File Offset: 0x00023C10
		internal virtual ToolStripDropDownButton ToolStrip3_FrameInit0
		{
			[CompilerGenerated]
			get
			{
				return this._ToolStrip3_FrameInit0;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PaintEventHandler paintEventHandler = new PaintEventHandler(this.ToolStrip3_FrameInit0_Paint);
				ToolStripDropDownButton toolStripDropDownButton = this._ToolStrip3_FrameInit0;
				if (toolStripDropDownButton != null)
				{
					toolStripDropDownButton.Paint -= paintEventHandler;
				}
				this._ToolStrip3_FrameInit0 = value;
				toolStripDropDownButton = this._ToolStrip3_FrameInit0;
				if (toolStripDropDownButton != null)
				{
					toolStripDropDownButton.Paint += paintEventHandler;
				}
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002CE RID: 718 RVA: 0x00025A54 File Offset: 0x00023C54
		// (set) Token: 0x060002CF RID: 719 RVA: 0x00025A68 File Offset: 0x00023C68
		internal virtual ToolStripMenuItem ToolStrip3_FrameInit1
		{
			[CompilerGenerated]
			get
			{
				return this._ToolStrip3_FrameInit1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = delegate(object sender, EventArgs e)
				{
					this.ToolStrip3_FrameInit1_Click(RuntimeHelpers.GetObjectValue(sender), e, null);
				};
				ToolStripMenuItem toolStripMenuItem = this._ToolStrip3_FrameInit1;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click -= eventHandler;
				}
				this._ToolStrip3_FrameInit1 = value;
				toolStripMenuItem = this._ToolStrip3_FrameInit1;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x00025AAC File Offset: 0x00023CAC
		// (set) Token: 0x060002D1 RID: 721 RVA: 0x00025AC0 File Offset: 0x00023CC0
		internal virtual ToolStripMenuItem ToolStrip3_FrameInit2
		{
			[CompilerGenerated]
			get
			{
				return this._ToolStrip3_FrameInit2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ToolStrip3_FrameInit2_Click);
				ToolStripMenuItem toolStripMenuItem = this._ToolStrip3_FrameInit2;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click -= eventHandler;
				}
				this._ToolStrip3_FrameInit2 = value;
				toolStripMenuItem = this._ToolStrip3_FrameInit2;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x00025B04 File Offset: 0x00023D04
		// (set) Token: 0x060002D3 RID: 723 RVA: 0x00025B18 File Offset: 0x00023D18
		internal virtual ToolStripMenuItem ToolStrip3_FrameInit3
		{
			[CompilerGenerated]
			get
			{
				return this._ToolStrip3_FrameInit3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ToolStrip3_FrameInit3_Click);
				ToolStripMenuItem toolStripMenuItem = this._ToolStrip3_FrameInit3;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click -= eventHandler;
				}
				this._ToolStrip3_FrameInit3 = value;
				toolStripMenuItem = this._ToolStrip3_FrameInit3;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x00025B5C File Offset: 0x00023D5C
		// (set) Token: 0x060002D5 RID: 725 RVA: 0x00025B70 File Offset: 0x00023D70
		internal virtual TabPage TabPage2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x00025B84 File Offset: 0x00023D84
		// (set) Token: 0x060002D7 RID: 727 RVA: 0x00025B98 File Offset: 0x00023D98
		internal virtual ListBox ListBox1
		{
			[CompilerGenerated]
			get
			{
				return this._ListBox1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ListBox1_DoubleClick);
				ListBox listBox = this._ListBox1;
				if (listBox != null)
				{
					listBox.DoubleClick -= eventHandler;
				}
				this._ListBox1 = value;
				listBox = this._ListBox1;
				if (listBox != null)
				{
					listBox.DoubleClick += eventHandler;
				}
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x00025BDC File Offset: 0x00023DDC
		// (set) Token: 0x060002D9 RID: 729 RVA: 0x00025BF0 File Offset: 0x00023DF0
		internal virtual Button Button17
		{
			[CompilerGenerated]
			get
			{
				return this._Button17;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button17_Click);
				Button button = this._Button17;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button17 = value;
				button = this._Button17;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002DA RID: 730 RVA: 0x00025C34 File Offset: 0x00023E34
		// (set) Token: 0x060002DB RID: 731 RVA: 0x00025C48 File Offset: 0x00023E48
		internal virtual ComboBox ComboBox18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002DC RID: 732 RVA: 0x00025C5C File Offset: 0x00023E5C
		// (set) Token: 0x060002DD RID: 733 RVA: 0x00025C70 File Offset: 0x00023E70
		internal virtual Button Button18
		{
			[CompilerGenerated]
			get
			{
				return this._Button18;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button18_Click);
				Button button = this._Button18;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button18 = value;
				button = this._Button18;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002DE RID: 734 RVA: 0x00025CB4 File Offset: 0x00023EB4
		// (set) Token: 0x060002DF RID: 735 RVA: 0x00025CC8 File Offset: 0x00023EC8
		internal virtual Label Label20
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x00025CDC File Offset: 0x00023EDC
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x00025CF0 File Offset: 0x00023EF0
		internal virtual ComboBox ComboBox08
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox08;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler keyPressEventHandler = new KeyPressEventHandler(this.ComboBox2_KeyPress);
				EventHandler eventHandler = new EventHandler(this.ComboBox08_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBox08;
				if (comboBox != null)
				{
					comboBox.KeyPress -= keyPressEventHandler;
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._ComboBox08 = value;
				comboBox = this._ComboBox08;
				if (comboBox != null)
				{
					comboBox.KeyPress += keyPressEventHandler;
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x00025D50 File Offset: 0x00023F50
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x00025D64 File Offset: 0x00023F64
		internal virtual Label Label18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x00025D78 File Offset: 0x00023F78
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x00025D8C File Offset: 0x00023F8C
		internal virtual ComboBox ComboBox07
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox07;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler keyPressEventHandler = new KeyPressEventHandler(this.ComboBox2_KeyPress);
				ComboBox comboBox = this._ComboBox07;
				if (comboBox != null)
				{
					comboBox.KeyPress -= keyPressEventHandler;
				}
				this._ComboBox07 = value;
				comboBox = this._ComboBox07;
				if (comboBox != null)
				{
					comboBox.KeyPress += keyPressEventHandler;
				}
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x00025DD0 File Offset: 0x00023FD0
		// (set) Token: 0x060002E7 RID: 743 RVA: 0x00025DE4 File Offset: 0x00023FE4
		internal virtual CheckBox CheckBox9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x00025DF8 File Offset: 0x00023FF8
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x00025E0C File Offset: 0x0002400C
		internal virtual CheckBox CheckBox10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00025E20 File Offset: 0x00024020
		// (set) Token: 0x060002EB RID: 747 RVA: 0x00025E34 File Offset: 0x00024034
		internal virtual Label Label21
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002EC RID: 748 RVA: 0x00025E48 File Offset: 0x00024048
		// (set) Token: 0x060002ED RID: 749 RVA: 0x00025E5C File Offset: 0x0002405C
		internal virtual CheckBox CheckBox11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002EE RID: 750 RVA: 0x00025E70 File Offset: 0x00024070
		// (set) Token: 0x060002EF RID: 751 RVA: 0x00025E84 File Offset: 0x00024084
		internal virtual CheckBox CheckBox12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x00025E98 File Offset: 0x00024098
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x00025EAC File Offset: 0x000240AC
		internal virtual Button Button11
		{
			[CompilerGenerated]
			get
			{
				return this._Button11;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = delegate(object sender, EventArgs e)
				{
					this.Button11_Click(RuntimeHelpers.GetObjectValue(sender), e, null);
				};
				Button button = this._Button11;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button11 = value;
				button = this._Button11;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x00025EF0 File Offset: 0x000240F0
		// (set) Token: 0x060002F3 RID: 755 RVA: 0x00025F04 File Offset: 0x00024104
		internal virtual Button Button19
		{
			[CompilerGenerated]
			get
			{
				return this._Button19;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button19_Click);
				Button button = this._Button19;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button19 = value;
				button = this._Button19;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00025F48 File Offset: 0x00024148
		// (set) Token: 0x060002F5 RID: 757 RVA: 0x00025F5C File Offset: 0x0002415C
		internal virtual TabControl TabControl2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x00025F70 File Offset: 0x00024170
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x00025F84 File Offset: 0x00024184
		internal virtual TabPage Tab_MLINE
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x00025F98 File Offset: 0x00024198
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x00025FAC File Offset: 0x000241AC
		internal virtual TabPage Tab_BLOCK
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002FA RID: 762 RVA: 0x00025FC0 File Offset: 0x000241C0
		// (set) Token: 0x060002FB RID: 763 RVA: 0x00025FD4 File Offset: 0x000241D4
		internal virtual ComboBox ComboBox7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002FC RID: 764 RVA: 0x00025FE8 File Offset: 0x000241E8
		// (set) Token: 0x060002FD RID: 765 RVA: 0x00025FFC File Offset: 0x000241FC
		internal virtual CheckBox CheckBox13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002FE RID: 766 RVA: 0x00026010 File Offset: 0x00024210
		// (set) Token: 0x060002FF RID: 767 RVA: 0x00026024 File Offset: 0x00024224
		internal virtual CheckBox CheckBox14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000300 RID: 768 RVA: 0x00026038 File Offset: 0x00024238
		// (set) Token: 0x06000301 RID: 769 RVA: 0x0002604C File Offset: 0x0002424C
		internal virtual ComboBox ComboBox8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000302 RID: 770 RVA: 0x00026060 File Offset: 0x00024260
		// (set) Token: 0x06000303 RID: 771 RVA: 0x00026074 File Offset: 0x00024274
		internal virtual TabControl TabControl3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00026088 File Offset: 0x00024288
		// (set) Token: 0x06000305 RID: 773 RVA: 0x0002609C File Offset: 0x0002429C
		internal virtual TabPage TabPage3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000306 RID: 774 RVA: 0x000260B0 File Offset: 0x000242B0
		// (set) Token: 0x06000307 RID: 775 RVA: 0x000260C4 File Offset: 0x000242C4
		internal virtual TabPage TabPage4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000308 RID: 776 RVA: 0x000260D8 File Offset: 0x000242D8
		// (set) Token: 0x06000309 RID: 777 RVA: 0x000260EC File Offset: 0x000242EC
		internal virtual Button Button14
		{
			[CompilerGenerated]
			get
			{
				return this._Button14;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button14_Click);
				Button button = this._Button14;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button14 = value;
				button = this._Button14;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00026130 File Offset: 0x00024330
		// (set) Token: 0x0600030B RID: 779 RVA: 0x00026144 File Offset: 0x00024344
		internal virtual Label Label22
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00026158 File Offset: 0x00024358
		// (set) Token: 0x0600030D RID: 781 RVA: 0x0002616C File Offset: 0x0002436C
		internal virtual ComboBox ComboBox17
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox17;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler keyPressEventHandler = new KeyPressEventHandler(this.ComboBox2_KeyPress);
				ComboBox comboBox = this._ComboBox17;
				if (comboBox != null)
				{
					comboBox.KeyPress -= keyPressEventHandler;
				}
				this._ComboBox17 = value;
				comboBox = this._ComboBox17;
				if (comboBox != null)
				{
					comboBox.KeyPress += keyPressEventHandler;
				}
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600030E RID: 782 RVA: 0x000261B0 File Offset: 0x000243B0
		// (set) Token: 0x0600030F RID: 783 RVA: 0x000261C4 File Offset: 0x000243C4
		internal virtual Label Label23
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000310 RID: 784 RVA: 0x000261D8 File Offset: 0x000243D8
		// (set) Token: 0x06000311 RID: 785 RVA: 0x000261EC File Offset: 0x000243EC
		internal virtual ComboBox ComboBox16
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox16;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler keyPressEventHandler = new KeyPressEventHandler(this.ComboBox2_KeyPress);
				ComboBox comboBox = this._ComboBox16;
				if (comboBox != null)
				{
					comboBox.KeyPress -= keyPressEventHandler;
				}
				this._ComboBox16 = value;
				comboBox = this._ComboBox16;
				if (comboBox != null)
				{
					comboBox.KeyPress += keyPressEventHandler;
				}
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000312 RID: 786 RVA: 0x00026230 File Offset: 0x00024430
		// (set) Token: 0x06000313 RID: 787 RVA: 0x00026244 File Offset: 0x00024444
		internal virtual ComboBox ComboBox15
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000314 RID: 788 RVA: 0x00026258 File Offset: 0x00024458
		// (set) Token: 0x06000315 RID: 789 RVA: 0x0002626C File Offset: 0x0002446C
		internal virtual Label Label24
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000316 RID: 790 RVA: 0x00026280 File Offset: 0x00024480
		// (set) Token: 0x06000317 RID: 791 RVA: 0x00026294 File Offset: 0x00024494
		internal virtual Label Label25
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000318 RID: 792 RVA: 0x000262A8 File Offset: 0x000244A8
		// (set) Token: 0x06000319 RID: 793 RVA: 0x000262BC File Offset: 0x000244BC
		internal virtual ComboBox ComboBox14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600031A RID: 794 RVA: 0x000262D0 File Offset: 0x000244D0
		// (set) Token: 0x0600031B RID: 795 RVA: 0x000262E4 File Offset: 0x000244E4
		internal virtual Button Button15
		{
			[CompilerGenerated]
			get
			{
				return this._Button15;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button15_Click);
				Button button = this._Button15;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button15 = value;
				button = this._Button15;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600031C RID: 796 RVA: 0x00026328 File Offset: 0x00024528
		// (set) Token: 0x0600031D RID: 797 RVA: 0x0002633C File Offset: 0x0002453C
		internal virtual Label Label26
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600031E RID: 798 RVA: 0x00026350 File Offset: 0x00024550
		// (set) Token: 0x0600031F RID: 799 RVA: 0x00026364 File Offset: 0x00024564
		internal virtual ComboBox ComboBox34
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox34;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler keyPressEventHandler = new KeyPressEventHandler(this.ComboBox2_KeyPress);
				ComboBox comboBox = this._ComboBox34;
				if (comboBox != null)
				{
					comboBox.KeyPress -= keyPressEventHandler;
				}
				this._ComboBox34 = value;
				comboBox = this._ComboBox34;
				if (comboBox != null)
				{
					comboBox.KeyPress += keyPressEventHandler;
				}
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000320 RID: 800 RVA: 0x000263A8 File Offset: 0x000245A8
		// (set) Token: 0x06000321 RID: 801 RVA: 0x000263BC File Offset: 0x000245BC
		internal virtual Label Label27
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000322 RID: 802 RVA: 0x000263D0 File Offset: 0x000245D0
		// (set) Token: 0x06000323 RID: 803 RVA: 0x000263E4 File Offset: 0x000245E4
		internal virtual ComboBox ComboBox33
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox33;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyPressEventHandler keyPressEventHandler = new KeyPressEventHandler(this.ComboBox2_KeyPress);
				ComboBox comboBox = this._ComboBox33;
				if (comboBox != null)
				{
					comboBox.KeyPress -= keyPressEventHandler;
				}
				this._ComboBox33 = value;
				comboBox = this._ComboBox33;
				if (comboBox != null)
				{
					comboBox.KeyPress += keyPressEventHandler;
				}
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00026428 File Offset: 0x00024628
		// (set) Token: 0x06000325 RID: 805 RVA: 0x0002643C File Offset: 0x0002463C
		internal virtual ComboBox ComboBox32
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000326 RID: 806 RVA: 0x00026450 File Offset: 0x00024650
		// (set) Token: 0x06000327 RID: 807 RVA: 0x00026464 File Offset: 0x00024664
		internal virtual Label Label28
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00026478 File Offset: 0x00024678
		// (set) Token: 0x06000329 RID: 809 RVA: 0x0002648C File Offset: 0x0002468C
		internal virtual Label Label29
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600032A RID: 810 RVA: 0x000264A0 File Offset: 0x000246A0
		// (set) Token: 0x0600032B RID: 811 RVA: 0x000264B4 File Offset: 0x000246B4
		internal virtual ComboBox ComboBox31
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600032C RID: 812 RVA: 0x000264C8 File Offset: 0x000246C8
		// (set) Token: 0x0600032D RID: 813 RVA: 0x000264DC File Offset: 0x000246DC
		internal virtual Label Label30
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600032E RID: 814 RVA: 0x000264F0 File Offset: 0x000246F0
		// (set) Token: 0x0600032F RID: 815 RVA: 0x00026504 File Offset: 0x00024704
		internal virtual CheckBox CheckBox15
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00026518 File Offset: 0x00024718
		// (set) Token: 0x06000331 RID: 817 RVA: 0x0002652C File Offset: 0x0002472C
		internal virtual Button Button200
		{
			[CompilerGenerated]
			get
			{
				return this._Button200;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button200_Click);
				Button button = this._Button200;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button200 = value;
				button = this._Button200;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00026570 File Offset: 0x00024770
		// (set) Token: 0x06000333 RID: 819 RVA: 0x00026584 File Offset: 0x00024784
		internal virtual ComboBox ComboBox23
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox23;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBox9_MouseEnter);
				ComboBox comboBox = this._ComboBox23;
				if (comboBox != null)
				{
					comboBox.MouseEnter -= eventHandler;
				}
				this._ComboBox23 = value;
				comboBox = this._ComboBox23;
				if (comboBox != null)
				{
					comboBox.MouseEnter += eventHandler;
				}
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000334 RID: 820 RVA: 0x000265C8 File Offset: 0x000247C8
		// (set) Token: 0x06000335 RID: 821 RVA: 0x000265DC File Offset: 0x000247DC
		internal virtual GroupBox GroupBox6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000336 RID: 822 RVA: 0x000265F0 File Offset: 0x000247F0
		// (set) Token: 0x06000337 RID: 823 RVA: 0x00026604 File Offset: 0x00024804
		internal virtual Button Button21
		{
			[CompilerGenerated]
			get
			{
				return this._Button21;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button21_Click);
				Button button = this._Button21;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button21 = value;
				button = this._Button21;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000338 RID: 824 RVA: 0x00026648 File Offset: 0x00024848
		// (set) Token: 0x06000339 RID: 825 RVA: 0x0002665C File Offset: 0x0002485C
		internal virtual Button Button20
		{
			[CompilerGenerated]
			get
			{
				return this._Button20;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button20_Click);
				Button button = this._Button20;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button20 = value;
				button = this._Button20;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600033A RID: 826 RVA: 0x000266A0 File Offset: 0x000248A0
		// (set) Token: 0x0600033B RID: 827 RVA: 0x000266B4 File Offset: 0x000248B4
		internal virtual Label Label31
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600033C RID: 828 RVA: 0x000266C8 File Offset: 0x000248C8
		// (set) Token: 0x0600033D RID: 829 RVA: 0x000266DC File Offset: 0x000248DC
		internal virtual ComboBox ComboBox24
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600033E RID: 830 RVA: 0x000266F0 File Offset: 0x000248F0
		// (set) Token: 0x0600033F RID: 831 RVA: 0x00026704 File Offset: 0x00024904
		internal virtual Label Label32
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00026718 File Offset: 0x00024918
		// (set) Token: 0x06000341 RID: 833 RVA: 0x0002672C File Offset: 0x0002492C
		internal virtual Label Label33
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00026740 File Offset: 0x00024940
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00026754 File Offset: 0x00024954
		internal virtual Label Label35
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00026768 File Offset: 0x00024968
		// (set) Token: 0x06000345 RID: 837 RVA: 0x0002677C File Offset: 0x0002497C
		internal virtual Label Label34
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00026790 File Offset: 0x00024990
		// (set) Token: 0x06000347 RID: 839 RVA: 0x000267A4 File Offset: 0x000249A4
		internal virtual Label Label36
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000348 RID: 840 RVA: 0x000267B8 File Offset: 0x000249B8
		// (set) Token: 0x06000349 RID: 841 RVA: 0x000267CC File Offset: 0x000249CC
		internal virtual Label Label37
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600034A RID: 842 RVA: 0x000267E0 File Offset: 0x000249E0
		// (set) Token: 0x0600034B RID: 843 RVA: 0x000267F4 File Offset: 0x000249F4
		internal virtual GroupBox GroupBox7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00026808 File Offset: 0x00024A08
		// (set) Token: 0x0600034D RID: 845 RVA: 0x0002681C File Offset: 0x00024A1C
		internal virtual Button Button23
		{
			[CompilerGenerated]
			get
			{
				return this._Button23;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button23_Click);
				Button button = this._Button23;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button23 = value;
				button = this._Button23;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00026860 File Offset: 0x00024A60
		// (set) Token: 0x0600034F RID: 847 RVA: 0x00026874 File Offset: 0x00024A74
		internal virtual CheckBox CheckBox16
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBox16;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBox16_CheckedChanged);
				CheckBox checkBox = this._CheckBox16;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBox16 = value;
				checkBox = this._CheckBox16;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000350 RID: 848 RVA: 0x000268B8 File Offset: 0x00024AB8
		// (set) Token: 0x06000351 RID: 849 RVA: 0x000268CC File Offset: 0x00024ACC
		internal virtual CheckBox CheckBox17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000352 RID: 850 RVA: 0x000268E0 File Offset: 0x00024AE0
		// (set) Token: 0x06000353 RID: 851 RVA: 0x000268F4 File Offset: 0x00024AF4
		internal virtual Button Button24
		{
			[CompilerGenerated]
			get
			{
				return this._Button24;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button12_Click);
				EventHandler eventHandler2 = new EventHandler(this.Button12_MouseEnter);
				Button button = this._Button24;
				if (button != null)
				{
					button.Click -= eventHandler;
					button.MouseEnter -= eventHandler2;
				}
				this._Button24 = value;
				button = this._Button24;
				if (button != null)
				{
					button.Click += eventHandler;
					button.MouseEnter += eventHandler2;
				}
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00026954 File Offset: 0x00024B54
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00026968 File Offset: 0x00024B68
		internal virtual RadioButton RadioButton5
		{
			[CompilerGenerated]
			get
			{
				return this._RadioButton5;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.RadioButton5_CheckedChanged);
				RadioButton radioButton = this._RadioButton5;
				if (radioButton != null)
				{
					radioButton.CheckedChanged -= eventHandler;
				}
				this._RadioButton5 = value;
				radioButton = this._RadioButton5;
				if (radioButton != null)
				{
					radioButton.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000356 RID: 854 RVA: 0x000269AC File Offset: 0x00024BAC
		// (set) Token: 0x06000357 RID: 855 RVA: 0x000269C0 File Offset: 0x00024BC0
		internal virtual RadioButton RadioButton6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000358 RID: 856 RVA: 0x000269D4 File Offset: 0x00024BD4
		// (set) Token: 0x06000359 RID: 857 RVA: 0x000269E8 File Offset: 0x00024BE8
		internal virtual GroupBox GroupBox8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600035A RID: 858 RVA: 0x000269FC File Offset: 0x00024BFC
		// (set) Token: 0x0600035B RID: 859 RVA: 0x00026A10 File Offset: 0x00024C10
		internal virtual Label Label39
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00026A24 File Offset: 0x00024C24
		// (set) Token: 0x0600035D RID: 861 RVA: 0x00026A38 File Offset: 0x00024C38
		internal virtual RadioButton RadioButton4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00026A4C File Offset: 0x00024C4C
		// (set) Token: 0x0600035F RID: 863 RVA: 0x00026A60 File Offset: 0x00024C60
		internal virtual RadioButton RadioButton3
		{
			[CompilerGenerated]
			get
			{
				return this._RadioButton3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.RadioButton3_CheckedChanged);
				RadioButton radioButton = this._RadioButton3;
				if (radioButton != null)
				{
					radioButton.CheckedChanged -= eventHandler;
				}
				this._RadioButton3 = value;
				radioButton = this._RadioButton3;
				if (radioButton != null)
				{
					radioButton.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00026AA4 File Offset: 0x00024CA4
		// (set) Token: 0x06000361 RID: 865 RVA: 0x00026AB8 File Offset: 0x00024CB8
		internal virtual LinkLabel LinkLabel1
		{
			[CompilerGenerated]
			get
			{
				return this._LinkLabel1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				LinkLabelLinkClickedEventHandler linkLabelLinkClickedEventHandler = new LinkLabelLinkClickedEventHandler(this.LinkLabel1_LinkClicked);
				LinkLabel linkLabel = this._LinkLabel1;
				if (linkLabel != null)
				{
					linkLabel.LinkClicked -= linkLabelLinkClickedEventHandler;
				}
				this._LinkLabel1 = value;
				linkLabel = this._LinkLabel1;
				if (linkLabel != null)
				{
					linkLabel.LinkClicked += linkLabelLinkClickedEventHandler;
				}
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00026AFC File Offset: 0x00024CFC
		// (set) Token: 0x06000363 RID: 867 RVA: 0x00026B10 File Offset: 0x00024D10
		internal virtual Label Label40
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00026B24 File Offset: 0x00024D24
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00026B38 File Offset: 0x00024D38
		internal virtual ComboBox ComboBox1T1bis
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00026B4C File Offset: 0x00024D4C
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00026B60 File Offset: 0x00024D60
		internal virtual Label Label41
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00026B74 File Offset: 0x00024D74
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00026B88 File Offset: 0x00024D88
		internal virtual ComboBox ComboBox1T1
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox1T1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBox1T1_TextChanged);
				ComboBox comboBox = this._ComboBox1T1;
				if (comboBox != null)
				{
					comboBox.TextChanged -= eventHandler;
				}
				this._ComboBox1T1 = value;
				comboBox = this._ComboBox1T1;
				if (comboBox != null)
				{
					comboBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600036A RID: 874 RVA: 0x00026BCC File Offset: 0x00024DCC
		// (set) Token: 0x0600036B RID: 875 RVA: 0x00026BE0 File Offset: 0x00024DE0
		internal virtual Label Label50
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00026BF4 File Offset: 0x00024DF4
		// (set) Token: 0x0600036D RID: 877 RVA: 0x00026C08 File Offset: 0x00024E08
		internal virtual Label Label42
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00026C1C File Offset: 0x00024E1C
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00026C30 File Offset: 0x00024E30
		internal virtual Button Button22
		{
			[CompilerGenerated]
			get
			{
				return this._Button22;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button22_Click);
				Button button = this._Button22;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button22 = value;
				button = this._Button22;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00026C74 File Offset: 0x00024E74
		// (set) Token: 0x06000371 RID: 881 RVA: 0x00026C88 File Offset: 0x00024E88
		internal virtual ComboBox ComboBox19
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00026C9C File Offset: 0x00024E9C
		// (set) Token: 0x06000373 RID: 883 RVA: 0x00026CB0 File Offset: 0x00024EB0
		internal virtual Button Button25
		{
			[CompilerGenerated]
			get
			{
				return this._Button25;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button25_Click);
				Button button = this._Button25;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button25 = value;
				button = this._Button25;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00026CF4 File Offset: 0x00024EF4
		private void Save_Last_Match(bool SaveWith_CustomPath = false, bool save_intermediate_TempFile = false)
		{
			CommonSaveFileDialog commonSaveFileDialog = new CommonSaveFileDialog();
			string text = "";
			string text3;
			if (!SaveWith_CustomPath)
			{
				try
				{
					string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
					string text2;
					if (!save_intermediate_TempFile)
					{
						text2 = <Module>.smethod_5<string>(748209690);
					}
					else
					{
						text2 = <Module>.smethod_3<string>(534918010);
					}
					if (SecondarySubFunction_NonCAD.Init_User_NTCL_Document_Folder(ref text))
					{
						text3 = text + <Module>.smethod_2<string>(-861426748) + text2;
					}
					else
					{
						text3 = directoryName + <Module>.smethod_4<string>(-1092434034) + text2;
					}
					goto IL_11E;
				}
				catch (Exception ex)
				{
					return;
				}
			}
			commonSaveFileDialog.IsExpandedMode = true;
			commonSaveFileDialog.Title = <Module>.smethod_2<string>(1540707195);
			commonSaveFileDialog.ShowHiddenItems = true;
			commonSaveFileDialog.AlwaysAppendDefaultExtension = true;
			commonSaveFileDialog.ShowHiddenItems = true;
			commonSaveFileDialog.Filters.Add(new CommonFileDialogFilter(<Module>.smethod_5<string>(1243285999), <Module>.smethod_2<string>(631791649)));
			commonSaveFileDialog.Filters.Add(new CommonFileDialogFilter(<Module>.smethod_2<string>(307178954), <Module>.smethod_2<string>(242256415)));
			commonSaveFileDialog.InitialDirectory = this.AdvancedOptions.lastConfigWriteFolder;
			if (commonSaveFileDialog.ShowDialog() != CommonFileDialogResult.Ok)
			{
				return;
			}
			text3 = commonSaveFileDialog.FileName;
			IL_11E:
			IniFile iniFile;
			try
			{
				iniFile = new IniFile(SecondarySubFunction_NonCAD.iniOpt);
			}
			catch (Exception ex2)
			{
				return;
			}
			SecondarySubFunction_NonCAD.GetEnumDescription(SecondarySubFunction_NonCAD.Control_Prop_Enum.ComboBoxText);
			try
			{
				IniSection iniSection = iniFile.Sections.Add(SecondarySubFunction_NonCAD.GetEnumDescription(SecondarySubFunction_NonCAD.Control_Prop_Enum.ComboBoxText));
				IniSection iniSection2 = iniFile.Sections.Add(SecondarySubFunction_NonCAD.GetEnumDescription(SecondarySubFunction_NonCAD.Control_Prop_Enum.RadioButtonCheck));
				IniSection iniSection3 = iniFile.Sections.Add(SecondarySubFunction_NonCAD.GetEnumDescription(SecondarySubFunction_NonCAD.Control_Prop_Enum.CheckBoxChecked));
				IniSection iniSection4 = iniFile.Sections.Add(SecondarySubFunction_NonCAD.GetEnumDescription(SecondarySubFunction_NonCAD.Control_Prop_Enum.TabControlCurrentPage));
				IniSection iniSection5 = iniFile.Sections.Add(<Module>.smethod_6<string>(-1824872889));
				IniSection iniSection6 = iniFile.Sections.Add(<Module>.smethod_2<string>(-1510652138));
				this.CheckBox01.Checked = this.ToolStrip1_COGO.Checked;
				this.CheckBox02.Checked = this.ToolStrip1_Alignment.Checked;
				this.CheckBox03.Checked = this.ToolStrip1_Surface.Checked;
				this.CheckBox04.Checked = this.ToolStrip1_Corridor.Checked;
				this.CheckBox05.Checked = this.ToolStrip1_Other.Checked;
				try
				{
					foreach (Control control in this.Form_Control_List)
					{
						try
						{
							if (control.GetType() == typeof(ComboBox))
							{
								iniSection.Keys.Add(control.Name).Value = control.Text;
							}
						}
						catch (Exception ex3)
						{
						}
						try
						{
							if (control.GetType() == typeof(RadioButton))
							{
								iniSection2.Keys.Add(control.Name).Value = (control as RadioButton).Checked.ToString();
							}
						}
						catch (Exception ex4)
						{
						}
						try
						{
							if (control.GetType() == typeof(CheckBox))
							{
								iniSection3.Keys.Add(control.Name).Value = (control as CheckBox).Checked.ToString();
							}
						}
						catch (Exception ex5)
						{
						}
						try
						{
							if (control.GetType() == typeof(TabControl))
							{
								TabControl tabControl = control as TabControl;
								if (!Information.IsNothing(tabControl))
								{
									iniSection4.Keys.Add(control.Name).Value = tabControl.SelectedIndex.ToString();
								}
							}
						}
						catch (Exception ex6)
						{
						}
					}
				}
				finally
				{
					List<Control>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				iniSection5.Keys.Add(<Module>.smethod_3<string>(-2142685394)).Value = this.current_LanguageCode;
				if (File.Exists(this.AdvancedOptions.lastTemplateFile))
				{
					iniSection6.Keys.Add(<Module>.smethod_2<string>(-565861911)).Value = this.AdvancedOptions.lastTemplateFile;
				}
				if (Directory.Exists(this.AdvancedOptions.lastDWGReadFolder))
				{
					iniSection6.Keys.Add(<Module>.smethod_5<string>(799680122)).Value = this.AdvancedOptions.lastDWGReadFolder;
				}
				if (Directory.Exists(this.AdvancedOptions.lastConfigReadFolder))
				{
					iniSection6.Keys.Add(<Module>.smethod_5<string>(-1424958928)).Value = this.AdvancedOptions.lastConfigReadFolder;
				}
				if (Directory.Exists(this.AdvancedOptions.lastConfigWriteFolder))
				{
					iniSection6.Keys.Add(<Module>.smethod_2<string>(-1799390152)).Value = this.AdvancedOptions.lastConfigWriteFolder;
				}
				if (Strings.StrComp(Path.GetExtension(text3), <Module>.smethod_5<string>(-1950042907), CompareMethod.Text) == 0)
				{
					iniFile.Save(text3);
				}
				else
				{
					iniFile.Save(text3 + <Module>.smethod_3<string>(2039143730));
				}
			}
			catch (Exception ex7)
			{
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x000272F4 File Offset: 0x000254F4
		private void Load_Last_Match(bool LoadWith_CustomPath = false, bool LoadControls = true, bool LoadControlLite = false, bool LoadAdvancedOptions = true, bool Load_intermediate_TempFile = false)
		{
			string text = "";
			IniSection iniSection = null;
			string text2;
			if (LoadWith_CustomPath)
			{
				CommonOpenFileDialog commonOpenFileDialog = new CommonOpenFileDialog();
				commonOpenFileDialog.IsFolderPicker = false;
				commonOpenFileDialog.Multiselect = false;
				commonOpenFileDialog.InitialDirectory = this.AdvancedOptions.lastConfigReadFolder;
				commonOpenFileDialog.Title = <Module>.smethod_4<string>(56943604);
				commonOpenFileDialog.ShowHiddenItems = true;
				commonOpenFileDialog.Filters.Add(new CommonFileDialogFilter(<Module>.smethod_4<string>(548427375), <Module>.smethod_2<string>(1132203825)));
				if (commonOpenFileDialog.ShowDialog() != CommonFileDialogResult.Ok)
				{
					return;
				}
				text2 = commonOpenFileDialog.FileName;
				this.AdvancedOptions.lastConfigReadFolder = SecondarySubFunction_NonCAD.UNCPath_Get_True_Path_of_Map_Network_Drive(Path.GetDirectoryName(commonOpenFileDialog.FileName));
			}
			else
			{
				try
				{
					string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
					string text3;
					if (Load_intermediate_TempFile)
					{
						text3 = <Module>.smethod_4<string>(638790565);
					}
					else
					{
						text3 = <Module>.smethod_5<string>(748209690);
					}
					if (!SecondarySubFunction_NonCAD.Init_User_NTCL_Document_Folder(ref text))
					{
						text2 = directoryName + <Module>.smethod_4<string>(-1092434034) + text3;
					}
					else
					{
						text2 = text + <Module>.smethod_2<string>(-861426748) + text3;
					}
				}
				catch (Exception ex)
				{
					return;
				}
			}
			checked
			{
				try
				{
					IniFile iniFile;
					try
					{
						iniFile = new IniFile(SecondarySubFunction_NonCAD.iniOpt);
						iniFile.Load(text2);
					}
					catch (Exception ex2)
					{
						return;
					}
					if (LoadControls)
					{
						try
						{
							IEnumerator<IniSection> enumerator = iniFile.Sections.GetEnumerator();
							while (enumerator.MoveNext())
							{
								iniSection = enumerator.Current;
								if (Operators.CompareString(iniSection.Name, SecondarySubFunction_NonCAD.GetEnumDescription(SecondarySubFunction_NonCAD.Control_Prop_Enum.ComboBoxText), false) == 0)
								{
									int num = iniSection.Keys.Count - 1;
									for (int i = 0; i <= num; i++)
									{
										try
										{
											SecondarySubFunction_NonCAD.Control_Props_Set_Value_Core(SecondarySubFunction_NonCAD.Control_Prop_Enum.ComboBoxText, this.Form_Control_List, iniSection.Keys[i].Name, iniSection.Keys[i].Value);
											goto IL_411;
										}
										catch (Exception ex3)
										{
											goto IL_411;
										}
										break;
										IL_411:;
									}
									SecondarySubFunction_NonCAD.Control_Props_Set_Value_Core(SecondarySubFunction_NonCAD.Control_Prop_Enum.ComboBoxText, this.Form_Control_List, <Module>.smethod_2<string>(846718710), iniSection.Keys[<Module>.smethod_4<string>(518384248)].Value);
								}
								if (Operators.CompareString(iniSection.Name, SecondarySubFunction_NonCAD.GetEnumDescription(SecondarySubFunction_NonCAD.Control_Prop_Enum.RadioButtonCheck), false) == 0)
								{
									int num2 = iniSection.Keys.Count - 1;
									for (int i = 0; i <= num2; i++)
									{
										try
										{
											SecondarySubFunction_NonCAD.Control_Props_Set_Value_Core(SecondarySubFunction_NonCAD.Control_Prop_Enum.RadioButtonCheck, this.Form_Control_List, iniSection.Keys[i].Name, iniSection.Keys[i].Value);
										}
										catch (Exception ex4)
										{
										}
									}
								}
								if (Operators.CompareString(iniSection.Name, SecondarySubFunction_NonCAD.GetEnumDescription(SecondarySubFunction_NonCAD.Control_Prop_Enum.CheckBoxChecked), false) == 0)
								{
									int num3 = iniSection.Keys.Count - 1;
									for (int i = 0; i <= num3; i++)
									{
										try
										{
											SecondarySubFunction_NonCAD.Control_Props_Set_Value_Core(SecondarySubFunction_NonCAD.Control_Prop_Enum.CheckBoxChecked, this.Form_Control_List, iniSection.Keys[i].Name, iniSection.Keys[i].Value);
										}
										catch (Exception ex5)
										{
										}
									}
								}
								if (Operators.CompareString(iniSection.Name, SecondarySubFunction_NonCAD.GetEnumDescription(SecondarySubFunction_NonCAD.Control_Prop_Enum.TabControlCurrentPage), false) == 0)
								{
									int num4 = iniSection.Keys.Count - 1;
									for (int i = 0; i <= num4; i++)
									{
										try
										{
											if (Operators.CompareString(iniSection.Keys[i].Name, this.TabControl_Lang.Name, false) == 0)
											{
												this.TabControl_Lang.SelectedIndexChanged -= this.TabControl_Lang_SelectedIndexChanged;
												SecondarySubFunction_NonCAD.Control_Props_Set_Value_Core(SecondarySubFunction_NonCAD.Control_Prop_Enum.TabControlCurrentPage, this.Form_Control_List, iniSection.Keys[i].Name, iniSection.Keys[i].Value);
												this.TabControl_Lang.SelectedIndexChanged += this.TabControl_Lang_SelectedIndexChanged;
											}
										}
										catch (Exception ex6)
										{
										}
									}
								}
							}
						}
						finally
						{
							IEnumerator<IniSection> enumerator;
							if (enumerator != null)
							{
								enumerator.Dispose();
							}
						}
					}
					if (LoadControlLite && !LoadControls)
					{
						if (iniFile.Sections.Contains(SecondarySubFunction_NonCAD.GetEnumDescription(SecondarySubFunction_NonCAD.Control_Prop_Enum.ComboBoxText)))
						{
							iniSection = iniFile.Sections[SecondarySubFunction_NonCAD.GetEnumDescription(SecondarySubFunction_NonCAD.Control_Prop_Enum.ComboBoxText)];
						}
						int num5 = iniSection.Keys.Count - 1;
						for (int i = 0; i <= num5; i++)
						{
							try
							{
								SecondarySubFunction_NonCAD.Control_Props_Set_Value_Core(SecondarySubFunction_NonCAD.Control_Prop_Enum.ComboBoxText, this.Form_Control_List, iniSection.Keys[i].Name, iniSection.Keys[i].Value);
							}
							catch (Exception ex7)
							{
							}
							SecondarySubFunction_NonCAD.Control_Props_Set_Value_Core(SecondarySubFunction_NonCAD.Control_Prop_Enum.ComboBoxText, this.Form_Control_List, <Module>.smethod_5<string>(-396253732), iniSection.Keys[<Module>.smethod_6<string>(-1008806481)].Value);
						}
						if (iniFile.Sections.Contains(SecondarySubFunction_NonCAD.GetEnumDescription(SecondarySubFunction_NonCAD.Control_Prop_Enum.CheckBoxChecked)))
						{
							iniSection = iniFile.Sections[SecondarySubFunction_NonCAD.GetEnumDescription(SecondarySubFunction_NonCAD.Control_Prop_Enum.CheckBoxChecked)];
						}
						int num6 = iniSection.Keys.Count - 1;
						for (int i = 0; i <= num6; i++)
						{
							try
							{
								SecondarySubFunction_NonCAD.Control_Props_Set_Value_Core(SecondarySubFunction_NonCAD.Control_Prop_Enum.CheckBoxChecked, this.Form_Control_List, iniSection.Keys[i].Name, iniSection.Keys[i].Value);
							}
							catch (Exception ex8)
							{
							}
						}
						if (iniFile.Sections.Contains(SecondarySubFunction_NonCAD.GetEnumDescription(SecondarySubFunction_NonCAD.Control_Prop_Enum.RadioButtonCheck)))
						{
							iniSection = iniFile.Sections[SecondarySubFunction_NonCAD.GetEnumDescription(SecondarySubFunction_NonCAD.Control_Prop_Enum.RadioButtonCheck)];
						}
						int num7 = iniSection.Keys.Count - 1;
						for (int i = 0; i <= num7; i++)
						{
							try
							{
								SecondarySubFunction_NonCAD.Control_Props_Set_Value_Core(SecondarySubFunction_NonCAD.Control_Prop_Enum.RadioButtonCheck, this.Form_Control_List, iniSection.Keys[i].Name, iniSection.Keys[i].Value);
							}
							catch (Exception ex9)
							{
							}
						}
					}
					if (LoadAdvancedOptions && iniFile.Sections.Contains(<Module>.smethod_4<string>(-2075401576)))
					{
						iniSection = iniFile.Sections[<Module>.smethod_2<string>(-1510652138)];
						if (iniSection.Keys.Contains(<Module>.smethod_5<string>(-1641421299)))
						{
							this.AdvancedOptions.lastTemplateFile = iniSection.Keys[<Module>.smethod_6<string>(897212504)].Value;
						}
						else
						{
							this.AdvancedOptions.lastTemplateFile = "";
						}
						if (!iniSection.Keys.Contains(<Module>.smethod_5<string>(799680122)))
						{
							this.AdvancedOptions.lastDWGReadFolder = text;
						}
						else
						{
							this.AdvancedOptions.lastDWGReadFolder = iniSection.Keys[<Module>.smethod_3<string>(-2076688127)].Value;
						}
						if (iniSection.Keys.Contains(<Module>.smethod_5<string>(-1424958928)))
						{
							this.AdvancedOptions.lastConfigReadFolder = iniSection.Keys[<Module>.smethod_4<string>(-669250652)].Value;
						}
						else
						{
							this.AdvancedOptions.lastConfigReadFolder = text;
						}
						if (!iniSection.Keys.Contains(<Module>.smethod_3<string>(1954290101)))
						{
							this.AdvancedOptions.lastConfigWriteFolder = text;
						}
						else
						{
							this.AdvancedOptions.lastConfigWriteFolder = iniSection.Keys[<Module>.smethod_2<string>(-1799390152)].Value;
						}
					}
					if (Operators.CompareString(this.ComboBox03.Text, "", false) == 0)
					{
						ComboBox comboBox = this.ComboBox03;
						object obj = <Module>.smethod_3<string>(1690301033);
						int num8 = -1;
						SecondarySubFunction_NonCAD.ComboBox_Set_SeIectedndex_SetText(comboBox, obj, ref num8, 0);
						if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_3<string>(1643160128), false) != 0)
						{
							ComboBox comboBox2 = this.ComboBox04;
							object obj2 = <Module>.smethod_6<string>(-265746408);
							num8 = -1;
							SecondarySubFunction_NonCAD.ComboBox_Set_SeIectedndex_SetText(comboBox2, obj2, ref num8, 0);
						}
						else
						{
							ComboBox comboBox3 = this.ComboBox04;
							object obj3 = <Module>.smethod_2<string>(158365740);
							num8 = -1;
							SecondarySubFunction_NonCAD.ComboBox_Set_SeIectedndex_SetText(comboBox3, obj3, ref num8, 0);
						}
					}
					this.TemplateFullPath = this.AdvancedOptions.lastTemplateFile;
					if (this.ComboBox01.Items.Count < 1 && File.Exists(this.AdvancedOptions.lastTemplateFile))
					{
						this.Button13_Click(this.Button13, new EventArgs(), this.AdvancedOptions.lastTemplateFile);
					}
					this.ToolStrip1_COGO.Checked = this.CheckBox01.Checked;
					this.ToolStrip1_Alignment.Checked = this.CheckBox02.Checked;
					this.ToolStrip1_Surface.Checked = this.CheckBox03.Checked;
					this.ToolStrip1_Corridor.Checked = this.CheckBox04.Checked;
					this.ToolStrip1_Other.Checked = this.CheckBox05.Checked;
					if (!SecondarySubFunction_NonCAD.is_Folder_Writable(this.ComboBox18.Text))
					{
						string[] array = new string[]
						{
							<Module>.smethod_5<string>(615361648),
							<Module>.smethod_2<string>(-1939314952),
							<Module>.smethod_2<string>(2031039649),
							<Module>.smethod_3<string>(1228320164),
							<Module>.smethod_5<string>(1078294060),
							<Module>.smethod_5<string>(-1146344990),
							<Module>.smethod_3<string>(1134038354)
						};
						this.ComboBox18.Text = array[this.LanguageIDNumber];
					}
					this.ComboBox03.Text = <Module>.smethod_5<string>(1108301730);
					this.CheckBox5.Checked = true;
					if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_4<string>(-1355309469), false) == 0)
					{
						this.ComboBox1T1bis.Text = <Module>.smethod_4<string>(1102109386);
						this.RadioButton3.Checked = false;
						this.RadioButton4.Checked = true;
					}
					else
					{
						this.ComboBox1T1bis.Text = <Module>.smethod_3<string>(-851024597);
						this.RadioButton3.Checked = true;
						this.RadioButton4.Checked = false;
					}
					if (!this.RadioButton6.Enabled)
					{
						this.RadioButton6.Checked = false;
						this.RadioButton5.Checked = true;
					}
					this.ComboBox08.SelectedIndex = 0;
					this.CheckBox12.Checked = false;
					this.CheckBox1.Checked = false;
					this.CheckBox2.Checked = false;
				}
				catch (Exception ex10)
				{
				}
			}
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00027E90 File Offset: 0x00026090
		private void Block_ComboBox_Init_NETAPI(ComboBox[] myComboBoxArr, bool showHiddenBlock, bool showXref, ref Transaction m_trans)
		{
			try
			{
				if (this.Form_Required_BlockName_Init)
				{
					if (!SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
					{
						foreach (ComboBox comboBox in myComboBoxArr)
						{
							if (comboBox.DataSource == null)
							{
								comboBox.Items.Clear();
							}
							if (comboBox.DataSource != null)
							{
								comboBox.DataSource = null;
							}
						}
					}
					else
					{
						DataTable dataTable;
						if (!showHiddenBlock || !showXref)
						{
							if (showHiddenBlock && !showXref)
							{
								dataTable = SecondarySubFunction_AutoCAD.Get_Block_Name_Table_NETAPI(3, m_trans);
							}
							else if (!showHiddenBlock && showXref)
							{
								dataTable = SecondarySubFunction_AutoCAD.Get_Block_Name_Table_NETAPI(5, m_trans);
							}
							else if (!showHiddenBlock && !showXref)
							{
								dataTable = SecondarySubFunction_AutoCAD.Get_Block_Name_Table_NETAPI(1, m_trans);
							}
						}
						else
						{
							dataTable = SecondarySubFunction_AutoCAD.Get_Block_Name_Table_NETAPI(7, m_trans);
						}
						if (dataTable == null || dataTable.Rows.Count < 1)
						{
							int num = 0;
							if (0 < myComboBoxArr.Length)
							{
								ComboBox comboBox2 = myComboBoxArr[num];
								if (comboBox2.DataSource == null)
								{
									comboBox2.Items.Clear();
								}
								if (comboBox2.DataSource != null)
								{
									comboBox2.DataSource = null;
								}
								return;
							}
						}
						foreach (ComboBox comboBox3 in myComboBoxArr)
						{
							string text;
							if (comboBox3.SelectedIndex >= 0)
							{
								text = Conversions.ToString(comboBox3.Items[comboBox3.SelectedIndex]);
							}
							else
							{
								text = comboBox3.Text;
							}
							List<object> list = new List<object>();
							list = SecondarySubFunction_NonCAD.DataTable_To_List(dataTable, 0, false);
							if (list != null && list.Count > 0)
							{
								comboBox3.Items.Clear();
								comboBox3.Items.AddRange(list.ToArray());
								comboBox3.AutoCompleteSource = AutoCompleteSource.ListItems;
								comboBox3.AutoCompleteMode = AutoCompleteMode.Suggest;
								if (text.Length <= 0)
								{
									if (comboBox3.Items.Count > 0)
									{
										comboBox3.SelectedIndex = 0;
									}
								}
								else
								{
									if (comboBox3.Items.IndexOf(comboBox3.Text) < 0)
									{
										string[] array = new string[]
										{
											<Module>.smethod_6<string>(-114141639),
											<Module>.smethod_4<string>(353852329),
											<Module>.smethod_4<string>(225465686),
											<Module>.smethod_6<string>(1395709777),
											<Module>.smethod_5<string>(-376927197),
											<Module>.smethod_4<string>(823273299),
											<Module>.smethod_6<string>(438014448)
										};
										text = array[this.LanguageIDNumber];
									}
									ComboBox comboBox4 = comboBox3;
									object obj = text;
									int num2 = -1;
									SecondarySubFunction_NonCAD.ComboBox_Set_SeIectedndex_SetText(comboBox4, obj, ref num2, 0);
								}
							}
							else
							{
								if (comboBox3.DataSource == null)
								{
									comboBox3.Items.Clear();
								}
								if (comboBox3.DataSource != null)
								{
									comboBox3.DataSource = null;
								}
							}
						}
						this.Form_Required_BlockName_Init = false;
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00028194 File Offset: 0x00026394
		private void Block_ComboBox_Init_NETAPI(ComboBox myComboBox, bool showHiddenBlock, bool showXref, ref Transaction m_trans)
		{
			string text;
			try
			{
				if (!this.Form_Required_BlockName_Init)
				{
					return;
				}
				if (myComboBox.SelectedIndex < 0)
				{
					text = <Module>.smethod_3<string>(-1567566353);
				}
				else
				{
					text = Conversions.ToString(myComboBox.Items[myComboBox.SelectedIndex]);
				}
				if (!SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					if (myComboBox.DataSource == null)
					{
						myComboBox.Items.Clear();
					}
					if (myComboBox.DataSource != null)
					{
						myComboBox.DataSource = null;
					}
					return;
				}
			}
			catch (Exception ex)
			{
			}
			try
			{
				DataTable dataTable;
				if (!showHiddenBlock || !showXref)
				{
					if (!showHiddenBlock || showXref)
					{
						if (showHiddenBlock || !showXref)
						{
							if (!showHiddenBlock && !showXref)
							{
								dataTable = SecondarySubFunction_AutoCAD.Get_Block_Name_Table_NETAPI(1, m_trans);
							}
						}
						else
						{
							dataTable = SecondarySubFunction_AutoCAD.Get_Block_Name_Table_NETAPI(5, m_trans);
						}
					}
					else
					{
						dataTable = SecondarySubFunction_AutoCAD.Get_Block_Name_Table_NETAPI(3, m_trans);
					}
				}
				else
				{
					dataTable = SecondarySubFunction_AutoCAD.Get_Block_Name_Table_NETAPI(7, m_trans);
				}
				if (dataTable != null && dataTable.Rows.Count >= 1)
				{
					List<object> list = new List<object>();
					list = SecondarySubFunction_NonCAD.DataTable_To_List(dataTable, 0, false);
					if (list != null && list.Count > 0)
					{
						myComboBox.Items.Clear();
						myComboBox.Items.AddRange(list.ToArray());
						myComboBox.AutoCompleteSource = AutoCompleteSource.ListItems;
						myComboBox.AutoCompleteMode = AutoCompleteMode.Suggest;
						if (text.Length > 0)
						{
							object obj = text;
							int num = -1;
							SecondarySubFunction_NonCAD.ComboBox_Set_SeIectedndex_SetText(myComboBox, obj, ref num, 0);
						}
						else if (myComboBox.Items.Count > 0)
						{
							myComboBox.SelectedIndex = 0;
						}
					}
					else
					{
						if (myComboBox.DataSource == null)
						{
							myComboBox.Items.Clear();
						}
						if (myComboBox.DataSource != null)
						{
							myComboBox.DataSource = null;
						}
					}
					this.Form_Required_BlockName_Init = false;
				}
				else
				{
					if (myComboBox.DataSource == null)
					{
						myComboBox.Items.Clear();
					}
					if (myComboBox.DataSource != null)
					{
						myComboBox.DataSource = null;
					}
				}
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x000283D0 File Offset: 0x000265D0
		private void Layer_ComboBox_Init_NETAPI(Transaction m_trans, ComboBox[] myComboBoxArr)
		{
			try
			{
				if (this.Form_Required_Layer_Init)
				{
					if (!SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
					{
						foreach (ComboBox comboBox in myComboBoxArr)
						{
							if (comboBox.DataSource == null)
							{
								comboBox.Items.Clear();
							}
							if (comboBox.DataSource != null)
							{
								comboBox.DataSource = null;
							}
						}
					}
					else
					{
						List<object> list = new List<object>();
						DataTable dataTable;
						if (dataTable == null)
						{
							dataTable = SecondarySubFunction_AutoCAD.Get_Layer_Name_Table_SideDatabase_NETAPI(SecondarySubFunction_AutoCAD.ThisDwg.Database, m_trans);
						}
						if (dataTable != null)
						{
							list = SecondarySubFunction_NonCAD.DataTable_To_List(dataTable, 0, false);
							foreach (ComboBox comboBox2 in myComboBoxArr)
							{
								ComboBox comboBox3 = comboBox2;
								object text = comboBox2.Text;
								int num = -1;
								SecondarySubFunction_NonCAD.ComboBox_Set_SeIectedndex_SetText(comboBox3, text, ref num, 0);
								string text2;
								if (comboBox2.Text != null && comboBox2.Text.Length > 0)
								{
									text2 = comboBox2.Text;
								}
								else
								{
									text2 = "";
								}
								if (list != null && list.Count > 0)
								{
									comboBox2.Items.Clear();
									comboBox2.Items.AddRange(list.ToArray());
									comboBox2.Sorted = true;
									comboBox2.AutoCompleteSource = AutoCompleteSource.ListItems;
									comboBox2.AutoCompleteMode = AutoCompleteMode.Suggest;
									if (text2.Length <= 0)
									{
										if (comboBox2.Items.Count > 0)
										{
											comboBox2.SelectedIndex = 0;
										}
									}
									else
									{
										ComboBox comboBox4 = comboBox2;
										object obj = text2;
										num = -1;
										SecondarySubFunction_NonCAD.ComboBox_Set_SeIectedndex_SetText(comboBox4, obj, ref num, 0);
									}
								}
							}
							this.Form_Required_Layer_Init = false;
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0002859C File Offset: 0x0002679C
		private void Layer_ComboBox_Init_NETAPI(ComboBox myComboBox, Transaction m_trans)
		{
			string text;
			try
			{
				if (!this.Form_Required_Layer_Init)
				{
					return;
				}
				if (myComboBox.SelectedIndex < 0)
				{
					text = "";
				}
				else
				{
					text = Conversions.ToString(myComboBox.Items[myComboBox.SelectedIndex]);
				}
				if (!SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					if (myComboBox.DataSource == null)
					{
						myComboBox.Items.Clear();
					}
					if (myComboBox.DataSource != null)
					{
						myComboBox.DataSource = null;
					}
					return;
				}
			}
			catch (Exception ex)
			{
			}
			try
			{
				DataTable dataTable = SecondarySubFunction_AutoCAD.Get_Layer_Name_Table_SideDatabase_NETAPI(SecondarySubFunction_AutoCAD.ThisDwg.Database, m_trans);
				if (dataTable == null)
				{
					return;
				}
				List<object> list = new List<object>();
				list = SecondarySubFunction_NonCAD.DataTable_To_List(dataTable, 0, false);
				if (list != null && list.Count > 0)
				{
					myComboBox.Items.Clear();
					myComboBox.Items.AddRange(list.ToArray());
					myComboBox.Sorted = true;
					myComboBox.AutoCompleteSource = AutoCompleteSource.ListItems;
					myComboBox.AutoCompleteMode = AutoCompleteMode.Suggest;
					if (text.Length > 0)
					{
						object obj = text;
						int num = -1;
						SecondarySubFunction_NonCAD.ComboBox_Set_SeIectedndex_SetText(myComboBox, obj, ref num, 0);
					}
					else if (myComboBox.Items.Count > 0)
					{
						myComboBox.SelectedIndex = 0;
					}
				}
			}
			catch (Exception ex2)
			{
			}
			this.Form_Required_Layer_Init = false;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00028718 File Offset: 0x00026918
		private void TextStyle_ComboBox_Init(ComboBox myComboBox, ref Transaction m_trans)
		{
			List<string> list = new List<string>();
			string text;
			if (myComboBox.SelectedIndex < 0)
			{
				text = "";
			}
			else
			{
				text = Conversions.ToString(myComboBox.Items[myComboBox.SelectedIndex]);
			}
			try
			{
				if (!SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					if (myComboBox.DataSource == null)
					{
						myComboBox.Items.Clear();
					}
					if (myComboBox.DataSource != null)
					{
						myComboBox.DataSource = null;
					}
					return;
				}
			}
			catch (Exception ex)
			{
			}
			if (this.Form_Required_TextStyle_Init)
			{
				try
				{
					ObjectId objectId = SecondarySubFunction_AutoCAD.oCadDatabase.TextStyleTableId;
					TextStyleTable textStyleTable = (TextStyleTable)m_trans.GetObject(objectId, 0);
					try
					{
						SymbolTable symbolTable = textStyleTable;
						if (!Information.IsNothing(symbolTable))
						{
							try
							{
								SymbolTableEnumerator enumerator = symbolTable.GetEnumerator();
								while (enumerator.MoveNext())
								{
									objectId = enumerator.Current;
									DBObject @object = m_trans.GetObject(objectId, 0);
									SymbolTableRecord symbolTableRecord = @object as TextStyleTableRecord;
									if (symbolTableRecord != null && symbolTableRecord.Name.Length > 0)
									{
										list.Add(symbolTableRecord.Name);
									}
								}
							}
							finally
							{
								SymbolTableEnumerator enumerator;
								if (enumerator != null)
								{
									enumerator.Dispose();
								}
							}
							if (list != null && list.Count > 0)
							{
								myComboBox.Items.Clear();
								myComboBox.Items.AddRange(list.ToArray());
								myComboBox.Sorted = true;
								myComboBox.AutoCompleteSource = AutoCompleteSource.ListItems;
								myComboBox.AutoCompleteMode = AutoCompleteMode.Suggest;
								if (text.Length <= 0)
								{
									if (myComboBox.Items.Count > 0)
									{
										myComboBox.SelectedIndex = 0;
									}
								}
								else
								{
									object obj = text;
									int num = -1;
									SecondarySubFunction_NonCAD.ComboBox_Set_SeIectedndex_SetText(myComboBox, obj, ref num, 0);
								}
							}
						}
						else
						{
							if (myComboBox.DataSource == null)
							{
								myComboBox.Items.Clear();
							}
							if (myComboBox.DataSource != null)
							{
								myComboBox.DataSource = null;
							}
						}
					}
					catch (Exception ex2)
					{
					}
				}
				catch (Exception ex3)
				{
				}
				this.Form_Required_TextStyle_Init = false;
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00028980 File Offset: 0x00026B80
		private void NTCL_Form_Load(object sender, EventArgs e)
		{
			try
			{
				this.Form_Load_Finished = false;
				this.GroupBox4.Visible = true;
				try
				{
					this.LanguageIDNumber = this.LanguageCodeArray.IndexOf(this.current_LanguageCode);
					if (this.LanguageIDNumber < 0)
					{
						this.LanguageIDNumber = 0;
					}
				}
				catch (Exception ex)
				{
				}
				string domain_Name = SecondarySubFunction_NonCAD.Get_Domain_Name();
				string text;
				try
				{
					SecondarySubFunction_NonCAD.Init_User_Document_Folder_WithData(<Module>.smethod_4<string>(-1439570510), <Module>.smethod_4<string>(-2059440924), ref text, false);
				}
				catch (Exception ex2)
				{
				}
				if (Operators.CompareString(domain_Name, "", false) == 0)
				{
					this.Form_verifyResult = SecondarySubFunction_AutoCAD.Get_License_Verify_Result_FormLevel_3(<Module>.smethod_4<string>(-584989611), this.Form_strAppCode, <Module>.smethod_4<string>(1996825724), ref SecondarySubFunction_NonCAD.NTCL_Current_LicenseText, ref SecondarySubFunction_NonCAD.NTCL_Trial_Expiry_Date, ref SecondarySubFunction_NonCAD.NTCL_Paid_Expiry_Date, <Module>.smethod_5<string>(-1112064866), 8, 7);
				}
				else
				{
					this.Form_verifyResult = SecondarySubFunction_AutoCAD.Get_License_Verify_Result_FormLevel_3(<Module>.smethod_6<string>(-378051960), this.Form_strAppCode, <Module>.smethod_3<string>(-176478805), ref SecondarySubFunction_NonCAD.NTCL_Current_LicenseText, ref SecondarySubFunction_NonCAD.NTCL_Trial_Expiry_Date, ref SecondarySubFunction_NonCAD.NTCL_Paid_Expiry_Date, domain_Name, 8, 7);
				}
				if (Operators.CompareString(Strings.Mid(this.Form_verifyResult, 1, 6), <Module>.smethod_5<string>(1699809730), false) != 0 && Operators.CompareString(Strings.Mid(this.Form_verifyResult, 1, 6), <Module>.smethod_4<string>(-460593131), false) != 0 && Operators.CompareString(Strings.Mid(this.Form_verifyResult, 1, 6), <Module>.smethod_4<string>(-1571947316), false) != 0)
				{
					if (Operators.CompareString(Strings.Mid(this.Form_verifyResult, 1, 6), <Module>.smethod_6<string>(17511434), false) != 0)
					{
						if (Operators.CompareString(Strings.Mid(this.Form_verifyResult, 1, 6), <Module>.smethod_3<string>(-563034226), false) != 0)
						{
							if (Operators.CompareString(Strings.Mid(this.Form_verifyResult, 1, 6), <Module>.smethod_4<string>(757084896), false) != 0)
							{
								this.Form_LicenseStatusCaption = <Module>.smethod_5<string>(-1390678804);
							}
							else
							{
								this.Form_LicenseStatusCaption = <Module>.smethod_6<string>(-793567050);
							}
						}
					}
					else
					{
						this.Form_LicenseStatusCaption = <Module>.smethod_5<string>(1545498926);
					}
				}
				this.Form_LicenseStatusCaption = <Module>.smethod_2<string>(118046852);
				try
				{
					SecondarySubFunction_AutoCAD.GetBase_AutoCAD_Interop_Objects();
					SecondarySubFunction_AutoCAD.GetBase_AutoCAD_NonInterop_Objects();
				}
				catch (Exception ex3)
				{
					System.Windows.MessageBox.Show(ex3.Message, <Module>.smethod_5<string>(-432670083));
				}
				try
				{
					int num = 1920;
					int num2 = 1080;
					int num3 = 96;
					SizeF sizeF = SecondarySubFunction_NonCAD.Form_Get_Scale(this, ref num, ref num2, ref num3);
					if (Math.Round((double)sizeF.Width, 3) != 1.0 && Math.Round((double)sizeF.Height, 3) != 1.0)
					{
						if (Autodesk.AutoCAD.ApplicationServices.Core.Application.Version.Major >= 25)
						{
							Thread.CurrentThread.CurrentUICulture = new CultureInfo(this.current_LanguageCode);
							base.Visible = false;
							base.Controls.Clear();
							this.InitializeComponent();
							Thread.CurrentThread.CurrentUICulture = new CultureInfo(SecondarySubFunction_NonCAD.NTCL_CurrentAutoCADCultureName);
						}
						this.Form_Control_List = SecondarySubFunction_NonCAD.Get_all_Controls_in_Form_Ver3(this);
						this.Form_ToolStripItem_List = SecondarySubFunction_NonCAD.Get_all_ToolStripItem(this.Form_Control_List);
						this.Form_Container_List = SecondarySubFunction_NonCAD.Get_all_container(this.Form_Control_List);
						SecondarySubFunction_NonCAD.Form_Manual_Resize_basedOn_ScreenResolution(this.Form_Control_List, this.Form_ToolStripItem_List, this, ref this.Form_Control_List_FontSize, ref this.Form_ToolStripItem_List_FontSize, this.Form_Container_List, null);
						base.Visible = true;
					}
					else
					{
						this.Form_Control_List = SecondarySubFunction_NonCAD.Get_all_Controls_in_Form_Ver3(this);
					}
				}
				catch (Exception ex4)
				{
				}
				this.Button33.Visible = true;
				this.TabControl_Lang.Visible = true;
				try
				{
					if (!SecondarySubFunction_NonCAD.Init_User_NTCL_Document_Folder(ref text))
					{
						this.AdvancedOptions.lastDWGReadFolder = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
						this.AdvancedOptions.lastConfigReadFolder = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
						this.AdvancedOptions.lastConfigWriteFolder = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
					}
					else
					{
						this.AdvancedOptions.lastDWGReadFolder = text;
						this.AdvancedOptions.lastConfigReadFolder = text;
						this.AdvancedOptions.lastConfigWriteFolder = text;
					}
				}
				catch (Exception ex5)
				{
				}
				try
				{
					base.KeyPreview = true;
					this.AutoSize = true;
					base.SetAutoSizeMode(AutoSizeMode.GrowAndShrink);
				}
				catch (Exception ex6)
				{
				}
				try
				{
					this.TabControl_Lang.DrawMode = TabDrawMode.OwnerDrawFixed;
					this.TabControl_Lang.SelectedIndexChanged -= this.TabControl_Lang_SelectedIndexChanged;
					this.TabControl_Lang.SelectedTab = this.TabControl_Lang.TabPages[<Module>.smethod_2<string>(-271488382) + Strings.Format(checked(this.LanguageIDNumber + 1), <Module>.smethod_6<string>(1092500239))];
					this.TabControl_Lang.SelectedIndexChanged += this.TabControl_Lang_SelectedIndexChanged;
				}
				catch (Exception ex7)
				{
				}
				try
				{
					string[] array;
					string[] array2;
					if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_3<string>(-954734588), false) == 0)
					{
						this.RadioButton3.CheckedChanged -= this.RadioButton3_CheckedChanged;
						this.RadioButton3.Checked = false;
						this.RadioButton4.Checked = true;
						this.RadioButton3.CheckedChanged += this.RadioButton3_CheckedChanged;
						array = new string[]
						{
							<Module>.smethod_5<string>(525338638),
							<Module>.smethod_4<string>(1102109386),
							<Module>.smethod_6<string>(-1116124109)
						};
						array2 = new string[]
						{
							<Module>.smethod_2<string>(-1200563372),
							<Module>.smethod_6<string>(-1580310089),
							<Module>.smethod_3<string>(-911876923),
							<Module>.smethod_6<string>(1123031958),
							<Module>.smethod_6<string>(-2044496069),
							<Module>.smethod_4<string>(-1890918842),
							<Module>.smethod_4<string>(1057983784),
							<Module>.smethod_3<string>(-836451475),
							<Module>.smethod_4<string>(-544854172),
							<Module>.smethod_6<string>(-1174770847),
							<Module>.smethod_4<string>(1421080912),
							<Module>.smethod_4<string>(438113370),
							<Module>.smethod_5<string>(1515491256),
							<Module>.smethod_5<string>(773944906),
							<Module>.smethod_5<string>(32398556),
							<Module>.smethod_4<string>(801210498),
							<Module>.smethod_3<string>(-1157009629),
							<Module>.smethod_6<string>(1844931985),
							<Module>.smethod_3<string>(-1194722353),
							<Module>.smethod_2<string>(757192520),
							<Module>.smethod_4<string>(544437212),
							<Module>.smethod_5<string>(1391188122),
							<Module>.smethod_4<string>(-1784595000),
							<Module>.smethod_3<string>(-1138153267),
							<Module>.smethod_4<string>(907534340),
							<Module>.smethod_4<string>(-75433202),
							<Module>.smethod_5<string>(1978423668),
							<Module>.smethod_6<string>(-1057477371),
							<Module>.smethod_2<string>(-411413182),
							<Module>.smethod_6<string>(-1521663351),
							<Module>.smethod_3<string>(-1279575982),
							<Module>.smethod_6<string>(-1922214669)
						};
					}
					else
					{
						this.RadioButton3.CheckedChanged -= this.RadioButton3_CheckedChanged;
						this.RadioButton3.Checked = true;
						this.RadioButton4.Checked = false;
						this.RadioButton3.CheckedChanged += this.RadioButton3_CheckedChanged;
						array = new string[]
						{
							<Module>.smethod_3<string>(926618372),
							<Module>.smethod_6<string>(1801249019),
							<Module>.smethod_3<string>(907762010)
						};
						array2 = new string[]
						{
							<Module>.smethod_3<string>(498928688),
							<Module>.smethod_5<string>(-1883618886),
							<Module>.smethod_5<string>(1697673503),
							<Module>.smethod_6<string>(-129105411),
							<Module>.smethod_4<string>(-1275038591),
							<Module>.smethod_3<string>(-1025015095),
							<Module>.smethod_3<string>(-1043871457),
							<Module>.smethod_4<string>(-1164724586),
							<Module>.smethod_6<string>(486685338),
							<Module>.smethod_2<string>(1276572832),
							<Module>.smethod_4<string>(181340084),
							<Module>.smethod_5<string>(-526965547),
							<Module>.smethod_6<string>(-998830633),
							<Module>.smethod_6<string>(22499358),
							<Module>.smethod_5<string>(-1420686474),
							<Module>.smethod_2<string>(-1624781979),
							<Module>.smethod_5<string>(1543362699),
							<Module>.smethod_3<string>(-1081584181),
							<Module>.smethod_2<string>(497502364),
							<Module>.smethod_6<string>(-1927202593),
							<Module>.smethod_3<string>(-1138153267),
							<Module>.smethod_2<string>(107967130),
							<Module>.smethod_6<string>(428038600),
							<Module>.smethod_2<string>(-2014317213),
							<Module>.smethod_2<string>(-151723026),
							<Module>.smethod_5<string>(-681276351),
							<Module>.smethod_2<string>(2020959927),
							<Module>.smethod_2<string>(1891114849),
							<Module>.smethod_3<string>(653201123),
							<Module>.smethod_3<string>(624916580),
							<Module>.smethod_3<string>(596632037),
							<Module>.smethod_3<string>(719198390),
							<Module>.smethod_4<string>(-1660198520),
							<Module>.smethod_4<string>(1160317463)
						};
					}
					this.ComboBox1T1.Items.Clear();
					this.ComboBox1T1.Items.AddRange(array);
					this.ComboBox02.Items.Clear();
					this.ComboBox02.Items.AddRange(array2);
				}
				catch (Exception ex8)
				{
				}
				try
				{
					if (!this.Load_intermediate_TempFile)
					{
						this.Load_Last_Match(false, false, true, true, false);
					}
					else
					{
						this.Load_Last_Match(false, true, false, true, true);
					}
				}
				catch (Exception ex9)
				{
				}
				if (!Information.IsNothing(SecondarySubFunction_AutoCAD.ThisDwg))
				{
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							if (!SecondarySubFunction_AutoCAD.Is_Block_Exist(<Module>.smethod_5<string>(893975586), transaction) && text != null)
							{
								SecondarySubFunction_AutoCAD.Block_Definitions_Read_From_External_Drawing(text + <Module>.smethod_3<string>(412351657) + this.NorthBlockDrawingName, 2, null, <Module>.smethod_3<string>(445781141));
							}
							try
							{
								if (this.Form_Required_BlockName_Init)
								{
									ComboBox[] array3 = new ComboBox[] { this.ComboBox6, this.ComboBox23 };
									bool flag = false;
									bool flag2 = true;
									Transaction transaction2 = transaction;
									this.Block_ComboBox_Init_NETAPI(array3, flag, flag2, ref transaction2);
								}
								if (this.Form_Required_Layer_Init)
								{
									this.Layer_ComboBox_Init_NETAPI(transaction, new ComboBox[] { this.ComboBox3, this.ComboBox4 });
								}
							}
							catch (Exception ex10)
							{
							}
							try
							{
								this.currentSessionDeviceList = new List<string>(new string[] { <Module>.smethod_5<string>(1108301730) });
								if (this.ComboBox03.Items.Count > 0)
								{
									this.ComboBox03.Items.Clear();
								}
								this.ComboBox03.Items.AddRange(this.currentSessionDeviceList.ToArray());
								this.PaperListDic = Plot_SecondarySubFunction.Plot_paperDic_read_from_Printer_List(this.currentSessionDeviceList);
								this.currentSessionCTB_PlotStyles = Plot_SecondarySubFunction.Plot_Config_Get_CTB_PlotStyles();
								this.currentSessionSTB_PlotStyles = Plot_SecondarySubFunction.Plot_Config_Get_STB_PlotStyles();
								try
								{
									foreach (string text2 in this.currentSessionCTB_PlotStyles)
									{
										this.currentSessionCTB_PlotStyles_Shorten.Add(Path.GetFileName(text2));
									}
								}
								finally
								{
									List<string>.Enumerator enumerator;
									((IDisposable)enumerator).Dispose();
								}
								try
								{
									foreach (string text3 in this.currentSessionSTB_PlotStyles)
									{
										this.currentSessionSTB_PlotStyles_Shorten.Add(Path.GetFileName(text3));
									}
								}
								finally
								{
									List<string>.Enumerator enumerator2;
									((IDisposable)enumerator2).Dispose();
								}
								if (this.ComboBox05.Items.Count > 0)
								{
									this.ComboBox05.Items.Clear();
								}
								if (!SecondarySubFunction_AutoCAD.ThisDwg.Database.PlotStyleMode)
								{
									this.ComboBox05.Items.AddRange(this.currentSessionSTB_PlotStyles_Shorten.ToArray());
								}
								else
								{
									this.ComboBox05.Items.AddRange(this.currentSessionCTB_PlotStyles_Shorten.ToArray());
								}
							}
							catch (Exception ex11)
							{
							}
							try
							{
								this.SinglePaperBoundListDic = Plot_SecondarySubFunction.Plot_paperSize_Dic_read_from_Printer(<Module>.smethod_4<string>(-199829682), ref this.PaperSizeUnit);
								this.DefaultPaperList = Plot_SecondarySubFunction.Plot_paperList_read_from_Printer(<Module>.smethod_4<string>(-199829682));
								if (this.DefaultPaperList.Count > 0)
								{
									this.ComboBox04.Items.Clear();
									this.ComboBox04.Items.AddRange(this.DefaultPaperList.ToArray());
								}
								this.ComboBox04.AutoCompleteSource = AutoCompleteSource.ListItems;
								this.ComboBox04.AutoCompleteMode = AutoCompleteMode.Suggest;
							}
							catch (Exception ex12)
							{
							}
							transaction.Commit();
						}
					}
				}
				AcadPreferences preferences = SecondarySubFunction_AutoCAD.AcadApp.Preferences;
				string activeProfile = preferences.Profiles.ActiveProfile;
				if (Operators.CompareString(activeProfile, <Module>.smethod_4<string>(412060406), false) != 0 && Operators.CompareString(activeProfile, <Module>.smethod_5<string>(368891607), false) != 0)
				{
					this.CheckBox5.Enabled = false;
					this.ToolStrip1_DropDown.Enabled = false;
				}
				else
				{
					this.CheckBox5.Enabled = true;
					this.ToolStrip1_DropDown.Enabled = true;
				}
				try
				{
					if (Operators.CompareString(this.current_Language, <Module>.smethod_5<string>(1059068017), false) != 0)
					{
						this.current_MeasurementSystem = <Module>.smethod_5<string>(-745564145);
						this.RadioButton3.Checked = true;
						this.RadioButton4.Enabled = false;
					}
					else
					{
						this.RadioButton4.Enabled = true;
					}
				}
				catch (Exception ex13)
				{
				}
				try
				{
					this.ComboBox5_2.Text = this.ComboBox5.Text;
				}
				catch (Exception ex14)
				{
				}
				this.DefaultAdvancedOptions = Plot_SecondarySubFunction.init_Default_AdvancedOptions();
				this.MPRAdvancedOptions = this.DefaultAdvancedOptions;
				try
				{
					this.strVirtualMachine = SecondarySubFunction_NonCAD.Is_VirtualMachine("", "");
					if (this.strVirtualMachine.Length > 0)
					{
						System.Windows.MessageBox.Show(<Module>.smethod_2<string>(-1050558850) + this.strVirtualMachine + <Module>.smethod_3<string>(191220254), <Module>.smethod_3<string>(238361159));
						this.DisabledByLicenseType = true;
					}
				}
				catch (Exception ex15)
				{
				}
				if (this.DisabledByLicenseType)
				{
					this.Button23.Enabled = false;
					this.ToolStrip3_FrameInit1.Enabled = false;
					this.ToolStrip3_FrameInit3.Enabled = false;
				}
				base.Icon = Resources.LAMaker;
				try
				{
					this.Form_BaseCaption = Conversions.ToString(Operators.ConcatenateObject(this.Form_BaseCaptionArray[this.LanguageIDNumber], this.strAppVersion));
					if (this.Form_BaseCaption.Length > 0)
					{
						this.Text = Conversions.ToString(Operators.ConcatenateObject(this.Form_LicenseStatusCaption, this.Form_BaseCaption));
					}
				}
				catch (Exception ex16)
				{
				}
				this.Form_Load_Finished = true;
			}
			catch (Exception ex17)
			{
			}
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00029AC8 File Offset: 0x00027CC8
		private void NTCL_Form_Deactivate(object sender, EventArgs e)
		{
			try
			{
				if (this.Form_Load_Finished)
				{
					try
					{
						if (SecondarySubFunction_AutoCAD.ThisDwg != null && base.Visible && SecondarySubFunction_AutoCAD.ThisDwg.IsActive)
						{
							SecondarySubFunction_AutoCAD.ThisDwg.Editor.WriteMessage(<Module>.smethod_2<string>(1426577354));
						}
					}
					catch (Exception ex)
					{
					}
					if (this.Form_Load_Finished)
					{
						this.Form_Required_BlockName_Init = true;
						this.Form_Required_Layer_Init = true;
						this.Form_Required_TextStyle_Init = true;
					}
				}
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00029B74 File Offset: 0x00027D74
		private void NTCL_Form_Closing(object sender, EventArgs e)
		{
			try
			{
				this.Save_Last_Match(false, false);
			}
			catch (Exception ex)
			{
			}
			try
			{
				SecondarySubFunction_AutoCAD.ThisDwg = null;
				SecondarySubFunction_AutoCAD.ThisDrawingVBA = null;
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00029BD4 File Offset: 0x00027DD4
		private void NTCL_Form_Closed(object sender, EventArgs e)
		{
			try
			{
				Thread.CurrentThread.CurrentUICulture = new CultureInfo(SecondarySubFunction_NonCAD.NTCL_CurrentAutoCADCultureName);
				NTCL_CAD00810_Cmd.NTCL_CAD00810_FormOpen = false;
				if (!Information.IsNothing(NTCL_CAD00810_Cmd.myFormNTCL_CAD00810))
				{
					NTCL_CAD00810_Cmd.myFormNTCL_CAD00810.Dispose();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00029C38 File Offset: 0x00027E38
		private void ComboBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			try
			{
				char c = Convert.ToChar(Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator);
				object obj = NewLateBinding.LateGet(sender, null, <Module>.smethod_4<string>(-127772939), new object[0], null, null, null);
				if (!Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(obj, this.ComboBox07.Name, false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(obj, this.ComboBox08.Name, false))))
				{
					if (!Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(obj, this.ComboBox16.Name, false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(obj, this.ComboBox17.Name, false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(obj, this.ComboBox33.Name, false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(obj, this.ComboBox34.Name, false))))
					{
						if (Operators.ConditionalCompareObjectEqual(obj, this.ComboBox02.Name, false))
						{
							if (!char.IsControl(e.KeyChar) && (!char.IsDigit(e.KeyChar) && e.KeyChar != c) && e.KeyChar != '/')
							{
								e.Handled = true;
							}
						}
						else if (Conversions.ToBoolean(Conversions.ToBoolean(Operators.CompareObjectEqual(obj, this.ComboBox14.Name, false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(obj, this.ComboBox15.Name, false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(obj, this.ComboBox31.Name, false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(obj, this.ComboBox32.Name, false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(obj, this.ComboBox5.Name, false)) || Conversions.ToBoolean(Operators.CompareObjectEqual(obj, this.ComboBox5_2.Name, false))) && !char.IsControl(e.KeyChar) && (!char.IsDigit(e.KeyChar) && e.KeyChar != c && e.KeyChar != '-'))
						{
							e.Handled = true;
						}
					}
					else if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != c)
					{
						e.Handled = true;
					}
				}
				else if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
				{
					e.Handled = true;
				}
			}
			catch (Exception ex)
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00029F04 File Offset: 0x00028104
		private void TextBox_Gap_Top_KeyPress(object sender, KeyPressEventArgs e)
		{
			try
			{
				char c = Convert.ToChar(Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator);
				if (!char.IsControl(e.KeyChar) && (!char.IsDigit(e.KeyChar) && e.KeyChar != c))
				{
					e.Handled = true;
				}
			}
			catch (Exception ex)
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00029F88 File Offset: 0x00028188
		private void TextBox_Gap_Top_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.Combobox04_SelectedIndexChanged(this.ComboBox04, new EventArgs());
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00029FC8 File Offset: 0x000281C8
		private void RadioButton3_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.Form_Load_Finished)
				{
					if (Operators.CompareString(this.current_Language, <Module>.smethod_4<string>(1900360385), false) == 0)
					{
						this.RadioButton4.Enabled = true;
						if (!this.RadioButton3.Checked)
						{
							this.current_MeasurementSystem = <Module>.smethod_2<string>(-156167233);
							this.ComboBox1T1bis.Text = <Module>.smethod_3<string>(-983019131);
							this.ComboBox1T1.Text = <Module>.smethod_6<string>(-822890419);
						}
						else
						{
							this.current_MeasurementSystem = <Module>.smethod_5<string>(-745564145);
							this.ComboBox1T1bis.Text = <Module>.smethod_2<string>(-610625006);
							this.ComboBox1T1.Text = <Module>.smethod_4<string>(1673864035);
						}
						string text;
						if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_4<string>(1274621631), false) == 0)
						{
							text = "";
						}
						else
						{
							text = <Module>.smethod_4<string>(712959294);
						}
						if (Strings.StrComp(text, this.current_LanguageCode, CompareMethod.Text) != 0)
						{
							this.Save_Last_Match(false, true);
							this.current_LanguageCode = text;
							this.LanguageIDNumber = this.LanguageCodeArray.IndexOf(this.current_LanguageCode);
							if (this.LanguageIDNumber < 0)
							{
								this.LanguageIDNumber = 0;
							}
							Thread.CurrentThread.CurrentUICulture = new CultureInfo(this.current_LanguageCode);
							string[] array = new string[]
							{
								<Module>.smethod_6<string>(-2010184776),
								<Module>.smethod_2<string>(712429425),
								<Module>.smethod_3<string>(-167050624),
								<Module>.smethod_3<string>(-536473085),
								<Module>.smethod_3<string>(-498760361),
								<Module>.smethod_4<string>(-1449662822),
								<Module>.smethod_2<string>(-1653829837)
							};
							string[] array2 = new string[]
							{
								<Module>.smethod_5<string>(-351292473),
								<Module>.smethod_5<string>(1348262598),
								<Module>.smethod_4<string>(-125660953),
								<Module>.smethod_5<string>(1009633320),
								<Module>.smethod_5<string>(855322516),
								<Module>.smethod_4<string>(795108349),
								<Module>.smethod_6<string>(1541118272)
							};
							try
							{
								base.Deactivate -= this.NTCL_Form_Deactivate;
								if (!Information.IsNothing(NTCL_CAD00810_Cmd.CustomCAD00810PreLoad) && !NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.IsDisposed)
								{
									NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.ShowLabel1 = true;
									NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.strLabel1 = array2[this.LanguageIDNumber];
									NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.StartPosition = FormStartPosition.CenterScreen;
									NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.BackgroundImage = Resources.CAD0081P_LAMaker_500px;
									NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.StartPosition = FormStartPosition.CenterScreen;
									NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.Visible = true;
								}
								else
								{
									NTCL_CAD00810_Cmd.CustomCAD00810PreLoad = new NTCL_WelcomeForm();
									NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.ShowLabel1 = true;
									NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.strLabel1 = array[this.LanguageIDNumber];
									NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.StartPosition = FormStartPosition.CenterScreen;
									NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.BackgroundImage = Resources.CAD0081P_LAMaker_500px;
									Autodesk.AutoCAD.ApplicationServices.Application.ShowModelessDialog(NTCL_CAD00810_Cmd.CustomCAD00810PreLoad);
									NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.Label1.Update();
								}
							}
							catch (Exception ex)
							{
							}
							base.Visible = false;
							base.Controls.Clear();
							this.Form_Load_Finished = false;
							this.InitializeComponent();
							this.NTCL_Form_Load(this, new EventArgs());
							try
							{
								base.Deactivate += this.NTCL_Form_Deactivate;
								base.Visible = true;
								this.Load_Last_Match(false, true, false, true, true);
								if (NTCL_CAD00810_Cmd.CustomCAD00810PreLoad != null && !NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.IsDisposed)
								{
									NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.Visible = false;
									NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.Close();
									NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.Dispose();
								}
							}
							catch (Exception ex2)
							{
							}
							Thread.CurrentThread.CurrentUICulture = new CultureInfo(SecondarySubFunction_NonCAD.NTCL_CurrentAutoCADCultureName);
						}
					}
					else
					{
						this.current_MeasurementSystem = <Module>.smethod_4<string>(1274621631);
						this.RadioButton3.Checked = true;
						this.RadioButton4.Enabled = false;
					}
				}
			}
			catch (Exception ex3)
			{
				Thread.CurrentThread.CurrentUICulture = new CultureInfo(SecondarySubFunction_NonCAD.NTCL_CurrentAutoCADCultureName);
			}
			finally
			{
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0002A430 File Offset: 0x00028630
		private void RadioButton5_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.RadioButton5.Checked)
				{
					this.ToolStrip3_FrameInit3.Enabled = true;
				}
				else
				{
					this.ToolStrip3_FrameInit3.Enabled = false;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0002A488 File Offset: 0x00028688
		private void Button4_Click(object sender, EventArgs e)
		{
			try
			{
				object obj = NewLateBinding.LateGet(sender, null, <Module>.smethod_2<string>(-184023783), new object[0], null, null, null);
				ComboBox comboBox;
				if (Operators.ConditionalCompareObjectEqual(obj, this.Button3.Name, false))
				{
					Button button = this.Button3;
					comboBox = this.ComboBox3;
				}
				else if (Operators.ConditionalCompareObjectEqual(obj, this.Button4.Name, false))
				{
					Button button2 = this.Button4;
					comboBox = this.ComboBox4;
				}
				if (SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					base.Hide();
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction = SecondarySubFunction_AutoCAD.Get_ActiveDocument(false, <Module>.smethod_3<string>(445781141)).TransactionManager.StartTransaction())
						{
							new List<string>();
							Entity entity;
							try
							{
								if (Operators.CompareString(this.current_Language, <Module>.smethod_3<string>(1908872598), false) == 0)
								{
									object obj2 = entity;
									Point3d point3d;
									Utility.GetEntity(ref obj2, ref point3d, <Module>.smethod_4<string>(1884399733), 0, transaction);
									entity = (Entity)obj2;
								}
							}
							catch (Exception ex)
							{
							}
							if (entity != null)
							{
								comboBox.Text = entity.Layer;
							}
							transaction.Commit();
						}
					}
					base.Show();
				}
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0002A650 File Offset: 0x00028850
		private void ComboBox3_MouseEnter(object sender, EventArgs e)
		{
			try
			{
				ComboBox comboBox = sender as ComboBox;
				if (this.Form_Required_Layer_Init)
				{
					if (SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
					{
						using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
						{
							using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
							{
								this.Layer_ComboBox_Init_NETAPI(transaction, new ComboBox[] { this.ComboBox3, this.ComboBox4 });
								transaction.Commit();
							}
							goto IL_B7;
						}
					}
					if (comboBox.DataSource == null)
					{
						comboBox.Items.Clear();
					}
					if (comboBox.DataSource != null)
					{
						comboBox.DataSource = null;
					}
				}
				IL_B7:;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0002A74C File Offset: 0x0002894C
		private void ComboBox9_MouseEnter(object sender, EventArgs e)
		{
			try
			{
				ComboBox comboBox = sender as ComboBox;
				if (this.Form_Required_BlockName_Init)
				{
					if (SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
					{
						using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
						{
							using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
							{
								string text;
								if (!SecondarySubFunction_AutoCAD.Is_Block_Exist(<Module>.smethod_6<string>(-1399381951), transaction) && SecondarySubFunction_NonCAD.Init_User_NTCL_Document_Folder(ref text))
								{
									SecondarySubFunction_AutoCAD.Block_Definitions_Read_From_External_Drawing(text + <Module>.smethod_4<string>(-1092434034) + this.NorthBlockDrawingName, 2, null, <Module>.smethod_4<string>(2014898362));
								}
								ComboBox[] array = new ComboBox[] { this.ComboBox6, this.ComboBox23 };
								bool flag = false;
								bool flag2 = true;
								Transaction transaction2 = transaction;
								this.Block_ComboBox_Init_NETAPI(array, flag, flag2, ref transaction2);
								transaction.Commit();
							}
							goto IL_108;
						}
					}
					if (comboBox.DataSource == null)
					{
						comboBox.Items.Clear();
					}
					if (comboBox.DataSource != null)
					{
						comboBox.DataSource = null;
					}
				}
				IL_108:;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0002A8C0 File Offset: 0x00028AC0
		private List<Model_Frame_Info> init_Frame_from_Mline(Transaction m_trans, Mline myMLine, Point3d firstDestPoint, bool processFromStartToEnd = true, double FrameXDistance = 0.0, double FrameOverlap = 0.0)
		{
			checked
			{
				List<Model_Frame_Info> list;
				try
				{
					if (myMLine == null)
					{
						list = null;
					}
					else
					{
						List<Tuple<Point3d, Point3d, Point3d, Point3d>> list2 = new List<Tuple<Point3d, Point3d, Point3d, Point3d>>();
						List<Point3d> list3 = SecondarySubFunction_AutoCAD.Get_Vertices_Point3D_MLine(m_trans, myMLine, processFromStartToEnd);
						int num = list3.Count - 1;
						for (int i = 0; i <= num; i++)
						{
							list3[i] = list3[i].Flatten();
						}
						list2 = SecondarySubFunction_AutoCAD.MLine_Split_V2(m_trans, myMLine, list3);
						List<Model_Frame_Info> list4 = new List<Model_Frame_Info>();
						int num2 = list2.Count - 1;
						for (int i = 0; i <= num2; i++)
						{
							Tuple<Point3d, Point3d, Point3d, Point3d> tuple = list2[i];
							Model_Frame_Info model_Frame_Info = new Model_Frame_Info();
							unchecked
							{
								if (FrameOverlap > 1E-06)
								{
									Vector3d normal = (tuple.Item4 - tuple.Item1).GetNormal();
									Vector3d normal2 = (tuple.Item3 - tuple.Item2).GetNormal();
									model_Frame_Info.Frame_Coord = new Point3d[]
									{
										tuple.Item1 - 0.5 * FrameOverlap * normal,
										tuple.Item2 - 0.5 * FrameOverlap * normal2,
										tuple.Item3 + 0.5 * FrameOverlap * normal2,
										tuple.Item4 + 0.5 * FrameOverlap * normal
									};
								}
								else
								{
									model_Frame_Info.Frame_Coord = new Point3d[] { tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4 };
								}
								Point3d point3d = model_Frame_Info.Frame_Coord[0];
								Point3d point3d2 = model_Frame_Info.Frame_Coord[2];
								Vector3d vector3d = point3d2 - point3d;
								model_Frame_Info.NorthBLock_Insertion_Point = point3d + vector3d * 0.12;
								model_Frame_Info.Rotation_Angle = -SecondarySubFunction_AutoCAD.Math_2DLine_Angle(tuple.Item2, tuple.Item3);
							}
							if (i != 0)
							{
								Model_Frame_Info model_Frame_Info2 = list4[i - 1];
								Point3d point3d3 = model_Frame_Info2.Frame_Coord[2] + (model_Frame_Info2.Move_DestPoint - model_Frame_Info2.Move_BasePoint);
								Point3d point3d4 = model_Frame_Info2.Frame_Coord[3] + (model_Frame_Info2.Move_DestPoint - model_Frame_Info2.Move_BasePoint);
								point3d3 = point3d3.RotateBy(model_Frame_Info2.Rotation_Angle, new Vector3d(0.0, 0.0, 1.0), model_Frame_Info2.Rotation_BasePoint);
								point3d4 = point3d4.RotateBy(model_Frame_Info2.Rotation_Angle, new Vector3d(0.0, 0.0, 1.0), model_Frame_Info2.Rotation_BasePoint);
								point3d3 += new Vector3d(FrameXDistance, 0.0, 0.0);
								point3d4 += new Vector3d(FrameXDistance, 0.0, 0.0);
								if (unchecked(point3d4.X - point3d3.X > 1E-06 || (Math.Abs(point3d4.X - point3d3.X) < 1E-06 && point3d4.Y - point3d3.Y > 1E-06)))
								{
									model_Frame_Info.Move_DestPoint = point3d4;
									model_Frame_Info.Rotation_BasePoint = model_Frame_Info.Move_DestPoint;
									model_Frame_Info.Move_BasePoint = list2[i - 1].Item4;
								}
								else
								{
									model_Frame_Info.Move_DestPoint = point3d3;
									model_Frame_Info.Rotation_BasePoint = model_Frame_Info.Move_DestPoint;
									model_Frame_Info.Move_BasePoint = list2[i - 1].Item3;
								}
							}
							else
							{
								model_Frame_Info.Move_BasePoint = tuple.Item1;
								model_Frame_Info.Move_DestPoint = firstDestPoint;
								model_Frame_Info.Rotation_BasePoint = model_Frame_Info.Move_DestPoint;
							}
							list4.Add(model_Frame_Info);
						}
						list = list4;
					}
				}
				catch (Exception ex)
				{
					list = null;
				}
				return list;
			}
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0002AD1C File Offset: 0x00028F1C
		private void Button1_Click(object sender, EventArgs e)
		{
			try
			{
				NTCL_CAD00810._Closure$__838-1 CS$<>8__locals1 = new NTCL_CAD00810._Closure$__838-1(CS$<>8__locals1);
				try
				{
					if (!SecondarySubFunction_NonCAD.Time_Check(SecondarySubFunction_NonCAD.Get_License_EndDate(12000)) && Strings.InStr(Assembly.GetExecutingAssembly().Location, <Module>.smethod_4<string>(-1644237868), CompareMethod.Binary) == 0)
					{
						if (Operators.CompareString(this.current_Language, <Module>.smethod_5<string>(-1341445091), false) != 0)
						{
							System.Windows.MessageBox.Show(<Module>.smethod_2<string>(1557613740), <Module>.smethod_6<string>(1604752934), MessageBoxButton.OK, MessageBoxImage.Asterisk);
						}
						else
						{
							System.Windows.MessageBox.Show(<Module>.smethod_2<string>(-465064691), <Module>.smethod_3<string>(151784128), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
						return;
					}
				}
				catch (Exception ex)
				{
					return;
				}
				try
				{
					if (SecondarySubFunction_NonCAD.Get_License_Verify_Result_SubLevel(SecondarySubFunction_NonCAD.NTCL_Current_LicenseText, SecondarySubFunction_NonCAD.NTCL_Trial_Expiry_Date, SecondarySubFunction_NonCAD.NTCL_Paid_Expiry_Date, ref SecondarySubFunction_NonCAD.NTCL_Remaining_Day) == 0)
					{
						this.Text = Conversions.ToString(this.Form_LicenseStatusCaption);
						System.Windows.MessageBox.Show(SecondarySubFunction_NonCAD.SubLevel_LicenseVerify_Fail_Message(this.myLicenseTypeConst, this.current_Language, this.Form_verifyResult), <Module>.smethod_3<string>(151784128), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						return;
					}
					if (SecondarySubFunction_NonCAD.NTCL_Remaining_Day < 14.0 && !SecondarySubFunction_NonCAD.NTCL_is_License_ONLINE)
					{
						this.Form_LicenseStatusCaption = SecondarySubFunction_NonCAD.NTCL_Remaining_Day.ToString(<Module>.smethod_6<string>(818009895)) + <Module>.smethod_4<string>(1455114202);
						this.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(this.Form_LicenseStatusCaption, <Module>.smethod_4<string>(-1493788424)), this.Form_BaseCaption));
					}
				}
				catch (Exception ex2)
				{
				}
				if (SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					SecondarySubFunction_AutoCAD.oCadDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					bool flag = Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, <Module>.smethod_6<string>(-1950329688), new object[0], null, null, null), this.Button10.Name, false);
					List<Polyline> list = new List<Polyline>();
					base.Hide();
					string text;
					BlockTableRecord blockTableRecord;
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							List<string> list2 = new List<string>();
							List<string> list3 = new List<string>();
							List<string> list4 = new List<string>();
							string[] array = this.ComboBox4.Text.Split(new string[] { <Module>.smethod_4<string>(-1495900410) }, StringSplitOptions.RemoveEmptyEntries);
							string[] array2 = this.ComboBox3.Text.Split(new string[] { <Module>.smethod_6<string>(2027068473) }, StringSplitOptions.RemoveEmptyEntries);
							ObjectIdCollection objectIdCollection = new ObjectIdCollection();
							bool flag2 = !this.CheckBox6.Checked;
							if (flag)
							{
								if (this.ComboBox9.Items.IndexOf(this.ComboBox9.Text) < 0)
								{
									System.Windows.MessageBox.Show(<Module>.smethod_4<string>(1818211330), <Module>.smethod_3<string>(151784128), MessageBoxButton.OK, MessageBoxImage.Exclamation);
									this.ComboBox9.BackColor = Color.LightSalmon;
									return;
								}
								text = this.ComboBox9.Text;
								Extents3d? extents3d = SecondarySubFunction_AutoCAD.Get_Block_Definition_Boundary(transaction, SecondarySubFunction_AutoCAD.ThisDwg.Database, text);
								if (extents3d != null && (Math.Abs(extents3d.Value.MinPoint.X - extents3d.Value.MaxPoint.X) < 1E-05 || Math.Abs(extents3d.Value.MinPoint.Y - extents3d.Value.MaxPoint.Y) < 1E-05))
								{
									this.ComboBox9.BackColor = Color.LightSalmon;
									base.Show();
									System.Windows.MessageBox.Show(<Module>.smethod_4<string>(1924535172) + text + <Module>.smethod_5<string>(1506845856), <Module>.smethod_5<string>(1191815567), MessageBoxButton.OK, MessageBoxImage.Exclamation);
									return;
								}
							}
							double num;
							try
							{
								num = Conversions.ToDouble(this.ComboBox5.Text);
							}
							catch (Exception ex3)
							{
								num = 0.0;
							}
							double num2;
							try
							{
								num2 = Conversions.ToDouble(this.ComboBox1.Text);
							}
							catch (Exception ex4)
							{
								num2 = 0.0;
							}
							list2 = SecondarySubFunction_AutoCAD.Layer_Get_All_Names(transaction, SecondarySubFunction_AutoCAD.oCadDatabase);
							list3 = SecondarySubFunction_NonCAD.StringList_Filter_By_Wildcard(list2, array);
							list4 = SecondarySubFunction_NonCAD.StringList_Filter_By_Wildcard(list2, array2);
							blockTableRecord = (BlockTableRecord)transaction.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database), 1);
							string text2 = this.strLAFrameLayer;
							short num3 = 34;
							Transaction transaction2 = transaction;
							SecondarySubFunction_AutoCAD.Layer_Create(text2, num3, ref transaction2, true, false, null);
							string text3 = <Module>.smethod_5<string>(2094081402);
							short num4 = 7;
							transaction2 = transaction;
							SecondarySubFunction_AutoCAD.Layer_Create(text3, num4, ref transaction2, true, false, null);
							string text4 = this.strNorthBlockLayer;
							short num5 = 2;
							transaction2 = transaction;
							SecondarySubFunction_AutoCAD.Layer_Create(text4, num5, ref transaction2, true, false, null);
							TypedValue[] array3 = new TypedValue[1];
							array3.SetValue(new TypedValue(0, <Module>.smethod_3<string>(1373164418)), 0);
							SelectionFilter selectionFilter = new SelectionFilter(array3);
							transaction2 = transaction;
							DBObjectCollection dbobjectCollection = SecondarySubFunction_AutoCAD.SelectOnScreen2(ref transaction2, <Module>.smethod_6<string>(-237631389), false, selectionFilter, null);
							if (dbobjectCollection == null || dbobjectCollection.Count < 1)
							{
								return;
							}
							string text5 = this.ComboBox6.Text;
							int num6 = -1;
							int.TryParse(this.ComboBox19.Text, out num6);
							bool flag3 = this.CheckBox7.Checked && SecondarySubFunction_AutoCAD.Is_Block_Exist(text5, transaction);
							List<BlockReference> list5;
							if (flag3)
							{
								TypedValue[] array4 = new TypedValue[3];
								array4.SetValue(new TypedValue(0, <Module>.smethod_4<string>(1579510682)), 0);
								array4.SetValue(new TypedValue(8, this.strNorthBlockLayer), 1);
								array4.SetValue(new TypedValue(67, 0), 2);
								SelectionFilter selectionFilter2 = new SelectionFilter(array4);
								transaction2 = transaction;
								DBObjectCollection dbobjectCollection2 = SecondarySubFunction_AutoCAD.SelectAll(ref transaction2, true, selectionFilter2);
								list5 = dbobjectCollection2.ToListBlockRef();
							}
							Point3d point3d = Utility.GetPoint(null, <Module>.smethod_4<string>(468156497));
							if (double.IsNaN(point3d.X))
							{
								return;
							}
							point3d = new Point3d(point3d.X, point3d.Y, 0.0);
							Point3d point3d2 = new Point3d(point3d.X, point3d.Y - SecondarySubFunction_AutoCAD.Get_MLine_Width(transaction, (Mline)dbobjectCollection[0]), 0.0);
							base.Show();
							this.ProgressBar1.Visible = true;
							this.ProgressBar1.Maximum = 1;
							this.ProgressBar1.Value = 0;
							int num7 = 0;
							checked
							{
								Point3d point3d5;
								try
								{
									foreach (object obj in dbobjectCollection)
									{
										Mline mline = (Mline)obj;
										NTCL_CAD00810._Closure$__838-0 CS$<>8__locals2 = new NTCL_CAD00810._Closure$__838-0(CS$<>8__locals2);
										CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2 = CS$<>8__locals1;
										num7++;
										if (this.CheckBox5.Checked && this.CheckBox5.Enabled)
										{
											if (!this.Form_ExtendedStatus)
											{
												this.Button55_Click(this.Button55, new EventArgs());
											}
											this.TextBox1.AppendText(<Module>.smethod_3<string>(1033749902));
											List<Point3d> list6 = SecondarySubFunction_AutoCAD.Get_Vertices_Point3D_MLine(transaction, mline, flag2);
											NTCL_CAD00810._Closure$__838-1 CS$<>8__locals3 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2;
											int num8 = list6.Count - 1;
											CS$<>8__locals3.$VB$Local_j = 0;
											while (CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j <= num8)
											{
												list6[CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j] = list6[CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j].Flatten();
												CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j + 1;
											}
											if (list6 != null && list6.Count > 2)
											{
												NTCL.ThisDrawing.Application.ZoomWindow(mline);
												ObjectIdCollection objectIdCollection2 = SecondarySubFunction_AutoCAD.SelectPolygon_Crossing(list6.ToArray(), null);
												if (objectIdCollection2 != null && objectIdCollection2.Count > 0)
												{
													ObjectIdCollection objectIdCollection4;
													ObjectIdCollection objectIdCollection3 = SecondarySubFunction_AutoCAD.Filter_AutoCAD_Civil3D_Object_V2(objectIdCollection2, ref objectIdCollection4);
													if (objectIdCollection3 != null && objectIdCollection3.Count > 0)
													{
														HashSet<ObjectId> hashSet = new HashSet<ObjectId>();
														this.ProgressBar1.Maximum = this.ProgressBar1.Maximum + objectIdCollection3.Count + 5;
														DBObjectCollection dbobjectCollection3 = new DBObjectCollection();
														int num9 = objectIdCollection3.Count - 1;
														for (int i = 0; i <= num9; i++)
														{
															Entity entity = (Entity)transaction.GetObject(objectIdCollection3[i], 0);
															DBObjectCollection dbobjectCollection4 = new DBObjectCollection();
															bool flag4 = true;
															bool flag5 = false;
															this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
															this.TextBox1.AppendText(string.Concat(new string[]
															{
																<Module>.smethod_3<string>(1071462626),
																(i + 1).ToString(),
																<Module>.smethod_4<string>(-1754551873),
																objectIdCollection3.Count.ToString(),
																<Module>.smethod_3<string>(958324454)
															}));
															if (i % 5 == 0)
															{
																this.Refresh();
															}
															if ((this.ToolStrip1_COGO.Checked && Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_5<string>(-934255565), CompareMethod.Text) > 0) || Operators.CompareString(entity.Id.ObjectClass.Name, <Module>.smethod_2<string>(48680106), false) == 0 || Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_3<string>(694335386), CompareMethod.Text) > 0 || Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_4<string>(1623636284), CompareMethod.Text) > 0)
															{
																flag4 = false;
															}
															if ((this.ToolStrip1_COGO.Checked && Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_3<string>(939468092), CompareMethod.Text) > 0) || (this.ToolStrip1_Alignment.Checked && Operators.CompareString(entity.Id.ObjectClass.Name, <Module>.smethod_5<string>(-747800864), false) == 0) || (this.ToolStrip1_Surface.Checked && Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_5<string>(1693300557), CompareMethod.Text) > 0) || (this.ToolStrip1_Corridor.Checked && Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_5<string>(580981032), CompareMethod.Text) > 0))
															{
																flag5 = true;
																List<Entity> list7 = NTCL_CAD00810.Civil3D_Objects_Explode_to_nonBlock_object(entity, ref hashSet);
																if (list7 != null && list7.Count > 0)
																{
																	try
																	{
																		foreach (Entity entity2 in list7)
																		{
																			blockTableRecord.AppendEntity(entity2);
																			transaction.AddNewlyCreatedDBObject(entity2, true);
																			entity2.Draw();
																			dbobjectCollection3.Add(entity2);
																		}
																	}
																	finally
																	{
																		List<Entity>.Enumerator enumerator2;
																		((IDisposable)enumerator2).Dispose();
																	}
																}
															}
															if (this.ToolStrip1_Other.Checked && flag4)
															{
																List<Entity> list7 = NTCL_CAD00810.Civil3D_Objects_Explode_to_nonBlock_object(entity, ref hashSet);
																flag5 = true;
																if (list7 != null && list7.Count > 0)
																{
																	try
																	{
																		foreach (Entity entity3 in list7)
																		{
																			blockTableRecord.AppendEntity(entity3);
																			transaction.AddNewlyCreatedDBObject(entity3, true);
																			entity3.Draw();
																			dbobjectCollection3.Add(entity3);
																		}
																	}
																	finally
																	{
																		List<Entity>.Enumerator enumerator3;
																		((IDisposable)enumerator3).Dispose();
																	}
																}
															}
															if (!flag5)
															{
																entity.Explode(dbobjectCollection4);
																if (dbobjectCollection4 != null && dbobjectCollection4.Count > 0)
																{
																	try
																	{
																		foreach (object obj2 in dbobjectCollection4)
																		{
																			Entity entity4 = (Entity)obj2;
																			blockTableRecord.AppendEntity(entity4);
																			transaction.AddNewlyCreatedDBObject(entity4, true);
																			entity4.Draw();
																			dbobjectCollection3.Add(entity4);
																		}
																	}
																	finally
																	{
																		IEnumerator enumerator4;
																		if (enumerator4 is IDisposable)
																		{
																			(enumerator4 as IDisposable).Dispose();
																		}
																	}
																}
															}
															if (dbobjectCollection3 != null && dbobjectCollection3.Count > 0)
															{
																try
																{
																	foreach (object obj3 in dbobjectCollection3)
																	{
																		Entity entity5 = (Entity)obj3;
																		if (entity5.GetType() == typeof(Face))
																		{
																			Polyline3d polyline3d = SecondarySubFunction_AutoCAD.Face3D_To_Polyline3D(transaction, entity5 as Face, blockTableRecord);
																			polyline3d.Draw();
																			if (polyline3d != null)
																			{
																				dbobjectCollection3.Add(polyline3d);
																			}
																		}
																	}
																}
																finally
																{
																	IEnumerator enumerator5;
																	if (enumerator5 is IDisposable)
																	{
																		(enumerator5 as IDisposable).Dispose();
																	}
																}
																int num10 = dbobjectCollection3.Count - 1;
																for (int j = num10; j >= 0; j += -1)
																{
																	if (dbobjectCollection3[j].GetType() == typeof(Face))
																	{
																		if (dbobjectCollection3[j].Id == ObjectId.Null)
																		{
																			dbobjectCollection3[j].Dispose();
																		}
																		else
																		{
																			dbobjectCollection3[j].Erase();
																		}
																		dbobjectCollection3.Remove(dbobjectCollection3[j]);
																	}
																}
															}
														}
														if (hashSet != null && hashSet.Count > 0)
														{
															try
															{
																foreach (ObjectId objectId in hashSet)
																{
																	if (!(objectId == ObjectId.Null))
																	{
																		BlockTableRecord blockTableRecord2 = (BlockTableRecord)transaction.GetObject(objectId, 1);
																		if (blockTableRecord2.GetBlockReferenceIds(false, false).Count < 1)
																		{
																			blockTableRecord2.Erase();
																		}
																	}
																}
															}
															finally
															{
																HashSet<ObjectId>.Enumerator enumerator6;
																((IDisposable)enumerator6).Dispose();
															}
														}
													}
												}
											}
										}
										CS$<>8__locals2.$VB$Local_FrameInfo_List = this.init_Frame_from_Mline(transaction, mline, point3d, flag2, num2, num);
										if (CS$<>8__locals2.$VB$Local_FrameInfo_List != null && CS$<>8__locals2.$VB$Local_FrameInfo_List.Count >= 1)
										{
											this.ProgressBar1.Maximum = this.ProgressBar1.Maximum + CS$<>8__locals2.$VB$Local_FrameInfo_List.Count;
											NTCL_CAD00810._Closure$__838-1 CS$<>8__locals4 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2;
											int num11 = CS$<>8__locals2.$VB$Local_FrameInfo_List.Count - 1;
											CS$<>8__locals4.$VB$Local_j = 0;
											while (CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j <= num11)
											{
												if (this.ProgressBar1.Value < this.ProgressBar1.Maximum)
												{
													this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
												}
												this.TextBox1.AppendText(string.Concat(new string[]
												{
													<Module>.smethod_3<string>(788617196),
													num7.ToString(),
													<Module>.smethod_2<string>(1042677635),
													dbobjectCollection.Count.ToString(),
													<Module>.smethod_2<string>(-1119925596),
													(CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j + 1).ToString(),
													<Module>.smethod_3<string>(543484490),
													CS$<>8__locals2.$VB$Local_FrameInfo_List.Count.ToString(),
													<Module>.smethod_4<string>(1920545009)
												}));
												ObjectIdCollection objectIdCollection5 = new ObjectIdCollection();
												Model_Frame_Info model_Frame_Info = CS$<>8__locals2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j];
												Polyline polyline;
												BlockReference blockReference;
												if (blockTableRecord.Id == SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database))
												{
													List<Point3d> list8 = CS$<>8__locals2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j].Frame_Coord.ToList<Point3d>();
													transaction2 = transaction;
													polyline = ModelSpace.AddLightweightPolyline(list8, ref transaction2, ref blockTableRecord, this.strLAFrameLayer, true);
													objectIdCollection = SecondarySubFunction_AutoCAD.Get_All_Raster_Image_IDs_intersect_cover(transaction, polyline, SecondarySubFunction_AutoCAD.ThisDwg, 0);
													if (flag3)
													{
														Point3d northBLock_Insertion_Point = CS$<>8__locals2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j].NorthBLock_Insertion_Point;
														string text6 = text5;
														double num12 = 1.0;
														double num13 = 1.0;
														double num14 = 1.0;
														double num15 = 0.0;
														transaction2 = transaction;
														BlockTable blockTable = null;
														blockReference = ModelSpace.InsertBlock2(northBLock_Insertion_Point, text6, num12, num13, num14, num15, ref transaction2, ref blockTableRecord, ref blockTable);
													}
												}
												else
												{
													List<Point3d> list9 = CS$<>8__locals2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j].Frame_Coord.ToList<Point3d>();
													transaction2 = transaction;
													polyline = PaperSpace.AddLightweightPolyline(list9, ref transaction2, ref blockTableRecord, this.strLAFrameLayer, true);
													objectIdCollection = SecondarySubFunction_AutoCAD.Get_All_Raster_Image_IDs_intersect_cover(transaction, polyline, SecondarySubFunction_AutoCAD.ThisDwg, 1);
													if (flag3)
													{
														Point3d northBLock_Insertion_Point2 = CS$<>8__locals2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j].NorthBLock_Insertion_Point;
														string text7 = text5;
														double num16 = 1.0;
														double num17 = 1.0;
														double num18 = 1.0;
														double num19 = 0.0;
														transaction2 = transaction;
														BlockTable blockTable = null;
														blockReference = PaperSpace.InsertBlock2(northBLock_Insertion_Point2, text7, num16, num17, num18, num19, ref transaction2, ref blockTableRecord, ref blockTable);
													}
												}
												if (blockReference != null)
												{
													if (list5 != null)
													{
														for (;;)
														{
															BlockReference blockReference2 = list5.FirstOrDefault((CS$<>8__locals2.$I0 != null) ? CS$<>8__locals2.$I0 : (CS$<>8__locals2.$I0 = (BlockReference n) => SecondarySubFunction_AutoCAD.Is_Point_Inside_Polygon_V2(n.Position, CS$<>8__locals2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j].Frame_Coord)));
															if (blockReference2 == null)
															{
																break;
															}
															list5.Remove(blockReference2);
															if (!blockReference2.IsWriteEnabled)
															{
																blockReference2 = (BlockReference)transaction.GetObject(blockReference2.Id, 1);
															}
															blockReference2.Erase();
														}
													}
													Entity entity6 = blockReference;
													string text8 = this.strNorthBlockLayer;
													transaction2 = null;
													SecondarySubFunction_AutoCAD.Set_Layer(ref entity6, text8, ref transaction2);
													blockReference = (BlockReference)entity6;
													Point3d point3d3;
													Point3d point3d4;
													blockReference.GetBoundingBox(ref point3d3, ref point3d4);
													Vector3d vector3d = point3d4 - point3d3;
													double num20 = unchecked(0.08 * (CS$<>8__locals2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j].Frame_Coord[0] - CS$<>8__locals2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j].Frame_Coord[2]).Length) / vector3d.Length;
													blockReference.Scale(transaction, num20, blockReference.Position);
												}
												list.Add(polyline);
												NTCL.ThisDrawing.Application.ZoomWindow(SecondarySubFunction_AutoCAD.Get_Extents3d_From_Points(CS$<>8__locals2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j].Frame_Coord).Value);
												SecondarySubFunction_AutoCAD.ThisDwg.Editor.UpdateScreen();
												Thread.Sleep(30);
												ObjectIdCollection objectIdCollection6 = SecondarySubFunction_AutoCAD.SelectPolygon_Crossing(CS$<>8__locals2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j].Frame_Coord, null);
												if (objectIdCollection6 != null && objectIdCollection6.Count >= 1)
												{
													if (objectIdCollection6.Contains(mline.Id))
													{
														objectIdCollection6.Remove(mline.Id);
													}
													if (objectIdCollection6.Contains(polyline.Id))
													{
														objectIdCollection6.Remove(polyline.Id);
													}
													if (blockReference != null && objectIdCollection6.Contains(blockReference.Id))
													{
														objectIdCollection6.Remove(blockReference.Id);
													}
													if (objectIdCollection != null)
													{
														try
														{
															foreach (object obj4 in objectIdCollection)
															{
																ObjectId objectId2 = ((obj4 != null) ? ((ObjectId)obj4) : default(ObjectId));
																if (!objectIdCollection6.Contains(objectId2))
																{
																	objectIdCollection6.Add(objectId2);
																}
															}
														}
														finally
														{
															IEnumerator enumerator7;
															if (enumerator7 is IDisposable)
															{
																(enumerator7 as IDisposable).Dispose();
															}
														}
													}
													int num21 = objectIdCollection6.Count - 1;
													for (int i = num21; i >= 0; i += -1)
													{
														if (Strings.InStr(objectIdCollection6[i].ObjectClass.Name, <Module>.smethod_5<string>(-685649297), CompareMethod.Binary) > 0 || Operators.CompareString(objectIdCollection6[i].ObjectClass.DxfName, <Module>.smethod_5<string>(981761877), false) == 0)
														{
															objectIdCollection6.RemoveAt(i);
														}
													}
													model_Frame_Info.Frame_Entity_ID = polyline.Id;
													IdMapping idMapping = new IdMapping();
													SecondarySubFunction_AutoCAD.oCadDatabase.DeepCloneObjects(objectIdCollection6, SecondarySubFunction_AutoCAD.oCadDatabase.CurrentSpaceId, idMapping, false);
													try
													{
														foreach (object obj5 in objectIdCollection6)
														{
															ObjectId objectId3 = ((obj5 != null) ? ((ObjectId)obj5) : default(ObjectId));
															objectIdCollection5.Add(idMapping[objectId3].Value);
														}
													}
													finally
													{
														IEnumerator enumerator8;
														if (enumerator8 is IDisposable)
														{
															(enumerator8 as IDisposable).Dispose();
														}
													}
													if (!objectIdCollection5.Contains(polyline.Id))
													{
														objectIdCollection5.Insert(0, polyline.Id);
													}
													if (blockReference != null && !objectIdCollection5.Contains(blockReference.Id))
													{
														objectIdCollection5.Insert(1, blockReference.Id);
													}
													try
													{
														foreach (object obj6 in objectIdCollection5)
														{
															ObjectId objectId4 = ((obj6 == null) ? default(ObjectId) : ((ObjectId)obj6));
															Entity entity7 = (Entity)transaction.GetObject(objectId4, 1);
															entity7.Move(model_Frame_Info.Move_BasePoint, model_Frame_Info.Move_DestPoint, null);
															List<Point3d> list10;
															unchecked
															{
																if (entity7.GetType() == typeof(BlockReference))
																{
																	if (!this.CheckBox4.Checked)
																	{
																		Entity entity8 = entity7;
																		Point3d rotation_BasePoint = model_Frame_Info.Rotation_BasePoint;
																		double rotation_Angle = model_Frame_Info.Rotation_Angle;
																		transaction2 = transaction;
																		entity8.Rotate(rotation_BasePoint, rotation_Angle, ref transaction2);
																	}
																	else if (!list3.Contains(entity7.Layer))
																	{
																		Entity entity9 = entity7;
																		Point3d rotation_BasePoint2 = model_Frame_Info.Rotation_BasePoint;
																		double rotation_Angle2 = model_Frame_Info.Rotation_Angle;
																		transaction2 = transaction;
																		entity9.Rotate(rotation_BasePoint2, rotation_Angle2, ref transaction2);
																	}
																	else if (blockReference != null && entity7.Id == blockReference.Id)
																	{
																		Entity entity10 = entity7;
																		Point3d rotation_BasePoint3 = model_Frame_Info.Rotation_BasePoint;
																		double rotation_Angle3 = model_Frame_Info.Rotation_Angle;
																		transaction2 = transaction;
																		entity10.Rotate(rotation_BasePoint3, rotation_Angle3, ref transaction2);
																	}
																	else
																	{
																		Entity entity11 = entity7;
																		Point3d rotation_BasePoint4 = model_Frame_Info.Rotation_BasePoint;
																		double rotation_Angle4 = model_Frame_Info.Rotation_Angle;
																		transaction2 = transaction;
																		entity11.Rotate(rotation_BasePoint4, rotation_Angle4, ref transaction2);
																		Entity entity12 = entity7;
																		Point3d position = (entity7 as BlockReference).Position;
																		double num22 = -model_Frame_Info.Rotation_Angle;
																		transaction2 = transaction;
																		entity12.Rotate(position, num22, ref transaction2);
																	}
																}
																else if (!(entity7.GetType() == typeof(DBText)))
																{
																	if (entity7.GetType() == typeof(MText))
																	{
																		MText mtext = (MText)entity7;
																		if (this.CheckBox3.Checked)
																		{
																			if (!list4.Contains(mtext.Layer))
																			{
																				Entity entity13 = mtext;
																				Point3d rotation_BasePoint5 = model_Frame_Info.Rotation_BasePoint;
																				double rotation_Angle5 = model_Frame_Info.Rotation_Angle;
																				transaction2 = transaction;
																				entity13.Rotate(rotation_BasePoint5, rotation_Angle5, ref transaction2);
																			}
																			else
																			{
																				Entity entity14 = mtext;
																				Point3d rotation_BasePoint6 = model_Frame_Info.Rotation_BasePoint;
																				double rotation_Angle6 = model_Frame_Info.Rotation_Angle;
																				transaction2 = transaction;
																				entity14.Rotate(rotation_BasePoint6, rotation_Angle6, ref transaction2);
																				Entity entity15 = mtext;
																				Point3d location = mtext.Location;
																				double num23 = -model_Frame_Info.Rotation_Angle;
																				transaction2 = transaction;
																				entity15.Rotate(location, num23, ref transaction2);
																			}
																		}
																		else if (this.CheckBox1.Checked)
																		{
																			if (!list4.Contains(mtext.Layer) || Math.Round(mtext.Rotation, 3) != 0.0)
																			{
																				Entity entity16 = mtext;
																				Point3d rotation_BasePoint7 = model_Frame_Info.Rotation_BasePoint;
																				double rotation_Angle7 = model_Frame_Info.Rotation_Angle;
																				transaction2 = transaction;
																				entity16.Rotate(rotation_BasePoint7, rotation_Angle7, ref transaction2);
																			}
																			else
																			{
																				Entity entity17 = mtext;
																				Point3d rotation_BasePoint8 = model_Frame_Info.Rotation_BasePoint;
																				double rotation_Angle8 = model_Frame_Info.Rotation_Angle;
																				transaction2 = transaction;
																				entity17.Rotate(rotation_BasePoint8, rotation_Angle8, ref transaction2);
																				Entity entity18 = mtext;
																				Point3d location2 = mtext.Location;
																				double num24 = -model_Frame_Info.Rotation_Angle;
																				transaction2 = transaction;
																				entity18.Rotate(location2, num24, ref transaction2);
																			}
																		}
																		else
																		{
																			Entity entity19 = mtext;
																			Point3d rotation_BasePoint9 = model_Frame_Info.Rotation_BasePoint;
																			double rotation_Angle9 = model_Frame_Info.Rotation_Angle;
																			transaction2 = transaction;
																			entity19.Rotate(rotation_BasePoint9, rotation_Angle9, ref transaction2);
																		}
																		if (this.CheckBox2.Checked && SecondarySubFunction_AutoCAD.Is_MText_UpsideDown(mtext))
																		{
																			Entity entity20 = mtext;
																			Point3d location3 = mtext.Location;
																			double num25 = 3.141592653589793;
																			transaction2 = transaction;
																			entity20.Rotate(location3, num25, ref transaction2);
																		}
																	}
																	else
																	{
																		Entity entity21 = entity7;
																		Point3d rotation_BasePoint10 = model_Frame_Info.Rotation_BasePoint;
																		double rotation_Angle10 = model_Frame_Info.Rotation_Angle;
																		transaction2 = transaction;
																		entity21.Rotate(rotation_BasePoint10, rotation_Angle10, ref transaction2);
																	}
																}
																else
																{
																	DBText dbtext = (DBText)entity7;
																	if (!this.CheckBox3.Checked)
																	{
																		if (this.CheckBox1.Checked)
																		{
																			if (!list4.Contains(dbtext.Layer) || Math.Round(dbtext.Rotation, 3) != 0.0)
																			{
																				Entity entity22 = dbtext;
																				Point3d rotation_BasePoint11 = model_Frame_Info.Rotation_BasePoint;
																				double rotation_Angle11 = model_Frame_Info.Rotation_Angle;
																				transaction2 = transaction;
																				entity22.Rotate(rotation_BasePoint11, rotation_Angle11, ref transaction2);
																			}
																			else
																			{
																				Entity entity23 = dbtext;
																				Point3d rotation_BasePoint12 = model_Frame_Info.Rotation_BasePoint;
																				double rotation_Angle12 = model_Frame_Info.Rotation_Angle;
																				transaction2 = transaction;
																				entity23.Rotate(rotation_BasePoint12, rotation_Angle12, ref transaction2);
																				Entity entity24 = dbtext;
																				Point3d textBoxCenter = dbtext.GetTextBoxCenter();
																				double num26 = -model_Frame_Info.Rotation_Angle;
																				transaction2 = transaction;
																				entity24.Rotate(textBoxCenter, num26, ref transaction2);
																			}
																		}
																		else
																		{
																			Entity entity25 = dbtext;
																			Point3d rotation_BasePoint13 = model_Frame_Info.Rotation_BasePoint;
																			double rotation_Angle13 = model_Frame_Info.Rotation_Angle;
																			transaction2 = transaction;
																			entity25.Rotate(rotation_BasePoint13, rotation_Angle13, ref transaction2);
																		}
																	}
																	else if (!list4.Contains(dbtext.Layer))
																	{
																		Entity entity26 = dbtext;
																		Point3d rotation_BasePoint14 = model_Frame_Info.Rotation_BasePoint;
																		double rotation_Angle14 = model_Frame_Info.Rotation_Angle;
																		transaction2 = transaction;
																		entity26.Rotate(rotation_BasePoint14, rotation_Angle14, ref transaction2);
																	}
																	else
																	{
																		Entity entity27 = dbtext;
																		Point3d rotation_BasePoint15 = model_Frame_Info.Rotation_BasePoint;
																		double rotation_Angle15 = model_Frame_Info.Rotation_Angle;
																		transaction2 = transaction;
																		entity27.Rotate(rotation_BasePoint15, rotation_Angle15, ref transaction2);
																		Entity entity28 = dbtext;
																		Point3d textBoxCenter2 = dbtext.GetTextBoxCenter();
																		double num27 = -model_Frame_Info.Rotation_Angle;
																		transaction2 = transaction;
																		entity28.Rotate(textBoxCenter2, num27, ref transaction2);
																	}
																	if (this.CheckBox2.Checked && SecondarySubFunction_AutoCAD.Is_DBText_UpsideDown(dbtext))
																	{
																		Entity entity29 = dbtext;
																		Point3d textBoxCenter3 = dbtext.GetTextBoxCenter();
																		double num28 = 3.141592653589793;
																		transaction2 = transaction;
																		entity29.Rotate(textBoxCenter3, num28, ref transaction2);
																	}
																}
																entity7.Draw();
																list10 = polyline.Get_Vertices_Point3d(null);
															}
															if (!(polyline.Id == entity7.Id))
															{
																Entity entity30 = entity7;
																Entity entity31 = polyline;
																double num29 = 1E-06;
																double num30 = 1E-06;
																double num31 = 0.0;
																double num32 = 0.0;
																if (!SecondarySubFunction_AutoCAD.Entity_Overlap(entity30, entity31, num29, num30, ref num31, ref num32))
																{
																	entity7.Erase();
																}
																else if (entity7.GetType() == typeof(RasterImage))
																{
																	int num33 = SecondarySubFunction_AutoCAD.Entity_Overlap_V4(transaction, polyline, entity7 as RasterImage);
																	if (num33 == 1 || num33 == 3)
																	{
																		SecondarySubFunction_AutoCAD.Clip_Raster_Image_by_Polyline(transaction, entity7 as RasterImage, polyline, false);
																		SecondarySubFunction_AutoCAD.Set_Draw_Order(transaction, entity7, 2, null);
																	}
																}
																else
																{
																	Entity entity32 = polyline;
																	Entity entity33 = entity7;
																	double num34 = 1E-08;
																	double num35 = 1E-08;
																	num32 = 0.0;
																	num31 = 0.0;
																	if (SecondarySubFunction_AutoCAD.Entity_Overlap_V3(entity32, entity33, num34, num35, ref num32, ref num31, list10))
																	{
																		if (!entity7.GetType().IsSubclassOf(typeof(Curve)))
																		{
																			if (!(entity7.GetType() == typeof(Hatch)))
																			{
																				if (entity7.GetType() == typeof(Face))
																				{
																					Polyline3d polyline3d2 = SecondarySubFunction_AutoCAD.Face3D_To_Polyline3D(transaction, entity7 as Face, blockTableRecord);
																					if (polyline3d2 != null)
																					{
																						Entity entity34 = polyline;
																						Curve[] array5 = new Curve[] { polyline3d2 };
																						xTrimMode xTrimMode = xTrimMode.KeepInside;
																						transaction2 = transaction;
																						entity34.Trim3D(ref array5, xTrimMode, ref transaction2, ref blockTableRecord, 0);
																						polyline3d2.Erase();
																					}
																					entity7.Erase();
																				}
																				else if (entity7.GetType() == typeof(BlockReference) && (blockReference == null || !(entity7.Id == blockReference.Id)))
																				{
																					SecondarySubFunction_AutoCAD.Clip_Block_Ref_by_Polyline(transaction, entity7 as BlockReference, polyline);
																				}
																			}
																			else
																			{
																				Entity entity35 = polyline;
																				Hatch hatch = entity7 as Hatch;
																				xTrimMode xTrimMode2 = xTrimMode.KeepInside;
																				transaction2 = transaction;
																				Hatch[] array6 = entity35.Trim(ref hatch, xTrimMode2, ref transaction2, ref blockTableRecord, 0);
																				entity7.Erase();
																				if (array6 != null && array6.Length > 0)
																				{
																					int num36 = array6.Length - 1;
																					for (int k = 0; k <= num36; k++)
																					{
																						SecondarySubFunction_AutoCAD.Set_Draw_Order(transaction, array6[k], 2, null);
																					}
																				}
																			}
																		}
																		else
																		{
																			Curve curve = polyline;
																			Curve curve2 = (Curve)entity7;
																			Plane plane = null;
																			if (SecondarySubFunction_AutoCAD.Is_CurveObjects_CoPlanar(curve, curve2, ref plane))
																			{
																				Entity entity36 = polyline;
																				Curve[] array5 = new Curve[] { entity7 as Curve };
																				xTrimMode xTrimMode3 = xTrimMode.KeepInside;
																				transaction2 = transaction;
																				entity36.Trim(ref array5, xTrimMode3, ref transaction2, ref blockTableRecord, 0);
																			}
																			else
																			{
																				Entity entity37 = polyline;
																				Curve[] array5 = new Curve[] { entity7 as Curve };
																				xTrimMode xTrimMode4 = xTrimMode.KeepInside;
																				transaction2 = transaction;
																				entity37.Trim3D(ref array5, xTrimMode4, ref transaction2, ref blockTableRecord, 0);
																			}
																			entity7.Erase();
																		}
																	}
																}
															}
															else
															{
																point3d = polyline.Bounds.Value.MaxPoint;
																NTCL.ThisDrawing.Application.ZoomWindow(polyline);
															}
														}
													}
													finally
													{
														IEnumerator enumerator9;
														if (enumerator9 is IDisposable)
														{
															(enumerator9 as IDisposable).Dispose();
														}
													}
													if (CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j % 2 == 0 || CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j == CS$<>8__locals2.$VB$Local_FrameInfo_List.Count - 1)
													{
														this.Refresh();
													}
												}
												CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_j + 1;
											}
											unchecked
											{
												point3d = new Point3d(point3d.X + Math.Max(3.0 * num2, 150.0), point3d.Y, 0.0);
												point3d5 = new Point3d(point3d.X, point3d.Y + Math.Max(3.0 * num2, 150.0), 0.0);
											}
										}
									}
								}
								finally
								{
									IEnumerator enumerator;
									if (enumerator is IDisposable)
									{
										(enumerator as IDisposable).Dispose();
									}
								}
								transaction.Commit();
								NTCL.ThisDrawing.Application.ZoomWindow(point3d2, point3d5);
							}
						}
					}
					this.ProgressBar1.Value = this.ProgressBar1.Maximum;
					if (flag)
					{
						double num37;
						double num38;
						try
						{
							if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_5<string>(-745564145), false) == 0)
							{
								num37 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
								num38 = 1.0 / SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 1000.0);
							}
							else
							{
								num37 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
								num38 = 1.0 / (SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 100.0) * 12.0);
							}
						}
						catch (Exception ex5)
						{
							if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_2<string>(482978435), false) == 0)
							{
								num38 = 0.001;
							}
							else
							{
								num38 = 0.0008333333333333334;
							}
						}
						Vector3d vector3d2 = new Vector3d(Conversions.ToDouble(this.ComboBox12.Text), Conversions.ToDouble(this.ComboBox13.Text), 0.0);
						MediaBounds mediaBounds = this.SinglePaperBoundListDic[this.ComboBox04.Text];
						double num39 = mediaBounds.UpperRightPrintableArea.X - mediaBounds.LowerLeftPrintableArea.X;
						double num40 = mediaBounds.UpperRightPrintableArea.Y - mediaBounds.LowerLeftPrintableArea.Y;
						using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
						{
							using (Transaction transaction3 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
							{
								NTCL_CAD00810.insert_Title_Block_for_Frames(transaction3, list, text, vector3d2, num39, num40, num37, num38, blockTableRecord, this.strLAFrameLayer);
								transaction3.Commit();
							}
						}
					}
				}
			}
			catch (Exception ex6)
			{
			}
			finally
			{
				using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
				{
					using (Transaction transaction4 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
					{
						DBObjectCollection dbobjectCollection3;
						if (dbobjectCollection3 != null)
						{
							try
							{
								foreach (object obj7 in dbobjectCollection3)
								{
									Entity entity38 = (Entity)obj7;
									if (entity38 != null && !entity38.IsErased)
									{
										entity38 = (Entity)transaction4.GetObject(entity38.Id, 1);
										entity38.Erase();
									}
								}
							}
							finally
							{
								IEnumerator enumerator10;
								if (enumerator10 is IDisposable)
								{
									(enumerator10 as IDisposable).Dispose();
								}
							}
						}
						transaction4.Commit();
					}
				}
				base.Show();
			}
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0002CF0C File Offset: 0x0002B10C
		private static bool insert_Title_Block_for_Frames(Transaction m_trans, List<Polyline> framePlineCol, string strTitleBlockname, Vector3d OffsetVectorinPaperUnit, double paperWidth, double paperHeight, double dblModelScale, double dblprintScale, BlockTableRecord destBTR, string strFrameLayer)
		{
			bool flag;
			try
			{
				if (framePlineCol != null && framePlineCol.Count >= 1)
				{
					Vector3d vector3d = OffsetVectorinPaperUnit * (dblModelScale / dblprintScale);
					try
					{
						foreach (Polyline polyline in framePlineCol)
						{
							Point3d point3d;
							Point3d point3d2;
							polyline.GetBoundingBox(ref point3d, ref point3d2);
							Point3d point3d3 = point3d + (point3d2 - point3d) / 2.0;
							BlockReference blockReference;
							if (Operators.CompareString(Strings.Mid(destBTR.Name, 1, 6), <Module>.smethod_5<string>(-1797968822), false) != 0)
							{
								blockReference = PaperSpace.InsertBlock(default(Point3d), strTitleBlockname, 1.0, 1.0, 1.0, 0.0, ref m_trans, ref destBTR);
							}
							else
							{
								blockReference = ModelSpace.InsertBlock(default(Point3d), strTitleBlockname, 1.0, 1.0, 1.0, 0.0, ref m_trans, ref destBTR);
							}
							Point3d point3d4;
							Point3d point3d5;
							blockReference.GetBoundingBox(ref point3d4, ref point3d5);
							double num = Math.Pow(paperWidth * paperWidth + paperHeight * paperHeight, 0.5) / point3d4.DistanceTo(point3d5);
							blockReference.Scale(m_trans, num * (dblModelScale / dblprintScale), blockReference.Position);
							blockReference.GetBoundingBox(ref point3d4, ref point3d5);
							Vector3d vector3d2 = point3d3 - vector3d - point3d4;
							blockReference.Move(point3d4, point3d4 + vector3d2, null);
							Entity entity = blockReference;
							Transaction transaction = null;
							SecondarySubFunction_AutoCAD.Set_Layer(ref entity, strFrameLayer, ref transaction);
							blockReference = (BlockReference)entity;
						}
					}
					finally
					{
						List<Polyline>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					flag = true;
				}
				else
				{
					flag = false;
				}
			}
			catch (Exception ex)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0002D10C File Offset: 0x0002B30C
		private static DBObjectCollection insert_Title_Block_at_Viewport(Transaction m_trans, List<Viewport> VPCol, string strTitleBlockname, double paperWidth, double paperHeight, ObjectId destBTRid, string strTitleBlockLayer, double TopGap = 0.0, double BottomGap = 0.0, double LeftGap = 0.0, double RightGap = 0.0)
		{
			DBObjectCollection dbobjectCollection2;
			try
			{
				if (VPCol != null && VPCol.Count >= 1)
				{
					DBObjectCollection dbobjectCollection = new DBObjectCollection();
					try
					{
						foreach (Viewport viewport in VPCol)
						{
							Point3d point3d;
							Point3d point3d2;
							viewport.GetBoundingBox(ref point3d, ref point3d2);
							point3d = new Point3d(point3d.X - LeftGap, point3d.Y - BottomGap, 0.0);
							point3d2 = new Point3d(point3d2.X + RightGap, point3d2.Y + TopGap, 0.0);
							Point3d point3d3 = point3d + (point3d2 - point3d) / 2.0;
							BlockTableRecord blockTableRecord = (BlockTableRecord)m_trans.GetObject(destBTRid, 1);
							BlockReference blockReference;
							if (Operators.CompareString(Strings.Mid(blockTableRecord.Name, 1, 6), <Module>.smethod_3<string>(647194481), false) == 0)
							{
								blockReference = ModelSpace.InsertBlock(default(Point3d), strTitleBlockname, 1.0, 1.0, 1.0, 0.0, ref m_trans, ref blockTableRecord);
							}
							else
							{
								blockReference = PaperSpace.InsertBlock(default(Point3d), strTitleBlockname, 1.0, 1.0, 1.0, 0.0, ref m_trans, ref blockTableRecord);
							}
							if (blockReference != null)
							{
								Point3d point3d4;
								Point3d point3d5;
								blockReference.GetBoundingBox(ref point3d4, ref point3d5);
								double num = Math.Pow(paperWidth * paperWidth + paperHeight * paperHeight, 0.5) / point3d4.DistanceTo(point3d5);
								blockReference.Scale(m_trans, num, blockReference.Position);
								blockReference.GetBoundingBox(ref point3d4, ref point3d5);
								Vector3d vector3d = point3d3 - (point3d4 + (point3d5 - point3d4) * 0.5);
								blockReference.Move(point3d4, point3d4 + vector3d, null);
								Entity entity = blockReference;
								Transaction transaction = null;
								SecondarySubFunction_AutoCAD.Set_Layer(ref entity, strTitleBlockLayer, ref transaction);
								blockReference = (BlockReference)entity;
								dbobjectCollection.Add(blockReference);
							}
						}
					}
					finally
					{
						List<Viewport>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					dbobjectCollection2 = dbobjectCollection;
				}
				else
				{
					dbobjectCollection2 = null;
				}
			}
			catch (Exception ex)
			{
				dbobjectCollection2 = null;
			}
			return dbobjectCollection2;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0002D380 File Offset: 0x0002B580
		private static List<Entity> Civil3D_Objects_Explode_to_nonBlock_object(Entity mCV3DEnt, ref HashSet<ObjectId> blockDefColID)
		{
			List<Entity> list;
			if (mCV3DEnt == null)
			{
				list = null;
			}
			else
			{
				DBObjectCollection dbobjectCollection = null;
				List<Entity> list2 = new List<Entity>();
				try
				{
					dbobjectCollection = new DBObjectCollection();
					mCV3DEnt.Explode(dbobjectCollection);
					if (dbobjectCollection != null && dbobjectCollection.Count >= 1)
					{
						if (blockDefColID == null)
						{
							blockDefColID = new HashSet<ObjectId>();
						}
						try
						{
							foreach (object obj in dbobjectCollection)
							{
								Entity entity = (Entity)obj;
								if (!(entity.GetType() == typeof(BlockReference)))
								{
									list2.Add(entity);
								}
								else
								{
									List<Entity> list3 = NTCL_CAD00810.Civil3D_Objects_Explode_to_nonBlock_object(entity, ref blockDefColID);
									blockDefColID.Add((entity as BlockReference).BlockTableRecord);
									if (list3 != null && list3.Count > 0)
									{
										list2.AddRange(list3);
									}
									entity.Dispose();
								}
							}
						}
						finally
						{
							IEnumerator enumerator;
							if (enumerator is IDisposable)
							{
								(enumerator as IDisposable).Dispose();
							}
						}
						list = list2;
					}
					else
					{
						list = null;
					}
				}
				catch (Exception ex)
				{
					list = null;
				}
				finally
				{
					if (dbobjectCollection != null)
					{
						dbobjectCollection.Dispose();
					}
				}
			}
			return list;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0002D4BC File Offset: 0x0002B6BC
		private void Button2_Click(object sender, EventArgs e)
		{
			try
			{
				if (SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					SecondarySubFunction_AutoCAD.oCadDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					base.Hide();
					double[] array = new double[4];
					double num;
					double num2;
					double num3;
					try
					{
						if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_3<string>(1643160128), false) == 0)
						{
							num = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
							num2 = 1.0 / SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 1000.0);
							num3 = 1.0;
						}
						else
						{
							num = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
							num2 = 1.0 / (SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 100.0) * 12.0);
							num3 = 25.4;
						}
					}
					catch (Exception ex)
					{
						if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_2<string>(482978435), false) != 0)
						{
							num2 = 0.0008333333333333334;
						}
						else
						{
							num2 = 0.001;
						}
					}
					try
					{
						Conversions.ToDouble(this.ComboBox5.Text);
					}
					catch (Exception ex2)
					{
					}
					double num4;
					if (this.RadioButton1.Checked || this.TemplateFullPath == null)
					{
						MediaBounds mediaBounds = this.SinglePaperBoundListDic[this.ComboBox04.Text];
						double x = mediaBounds.PageSize.X;
						double y = mediaBounds.PageSize.Y;
						array[0] = Conversions.ToDouble(this.TextBox_Gap_Top.Text) * num3;
						array[1] = Conversions.ToDouble(this.TextBox_Gap_Bottom.Text) * num3;
						array[2] = Conversions.ToDouble(this.TextBox_Gap_Left.Text) * num3;
						array[3] = Conversions.ToDouble(this.TextBox_Gap_Right.Text) * num3;
						num4 = y - array[0] - array[1];
						if (this.TemplateFullPath == null)
						{
							this.RadioButton1.Checked = true;
						}
					}
					else if (this.TemplateFullPath != null)
					{
						Document thisDwg = SecondarySubFunction_AutoCAD.ThisDwg;
						string templateFullPath = this.TemplateFullPath;
						string text = this.ComboBox01.Text;
						string text2 = "";
						List<double> list = SecondarySubFunction_AutoCAD.Get_Viewport_Info_From_Template_Drawing(thisDwg, templateFullPath, text, ref text2);
						if (list == null)
						{
							string[] array2 = new string[]
							{
								string.Format(<Module>.smethod_6<string>(-1835452912), this.ComboBox01.Text, <Module>.smethod_4<string>(1695926836)),
								string.Format(<Module>.smethod_2<string>(1162442991), this.ComboBox01.Text, <Module>.smethod_3<string>(49797539)),
								string.Format(<Module>.smethod_3<string>(-1686711167), this.ComboBox01.Text, <Module>.smethod_4<string>(1695926836)),
								string.Format(<Module>.smethod_2<string>(-2063524515), this.ComboBox01.Text, <Module>.smethod_4<string>(1695926836)),
								string.Format(<Module>.smethod_6<string>(-1859788357), this.ComboBox01.Text, <Module>.smethod_5<string>(1018278720)),
								string.Format(<Module>.smethod_6<string>(-349936941), this.ComboBox01.Text, <Module>.smethod_3<string>(49797539)),
								string.Format(<Module>.smethod_6<string>(427434425), this.ComboBox01.Text, <Module>.smethod_6<string>(1791273171))
							};
							this.ComboBox01.BackColor = Color.LightSalmon;
							System.Windows.MessageBox.Show(array2[this.LanguageIDNumber], <Module>.smethod_2<string>(1882226435), MessageBoxButton.OK, MessageBoxImage.Exclamation);
							return;
						}
						double num5 = list[0];
						num4 = list[1];
						num2 = list[2] * num;
						this.ComboBox02.Text = Conversions.ToString(1.0 / num2);
					}
					double num6 = Conversions.ToDouble(this.ComboBox16.Text);
					double num7 = Conversions.ToDouble(this.ComboBox17.Text);
					if (num6 <= 0.0 && num7 <= 0.0)
					{
						num6 = num4 / num3 / 2.0 * num / num2;
						num7 = num4 / num3 / 2.0 * num / num2;
					}
					string text3 = <Module>.smethod_2<string>(-79973664) + this.ComboBox16.Text + <Module>.smethod_4<string>(-157816066) + this.ComboBox17.Text;
					double num8;
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							ObjectId objectId = SecondarySubFunction_AutoCAD.Create_Mline_Style(transaction, text3, SecondarySubFunction_AutoCAD.ThisDwg.Database, num6, num7);
							if (objectId != ObjectId.Null)
							{
								SecondarySubFunction_AutoCAD.Set_Current_Mline_Style(transaction, text3, SecondarySubFunction_AutoCAD.ThisDwg.Database);
								num8 = 1.0;
							}
							else
							{
								objectId = SecondarySubFunction_AutoCAD.ThisDwg.Database.CmlstyleID;
								num8 = SecondarySubFunction_AutoCAD.Get_MLine_Style_Width(transaction, objectId);
							}
							transaction.Commit();
						}
					}
					string text4 = Conversions.ToString(num6 + num7);
					if (text4 == null || text4.Length < 1 || Operators.CompareString(text4, <Module>.smethod_4<string>(-1856885552), false) == 0)
					{
						text4 = <Module>.smethod_5<string>(-709147794);
						this.ComboBox2.Text = <Module>.smethod_2<string>(1276572832);
					}
					double num9 = Conversions.ToDouble(text4) / num8;
					string text5;
					try
					{
						text5 = Conversions.ToString(num9);
					}
					catch (Exception ex3)
					{
						text5 = <Module>.smethod_5<string>(-709147794);
					}
					SecondarySubFunction_AutoCAD.AcadApp.ActiveDocument.SendCommand(<Module>.smethod_5<string>(289549732) + text5 + <Module>.smethod_6<string>(-412967428));
				}
			}
			catch (Exception ex4)
			{
			}
			finally
			{
				base.Show();
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0002DB88 File Offset: 0x0002BD88
		private void Button5_Click(object sender, EventArgs e)
		{
			try
			{
				if (SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					SecondarySubFunction_AutoCAD.oCadDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					base.Hide();
					object obj = NewLateBinding.LateGet(sender, null, <Module>.smethod_5<string>(527575357), new object[0], null, null, null);
					if (!Operators.ConditionalCompareObjectEqual(obj, this.Button5.Name, false))
					{
						if (Operators.ConditionalCompareObjectEqual(obj, this.Button6.Name, false))
						{
							SecondarySubFunction_AutoCAD.AcadApp.ActiveDocument.SendCommand(<Module>.smethod_3<string>(-1361008072));
						}
					}
					else
					{
						SecondarySubFunction_AutoCAD.AcadApp.ActiveDocument.SendCommand(<Module>.smethod_2<string>(-794121593));
					}
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				base.Show();
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0002DC7C File Offset: 0x0002BE7C
		private void TabControl_Lang_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				string text = this.current_LanguageCode;
				string name = this.TabControl_Lang.SelectedTab.Name;
				string name2 = this.TabControl_Lang.SelectedTab.Name;
				uint num = <9600ddcc-cce2-4490-942d-415f3418490d><PrivateImplementationDetails>.ComputeStringHash(name2);
				if (num <= 390349390U)
				{
					if (num != 356794152U)
					{
						if (num != 373571771U)
						{
							if (num == 390349390U)
							{
								if (Operators.CompareString(name2, <Module>.smethod_3<string>(-115626479), false) == 0)
								{
									this.current_LanguageCode = <Module>.smethod_4<string>(-65574699);
									this.current_Language = <Module>.smethod_6<string>(979590512);
								}
							}
						}
						else if (Operators.CompareString(name2, <Module>.smethod_6<string>(901596253), false) == 0)
						{
							this.current_LanguageCode = <Module>.smethod_3<string>(1663739892);
							this.current_Language = <Module>.smethod_4<string>(1422959089);
						}
					}
					else if (Operators.CompareString(name2, <Module>.smethod_6<string>(-2000813103), false) == 0)
					{
						this.current_LanguageCode = <Module>.smethod_4<string>(-2031509783);
						this.current_Language = <Module>.smethod_4<string>(-1760654022);
					}
				}
				else if (num > 440682247U)
				{
					if (num == 457459866U)
					{
						if (Operators.CompareString(name2, <Module>.smethod_5<string>(-486276742), false) == 0)
						{
							this.current_LanguageCode = <Module>.smethod_5<string>(-53251508);
							this.current_Language = <Module>.smethod_3<string>(472342282);
						}
					}
					else if (num == 474237485U)
					{
						if (Operators.CompareString(name2, <Module>.smethod_5<string>(-640587546), false) == 0)
						{
							this.current_LanguageCode = <Module>.smethod_3<string>(1852303512);
							this.current_Language = <Module>.smethod_3<string>(-1549571692);
						}
					}
				}
				else if (num == 407127009U)
				{
					if (Operators.CompareString(name2, <Module>.smethod_2<string>(1715315368), false) == 0)
					{
						this.current_LanguageCode = <Module>.smethod_5<string>(163210863);
						this.current_Language = <Module>.smethod_5<string>(538156000);
					}
				}
				else if (num == 440682247U)
				{
					if (Operators.CompareString(name2, <Module>.smethod_4<string>(-1792575326), false) == 0)
					{
						this.current_LanguageCode = "";
						this.current_Language = <Module>.smethod_5<string>(1059068017);
					}
				}
				if (Operators.CompareString(text, this.current_LanguageCode, false) != 0)
				{
					try
					{
						this.Save_Last_Match(false, true);
						this.LanguageIDNumber = this.LanguageCodeArray.IndexOf(this.current_LanguageCode);
						if (this.LanguageIDNumber < 0)
						{
							this.LanguageIDNumber = 0;
						}
						string[] array = new string[]
						{
							<Module>.smethod_2<string>(1231809737),
							<Module>.smethod_4<string>(-761492019),
							<Module>.smethod_2<string>(63204035),
							<Module>.smethod_2<string>(748304106),
							<Module>.smethod_4<string>(-829792408),
							<Module>.smethod_4<string>(-1449662822),
							<Module>.smethod_6<string>(1717058486)
						};
						string[] array2 = new string[]
						{
							<Module>.smethod_6<string>(788686526),
							<Module>.smethod_3<string>(-1045594859),
							<Module>.smethod_4<string>(-125660953),
							<Module>.smethod_2<string>(88998994),
							<Module>.smethod_4<string>(923494992),
							<Module>.smethod_3<string>(-1262443022),
							<Module>.smethod_3<string>(-1413293918)
						};
						try
						{
							base.Deactivate -= this.NTCL_Form_Deactivate;
							base.Visible = false;
							if (Information.IsNothing(NTCL_CAD00810_Cmd.CustomCAD00810PreLoad) || NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.IsDisposed)
							{
								NTCL_CAD00810_Cmd.CustomCAD00810PreLoad = new NTCL_WelcomeForm();
								NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.ShowLabel1 = true;
								NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.strLabel1 = array[this.LanguageIDNumber];
								NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.StartPosition = FormStartPosition.CenterScreen;
								NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.BackgroundImage = Resources.CAD0081P_LAMaker_500px;
								Autodesk.AutoCAD.ApplicationServices.Application.ShowModelessDialog(NTCL_CAD00810_Cmd.CustomCAD00810PreLoad);
								NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.Label1.Update();
							}
							else
							{
								NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.ShowLabel1 = true;
								NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.strLabel1 = array2[this.LanguageIDNumber];
								NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.StartPosition = FormStartPosition.CenterScreen;
								NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.BackgroundImage = Resources.CAD0081P_LAMaker_500px;
								NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.StartPosition = FormStartPosition.CenterScreen;
								NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.Visible = true;
							}
						}
						catch (Exception ex)
						{
						}
						Thread.CurrentThread.CurrentUICulture = new CultureInfo(this.current_LanguageCode);
						base.Visible = false;
						base.Controls.Clear();
						this.Form_Load_Finished = false;
						this.InitializeComponent();
						this.Load_intermediate_TempFile = true;
						this.NTCL_Form_Load(this, new EventArgs());
						this.Load_intermediate_TempFile = false;
						if (NTCL_CAD00810_Cmd.CustomCAD00810PreLoad != null && !NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.IsDisposed)
						{
							NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.Visible = false;
							NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.Close();
							NTCL_CAD00810_Cmd.CustomCAD00810PreLoad.Dispose();
						}
						base.Visible = true;
						base.Deactivate += this.NTCL_Form_Deactivate;
						this.TabControl_Lang.SelectedIndexChanged -= this.TabControl_Lang_SelectedIndexChanged;
						this.TabControl_Lang.SelectedTab = this.TabControl_Lang.TabPages[name];
						this.TabControl_Lang.SelectedIndexChanged += this.TabControl_Lang_SelectedIndexChanged;
						this.Form_ExtendedStatus = false;
					}
					catch (Exception ex2)
					{
					}
					finally
					{
						Thread.CurrentThread.CurrentUICulture = new CultureInfo(SecondarySubFunction_NonCAD.NTCL_CurrentAutoCADCultureName);
					}
				}
			}
			catch (Exception ex3)
			{
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0002E224 File Offset: 0x0002C424
		private void TabControl_Lang_DrawItem(object sender, DrawItemEventArgs e)
		{
			try
			{
				TabControl tabControl = sender as TabControl;
				TabPage tabPage = tabControl.TabPages[e.Index];
				if (e.State == DrawItemState.Selected)
				{
					e.Graphics.FillRectangle(new SolidBrush(Color.SteelBlue), e.Bounds);
					Rectangle rectangle = e.Bounds;
					int num = ((e.State == DrawItemState.Selected) ? (-2) : 1);
					rectangle.Offset(1, num);
					TextRenderer.DrawText(e.Graphics, tabPage.Text, e.Font, rectangle, Color.White);
				}
				else
				{
					e.Graphics.FillRectangle(new SolidBrush(tabPage.BackColor), e.Bounds);
					Rectangle rectangle = e.Bounds;
					int num = ((e.State == DrawItemState.Selected) ? (-2) : 1);
					rectangle.Offset(1, num);
					TextRenderer.DrawText(e.Graphics, tabPage.Text, e.Font, rectangle, Color.LightGray);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0002E328 File Offset: 0x0002C528
		private void Button55_Click(object sender, EventArgs e)
		{
			try
			{
				string[] array = new string[]
				{
					<Module>.smethod_2<string>(1662855167),
					<Module>.smethod_2<string>(1208397394),
					<Module>.smethod_6<string>(-242015138),
					<Module>.smethod_5<string>(1341853917),
					<Module>.smethod_3<string>(-1785276217),
					<Module>.smethod_5<string>(-1223550638),
					<Module>.smethod_3<string>(-1945555294)
				};
				string[] array2 = new string[]
				{
					<Module>.smethod_4<string>(-1844915063),
					<Module>.smethod_2<string>(-1713116861),
					<Module>.smethod_5<string>(1279702350),
					<Module>.smethod_5<string>(1524036164),
					<Module>.smethod_2<string>(1498326716),
					<Module>.smethod_3<string>(-12778189),
					<Module>.smethod_4<string>(993673558)
				};
				if (this.Form_ExtendedStatus)
				{
					try
					{
						this.Form_ExtendedStatus = false;
						this.Button55.Text = <Module>.smethod_4<string>(-1335358654);
						this.ToolTip1.SetToolTip(this.Button55, array[this.LanguageIDNumber]);
						this.TabControl1.Visible = false;
						this.TextBox1.Visible = false;
						this.ProgressBar1.Visible = false;
						this.AutoSize = true;
						base.SetAutoSizeMode(AutoSizeMode.GrowAndShrink);
						goto IL_1BF;
					}
					catch (Exception ex)
					{
						goto IL_1BF;
					}
				}
				try
				{
					this.Form_ExtendedStatus = true;
					this.Button55.Text = <Module>.smethod_6<string>(1883627027);
					this.ToolTip1.SetToolTip(this.Button55, array2[this.LanguageIDNumber]);
					this.TabControl1.Visible = true;
					this.TextBox1.Visible = true;
					this.ProgressBar1.Visible = true;
					this.AutoSize = true;
					base.SetAutoSizeMode(AutoSizeMode.GrowAndShrink);
				}
				catch (Exception ex2)
				{
				}
				IL_1BF:;
			}
			catch (Exception ex3)
			{
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0002E550 File Offset: 0x0002C750
		private void Button33_Click(object sender, EventArgs e)
		{
			base.TopMost = false;
			NTCL_LicForm ntcl_LicForm;
			try
			{
				Thread.CurrentThread.CurrentUICulture = new CultureInfo(this.current_LanguageCode);
				ntcl_LicForm = new NTCL_LicForm();
				ntcl_LicForm.current_Language = this.current_Language;
				ntcl_LicForm.current_LanguageCode = this.current_LanguageCode;
				if (Operators.CompareString(SecondarySubFunction_NonCAD.NTCL_CurrentAutoCADCultureName, Thread.CurrentThread.CurrentUICulture.Name, false) != 0)
				{
					Thread.CurrentThread.CurrentUICulture = new CultureInfo(SecondarySubFunction_NonCAD.NTCL_CurrentAutoCADCultureName);
				}
				ntcl_LicForm.AutodeskAppID = <Module>.smethod_6<string>(-881537157);
				ntcl_LicForm.LicenseTypeConst = this.myLicenseTypeConst;
				ntcl_LicForm.strPublicKey = <Module>.smethod_6<string>(-378051960);
				ntcl_LicForm.strAppCode = this.Form_strAppCode;
				ntcl_LicForm.strProductName = this.Form_BaseCaption;
				ntcl_LicForm.strVerifyResult = this.Form_verifyResult;
				ntcl_LicForm.TrialExpiryDate_FormLoad = SecondarySubFunction_NonCAD.NTCL_Trial_Expiry_Date;
				Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(ntcl_LicForm);
				if (Operators.CompareString(ntcl_LicForm.strLicenseStatus, "", false) != 0)
				{
					this.Text = ntcl_LicForm.strLicenseStatus + <Module>.smethod_6<string>(-110362065) + this.Form_BaseCaption;
				}
			}
			catch (Exception ex)
			{
			}
			if (!SecondarySubFunction_NonCAD.NTCL_is_License_ONLINE)
			{
				try
				{
					string domain_Name = SecondarySubFunction_NonCAD.Get_Domain_Name();
					if (Operators.CompareString(domain_Name, "", false) != 0)
					{
						this.Form_verifyResult = SecondarySubFunction_AutoCAD.Get_License_Verify_Result_FormLevel_3(<Module>.smethod_5<string>(-1024178083), this.Form_strAppCode, <Module>.smethod_2<string>(-1450173806), ref SecondarySubFunction_NonCAD.NTCL_Current_LicenseText, ref SecondarySubFunction_NonCAD.NTCL_Trial_Expiry_Date, ref SecondarySubFunction_NonCAD.NTCL_Paid_Expiry_Date, domain_Name, 8, 7);
					}
					else
					{
						this.Form_verifyResult = SecondarySubFunction_AutoCAD.Get_License_Verify_Result_FormLevel_3(<Module>.smethod_4<string>(-584989611), this.Form_strAppCode, <Module>.smethod_3<string>(-176478805), ref SecondarySubFunction_NonCAD.NTCL_Current_LicenseText, ref SecondarySubFunction_NonCAD.NTCL_Trial_Expiry_Date, ref SecondarySubFunction_NonCAD.NTCL_Paid_Expiry_Date, <Module>.smethod_3<string>(-233047891), 8, 7);
					}
				}
				catch (Exception ex2)
				{
				}
				finally
				{
					if (ntcl_LicForm != null && !ntcl_LicForm.IsDisposed)
					{
						ntcl_LicForm.Dispose();
					}
				}
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0002E784 File Offset: 0x0002C984
		private void Combobox04_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.Form_Load_Finished)
			{
				double[] array = new double[4];
				double num;
				double num2;
				double num3;
				try
				{
					if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_3<string>(1643160128), false) != 0)
					{
						num = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
						num2 = 1.0 / (SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 100.0) * 12.0);
						num3 = 25.4;
					}
					else
					{
						num = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
						num2 = 1.0 / SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 1000.0);
						num3 = 1.0;
					}
				}
				catch (Exception ex)
				{
					if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_4<string>(1274621631), false) != 0)
					{
						num2 = 0.0008333333333333334;
					}
					else
					{
						num2 = 0.001;
					}
				}
				try
				{
					ComboBox comboBox = sender as ComboBox;
					if (this.SinglePaperBoundListDic != null && this.SinglePaperBoundListDic.ContainsKey(comboBox.Text))
					{
						MediaBounds mediaBounds = this.SinglePaperBoundListDic[comboBox.Text];
						array[0] = Conversions.ToDouble(this.TextBox_Gap_Top.Text) * num3;
						array[1] = Conversions.ToDouble(this.TextBox_Gap_Bottom.Text) * num3;
						array[2] = Conversions.ToDouble(this.TextBox_Gap_Left.Text) * num3;
						array[3] = Conversions.ToDouble(this.TextBox_Gap_Right.Text) * num3;
						double num4 = mediaBounds.PageSize.X - array[2] - array[3];
						double num5 = mediaBounds.PageSize.Y - array[0] - array[1];
						if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_3<string>(1643160128), false) != 0)
						{
							this.ComboBox16.Text = Strings.Format(num5 * 0.5 / 25.4 * num / num2, <Module>.smethod_5<string>(1245422226));
							this.ComboBox17.Text = Strings.Format(num5 * 0.5 / 25.4 * num / num2, <Module>.smethod_6<string>(-31763631));
							this.ComboBox33.Text = Strings.Format(num5 * 0.5 / 25.4 * num / num2, <Module>.smethod_2<string>(-59814220));
							this.ComboBox34.Text = Strings.Format(num5 * 0.5 / 25.4 * num / num2, <Module>.smethod_2<string>(-59814220));
						}
						else
						{
							this.ComboBox16.Text = Strings.Format(num5 * 0.5 * num / num2, <Module>.smethod_3<string>(-182485447));
							this.ComboBox17.Text = Strings.Format(num5 * 0.5 * num / num2, <Module>.smethod_2<string>(-59814220));
							this.ComboBox33.Text = Strings.Format(num5 * 0.5 * num / num2, <Module>.smethod_3<string>(-182485447));
							this.ComboBox34.Text = Strings.Format(num5 * 0.5 * num / num2, <Module>.smethod_2<string>(-59814220));
						}
						if (mediaBounds.PageSize.X > mediaBounds.PageSize.Y)
						{
							this.ComboBox06.SelectedIndex = 1;
						}
						else
						{
							this.ComboBox06.SelectedIndex = 0;
						}
					}
				}
				catch (Exception ex2)
				{
				}
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0002EBB4 File Offset: 0x0002CDB4
		private void Combobox02_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.Form_Load_Finished)
				{
					this.Combobox04_SelectedIndexChanged(this.ComboBox04, new EventArgs());
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0002EC00 File Offset: 0x0002CE00
		private void Combobox04_SelectedValueChanged(object sender, EventArgs e)
		{
			try
			{
				this.ToolTip1.SetToolTip(this.ComboBox04, this.ComboBox04.Text);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0002EC4C File Offset: 0x0002CE4C
		private void Combobox5_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.Form_Load_Finished)
				{
					this.ComboBox5_2.Text = this.ComboBox5.Text;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0002EC98 File Offset: 0x0002CE98
		private void Combobox5_2_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.Form_Load_Finished)
				{
					this.ComboBox5.Text = this.ComboBox5_2.Text;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0002ECE4 File Offset: 0x0002CEE4
		private void CheckBox7_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.CheckBox7.Checked)
				{
					this.ComboBox6.Enabled = true;
					this.ComboBox19.Enabled = true;
				}
				else
				{
					this.ComboBox6.Enabled = false;
					this.ComboBox19.Enabled = true;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0002ED54 File Offset: 0x0002CF54
		private void Button13_Click(object sender, EventArgs e, string preTemplatePath = "")
		{
			bool form_Load_Finished = this.Form_Load_Finished;
			try
			{
				SecondarySubFunction_AutoCAD.ThisDwg = SecondarySubFunction_AutoCAD.Get_ActiveDocument(false, <Module>.smethod_4<string>(2014898362));
				if (SecondarySubFunction_AutoCAD.ThisDwg != null)
				{
					CommonOpenFileDialog commonOpenFileDialog = new CommonOpenFileDialog();
					this.Form_Load_Finished = false;
					Button button = sender as Button;
					string text;
					string text2;
					if (Directory.Exists(this.AdvancedOptions.lastDWGReadFolder))
					{
						text = this.AdvancedOptions.lastDWGReadFolder;
					}
					else if (SecondarySubFunction_NonCAD.Init_User_NTCL_Document_Folder(ref text2))
					{
						text = text2;
					}
					else
					{
						string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
						text = directoryName;
					}
					string text3;
					if (Operators.CompareString(button.Name, this.Button13.Name, false) != 0 || Operators.CompareString(preTemplatePath, "", false) != 0)
					{
						text3 = preTemplatePath;
					}
					else
					{
						string[] array = new string[]
						{
							<Module>.smethod_3<string>(-201341809),
							<Module>.smethod_4<string>(1719867814),
							<Module>.smethod_6<string>(-554596349),
							<Module>.smethod_6<string>(-1976477658),
							<Module>.smethod_4<string>(-2017427308),
							<Module>.smethod_2<string>(1683014611),
							<Module>.smethod_3<string>(-625609954)
						};
						commonOpenFileDialog.IsFolderPicker = false;
						commonOpenFileDialog.Multiselect = false;
						commonOpenFileDialog.InitialDirectory = text;
						commonOpenFileDialog.Title = array[this.LanguageIDNumber];
						commonOpenFileDialog.ShowHiddenItems = true;
						commonOpenFileDialog.Filters.Add(new CommonFileDialogFilter(<Module>.smethod_3<string>(-672750859), <Module>.smethod_3<string>(-587897230)));
						if (commonOpenFileDialog.ShowDialog() != CommonFileDialogResult.Ok)
						{
							if (!File.Exists(this.TemplateFullPath))
							{
								string[] array2 = new string[]
								{
									<Module>.smethod_3<string>(-776460850),
									<Module>.smethod_2<string>(-524351715),
									<Module>.smethod_6<string>(-1717555261),
									<Module>.smethod_6<string>(-1688231892),
									<Module>.smethod_2<string>(1178158228),
									<Module>.smethod_5<string>(-1343581318),
									<Module>.smethod_4<string>(-675352801)
								};
								this.ComboBox01.Items.Clear();
								this.ComboBox01.Text = array2[this.LanguageIDNumber];
								this.ComboBox01_SelectedIndexChanged(this.ComboBox01, new EventArgs());
							}
							return;
						}
						text3 = commonOpenFileDialog.FileName;
						this.AdvancedOptions.lastDWGReadFolder = SecondarySubFunction_NonCAD.UNCPath_Get_True_Path_of_Map_Network_Drive(Path.GetDirectoryName(commonOpenFileDialog.FileName));
					}
					if (File.Exists(text3))
					{
						bool flag = false;
						flag = false;
						Database database;
						DocumentLock documentLock;
						try
						{
							foreach (Document document in Autodesk.AutoCAD.ApplicationServices.Core.Application.DocumentManager)
							{
								if (Operators.CompareString(document.Name, text3, false) == 0)
								{
									if (database != null)
									{
										database.Dispose();
										database = null;
									}
									database = document.Database;
									documentLock = document.LockDocument();
									flag = true;
									break;
								}
							}
						}
						finally
						{
							IEnumerator enumerator;
							if (enumerator is IDisposable)
							{
								(enumerator as IDisposable).Dispose();
							}
						}
						if (!flag)
						{
							if (database != null)
							{
								database.Dispose();
								database = null;
							}
							database = new Database(false, true);
							documentLock = null;
						}
						try
						{
							using (documentLock)
							{
								using (Database database2 = database)
								{
									if (Strings.InStr(3, text3, <Module>.smethod_5<string>(-169110226), CompareMethod.Text) > 0)
									{
										text3 = Strings.Replace(text3, <Module>.smethod_5<string>(-169110226), <Module>.smethod_2<string>(-861426748), 1, -1, CompareMethod.Text);
									}
									if (File.Exists(text3) && !flag)
									{
										try
										{
											database2.ReadDwgFile(text3, 4, true, "");
											database2.CloseInput(true);
										}
										catch (Exception ex)
										{
										}
									}
									if (HostApplicationServices.WorkingDatabase != database2)
									{
										HostApplicationServices.WorkingDatabase = database2;
									}
									using (Transaction transaction = database2.TransactionManager.StartTransaction())
									{
										this.LayoutNameList = SecondarySubFunction_AutoCAD.Get_Layout_Names(transaction, database2, false, false, true);
										transaction.Commit();
									}
								}
							}
						}
						catch (Exception ex2)
						{
						}
						finally
						{
							SecondarySubFunction_AutoCAD.ThisDwg = Autodesk.AutoCAD.ApplicationServices.Core.Application.DocumentManager.MdiActiveDocument;
							if (SecondarySubFunction_AutoCAD.ThisDwg != null && !SecondarySubFunction_AutoCAD.ThisDwg.IsDisposed && HostApplicationServices.WorkingDatabase != SecondarySubFunction_AutoCAD.ThisDwg.Database)
							{
								HostApplicationServices.WorkingDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
							}
						}
					}
					if (this.LayoutNameList != null && this.LayoutNameList.Count > 0)
					{
						this.ComboBox01.Items.Clear();
						this.ComboBox01.Items.AddRange(this.LayoutNameList.ToArray());
						if (this.ComboBox01.Items.Contains(<Module>.smethod_6<string>(1562882493)))
						{
							this.ComboBox01.Items.Remove(<Module>.smethod_2<string>(-1936932336));
						}
						this.ComboBox01.SelectedIndex = 0;
						this.TemplateFullPath = text3;
						this.AdvancedOptions.lastTemplateFile = this.TemplateFullPath;
					}
					else if (!File.Exists(text3) || this.LayoutNameList == null || this.LayoutNameList.Count < 1)
					{
						string[] array3 = new string[]
						{
							<Module>.smethod_5<string>(-638451319),
							<Module>.smethod_2<string>(-524351715),
							<Module>.smethod_4<string>(161155460),
							<Module>.smethod_3<string>(-851886298),
							<Module>.smethod_4<string>(1418968926),
							<Module>.smethod_5<string>(-1343581318),
							<Module>.smethod_4<string>(-675352801)
						};
						this.ComboBox01.Items.Clear();
						this.ComboBox01.Text = array3[this.LanguageIDNumber];
						this.TemplateFullPath = "";
						this.AdvancedOptions.lastTemplateFile = "";
					}
					this.ComboBox01_SelectedIndexChanged(this.ComboBox01, new EventArgs());
				}
			}
			catch (Exception ex3)
			{
			}
			finally
			{
				this.Form_Load_Finished = form_Load_Finished;
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0002F404 File Offset: 0x0002D604
		private void ComboBox06_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.ComboBox06.SelectedIndex == -1)
				{
					this.ComboBox06.SelectedIndex = this.ComboBox06.Items.IndexOf(this.ComboBox06.Text);
				}
				if (this.ComboBox06.SelectedIndex != -1 && this.ComboBox06.SelectedIndex != 1)
				{
					this.Button_Paper_LandScape.Visible = false;
					this.Button_Paper_Portrait.Visible = true;
				}
				else
				{
					this.Button_Paper_LandScape.Visible = true;
					this.Button_Paper_Portrait.Visible = false;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0002F4B8 File Offset: 0x0002D6B8
		private void Button17_Click(object sender, EventArgs e)
		{
			try
			{
				CommonOpenFileDialog commonOpenFileDialog = new CommonOpenFileDialog();
				string text = "";
				string text2;
				if (!Directory.Exists(this.MPRAdvancedOptions.lastPDFWriteFolder))
				{
					if (!SecondarySubFunction_NonCAD.Init_User_NTCL_Document_Folder(ref text))
					{
						string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
						text2 = directoryName;
					}
					else
					{
						text2 = text;
					}
				}
				else
				{
					text2 = this.MPRAdvancedOptions.lastPDFWriteFolder;
				}
				Button button = sender as Button;
				if (Operators.CompareString(button.Name, this.Button17.Name, false) == 0)
				{
					string[] array = new string[]
					{
						<Module>.smethod_5<string>(1343990144),
						<Module>.smethod_2<string>(-1548588410),
						<Module>.smethod_4<string>(-1680383144),
						<Module>.smethod_3<string>(246927639),
						<Module>.smethod_3<string>(77220381),
						<Module>.smethod_3<string>(-64202334),
						<Module>.smethod_4<string>(604523466)
					};
					commonOpenFileDialog.IsFolderPicker = true;
					commonOpenFileDialog.InitialDirectory = text2;
					commonOpenFileDialog.Title = array[this.LanguageIDNumber];
					if (commonOpenFileDialog.ShowDialog() == CommonFileDialogResult.Ok)
					{
						string fileName = commonOpenFileDialog.FileName;
						if (!this.ComboBox18.Items.Contains(fileName))
						{
							this.ComboBox18.Items.Add(fileName);
						}
						this.ComboBox18.SelectedIndex = this.ComboBox18.Items.IndexOf(fileName);
						this.MPRAdvancedOptions.lastPDFWriteFolder = SecondarySubFunction_NonCAD.UNCPath_Get_True_Path_of_Map_Network_Drive(fileName);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0002F650 File Offset: 0x0002D850
		private void RadioButton1_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.RadioButton1.Checked)
				{
					this.TextBox_Gap_Top.Enabled = true;
					this.TextBox_Gap_Bottom.Enabled = true;
					this.TextBox_Gap_Left.Enabled = true;
					this.TextBox_Gap_Right.Enabled = true;
					this.ComboBox02.Enabled = true;
					this.CheckBox8.Enabled = true;
					this.ComboBox01.Enabled = false;
					this.Button13.Enabled = false;
					this.Button_Paper_LandScape.ForeColor = System.Drawing.SystemColors.ControlText;
					this.Button_Paper_Portrait.ForeColor = System.Drawing.SystemColors.ControlText;
					this.Button23.Enabled = false;
					this.RadioButton5.Checked = true;
					this.RadioButton6.Enabled = false;
					this.RadioButton6.Checked = false;
					this.CheckBox15.Enabled = true;
					this.ComboBox23.Enabled = true;
					this.Button200.Enabled = true;
					this.ComboBox33.Enabled = true;
					this.ComboBox34.Enabled = true;
					this.ToolStrip3_FrameInit3.Enabled = true;
					this.Combobox04_SelectedIndexChanged(this.ComboBox04, new EventArgs());
				}
				else
				{
					this.TextBox_Gap_Top.Enabled = false;
					this.TextBox_Gap_Bottom.Enabled = false;
					this.TextBox_Gap_Left.Enabled = false;
					this.TextBox_Gap_Right.Enabled = false;
					this.ComboBox02.Enabled = false;
					this.CheckBox8.Enabled = false;
					this.ComboBox01.Enabled = true;
					this.Button13.Enabled = true;
					this.Button_Paper_LandScape.ForeColor = Color.Gray;
					this.Button_Paper_Portrait.ForeColor = Color.Gray;
					this.Button23.Enabled = true;
					if (this.ViewportCenterDic.Count > 1)
					{
						this.RadioButton6.Enabled = true;
					}
					this.RadioButton5.Checked = true;
					this.RadioButton6.Checked = false;
					this.ComboBox33.Enabled = false;
					this.ComboBox34.Enabled = false;
					if (!this.RadioButton5.Checked)
					{
						this.ToolStrip3_FrameInit3.Enabled = false;
					}
					else
					{
						this.ToolStrip3_FrameInit3.Enabled = true;
					}
					this.CheckBox15.Enabled = false;
					this.ComboBox23.Enabled = false;
					this.Button200.Enabled = false;
					if (!File.Exists(this.TemplateFullPath))
					{
						string[] array = new string[]
						{
							<Module>.smethod_5<string>(-638451319),
							<Module>.smethod_3<string>(-701035402),
							<Module>.smethod_6<string>(-1717555261),
							<Module>.smethod_6<string>(-1688231892),
							<Module>.smethod_4<string>(1418968926),
							<Module>.smethod_6<string>(70566073),
							<Module>.smethod_6<string>(-945775994)
						};
						this.ComboBox01.Items.Clear();
						this.ComboBox01.Text = array[this.LanguageIDNumber];
						this.TemplateFullPath = "";
						this.AdvancedOptions.lastTemplateFile = "";
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0002F980 File Offset: 0x0002DB80
		private void ComboBox03_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.PaperListDic != null)
				{
					this.ComboBox04.Items.Clear();
					if (this.PaperListDic.ContainsKey(this.ComboBox03.Text))
					{
						this.ComboBox04.Items.AddRange(this.PaperListDic[this.ComboBox03.Text].ToArray());
						this.ComboBox04.SelectedIndex = 0;
						string text = this.ComboBox03.Text;
						if (this.AllPaperBoundListDic.ContainsKey(text))
						{
							this.SinglePaperBoundListDic = this.AllPaperBoundListDic[text];
							if (!this.newPrinterUnitDic.ContainsKey(text))
							{
								PlotPaperUnit plotPaperUnit = 1;
							}
							else
							{
								PlotPaperUnit plotPaperUnit = this.newPrinterUnitDic[text];
							}
						}
						else
						{
							PlotPaperUnit plotPaperUnit;
							this.SinglePaperBoundListDic = Plot_SecondarySubFunction.Plot_paperSize_Dic_read_from_Printer(text, ref plotPaperUnit);
							this.AllPaperBoundListDic.Add(text, this.SinglePaperBoundListDic);
							this.newPrinterUnitDic.Add(text, plotPaperUnit);
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0002FA98 File Offset: 0x0002DC98
		private void Button12_Click(object sender, EventArgs e)
		{
			try
			{
				if (SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					if (!SecondarySubFunction_AutoCAD.Is_ModelSpace_Tab_NetAPI())
					{
						string[] array = new string[]
						{
							<Module>.smethod_4<string>(-635217362),
							<Module>.smethod_5<string>(-325557257),
							<Module>.smethod_3<string>(1727152056),
							<Module>.smethod_6<string>(-681865673),
							<Module>.smethod_2<string>(-110212830),
							<Module>.smethod_2<string>(-1408663610),
							<Module>.smethod_4<string>(-442286684)
						};
						System.Windows.MessageBox.Show(array[this.LanguageIDNumber], <Module>.smethod_5<string>(1191815567), MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}
					else
					{
						string defaultPlotAreaBlockName = this.DefaultPlotAreaBlockName;
						double[] array2 = new double[4];
						int num = Conversions.ToInteger(this.ComboBox08.Text);
						base.Hide();
						this.Button12.BackColor = Color.SteelBlue;
						this.Button12.ForeColor = System.Drawing.SystemColors.HighlightText;
						double num2;
						double num3;
						double num4;
						try
						{
							if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_5<string>(-745564145), false) != 0)
							{
								num2 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
								num3 = 1.0 / (SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 100.0) * 12.0);
								num4 = 25.4;
							}
							else
							{
								num2 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
								num3 = 1.0 / SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 1000.0);
								num4 = 1.0;
							}
						}
						catch (Exception ex)
						{
							if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_3<string>(1643160128), false) != 0)
							{
								num3 = 0.0008333333333333334;
							}
							else
							{
								num3 = 0.001;
							}
						}
						int num5;
						try
						{
							num5 = Conversions.ToInteger(this.ComboBox07.Text);
							if (num5 < 1)
							{
								num5 = 1;
							}
						}
						catch (Exception ex2)
						{
							num5 = 1;
						}
						int num6;
						try
						{
							num6 = Conversions.ToInteger(this.ComboBox08.Text);
							if (num6 < 1)
							{
								num6 = 1;
							}
						}
						catch (Exception ex3)
						{
							num6 = 1;
						}
						MediaBounds mediaBounds = this.SinglePaperBoundListDic[this.ComboBox04.Text];
						double x = mediaBounds.PageSize.X;
						double y = mediaBounds.PageSize.Y;
						array2[0] = Conversions.ToDouble(this.TextBox_Gap_Top.Text) * num4;
						array2[1] = Conversions.ToDouble(this.TextBox_Gap_Bottom.Text) * num4;
						array2[2] = Conversions.ToDouble(this.TextBox_Gap_Left.Text) * num4;
						array2[3] = Conversions.ToDouble(this.TextBox_Gap_Right.Text) * num4;
						double num7;
						double num8;
						if (!this.RadioButton1.Checked && this.TemplateFullPath != null)
						{
							if (this.ViewportSizeScaleDic != null && this.ViewportSizeScaleDic.Count >= 1)
							{
								if (this.ViewportSizeScaleDic.ContainsKey(num))
								{
									Point3d point3d = this.ViewportSizeScaleDic[num];
									num7 = point3d.X;
									point3d = this.ViewportSizeScaleDic[num];
									num8 = point3d.Y;
									point3d = this.ViewportSizeScaleDic[num];
									num3 = point3d.Z * num2;
								}
								else
								{
									num = this.ViewportSizeScaleDic.Keys.Last<int>();
									this.ComboBox08.Text = Conversions.ToString(num);
									Point3d point3d = this.ViewportSizeScaleDic[num];
									num7 = point3d.X;
									point3d = this.ViewportSizeScaleDic[num];
									num8 = point3d.Y;
									point3d = this.ViewportSizeScaleDic[num];
									num3 = point3d.Z * num2;
								}
							}
							else if (this.TemplateFullPath != null)
							{
								Document thisDwg = SecondarySubFunction_AutoCAD.ThisDwg;
								string templateFullPath = this.TemplateFullPath;
								string text = this.ComboBox01.Text;
								string text2 = "";
								List<double> list = SecondarySubFunction_AutoCAD.Get_Viewport_Info_From_Template_Drawing(thisDwg, templateFullPath, text, ref text2);
								if (list == null)
								{
									string[] array3 = new string[]
									{
										string.Format(<Module>.smethod_3<string>(618909938), this.ComboBox01.Text, <Module>.smethod_6<string>(1791273171)),
										string.Format(<Module>.smethod_2<string>(1599444961), this.ComboBox01.Text, <Module>.smethod_4<string>(1695926836)),
										string.Format(<Module>.smethod_2<string>(-180770884), this.ComboBox01.Text, <Module>.smethod_5<string>(1018278720)),
										string.Format(<Module>.smethod_4<string>(-1586029791), this.ComboBox01.Text, <Module>.smethod_2<string>(1426577354)),
										string.Format(<Module>.smethod_2<string>(-190850606), this.ComboBox01.Text, <Module>.smethod_5<string>(1018278720)),
										string.Format(<Module>.smethod_6<string>(-349936941), this.ComboBox01.Text, <Module>.smethod_5<string>(1018278720)),
										string.Format(<Module>.smethod_6<string>(427434425), this.ComboBox01.Text, <Module>.smethod_5<string>(1018278720))
									};
									this.ComboBox01.BackColor = Color.LightSalmon;
									System.Windows.MessageBox.Show(array3[this.LanguageIDNumber], <Module>.smethod_3<string>(151784128), MessageBoxButton.OK, MessageBoxImage.Exclamation);
									return;
								}
								num7 = list[0];
								num8 = list[1];
								num3 = list[2] * num2;
								this.ComboBox02.Text = Conversions.ToString(1.0 / num3);
							}
							this.ComboBox33.Text = Conversions.ToString(num8 / 2.0 * (num2 / num3));
							this.ComboBox34.Text = Conversions.ToString(num8 / 2.0 * (num2 / num3));
						}
						else
						{
							num8 = y - array2[0] - array2[1];
							num7 = x - array2[2] - array2[3];
							num8 /= num4;
							num7 /= num4;
							if (this.TemplateFullPath == null)
							{
								this.RadioButton1.Checked = true;
							}
						}
						double num9 = Conversions.ToDouble(this.ComboBox33.Text);
						double num10 = Conversions.ToDouble(this.ComboBox34.Text);
						double num11 = Conversions.ToDouble(this.ComboBox33.Text) * num3 / num2;
						double num12 = Conversions.ToDouble(this.ComboBox34.Text) * num3 / num2;
						if (num11 <= 0.0 && num12 <= 0.0)
						{
							num11 = num8 / 2.0;
							num12 = num8 / 2.0;
						}
						string printAreaDrawingName = this.PrintAreaDrawingName;
						string text3 = this.strLAFrameLayer;
						bool flag = true;
						string text4;
						SecondarySubFunction_NonCAD.Init_User_NTCL_Document_Folder(ref text4);
						using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
						{
							using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
							{
								if (!SecondarySubFunction_AutoCAD.Is_Block_Exist(defaultPlotAreaBlockName, transaction) && text4 != null)
								{
									SecondarySubFunction_AutoCAD.Block_Definitions_Read_From_External_Drawing(text4 + <Module>.smethod_6<string>(1018889729) + printAreaDrawingName, 2, new string[] { defaultPlotAreaBlockName }, <Module>.smethod_2<string>(138206296));
									if (!SecondarySubFunction_AutoCAD.Is_Block_Exist(defaultPlotAreaBlockName, transaction))
									{
										return;
									}
								}
								string text5 = text3;
								short num13 = 4;
								Transaction transaction2 = transaction;
								SecondarySubFunction_AutoCAD.Layer_Create(text5, num13, ref transaction2, false, true, null);
								this.Form_Required_BlockName_Init = true;
								transaction.Commit();
							}
						}
						int num14 = -1;
						int num15 = -1;
						BlockReference blockReference = null;
						if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, <Module>.smethod_5<string>(527575357), new object[0], null, null, null), this.Button24.Name, false))
						{
							flag = false;
							using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
							{
								using (Transaction transaction3 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
								{
									TypedValue[] array4 = new TypedValue[1];
									array4.SetValue(new TypedValue(0, <Module>.smethod_2<string>(-1239690952)), 0);
									SelectionFilter selectionFilter = new SelectionFilter(array4);
									string[] array5 = new string[]
									{
										<Module>.smethod_5<string>(465624774),
										<Module>.smethod_4<string>(-761258210),
										<Module>.smethod_5<string>(1085004217),
										<Module>.smethod_2<string>(1069984927),
										<Module>.smethod_6<string>(475950791),
										<Module>.smethod_4<string>(1329073354),
										<Module>.smethod_6<string>(-1722697709)
									};
									string text6 = array5[this.LanguageIDNumber];
									Transaction transaction2 = transaction3;
									OpenMode openMode = 0;
									SelectionFilter selectionFilter2 = selectionFilter;
									Point3d point3d = default(Point3d);
									DBObject dbobject = SecondarySubFunction_AutoCAD.Select_Entity(text6, ref transaction2, openMode, selectionFilter2, ref point3d);
									if (dbobject != null && dbobject.GetType() == typeof(BlockReference))
									{
										blockReference = dbobject as BlockReference;
										if (Operators.CompareString(SecondarySubFunction_AutoCAD.Get_Dynamic_Block_Effectivename(blockReference, transaction3), defaultPlotAreaBlockName, false) == 0)
										{
											Point3d position = blockReference.Position;
											blockReference = (BlockReference)transaction3.GetObject(blockReference.Id, 1);
											double rotation = blockReference.Rotation;
											Entity entity = blockReference;
											Point3d point3d2 = position;
											double num16 = -rotation;
											transaction2 = transaction3;
											entity.Rotate(point3d2, num16, ref transaction2);
											blockReference.Draw();
											Extents3d extents3d = blockReference.GeometryExtentsBestFit();
											Entity entity2 = blockReference;
											Point3d point3d3 = position;
											double num17 = rotation;
											transaction2 = transaction3;
											entity2.Rotate(point3d3, num17, ref transaction2);
											DynamicBlockReferencePropertyCollection dynamicBlockReferencePropertyCollection = blockReference.DynamicBlockReferencePropertyCollection;
											int num18 = 0;
											transaction2 = transaction3;
											int.TryParse(SecondarySubFunction_AutoCAD.Get_Attribute_Value(ref blockReference, num18, ref transaction2), out num14);
											int num19 = 1;
											transaction2 = transaction3;
											int.TryParse(SecondarySubFunction_AutoCAD.Get_Attribute_Value(ref blockReference, num19, ref transaction2), out num15);
											if (num14 > -1)
											{
												num6 = num14;
											}
											if (num15 > -1)
											{
												num5 = num15;
											}
											point3d = extents3d.MaxPoint;
											num9 = point3d.Y - position.Y;
											double y2 = position.Y;
											point3d = extents3d.MinPoint;
											num10 = y2 - point3d.Y;
											num11 = num9 * (num3 / num2);
											num12 = num10 * (num3 / num2);
											point3d = extents3d.MaxPoint;
											double x2 = point3d.X;
											point3d = extents3d.MinPoint;
											num7 = (x2 - point3d.X) * (num3 / num2);
											num8 = (num9 + num10) * (num3 / num2);
										}
									}
									transaction3.Commit();
								}
							}
						}
						double num20 = double.MinValue;
						checked
						{
							if (this.CheckBox16.Checked)
							{
								using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
								{
									using (Transaction transaction4 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
									{
										TypedValue[] array6 = new TypedValue[2];
										array6.SetValue(new TypedValue(0, <Module>.smethod_3<string>(1137459893)), 0);
										array6.SetValue(new TypedValue(67, 0), 1);
										SelectionFilter selectionFilter3 = new SelectionFilter(array6);
										Transaction transaction2 = transaction4;
										DBObjectCollection dbobjectCollection = SecondarySubFunction_AutoCAD.SelectAll(ref transaction2, false, selectionFilter3, this.DefaultPlotAreaBlockName);
										if (dbobjectCollection != null && dbobjectCollection.Count >= 1)
										{
											try
											{
												foreach (object obj in dbobjectCollection)
												{
													BlockReference blockReference2 = (BlockReference)obj;
													try
													{
														int num21 = 1;
														transaction2 = transaction4;
														double num22 = Conversions.ToDouble(SecondarySubFunction_AutoCAD.Get_Attribute_Value(ref blockReference2, num21, ref transaction2));
														int num23 = 0;
														transaction2 = transaction4;
														int num24 = Conversions.ToInteger(SecondarySubFunction_AutoCAD.Get_Attribute_Value(ref blockReference2, num23, ref transaction2));
														if (num24 == num6 && num20 < num22)
														{
															num20 = num22;
														}
													}
													catch (Exception ex4)
													{
													}
												}
											}
											finally
											{
												IEnumerator enumerator;
												if (enumerator is IDisposable)
												{
													(enumerator as IDisposable).Dispose();
												}
											}
											if ((double)num5 <= num20)
											{
												num5 = (int)Math.Round(unchecked(Conversion.Fix(num20) + 1.0));
											}
										}
										transaction4.Commit();
									}
								}
							}
							try
							{
								string text7 = "";
								BlockReference blockReference3 = blockReference;
								int num25;
								do
								{
									using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
									{
										try
										{
											text7 = SecondarySubFunction_AutoCAD.Block_Attribute_Jig5(defaultPlotAreaBlockName, text3, num2 / num3, new int[] { 0, 1 }, new string[]
											{
												Strings.Format(num6, <Module>.smethod_6<string>(1092500239)),
												Strings.Format(num5 + num25, <Module>.smethod_2<string>(970379015))
											}, new string[]
											{
												<Module>.smethod_4<string>(-658924531),
												<Module>.smethod_6<string>(134046211),
												<Module>.smethod_4<string>(1050237267),
												<Module>.smethod_2<string>(126386008)
											}, new object[]
											{
												num11,
												num12,
												num7,
												num8 / 5.0
											}, ref blockReference3, this.LanguageIDNumber, flag);
											if (Operators.CompareString(text7, <Module>.smethod_3<string>(1639738589), false) == 0)
											{
												num25++;
											}
										}
										catch (Exception ex5)
										{
										}
									}
								}
								while (Operators.CompareString(text7, <Module>.smethod_5<string>(-1544688132), false) != 0);
								this.ComboBox07.Text = Conversions.ToString(num5 + num25);
							}
							catch (Exception ex6)
							{
							}
						}
					}
				}
			}
			catch (Exception ex7)
			{
			}
			finally
			{
				base.Show();
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00030960 File Offset: 0x0002EB60
		private void Button12_MouseEnter(object sender, EventArgs e)
		{
			try
			{
				NewLateBinding.LateSet(sender, null, <Module>.smethod_6<string>(363645239), new object[] { Color.SteelBlue }, null, null);
				NewLateBinding.LateSet(sender, null, <Module>.smethod_2<string>(-1322069294), new object[] { System.Drawing.SystemColors.HighlightText }, null, null);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x000309DC File Offset: 0x0002EBDC
		private double Calculate_fit_Scale_FrameInfo(double FrameModelWidth, double FrameModelHeight, double[] PaperSize, double[] Gap, double inchTomm, string strTemplatePath = null, List<double> ViewportSize = null)
		{
			double num6;
			try
			{
				double num = PaperSize[0];
				double num2 = PaperSize[1];
				double num3;
				double num4;
				if (strTemplatePath != null && !this.RadioButton1.Checked)
				{
					if (strTemplatePath != null)
					{
						if (ViewportSize == null)
						{
							Document thisDwg = SecondarySubFunction_AutoCAD.ThisDwg;
							string text = this.ComboBox01.Text;
							string text2 = "";
							ViewportSize = SecondarySubFunction_AutoCAD.Get_Viewport_Info_From_Template_Drawing(thisDwg, strTemplatePath, text, ref text2);
						}
						if (ViewportSize == null)
						{
							num3 = num2 - Gap[0] - Gap[1];
							num4 = num - Gap[2] - Gap[3];
							num3 /= inchTomm;
							num4 /= inchTomm;
						}
						else
						{
							num4 = ViewportSize[0];
							num3 = ViewportSize[1];
						}
					}
				}
				else
				{
					num3 = num2 - Gap[0] - Gap[1];
					num4 = num - Gap[2] - Gap[3];
					num3 /= inchTomm;
					num4 /= inchTomm;
				}
				double num5 = Math.Min(num4 / FrameModelWidth, num3 / FrameModelHeight);
				num6 = num5;
			}
			catch (Exception ex)
			{
				num6 = double.NaN;
			}
			return num6;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00030AE0 File Offset: 0x0002ECE0
		private Viewport Create_new_Viewport_with_ON_FAILED(Transaction m_trans, Layout targetLayout, bool DeleteRemainingViewport = false)
		{
			Viewport viewport;
			try
			{
				if (targetLayout == null)
				{
					viewport = null;
				}
				else
				{
					BlockTableRecord blockTableRecord = (BlockTableRecord)m_trans.GetObject(targetLayout.BlockTableRecordId, 1);
					try
					{
						foreach (ObjectId objectId in blockTableRecord)
						{
							if (Operators.CompareString(objectId.ObjectClass.DxfName, <Module>.smethod_2<string>(-1581759450), false) == 0)
							{
								Viewport viewport2 = (Viewport)m_trans.GetObject(objectId, 1);
								viewport2.Erase();
							}
						}
					}
					finally
					{
						BlockTableRecordEnumerator enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
					Viewport viewport3 = new Viewport();
					viewport3.CenterPoint = new Point3d(100.0, 100.0, 0.0);
					viewport3.Width = 200.0;
					viewport3.Height = 150.0;
					viewport3.ViewCenter = new Point2d(0.0, 0.0);
					viewport3.ViewHeight = 1000.0;
					viewport3.On = true;
					blockTableRecord.AppendEntity(viewport3);
					m_trans.AddNewlyCreatedDBObject(viewport3, true);
					viewport3.On = true;
					viewport = viewport3;
				}
			}
			catch (Exception ex)
			{
				viewport = null;
			}
			return viewport;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00030C50 File Offset: 0x0002EE50
		private List<Model_Frame_Info> init_Frame_Info_from_Rectangle_Block(Transaction m_trans, int intSubGroupNo, DBObjectCollection FrameCol, double dblPrintScale, double dblModelScale, Point3d firstDestPoint, bool processFromStartToEnd = true, double FrameXDistance = 0.0, double FrameOverlap = 0.0)
		{
			checked
			{
				List<Model_Frame_Info> list;
				try
				{
					if (FrameCol == null || FrameCol.Count < 1)
					{
						list = null;
					}
					else
					{
						List<Model_Frame_Info> list2 = new List<Model_Frame_Info>();
						List<double> list3 = new List<double>();
						List<Tuple<Point3d, Point3d, Point3d, Point3d>> list4 = new List<Tuple<Point3d, Point3d, Point3d, Point3d>>();
						int i = 0;
						try
						{
							foreach (Entity entity in FrameCol)
							{
								BlockReference blockReference = entity as BlockReference;
								if (blockReference != null && intSubGroupNo == Conversions.ToInteger(SecondarySubFunction_AutoCAD.Get_Attribute_Value(ref blockReference, 0, ref m_trans)))
								{
									Tuple<Point3d, Point3d, Point3d, Point3d> tuple = SecondarySubFunction_AutoCAD.Get_Block_True_Boundary_With_Rotation(m_trans, blockReference);
									if (tuple != null)
									{
										list4.Add(tuple);
										Model_Frame_Info model_Frame_Info = new Model_Frame_Info();
										unchecked
										{
											if (FrameOverlap > 1E-06)
											{
												Vector3d normal = (tuple.Item4 - tuple.Item1).GetNormal();
												Vector3d normal2 = (tuple.Item3 - tuple.Item2).GetNormal();
												model_Frame_Info.Frame_Coord = new Point3d[]
												{
													tuple.Item1 - 0.5 * FrameOverlap * normal,
													tuple.Item2 - 0.5 * FrameOverlap * normal2,
													tuple.Item3 + 0.5 * FrameOverlap * normal2,
													tuple.Item4 + 0.5 * FrameOverlap * normal
												};
											}
											else
											{
												model_Frame_Info.Frame_Coord = new Point3d[] { tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4 };
											}
											Point3d point3d = model_Frame_Info.Frame_Coord[0];
											Point3d point3d2 = model_Frame_Info.Frame_Coord[2];
											Vector3d vector3d = point3d2 - point3d;
											model_Frame_Info.NorthBLock_Insertion_Point = point3d + vector3d * 0.12;
											model_Frame_Info.Rotation_Angle = -SecondarySubFunction_AutoCAD.Math_2DLine_Angle(tuple.Item2, tuple.Item3);
											try
											{
												model_Frame_Info.GroupNo_attribute = Conversions.ToInteger(SecondarySubFunction_AutoCAD.Get_Attribute_Value(ref blockReference, 0, ref m_trans));
												model_Frame_Info.SheetNo_attribute = Conversions.ToDouble(SecondarySubFunction_AutoCAD.Get_Attribute_Value(ref blockReference, 1, ref m_trans));
												list3.Add(model_Frame_Info.SheetNo_attribute);
											}
											catch (Exception ex)
											{
												model_Frame_Info.SheetNo_attribute = 999999.0;
												list3.Add(model_Frame_Info.SheetNo_attribute);
											}
											model_Frame_Info.idPrintAreaBlockRef = blockReference.ObjectId;
											model_Frame_Info.SheetNo_overwrite = model_Frame_Info.SheetNo_attribute;
											model_Frame_Info.dblViewPortCustomScale = dblPrintScale / dblModelScale;
											model_Frame_Info.ViewportModel_Extent = new List<Point3d>(new Point3d[] { tuple.Item2, tuple.Item4 });
											model_Frame_Info.ModelHeight = tuple.Item1.DistanceTo(tuple.Item2);
											model_Frame_Info.ModelWidth = tuple.Item2.DistanceTo(tuple.Item3);
											model_Frame_Info.LayoutName = <Module>.smethod_6<string>(-1522422050) + Strings.Format(model_Frame_Info.GroupNo_attribute, <Module>.smethod_4<string>(1846376280)) + <Module>.smethod_5<string>(1031096082) + Strings.Format(model_Frame_Info.SheetNo_attribute, <Module>.smethod_6<string>(686202298));
											list2.Add(model_Frame_Info);
										}
										i++;
									}
								}
							}
						}
						finally
						{
							IEnumerator enumerator;
							if (enumerator is IDisposable)
							{
								(enumerator as IDisposable).Dispose();
							}
						}
						bool flag;
						if (list2.Count > 1)
						{
							int num = list2.Count - 2;
							int j = 0;
							IL_439:
							while (j <= num)
							{
								if (list2[j].SheetNo_attribute == 999999.0)
								{
									flag = true;
								}
								if (!flag)
								{
									int num2 = j + 1;
									int num3 = list2.Count - 1;
									for (i = num2; i <= num3; i++)
									{
										if (Operators.CompareString(list2[j].LayoutName, list2[i].LayoutName, false) == 0)
										{
											flag = true;
											IL_433:
											j++;
											goto IL_439;
										}
									}
									goto IL_433;
								}
								break;
							}
						}
						if (!flag)
						{
							object obj = list2;
							SecondarySubFunction_NonCAD.Min_To_Max_Value_List(ref list3, ref obj);
							list2 = (List<Model_Frame_Info>)obj;
						}
						else
						{
							object obj = list2;
							SecondarySubFunction_NonCAD.Min_To_Max_Value_List(ref list3, ref obj);
							list2 = (List<Model_Frame_Info>)obj;
						}
						list = list2;
					}
				}
				catch (Exception ex2)
				{
					list = null;
				}
				return list;
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00031130 File Offset: 0x0002F330
		private void ToolStrip3_FrameInit1_Click(object sender, EventArgs e, DBObjectCollection preFrameCol = null)
		{
			try
			{
				NTCL_CAD00810._Closure$__864-0 CS$<>8__locals1 = new NTCL_CAD00810._Closure$__864-0(CS$<>8__locals1);
				try
				{
					if (!SecondarySubFunction_NonCAD.Time_Check(SecondarySubFunction_NonCAD.Get_License_EndDate(12000)) && Strings.InStr(Assembly.GetExecutingAssembly().Location, <Module>.smethod_6<string>(588410867), CompareMethod.Binary) == 0)
					{
						if (Operators.CompareString(this.current_Language, <Module>.smethod_3<string>(472342282), false) == 0)
						{
							System.Windows.MessageBox.Show(<Module>.smethod_5<string>(1470429505), <Module>.smethod_6<string>(1604752934), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
						else
						{
							System.Windows.MessageBox.Show(<Module>.smethod_6<string>(182871625), <Module>.smethod_4<string>(1025828671), MessageBoxButton.OK, MessageBoxImage.Asterisk);
						}
						return;
					}
				}
				catch (Exception ex)
				{
					return;
				}
				try
				{
					if (SecondarySubFunction_NonCAD.Get_License_Verify_Result_SubLevel(SecondarySubFunction_NonCAD.NTCL_Current_LicenseText, SecondarySubFunction_NonCAD.NTCL_Trial_Expiry_Date, SecondarySubFunction_NonCAD.NTCL_Paid_Expiry_Date, ref SecondarySubFunction_NonCAD.NTCL_Remaining_Day) == 0)
					{
						this.Text = Conversions.ToString(this.Form_LicenseStatusCaption);
						System.Windows.MessageBox.Show(SecondarySubFunction_NonCAD.SubLevel_LicenseVerify_Fail_Message(this.myLicenseTypeConst, this.current_Language, this.Form_verifyResult), <Module>.smethod_6<string>(1604752934), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						return;
					}
					if (SecondarySubFunction_NonCAD.NTCL_Remaining_Day < 14.0 && !SecondarySubFunction_NonCAD.NTCL_is_License_ONLINE)
					{
						this.Form_LicenseStatusCaption = SecondarySubFunction_NonCAD.NTCL_Remaining_Day.ToString(<Module>.smethod_2<string>(-410221874)) + <Module>.smethod_6<string>(-1097380763);
						this.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(this.Form_LicenseStatusCaption, <Module>.smethod_2<string>(-929602186)), this.Form_BaseCaption));
					}
				}
				catch (Exception ex2)
				{
				}
				if (SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					SecondarySubFunction_AutoCAD.oCadDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					if (!this.Form_ExtendedStatus)
					{
						this.Button55_Click(this.Button55, new EventArgs());
					}
					this.TextBox1.AppendText(<Module>.smethod_5<string>(1299330361) + DateTime.Now.ToString() + <Module>.smethod_2<string>(1999059917));
					bool flag = false;
					if (!this.RadioButton1.Checked)
					{
						if (!this.RadioButton5.Checked)
						{
							if (this.ViewportCenterDic.Count < 2)
							{
								flag = true;
								this.RadioButton5.Checked = true;
								this.TextBox1.AppendText(<Module>.smethod_4<string>(-1106282700));
								this.TextBox1.AppendText(<Module>.smethod_4<string>(-999958858));
							}
						}
						else
						{
							flag = true;
						}
					}
					else
					{
						flag = true;
					}
					if (!flag)
					{
						this.TextBox1.AppendText(<Module>.smethod_5<string>(-1600431018));
						this.ToolStrip3_FrameInit1_Click_MultiMode(RuntimeHelpers.GetObjectValue(sender), e, preFrameCol);
					}
					else
					{
						this.TextBox1.AppendText(<Module>.smethod_5<string>(315586424));
						AnnotationScale annotationScale = SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Object_By_Scale_Value(1.0, SecondarySubFunction_AutoCAD.ThisDwg.Database);
						string text = "";
						PlotRotation plotRotation = 0;
						string text2 = <Module>.smethod_3<string>(2115456144);
						string text3 = this.strLAFrameLayer;
						string text4 = this.strViewportLayer;
						bool flag2 = false;
						bool flag3 = false;
						int num = Conversions.ToInteger(this.ComboBox08.Text);
						string text5 = this.ComboBox08.Text;
						if (this.RadioButton2.Checked && File.Exists(this.TemplateFullPath))
						{
							flag3 = true;
						}
						else
						{
							this.RadioButton1.Checked = true;
						}
						string text6;
						if (flag3)
						{
							if (this.ComboBox01.Items.IndexOf(this.ComboBox01.Text) < 0)
							{
								string[] array = new string[]
								{
									string.Format(<Module>.smethod_6<string>(-81193220), <Module>.smethod_2<string>(1426577354)),
									string.Format(<Module>.smethod_2<string>(-1102698026), <Module>.smethod_2<string>(1426577354)),
									string.Format(<Module>.smethod_2<string>(1808736507), <Module>.smethod_4<string>(1695926836)),
									string.Format(<Module>.smethod_2<string>(-203862202), <Module>.smethod_5<string>(1018278720)),
									string.Format(<Module>.smethod_4<string>(-1048074623), <Module>.smethod_3<string>(49797539)),
									string.Format(<Module>.smethod_6<string>(-1121870732), <Module>.smethod_5<string>(1018278720)),
									string.Format(<Module>.smethod_3<string>(-1048129432), <Module>.smethod_6<string>(1791273171))
								};
								System.Windows.MessageBox.Show(array[this.LanguageIDNumber], <Module>.smethod_4<string>(1025828671), MessageBoxButton.OK, MessageBoxImage.Exclamation);
								this.ComboBox01.BackColor = Color.LightSalmon;
								return;
							}
							text6 = this.ComboBox01.Text;
						}
						string text7;
						if (!flag3 && this.CheckBox15.Enabled && this.CheckBox15.Checked)
						{
							text7 = this.ComboBox23.Text;
							if (SecondarySubFunction_AutoCAD.Is_Block_Exist(text7))
							{
								flag2 = true;
							}
						}
						double num2;
						double num3;
						double num4;
						try
						{
							if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_4<string>(1274621631), false) != 0)
							{
								num2 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
								num3 = 1.0 / (SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 100.0) * 12.0);
								num4 = 25.4;
							}
							else
							{
								num2 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
								num3 = 1.0 / SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 1000.0);
								num4 = 1.0;
							}
						}
						catch (Exception ex3)
						{
							if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_3<string>(1643160128), false) != 0)
							{
								num3 = 0.0008333333333333334;
							}
							else
							{
								num3 = 0.001;
							}
						}
						List<double> list;
						if (this.RadioButton2.Checked)
						{
							if (this.ViewportSizeScaleDic == null || !this.ViewportSizeScaleDic.ContainsKey(num))
							{
								Document thisDwg = SecondarySubFunction_AutoCAD.ThisDwg;
								string templateFullPath = this.TemplateFullPath;
								string text8 = text6;
								string text9 = "";
								list = SecondarySubFunction_AutoCAD.Get_Viewport_Info_From_Template_Drawing(thisDwg, templateFullPath, text8, ref text9);
								num3 = list[2] * num2;
							}
							else
							{
								num3 = this.ViewportSizeScaleDic[num].Z * num2;
							}
						}
						string text10;
						try
						{
							text10 = SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Name_By_Scale_Value(num3 / num2, SecondarySubFunction_AutoCAD.ThisDwg.Database);
							if (text10.Length >= 1)
							{
								SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Object_By_Scale_Value(num3 / num2, SecondarySubFunction_AutoCAD.ThisDwg.Database);
							}
							else
							{
								if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_6<string>(1771925650), false) != 0)
								{
									text10 = <Module>.smethod_6<string>(1370011458) + this.ComboBox02.Text;
								}
								else
								{
									text10 = <Module>.smethod_6<string>(36100256) + this.ComboBox02.Text + <Module>.smethod_6<string>(-1009565180);
								}
								SecondarySubFunction_AutoCAD.Add_Annotation_Scale_Civil3D(text10, num3, this.current_MeasurementSystem, false);
							}
						}
						catch (Exception ex4)
						{
							text10 = "";
						}
						if (this.ComboBox05.SelectedIndex > -1)
						{
							text2 = this.ComboBox05.Text;
						}
						PlotSettings plotSettings;
						try
						{
							text = <Module>.smethod_6<string>(905825478) + text5;
							using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
							{
								using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
								{
									Plot_SecondarySubFunction.PageSetup_Create(transaction, text, SecondarySubFunction_AutoCAD.ThisDwg, this.ComboBox03.Text, this.ComboBox04.Text, false, this.current_MeasurementSystem, true, ref plotSettings, plotRotation, text2);
									transaction.Commit();
								}
							}
						}
						catch (Exception ex5)
						{
						}
						double[] array2 = new double[4];
						MediaBounds mediaBounds = this.SinglePaperBoundListDic[this.ComboBox04.Text];
						double x = mediaBounds.PageSize.X;
						double y = mediaBounds.PageSize.Y;
						Point2d point2d = Plot_SecondarySubFunction.Plot_Offset_Read_From_PaperBound(mediaBounds);
						if (y > x)
						{
							this.ComboBox06.SelectedIndex = 0;
						}
						else
						{
							this.ComboBox06.SelectedIndex = 1;
						}
						array2[0] = Conversions.ToDouble(this.TextBox_Gap_Top.Text) * num4;
						array2[1] = Conversions.ToDouble(this.TextBox_Gap_Bottom.Text) * num4;
						array2[2] = Conversions.ToDouble(this.TextBox_Gap_Left.Text) * num4;
						array2[3] = Conversions.ToDouble(this.TextBox_Gap_Right.Text) * num4;
						string currentLayout = LayoutManager.Current.CurrentLayout;
						checked
						{
							AcadPreferences preferences;
							bool layoutCreateViewport;
							bool layoutShowPlotSetup;
							int num20;
							using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
							{
								using (Transaction transaction2 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
								{
									string text11 = text4;
									short num5 = 34;
									Transaction transaction3 = transaction2;
									SecondarySubFunction_AutoCAD.Layer_Create(text11, num5, ref transaction3, this.RadioButton1.Checked, false, null);
									string text12 = text3;
									short num6 = 31;
									transaction3 = transaction2;
									SecondarySubFunction_AutoCAD.Layer_Create(text12, num6, ref transaction3, true, false, null);
									string text13 = this.strNorthBlockLayer;
									short num7 = 2;
									transaction3 = transaction2;
									SecondarySubFunction_AutoCAD.Layer_Create(text13, num7, ref transaction3, true, false, null);
									TypedValue[] array3 = new TypedValue[2];
									array3.SetValue(new TypedValue(0, <Module>.smethod_4<string>(1579510682)), 0);
									array3.SetValue(new TypedValue(67, 0), 1);
									SelectionFilter selectionFilter = new SelectionFilter(array3);
									DBObjectCollection dbobjectCollection;
									if (preFrameCol != null)
									{
										dbobjectCollection = preFrameCol;
									}
									else
									{
										transaction3 = transaction2;
										dbobjectCollection = SecondarySubFunction_AutoCAD.SelectAll(ref transaction3, false, selectionFilter, this.DefaultPlotAreaBlockName);
									}
									if (dbobjectCollection == null || dbobjectCollection.Count < 1)
									{
										string[] array4 = new string[]
										{
											<Module>.smethod_4<string>(85342363),
											<Module>.smethod_6<string>(-833624966),
											<Module>.smethod_2<string>(46939540),
											<Module>.smethod_4<string>(-1714182625),
											<Module>.smethod_5<string>(1106466979),
											<Module>.smethod_6<string>(466579118),
											<Module>.smethod_5<string>(1818005659)
										};
										System.Windows.MessageBox.Show(array4[this.LanguageIDNumber], <Module>.smethod_5<string>(1191815567), MessageBoxButton.OK, MessageBoxImage.Exclamation);
										this.Button12.BackColor = Color.LightSalmon;
										this.Button12.ForeColor = Color.Black;
										return;
									}
									CS$<>8__locals1.$VB$Local_FrameInfo_List = this.init_Frame_Info_from_Rectangle_Block(transaction2, Conversions.ToInteger(text5), dbobjectCollection, num3, num2, new Point3d(double.NaN, 0.0, 0.0), true, 0.0, 0.0);
									if (CS$<>8__locals1.$VB$Local_FrameInfo_List == null || CS$<>8__locals1.$VB$Local_FrameInfo_List.Count < 1)
									{
										return;
									}
									if (list == null)
									{
										Document thisDwg2 = SecondarySubFunction_AutoCAD.ThisDwg;
										string templateFullPath2 = this.TemplateFullPath;
										string text14 = text6;
										string text9 = "";
										list = SecondarySubFunction_AutoCAD.Get_Viewport_Info_From_Template_Drawing(thisDwg2, templateFullPath2, text14, ref text9);
									}
									NTCL_CAD00810._Closure$__864-0 CS$<>8__locals2 = CS$<>8__locals1;
									int num8 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 1;
									CS$<>8__locals2.$VB$Local_j = 0;
									while (CS$<>8__locals1.$VB$Local_j <= num8)
									{
										CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].fitScale = this.Calculate_fit_Scale_FrameInfo(CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ModelWidth, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ModelHeight, new double[] { x, y }, array2, num4, this.TemplateFullPath, list);
										CS$<>8__locals1.$VB$Local_j++;
									}
									string text15 = this.ComboBox6.Text;
									int num9 = -1;
									int.TryParse(this.ComboBox19.Text, out num9);
									bool flag4 = num == num9 && this.CheckBox7.Checked && SecondarySubFunction_AutoCAD.Is_Block_Exist(text15, transaction2);
									BlockTableRecord blockTableRecord = (BlockTableRecord)transaction2.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database), 1);
									if (flag4)
									{
										TypedValue[] array5 = new TypedValue[3];
										array5.SetValue(new TypedValue(0, <Module>.smethod_5<string>(1939770598)), 0);
										array5.SetValue(new TypedValue(8, this.strNorthBlockLayer), 1);
										array5.SetValue(new TypedValue(67, 0), 2);
										SelectionFilter selectionFilter2 = new SelectionFilter(array5);
										transaction3 = transaction2;
										DBObjectCollection dbobjectCollection2 = SecondarySubFunction_AutoCAD.SelectAll(ref transaction3, true, selectionFilter2);
										List<BlockReference> list2 = dbobjectCollection2.ToListBlockRef();
										NTCL_CAD00810._Closure$__864-0 CS$<>8__locals3 = CS$<>8__locals1;
										int num10 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 1;
										CS$<>8__locals3.$VB$Local_j = 0;
										while (CS$<>8__locals1.$VB$Local_j <= num10)
										{
											if (list2 != null)
											{
												for (;;)
												{
													BlockReference blockReference = list2.FirstOrDefault((CS$<>8__locals1.$I0 != null) ? CS$<>8__locals1.$I0 : (CS$<>8__locals1.$I0 = (BlockReference n) => SecondarySubFunction_AutoCAD.Is_Point_Inside_Polygon_V2(n.Position, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].Frame_Coord)));
													if (blockReference == null)
													{
														break;
													}
													list2.Remove(blockReference);
													if (!blockReference.IsWriteEnabled)
													{
														blockReference = (BlockReference)transaction2.GetObject(blockReference.Id, 1);
													}
													blockReference.Erase();
												}
											}
											BlockReference blockReference2;
											if (!(blockTableRecord.Id == SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database)))
											{
												Point3d northBLock_Insertion_Point = CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].NorthBLock_Insertion_Point;
												string text16 = text15;
												double num11 = 1.0;
												double num12 = 1.0;
												double num13 = 1.0;
												double num14 = 0.0;
												transaction3 = transaction2;
												BlockTable blockTable = null;
												blockReference2 = PaperSpace.InsertBlock2(northBLock_Insertion_Point, text16, num11, num12, num13, num14, ref transaction3, ref blockTableRecord, ref blockTable);
											}
											else
											{
												Point3d northBLock_Insertion_Point2 = CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].NorthBLock_Insertion_Point;
												string text17 = text15;
												double num15 = 1.0;
												double num16 = 1.0;
												double num17 = 1.0;
												double num18 = 0.0;
												transaction3 = transaction2;
												BlockTable blockTable = null;
												blockReference2 = ModelSpace.InsertBlock2(northBLock_Insertion_Point2, text17, num15, num16, num17, num18, ref transaction3, ref blockTableRecord, ref blockTable);
											}
											if (blockReference2 != null)
											{
												Entity entity = blockReference2;
												string text18 = this.strNorthBlockLayer;
												transaction3 = null;
												SecondarySubFunction_AutoCAD.Set_Layer(ref entity, text18, ref transaction3);
												blockReference2 = (BlockReference)entity;
												Extents3d extents3d = blockReference2.GeometryExtentsBestFit();
												Vector3d vector3d = extents3d.MaxPoint - extents3d.MinPoint;
												double num19 = unchecked(0.08 * (CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].Frame_Coord[0] - CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].Frame_Coord[2]).Length) / vector3d.Length;
												blockReference2.Scale(transaction2, num19, blockReference2.Position);
											}
											CS$<>8__locals1.$VB$Local_j++;
										}
									}
									transaction2.Commit();
								}
								this.ProgressBar1.Maximum = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count * 2 + 5;
								this.ProgressBar1.Value = 2;
								if (!this.Form_ExtendedStatus)
								{
									this.Button55_Click(this.Button55, new EventArgs());
								}
								preferences = SecondarySubFunction_AutoCAD.AcadApp.Preferences;
								layoutCreateViewport = preferences.Display.LayoutCreateViewport;
								layoutShowPlotSetup = preferences.Display.LayoutShowPlotSetup;
								num20 = Conversions.ToInteger(Autodesk.AutoCAD.ApplicationServices.Core.Application.GetSystemVariable(<Module>.smethod_5<string>(551375330)));
								preferences.Display.LayoutCreateViewport = false;
								preferences.Display.LayoutShowPlotSetup = false;
								Autodesk.AutoCAD.ApplicationServices.Core.Application.SetSystemVariable(<Module>.smethod_4<string>(-346055154), 1);
								if (SecondarySubFunction_AutoCAD.Is_in_ModelSpace_or_PaperSpace() == 2)
								{
									SecondarySubFunction_AutoCAD.Switch_To_PaperSpace();
								}
								bool @checked;
								ObjectId objectId;
								Viewport viewport;
								if (!(@checked = this.RadioButton1.Checked))
								{
									this.TextBox1.AppendText(string.Concat(new string[]
									{
										<Module>.smethod_6<string>(-725703163),
										text5,
										<Module>.smethod_2<string>(501397313),
										CS$<>8__locals1.$VB$Local_FrameInfo_List.Count.ToString(),
										<Module>.smethod_6<string>(373171436)
									}));
									if (CS$<>8__locals1.$VB$Local_j % 5 == 0)
									{
										base.Update();
									}
									if (this.ProgressBar1.Value <= this.ProgressBar1.Maximum)
									{
										this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
									}
									using (Transaction transaction4 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
									{
										if (LayoutManager.Current.LayoutExists(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].LayoutName))
										{
											SecondarySubFunction_AutoCAD.Delete_Layout_and_Rename_beforeDeleting(transaction4, new string[] { CS$<>8__locals1.$VB$Local_FrameInfo_List[0].LayoutName }, this.CheckBox10.Checked);
										}
										string text19;
										objectId = SecondarySubFunction_AutoCAD.Import_Layout_From_Template_To_Current_Drawing(SecondarySubFunction_AutoCAD.ThisDwg, this.TemplateFullPath, this.ComboBox01.Text, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].LayoutName, ref text19);
										if (Operators.CompareString(text19, this.current_MeasurementSystem, false) != 0)
										{
											string[] array6 = new string[]
											{
												string.Format(<Module>.smethod_5<string>(270625165), this.ComboBox01.Text, <Module>.smethod_4<string>(1695926836)),
												string.Format(<Module>.smethod_2<string>(-1555964491), this.ComboBox01.Text, <Module>.smethod_6<string>(1791273171)),
												string.Format(<Module>.smethod_3<string>(654088089), this.ComboBox01.Text, <Module>.smethod_4<string>(1695926836)),
												string.Format(<Module>.smethod_2<string>(-1955579447), this.ComboBox01.Text, <Module>.smethod_2<string>(1426577354)),
												string.Format(<Module>.smethod_6<string>(51064028), this.ComboBox01.Text, <Module>.smethod_2<string>(1426577354)),
												string.Format(<Module>.smethod_2<string>(1380073693), this.ComboBox01.Text, <Module>.smethod_6<string>(1791273171)),
												string.Format(<Module>.smethod_4<string>(-735205246), this.ComboBox01.Text, <Module>.smethod_4<string>(1695926836))
											};
											MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show(array6[this.LanguageIDNumber], <Module>.smethod_2<string>(1882226435), MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
											if (messageBoxResult == MessageBoxResult.No)
											{
												return;
											}
										}
										LayoutManager.Current.SetCurrentLayoutId(objectId);
										transaction4.Commit();
									}
									using (Transaction transaction5 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
									{
										Layout layout = (Layout)transaction5.GetObject(objectId, 1);
										if (this.ViewportCenterDic.ContainsKey(num))
										{
											viewport = SecondarySubFunction_AutoCAD.Get_Viewport_From_Layout(transaction5, layout.LayoutName, SecondarySubFunction_AutoCAD.ThisDwg.Database, this.ViewportCenterDic[num], true);
										}
										else
										{
											viewport = SecondarySubFunction_AutoCAD.Get_Largest_Viewport_From_Layout(transaction5, layout, true);
										}
										if (viewport != null)
										{
											if (!viewport.IsWriteEnabled)
											{
												viewport = (Viewport)transaction5.GetObject(viewport.Id, 1);
											}
											Entity entity = viewport;
											string text20 = text4;
											Transaction transaction3 = transaction5;
											SecondarySubFunction_AutoCAD.Set_Layer(ref entity, text20, ref transaction3);
											viewport = (Viewport)entity;
											if (!this.CheckBox12.Checked)
											{
												viewport.ResizeViewport(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelHeight, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelWidth, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].dblViewPortCustomScale, default(Vector3d));
											}
											else
											{
												viewport.ResizeViewport(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelHeight, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelWidth, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].fitScale, new Vector3d(0.0, 0.0, 0.0));
											}
											viewport.FitContentToViewport_V2(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ViewportModel_Extent, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].Rotation_Angle);
											if (!this.CheckBox9.Checked)
											{
												if (text.Length <= 0 || plotSettings == null)
												{
													if (!layout.IsWriteEnabled)
													{
														layout = (Layout)transaction5.GetObject(layout.Id, 1);
													}
													PlotSettingsValidator.Current.SetPlotWindowArea(layout, SecondarySubFunction_AutoCAD.WCS_To_PaperDCS(viewport.GetBoundingBox()));
													PlotSettingsValidator.Current.SetPlotType(layout, 4);
													PlotSettingsValidator.Current.SetPlotCentered(layout, true);
												}
												else
												{
													layout.PlotSettingsName = text;
													layout.CopyFrom(plotSettings);
													PlotSettingsValidator.Current.SetPlotType(layout, 5);
													int num21 = Conversions.ToInteger(Autodesk.AutoCAD.ApplicationServices.Core.Application.GetSystemVariable(<Module>.smethod_3<string>(1266919854)));
													if (num21 == 1)
													{
														PlotSettingsValidator.Current.SetPlotOrigin(layout, new Point2d(0.0, 0.0));
													}
													else
													{
														PlotSettingsValidator.Current.SetPlotOrigin(layout, Plot_SecondarySubFunction.Plot_Offset_Calibration(ref layout, unchecked(new Point2d(-point2d.X, -point2d.Y))));
													}
													PlotSettingsValidator.Current.SetZoomToPaperOnUpdate(layout, true);
												}
											}
											if (text10.Length > 0)
											{
												SecondarySubFunction_AutoCAD.Set_Viewport_Annotation_Scale(transaction5, viewport, text10);
											}
											if (!viewport.On)
											{
												viewport.On = true;
											}
											viewport.Locked = true;
										}
										transaction5.Commit();
										goto IL_196B;
									}
								}
								if (@checked)
								{
									try
									{
										ObjectId @null = ObjectId.Null;
										this.TextBox1.AppendText(string.Concat(new string[]
										{
											<Module>.smethod_4<string>(1619879930),
											text5,
											<Module>.smethod_4<string>(-1820506467),
											CS$<>8__locals1.$VB$Local_FrameInfo_List.Count.ToString(),
											<Module>.smethod_5<string>(-192709215)
										}));
										if (CS$<>8__locals1.$VB$Local_j % 5 == 0)
										{
											base.Update();
										}
										if (this.ProgressBar1.Value <= this.ProgressBar1.Maximum)
										{
											this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
										}
										using (Transaction transaction6 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
										{
											if (LayoutManager.Current.LayoutExists(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].LayoutName))
											{
												SecondarySubFunction_AutoCAD.Delete_Layout_and_Rename_beforeDeleting(transaction6, new string[] { CS$<>8__locals1.$VB$Local_FrameInfo_List[0].LayoutName }, this.CheckBox10.Checked);
											}
											objectId = SecondarySubFunction_AutoCAD.Create_Layout_byName_V2(transaction6, SecondarySubFunction_AutoCAD.ThisDwg, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].LayoutName, true, ref @null);
											transaction6.Commit();
										}
										unchecked
										{
											using (Transaction transaction7 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
											{
												Layout layout = (Layout)transaction7.GetObject(objectId, 1);
												if (@null != ObjectId.Null)
												{
													viewport = (Viewport)transaction7.GetObject(@null, 1);
												}
												Entity entity = viewport;
												string text21 = text4;
												Transaction transaction3 = transaction7;
												SecondarySubFunction_AutoCAD.Set_Layer(ref entity, text21, ref transaction3);
												viewport = (Viewport)entity;
												if (this.CheckBox12.Checked)
												{
													viewport.ResizeViewport(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelHeight, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelWidth, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].fitScale, new Vector3d(0.0, 0.0, 0.0));
												}
												else
												{
													viewport.ResizeViewport(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelHeight, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelWidth, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].dblViewPortCustomScale, new Vector3d(0.0, 0.0, 0.0));
												}
												viewport.FitContentToViewport_V2(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ViewportModel_Extent, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].Rotation_Angle);
												viewport.Move(viewport.CenterPoint, new Point3d((x / 2.0 + (array2[2] - array2[3]) / 2.0) / num4, (y / 2.0 + (array2[1] - array2[0]) / 2.0) / num4, 0.0), null);
												if (text.Length <= 0 || plotSettings == null)
												{
													if (!layout.IsWriteEnabled)
													{
														layout = (Layout)transaction7.GetObject(layout.Id, 1);
													}
													PlotSettingsValidator.Current.SetPlotWindowArea(layout, SecondarySubFunction_AutoCAD.WCS_To_PaperDCS(viewport.GetBoundingBox()));
													PlotSettingsValidator.Current.SetPlotType(layout, 4);
													PlotSettingsValidator.Current.SetPlotCentered(layout, true);
												}
												else
												{
													layout.PlotSettingsName = text;
													layout.CopyFrom(plotSettings);
													PlotSettingsValidator.Current.SetPlotType(layout, 5);
													int num22 = Conversions.ToInteger(Autodesk.AutoCAD.ApplicationServices.Core.Application.GetSystemVariable(<Module>.smethod_3<string>(1266919854)));
													if (num22 != 1)
													{
														PlotSettingsValidator.Current.SetPlotOrigin(layout, Plot_SecondarySubFunction.Plot_Offset_Calibration(ref layout, new Point2d(-point2d.X, -point2d.Y)));
													}
													else
													{
														PlotSettingsValidator.Current.SetPlotOrigin(layout, new Point2d(0.0, 0.0));
													}
													PlotSettingsValidator.Current.SetZoomToPaperOnUpdate(layout, true);
												}
												if (layout.TabSelected)
												{
													NTCL.ThisDrawing.Application.ZoomWindow(viewport);
													NTCL.ThisDrawing.Application.ZoomCenter(0.5, SecondarySubFunction_AutoCAD.ed);
												}
												if (text10.Length > 0)
												{
													SecondarySubFunction_AutoCAD.Set_Viewport_Annotation_Scale(transaction7, viewport, text10);
												}
												viewport.On = true;
												viewport.Locked = true;
												if (flag2)
												{
													NTCL_CAD00810.insert_Title_Block_at_Viewport(transaction7, new Viewport[] { viewport }.ToList<Viewport>(), text7, x / num4, y / num4, layout.BlockTableRecordId, text3, array2[0] / num4, array2[1] / num4, array2[2] / num4, array2[3] / num4);
												}
												transaction7.Commit();
											}
										}
									}
									catch (Exception ex6)
									{
									}
								}
								IL_196B:
								if (objectId != ObjectId.Null)
								{
									try
									{
										Layout layout;
										using (Transaction transaction8 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
										{
											layout = (Layout)transaction8.GetObject(objectId, 1);
											Viewport viewport2 = SecondarySubFunction_AutoCAD.Get_Layout_special_Viewport(transaction8, layout);
											if (viewport2 != null)
											{
												viewport2 = (Viewport)transaction8.GetObject(viewport2.Id, 1);
												SecondarySubFunction_AutoCAD.Set_Layout_Special_Viewport_AnnotationScale(transaction8, viewport2, annotationScale);
											}
											transaction8.Commit();
										}
										ObjectId[] array8;
										if (CS$<>8__locals1.$VB$Local_FrameInfo_List.Count > 1)
										{
											using (Transaction transaction9 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
											{
												layout = (Layout)transaction9.GetObject(objectId, 1);
												this.TextBox1.AppendText(<Module>.smethod_2<string>(1426577354) + string.Format(<Module>.smethod_2<string>(331233347), layout.LayoutName));
												string[] array7 = new string[CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 2 + 1];
												NTCL_CAD00810._Closure$__864-0 CS$<>8__locals4 = CS$<>8__locals1;
												int num23 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 1;
												CS$<>8__locals4.$VB$Local_j = 0;
												while (CS$<>8__locals1.$VB$Local_j <= num23)
												{
													if (CS$<>8__locals1.$VB$Local_j > 0)
													{
														array7[CS$<>8__locals1.$VB$Local_j - 1] = CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].LayoutName;
													}
													CS$<>8__locals1.$VB$Local_j++;
												}
												CS$<>8__locals1.$VB$Local_FrameInfo_List[0].LayoutName = layout.LayoutName;
												SecondarySubFunction_AutoCAD.Delete_Layout_and_Rename_beforeDeleting(transaction9, array7, this.CheckBox10.Checked);
												if (Autodesk.AutoCAD.ApplicationServices.Core.Application.Version.Major >= 25)
												{
													array8 = SecondarySubFunction_AutoCAD.Copy_Layout_In_A_Drawing_V4(transaction9, SecondarySubFunction_AutoCAD.ThisDwg, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].LayoutName, array7, this.ProgressBar1, this.TextBox1);
												}
												else
												{
													array8 = SecondarySubFunction_AutoCAD.Copy_Layout_In_A_Drawing_V3(transaction9, SecondarySubFunction_AutoCAD.ThisDwg, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].LayoutName, array7, this.ProgressBar1, this.TextBox1);
												}
												if (array8 == null || array8.Length < 1)
												{
													this.TextBox1.AppendText(<Module>.smethod_3<string>(49797539) + string.Format(<Module>.smethod_4<string>(225699495), CS$<>8__locals1.$VB$Local_FrameInfo_List[0].LayoutName));
													return;
												}
												transaction9.Commit();
											}
										}
										NTCL_CAD00810._Closure$__864-0 CS$<>8__locals5 = CS$<>8__locals1;
										int num24 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 1;
										CS$<>8__locals5.$VB$Local_j = 0;
										while (CS$<>8__locals1.$VB$Local_j <= num24)
										{
											using (Transaction transaction10 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
											{
												if (CS$<>8__locals1.$VB$Local_j != 0)
												{
													this.TextBox1.AppendText(string.Concat(new string[]
													{
														<Module>.smethod_4<string>(1619879930),
														text5,
														<Module>.smethod_3<string>(571769033),
														(CS$<>8__locals1.$VB$Local_j + 1).ToString(),
														<Module>.smethod_2<string>(-1184848135),
														CS$<>8__locals1.$VB$Local_FrameInfo_List.Count.ToString(),
														<Module>.smethod_4<string>(1920545009)
													}));
													if (CS$<>8__locals1.$VB$Local_j % 5 == 0)
													{
														base.Update();
													}
													if (this.ProgressBar1.Value < this.ProgressBar1.Maximum)
													{
														this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
													}
													if (CS$<>8__locals1.$VB$Local_j > 0)
													{
														objectId = array8[CS$<>8__locals1.$VB$Local_j - 1];
														layout = (Layout)transaction10.GetObject(objectId, 1);
													}
													viewport = SecondarySubFunction_AutoCAD.Get_Largest_Viewport_From_Layout(transaction10, layout, true);
													if (viewport != null)
													{
														if (!viewport.IsWriteEnabled)
														{
															viewport = (Viewport)transaction10.GetObject(viewport.Id, 1);
														}
														Entity entity = viewport;
														string text22 = text4;
														Transaction transaction3 = transaction10;
														SecondarySubFunction_AutoCAD.Set_Layer(ref entity, text22, ref transaction3);
														viewport = (Viewport)entity;
														if (this.CheckBox12.Checked)
														{
															viewport.ResizeViewport(CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ModelHeight, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ModelWidth, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].fitScale, new Vector3d(0.0, 0.0, 0.0));
														}
														else
														{
															viewport.ResizeViewport(CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ModelHeight, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ModelWidth, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].dblViewPortCustomScale, new Vector3d(0.0, 0.0, 0.0));
														}
														viewport.FitContentToViewport_V2(CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ViewportModel_Extent, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].Rotation_Angle);
														transaction10.Commit();
													}
												}
											}
											CS$<>8__locals1.$VB$Local_j++;
										}
									}
									catch (Exception ex7)
									{
									}
								}
							}
							try
							{
								List<string> list3 = new List<string>();
								this.ListBox1.Items.Clear();
								NTCL_CAD00810._Closure$__864-0 CS$<>8__locals6 = CS$<>8__locals1;
								int num25 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 1;
								CS$<>8__locals6.$VB$Local_j = 0;
								while (CS$<>8__locals1.$VB$Local_j <= num25)
								{
									list3.Add(CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].LayoutName);
									CS$<>8__locals1.$VB$Local_j++;
								}
								if (list3.Count > 0)
								{
									this.ListBox1.Items.AddRange(list3.ToArray());
								}
								this.LayoutSourcePath = SecondarySubFunction_AutoCAD.ThisDwg.Name;
								if (!this.TabControl1.Visible)
								{
									this.Button16_Click(this.Button16, new EventArgs());
								}
								if (Operators.CompareString(this.TabControl1.SelectedTab.Name, this.TabPage2.Name, false) != 0)
								{
									this.TabControl1.SelectedTab = this.TabPage2;
								}
							}
							catch (Exception ex8)
							{
							}
							try
							{
								preferences.Display.LayoutCreateViewport = layoutCreateViewport;
								preferences.Display.LayoutShowPlotSetup = layoutShowPlotSetup;
								Autodesk.AutoCAD.ApplicationServices.Core.Application.SetSystemVariable(<Module>.smethod_6<string>(-261517183), num20);
								if (LayoutManager.Current.LayoutExists(currentLayout) && Operators.CompareString(LayoutManager.Current.CurrentLayout, currentLayout, false) != 0)
								{
									SecondarySubFunction_AutoCAD.ThisDrawingVBA.SendCommand(<Module>.smethod_5<string>(1912301123) + currentLayout + <Module>.smethod_4<string>(696764833));
								}
								this.LastMode = 1;
								this.ProgressBar1.Value = this.ProgressBar1.Maximum;
								this.TextBox1.AppendText(<Module>.smethod_2<string>(-947057989));
							}
							catch (Exception ex9)
							{
								this.TextBox1.AppendText(<Module>.smethod_5<string>(-1424657452));
							}
							this.TextBox1.AppendText(<Module>.smethod_5<string>(1387217144) + DateTime.Now.ToString() + <Module>.smethod_2<string>(1999059917));
						}
					}
				}
			}
			catch (Exception ex10)
			{
			}
			finally
			{
				base.Show();
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00033420 File Offset: 0x00031620
		private void ToolStrip3_FrameInit1_Click_MultiMode(object sender, EventArgs e, DBObjectCollection preFrameCol = null)
		{
			try
			{
				NTCL_CAD00810._Closure$__865-0 CS$<>8__locals1 = new NTCL_CAD00810._Closure$__865-0(CS$<>8__locals1);
				if (SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					SecondarySubFunction_AutoCAD.oCadDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					AnnotationScale annotationScale = SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Object_By_Scale_Value(1.0, SecondarySubFunction_AutoCAD.ThisDwg.Database);
					<Module>.smethod_3<string>(2115456144);
					string text = this.strLAFrameLayer;
					string text2 = this.strViewportLayer;
					bool flag;
					if (!this.RadioButton2.Checked || !File.Exists(this.TemplateFullPath))
					{
						this.RadioButton1.Checked = true;
					}
					else
					{
						flag = true;
					}
					string text3;
					if (flag)
					{
						if (this.ComboBox01.Items.IndexOf(this.ComboBox01.Text) < 0)
						{
							string[] array = new string[]
							{
								string.Format(<Module>.smethod_4<string>(-1110272863), <Module>.smethod_3<string>(49797539)),
								string.Format(<Module>.smethod_6<string>(353669391), <Module>.smethod_5<string>(1018278720)),
								string.Format(<Module>.smethod_2<string>(1808736507), <Module>.smethod_2<string>(1426577354)),
								string.Format(<Module>.smethod_2<string>(-203862202), <Module>.smethod_3<string>(49797539)),
								string.Format(<Module>.smethod_2<string>(-1676921155), <Module>.smethod_5<string>(1018278720)),
								string.Format(<Module>.smethod_5<string>(-552399287), <Module>.smethod_4<string>(1695926836)),
								string.Format(<Module>.smethod_5<string>(1209307351), <Module>.smethod_4<string>(1695926836))
							};
							System.Windows.MessageBox.Show(array[this.LanguageIDNumber], <Module>.smethod_2<string>(1882226435), MessageBoxButton.OK, MessageBoxImage.Exclamation);
							this.ComboBox01.BackColor = Color.LightSalmon;
							return;
						}
						text3 = this.ComboBox01.Text;
					}
					double num;
					double num2;
					double num3;
					try
					{
						if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_6<string>(1420045222), false) == 0)
						{
							num = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
							num2 = 1.0 / SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 1000.0);
							num3 = 1.0;
						}
						else
						{
							num = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
							num2 = 1.0 / (SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 100.0) * 12.0);
							num3 = 25.4;
						}
					}
					catch (Exception ex)
					{
						if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_3<string>(1643160128), false) == 0)
						{
							num2 = 0.001;
						}
						else
						{
							num2 = 0.0008333333333333334;
						}
					}
					string text4;
					try
					{
						text4 = SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Name_By_Scale_Value(num2 / num, SecondarySubFunction_AutoCAD.ThisDwg.Database);
						if (text4.Length < 1)
						{
							if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_5<string>(-685548805), false) != 0)
							{
								text4 = <Module>.smethod_4<string>(-277754765) + this.ComboBox02.Text;
							}
							else
							{
								text4 = <Module>.smethod_5<string>(-1941196523) + this.ComboBox02.Text + <Module>.smethod_6<string>(-1009565180);
							}
							SecondarySubFunction_AutoCAD.Add_Annotation_Scale_Civil3D(text4, num2, this.current_MeasurementSystem, false);
						}
						else
						{
							SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Object_By_Scale_Value(num2 / num, SecondarySubFunction_AutoCAD.ThisDwg.Database);
						}
					}
					catch (Exception ex2)
					{
						text4 = "";
					}
					Conversions.ToInteger(this.ComboBox08.Text);
					SortedDictionary<int, List<Model_Frame_Info>> sortedDictionary = new SortedDictionary<int, List<Model_Frame_Info>>();
					int num4 = int.MaxValue;
					int num5 = int.MinValue;
					double[] array2 = new double[4];
					MediaBounds mediaBounds = this.SinglePaperBoundListDic[this.ComboBox04.Text];
					double x = mediaBounds.PageSize.X;
					double y = mediaBounds.PageSize.Y;
					Plot_SecondarySubFunction.Plot_Offset_Read_From_PaperBound(mediaBounds);
					if (y <= x)
					{
						this.ComboBox06.SelectedIndex = 1;
					}
					else
					{
						this.ComboBox06.SelectedIndex = 0;
					}
					array2[0] = Conversions.ToDouble(this.TextBox_Gap_Top.Text) * num3;
					array2[1] = Conversions.ToDouble(this.TextBox_Gap_Bottom.Text) * num3;
					array2[2] = Conversions.ToDouble(this.TextBox_Gap_Left.Text) * num3;
					array2[3] = Conversions.ToDouble(this.TextBox_Gap_Right.Text) * num3;
					string currentLayout = LayoutManager.Current.CurrentLayout;
					checked
					{
						AcadPreferences preferences;
						bool layoutCreateViewport;
						bool layoutShowPlotSetup;
						int num20;
						int num23;
						using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
						{
							using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
							{
								string text5 = text2;
								short num6 = 34;
								Transaction transaction2 = transaction;
								SecondarySubFunction_AutoCAD.Layer_Create(text5, num6, ref transaction2, this.RadioButton1.Checked, false, null);
								string text6 = text;
								short num7 = 31;
								transaction2 = transaction;
								SecondarySubFunction_AutoCAD.Layer_Create(text6, num7, ref transaction2, true, false, null);
								TypedValue[] array3 = new TypedValue[2];
								array3.SetValue(new TypedValue(0, <Module>.smethod_5<string>(1939770598)), 0);
								array3.SetValue(new TypedValue(67, 0), 1);
								SelectionFilter selectionFilter = new SelectionFilter(array3);
								DBObjectCollection dbobjectCollection;
								if (preFrameCol == null)
								{
									transaction2 = transaction;
									dbobjectCollection = SecondarySubFunction_AutoCAD.SelectAll(ref transaction2, false, selectionFilter, this.DefaultPlotAreaBlockName);
								}
								else
								{
									dbobjectCollection = preFrameCol;
								}
								if (dbobjectCollection == null || dbobjectCollection.Count < 1)
								{
									string[] array4 = new string[]
									{
										<Module>.smethod_6<string>(441639498),
										<Module>.smethod_2<string>(270755015),
										<Module>.smethod_4<string>(380139102),
										<Module>.smethod_3<string>(-147307296),
										<Module>.smethod_4<string>(1704140971),
										<Module>.smethod_2<string>(511477035),
										<Module>.smethod_6<string>(-1160565774)
									};
									System.Windows.MessageBox.Show(array4[this.LanguageIDNumber], <Module>.smethod_2<string>(1882226435), MessageBoxButton.OK, MessageBoxImage.Exclamation);
									this.Button12.BackColor = Color.LightSalmon;
									this.Button12.ForeColor = Color.Black;
									return;
								}
								try
								{
									foreach (int num8 in this.ViewportCenterDic.Keys)
									{
										if (this.ViewportSizeScaleDic != null && this.ViewportSizeScaleDic.ContainsKey(num8))
										{
											num2 = unchecked(this.ViewportSizeScaleDic[num8].Z * num);
										}
										try
										{
											text4 = SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Name_By_Scale_Value(num2 / num, SecondarySubFunction_AutoCAD.ThisDwg.Database);
											if (text4.Length >= 1)
											{
												SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Object_By_Scale_Value(num2 / num, SecondarySubFunction_AutoCAD.ThisDwg.Database);
											}
											else
											{
												if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_3<string>(-954734588), false) == 0)
												{
													text4 = <Module>.smethod_4<string>(-1986916563) + this.ComboBox02.Text + <Module>.smethod_6<string>(-1009565180);
												}
												else
												{
													text4 = <Module>.smethod_4<string>(-277754765) + this.ComboBox02.Text;
												}
												SecondarySubFunction_AutoCAD.Add_Annotation_Scale_Civil3D(text4, num2, this.current_MeasurementSystem, false);
											}
											goto IL_6E0;
										}
										catch (Exception ex3)
										{
											text4 = "";
											goto IL_6E0;
										}
										IL_67A:
										if (CS$<>8__locals1.$VB$Local_FrameInfo_List.Count < 1)
										{
											continue;
										}
										sortedDictionary[num8] = CS$<>8__locals1.$VB$Local_FrameInfo_List;
										if (num4 > CS$<>8__locals1.$VB$Local_FrameInfo_List.Count)
										{
											num4 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count;
										}
										if (num5 < CS$<>8__locals1.$VB$Local_FrameInfo_List.Count)
										{
											num5 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count;
											continue;
										}
										continue;
										IL_6E0:
										CS$<>8__locals1.$VB$Local_FrameInfo_List = this.init_Frame_Info_from_Rectangle_Block(transaction, num8, dbobjectCollection, num2, num, new Point3d(double.NaN, 0.0, 0.0), true, 0.0, 0.0);
										if (CS$<>8__locals1.$VB$Local_FrameInfo_List != null)
										{
											goto IL_67A;
										}
									}
								}
								finally
								{
									SortedDictionary<int, Point3d>.KeyCollection.Enumerator enumerator;
									((IDisposable)enumerator).Dispose();
								}
								string text7 = this.ComboBox6.Text;
								int num9 = -1;
								int.TryParse(this.ComboBox19.Text, out num9);
								bool flag2 = this.ViewportCenterDic.ContainsKey(num9) && this.CheckBox7.Checked && SecondarySubFunction_AutoCAD.Is_Block_Exist(text7, transaction);
								BlockTableRecord blockTableRecord = (BlockTableRecord)transaction.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database), 1);
								if (flag2)
								{
									CS$<>8__locals1.$VB$Local_FrameInfo_List = sortedDictionary[num9];
									TypedValue[] array5 = new TypedValue[3];
									array5.SetValue(new TypedValue(0, <Module>.smethod_6<string>(1677759269)), 0);
									array5.SetValue(new TypedValue(8, this.strNorthBlockLayer), 1);
									array5.SetValue(new TypedValue(67, 0), 2);
									SelectionFilter selectionFilter2 = new SelectionFilter(array5);
									transaction2 = transaction;
									DBObjectCollection dbobjectCollection2 = SecondarySubFunction_AutoCAD.SelectAll(ref transaction2, true, selectionFilter2);
									List<BlockReference> list = dbobjectCollection2.ToListBlockRef();
									NTCL_CAD00810._Closure$__865-0 CS$<>8__locals2 = CS$<>8__locals1;
									int num10 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 1;
									CS$<>8__locals2.$VB$Local_j = 0;
									while (CS$<>8__locals1.$VB$Local_j <= num10)
									{
										if (list != null)
										{
											for (;;)
											{
												BlockReference blockReference = list.FirstOrDefault((CS$<>8__locals1.$I0 != null) ? CS$<>8__locals1.$I0 : (CS$<>8__locals1.$I0 = (BlockReference n) => SecondarySubFunction_AutoCAD.Is_Point_Inside_Polygon_V2(n.Position, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].Frame_Coord)));
												if (blockReference == null)
												{
													break;
												}
												list.Remove(blockReference);
												if (!blockReference.IsWriteEnabled)
												{
													blockReference = (BlockReference)transaction.GetObject(blockReference.Id, 1);
												}
												blockReference.Erase();
											}
										}
										BlockReference blockReference2;
										if (!(blockTableRecord.Id == SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database)))
										{
											Point3d northBLock_Insertion_Point = CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].NorthBLock_Insertion_Point;
											string text8 = text7;
											double num11 = 1.0;
											double num12 = 1.0;
											double num13 = 1.0;
											double num14 = 0.0;
											transaction2 = transaction;
											BlockTable blockTable = null;
											blockReference2 = PaperSpace.InsertBlock2(northBLock_Insertion_Point, text8, num11, num12, num13, num14, ref transaction2, ref blockTableRecord, ref blockTable);
										}
										else
										{
											Point3d northBLock_Insertion_Point2 = CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].NorthBLock_Insertion_Point;
											string text9 = text7;
											double num15 = 1.0;
											double num16 = 1.0;
											double num17 = 1.0;
											double num18 = 0.0;
											transaction2 = transaction;
											BlockTable blockTable = null;
											blockReference2 = ModelSpace.InsertBlock2(northBLock_Insertion_Point2, text9, num15, num16, num17, num18, ref transaction2, ref blockTableRecord, ref blockTable);
										}
										if (blockReference2 != null)
										{
											Entity entity = blockReference2;
											string text10 = this.strNorthBlockLayer;
											transaction2 = null;
											SecondarySubFunction_AutoCAD.Set_Layer(ref entity, text10, ref transaction2);
											blockReference2 = (BlockReference)entity;
											Extents3d extents3d = blockReference2.GeometryExtentsBestFit();
											Vector3d vector3d = extents3d.MaxPoint - extents3d.MinPoint;
											double num19 = unchecked(0.08 * (CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].Frame_Coord[0] - CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].Frame_Coord[2]).Length) / vector3d.Length;
											blockReference2.Scale(transaction, num19, blockReference2.Position);
										}
										CS$<>8__locals1.$VB$Local_j++;
									}
								}
								transaction.Commit();
							}
							preferences = SecondarySubFunction_AutoCAD.AcadApp.Preferences;
							layoutCreateViewport = preferences.Display.LayoutCreateViewport;
							layoutShowPlotSetup = preferences.Display.LayoutShowPlotSetup;
							num20 = Conversions.ToInteger(Autodesk.AutoCAD.ApplicationServices.Core.Application.GetSystemVariable(<Module>.smethod_4<string>(-346055154)));
							preferences.Display.LayoutCreateViewport = false;
							preferences.Display.LayoutShowPlotSetup = false;
							Autodesk.AutoCAD.ApplicationServices.Core.Application.SetSystemVariable(<Module>.smethod_2<string>(1085700164), 1);
							if (SecondarySubFunction_AutoCAD.Is_in_ModelSpace_or_PaperSpace() == 2)
							{
								SecondarySubFunction_AutoCAD.Switch_To_PaperSpace();
							}
							this.ProgressBar1.Maximum = num5 * sortedDictionary.Count + 5;
							this.ProgressBar1.Value = 2;
							if (!this.Form_ExtendedStatus)
							{
								this.Button55_Click(this.Button55, new EventArgs());
							}
							NTCL_CAD00810._Closure$__865-0 CS$<>8__locals3 = CS$<>8__locals1;
							int num21 = num4 - 1;
							CS$<>8__locals3.$VB$Local_j = 0;
							while (CS$<>8__locals1.$VB$Local_j <= num21)
							{
								int $VB$Local_j = CS$<>8__locals1.$VB$Local_j;
								if ($VB$Local_j == 0)
								{
									goto IL_DE5;
								}
								ObjectId objectId;
								if (objectId != ObjectId.Null)
								{
									using (Transaction transaction3 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
									{
										this.TextBox1.AppendText(string.Concat(new string[]
										{
											<Module>.smethod_3<string>(-1495537179),
											Conversions.ToString(CS$<>8__locals1.$VB$Local_j + 1),
											<Module>.smethod_6<string>(-1078033242),
											num4.ToString(),
											<Module>.smethod_6<string>(373171436)
										}));
										if (CS$<>8__locals1.$VB$Local_j % 5 == 0)
										{
											base.Update();
										}
										if (this.ProgressBar1.Value < this.ProgressBar1.Maximum)
										{
											this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
										}
										ObjectId[] array6;
										objectId = array6[CS$<>8__locals1.$VB$Local_j - 1];
										Layout layout = (Layout)transaction3.GetObject(objectId, 1);
										try
										{
											foreach (int num22 in sortedDictionary.Keys)
											{
												Point3d point3d = this.ViewportCenterDic[num22];
												Model_Frame_Info model_Frame_Info = sortedDictionary[num22][CS$<>8__locals1.$VB$Local_j];
												Viewport viewport = SecondarySubFunction_AutoCAD.Get_Viewport_From_Layout(transaction3, layout, SecondarySubFunction_AutoCAD.ThisDwg.Database, this.ViewportCenterDic[num22]);
												if (viewport != null)
												{
													if (!viewport.IsWriteEnabled)
													{
														viewport = (Viewport)transaction3.GetObject(viewport.Id, 1);
													}
													viewport.ResizeViewport(model_Frame_Info.ModelHeight, model_Frame_Info.ModelWidth, model_Frame_Info.dblViewPortCustomScale, default(Vector3d));
													viewport.FitContentToViewport_V2(model_Frame_Info.ViewportModel_Extent, model_Frame_Info.Rotation_Angle);
												}
											}
										}
										finally
										{
											SortedDictionary<int, List<Model_Frame_Info>>.KeyCollection.Enumerator enumerator2;
											((IDisposable)enumerator2).Dispose();
										}
										transaction3.Commit();
										goto IL_128D;
									}
									goto IL_DE5;
								}
								IL_128D:
								CS$<>8__locals1.$VB$Local_j++;
								continue;
								IL_DE5:
								this.TextBox1.AppendText(<Module>.smethod_5<string>(-1208195081) + num4.ToString() + <Module>.smethod_6<string>(373171436));
								if (CS$<>8__locals1.$VB$Local_j % 5 == 0)
								{
									base.Update();
								}
								if (this.ProgressBar1.Value <= this.ProgressBar1.Maximum)
								{
									this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
								}
								num23 = sortedDictionary.Keys.Min();
								Model_Frame_Info model_Frame_Info2 = sortedDictionary[num23][0];
								using (Transaction transaction4 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
								{
									if (LayoutManager.Current.LayoutExists(model_Frame_Info2.LayoutName))
									{
										SecondarySubFunction_AutoCAD.Delete_Layout_and_Rename_beforeDeleting(transaction4, new string[] { model_Frame_Info2.LayoutName }, this.CheckBox10.Checked);
									}
									string text11;
									objectId = SecondarySubFunction_AutoCAD.Import_Layout_From_Template_To_Current_Drawing(SecondarySubFunction_AutoCAD.ThisDwg, this.TemplateFullPath, text3, model_Frame_Info2.LayoutName, ref text11);
									LayoutManager.Current.SetCurrentLayoutId(objectId);
									transaction4.Commit();
								}
								using (Transaction transaction5 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
								{
									Layout layout = (Layout)transaction5.GetObject(objectId, 1);
									try
									{
										foreach (int num22 in sortedDictionary.Keys)
										{
											Point3d point3d2 = this.ViewportCenterDic[num22];
											Model_Frame_Info model_Frame_Info3 = sortedDictionary[num22][CS$<>8__locals1.$VB$Local_j];
											Viewport viewport2 = SecondarySubFunction_AutoCAD.Get_Viewport_From_Layout(transaction5, layout, SecondarySubFunction_AutoCAD.ThisDwg.Database, this.ViewportCenterDic[num22]);
											if (viewport2 != null)
											{
												if (!viewport2.IsWriteEnabled)
												{
													viewport2 = (Viewport)transaction5.GetObject(viewport2.Id, 1);
												}
												NTCL.ThisDrawing.Application.ZoomWindow(viewport2);
												NTCL.ThisDrawing.Application.ZoomCenter(0.5, SecondarySubFunction_AutoCAD.ed);
												Entity entity = viewport2;
												string text12 = text2;
												Transaction transaction2 = transaction5;
												SecondarySubFunction_AutoCAD.Set_Layer(ref entity, text12, ref transaction2);
												viewport2 = (Viewport)entity;
												viewport2.ResizeViewport(model_Frame_Info3.ModelHeight, model_Frame_Info3.ModelWidth, model_Frame_Info3.dblViewPortCustomScale, default(Vector3d));
												viewport2.FitContentToViewport_V2(model_Frame_Info3.ViewportModel_Extent, model_Frame_Info3.Rotation_Angle);
												if (text4.Length > 0)
												{
													SecondarySubFunction_AutoCAD.Set_Viewport_Annotation_Scale(transaction5, viewport2, text4);
												}
												if (!viewport2.On)
												{
													viewport2.On = true;
												}
												viewport2.Locked = true;
											}
										}
									}
									finally
									{
										SortedDictionary<int, List<Model_Frame_Info>>.KeyCollection.Enumerator enumerator3;
										((IDisposable)enumerator3).Dispose();
									}
									transaction5.Commit();
								}
								if (!(objectId != ObjectId.Null))
								{
									goto IL_128D;
								}
								using (Transaction transaction6 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
								{
									Layout layout = (Layout)transaction6.GetObject(objectId, 1);
									Viewport viewport3 = SecondarySubFunction_AutoCAD.Get_Layout_special_Viewport(transaction6, layout);
									if (viewport3 != null)
									{
										viewport3 = (Viewport)transaction6.GetObject(viewport3.Id, 1);
										SecondarySubFunction_AutoCAD.Set_Layout_Special_Viewport_AnnotationScale(transaction6, viewport3, annotationScale);
									}
									transaction6.Commit();
								}
								if (num4 > 1)
								{
									using (Transaction transaction7 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
									{
										Layout layout = (Layout)transaction7.GetObject(objectId, 1);
										this.TextBox1.AppendText(<Module>.smethod_4<string>(1695926836) + string.Format(<Module>.smethod_5<string>(-1731142833), layout.LayoutName));
										string[] array7 = new string[num4 - 2 + 1];
										int num24 = num4 - 1;
										for (int i = 0; i <= num24; i++)
										{
											if (i > 0)
											{
												array7[i - 1] = sortedDictionary[num23][i].LayoutName;
											}
										}
										sortedDictionary[num23][0].LayoutName = layout.LayoutName;
										SecondarySubFunction_AutoCAD.Delete_Layout_and_Rename_beforeDeleting(transaction7, array7, this.CheckBox10.Checked);
										ObjectId[] array6;
										if (Autodesk.AutoCAD.ApplicationServices.Core.Application.Version.Major < 25)
										{
											array6 = SecondarySubFunction_AutoCAD.Copy_Layout_In_A_Drawing_V3(transaction7, SecondarySubFunction_AutoCAD.ThisDwg, layout.LayoutName, array7, this.ProgressBar1, this.TextBox1);
										}
										else
										{
											array6 = SecondarySubFunction_AutoCAD.Copy_Layout_In_A_Drawing_V4(transaction7, SecondarySubFunction_AutoCAD.ThisDwg, layout.LayoutName, array7, this.ProgressBar1, this.TextBox1);
										}
										if (array6 == null || array6.Length < 1)
										{
											this.TextBox1.AppendText(<Module>.smethod_2<string>(1426577354) + string.Format(<Module>.smethod_4<string>(225699495), layout.LayoutName));
											return;
										}
										transaction7.Commit();
									}
									goto IL_128D;
								}
								goto IL_128D;
							}
						}
						try
						{
							List<string> list2 = new List<string>();
							this.ListBox1.Items.Clear();
							NTCL_CAD00810._Closure$__865-0 CS$<>8__locals4 = CS$<>8__locals1;
							int num25 = num4 - 1;
							CS$<>8__locals4.$VB$Local_j = 0;
							while (CS$<>8__locals1.$VB$Local_j <= num25)
							{
								list2.Add(sortedDictionary[num23][CS$<>8__locals1.$VB$Local_j].LayoutName);
								CS$<>8__locals1.$VB$Local_j++;
							}
							if (list2.Count > 0)
							{
								this.ListBox1.Items.AddRange(list2.ToArray());
							}
							this.LayoutSourcePath = SecondarySubFunction_AutoCAD.ThisDwg.Name;
							if (!this.TabControl1.Visible)
							{
								this.Button16_Click(this.Button16, new EventArgs());
							}
							if (Operators.CompareString(this.TabControl1.SelectedTab.Name, this.TabPage2.Name, false) != 0)
							{
								this.TabControl1.SelectedTab = this.TabPage2;
							}
						}
						catch (Exception ex4)
						{
						}
						try
						{
							preferences.Display.LayoutCreateViewport = layoutCreateViewport;
							preferences.Display.LayoutShowPlotSetup = layoutShowPlotSetup;
							Autodesk.AutoCAD.ApplicationServices.Core.Application.SetSystemVariable(<Module>.smethod_5<string>(551375330), num20);
							if (LayoutManager.Current.LayoutExists(currentLayout) && Operators.CompareString(LayoutManager.Current.CurrentLayout, currentLayout, false) != 0)
							{
								SecondarySubFunction_AutoCAD.ThisDrawingVBA.SendCommand(<Module>.smethod_2<string>(-687367833) + currentLayout + <Module>.smethod_3<string>(-1304438986));
							}
							this.LastMode = 1;
							this.ProgressBar1.Value = this.ProgressBar1.Maximum;
						}
						catch (Exception ex5)
						{
						}
						this.TextBox1.AppendText(<Module>.smethod_2<string>(-947057989));
					}
				}
			}
			catch (Exception ex6)
			{
				this.TextBox1.AppendText(<Module>.smethod_3<string>(-1325829921));
			}
			finally
			{
				this.TextBox1.AppendText(<Module>.smethod_3<string>(-1212691749) + DateTime.Now.ToString() + <Module>.smethod_6<string>(-1581068788));
				base.Show();
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00034A94 File Offset: 0x00032C94
		private void ToolStrip3_FrameInit2_Click(object sender, EventArgs e)
		{
			try
			{
				NTCL_CAD00810._Closure$__866-0 CS$<>8__locals1 = new NTCL_CAD00810._Closure$__866-0(CS$<>8__locals1);
				try
				{
					if (!SecondarySubFunction_NonCAD.Time_Check(SecondarySubFunction_NonCAD.Get_License_EndDate(12000)) && Strings.InStr(Assembly.GetExecutingAssembly().Location, <Module>.smethod_4<string>(-1644237868), CompareMethod.Binary) == 0)
					{
						if (Operators.CompareString(this.current_Language, <Module>.smethod_3<string>(472342282), false) != 0)
						{
							System.Windows.MessageBox.Show(<Module>.smethod_6<string>(182871625), <Module>.smethod_4<string>(1025828671), MessageBoxButton.OK, MessageBoxImage.Asterisk);
						}
						else
						{
							System.Windows.MessageBox.Show(<Module>.smethod_6<string>(-1820489140), <Module>.smethod_3<string>(151784128), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
						return;
					}
				}
				catch (Exception ex)
				{
					return;
				}
				try
				{
					if (SecondarySubFunction_NonCAD.Get_License_Verify_Result_SubLevel(SecondarySubFunction_NonCAD.NTCL_Current_LicenseText, SecondarySubFunction_NonCAD.NTCL_Trial_Expiry_Date, SecondarySubFunction_NonCAD.NTCL_Paid_Expiry_Date, ref SecondarySubFunction_NonCAD.NTCL_Remaining_Day) == 0)
					{
						this.Text = Conversions.ToString(this.Form_LicenseStatusCaption);
						System.Windows.MessageBox.Show(SecondarySubFunction_NonCAD.SubLevel_LicenseVerify_Fail_Message(this.myLicenseTypeConst, this.current_Language, this.Form_verifyResult), <Module>.smethod_2<string>(1882226435), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						return;
					}
					if (SecondarySubFunction_NonCAD.NTCL_Remaining_Day < 14.0 && !SecondarySubFunction_NonCAD.NTCL_is_License_ONLINE)
					{
						this.Form_LicenseStatusCaption = SecondarySubFunction_NonCAD.NTCL_Remaining_Day.ToString(<Module>.smethod_4<string>(-1856885552)) + <Module>.smethod_2<string>(-540066952);
						this.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(this.Form_LicenseStatusCaption, <Module>.smethod_4<string>(-1493788424)), this.Form_BaseCaption));
					}
				}
				catch (Exception ex2)
				{
				}
				if (SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					SecondarySubFunction_AutoCAD.oCadDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					this.TextBox1.AppendText(<Module>.smethod_3<string>(1044926750) + DateTime.Now.ToString() + <Module>.smethod_4<string>(-1960863599));
					bool flag = false;
					if (!this.RadioButton1.Checked)
					{
						if (this.RadioButton5.Checked)
						{
							flag = true;
						}
						else if (this.ViewportCenterDic.Count < 2)
						{
							flag = true;
							this.RadioButton5.Checked = true;
							this.TextBox1.AppendText(<Module>.smethod_6<string>(-1800691968));
							this.TextBox1.AppendText(<Module>.smethod_5<string>(1237178794));
						}
					}
					else
					{
						flag = true;
					}
					if (flag)
					{
						this.TextBox1.AppendText(<Module>.smethod_4<string>(-695069807));
						AnnotationScale annotationScale = SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Object_By_Scale_Value(1.0, SecondarySubFunction_AutoCAD.ThisDwg.Database);
						string text = "";
						PlotRotation plotRotation = 0;
						string text2 = <Module>.smethod_3<string>(2115456144);
						string text3 = this.strLAFrameLayer;
						string text4 = this.strViewportLayer;
						bool flag2 = false;
						string text5 = this.ComboBox08.Text;
						int num = -1;
						int.TryParse(this.ComboBox08.Text, out num);
						bool flag3;
						if (!this.RadioButton2.Checked || !File.Exists(this.TemplateFullPath))
						{
							this.RadioButton1.Checked = true;
						}
						else
						{
							flag3 = true;
						}
						string text6;
						if (flag3)
						{
							if (this.ComboBox01.Items.IndexOf(this.ComboBox01.Text) < 0)
							{
								string[] array = new string[]
								{
									string.Format(<Module>.smethod_4<string>(-1110272863), <Module>.smethod_3<string>(49797539)),
									string.Format(<Module>.smethod_2<string>(-1102698026), <Module>.smethod_5<string>(1018278720)),
									string.Format(<Module>.smethod_2<string>(1808736507), <Module>.smethod_3<string>(49797539)),
									string.Format(<Module>.smethod_3<string>(1615762551), <Module>.smethod_6<string>(1791273171)),
									string.Format(<Module>.smethod_4<string>(-1048074623), <Module>.smethod_5<string>(1018278720)),
									string.Format(<Module>.smethod_3<string>(-916134898), <Module>.smethod_4<string>(1695926836)),
									string.Format(<Module>.smethod_4<string>(2113475687), <Module>.smethod_3<string>(49797539))
								};
								System.Windows.MessageBox.Show(array[this.LanguageIDNumber], <Module>.smethod_2<string>(1882226435), MessageBoxButton.OK, MessageBoxImage.Exclamation);
								this.ComboBox01.BackColor = Color.LightSalmon;
								return;
							}
							text6 = this.ComboBox01.Text;
						}
						string text7;
						if (!flag3 && this.CheckBox15.Enabled && this.CheckBox15.Checked)
						{
							text7 = this.ComboBox23.Text;
							if (SecondarySubFunction_AutoCAD.Is_Block_Exist(text7))
							{
								flag2 = true;
							}
						}
						double num2;
						double num3;
						double num4;
						try
						{
							if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_4<string>(1274621631), false) == 0)
							{
								num2 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
								num3 = 1.0 / SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 1000.0);
								num4 = 1.0;
							}
							else
							{
								num2 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
								num3 = 1.0 / (SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 100.0) * 12.0);
								num4 = 25.4;
							}
						}
						catch (Exception ex3)
						{
							if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_2<string>(482978435), false) == 0)
							{
								num3 = 0.001;
							}
							else
							{
								num3 = 0.0008333333333333334;
							}
						}
						List<double> list;
						if (this.RadioButton2.Checked)
						{
							if (this.ViewportSizeScaleDic != null && this.ViewportSizeScaleDic.ContainsKey(num))
							{
								num3 = this.ViewportSizeScaleDic[num].Z * num2;
							}
							else
							{
								Document thisDwg = SecondarySubFunction_AutoCAD.ThisDwg;
								string templateFullPath = this.TemplateFullPath;
								string text8 = text6;
								string text9 = "";
								list = SecondarySubFunction_AutoCAD.Get_Viewport_Info_From_Template_Drawing(thisDwg, templateFullPath, text8, ref text9);
								num3 = list[2] * num2;
							}
						}
						string text10;
						try
						{
							text10 = SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Name_By_Scale_Value(num3 / num2, SecondarySubFunction_AutoCAD.ThisDwg.Database);
							if (text10.Length >= 1)
							{
								SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Object_By_Scale_Value(num3 / num2, SecondarySubFunction_AutoCAD.ThisDwg.Database);
							}
							else
							{
								if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_6<string>(1771925650), false) != 0)
								{
									text10 = <Module>.smethod_6<string>(1370011458) + this.ComboBox02.Text;
								}
								else
								{
									text10 = <Module>.smethod_4<string>(-1986916563) + this.ComboBox02.Text + <Module>.smethod_4<string>(705212777);
								}
								SecondarySubFunction_AutoCAD.Add_Annotation_Scale_Civil3D(text10, num3, this.current_MeasurementSystem, false);
							}
						}
						catch (Exception ex4)
						{
							text10 = "";
						}
						if (this.ComboBox05.SelectedIndex > -1)
						{
							text2 = this.ComboBox05.Text;
						}
						this.ViewportBoundDicDic[num] = new SortedDictionary<int, Extents3d>();
						PlotSettings plotSettings;
						try
						{
							text = <Module>.smethod_4<string>(1688180319) + text5;
							using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
							{
								using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
								{
									Plot_SecondarySubFunction.PageSetup_Create(transaction, text, SecondarySubFunction_AutoCAD.ThisDwg, this.ComboBox03.Text, this.ComboBox04.Text, false, this.current_MeasurementSystem, true, ref plotSettings, plotRotation, text2);
									transaction.Commit();
								}
							}
						}
						catch (Exception ex5)
						{
						}
						double[] array2 = new double[4];
						MediaBounds mediaBounds = this.SinglePaperBoundListDic[this.ComboBox04.Text];
						double x = mediaBounds.PageSize.X;
						double y = mediaBounds.PageSize.Y;
						Point2d point2d = Plot_SecondarySubFunction.Plot_Offset_Read_From_PaperBound(mediaBounds);
						if (y > x)
						{
							this.ComboBox06.SelectedIndex = 0;
						}
						else
						{
							this.ComboBox06.SelectedIndex = 1;
						}
						array2[0] = Conversions.ToDouble(this.TextBox_Gap_Top.Text) * num4;
						array2[1] = Conversions.ToDouble(this.TextBox_Gap_Bottom.Text) * num4;
						array2[2] = Conversions.ToDouble(this.TextBox_Gap_Left.Text) * num4;
						array2[3] = Conversions.ToDouble(this.TextBox_Gap_Right.Text) * num4;
						string currentLayout = LayoutManager.Current.CurrentLayout;
						checked
						{
							AcadPreferences preferences;
							bool layoutCreateViewport;
							bool layoutShowPlotSetup;
							int num20;
							using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
							{
								using (Transaction transaction2 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
								{
									string text11 = text4;
									short num5 = 34;
									Transaction transaction3 = transaction2;
									SecondarySubFunction_AutoCAD.Layer_Create(text11, num5, ref transaction3, this.RadioButton1.Checked, false, null);
									string text12 = text3;
									short num6 = 31;
									transaction3 = transaction2;
									SecondarySubFunction_AutoCAD.Layer_Create(text12, num6, ref transaction3, true, false, null);
									string text13 = this.strNorthBlockLayer;
									short num7 = 2;
									transaction3 = transaction2;
									SecondarySubFunction_AutoCAD.Layer_Create(text13, num7, ref transaction3, true, false, null);
									TypedValue[] array3 = new TypedValue[2];
									array3.SetValue(new TypedValue(0, <Module>.smethod_4<string>(1579510682)), 0);
									array3.SetValue(new TypedValue(67, 0), 1);
									SelectionFilter selectionFilter = new SelectionFilter(array3);
									transaction3 = transaction2;
									DBObjectCollection dbobjectCollection = SecondarySubFunction_AutoCAD.SelectAll(ref transaction3, false, selectionFilter, this.DefaultPlotAreaBlockName);
									if (dbobjectCollection == null || dbobjectCollection.Count < 1)
									{
										string[] array4 = new string[]
										{
											<Module>.smethod_4<string>(85342363),
											<Module>.smethod_6<string>(-833624966),
											<Module>.smethod_2<string>(46939540),
											<Module>.smethod_6<string>(813471622),
											<Module>.smethod_4<string>(1704140971),
											<Module>.smethod_5<string>(-2014029225),
											<Module>.smethod_2<string>(-2105583969)
										};
										System.Windows.MessageBox.Show(array4[this.LanguageIDNumber], <Module>.smethod_4<string>(1025828671), MessageBoxButton.OK, MessageBoxImage.Exclamation);
										this.Button12.BackColor = Color.LightSalmon;
										this.Button12.ForeColor = Color.Black;
										return;
									}
									CS$<>8__locals1.$VB$Local_FrameInfo_List = this.init_Frame_Info_from_Rectangle_Block(transaction2, Conversions.ToInteger(text5), dbobjectCollection, num3, num2, new Point3d(double.NaN, 0.0, 0.0), true, 0.0, 0.0);
									if (CS$<>8__locals1.$VB$Local_FrameInfo_List == null || CS$<>8__locals1.$VB$Local_FrameInfo_List.Count < 1)
									{
										return;
									}
									if (list == null)
									{
										Document thisDwg2 = SecondarySubFunction_AutoCAD.ThisDwg;
										string templateFullPath2 = this.TemplateFullPath;
										string text14 = text6;
										string text9 = "";
										list = SecondarySubFunction_AutoCAD.Get_Viewport_Info_From_Template_Drawing(thisDwg2, templateFullPath2, text14, ref text9);
									}
									NTCL_CAD00810._Closure$__866-0 CS$<>8__locals2 = CS$<>8__locals1;
									int num8 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 1;
									CS$<>8__locals2.$VB$Local_j = 0;
									while (CS$<>8__locals1.$VB$Local_j <= num8)
									{
										CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].fitScale = this.Calculate_fit_Scale_FrameInfo(CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ModelWidth, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ModelHeight, new double[] { x, y }, array2, num4, this.TemplateFullPath, list);
										CS$<>8__locals1.$VB$Local_j++;
									}
									string text15 = this.ComboBox6.Text;
									int num9 = -1;
									int.TryParse(this.ComboBox19.Text, out num9);
									bool flag4 = num == num9 && this.CheckBox7.Checked && SecondarySubFunction_AutoCAD.Is_Block_Exist(text15, transaction2);
									BlockTableRecord blockTableRecord = (BlockTableRecord)transaction2.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database), 1);
									if (flag4)
									{
										TypedValue[] array5 = new TypedValue[3];
										array5.SetValue(new TypedValue(0, <Module>.smethod_6<string>(1677759269)), 0);
										array5.SetValue(new TypedValue(8, this.strNorthBlockLayer), 1);
										array5.SetValue(new TypedValue(67, 0), 2);
										SelectionFilter selectionFilter2 = new SelectionFilter(array5);
										transaction3 = transaction2;
										DBObjectCollection dbobjectCollection2 = SecondarySubFunction_AutoCAD.SelectAll(ref transaction3, true, selectionFilter2);
										List<BlockReference> list2 = dbobjectCollection2.ToListBlockRef();
										NTCL_CAD00810._Closure$__866-0 CS$<>8__locals3 = CS$<>8__locals1;
										int num10 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 1;
										CS$<>8__locals3.$VB$Local_j = 0;
										while (CS$<>8__locals1.$VB$Local_j <= num10)
										{
											if (list2 != null)
											{
												for (;;)
												{
													BlockReference blockReference = list2.FirstOrDefault((CS$<>8__locals1.$I0 != null) ? CS$<>8__locals1.$I0 : (CS$<>8__locals1.$I0 = (BlockReference n) => SecondarySubFunction_AutoCAD.Is_Point_Inside_Polygon_V2(n.Position, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].Frame_Coord)));
													if (blockReference == null)
													{
														break;
													}
													list2.Remove(blockReference);
													if (!blockReference.IsWriteEnabled)
													{
														blockReference = (BlockReference)transaction2.GetObject(blockReference.Id, 1);
													}
													blockReference.Erase();
												}
											}
											BlockReference blockReference2;
											if (blockTableRecord.Id == SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database))
											{
												Point3d northBLock_Insertion_Point = CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].NorthBLock_Insertion_Point;
												string text16 = text15;
												double num11 = 1.0;
												double num12 = 1.0;
												double num13 = 1.0;
												double num14 = 0.0;
												transaction3 = transaction2;
												BlockTable blockTable = null;
												blockReference2 = ModelSpace.InsertBlock2(northBLock_Insertion_Point, text16, num11, num12, num13, num14, ref transaction3, ref blockTableRecord, ref blockTable);
											}
											else
											{
												Point3d northBLock_Insertion_Point2 = CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].NorthBLock_Insertion_Point;
												string text17 = text15;
												double num15 = 1.0;
												double num16 = 1.0;
												double num17 = 1.0;
												double num18 = 0.0;
												transaction3 = transaction2;
												BlockTable blockTable = null;
												blockReference2 = PaperSpace.InsertBlock2(northBLock_Insertion_Point2, text17, num15, num16, num17, num18, ref transaction3, ref blockTableRecord, ref blockTable);
											}
											if (blockReference2 != null)
											{
												Entity entity = blockReference2;
												string text18 = this.strNorthBlockLayer;
												transaction3 = null;
												SecondarySubFunction_AutoCAD.Set_Layer(ref entity, text18, ref transaction3);
												blockReference2 = (BlockReference)entity;
												Extents3d extents3d = blockReference2.GeometryExtentsBestFit();
												Vector3d vector3d = extents3d.MaxPoint - extents3d.MinPoint;
												double num19 = unchecked(0.08 * (CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].Frame_Coord[0] - CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].Frame_Coord[2]).Length) / vector3d.Length;
												blockReference2.Scale(transaction2, num19, blockReference2.Position);
											}
											CS$<>8__locals1.$VB$Local_j++;
										}
									}
									transaction2.Commit();
								}
								this.ProgressBar1.Maximum = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count * 2 + 5;
								this.ProgressBar1.Value = 2;
								if (!this.Form_ExtendedStatus)
								{
									this.Button55_Click(this.Button55, new EventArgs());
								}
								preferences = SecondarySubFunction_AutoCAD.AcadApp.Preferences;
								layoutCreateViewport = preferences.Display.LayoutCreateViewport;
								layoutShowPlotSetup = preferences.Display.LayoutShowPlotSetup;
								num20 = Conversions.ToInteger(Autodesk.AutoCAD.ApplicationServices.Core.Application.GetSystemVariable(<Module>.smethod_2<string>(1085700164)));
								preferences.Display.LayoutCreateViewport = false;
								preferences.Display.LayoutShowPlotSetup = false;
								Autodesk.AutoCAD.ApplicationServices.Core.Application.SetSystemVariable(<Module>.smethod_6<string>(-261517183), 1);
								if (SecondarySubFunction_AutoCAD.Is_in_ModelSpace_or_PaperSpace() == 2)
								{
									SecondarySubFunction_AutoCAD.Switch_To_PaperSpace();
								}
								Extents3d extents3d2 = new Extents3d();
								bool @checked;
								ObjectId objectId;
								Viewport viewport;
								DBObjectCollection dbobjectCollection3;
								if (!(@checked = this.RadioButton1.Checked))
								{
									this.TextBox1.AppendText(string.Concat(new string[]
									{
										<Module>.smethod_4<string>(1619879930),
										text5,
										<Module>.smethod_4<string>(-1820506467),
										CS$<>8__locals1.$VB$Local_FrameInfo_List.Count.ToString(),
										<Module>.smethod_4<string>(1920545009)
									}));
									if (this.ProgressBar1.Value <= this.ProgressBar1.Maximum)
									{
										this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
									}
									using (Transaction transaction4 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
									{
										if (LayoutManager.Current.LayoutExists(<Module>.smethod_3<string>(1214634008) + Strings.Format(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].GroupNo_attribute, <Module>.smethod_5<string>(1266884988))))
										{
											SecondarySubFunction_AutoCAD.Delete_Layout_and_Rename_beforeDeleting(transaction4, new string[] { <Module>.smethod_6<string>(-1522422050) + Strings.Format(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].GroupNo_attribute, <Module>.smethod_3<string>(-666744217)) }, this.CheckBox10.Checked);
										}
										string text19;
										objectId = SecondarySubFunction_AutoCAD.Import_Layout_From_Template_To_Current_Drawing(SecondarySubFunction_AutoCAD.ThisDwg, this.TemplateFullPath, text6, <Module>.smethod_2<string>(-1646681989) + Strings.Format(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].GroupNo_attribute, <Module>.smethod_3<string>(-666744217)), ref text19);
										if (Operators.CompareString(text19, this.current_MeasurementSystem, false) != 0)
										{
											string[] array6 = new string[]
											{
												string.Format(<Module>.smethod_5<string>(270625165), this.ComboBox01.Text, <Module>.smethod_3<string>(49797539)),
												string.Format(<Module>.smethod_6<string>(-51265676), this.ComboBox01.Text, <Module>.smethod_2<string>(1426577354)),
												string.Format(<Module>.smethod_5<string>(-871702030), this.ComboBox01.Text, <Module>.smethod_6<string>(1791273171)),
												string.Format(<Module>.smethod_2<string>(-1955579447), this.ComboBox01.Text, <Module>.smethod_4<string>(1695926836)),
												string.Format(<Module>.smethod_4<string>(-31073791), this.ComboBox01.Text, <Module>.smethod_5<string>(1018278720)),
												string.Format(<Module>.smethod_2<string>(1380073693), this.ComboBox01.Text, <Module>.smethod_5<string>(1018278720)),
												string.Format(<Module>.smethod_2<string>(1824451744), this.ComboBox01.Text, <Module>.smethod_4<string>(1695926836))
											};
											MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show(array6[this.LanguageIDNumber], <Module>.smethod_3<string>(151784128), MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
											if (messageBoxResult == MessageBoxResult.No)
											{
												return;
											}
										}
										LayoutManager.Current.SetCurrentLayoutId(objectId);
										transaction4.Commit();
									}
									using (Transaction transaction5 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
									{
										Layout layout = (Layout)transaction5.GetObject(objectId, 1);
										if (this.ViewportCenterDic.ContainsKey(num))
										{
											viewport = SecondarySubFunction_AutoCAD.Get_Viewport_From_Layout(transaction5, layout.LayoutName, SecondarySubFunction_AutoCAD.ThisDwg.Database, this.ViewportCenterDic[num], true);
										}
										else
										{
											viewport = SecondarySubFunction_AutoCAD.Get_Largest_Viewport_From_Layout(transaction5, layout, true);
										}
										extents3d2.AddExtents(viewport.GeometricExtents);
										dbobjectCollection3 = new DBObjectCollection();
										using (BlockTableRecord blockTableRecord2 = (BlockTableRecord)transaction5.GetObject(layout.BlockTableRecordId, 0))
										{
											try
											{
												foreach (ObjectId objectId2 in blockTableRecord2)
												{
													Entity entity2 = (Entity)transaction5.GetObject(objectId2, 0);
													if (entity2 != null && Operators.CompareString(objectId2.ObjectClass.DxfName, <Module>.smethod_3<string>(1242918551), false) != 0)
													{
														dbobjectCollection3.Add(entity2);
														extents3d2.AddExtents(entity2.GeometricExtents);
													}
												}
											}
											finally
											{
												BlockTableRecordEnumerator enumerator;
												if (enumerator != null)
												{
													enumerator.Dispose();
												}
											}
										}
										if (viewport != null)
										{
											if (!viewport.IsWriteEnabled)
											{
												viewport = (Viewport)transaction5.GetObject(viewport.Id, 1);
											}
											Entity entity = viewport;
											string text20 = text4;
											Transaction transaction3 = transaction5;
											SecondarySubFunction_AutoCAD.Set_Layer(ref entity, text20, ref transaction3);
											viewport = (Viewport)entity;
											if (!this.CheckBox9.Checked && text.Length > 0 && plotSettings != null)
											{
												layout.PlotSettingsName = text;
												layout.CopyFrom(plotSettings);
												PlotSettingsValidator.Current.SetZoomToPaperOnUpdate(layout, true);
											}
											if (this.CheckBox12.Checked)
											{
												viewport.ResizeViewport(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelHeight, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelWidth, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].fitScale, new Vector3d(0.0, 0.0, 0.0));
											}
											else
											{
												viewport.ResizeViewport(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelHeight, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelWidth, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].dblViewPortCustomScale, default(Vector3d));
											}
											viewport.FitContentToViewport_V2(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ViewportModel_Extent, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].Rotation_Angle);
											layout.LayoutName = <Module>.smethod_3<string>(1214634008) + Strings.Format(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].GroupNo_attribute, <Module>.smethod_2<string>(-531178538));
											if (text10.Length > 0)
											{
												SecondarySubFunction_AutoCAD.Set_Viewport_Annotation_Scale(transaction5, viewport, text10);
											}
											if (!viewport.On)
											{
												viewport.On = true;
											}
											viewport.Locked = true;
										}
										transaction5.Commit();
										goto IL_1A0A;
									}
								}
								if (@checked)
								{
									try
									{
										ObjectId @null = ObjectId.Null;
										this.TextBox1.AppendText(string.Concat(new string[]
										{
											<Module>.smethod_2<string>(826010008),
											text5,
											<Module>.smethod_6<string>(1219010864),
											CS$<>8__locals1.$VB$Local_FrameInfo_List.Count.ToString(),
											<Module>.smethod_6<string>(373171436)
										}));
										if (this.ProgressBar1.Value <= this.ProgressBar1.Maximum)
										{
											this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
										}
										using (Transaction transaction6 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
										{
											if (LayoutManager.Current.LayoutExists(<Module>.smethod_3<string>(1214634008) + Strings.Format(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].GroupNo_attribute, <Module>.smethod_5<string>(1266884988))))
											{
												SecondarySubFunction_AutoCAD.Delete_Layout_and_Rename_beforeDeleting(transaction6, new string[] { <Module>.smethod_3<string>(1214634008) + Strings.Format(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].GroupNo_attribute, <Module>.smethod_5<string>(1266884988)) }, this.CheckBox10.Checked);
											}
											objectId = SecondarySubFunction_AutoCAD.Create_Layout_byName_V2(transaction6, SecondarySubFunction_AutoCAD.ThisDwg, <Module>.smethod_6<string>(-1522422050) + Strings.Format(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].GroupNo_attribute, <Module>.smethod_6<string>(1092500239)), true, ref @null);
											transaction6.Commit();
										}
										using (Transaction transaction7 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
										{
											Layout layout = (Layout)transaction7.GetObject(objectId, 1);
											if (@null != ObjectId.Null)
											{
												viewport = (Viewport)transaction7.GetObject(@null, 1);
											}
											Entity entity = viewport;
											string text21 = text4;
											Transaction transaction3 = transaction7;
											SecondarySubFunction_AutoCAD.Set_Layer(ref entity, text21, ref transaction3);
											viewport = (Viewport)entity;
											unchecked
											{
												if (text.Length > 0 && plotSettings != null)
												{
													layout.PlotSettingsName = text;
													layout.CopyFrom(plotSettings);
													PlotSettingsValidator.Current.SetPlotType(layout, 5);
													int num21 = Conversions.ToInteger(Autodesk.AutoCAD.ApplicationServices.Core.Application.GetSystemVariable(<Module>.smethod_2<string>(521556757)));
													if (num21 != 1)
													{
														PlotSettingsValidator.Current.SetPlotOrigin(layout, Plot_SecondarySubFunction.Plot_Offset_Calibration(ref layout, new Point2d(-point2d.X, -point2d.Y)));
													}
													else
													{
														PlotSettingsValidator.Current.SetPlotOrigin(layout, new Point2d(0.0, 0.0));
													}
													PlotSettingsValidator.Current.SetZoomToPaperOnUpdate(layout, true);
												}
												if (this.CheckBox12.Checked)
												{
													viewport.ResizeViewport(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelHeight, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelWidth, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].fitScale, new Vector3d(0.0, 0.0, 0.0));
												}
												else
												{
													viewport.ResizeViewport(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelHeight, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ModelWidth, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].dblViewPortCustomScale, new Vector3d(0.0, 0.0, 0.0));
												}
												viewport.FitContentToViewport_V2(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ViewportModel_Extent, CS$<>8__locals1.$VB$Local_FrameInfo_List[0].Rotation_Angle);
												viewport.Move(viewport.CenterPoint, new Point3d((x / 2.0 + (array2[2] - array2[3]) / 2.0) / num4, (y / 2.0 + (array2[1] - array2[0]) / 2.0) / num4, 0.0), null);
												extents3d2.AddExtents(viewport.GeometricExtents);
												if (layout.TabSelected)
												{
													NTCL.ThisDrawing.Application.ZoomWindow(viewport);
													NTCL.ThisDrawing.Application.ZoomCenter(0.5, SecondarySubFunction_AutoCAD.ed);
												}
												if (text10.Length > 0)
												{
													SecondarySubFunction_AutoCAD.Set_Viewport_Annotation_Scale(transaction7, viewport, text10);
												}
												viewport.On = true;
												viewport.Locked = true;
											}
											this.ViewportBoundDicDic[num][(int)Math.Round(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].SheetNo_attribute)] = viewport.GeometricExtents;
											if (flag2)
											{
												DBObjectCollection dbobjectCollection4 = NTCL_CAD00810.insert_Title_Block_at_Viewport(transaction7, new Viewport[] { viewport }.ToList<Viewport>(), text7, x / num4, y / num4, layout.BlockTableRecordId, text3, array2[0] / num4, array2[1] / num4, array2[2] / num4, array2[3] / num4);
												dbobjectCollection3 = new DBObjectCollection();
												if (dbobjectCollection4 != null)
												{
													dbobjectCollection3.Add(dbobjectCollection4[0]);
													extents3d2.AddExtents(dbobjectCollection4[0].GetBoundingBox3D());
												}
											}
											transaction7.Commit();
										}
									}
									catch (Exception ex6)
									{
									}
								}
								IL_1A0A:
								if (objectId != ObjectId.Null)
								{
									try
									{
										Layout layout;
										using (Transaction transaction8 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
										{
											layout = (Layout)transaction8.GetObject(objectId, 1);
											Viewport viewport2 = SecondarySubFunction_AutoCAD.Get_Layout_special_Viewport(transaction8, layout);
											if (viewport2 != null)
											{
												viewport2 = (Viewport)transaction8.GetObject(viewport2.Id, 1);
												SecondarySubFunction_AutoCAD.Set_Layout_Special_Viewport_AnnotationScale(transaction8, viewport2, annotationScale);
											}
											transaction8.Commit();
										}
										if (CS$<>8__locals1.$VB$Local_FrameInfo_List.Count > 1)
										{
											using (Transaction transaction9 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
											{
												viewport = (Viewport)transaction9.GetObject(viewport.Id, 1);
												BlockTableRecord blockTableRecord = (BlockTableRecord)transaction9.GetObject(layout.BlockTableRecordId, 1);
												CS$<>8__locals1.$VB$Local_FrameInfo_List[0].ViewportObjectID = viewport.Id;
												Point3d centerPoint = viewport.CenterPoint;
												double num22;
												double num23;
												NTCL_CAD00810._Closure$__866-0 CS$<>8__locals4;
												unchecked
												{
													num22 = 2.0 * (extents3d2.MaxPoint.X - extents3d2.MinPoint.X);
													num23 = -2.0 * (extents3d2.MaxPoint.Y - extents3d2.MinPoint.Y);
													viewport.On = false;
													this.TextBox1.AppendText(<Module>.smethod_6<string>(837807067));
													CS$<>8__locals4 = CS$<>8__locals1;
												}
												int num24 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 1;
												CS$<>8__locals4.$VB$Local_j = 1;
												while (CS$<>8__locals1.$VB$Local_j <= num24)
												{
													if (this.ProgressBar1.Value < this.ProgressBar1.Maximum)
													{
														this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
													}
													this.TextBox1.AppendText(<Module>.smethod_2<string>(935695642));
													int num25 = CS$<>8__locals1.$VB$Local_j / 10;
													int num26 = CS$<>8__locals1.$VB$Local_j % 10;
													Point3d point3d = centerPoint + unchecked(new Vector3d((double)num26 * num22, (double)num25 * num23, 0.0));
													Entity entity = new Viewport
													{
														Height = viewport.Height,
														Width = viewport.Width,
														CenterPoint = point3d
													};
													string layer = viewport.Layer;
													Transaction transaction3 = transaction9;
													SecondarySubFunction_AutoCAD.Set_Layer(ref entity, layer, ref transaction3);
													Viewport viewport3 = (Viewport)entity;
													viewport3.ColorIndex = 256;
													blockTableRecord.AppendEntity(viewport3);
													transaction9.AddNewlyCreatedDBObject(viewport3, true);
													CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ViewportObjectID = viewport3.Id;
													viewport3.AnnotationScale = viewport.AnnotationScale;
													if (viewport3.On)
													{
														viewport3.On = false;
													}
													if (dbobjectCollection3 != null && dbobjectCollection3.Count > 0)
													{
														int num27 = dbobjectCollection3.Count - 1;
														for (int i = 0; i <= num27; i++)
														{
															dbobjectCollection3[i] = transaction9.GetObject(dbobjectCollection3[i].Id, 1);
															Entity entity3 = dbobjectCollection3[i] as Entity;
															if (entity3 != null)
															{
																entity3 = entity3.Copyto(ref centerPoint, ref point3d);
																blockTableRecord.AppendEntity(entity3);
																transaction9.AddNewlyCreatedDBObject(entity3, true);
															}
														}
													}
													CS$<>8__locals1.$VB$Local_j++;
												}
												transaction9.Commit();
											}
										}
										using (Transaction transaction10 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
										{
											NTCL_CAD00810._Closure$__866-0 CS$<>8__locals5 = CS$<>8__locals1;
											int num28 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 1;
											CS$<>8__locals5.$VB$Local_j = 0;
											while (CS$<>8__locals1.$VB$Local_j <= num28)
											{
												if (CS$<>8__locals1.$VB$Local_j != 0)
												{
													this.TextBox1.AppendText(string.Concat(new string[]
													{
														<Module>.smethod_3<string>(-1042984491),
														text5,
														<Module>.smethod_5<string>(1168216578),
														(CS$<>8__locals1.$VB$Local_j + 1).ToString(),
														<Module>.smethod_3<string>(543484490),
														CS$<>8__locals1.$VB$Local_FrameInfo_List.Count.ToString(),
														<Module>.smethod_2<string>(912832557)
													}));
													if (CS$<>8__locals1.$VB$Local_j % 5 == 0)
													{
														base.Update();
													}
													if (this.ProgressBar1.Value < this.ProgressBar1.Maximum)
													{
														this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
													}
													viewport = (Viewport)transaction10.GetObject(CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ViewportObjectID, 1);
													if (viewport != null)
													{
														if (!this.CheckBox12.Checked)
														{
															viewport.ResizeViewport(CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ModelHeight, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ModelWidth, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].dblViewPortCustomScale, new Vector3d(0.0, 0.0, 0.0));
														}
														else
														{
															viewport.ResizeViewport(CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ModelHeight, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ModelWidth, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].fitScale, new Vector3d(0.0, 0.0, 0.0));
														}
														viewport.FitContentToViewport_V2(CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].ViewportModel_Extent, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].Rotation_Angle);
														if (!viewport.Locked)
														{
															viewport.Locked = true;
														}
														if (CS$<>8__locals1.$VB$Local_j == CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 1)
														{
															viewport.On = true;
															viewport.UpdateDisplay();
															NTCL.ThisDrawing.Application.ZoomWindow(viewport);
															NTCL.ThisDrawing.Application.ZoomCenter(0.25, SecondarySubFunction_AutoCAD.ThisDwg.Editor);
														}
														this.ViewportBoundDicDic[num][(int)Math.Round(CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].SheetNo_attribute)] = viewport.GeometricExtents;
													}
												}
												CS$<>8__locals1.$VB$Local_j++;
											}
											transaction10.Commit();
										}
									}
									catch (Exception ex7)
									{
									}
								}
							}
							try
							{
								List<string> list3 = new List<string>();
								this.ListBox1.Items.Clear();
								NTCL_CAD00810._Closure$__866-0 CS$<>8__locals6 = CS$<>8__locals1;
								int num29 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 1;
								CS$<>8__locals6.$VB$Local_j = 0;
								while (CS$<>8__locals1.$VB$Local_j <= num29)
								{
									list3.Add(Strings.Mid(CS$<>8__locals1.$VB$Local_FrameInfo_List[0].LayoutName, 1, 3) + <Module>.smethod_4<string>(-97262194) + Strings.Format(CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].SheetNo_attribute, <Module>.smethod_4<string>(687140139)));
									CS$<>8__locals1.$VB$Local_j++;
								}
								if (list3.Count > 0)
								{
									this.ListBox1.Items.AddRange(list3.ToArray());
								}
								this.LayoutSourcePath = SecondarySubFunction_AutoCAD.ThisDwg.Name;
								if (!this.TabControl1.Visible)
								{
									this.Button16_Click(this.Button16, new EventArgs());
								}
								if (Operators.CompareString(this.TabControl1.SelectedTab.Name, this.TabPage2.Name, false) != 0)
								{
									this.TabControl1.SelectedTab = this.TabPage2;
								}
								preferences.Display.LayoutCreateViewport = layoutCreateViewport;
								preferences.Display.LayoutShowPlotSetup = layoutShowPlotSetup;
								Autodesk.AutoCAD.ApplicationServices.Core.Application.SetSystemVariable(<Module>.smethod_6<string>(-261517183), num20);
								this.LastMode = 2;
								this.ProgressBar1.Value = this.ProgressBar1.Maximum;
								this.TextBox1.AppendText(<Module>.smethod_6<string>(-2594786));
							}
							catch (Exception ex8)
							{
								this.TextBox1.AppendText(<Module>.smethod_2<string>(-1401515762));
							}
							this.TextBox1.AppendText(<Module>.smethod_5<string>(1387217144) + DateTime.Now.ToString() + <Module>.smethod_4<string>(-1960863599));
						}
					}
					else
					{
						this.TextBox1.AppendText(<Module>.smethod_3<string>(-1665244437));
						this.ToolStrip3_FrameInit2_Click_MultiMode(RuntimeHelpers.GetObjectValue(sender), e);
					}
				}
			}
			catch (Exception ex9)
			{
			}
			finally
			{
				base.Show();
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00036F78 File Offset: 0x00035178
		private void ToolStrip3_FrameInit2_Click_MultiMode(object sender, EventArgs e)
		{
			try
			{
				NTCL_CAD00810._Closure$__867-0 CS$<>8__locals1 = new NTCL_CAD00810._Closure$__867-0(CS$<>8__locals1);
				AnnotationScale annotationScale = SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Object_By_Scale_Value(1.0, SecondarySubFunction_AutoCAD.ThisDwg.Database);
				<Module>.smethod_4<string>(-490402449);
				string text = this.strLAFrameLayer;
				string text2 = this.strViewportLayer;
				bool flag;
				if (this.RadioButton2.Checked && File.Exists(this.TemplateFullPath))
				{
					flag = true;
				}
				else
				{
					this.RadioButton1.Checked = true;
				}
				string text3;
				if (flag)
				{
					if (this.ComboBox01.Items.IndexOf(this.ComboBox01.Text) < 0)
					{
						string[] array = new string[]
						{
							string.Format(<Module>.smethod_5<string>(562056465), <Module>.smethod_4<string>(1695926836)),
							string.Format(<Module>.smethod_6<string>(353669391), <Module>.smethod_4<string>(1695926836)),
							string.Format(<Module>.smethod_3<string>(1889179800), <Module>.smethod_5<string>(1018278720)),
							string.Format(<Module>.smethod_6<string>(1628933855), <Module>.smethod_6<string>(1791273171)),
							string.Format(<Module>.smethod_4<string>(-1048074623), <Module>.smethod_5<string>(1018278720)),
							string.Format(<Module>.smethod_3<string>(-916134898), <Module>.smethod_5<string>(1018278720)),
							string.Format(<Module>.smethod_6<string>(1721891886), <Module>.smethod_4<string>(1695926836))
						};
						System.Windows.MessageBox.Show(array[this.LanguageIDNumber], <Module>.smethod_3<string>(151784128), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						this.ComboBox01.BackColor = Color.LightSalmon;
						return;
					}
					text3 = this.ComboBox01.Text;
				}
				double num;
				double num2;
				double num3;
				try
				{
					if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_5<string>(-745564145), false) == 0)
					{
						num = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
						num2 = 1.0 / SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 1000.0);
						num3 = 1.0;
					}
					else
					{
						num = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
						num2 = 1.0 / (SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 100.0) * 12.0);
						num3 = 25.4;
					}
				}
				catch (Exception ex)
				{
					if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_3<string>(1643160128), false) != 0)
					{
						num2 = 0.0008333333333333334;
					}
					else
					{
						num2 = 0.001;
					}
				}
				if (this.ComboBox05.SelectedIndex > -1)
				{
					string text4 = this.ComboBox05.Text;
				}
				int num4 = this.ViewportCenterDic.Keys.Min();
				this.ViewportBoundDicDic[num4] = new SortedDictionary<int, Extents3d>();
				SortedDictionary<int, List<Model_Frame_Info>> sortedDictionary = new SortedDictionary<int, List<Model_Frame_Info>>();
				int num5 = int.MaxValue;
				int num6 = int.MinValue;
				double[] array2 = new double[4];
				MediaBounds mediaBounds = this.SinglePaperBoundListDic[this.ComboBox04.Text];
				double x = mediaBounds.PageSize.X;
				double y = mediaBounds.PageSize.Y;
				Plot_SecondarySubFunction.Plot_Offset_Read_From_PaperBound(mediaBounds);
				if (y <= x)
				{
					this.ComboBox06.SelectedIndex = 1;
				}
				else
				{
					this.ComboBox06.SelectedIndex = 0;
				}
				array2[0] = Conversions.ToDouble(this.TextBox_Gap_Top.Text) * num3;
				array2[1] = Conversions.ToDouble(this.TextBox_Gap_Bottom.Text) * num3;
				array2[2] = Conversions.ToDouble(this.TextBox_Gap_Left.Text) * num3;
				array2[3] = Conversions.ToDouble(this.TextBox_Gap_Right.Text) * num3;
				string currentLayout = LayoutManager.Current.CurrentLayout;
				checked
				{
					AcadPreferences preferences;
					bool layoutCreateViewport;
					bool layoutShowPlotSetup;
					int num22;
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						string text8;
						using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							string text5 = text2;
							short num7 = 34;
							Transaction transaction2 = transaction;
							SecondarySubFunction_AutoCAD.Layer_Create(text5, num7, ref transaction2, this.RadioButton1.Checked, false, null);
							string text6 = text;
							short num8 = 31;
							transaction2 = transaction;
							SecondarySubFunction_AutoCAD.Layer_Create(text6, num8, ref transaction2, true, false, null);
							string text7 = this.strNorthBlockLayer;
							short num9 = 2;
							transaction2 = transaction;
							SecondarySubFunction_AutoCAD.Layer_Create(text7, num9, ref transaction2, true, false, null);
							TypedValue[] array3 = new TypedValue[2];
							array3.SetValue(new TypedValue(0, <Module>.smethod_4<string>(1579510682)), 0);
							array3.SetValue(new TypedValue(67, 0), 1);
							SelectionFilter selectionFilter = new SelectionFilter(array3);
							transaction2 = transaction;
							DBObjectCollection dbobjectCollection = SecondarySubFunction_AutoCAD.SelectAll(ref transaction2, false, selectionFilter, this.DefaultPlotAreaBlockName);
							if (dbobjectCollection == null || dbobjectCollection.Count < 1)
							{
								string[] array4 = new string[]
								{
									<Module>.smethod_2<string>(1309515639),
									<Module>.smethod_2<string>(270755015),
									<Module>.smethod_3<string>(50684505),
									<Module>.smethod_3<string>(-147307296),
									<Module>.smethod_6<string>(-925978822),
									<Module>.smethod_3<string>(-373583640),
									<Module>.smethod_5<string>(1818005659)
								};
								System.Windows.MessageBox.Show(array4[this.LanguageIDNumber], <Module>.smethod_2<string>(1882226435), MessageBoxButton.OK, MessageBoxImage.Exclamation);
								this.Button12.BackColor = Color.LightSalmon;
								this.Button12.ForeColor = Color.Black;
								return;
							}
							try
							{
								foreach (int num10 in this.ViewportCenterDic.Keys)
								{
									if (this.ViewportSizeScaleDic != null && this.ViewportSizeScaleDic.ContainsKey(num10))
									{
										num2 = unchecked(this.ViewportSizeScaleDic[num10].Z * num);
									}
									try
									{
										text8 = SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Name_By_Scale_Value(num2 / num, SecondarySubFunction_AutoCAD.ThisDwg.Database);
										if (text8.Length < 1)
										{
											if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_4<string>(-1355309469), false) != 0)
											{
												text8 = <Module>.smethod_2<string>(1828895951) + this.ComboBox02.Text;
											}
											else
											{
												text8 = <Module>.smethod_3<string>(-1180123966) + this.ComboBox02.Text + <Module>.smethod_5<string>(870678073);
											}
											SecondarySubFunction_AutoCAD.Add_Annotation_Scale_Civil3D(text8, num2, this.current_MeasurementSystem, false);
										}
										else
										{
											SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Object_By_Scale_Value(num2 / num, SecondarySubFunction_AutoCAD.ThisDwg.Database);
										}
										goto IL_61B;
									}
									catch (Exception ex2)
									{
										text8 = "";
										goto IL_61B;
									}
									IL_5B5:
									if (CS$<>8__locals1.$VB$Local_FrameInfo_List.Count < 1)
									{
										continue;
									}
									sortedDictionary[num10] = CS$<>8__locals1.$VB$Local_FrameInfo_List;
									if (num5 > CS$<>8__locals1.$VB$Local_FrameInfo_List.Count)
									{
										num5 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count;
									}
									if (num6 < CS$<>8__locals1.$VB$Local_FrameInfo_List.Count)
									{
										num6 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count;
										continue;
									}
									continue;
									IL_61B:
									CS$<>8__locals1.$VB$Local_FrameInfo_List = this.init_Frame_Info_from_Rectangle_Block(transaction, num10, dbobjectCollection, num2, num, new Point3d(double.NaN, 0.0, 0.0), true, 0.0, 0.0);
									if (CS$<>8__locals1.$VB$Local_FrameInfo_List != null)
									{
										goto IL_5B5;
									}
								}
							}
							finally
							{
								SortedDictionary<int, Point3d>.KeyCollection.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
							string text9 = this.ComboBox6.Text;
							int num11 = -1;
							int.TryParse(this.ComboBox19.Text, out num11);
							bool flag2 = this.ViewportCenterDic.ContainsKey(num11) && this.CheckBox7.Checked && SecondarySubFunction_AutoCAD.Is_Block_Exist(text9, transaction);
							BlockTableRecord blockTableRecord = (BlockTableRecord)transaction.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database), 1);
							if (flag2)
							{
								CS$<>8__locals1.$VB$Local_FrameInfo_List = sortedDictionary[num11];
								TypedValue[] array5 = new TypedValue[3];
								array5.SetValue(new TypedValue(0, <Module>.smethod_5<string>(1939770598)), 0);
								array5.SetValue(new TypedValue(8, this.strNorthBlockLayer), 1);
								array5.SetValue(new TypedValue(67, 0), 2);
								SelectionFilter selectionFilter2 = new SelectionFilter(array5);
								transaction2 = transaction;
								DBObjectCollection dbobjectCollection2 = SecondarySubFunction_AutoCAD.SelectAll(ref transaction2, true, selectionFilter2);
								List<BlockReference> list = dbobjectCollection2.ToListBlockRef();
								NTCL_CAD00810._Closure$__867-0 CS$<>8__locals2 = CS$<>8__locals1;
								int num12 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 1;
								CS$<>8__locals2.$VB$Local_j = 0;
								while (CS$<>8__locals1.$VB$Local_j <= num12)
								{
									if (list != null)
									{
										for (;;)
										{
											BlockReference blockReference = list.FirstOrDefault((CS$<>8__locals1.$I0 != null) ? CS$<>8__locals1.$I0 : (CS$<>8__locals1.$I0 = (BlockReference n) => SecondarySubFunction_AutoCAD.Is_Point_Inside_Polygon_V2(n.Position, CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].Frame_Coord)));
											if (blockReference == null)
											{
												break;
											}
											list.Remove(blockReference);
											if (!blockReference.IsWriteEnabled)
											{
												blockReference = (BlockReference)transaction.GetObject(blockReference.Id, 1);
											}
											blockReference.Erase();
										}
									}
									BlockReference blockReference2;
									if (blockTableRecord.Id == SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database))
									{
										Point3d northBLock_Insertion_Point = CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].NorthBLock_Insertion_Point;
										string text10 = text9;
										double num13 = 1.0;
										double num14 = 1.0;
										double num15 = 1.0;
										double num16 = 0.0;
										transaction2 = transaction;
										BlockTable blockTable = null;
										blockReference2 = ModelSpace.InsertBlock2(northBLock_Insertion_Point, text10, num13, num14, num15, num16, ref transaction2, ref blockTableRecord, ref blockTable);
									}
									else
									{
										Point3d northBLock_Insertion_Point2 = CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].NorthBLock_Insertion_Point;
										string text11 = text9;
										double num17 = 1.0;
										double num18 = 1.0;
										double num19 = 1.0;
										double num20 = 0.0;
										transaction2 = transaction;
										BlockTable blockTable = null;
										blockReference2 = PaperSpace.InsertBlock2(northBLock_Insertion_Point2, text11, num17, num18, num19, num20, ref transaction2, ref blockTableRecord, ref blockTable);
									}
									if (blockReference2 != null)
									{
										Entity entity = blockReference2;
										string text12 = this.strNorthBlockLayer;
										transaction2 = null;
										SecondarySubFunction_AutoCAD.Set_Layer(ref entity, text12, ref transaction2);
										blockReference2 = (BlockReference)entity;
										Extents3d extents3d = blockReference2.GeometryExtentsBestFit();
										Vector3d vector3d = extents3d.MaxPoint - extents3d.MinPoint;
										double num21 = unchecked(0.08 * (CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].Frame_Coord[0] - CS$<>8__locals1.$VB$Local_FrameInfo_List[CS$<>8__locals1.$VB$Local_j].Frame_Coord[2]).Length) / vector3d.Length;
										blockReference2.Scale(transaction, num21, blockReference2.Position);
									}
									CS$<>8__locals1.$VB$Local_j++;
								}
							}
							transaction.Commit();
						}
						preferences = SecondarySubFunction_AutoCAD.AcadApp.Preferences;
						layoutCreateViewport = preferences.Display.LayoutCreateViewport;
						layoutShowPlotSetup = preferences.Display.LayoutShowPlotSetup;
						num22 = Conversions.ToInteger(Autodesk.AutoCAD.ApplicationServices.Core.Application.GetSystemVariable(<Module>.smethod_6<string>(-261517183)));
						preferences.Display.LayoutCreateViewport = false;
						preferences.Display.LayoutShowPlotSetup = false;
						Autodesk.AutoCAD.ApplicationServices.Core.Application.SetSystemVariable(<Module>.smethod_6<string>(-261517183), 1);
						if (SecondarySubFunction_AutoCAD.Is_in_ModelSpace_or_PaperSpace() == 2)
						{
							SecondarySubFunction_AutoCAD.Switch_To_PaperSpace();
						}
						this.ProgressBar1.Maximum = num6 * sortedDictionary.Count + 5;
						this.ProgressBar1.Value = 2;
						if (!this.Form_ExtendedStatus)
						{
							this.Button55_Click(this.Button55, new EventArgs());
						}
						SortedDictionary<int, ObjectId> sortedDictionary2 = new SortedDictionary<int, ObjectId>();
						Extents3d extents3d2 = new Extents3d();
						NTCL_CAD00810._Closure$__867-0 CS$<>8__locals3 = CS$<>8__locals1;
						int num23 = num5 - 1;
						CS$<>8__locals3.$VB$Local_j = 0;
						while (CS$<>8__locals1.$VB$Local_j <= num23)
						{
							int $VB$Local_j = CS$<>8__locals1.$VB$Local_j;
							if ($VB$Local_j == 0)
							{
								goto IL_FC5;
							}
							ObjectId objectId;
							if (objectId != ObjectId.Null)
							{
								double num24;
								double num25;
								int num26;
								int num27;
								Extents3d extents3d3;
								unchecked
								{
									num24 = 2.0 * (extents3d2.MaxPoint.X - extents3d2.MinPoint.X);
									num25 = -2.0 * (extents3d2.MaxPoint.Y - extents3d2.MinPoint.Y);
									num26 = CS$<>8__locals1.$VB$Local_j / 10;
									num27 = CS$<>8__locals1.$VB$Local_j % 10;
									extents3d3 = new Extents3d();
									Point3d point3d = extents3d2.MinPoint + new Vector3d((double)num27 * num24, (double)num26 * num25, 0.0);
									Point3d point3d2 = extents3d2.MaxPoint + new Vector3d((double)num27 * num24, (double)num26 * num25, 0.0);
									extents3d3 = new Extents3d(point3d, point3d2);
								}
								using (Transaction transaction3 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
								{
									Layout layout = (Layout)transaction3.GetObject(objectId, 1);
									BlockTableRecord blockTableRecord = (BlockTableRecord)transaction3.GetObject(layout.BlockTableRecordId, 1);
									Point3d centerPoint;
									Point3d point3d3;
									try
									{
										foreach (int num28 in sortedDictionary2.Keys)
										{
											Viewport viewport = (Viewport)transaction3.GetObject(sortedDictionary2[num28], 0);
											Viewport viewport2 = new Viewport();
											centerPoint = viewport.CenterPoint;
											point3d3 = centerPoint + unchecked(new Vector3d((double)num27 * num24, (double)num26 * num25, 0.0));
											viewport2.Height = viewport.Height;
											viewport2.Width = viewport.Width;
											viewport2.CenterPoint = point3d3;
											Entity entity = viewport2;
											string layer = viewport.Layer;
											Transaction transaction2 = transaction3;
											SecondarySubFunction_AutoCAD.Set_Layer(ref entity, layer, ref transaction2);
											viewport2 = (Viewport)entity;
											viewport2.ColorIndex = 256;
											blockTableRecord.AppendEntity(viewport2);
											transaction3.AddNewlyCreatedDBObject(viewport2, true);
											sortedDictionary[num28][CS$<>8__locals1.$VB$Local_j].ViewportObjectID = viewport2.Id;
											viewport2.AnnotationScale = viewport.AnnotationScale;
											viewport2.ResizeViewport(sortedDictionary[num28][CS$<>8__locals1.$VB$Local_j].ModelHeight, sortedDictionary[num28][CS$<>8__locals1.$VB$Local_j].ModelWidth, sortedDictionary[num28][CS$<>8__locals1.$VB$Local_j].dblViewPortCustomScale, new Vector3d(0.0, 0.0, 0.0));
											viewport2.FitContentToViewport_V2(sortedDictionary[num28][CS$<>8__locals1.$VB$Local_j].ViewportModel_Extent, sortedDictionary[num28][CS$<>8__locals1.$VB$Local_j].Rotation_Angle);
											if (!viewport2.Locked)
											{
												viewport2.Locked = true;
											}
											if (viewport2.On)
											{
												viewport2.On = false;
											}
										}
									}
									finally
									{
										SortedDictionary<int, ObjectId>.KeyCollection.Enumerator enumerator2;
										((IDisposable)enumerator2).Dispose();
									}
									DBObjectCollection dbobjectCollection3;
									if (dbobjectCollection3 != null && dbobjectCollection3.Count > 0)
									{
										int num29 = dbobjectCollection3.Count - 1;
										for (int i = 0; i <= num29; i++)
										{
											dbobjectCollection3[i] = transaction3.GetObject(dbobjectCollection3[i].Id, 1);
											Entity entity2 = dbobjectCollection3[i] as Entity;
											if (entity2 != null)
											{
												entity2 = entity2.Copyto(ref centerPoint, ref point3d3);
												blockTableRecord.AppendEntity(entity2);
												transaction3.AddNewlyCreatedDBObject(entity2, true);
											}
										}
									}
									this.ViewportBoundDicDic[num4][(int)Math.Round(sortedDictionary[num4][CS$<>8__locals1.$VB$Local_j].SheetNo_attribute)] = extents3d3;
									if (CS$<>8__locals1.$VB$Local_j == num5 - 1)
									{
										try
										{
											foreach (int num28 in sortedDictionary2.Keys)
											{
												Viewport viewport3 = (Viewport)transaction3.GetObject(sortedDictionary[num28][CS$<>8__locals1.$VB$Local_j].ViewportObjectID, 1);
												viewport3.On = true;
												viewport3.UpdateDisplay();
											}
										}
										finally
										{
											SortedDictionary<int, ObjectId>.KeyCollection.Enumerator enumerator3;
											((IDisposable)enumerator3).Dispose();
										}
										NTCL.ThisDrawing.Application.ZoomWindow(extents3d2.MinPoint, extents3d2.MaxPoint);
										NTCL.ThisDrawing.Application.ZoomCenter(0.25, SecondarySubFunction_AutoCAD.ThisDwg.Editor);
									}
									transaction3.Commit();
									goto IL_152D;
								}
								goto IL_FC5;
							}
							IL_152D:
							CS$<>8__locals1.$VB$Local_j++;
							continue;
							IL_FC5:
							int num30 = sortedDictionary.Keys.Min();
							Model_Frame_Info model_Frame_Info = sortedDictionary[num30][0];
							using (Transaction transaction4 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
							{
								if (LayoutManager.Current.LayoutExists(<Module>.smethod_3<string>(1214634008) + Strings.Format(model_Frame_Info.GroupNo_attribute, <Module>.smethod_3<string>(-666744217))))
								{
									SecondarySubFunction_AutoCAD.Delete_Layout_and_Rename_beforeDeleting(transaction4, new string[] { <Module>.smethod_6<string>(-1522422050) + Strings.Format(model_Frame_Info.GroupNo_attribute, <Module>.smethod_2<string>(-531178538)) }, this.CheckBox10.Checked);
								}
								string text13;
								objectId = SecondarySubFunction_AutoCAD.Import_Layout_From_Template_To_Current_Drawing(SecondarySubFunction_AutoCAD.ThisDwg, this.TemplateFullPath, text3, <Module>.smethod_4<string>(-1704090313) + Strings.Format(model_Frame_Info.GroupNo_attribute, <Module>.smethod_3<string>(-666744217)), ref text13);
								if (Operators.CompareString(text13, this.current_MeasurementSystem, false) != 0)
								{
									string[] array6 = new string[]
									{
										string.Format(<Module>.smethod_3<string>(1229207130), this.ComboBox01.Text, <Module>.smethod_2<string>(1426577354)),
										string.Format(<Module>.smethod_4<string>(-456369159), this.ComboBox01.Text, <Module>.smethod_5<string>(1018278720)),
										string.Format(<Module>.smethod_6<string>(-373822735), this.ComboBox01.Text, <Module>.smethod_5<string>(1018278720)),
										string.Format(<Module>.smethod_2<string>(-1955579447), this.ComboBox01.Text, <Module>.smethod_3<string>(49797539)),
										string.Format(<Module>.smethod_4<string>(-31073791), this.ComboBox01.Text, <Module>.smethod_3<string>(49797539)),
										string.Format(<Module>.smethod_5<string>(1419361041), this.ComboBox01.Text, <Module>.smethod_3<string>(49797539)),
										string.Format(<Module>.smethod_6<string>(1702544365), this.ComboBox01.Text, <Module>.smethod_6<string>(1791273171))
									};
									MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show(array6[this.LanguageIDNumber], <Module>.smethod_5<string>(1191815567), MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
									if (messageBoxResult == MessageBoxResult.No)
									{
										return;
									}
								}
								LayoutManager.Current.SetCurrentLayoutId(objectId);
								transaction4.Commit();
							}
							using (Transaction transaction5 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
							{
								Layout layout = (Layout)transaction5.GetObject(objectId, 1);
								try
								{
									foreach (int num28 in sortedDictionary.Keys)
									{
										Point3d point3d4 = this.ViewportCenterDic[num28];
										Model_Frame_Info model_Frame_Info2 = sortedDictionary[num28][CS$<>8__locals1.$VB$Local_j];
										Viewport viewport4 = SecondarySubFunction_AutoCAD.Get_Viewport_From_Layout(transaction5, layout, SecondarySubFunction_AutoCAD.ThisDwg.Database, this.ViewportCenterDic[num28]);
										if (viewport4 != null)
										{
											sortedDictionary2[num28] = viewport4.Id;
											if (!viewport4.IsWriteEnabled)
											{
												viewport4 = (Viewport)transaction5.GetObject(viewport4.Id, 1);
											}
											NTCL.ThisDrawing.Application.ZoomWindow(viewport4);
											NTCL.ThisDrawing.Application.ZoomCenter(0.5, SecondarySubFunction_AutoCAD.ed);
											Entity entity = viewport4;
											string text14 = text2;
											Transaction transaction2 = transaction5;
											SecondarySubFunction_AutoCAD.Set_Layer(ref entity, text14, ref transaction2);
											viewport4 = (Viewport)entity;
											viewport4.ResizeViewport(model_Frame_Info2.ModelHeight, model_Frame_Info2.ModelWidth, model_Frame_Info2.dblViewPortCustomScale, default(Vector3d));
											viewport4.FitContentToViewport_V2(model_Frame_Info2.ViewportModel_Extent, model_Frame_Info2.Rotation_Angle);
											if (text8.Length > 0)
											{
												SecondarySubFunction_AutoCAD.Set_Viewport_Annotation_Scale(transaction5, viewport4, text8);
											}
											if (!viewport4.On)
											{
												viewport4.On = true;
											}
											viewport4.Locked = true;
											extents3d2.AddExtents(viewport4.GeometricExtents);
										}
									}
								}
								finally
								{
									SortedDictionary<int, List<Model_Frame_Info>>.KeyCollection.Enumerator enumerator4;
									((IDisposable)enumerator4).Dispose();
								}
								DBObjectCollection dbobjectCollection3 = new DBObjectCollection();
								using (BlockTableRecord blockTableRecord2 = (BlockTableRecord)transaction5.GetObject(layout.BlockTableRecordId, 0))
								{
									try
									{
										foreach (ObjectId objectId2 in blockTableRecord2)
										{
											if (Operators.CompareString(objectId2.ObjectClass.DxfName, <Module>.smethod_4<string>(-229639000), false) != 0)
											{
												Entity entity3 = transaction5.GetObject(objectId2, 0) as Entity;
												if (entity3 != null)
												{
													dbobjectCollection3.Add(entity3);
													extents3d2.AddExtents(entity3.GeometricExtents);
												}
											}
										}
									}
									finally
									{
										BlockTableRecordEnumerator enumerator5;
										if (enumerator5 != null)
										{
											enumerator5.Dispose();
										}
									}
								}
								transaction5.Commit();
							}
							this.ViewportBoundDicDic[num4][(int)Math.Round(sortedDictionary[num4][CS$<>8__locals1.$VB$Local_j].SheetNo_attribute)] = extents3d2;
							if (objectId != ObjectId.Null)
							{
								using (Transaction transaction6 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
								{
									Layout layout = (Layout)transaction6.GetObject(objectId, 1);
									Viewport viewport5 = SecondarySubFunction_AutoCAD.Get_Layout_special_Viewport(transaction6, layout);
									if (viewport5 != null)
									{
										viewport5 = (Viewport)transaction6.GetObject(viewport5.Id, 1);
										SecondarySubFunction_AutoCAD.Set_Layout_Special_Viewport_AnnotationScale(transaction6, viewport5, annotationScale);
									}
									transaction6.Commit();
								}
								goto IL_152D;
							}
							goto IL_152D;
						}
					}
					try
					{
						List<string> list2 = new List<string>();
						this.ListBox1.Items.Clear();
						NTCL_CAD00810._Closure$__867-0 CS$<>8__locals4 = CS$<>8__locals1;
						int num31 = num5 - 1;
						CS$<>8__locals4.$VB$Local_j = 0;
						while (CS$<>8__locals1.$VB$Local_j <= num31)
						{
							list2.Add(Strings.Mid(sortedDictionary[num4][CS$<>8__locals1.$VB$Local_j].LayoutName, 1, 3) + <Module>.smethod_4<string>(-97262194) + Strings.Format(sortedDictionary[num4][CS$<>8__locals1.$VB$Local_j].SheetNo_attribute, <Module>.smethod_5<string>(463488547)));
							CS$<>8__locals1.$VB$Local_j++;
						}
						if (list2.Count > 0)
						{
							this.ListBox1.Items.AddRange(list2.ToArray());
						}
						this.LayoutSourcePath = SecondarySubFunction_AutoCAD.ThisDwg.Name;
						if (!this.TabControl1.Visible)
						{
							this.Button16_Click(this.Button16, new EventArgs());
						}
						if (Operators.CompareString(this.TabControl1.SelectedTab.Name, this.TabPage2.Name, false) != 0)
						{
							this.TabControl1.SelectedTab = this.TabPage2;
						}
						preferences.Display.LayoutCreateViewport = layoutCreateViewport;
						preferences.Display.LayoutShowPlotSetup = layoutShowPlotSetup;
						Autodesk.AutoCAD.ApplicationServices.Core.Application.SetSystemVariable(<Module>.smethod_4<string>(-346055154), num22);
						this.LastMode = 2;
						this.ProgressBar1.Value = this.ProgressBar1.Maximum;
					}
					catch (Exception ex3)
					{
					}
					this.TextBox1.AppendText(<Module>.smethod_3<string>(-1127838120));
				}
			}
			catch (Exception ex4)
			{
				this.TextBox1.AppendText(<Module>.smethod_6<string>(-554750873));
			}
			finally
			{
				this.TextBox1.AppendText(<Module>.smethod_4<string>(-1593776308) + DateTime.Now.ToString() + <Module>.smethod_6<string>(-1581068788));
				base.Show();
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00038870 File Offset: 0x00036A70
		[MethodImpl(MethodImplOptions.NoOptimization)]
		private void ToolStrip3_FrameInit3_Click_TEST(object sender, EventArgs e)
		{
			NTCL_CAD00810._Closure$__868-0 CS$<>8__locals1 = new NTCL_CAD00810._Closure$__868-0(CS$<>8__locals1);
			try
			{
				NTCL_CAD00810._Closure$__868-1 CS$<>8__locals2 = new NTCL_CAD00810._Closure$__868-1(CS$<>8__locals2);
				CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2 = CS$<>8__locals1;
				try
				{
					if (!SecondarySubFunction_NonCAD.Time_Check(SecondarySubFunction_NonCAD.Get_License_EndDate(12000)) && Strings.InStr(Assembly.GetExecutingAssembly().Location, <Module>.smethod_4<string>(-1644237868), CompareMethod.Binary) == 0)
					{
						if (Operators.CompareString(this.current_Language, <Module>.smethod_2<string>(-205374535), false) != 0)
						{
							System.Windows.MessageBox.Show(<Module>.smethod_4<string>(-85525514), <Module>.smethod_6<string>(1604752934), MessageBoxButton.OK, MessageBoxImage.Asterisk);
						}
						else
						{
							System.Windows.MessageBox.Show(<Module>.smethod_6<string>(-1820489140), <Module>.smethod_5<string>(1191815567), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
						return;
					}
				}
				catch (Exception ex)
				{
					return;
				}
				try
				{
					if (SecondarySubFunction_NonCAD.Get_License_Verify_Result_SubLevel(SecondarySubFunction_NonCAD.NTCL_Current_LicenseText, SecondarySubFunction_NonCAD.NTCL_Trial_Expiry_Date, SecondarySubFunction_NonCAD.NTCL_Paid_Expiry_Date, ref SecondarySubFunction_NonCAD.NTCL_Remaining_Day) == 0)
					{
						this.Text = Conversions.ToString(this.Form_LicenseStatusCaption);
						System.Windows.MessageBox.Show(SecondarySubFunction_NonCAD.SubLevel_LicenseVerify_Fail_Message(this.myLicenseTypeConst, this.current_Language, this.Form_verifyResult), <Module>.smethod_4<string>(1025828671), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						return;
					}
					if (SecondarySubFunction_NonCAD.NTCL_Remaining_Day < 14.0 && !SecondarySubFunction_NonCAD.NTCL_is_License_ONLINE)
					{
						this.Form_LicenseStatusCaption = SecondarySubFunction_NonCAD.NTCL_Remaining_Day.ToString(<Module>.smethod_3<string>(-121633121)) + <Module>.smethod_6<string>(-1097380763);
						this.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(this.Form_LicenseStatusCaption, <Module>.smethod_6<string>(-110362065)), this.Form_BaseCaption));
					}
				}
				catch (Exception ex2)
				{
				}
				if (!SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					return;
				}
				SecondarySubFunction_AutoCAD.oCadDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
				SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
				this.TextBox1.AppendText(<Module>.smethod_3<string>(1044926750) + DateTime.Now.ToString() + <Module>.smethod_4<string>(-1960863599));
				this.TextBox1.AppendText(<Module>.smethod_3<string>(2064031999));
				this.TextBox1.AppendText(<Module>.smethod_2<string>(1361105557));
				SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Object_By_Scale_Value(1.0, SecondarySubFunction_AutoCAD.ThisDwg.Database);
				PlotRotation plotRotation = 0;
				string text = <Module>.smethod_3<string>(2115456144);
				string text2 = this.strLAFrameLayer;
				string text3 = this.strViewportLayer;
				bool flag;
				if (!this.RadioButton2.Checked || !File.Exists(this.TemplateFullPath))
				{
					this.RadioButton1.Checked = true;
				}
				else
				{
					flag = true;
				}
				int num = -1;
				string text4 = this.ComboBox08.Text;
				int.TryParse(this.ComboBox08.Text, out num);
				using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
				{
					using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
					{
						if (SecondarySubFunction_AutoCAD.Is_in_ModelSpace_or_PaperSpace_V2() == 1)
						{
							SecondarySubFunction_AutoCAD.ThisDwg.Database.TileMode = true;
						}
						else if (SecondarySubFunction_AutoCAD.Is_in_ModelSpace_or_PaperSpace_V2() == 2)
						{
							SecondarySubFunction_AutoCAD.Switch_To_PaperSpace();
							SecondarySubFunction_AutoCAD.ThisDwg.Database.TileMode = true;
						}
						transaction.Commit();
					}
				}
				string text5;
				try
				{
					text5 = this.ComboBox18.Text;
					if (!Directory.Exists(text5))
					{
						this.Button17_Click(this.Button17, new EventArgs());
						text5 = this.ComboBox18.Text;
					}
					if (!SecondarySubFunction_NonCAD.is_Folder_Writable(text5))
					{
						string[] array = new string[]
						{
							string.Format(<Module>.smethod_4<string>(1308888730), text5),
							string.Format(<Module>.smethod_5<string>(-2052682295), text5),
							string.Format(<Module>.smethod_4<string>(-1896787182), text5),
							string.Format(<Module>.smethod_5<string>(1562890218), text5),
							string.Format(<Module>.smethod_2<string>(571955367), text5),
							string.Format(<Module>.smethod_3<string>(846073248), text5),
							string.Format(<Module>.smethod_4<string>(476370632), text5)
						};
						System.Windows.MessageBox.Show(array[this.LanguageIDNumber], <Module>.smethod_3<string>(151784128), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						SecondarySubFunction_NonCAD.Init_User_NTCL_Document_Folder(ref text5);
						this.ComboBox18.Text = text5;
					}
				}
				catch (Exception ex3)
				{
					SecondarySubFunction_NonCAD.Init_User_NTCL_Document_Folder(ref text5);
					this.ComboBox18.Text = text5;
				}
				string text6;
				if (flag)
				{
					if (this.ComboBox01.Items.IndexOf(this.ComboBox01.Text) < 0)
					{
						string[] array2 = new string[]
						{
							string.Format(<Module>.smethod_5<string>(562056465), <Module>.smethod_2<string>(1426577354)),
							string.Format(<Module>.smethod_3<string>(2068315239), <Module>.smethod_5<string>(1018278720)),
							string.Format(<Module>.smethod_3<string>(1889179800), <Module>.smethod_2<string>(1426577354)),
							string.Format(<Module>.smethod_3<string>(1615762551), <Module>.smethod_6<string>(1791273171)),
							string.Format(<Module>.smethod_2<string>(-1676921155), <Module>.smethod_6<string>(1791273171)),
							string.Format(<Module>.smethod_2<string>(1059905205), <Module>.smethod_3<string>(49797539)),
							string.Format(<Module>.smethod_6<string>(1721891886), <Module>.smethod_5<string>(1018278720))
						};
						System.Windows.MessageBox.Show(array2[this.LanguageIDNumber], <Module>.smethod_4<string>(1025828671), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						this.ComboBox01.BackColor = Color.LightSalmon;
						return;
					}
					text6 = this.ComboBox01.Text;
				}
				double num2;
				double num3;
				double num4;
				try
				{
					if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_6<string>(1420045222), false) != 0)
					{
						num2 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
						num3 = 1.0 / (SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 100.0) * 12.0);
						num4 = 25.4;
					}
					else
					{
						num2 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
						num3 = 1.0 / SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 1000.0);
						num4 = 1.0;
					}
				}
				catch (Exception ex4)
				{
					if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_6<string>(1420045222), false) == 0)
					{
						num3 = 0.001;
					}
					else
					{
						num3 = 0.0008333333333333334;
					}
				}
				List<double> list;
				if (this.RadioButton2.Checked)
				{
					if (this.ViewportSizeScaleDic != null && this.ViewportSizeScaleDic.ContainsKey(num))
					{
						num3 = this.ViewportSizeScaleDic[num].Z * num2;
					}
					else
					{
						Document thisDwg = SecondarySubFunction_AutoCAD.ThisDwg;
						string templateFullPath = this.TemplateFullPath;
						string text7 = text6;
						string text8 = "";
						list = SecondarySubFunction_AutoCAD.Get_Viewport_Info_From_Template_Drawing(thisDwg, templateFullPath, text7, ref text8);
						num3 = list[2] * num2;
					}
				}
				try
				{
					string text9 = SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Name_By_Scale_Value(num3 / num2, SecondarySubFunction_AutoCAD.ThisDwg.Database);
					if (text9.Length < 1)
					{
						if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_4<string>(-1355309469), false) != 0)
						{
							text9 = <Module>.smethod_4<string>(-277754765) + this.ComboBox02.Text;
						}
						else
						{
							text9 = <Module>.smethod_4<string>(-1986916563) + this.ComboBox02.Text + <Module>.smethod_4<string>(705212777);
						}
						SecondarySubFunction_AutoCAD.Add_Annotation_Scale_Civil3D(text9, num3, this.current_MeasurementSystem, false);
					}
					else
					{
						SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Object_By_Scale_Value(num3 / num2, SecondarySubFunction_AutoCAD.ThisDwg.Database);
					}
				}
				catch (Exception ex5)
				{
				}
				if (this.ComboBox05.SelectedIndex > -1)
				{
					text = this.ComboBox05.Text;
				}
				double[] array3 = new double[4];
				MediaBounds mediaBounds = this.SinglePaperBoundListDic[this.ComboBox04.Text];
				double x = mediaBounds.PageSize.X;
				double y = mediaBounds.PageSize.Y;
				Point2d point2d = Plot_SecondarySubFunction.Plot_Offset_Read_From_PaperBound(mediaBounds);
				array3[0] = Conversions.ToDouble(this.TextBox_Gap_Top.Text) * num4;
				array3[1] = Conversions.ToDouble(this.TextBox_Gap_Bottom.Text) * num4;
				array3[2] = Conversions.ToDouble(this.TextBox_Gap_Left.Text) * num4;
				array3[3] = Conversions.ToDouble(this.TextBox_Gap_Right.Text) * num4;
				PlotSettings plotSettings;
				try
				{
					string text10 = <Module>.smethod_4<string>(1688180319) + text4;
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction2 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							Plot_SecondarySubFunction.PageSetup_Create(transaction2, text10, SecondarySubFunction_AutoCAD.ThisDwg, this.ComboBox03.Text, this.ComboBox04.Text, false, this.current_MeasurementSystem, true, ref plotSettings, plotRotation, text);
							if (text10.Length > 0 && plotSettings != null)
							{
								PlotSettingsValidator.Current.SetPlotType(plotSettings, 5);
								int num5 = Conversions.ToInteger(Autodesk.AutoCAD.ApplicationServices.Core.Application.GetSystemVariable(<Module>.smethod_2<string>(521556757)));
								if (num5 != 1)
								{
									PlotSettingsValidator.Current.SetPlotOrigin(plotSettings, Plot_SecondarySubFunction.Plot_Offset_Calibration(ref plotSettings, new Point2d(-point2d.X, -point2d.Y)));
								}
								else
								{
									PlotSettingsValidator.Current.SetPlotOrigin(plotSettings, new Point2d(0.0, 0.0));
								}
								PlotSettingsValidator.Current.SetZoomToPaperOnUpdate(plotSettings, true);
							}
							transaction2.Commit();
						}
					}
				}
				catch (Exception ex6)
				{
				}
				AcadPreferences preferences = SecondarySubFunction_AutoCAD.AcadApp.Preferences;
				bool layoutCreateViewport = preferences.Display.LayoutCreateViewport;
				bool layoutShowPlotSetup = preferences.Display.LayoutShowPlotSetup;
				int num6 = Conversions.ToInteger(Autodesk.AutoCAD.ApplicationServices.Core.Application.GetSystemVariable(<Module>.smethod_5<string>(551375330)));
				preferences.Display.LayoutCreateViewport = false;
				preferences.Display.LayoutShowPlotSetup = false;
				Autodesk.AutoCAD.ApplicationServices.Core.Application.SetSystemVariable(<Module>.smethod_5<string>(551375330), 1);
				if (y > x)
				{
					this.ComboBox06.SelectedIndex = 0;
				}
				else
				{
					this.ComboBox06.SelectedIndex = 1;
				}
				string currentLayout = LayoutManager.Current.CurrentLayout;
				bool flag2 = false;
				List<Polyline> list2 = new List<Polyline>();
				ObjectIdCollection objectIdCollection = new ObjectIdCollection();
				base.Hide();
				string text11;
				if (!flag && this.CheckBox15.Enabled && this.CheckBox15.Checked)
				{
					text11 = this.ComboBox23.Text;
					if (SecondarySubFunction_AutoCAD.Is_Block_Exist(text11))
					{
						flag2 = true;
					}
				}
				string text12 = this.ComboBox6.Text;
				int num7 = -1;
				ObjectIdCollection objectIdCollection2 = new ObjectIdCollection();
				checked
				{
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						BlockTableRecord blockTableRecord;
						DBObjectCollection dbobjectCollection;
						bool flag4;
						List<BlockReference> list4;
						using (Transaction transaction3 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							List<string> list3 = new List<string>();
							new List<string>();
							new List<string>();
							string[] array4 = this.ComboBox4.Text.Split(new string[] { <Module>.smethod_6<string>(2027068473) }, StringSplitOptions.RemoveEmptyEntries);
							string[] array5 = this.ComboBox3.Text.Split(new string[] { <Module>.smethod_5<string>(-709047302) }, StringSplitOptions.RemoveEmptyEntries);
							bool flag3 = !this.CheckBox6.Checked;
							try
							{
								Conversions.ToDouble(this.ComboBox5.Text);
							}
							catch (Exception ex7)
							{
							}
							try
							{
							}
							catch (Exception ex8)
							{
							}
							list3 = SecondarySubFunction_AutoCAD.Layer_Get_All_Names(transaction3, SecondarySubFunction_AutoCAD.oCadDatabase);
							SecondarySubFunction_NonCAD.StringList_Filter_By_Wildcard(list3, array4);
							SecondarySubFunction_NonCAD.StringList_Filter_By_Wildcard(list3, array5);
							blockTableRecord = (BlockTableRecord)transaction3.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database), 1);
							string text13 = text3;
							short num8 = 34;
							Transaction transaction4 = transaction3;
							SecondarySubFunction_AutoCAD.Layer_Create(text13, num8, ref transaction4, this.RadioButton1.Checked, false, null);
							string text14 = text2;
							short num9 = 31;
							transaction4 = transaction3;
							SecondarySubFunction_AutoCAD.Layer_Create(text14, num9, ref transaction4, true, false, null);
							string text15 = this.strNorthBlockLayer;
							short num10 = 2;
							transaction4 = transaction3;
							SecondarySubFunction_AutoCAD.Layer_Create(text15, num10, ref transaction4, true, false, null);
							TypedValue[] array6 = new TypedValue[2];
							array6.SetValue(new TypedValue(0, <Module>.smethod_3<string>(1137459893)), 0);
							array6.SetValue(new TypedValue(67, 0), 1);
							SelectionFilter selectionFilter = new SelectionFilter(array6);
							transaction4 = transaction3;
							dbobjectCollection = SecondarySubFunction_AutoCAD.SelectAll(ref transaction4, false, selectionFilter, this.DefaultPlotAreaBlockName);
							if (dbobjectCollection == null || dbobjectCollection.Count < 1)
							{
								string[] array7 = new string[]
								{
									<Module>.smethod_2<string>(1309515639),
									<Module>.smethod_2<string>(270755015),
									<Module>.smethod_5<string>(1168618546),
									<Module>.smethod_6<string>(813471622),
									<Module>.smethod_3<string>(-185020020),
									<Module>.smethod_6<string>(466579118),
									<Module>.smethod_2<string>(-2105583969)
								};
								System.Windows.MessageBox.Show(array7[this.LanguageIDNumber], <Module>.smethod_4<string>(1025828671), MessageBoxButton.OK, MessageBoxImage.Exclamation);
								this.Button12.BackColor = Color.LightSalmon;
								this.Button12.ForeColor = Color.Black;
								return;
							}
							int.TryParse(this.ComboBox19.Text, out num7);
							flag4 = num == num7 && this.CheckBox7.Checked && SecondarySubFunction_AutoCAD.Is_Block_Exist(text12, transaction3);
							if (flag4)
							{
								TypedValue[] array8 = new TypedValue[3];
								array8.SetValue(new TypedValue(0, <Module>.smethod_6<string>(1677759269)), 0);
								array8.SetValue(new TypedValue(8, this.strNorthBlockLayer), 1);
								array8.SetValue(new TypedValue(67, 0), 2);
								SelectionFilter selectionFilter2 = new SelectionFilter(array8);
								transaction4 = transaction3;
								DBObjectCollection dbobjectCollection2 = SecondarySubFunction_AutoCAD.SelectAll(ref transaction4, true, selectionFilter2);
								list4 = dbobjectCollection2.ToListBlockRef();
							}
							base.Show();
							CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List = this.init_Frame_Info_from_Rectangle_Block(transaction3, Conversions.ToInteger(text4), dbobjectCollection, num3, num2, new Point3d(double.NaN, 0.0, 0.0), true, 0.0, 0.0);
							if (CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List == null || CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count < 1)
							{
								return;
							}
							if (list == null)
							{
								Document thisDwg2 = SecondarySubFunction_AutoCAD.ThisDwg;
								string templateFullPath2 = this.TemplateFullPath;
								string text16 = text6;
								string text8 = "";
								list = SecondarySubFunction_AutoCAD.Get_Viewport_Info_From_Template_Drawing(thisDwg2, templateFullPath2, text16, ref text8);
							}
							NTCL_CAD00810._Closure$__868-1 CS$<>8__locals3 = CS$<>8__locals2;
							int num11 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count - 1;
							CS$<>8__locals3.$VB$Local_j = 0;
							while (CS$<>8__locals2.$VB$Local_j <= num11)
							{
								CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].fitScale = this.Calculate_fit_Scale_FrameInfo(CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].ModelWidth, CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].ModelHeight, new double[] { x, y }, array3, num4, this.TemplateFullPath, list);
								CS$<>8__locals2.$VB$Local_j++;
							}
							if (!SecondarySubFunction_AutoCAD.ThisDwg.IsNamedDrawing)
							{
								string[] array9 = new string[]
								{
									<Module>.smethod_6<string>(1428054021),
									<Module>.smethod_2<string>(1251419923),
									<Module>.smethod_3<string>(-1544401486),
									<Module>.smethod_5<string>(448434466),
									<Module>.smethod_6<string>(-1528014149),
									<Module>.smethod_6<string>(-628965558),
									<Module>.smethod_6<string>(1403718576)
								};
								MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show(array9[this.LanguageIDNumber], <Module>.smethod_2<string>(1882226435), MessageBoxButton.OKCancel, MessageBoxImage.Asterisk, MessageBoxResult.OK);
								if (messageBoxResult == MessageBoxResult.OK)
								{
									SecondarySubFunction_AutoCAD.AcadApp.ActiveDocument.SendCommand(<Module>.smethod_5<string>(-1615485099));
								}
								if (!SecondarySubFunction_AutoCAD.ThisDwg.IsNamedDrawing)
								{
									this.TextBox1.AppendText(<Module>.smethod_5<string>(1567162672));
									return;
								}
							}
							NTCL_CAD00810._Closure$__868-1 CS$<>8__locals4 = CS$<>8__locals2;
							int num12 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count - 1;
							CS$<>8__locals4.$VB$Local_j = 0;
							while (CS$<>8__locals2.$VB$Local_j <= num12)
							{
								Model_Frame_Info model_Frame_Info = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j];
								string text17 = Path.Combine(text5, model_Frame_Info.LayoutName + <Module>.smethod_6<string>(-323184796));
								if (SecondarySubFunction_NonCAD.Is_File_Opening_Locked(text17, true))
								{
									string[] array10 = new string[]
									{
										string.Format(<Module>.smethod_4<string>(-85291705), text17, <Module>.smethod_6<string>(1791273171)),
										string.Format(<Module>.smethod_5<string>(1875784280), text17, <Module>.smethod_4<string>(1695926836)),
										string.Format(<Module>.smethod_4<string>(-1878714544), text17, <Module>.smethod_4<string>(1695926836)),
										string.Format(<Module>.smethod_4<string>(1902706180), text17, <Module>.smethod_3<string>(49797539)),
										string.Format(<Module>.smethod_6<string>(-228414240), text17, <Module>.smethod_5<string>(1018278720)),
										string.Format(<Module>.smethod_2<string>(-1580568142), text17, <Module>.smethod_4<string>(1695926836)),
										string.Format(<Module>.smethod_3<string>(-332449377), text17, <Module>.smethod_2<string>(1426577354))
									};
									System.Windows.MessageBox.Show(array10[this.LanguageIDNumber], <Module>.smethod_2<string>(1882226435), MessageBoxButton.OK, MessageBoxImage.Exclamation);
									return;
								}
								if (CS$<>8__locals2.$VB$Local_j != 0)
								{
									string text18;
									if (text18 != null && File.Exists(text18))
									{
										FileSystem.FileCopy(text18, text17);
									}
								}
								else
								{
									bool flag5;
									if (!this.RadioButton1.Checked)
									{
										if (flag5 = SecondarySubFunction_AutoCAD.Create_New_Drawing_WithoutLayout_WithoutViewport_Import_Template_V2(SecondarySubFunction_AutoCAD.ThisDwg, SecondarySubFunction_AutoCAD.ThisDwg.Database, text17, text6, this.CheckBox10.Checked, this.TemplateFullPath, true, null))
										{
											NTCL_CAD00810.Open_Drawing_And_Activate_Layout(text17, text6);
										}
									}
									else
									{
										flag5 = SecondarySubFunction_AutoCAD.Create_New_Drawing_WithoutLayout_WithoutViewport_Import_Template_V2(SecondarySubFunction_AutoCAD.ThisDwg, SecondarySubFunction_AutoCAD.ThisDwg.Database, text17, model_Frame_Info.LayoutName, this.CheckBox10.Checked, null, true, null);
									}
									if (!flag5)
									{
										string[] array11 = new string[]
										{
											string.Format(<Module>.smethod_5<string>(731320858), text17),
											string.Format(<Module>.smethod_2<string>(1730481347), text17),
											string.Format(<Module>.smethod_3<string>(1190632705), text17),
											string.Format(<Module>.smethod_2<string>(792517943), text17),
											string.Format(<Module>.smethod_6<string>(-902247552), text17),
											string.Format(<Module>.smethod_5<string>(566328919), text17),
											string.Format(<Module>.smethod_2<string>(782438221), text17)
										};
										System.Windows.MessageBox.Show(array11[this.LanguageIDNumber], <Module>.smethod_6<string>(1604752934), MessageBoxButton.OK, MessageBoxImage.Exclamation);
										return;
									}
									if (flag2)
									{
										SecondarySubFunction_AutoCAD.Block_Definitions_Write_To_External_Drawing(new string[] { text11 }, text17);
									}
									string text18 = text17;
								}
								model_Frame_Info.frame_DrawingPath = text17;
								CS$<>8__locals2.$VB$Local_j++;
							}
							this.ProgressBar1.Maximum = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count * 2;
							this.ProgressBar1.Value = 0;
							if (!this.Form_ExtendedStatus)
							{
								this.Button55_Click(this.Button55, new EventArgs());
							}
							if (this.CheckBox5.Checked && this.CheckBox5.Enabled)
							{
								this.TextBox1.AppendText(<Module>.smethod_4<string>(831253625));
								ObjectIdCollection objectIdCollection3 = new ObjectIdCollection();
								HashSet<ObjectId> hashSet = new HashSet<ObjectId>();
								try
								{
									foreach (Model_Frame_Info model_Frame_Info2 in CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List)
									{
										using (ObjectIdCollection objectIdCollection4 = SecondarySubFunction_AutoCAD.SelectPolygon_Crossing(model_Frame_Info2.Frame_Coord, null))
										{
											if (objectIdCollection4 != null && objectIdCollection4.Count >= 1)
											{
												NTCL_CAD00810._Closure$__868-1 CS$<>8__locals5 = CS$<>8__locals2;
												int num13 = objectIdCollection4.Count - 1;
												CS$<>8__locals5.$VB$Local_j = 0;
												while (CS$<>8__locals2.$VB$Local_j <= num13)
												{
													hashSet.Add(objectIdCollection4[CS$<>8__locals2.$VB$Local_j]);
													CS$<>8__locals2.$VB$Local_j++;
												}
											}
										}
									}
								}
								finally
								{
									List<Model_Frame_Info>.Enumerator enumerator;
									((IDisposable)enumerator).Dispose();
								}
								if (hashSet.Count > 0)
								{
									NTCL_CAD00810._Closure$__868-1 CS$<>8__locals6 = CS$<>8__locals2;
									int num14 = hashSet.Count - 1;
									CS$<>8__locals6.$VB$Local_j = 0;
									while (CS$<>8__locals2.$VB$Local_j <= num14)
									{
										objectIdCollection3.Add(hashSet.ElementAtOrDefault(CS$<>8__locals2.$VB$Local_j));
										CS$<>8__locals2.$VB$Local_j++;
									}
									ObjectIdCollection objectIdCollection6;
									ObjectIdCollection objectIdCollection5 = SecondarySubFunction_AutoCAD.Filter_AutoCAD_Civil3D_Object_V2(objectIdCollection3, ref objectIdCollection6);
									if (objectIdCollection5 != null && objectIdCollection5.Count > 0)
									{
										HashSet<ObjectId> hashSet2 = new HashSet<ObjectId>();
										this.ProgressBar1.Maximum = this.ProgressBar1.Maximum + objectIdCollection5.Count + 5;
										DBObjectCollection dbobjectCollection3 = new DBObjectCollection();
										for (;;)
										{
											if (!this.ToolStrip1_Alignment.Checked)
											{
												goto IL_12B9;
											}
											Entity entity;
											if (Operators.CompareString(entity.Id.ObjectClass.Name, <Module>.smethod_5<string>(-747800864), false) != 0)
											{
												goto IL_12B9;
											}
											goto IL_1752;
											IL_139F:
											bool flag6;
											List<Entity> list5;
											bool flag7;
											if (this.ToolStrip1_Other.Checked && flag6)
											{
												list5 = NTCL_CAD00810.Civil3D_Objects_Explode_to_nonBlock_object(entity, ref hashSet2);
												flag7 = true;
												if (list5 != null && list5.Count > 0)
												{
													try
													{
														foreach (Entity entity2 in list5)
														{
															blockTableRecord.AppendEntity(entity2);
															transaction3.AddNewlyCreatedDBObject(entity2, true);
															entity2.Draw();
															dbobjectCollection3.Add(entity2);
														}
													}
													finally
													{
														List<Entity>.Enumerator enumerator2;
														((IDisposable)enumerator2).Dispose();
													}
												}
											}
											DBObjectCollection dbobjectCollection4;
											if (!flag7)
											{
												entity.Explode(dbobjectCollection4);
												if (dbobjectCollection4 != null && dbobjectCollection4.Count > 0)
												{
													try
													{
														foreach (object obj in dbobjectCollection4)
														{
															Entity entity3 = (Entity)obj;
															blockTableRecord.AppendEntity(entity3);
															transaction3.AddNewlyCreatedDBObject(entity3, true);
															entity3.Draw();
															dbobjectCollection3.Add(entity3);
														}
													}
													finally
													{
														IEnumerator enumerator3;
														if (enumerator3 is IDisposable)
														{
															(enumerator3 as IDisposable).Dispose();
														}
													}
												}
											}
											if (dbobjectCollection3 != null && dbobjectCollection3.Count > 0)
											{
												try
												{
													foreach (object obj2 in dbobjectCollection3)
													{
														Entity entity4 = (Entity)obj2;
														if (entity4.GetType() == typeof(Face))
														{
															Polyline3d polyline3d = SecondarySubFunction_AutoCAD.Face3D_To_Polyline3D(transaction3, entity4 as Face, blockTableRecord);
															polyline3d.Draw();
															if (polyline3d != null)
															{
																dbobjectCollection3.Add(polyline3d);
															}
														}
													}
												}
												finally
												{
													IEnumerator enumerator4;
													if (enumerator4 is IDisposable)
													{
														(enumerator4 as IDisposable).Dispose();
													}
												}
												int num15 = dbobjectCollection3.Count - 1;
												for (int i = num15; i >= 0; i += -1)
												{
													if (dbobjectCollection3[i].GetType() == typeof(Face))
													{
														if (dbobjectCollection3[i].Id == ObjectId.Null)
														{
															dbobjectCollection3[i].Dispose();
														}
														else
														{
															dbobjectCollection3[i].Erase();
														}
														dbobjectCollection3.Remove(dbobjectCollection3[i]);
													}
												}
											}
											int j;
											j++;
											int num16;
											if (j > num16)
											{
												break;
											}
											entity = (Entity)transaction3.GetObject(objectIdCollection5[j], 0);
											dbobjectCollection4 = new DBObjectCollection();
											flag6 = true;
											flag7 = false;
											this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
											this.TextBox1.AppendText(string.Concat(new string[]
											{
												<Module>.smethod_4<string>(-1134681459),
												(j + 1).ToString(),
												<Module>.smethod_3<string>(826329920),
												objectIdCollection5.Count.ToString(),
												<Module>.smethod_4<string>(1920545009)
											}));
											if (j % 5 == 0)
											{
												this.Refresh();
											}
											if ((this.ToolStrip1_COGO.Checked && Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_4<string>(937577467), CompareMethod.Text) > 0) || Operators.CompareString(entity.Id.ObjectClass.Name, <Module>.smethod_3<string>(741476291), false) == 0 || Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_5<string>(1693300557), CompareMethod.Text) > 0 || Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_2<string>(-470700206), CompareMethod.Text) > 0)
											{
												flag6 = false;
											}
											if (this.ToolStrip1_COGO.Checked && Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_4<string>(937577467), CompareMethod.Text) > 0)
											{
												goto IL_1752;
											}
											continue;
											IL_12B9:
											if (this.ToolStrip1_Surface.Checked && Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_6<string>(1531142424), CompareMethod.Text) > 0)
											{
												goto IL_1752;
											}
											bool flag8;
											if (this.ToolStrip1_Corridor.Checked)
											{
												if (Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_3<string>(816901739), CompareMethod.Text) > 0)
												{
													goto IL_132D;
												}
												goto IL_139F;
											}
											else
											{
												flag8 = false;
											}
											IL_132B:
											if (flag8)
											{
												goto IL_132D;
											}
											goto IL_139F;
											IL_1752:
											flag8 = true;
											goto IL_132B;
											IL_132D:
											flag7 = true;
											list5 = NTCL_CAD00810.Civil3D_Objects_Explode_to_nonBlock_object(entity, ref hashSet2);
											if (list5 != null && list5.Count > 0)
											{
												try
												{
													foreach (Entity entity5 in list5)
													{
														blockTableRecord.AppendEntity(entity5);
														transaction3.AddNewlyCreatedDBObject(entity5, true);
														entity5.Draw();
														dbobjectCollection3.Add(entity5);
													}
												}
												finally
												{
													List<Entity>.Enumerator enumerator5;
													((IDisposable)enumerator5).Dispose();
												}
												goto IL_139F;
											}
											goto IL_139F;
										}
										if (hashSet2 != null && hashSet2.Count > 0)
										{
											try
											{
												foreach (ObjectId objectId in hashSet2)
												{
													if (!(objectId == ObjectId.Null))
													{
														BlockTableRecord blockTableRecord2 = (BlockTableRecord)transaction3.GetObject(objectId, 1);
														if (blockTableRecord2.GetBlockReferenceIds(false, false).Count < 1)
														{
															blockTableRecord2.Erase();
														}
													}
												}
											}
											finally
											{
												HashSet<ObjectId>.Enumerator enumerator6;
												((IDisposable)enumerator6).Dispose();
											}
										}
									}
								}
							}
							if (!blockTableRecord.IsWriteEnabled)
							{
								blockTableRecord = (BlockTableRecord)transaction3.GetObject(blockTableRecord.Id, 1);
							}
							NTCL_CAD00810._Closure$__868-1 CS$<>8__locals7 = CS$<>8__locals2;
							int num17 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count - 1;
							CS$<>8__locals7.$VB$Local_j = 0;
							while (CS$<>8__locals2.$VB$Local_j <= num17)
							{
								List<Point3d> list6 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].Frame_Coord.ToList<Point3d>();
								transaction4 = transaction3;
								Polyline polyline = ModelSpace.AddLightweightPolyline(list6, ref transaction4, ref blockTableRecord, text2, true);
								if (polyline != null)
								{
									list2.Add(polyline);
									objectIdCollection.Add(polyline.Id);
								}
								CS$<>8__locals2.$VB$Local_j++;
							}
							transaction3.Commit();
						}
						using (Transaction transaction5 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							NTCL_CAD00810._Closure$__868-1 CS$<>8__locals8 = CS$<>8__locals2;
							int num18 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count - 1;
							CS$<>8__locals8.$VB$Local_j = 0;
							while (CS$<>8__locals2.$VB$Local_j <= num18)
							{
								if (this.ProgressBar1.Value < this.ProgressBar1.Maximum)
								{
									this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
								}
								this.TextBox1.AppendText(string.Concat(new string[]
								{
									<Module>.smethod_5<string>(-1379696193),
									text4,
									<Module>.smethod_2<string>(-1119925596),
									(CS$<>8__locals2.$VB$Local_j + 1).ToString(),
									<Module>.smethod_4<string>(-833782571),
									CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count.ToString(),
									<Module>.smethod_5<string>(-192709215)
								}));
								ObjectIdCollection objectIdCollection7 = new ObjectIdCollection();
								new ObjectIdCollection();
								Model_Frame_Info model_Frame_Info3 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j];
								Polyline polyline2 = list2[CS$<>8__locals2.$VB$Local_j];
								objectIdCollection2 = SecondarySubFunction_AutoCAD.Get_All_Raster_Image_IDs_intersect_cover(transaction5, polyline2, SecondarySubFunction_AutoCAD.ThisDwg, 0);
								if (!blockTableRecord.IsWriteEnabled)
								{
									blockTableRecord = (BlockTableRecord)transaction5.GetObject(blockTableRecord.Id, 1);
								}
								BlockReference blockReference;
								if (flag4)
								{
									Point3d northBLock_Insertion_Point = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].NorthBLock_Insertion_Point;
									string text19 = text12;
									double num19 = 1.0;
									double num20 = 1.0;
									double num21 = 1.0;
									double num22 = 0.0;
									Transaction transaction4 = transaction5;
									BlockTable blockTable = null;
									blockReference = ModelSpace.InsertBlock2(northBLock_Insertion_Point, text19, num19, num20, num21, num22, ref transaction4, ref blockTableRecord, ref blockTable);
								}
								if (blockReference != null)
								{
									if (list4 != null)
									{
										for (;;)
										{
											BlockReference blockReference2 = list4.FirstOrDefault((CS$<>8__locals2.$I0 != null) ? CS$<>8__locals2.$I0 : (CS$<>8__locals2.$I0 = (BlockReference n) => SecondarySubFunction_AutoCAD.Is_Point_Inside_Polygon_V2(n.Position, CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].Frame_Coord)));
											if (blockReference2 == null)
											{
												break;
											}
											list4.Remove(blockReference2);
											if (!blockReference2.IsWriteEnabled)
											{
												blockReference2 = (BlockReference)transaction5.GetObject(blockReference2.Id, 1);
											}
											blockReference2.Erase();
										}
									}
									Entity entity6 = blockReference;
									string text20 = this.strNorthBlockLayer;
									Transaction transaction4 = null;
									SecondarySubFunction_AutoCAD.Set_Layer(ref entity6, text20, ref transaction4);
									blockReference = (BlockReference)entity6;
									Extents3d extents3d = blockReference.GeometryExtentsBestFit();
									Vector3d vector3d = extents3d.MaxPoint - extents3d.MinPoint;
									double num23 = unchecked(0.08 * (CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].Frame_Coord[0] - CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].Frame_Coord[2]).Length) / vector3d.Length;
									blockReference.Scale(transaction5, num23, blockReference.Position);
								}
								SelectionFilter selectionFilter3 = new SelectionFilter(new TypedValue[]
								{
									new TypedValue(67, 0)
								});
								NTCL.ThisDrawing.Application.ZoomWindow(SecondarySubFunction_AutoCAD.Get_Extents3d_From_Points(CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].Frame_Coord).Value);
								objectIdCollection7 = SecondarySubFunction_AutoCAD.SelectPolygon_Crossing(CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].Frame_Coord, selectionFilter3);
								if (objectIdCollection7 != null && objectIdCollection7.Count >= 1)
								{
									if (objectIdCollection7.Contains(polyline2.Id))
									{
										objectIdCollection7.Remove(polyline2.Id);
									}
									if (blockReference != null && !objectIdCollection7.Contains(blockReference.Id))
									{
										objectIdCollection7.Add(blockReference.Id);
									}
									try
									{
										foreach (object obj3 in dbobjectCollection)
										{
											BlockReference blockReference3 = (BlockReference)obj3;
											if (objectIdCollection7.Contains(blockReference3.Id))
											{
												objectIdCollection7.Remove(blockReference3.Id);
											}
										}
									}
									finally
									{
										IEnumerator enumerator7;
										if (enumerator7 is IDisposable)
										{
											(enumerator7 as IDisposable).Dispose();
										}
									}
									if (objectIdCollection2 != null)
									{
										try
										{
											foreach (object obj4 in objectIdCollection2)
											{
												ObjectId objectId2 = ((obj4 != null) ? ((ObjectId)obj4) : default(ObjectId));
												if (!objectIdCollection7.Contains(objectId2))
												{
													objectIdCollection7.Add(objectId2);
												}
											}
										}
										finally
										{
											IEnumerator enumerator8;
											if (enumerator8 is IDisposable)
											{
												(enumerator8 as IDisposable).Dispose();
											}
										}
									}
									int num24 = objectIdCollection7.Count - 1;
									for (int j = num24; j >= 0; j += -1)
									{
										if (Strings.InStr(objectIdCollection7[j].ObjectClass.Name, <Module>.smethod_2<string>(-1314693213), CompareMethod.Binary) > 0 || Strings.InStr(objectIdCollection7[j].ObjectClass.Name.ToUpper(), <Module>.smethod_5<string>(690632053), CompareMethod.Binary) > 0 || Strings.InStr(objectIdCollection7[j].ObjectClass.Name.ToUpper(), <Module>.smethod_4<string>(1533506903), CompareMethod.Binary) > 0 || Strings.InStr(objectIdCollection7[j].ObjectClass.Name.ToUpper(), <Module>.smethod_2<string>(-775702715), CompareMethod.Binary) > 0 || Operators.CompareString(objectIdCollection7[j].ObjectClass.DxfName, <Module>.smethod_6<string>(1765729376), false) == 0)
										{
											objectIdCollection7.RemoveAt(j);
										}
										if (Operators.CompareString(objectIdCollection7[j].ObjectClass.DxfName, <Module>.smethod_3<string>(1137459893), false) == 0)
										{
											BlockReference blockReference4 = (BlockReference)transaction5.GetObject(objectIdCollection7[j], 0);
											BlockTableRecord blockTableRecord3 = (BlockTableRecord)transaction5.GetObject(blockReference4.BlockTableRecord, 0);
											if (blockTableRecord3.IsFromExternalReference || blockTableRecord3.IsFromOverlayReference || blockTableRecord3.IsLayout || blockTableRecord3.IsAProxy)
											{
												objectIdCollection7.RemoveAt(j);
											}
										}
										else if (Operators.CompareString(objectIdCollection7[j].ObjectClass.DxfName, <Module>.smethod_5<string>(-1141771060), false) == 0)
										{
											objectIdCollection7.RemoveAt(j);
										}
										else if (objectIdCollection.Contains(objectIdCollection7[j]))
										{
											objectIdCollection7.RemoveAt(j);
										}
									}
									string text17 = Path.Combine(text5, model_Frame_Info3.LayoutName + <Module>.smethod_5<string>(-29652519));
									if (SecondarySubFunction_AutoCAD.Objects_Clone_To_External_Drawing_V2(SecondarySubFunction_AutoCAD.ThisDwg.Database, objectIdCollection7, text17, 0))
									{
										model_Frame_Info3.frame_DrawingPath = text17;
									}
									if (blockReference != null)
									{
										blockReference = (BlockReference)transaction5.GetObject(blockReference.Id, 1);
										blockReference.Erase();
									}
									if (CS$<>8__locals2.$VB$Local_j % 2 == 0 || CS$<>8__locals2.$VB$Local_j == CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count - 1)
									{
										this.Refresh();
									}
								}
								CS$<>8__locals2.$VB$Local_j++;
							}
							transaction5.Commit();
						}
						using (Transaction transaction6 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							NTCL_CAD00810._Closure$__868-1 CS$<>8__locals9 = CS$<>8__locals2;
							int num25 = list2.Count - 1;
							CS$<>8__locals9.$VB$Local_j = num25;
							while (CS$<>8__locals2.$VB$Local_j <= 0)
							{
								list2[CS$<>8__locals2.$VB$Local_j] = (Polyline)transaction6.GetObject(list2[CS$<>8__locals2.$VB$Local_j].Id, 1);
								list2[CS$<>8__locals2.$VB$Local_j].Erase();
								CS$<>8__locals2.$VB$Local_j++;
							}
							transaction6.Commit();
						}
					}
					string name = SecondarySubFunction_AutoCAD.ThisDwg.Name;
					Database database = SecondarySubFunction_AutoCAD.ThisDwg.Database;
					try
					{
						List<string> list7 = new List<string>();
						List<string> list8 = new List<string>();
						List<string> list9 = new List<string>();
						string[] array12 = this.ComboBox4.Text.Split(new string[] { <Module>.smethod_3<string>(1828302209) }, StringSplitOptions.RemoveEmptyEntries);
						string[] array13 = this.ComboBox3.Text.Split(new string[] { <Module>.smethod_3<string>(1828302209) }, StringSplitOptions.RemoveEmptyEntries);
						using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
						{
							using (Transaction transaction7 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
							{
								list7 = SecondarySubFunction_AutoCAD.Layer_Get_All_Names(transaction7, SecondarySubFunction_AutoCAD.oCadDatabase);
								transaction7.Commit();
							}
						}
						list8 = SecondarySubFunction_NonCAD.StringList_Filter_By_Wildcard(list7, array12);
						list9 = SecondarySubFunction_NonCAD.StringList_Filter_By_Wildcard(list7, array13);
						NTCL_CAD00810._Closure$__868-1 CS$<>8__locals10 = CS$<>8__locals2;
						int num26 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count - 1;
						CS$<>8__locals10.$VB$Local_j = 0;
						while (CS$<>8__locals2.$VB$Local_j <= num26)
						{
							if (this.ProgressBar1.Value < this.ProgressBar1.Maximum)
							{
								this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
							}
							this.TextBox1.AppendText(string.Concat(new string[]
							{
								<Module>.smethod_6<string>(-731295262),
								(CS$<>8__locals2.$VB$Local_j + 1).ToString(),
								<Module>.smethod_2<string>(-1184848135),
								CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count.ToString(),
								<Module>.smethod_2<string>(912832557)
							}));
							if (CS$<>8__locals2.$VB$Local_j % 5 == 0)
							{
								base.Update();
							}
							Model_Frame_Info model_Frame_Info4 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j];
							text5 = model_Frame_Info4.frame_DrawingPath;
							if (text5 != null && File.Exists(text5))
							{
								IntPtr foregroundWindow = SecondarySubFunction_AutoCAD.GetForegroundWindow();
								Autodesk.AutoCAD.ApplicationServices.Core.Application.MainWindow.WindowState = 1;
								if (Strings.InStr(SecondarySubFunction_AutoCAD.Set_Active_Drawing(text5, <Module>.smethod_2<string>(1833019133), ref SecondarySubFunction_AutoCAD.ThisDwg, false, false, true), <Module>.smethod_5<string>(-432670083), CompareMethod.Binary) <= 0)
								{
									Thread.Sleep(300);
									SecondarySubFunction_AutoCAD.SetForegroundWindow(foregroundWindow);
									using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
									{
										if (HostApplicationServices.WorkingDatabase != SecondarySubFunction_AutoCAD.ThisDwg.Database)
										{
											HostApplicationServices.WorkingDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
										}
										SecondarySubFunction_AutoCAD.ed = SecondarySubFunction_AutoCAD.ThisDwg.Editor;
										SecondarySubFunction_AutoCAD.oCadDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
										SecondarySubFunction_AutoCAD.ThisDrawingVBA = (AcadDocument)(DocumentExtension.GetAcadDocument(SecondarySubFunction_AutoCAD.ThisDwg) as IAcadDocument);
										base.Hide();
										if (this.RadioButton1.Checked)
										{
											ObjectId objectId3 = NTCL_CAD00810.Set_Viewport_to_Fit_Frame(SecondarySubFunction_AutoCAD.ThisDwg, model_Frame_Info4, 1, text3, mediaBounds, array3, false, num4, text6, plotSettings, this.CheckBox12.Checked, 1, null);
											if (!flag2 || !(objectId3 != ObjectId.Null) || !objectId3.IsValid)
											{
												goto IL_26C0;
											}
											using (Transaction transaction8 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
											{
												Viewport viewport = (Viewport)transaction8.GetObject(objectId3, 0);
												string text21 = this.strTitleBlockLayer;
												short num27 = 4;
												Transaction transaction4 = transaction8;
												SecondarySubFunction_AutoCAD.Layer_Create(text21, num27, ref transaction4, true, false, null);
												NTCL_CAD00810.insert_Title_Block_at_Viewport(transaction8, new Viewport[] { viewport }.ToList<Viewport>(), text11, x / num4, y / num4, viewport.OwnerId, this.strTitleBlockLayer, array3[0] / num4, array3[1] / num4, array3[2] / num4, array3[3] / num4);
												transaction8.Commit();
												goto IL_26C0;
											}
										}
										NTCL_CAD00810.Set_Viewport_to_Fit_Frame(SecondarySubFunction_AutoCAD.ThisDwg, model_Frame_Info4, 1, text3, mediaBounds, array3, true, num4, text6, null, this.CheckBox12.Checked, num, this.ViewportCenterDic);
										IL_26C0:
										if (!SecondarySubFunction_AutoCAD.ThisDwg.Database.TileMode)
										{
											using (Transaction transaction9 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
											{
												SecondarySubFunction_AutoCAD.ThisDwg.Database.TileMode = true;
												transaction9.Commit();
											}
										}
										using (Transaction transaction10 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
										{
											if (HostApplicationServices.WorkingDatabase != SecondarySubFunction_AutoCAD.ThisDwg.Database)
											{
												HostApplicationServices.WorkingDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
											}
											NTCL_CAD00810.Move_Rotate_Trim_objects_in_Drawing(transaction10, SecondarySubFunction_AutoCAD.ThisDwg, CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j], <Module>.smethod_6<string>(1677604745), true, list8, this.CheckBox4.Checked, list9, this.CheckBox1.Checked, this.CheckBox2.Checked, this.CheckBox3.Checked, this.CheckBox11.Checked, <Module>.smethod_3<string>(-1056721177), <Module>.smethod_4<string>(-1543782366));
											transaction10.Commit();
										}
									}
									DocumentExtension.CloseAndSave(SecondarySubFunction_AutoCAD.ThisDwg, SecondarySubFunction_AutoCAD.ThisDwg.Name);
								}
							}
							CS$<>8__locals2.$VB$Local_j++;
						}
						preferences.Display.LayoutCreateViewport = layoutCreateViewport;
						preferences.Display.LayoutShowPlotSetup = layoutShowPlotSetup;
						Autodesk.AutoCAD.ApplicationServices.Core.Application.SetSystemVariable(<Module>.smethod_6<string>(-261517183), num6);
						SecondarySubFunction_AutoCAD.Set_Active_Drawing(name, <Module>.smethod_5<string>(1059068017), ref SecondarySubFunction_AutoCAD.ThisDwg, false, false, true);
					}
					catch (Exception ex9)
					{
					}
					finally
					{
						Autodesk.AutoCAD.ApplicationServices.Core.Application.MainWindow.WindowState = 2;
						if (database != null && HostApplicationServices.WorkingDatabase != database)
						{
							HostApplicationServices.WorkingDatabase = database;
						}
					}
				}
			}
			catch (Exception ex10)
			{
			}
			finally
			{
				using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
				{
					using (Transaction transaction11 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
					{
						DBObjectCollection dbobjectCollection3;
						if (dbobjectCollection3 != null)
						{
							try
							{
								foreach (object obj5 in dbobjectCollection3)
								{
									Entity entity7 = (Entity)obj5;
									if (entity7 != null && !entity7.IsErased)
									{
										entity7 = (Entity)transaction11.GetObject(entity7.Id, 1);
										entity7.Erase();
									}
								}
							}
							finally
							{
								IEnumerator enumerator9;
								if (enumerator9 is IDisposable)
								{
									(enumerator9 as IDisposable).Dispose();
								}
							}
						}
						transaction11.Commit();
					}
				}
				base.Show();
			}
			checked
			{
				try
				{
					List<string> list10 = new List<string>();
					this.ListBox1.Items.Clear();
					int num28 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 1;
					for (int k = 0; k <= num28; k++)
					{
						if (CS$<>8__locals1.$VB$Local_FrameInfo_List[k].frame_DrawingPath != null)
						{
							list10.Add(CS$<>8__locals1.$VB$Local_FrameInfo_List[k].frame_DrawingPath);
						}
					}
					if (list10.Count > 0)
					{
						this.ListBox1.Items.AddRange(list10.ToArray());
						this.Button11_Click(this.Button11, new EventArgs(), this.ComboBox18.Text);
					}
					if (!this.TabControl1.Visible)
					{
						this.Button16_Click(this.Button16, new EventArgs());
					}
					if (Operators.CompareString(this.TabControl1.SelectedTab.Name, this.TabPage2.Name, false) != 0)
					{
						this.TabControl1.SelectedTab = this.TabPage2;
					}
					this.LastMode = 3;
					this.ProgressBar1.Value = this.ProgressBar1.Maximum;
					this.TextBox1.AppendText(<Module>.smethod_6<string>(-2594786));
				}
				catch (Exception ex11)
				{
					this.TextBox1.AppendText(<Module>.smethod_6<string>(-554750873));
				}
				finally
				{
					this.TextBox1.AppendText(<Module>.smethod_2<string>(-1661205918) + DateTime.Now.ToString() + <Module>.smethod_5<string>(-1666855039));
				}
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0003B794 File Offset: 0x00039994
		[MethodImpl(MethodImplOptions.NoOptimization)]
		private void ToolStrip3_FrameInit3_Click(object sender, EventArgs e)
		{
			NTCL_CAD00810._Closure$__869-0 CS$<>8__locals1 = new NTCL_CAD00810._Closure$__869-0(CS$<>8__locals1);
			try
			{
				NTCL_CAD00810._Closure$__869-1 CS$<>8__locals2 = new NTCL_CAD00810._Closure$__869-1(CS$<>8__locals2);
				CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2 = CS$<>8__locals1;
				try
				{
					if (!SecondarySubFunction_NonCAD.Time_Check(SecondarySubFunction_NonCAD.Get_License_EndDate(12000)) && Strings.InStr(Assembly.GetExecutingAssembly().Location, <Module>.smethod_5<string>(-2145143008), CompareMethod.Binary) == 0)
					{
						if (Operators.CompareString(this.current_Language, <Module>.smethod_6<string>(-1356303160), false) != 0)
						{
							System.Windows.MessageBox.Show(<Module>.smethod_3<string>(274350481), <Module>.smethod_6<string>(1604752934), MessageBoxButton.OK, MessageBoxImage.Asterisk);
						}
						else
						{
							System.Windows.MessageBox.Show(<Module>.smethod_3<string>(585480454), <Module>.smethod_6<string>(1604752934), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
						return;
					}
				}
				catch (Exception ex)
				{
					return;
				}
				try
				{
					if (SecondarySubFunction_NonCAD.Get_License_Verify_Result_SubLevel(SecondarySubFunction_NonCAD.NTCL_Current_LicenseText, SecondarySubFunction_NonCAD.NTCL_Trial_Expiry_Date, SecondarySubFunction_NonCAD.NTCL_Paid_Expiry_Date, ref SecondarySubFunction_NonCAD.NTCL_Remaining_Day) == 0)
					{
						this.Text = Conversions.ToString(this.Form_LicenseStatusCaption);
						System.Windows.MessageBox.Show(SecondarySubFunction_NonCAD.SubLevel_LicenseVerify_Fail_Message(this.myLicenseTypeConst, this.current_Language, this.Form_verifyResult), <Module>.smethod_5<string>(1191815567), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						return;
					}
					if (SecondarySubFunction_NonCAD.NTCL_Remaining_Day < 14.0 && !SecondarySubFunction_NonCAD.NTCL_is_License_ONLINE)
					{
						this.Form_LicenseStatusCaption = SecondarySubFunction_NonCAD.NTCL_Remaining_Day.ToString(<Module>.smethod_2<string>(-410221874)) + <Module>.smethod_6<string>(-1097380763);
						this.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(this.Form_LicenseStatusCaption, <Module>.smethod_6<string>(-110362065)), this.Form_BaseCaption));
					}
				}
				catch (Exception ex2)
				{
				}
				if (!SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					return;
				}
				SecondarySubFunction_AutoCAD.oCadDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
				SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
				this.TextBox1.AppendText(<Module>.smethod_4<string>(1971006569) + DateTime.Now.ToString() + <Module>.smethod_4<string>(-1960863599));
				this.TextBox1.AppendText(<Module>.smethod_3<string>(2064031999));
				this.TextBox1.AppendText(<Module>.smethod_3<string>(1656896814));
				SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Object_By_Scale_Value(1.0, SecondarySubFunction_AutoCAD.ThisDwg.Database);
				PlotRotation plotRotation = 0;
				string text = <Module>.smethod_4<string>(-490402449);
				string text2 = this.strLAFrameLayer;
				string text3 = this.strViewportLayer;
				bool flag;
				if (!this.RadioButton2.Checked || !File.Exists(this.TemplateFullPath))
				{
					this.RadioButton1.Checked = true;
				}
				else
				{
					flag = true;
				}
				int num = -1;
				string text4 = this.ComboBox08.Text;
				int.TryParse(this.ComboBox08.Text, out num);
				using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
				{
					using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
					{
						if (SecondarySubFunction_AutoCAD.Is_in_ModelSpace_or_PaperSpace_V2() != 1)
						{
							if (SecondarySubFunction_AutoCAD.Is_in_ModelSpace_or_PaperSpace_V2() == 2)
							{
								SecondarySubFunction_AutoCAD.Switch_To_PaperSpace();
								SecondarySubFunction_AutoCAD.ThisDwg.Database.TileMode = true;
							}
						}
						else
						{
							SecondarySubFunction_AutoCAD.ThisDwg.Database.TileMode = true;
						}
						transaction.Commit();
					}
				}
				string text5;
				try
				{
					text5 = this.ComboBox18.Text;
					if (!Directory.Exists(text5))
					{
						this.Button17_Click(this.Button17, new EventArgs());
						text5 = this.ComboBox18.Text;
					}
					if (!SecondarySubFunction_NonCAD.is_Folder_Writable(text5))
					{
						string[] array = new string[]
						{
							string.Format(<Module>.smethod_6<string>(2009533477), text5),
							string.Format(<Module>.smethod_6<string>(-223426316), text5),
							string.Format(<Module>.smethod_5<string>(1717201022), text5),
							string.Format(<Module>.smethod_3<string>(1270341393), text5),
							string.Format(<Module>.smethod_6<string>(-516660006), text5),
							string.Format(<Module>.smethod_3<string>(846073248), text5),
							string.Format(<Module>.smethod_2<string>(-1700333498), text5)
						};
						System.Windows.MessageBox.Show(array[this.LanguageIDNumber], <Module>.smethod_3<string>(151784128), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						SecondarySubFunction_NonCAD.Init_User_NTCL_Document_Folder(ref text5);
						this.ComboBox18.Text = text5;
					}
				}
				catch (Exception ex3)
				{
					SecondarySubFunction_NonCAD.Init_User_NTCL_Document_Folder(ref text5);
					this.ComboBox18.Text = text5;
				}
				string text6;
				if (flag)
				{
					if (this.ComboBox01.Items.IndexOf(this.ComboBox01.Text) < 0)
					{
						string[] array2 = new string[]
						{
							string.Format(<Module>.smethod_2<string>(260675293), <Module>.smethod_3<string>(49797539)),
							string.Format(<Module>.smethod_2<string>(-1102698026), <Module>.smethod_2<string>(1426577354)),
							string.Format(<Module>.smethod_2<string>(1808736507), <Module>.smethod_6<string>(1791273171)),
							string.Format(<Module>.smethod_6<string>(1628933855), <Module>.smethod_5<string>(1018278720)),
							string.Format(<Module>.smethod_6<string>(1663245148), <Module>.smethod_6<string>(1791273171)),
							string.Format(<Module>.smethod_3<string>(-916134898), <Module>.smethod_6<string>(1791273171)),
							string.Format(<Module>.smethod_2<string>(-887770965), <Module>.smethod_4<string>(1695926836))
						};
						System.Windows.MessageBox.Show(array2[this.LanguageIDNumber], <Module>.smethod_6<string>(1604752934), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						this.ComboBox01.BackColor = Color.LightSalmon;
						return;
					}
					text6 = this.ComboBox01.Text;
				}
				double num2;
				double num3;
				double num4;
				try
				{
					if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_2<string>(482978435), false) != 0)
					{
						num2 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
						num3 = 1.0 / (SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 100.0) * 12.0);
						num4 = 25.4;
					}
					else
					{
						num2 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
						num3 = 1.0 / SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 1000.0);
						num4 = 1.0;
					}
				}
				catch (Exception ex4)
				{
					if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_2<string>(482978435), false) == 0)
					{
						num3 = 0.001;
					}
					else
					{
						num3 = 0.0008333333333333334;
					}
				}
				List<double> list;
				if (this.RadioButton2.Checked)
				{
					if (this.ViewportSizeScaleDic != null && this.ViewportSizeScaleDic.ContainsKey(num))
					{
						num3 = this.ViewportSizeScaleDic[num].Z * num2;
					}
					else
					{
						Document thisDwg = SecondarySubFunction_AutoCAD.ThisDwg;
						string templateFullPath = this.TemplateFullPath;
						string text7 = text6;
						string text8 = "";
						list = SecondarySubFunction_AutoCAD.Get_Viewport_Info_From_Template_Drawing(thisDwg, templateFullPath, text7, ref text8);
						num3 = list[2] * num2;
					}
				}
				try
				{
					string text9 = SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Name_By_Scale_Value(num3 / num2, SecondarySubFunction_AutoCAD.ThisDwg.Database);
					if (text9.Length < 1)
					{
						if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_6<string>(1771925650), false) != 0)
						{
							text9 = <Module>.smethod_3<string>(-1387543948) + this.ComboBox02.Text;
						}
						else
						{
							text9 = <Module>.smethod_6<string>(36100256) + this.ComboBox02.Text + <Module>.smethod_4<string>(705212777);
						}
						SecondarySubFunction_AutoCAD.Add_Annotation_Scale_Civil3D(text9, num3, this.current_MeasurementSystem, false);
					}
					else
					{
						SecondarySubFunction_AutoCAD.Get_Annotation_Scale_Object_By_Scale_Value(num3 / num2, SecondarySubFunction_AutoCAD.ThisDwg.Database);
					}
				}
				catch (Exception ex5)
				{
				}
				if (this.ComboBox05.SelectedIndex > -1)
				{
					text = this.ComboBox05.Text;
				}
				double[] array3 = new double[4];
				MediaBounds mediaBounds = this.SinglePaperBoundListDic[this.ComboBox04.Text];
				double x = mediaBounds.PageSize.X;
				double y = mediaBounds.PageSize.Y;
				Point2d point2d = Plot_SecondarySubFunction.Plot_Offset_Read_From_PaperBound(mediaBounds);
				array3[0] = Conversions.ToDouble(this.TextBox_Gap_Top.Text) * num4;
				array3[1] = Conversions.ToDouble(this.TextBox_Gap_Bottom.Text) * num4;
				array3[2] = Conversions.ToDouble(this.TextBox_Gap_Left.Text) * num4;
				array3[3] = Conversions.ToDouble(this.TextBox_Gap_Right.Text) * num4;
				PlotSettings plotSettings;
				try
				{
					string text10 = <Module>.smethod_4<string>(1688180319) + text4;
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction2 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							Plot_SecondarySubFunction.PageSetup_Create(transaction2, text10, SecondarySubFunction_AutoCAD.ThisDwg, this.ComboBox03.Text, this.ComboBox04.Text, false, this.current_MeasurementSystem, true, ref plotSettings, plotRotation, text);
							if (text10.Length > 0 && plotSettings != null)
							{
								PlotSettingsValidator.Current.SetPlotType(plotSettings, 5);
								int num5 = Conversions.ToInteger(Autodesk.AutoCAD.ApplicationServices.Core.Application.GetSystemVariable(<Module>.smethod_4<string>(-1908757671)));
								if (num5 == 1)
								{
									PlotSettingsValidator.Current.SetPlotOrigin(plotSettings, new Point2d(0.0, 0.0));
								}
								else
								{
									PlotSettingsValidator.Current.SetPlotOrigin(plotSettings, Plot_SecondarySubFunction.Plot_Offset_Calibration(ref plotSettings, new Point2d(-point2d.X, -point2d.Y)));
								}
								PlotSettingsValidator.Current.SetZoomToPaperOnUpdate(plotSettings, true);
							}
							transaction2.Commit();
						}
					}
				}
				catch (Exception ex6)
				{
				}
				AcadPreferences preferences = SecondarySubFunction_AutoCAD.AcadApp.Preferences;
				bool layoutCreateViewport = preferences.Display.LayoutCreateViewport;
				bool layoutShowPlotSetup = preferences.Display.LayoutShowPlotSetup;
				int num6 = Conversions.ToInteger(Autodesk.AutoCAD.ApplicationServices.Core.Application.GetSystemVariable(<Module>.smethod_3<string>(-1005271767)));
				preferences.Display.LayoutCreateViewport = false;
				preferences.Display.LayoutShowPlotSetup = false;
				Autodesk.AutoCAD.ApplicationServices.Core.Application.SetSystemVariable(<Module>.smethod_3<string>(-1005271767), 1);
				if (y > x)
				{
					this.ComboBox06.SelectedIndex = 0;
				}
				else
				{
					this.ComboBox06.SelectedIndex = 1;
				}
				string currentLayout = LayoutManager.Current.CurrentLayout;
				bool flag2 = false;
				new List<Polyline>();
				base.Hide();
				string text11;
				if (!flag && this.CheckBox15.Enabled && this.CheckBox15.Checked)
				{
					text11 = this.ComboBox23.Text;
					if (SecondarySubFunction_AutoCAD.Is_Block_Exist(text11))
					{
						flag2 = true;
					}
				}
				checked
				{
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction3 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							List<string> list2 = new List<string>();
							new List<string>();
							new List<string>();
							string[] array4 = this.ComboBox4.Text.Split(new string[] { <Module>.smethod_3<string>(1828302209) }, StringSplitOptions.RemoveEmptyEntries);
							string[] array5 = this.ComboBox3.Text.Split(new string[] { <Module>.smethod_2<string>(-1677242180) }, StringSplitOptions.RemoveEmptyEntries);
							ObjectIdCollection objectIdCollection = new ObjectIdCollection();
							bool flag3 = !this.CheckBox6.Checked;
							try
							{
								Conversions.ToDouble(this.ComboBox5.Text);
							}
							catch (Exception ex7)
							{
							}
							try
							{
							}
							catch (Exception ex8)
							{
							}
							list2 = SecondarySubFunction_AutoCAD.Layer_Get_All_Names(transaction3, SecondarySubFunction_AutoCAD.oCadDatabase);
							SecondarySubFunction_NonCAD.StringList_Filter_By_Wildcard(list2, array4);
							SecondarySubFunction_NonCAD.StringList_Filter_By_Wildcard(list2, array5);
							BlockTableRecord blockTableRecord = (BlockTableRecord)transaction3.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database), 1);
							string text12 = text3;
							short num7 = 34;
							Transaction transaction4 = transaction3;
							SecondarySubFunction_AutoCAD.Layer_Create(text12, num7, ref transaction4, this.RadioButton1.Checked, false, null);
							string text13 = text2;
							short num8 = 31;
							transaction4 = transaction3;
							SecondarySubFunction_AutoCAD.Layer_Create(text13, num8, ref transaction4, true, false, null);
							string text14 = this.strNorthBlockLayer;
							short num9 = 2;
							transaction4 = transaction3;
							SecondarySubFunction_AutoCAD.Layer_Create(text14, num9, ref transaction4, true, false, null);
							TypedValue[] array6 = new TypedValue[2];
							array6.SetValue(new TypedValue(0, <Module>.smethod_2<string>(-1239690952)), 0);
							array6.SetValue(new TypedValue(67, 0), 1);
							SelectionFilter selectionFilter = new SelectionFilter(array6);
							transaction4 = transaction3;
							DBObjectCollection dbobjectCollection = SecondarySubFunction_AutoCAD.SelectAll(ref transaction4, false, selectionFilter, this.DefaultPlotAreaBlockName);
							if (dbobjectCollection == null || dbobjectCollection.Count < 1)
							{
								string[] array7 = new string[]
								{
									<Module>.smethod_3<string>(-1312118500),
									<Module>.smethod_3<string>(-1462969396),
									<Module>.smethod_6<string>(-1536781647),
									<Module>.smethod_6<string>(813471622),
									<Module>.smethod_4<string>(1704140971),
									<Module>.smethod_3<string>(-373583640),
									<Module>.smethod_4<string>(-1563733181)
								};
								System.Windows.MessageBox.Show(array7[this.LanguageIDNumber], <Module>.smethod_3<string>(151784128), MessageBoxButton.OK, MessageBoxImage.Exclamation);
								this.Button12.BackColor = Color.LightSalmon;
								this.Button12.ForeColor = Color.Black;
								return;
							}
							string text15 = this.ComboBox6.Text;
							int num10 = -1;
							int.TryParse(this.ComboBox19.Text, out num10);
							bool flag4 = num == num10 && this.CheckBox7.Checked && SecondarySubFunction_AutoCAD.Is_Block_Exist(text15, transaction3);
							List<BlockReference> list3;
							if (flag4)
							{
								TypedValue[] array8 = new TypedValue[3];
								array8.SetValue(new TypedValue(0, <Module>.smethod_6<string>(1677759269)), 0);
								array8.SetValue(new TypedValue(8, this.strNorthBlockLayer), 1);
								array8.SetValue(new TypedValue(67, 0), 2);
								SelectionFilter selectionFilter2 = new SelectionFilter(array8);
								transaction4 = transaction3;
								DBObjectCollection dbobjectCollection2 = SecondarySubFunction_AutoCAD.SelectAll(ref transaction4, true, selectionFilter2);
								list3 = dbobjectCollection2.ToListBlockRef();
							}
							base.Show();
							CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List = this.init_Frame_Info_from_Rectangle_Block(transaction3, Conversions.ToInteger(text4), dbobjectCollection, num3, num2, new Point3d(double.NaN, 0.0, 0.0), true, 0.0, 0.0);
							if (CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List == null || CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count < 1)
							{
								return;
							}
							if (list == null)
							{
								Document thisDwg2 = SecondarySubFunction_AutoCAD.ThisDwg;
								string templateFullPath2 = this.TemplateFullPath;
								string text16 = text6;
								string text8 = "";
								list = SecondarySubFunction_AutoCAD.Get_Viewport_Info_From_Template_Drawing(thisDwg2, templateFullPath2, text16, ref text8);
							}
							NTCL_CAD00810._Closure$__869-1 CS$<>8__locals3 = CS$<>8__locals2;
							int num11 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count - 1;
							CS$<>8__locals3.$VB$Local_j = 0;
							while (CS$<>8__locals2.$VB$Local_j <= num11)
							{
								CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].fitScale = this.Calculate_fit_Scale_FrameInfo(CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].ModelWidth, CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].ModelHeight, new double[] { x, y }, array3, num4, this.TemplateFullPath, list);
								CS$<>8__locals2.$VB$Local_j++;
							}
							if (!SecondarySubFunction_AutoCAD.ThisDwg.IsNamedDrawing)
							{
								string[] array9 = new string[]
								{
									<Module>.smethod_6<string>(1428054021),
									<Module>.smethod_3<string>(-1487832400),
									<Module>.smethod_5<string>(1685057125),
									<Module>.smethod_3<string>(-1893244183),
									<Module>.smethod_2<string>(916727506),
									<Module>.smethod_2<string>(-186955657),
									<Module>.smethod_3<string>(1845460434)
								};
								MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show(array9[this.LanguageIDNumber], <Module>.smethod_2<string>(1882226435), MessageBoxButton.OKCancel, MessageBoxImage.Asterisk, MessageBoxResult.OK);
								if (messageBoxResult == MessageBoxResult.OK)
								{
									SecondarySubFunction_AutoCAD.AcadApp.ActiveDocument.SendCommand(<Module>.smethod_4<string>(171481581));
								}
								if (!SecondarySubFunction_AutoCAD.ThisDwg.IsNamedDrawing)
								{
									this.TextBox1.AppendText(<Module>.smethod_2<string>(-302276806));
									return;
								}
							}
							NTCL_CAD00810._Closure$__869-1 CS$<>8__locals4 = CS$<>8__locals2;
							int num12 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count - 1;
							CS$<>8__locals4.$VB$Local_j = 0;
							while (CS$<>8__locals2.$VB$Local_j <= num12)
							{
								Model_Frame_Info model_Frame_Info = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j];
								string text17 = Path.Combine(text5, model_Frame_Info.LayoutName + <Module>.smethod_5<string>(-29652519));
								if (SecondarySubFunction_NonCAD.Is_File_Opening_Locked(text17, true))
								{
									string[] array10 = new string[]
									{
										string.Format(<Module>.smethod_6<string>(1681988494), text17, <Module>.smethod_3<string>(49797539)),
										string.Format(<Module>.smethod_4<string>(875613036), text17, <Module>.smethod_4<string>(1695926836)),
										string.Format(<Module>.smethod_6<string>(-1889870425), text17, <Module>.smethod_6<string>(1791273171)),
										string.Format(<Module>.smethod_2<string>(1775244442), text17, <Module>.smethod_4<string>(1695926836)),
										string.Format(<Module>.smethod_3<string>(487802370), text17, <Module>.smethod_3<string>(49797539)),
										string.Format(<Module>.smethod_6<string>(-140444133), text17, <Module>.smethod_3<string>(49797539)),
										string.Format(<Module>.smethod_6<string>(436047399), text17, <Module>.smethod_2<string>(1426577354))
									};
									System.Windows.MessageBox.Show(array10[this.LanguageIDNumber], <Module>.smethod_2<string>(1882226435), MessageBoxButton.OK, MessageBoxImage.Exclamation);
									return;
								}
								string text18;
								if (CS$<>8__locals2.$VB$Local_j == 0)
								{
									bool flag5;
									if (this.RadioButton1.Checked)
									{
										flag5 = SecondarySubFunction_AutoCAD.Create_New_Drawing_WithoutLayout_WithoutViewport_Import_Template(SecondarySubFunction_AutoCAD.ThisDwg.Database, text17, model_Frame_Info.LayoutName, this.CheckBox10.Checked, null, true, null);
									}
									else if (flag5 = SecondarySubFunction_AutoCAD.Create_New_Drawing_WithoutLayout_WithoutViewport_Import_Template(SecondarySubFunction_AutoCAD.ThisDwg.Database, text17, text6, this.CheckBox10.Checked, this.TemplateFullPath, true, null))
									{
										NTCL_CAD00810.Open_Drawing_And_Activate_Layout(text17, text6);
									}
									if (!flag5)
									{
										string[] array11 = new string[]
										{
											string.Format(<Module>.smethod_6<string>(1076173593), text17),
											string.Format(<Module>.smethod_2<string>(1730481347), text17),
											string.Format(<Module>.smethod_3<string>(1190632705), text17),
											string.Format(<Module>.smethod_2<string>(792517943), text17),
											string.Format(<Module>.smethod_4<string>(1126284173), text17),
											string.Format(<Module>.smethod_6<string>(-960894290), text17),
											string.Format(<Module>.smethod_2<string>(782438221), text17)
										};
										System.Windows.MessageBox.Show(array11[this.LanguageIDNumber], <Module>.smethod_3<string>(151784128), MessageBoxButton.OK, MessageBoxImage.Exclamation);
										return;
									}
									if (flag2)
									{
										SecondarySubFunction_AutoCAD.Block_Definitions_Write_To_External_Drawing(new string[] { text11 }, text17);
									}
									text18 = text17;
								}
								else if (text18 != null && File.Exists(text18))
								{
									FileSystem.FileCopy(text18, text17);
								}
								model_Frame_Info.frame_DrawingPath = text17;
								CS$<>8__locals2.$VB$Local_j++;
							}
							this.ProgressBar1.Maximum = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count * 2;
							this.ProgressBar1.Value = 0;
							if (!this.Form_ExtendedStatus)
							{
								this.Button55_Click(this.Button55, new EventArgs());
							}
							if (this.CheckBox5.Checked && this.CheckBox5.Enabled)
							{
								this.TextBox1.AppendText(<Module>.smethod_2<string>(-1823993803));
								ObjectIdCollection objectIdCollection2 = new ObjectIdCollection();
								HashSet<ObjectId> hashSet = new HashSet<ObjectId>();
								try
								{
									foreach (Model_Frame_Info model_Frame_Info2 in CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List)
									{
										using (ObjectIdCollection objectIdCollection3 = SecondarySubFunction_AutoCAD.SelectPolygon_Crossing(model_Frame_Info2.Frame_Coord, null))
										{
											if (objectIdCollection3 != null && objectIdCollection3.Count >= 1)
											{
												NTCL_CAD00810._Closure$__869-1 CS$<>8__locals5 = CS$<>8__locals2;
												int num13 = objectIdCollection3.Count - 1;
												CS$<>8__locals5.$VB$Local_j = 0;
												while (CS$<>8__locals2.$VB$Local_j <= num13)
												{
													hashSet.Add(objectIdCollection3[CS$<>8__locals2.$VB$Local_j]);
													CS$<>8__locals2.$VB$Local_j++;
												}
											}
										}
									}
								}
								finally
								{
									List<Model_Frame_Info>.Enumerator enumerator;
									((IDisposable)enumerator).Dispose();
								}
								if (hashSet.Count > 0)
								{
									NTCL_CAD00810._Closure$__869-1 CS$<>8__locals6 = CS$<>8__locals2;
									int num14 = hashSet.Count - 1;
									CS$<>8__locals6.$VB$Local_j = 0;
									while (CS$<>8__locals2.$VB$Local_j <= num14)
									{
										objectIdCollection2.Add(hashSet.ElementAtOrDefault(CS$<>8__locals2.$VB$Local_j));
										CS$<>8__locals2.$VB$Local_j++;
									}
									ObjectIdCollection objectIdCollection5;
									ObjectIdCollection objectIdCollection4 = SecondarySubFunction_AutoCAD.Filter_AutoCAD_Civil3D_Object_V2(objectIdCollection2, ref objectIdCollection5);
									if (objectIdCollection4 != null && objectIdCollection4.Count > 0)
									{
										HashSet<ObjectId> hashSet2 = new HashSet<ObjectId>();
										this.ProgressBar1.Maximum = this.ProgressBar1.Maximum + objectIdCollection4.Count + 5;
										DBObjectCollection dbobjectCollection3 = new DBObjectCollection();
										int num15 = objectIdCollection4.Count - 1;
										int i = 0;
										while (i <= num15)
										{
											Entity entity = (Entity)transaction3.GetObject(objectIdCollection4[i], 0);
											DBObjectCollection dbobjectCollection4 = new DBObjectCollection();
											bool flag6 = true;
											bool flag7 = false;
											this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
											this.TextBox1.AppendText(string.Concat(new string[]
											{
												<Module>.smethod_5<string>(-38398411),
												(i + 1).ToString(),
												<Module>.smethod_5<string>(548837135),
												objectIdCollection4.Count.ToString(),
												<Module>.smethod_5<string>(-192709215)
											}));
											if (i % 5 == 0)
											{
												this.Refresh();
											}
											if ((this.ToolStrip1_COGO.Checked && Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_6<string>(-1542219222), CompareMethod.Text) > 0) || Operators.CompareString(entity.Id.ObjectClass.Name, <Module>.smethod_4<string>(1260539156), false) == 0 || Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_4<string>(-1559976827), CompareMethod.Text) > 0 || Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_6<string>(109261115), CompareMethod.Text) > 0)
											{
												flag6 = false;
											}
											if ((this.ToolStrip1_COGO.Checked && Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_2<string>(782987479), CompareMethod.Text) > 0) || (this.ToolStrip1_Alignment.Checked && Operators.CompareString(entity.Id.ObjectClass.Name, <Module>.smethod_2<string>(48680106), false) == 0) || (this.ToolStrip1_Surface.Checked && Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_3<string>(694335386), CompareMethod.Text) > 0) || (this.ToolStrip1_Corridor.Checked && Strings.InStr(entity.Id.ObjectClass.Name, <Module>.smethod_6<string>(109261115), CompareMethod.Text) > 0))
											{
												flag7 = true;
												List<Entity> list4 = NTCL_CAD00810.Civil3D_Objects_Explode_to_nonBlock_object(entity, ref hashSet2);
												if (list4 != null && list4.Count > 0)
												{
													try
													{
														foreach (Entity entity2 in list4)
														{
															blockTableRecord.AppendEntity(entity2);
															transaction3.AddNewlyCreatedDBObject(entity2, true);
															entity2.Draw();
															dbobjectCollection3.Add(entity2);
														}
													}
													finally
													{
														List<Entity>.Enumerator enumerator2;
														((IDisposable)enumerator2).Dispose();
													}
												}
											}
											if (!this.ToolStrip1_Other.Checked || !flag6)
											{
												if (!flag7)
												{
													entity.Explode(dbobjectCollection4);
													if (dbobjectCollection4 != null && dbobjectCollection4.Count > 0)
													{
														try
														{
															foreach (object obj in dbobjectCollection4)
															{
																Entity entity3 = (Entity)obj;
																blockTableRecord.AppendEntity(entity3);
																transaction3.AddNewlyCreatedDBObject(entity3, true);
																entity3.Draw();
																dbobjectCollection3.Add(entity3);
															}
														}
														finally
														{
															IEnumerator enumerator3;
															if (enumerator3 is IDisposable)
															{
																(enumerator3 as IDisposable).Dispose();
															}
														}
													}
												}
												if (dbobjectCollection3 != null && dbobjectCollection3.Count > 0)
												{
													try
													{
														foreach (object obj2 in dbobjectCollection3)
														{
															Entity entity4 = (Entity)obj2;
															if (entity4.GetType() == typeof(Face))
															{
																Polyline3d polyline3d = SecondarySubFunction_AutoCAD.Face3D_To_Polyline3D(transaction3, entity4 as Face, blockTableRecord);
																polyline3d.Draw();
																if (polyline3d != null)
																{
																	dbobjectCollection3.Add(polyline3d);
																}
															}
														}
													}
													finally
													{
														IEnumerator enumerator4;
														if (enumerator4 is IDisposable)
														{
															(enumerator4 as IDisposable).Dispose();
														}
													}
													int num16 = dbobjectCollection3.Count - 1;
													for (int j = num16; j >= 0; j += -1)
													{
														if (dbobjectCollection3[j].GetType() == typeof(Face))
														{
															if (dbobjectCollection3[j].Id == ObjectId.Null)
															{
																dbobjectCollection3[j].Dispose();
															}
															else
															{
																dbobjectCollection3[j].Erase();
															}
															dbobjectCollection3.Remove(dbobjectCollection3[j]);
														}
													}
												}
												i++;
											}
											else
											{
												for (;;)
												{
													IL_190F:
													List<Entity> list4 = NTCL_CAD00810.Civil3D_Objects_Explode_to_nonBlock_object(entity, ref hashSet2);
												}
											}
										}
										if (hashSet2 != null && hashSet2.Count > 0)
										{
											try
											{
												foreach (ObjectId objectId in hashSet2)
												{
													if (!(objectId == ObjectId.Null))
													{
														BlockTableRecord blockTableRecord2 = (BlockTableRecord)transaction3.GetObject(objectId, 1);
														if (blockTableRecord2.GetBlockReferenceIds(false, false).Count < 1)
														{
															blockTableRecord2.Erase();
														}
													}
												}
												goto IL_191C;
											}
											finally
											{
												HashSet<ObjectId>.Enumerator enumerator5;
												((IDisposable)enumerator5).Dispose();
											}
											goto IL_190F;
										}
									}
								}
							}
							IL_191C:
							NTCL_CAD00810._Closure$__869-1 CS$<>8__locals7 = CS$<>8__locals2;
							int num17 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count - 1;
							CS$<>8__locals7.$VB$Local_j = 0;
							while (CS$<>8__locals2.$VB$Local_j <= num17)
							{
								if (this.ProgressBar1.Value < this.ProgressBar1.Maximum)
								{
									this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
								}
								this.TextBox1.AppendText(string.Concat(new string[]
								{
									<Module>.smethod_3<string>(162960976),
									text4,
									<Module>.smethod_4<string>(1003765870),
									(CS$<>8__locals2.$VB$Local_j + 1).ToString(),
									<Module>.smethod_4<string>(-833782571),
									CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count.ToString(),
									<Module>.smethod_3<string>(958324454)
								}));
								new ObjectIdCollection();
								Model_Frame_Info model_Frame_Info3 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j];
								Polyline polyline;
								BlockReference blockReference;
								if (!(blockTableRecord.Id == SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database)))
								{
									List<Point3d> list5 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].Frame_Coord.ToList<Point3d>();
									transaction4 = transaction3;
									polyline = PaperSpace.AddLightweightPolyline(list5, ref transaction4, ref blockTableRecord, text2, true);
									polyline.Draw();
									objectIdCollection = SecondarySubFunction_AutoCAD.Get_All_Raster_Image_IDs_intersect_cover(transaction3, polyline, SecondarySubFunction_AutoCAD.ThisDwg, 1);
									if (flag4)
									{
										Point3d northBLock_Insertion_Point = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].NorthBLock_Insertion_Point;
										string text19 = text15;
										double num18 = 1.0;
										double num19 = 1.0;
										double num20 = 1.0;
										double num21 = 0.0;
										transaction4 = transaction3;
										BlockTable blockTable = null;
										blockReference = PaperSpace.InsertBlock2(northBLock_Insertion_Point, text19, num18, num19, num20, num21, ref transaction4, ref blockTableRecord, ref blockTable);
									}
								}
								else
								{
									List<Point3d> list6 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].Frame_Coord.ToList<Point3d>();
									transaction4 = transaction3;
									polyline = ModelSpace.AddLightweightPolyline(list6, ref transaction4, ref blockTableRecord, text2, true);
									polyline.Draw();
									objectIdCollection = SecondarySubFunction_AutoCAD.Get_All_Raster_Image_IDs_intersect_cover(transaction3, polyline, SecondarySubFunction_AutoCAD.ThisDwg, 0);
									if (flag4)
									{
										Point3d northBLock_Insertion_Point2 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].NorthBLock_Insertion_Point;
										string text20 = text15;
										double num22 = 1.0;
										double num23 = 1.0;
										double num24 = 1.0;
										double num25 = 0.0;
										transaction4 = transaction3;
										BlockTable blockTable = null;
										blockReference = ModelSpace.InsertBlock2(northBLock_Insertion_Point2, text20, num22, num23, num24, num25, ref transaction4, ref blockTableRecord, ref blockTable);
									}
								}
								if (blockReference != null)
								{
									if (list3 != null)
									{
										for (;;)
										{
											BlockReference blockReference2 = list3.FirstOrDefault((CS$<>8__locals2.$I0 != null) ? CS$<>8__locals2.$I0 : (CS$<>8__locals2.$I0 = (BlockReference n) => SecondarySubFunction_AutoCAD.Is_Point_Inside_Polygon_V2(n.Position, CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].Frame_Coord)));
											if (blockReference2 == null)
											{
												break;
											}
											list3.Remove(blockReference2);
											if (!blockReference2.IsWriteEnabled)
											{
												blockReference2 = (BlockReference)transaction3.GetObject(blockReference2.Id, 1);
											}
											blockReference2.Erase();
										}
									}
									Entity entity5 = blockReference;
									string text21 = this.strNorthBlockLayer;
									transaction4 = null;
									SecondarySubFunction_AutoCAD.Set_Layer(ref entity5, text21, ref transaction4);
									blockReference = (BlockReference)entity5;
									Extents3d extents3d = blockReference.GeometryExtentsBestFit();
									Vector3d vector3d = extents3d.MaxPoint - extents3d.MinPoint;
									double num26 = unchecked(0.08 * (CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].Frame_Coord[0] - CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].Frame_Coord[2]).Length) / vector3d.Length;
									blockReference.Scale(transaction3, num26, blockReference.Position);
								}
								NTCL.ThisDrawing.Application.ZoomWindow(SecondarySubFunction_AutoCAD.Get_Extents3d_From_Points(CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].Frame_Coord).Value);
								ObjectIdCollection objectIdCollection6 = SecondarySubFunction_AutoCAD.SelectPolygon_Crossing(CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j].Frame_Coord, null);
								if (objectIdCollection6 != null && objectIdCollection6.Count >= 1)
								{
									if (objectIdCollection6.Contains(polyline.Id))
									{
										objectIdCollection6.Remove(polyline.Id);
									}
									if (blockReference != null && !objectIdCollection6.Contains(blockReference.Id))
									{
										objectIdCollection6.Add(blockReference.Id);
									}
									try
									{
										foreach (object obj3 in dbobjectCollection)
										{
											BlockReference blockReference3 = (BlockReference)obj3;
											if (objectIdCollection6.Contains(blockReference3.Id))
											{
												objectIdCollection6.Remove(blockReference3.Id);
											}
										}
									}
									finally
									{
										IEnumerator enumerator6;
										if (enumerator6 is IDisposable)
										{
											(enumerator6 as IDisposable).Dispose();
										}
									}
									if (objectIdCollection != null)
									{
										try
										{
											foreach (object obj4 in objectIdCollection)
											{
												ObjectId objectId2 = ((obj4 != null) ? ((ObjectId)obj4) : default(ObjectId));
												if (!objectIdCollection6.Contains(objectId2))
												{
													objectIdCollection6.Add(objectId2);
												}
											}
										}
										finally
										{
											IEnumerator enumerator7;
											if (enumerator7 is IDisposable)
											{
												(enumerator7 as IDisposable).Dispose();
											}
										}
									}
									int num27 = objectIdCollection6.Count - 1;
									for (int i = num27; i >= 0; i += -1)
									{
										if (Strings.InStr(objectIdCollection6[i].ObjectClass.Name, <Module>.smethod_2<string>(-1314693213), CompareMethod.Binary) > 0 || Strings.InStr(objectIdCollection6[i].ObjectClass.Name.ToUpper(), <Module>.smethod_5<string>(690632053), CompareMethod.Binary) > 0 || Strings.InStr(objectIdCollection6[i].ObjectClass.Name.ToUpper(), <Module>.smethod_3<string>(238386424), CompareMethod.Binary) > 0 || Strings.InStr(objectIdCollection6[i].ObjectClass.Name.ToUpper(), <Module>.smethod_3<string>(68679166), CompareMethod.Binary) > 0 || Operators.CompareString(objectIdCollection6[i].ObjectClass.DxfName, <Module>.smethod_4<string>(1707897325), false) == 0)
										{
											objectIdCollection6.RemoveAt(i);
										}
										if (Operators.CompareString(objectIdCollection6[i].ObjectClass.DxfName, <Module>.smethod_6<string>(1677759269), false) == 0)
										{
											BlockReference blockReference4 = (BlockReference)transaction3.GetObject(objectIdCollection6[i], 0);
											BlockTableRecord blockTableRecord3 = (BlockTableRecord)transaction3.GetObject(blockReference4.BlockTableRecord, 0);
											if (blockTableRecord3.IsFromExternalReference || blockTableRecord3.IsFromOverlayReference || blockTableRecord3.IsLayout || blockTableRecord3.IsAProxy)
											{
												objectIdCollection6.RemoveAt(i);
											}
										}
										else if (Operators.CompareString(objectIdCollection6[i].ObjectClass.DxfName, <Module>.smethod_6<string>(-564726721), false) == 0)
										{
											objectIdCollection6.RemoveAt(i);
										}
									}
									string text17 = Path.Combine(text5, model_Frame_Info3.LayoutName + <Module>.smethod_6<string>(-323184796));
									if (SecondarySubFunction_AutoCAD.Objects_Clone_To_External_Drawing_V2(SecondarySubFunction_AutoCAD.ThisDwg.Database, objectIdCollection6, text17, 0))
									{
										model_Frame_Info3.frame_DrawingPath = text17;
									}
									polyline.Erase();
									if (blockReference != null)
									{
										blockReference.Erase();
									}
									if (CS$<>8__locals2.$VB$Local_j % 2 == 0 || CS$<>8__locals2.$VB$Local_j == CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count - 1)
									{
										this.Refresh();
									}
								}
								CS$<>8__locals2.$VB$Local_j++;
							}
							transaction3.Commit();
						}
					}
					string name = SecondarySubFunction_AutoCAD.ThisDwg.Name;
					Database database = SecondarySubFunction_AutoCAD.ThisDwg.Database;
					try
					{
						List<string> list7 = new List<string>();
						List<string> list8 = new List<string>();
						List<string> list9 = new List<string>();
						string[] array12 = this.ComboBox4.Text.Split(new string[] { <Module>.smethod_2<string>(-1677242180) }, StringSplitOptions.RemoveEmptyEntries);
						string[] array13 = this.ComboBox3.Text.Split(new string[] { <Module>.smethod_4<string>(-1495900410) }, StringSplitOptions.RemoveEmptyEntries);
						using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
						{
							using (Transaction transaction5 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
							{
								list7 = SecondarySubFunction_AutoCAD.Layer_Get_All_Names(transaction5, SecondarySubFunction_AutoCAD.oCadDatabase);
								transaction5.Commit();
							}
						}
						list8 = SecondarySubFunction_NonCAD.StringList_Filter_By_Wildcard(list7, array12);
						list9 = SecondarySubFunction_NonCAD.StringList_Filter_By_Wildcard(list7, array13);
						NTCL_CAD00810._Closure$__869-1 CS$<>8__locals8 = CS$<>8__locals2;
						int num28 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count - 1;
						CS$<>8__locals8.$VB$Local_j = 0;
						while (CS$<>8__locals2.$VB$Local_j <= num28)
						{
							if (this.ProgressBar1.Value < this.ProgressBar1.Maximum)
							{
								this.ProgressBar1.Value = this.ProgressBar1.Value + 1;
							}
							this.TextBox1.AppendText(string.Concat(new string[]
							{
								<Module>.smethod_5<string>(-1534006997),
								(CS$<>8__locals2.$VB$Local_j + 1).ToString(),
								<Module>.smethod_4<string>(-833782571),
								CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List.Count.ToString(),
								<Module>.smethod_5<string>(-192709215)
							}));
							if (CS$<>8__locals2.$VB$Local_j % 5 == 0)
							{
								base.Update();
							}
							Model_Frame_Info model_Frame_Info4 = CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j];
							text5 = model_Frame_Info4.frame_DrawingPath;
							if (text5 != null && File.Exists(text5))
							{
								IntPtr foregroundWindow = SecondarySubFunction_AutoCAD.GetForegroundWindow();
								Autodesk.AutoCAD.ApplicationServices.Core.Application.MainWindow.WindowState = 1;
								if (Strings.InStr(SecondarySubFunction_AutoCAD.Set_Active_Drawing(text5, <Module>.smethod_6<string>(1054409372), ref SecondarySubFunction_AutoCAD.ThisDwg, false, false, true), <Module>.smethod_4<string>(991795381), CompareMethod.Binary) <= 0)
								{
									Thread.Sleep(30);
									SecondarySubFunction_AutoCAD.SetForegroundWindow(foregroundWindow);
									using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
									{
										if (HostApplicationServices.WorkingDatabase != SecondarySubFunction_AutoCAD.ThisDwg.Database)
										{
											HostApplicationServices.WorkingDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
										}
										SecondarySubFunction_AutoCAD.ed = SecondarySubFunction_AutoCAD.ThisDwg.Editor;
										SecondarySubFunction_AutoCAD.oCadDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
										SecondarySubFunction_AutoCAD.ThisDrawingVBA = (AcadDocument)(DocumentExtension.GetAcadDocument(SecondarySubFunction_AutoCAD.ThisDwg) as IAcadDocument);
										base.Hide();
										if (this.RadioButton1.Checked)
										{
											ObjectId objectId3 = NTCL_CAD00810.Set_Viewport_to_Fit_Frame(SecondarySubFunction_AutoCAD.ThisDwg, model_Frame_Info4, 1, text3, mediaBounds, array3, false, num4, text6, plotSettings, this.CheckBox12.Checked, 1, null);
											if (!flag2 || !(objectId3 != ObjectId.Null) || !objectId3.IsValid)
											{
												goto IL_2548;
											}
											using (Transaction transaction6 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
											{
												Viewport viewport = (Viewport)transaction6.GetObject(objectId3, 0);
												string text22 = this.strTitleBlockLayer;
												short num29 = 4;
												Transaction transaction4 = transaction6;
												SecondarySubFunction_AutoCAD.Layer_Create(text22, num29, ref transaction4, true, false, null);
												NTCL_CAD00810.insert_Title_Block_at_Viewport(transaction6, new Viewport[] { viewport }.ToList<Viewport>(), text11, x / num4, y / num4, viewport.OwnerId, this.strTitleBlockLayer, array3[0] / num4, array3[1] / num4, array3[2] / num4, array3[3] / num4);
												transaction6.Commit();
												goto IL_2548;
											}
										}
										NTCL_CAD00810.Set_Viewport_to_Fit_Frame(SecondarySubFunction_AutoCAD.ThisDwg, model_Frame_Info4, 1, text3, mediaBounds, array3, true, num4, text6, null, this.CheckBox12.Checked, num, this.ViewportCenterDic);
										IL_2548:
										if (!SecondarySubFunction_AutoCAD.ThisDwg.Database.TileMode)
										{
											using (Transaction transaction7 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
											{
												SecondarySubFunction_AutoCAD.ThisDwg.Database.TileMode = true;
												transaction7.Commit();
											}
										}
										using (Transaction transaction8 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
										{
											if (HostApplicationServices.WorkingDatabase != SecondarySubFunction_AutoCAD.ThisDwg.Database)
											{
												HostApplicationServices.WorkingDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
											}
											NTCL_CAD00810.Move_Rotate_Trim_objects_in_Drawing(transaction8, SecondarySubFunction_AutoCAD.ThisDwg, CS$<>8__locals2.$VB$NonLocal_$VB$Closure_2.$VB$Local_FrameInfo_List[CS$<>8__locals2.$VB$Local_j], <Module>.smethod_6<string>(1677604745), true, list8, this.CheckBox4.Checked, list9, this.CheckBox1.Checked, this.CheckBox2.Checked, this.CheckBox3.Checked, this.CheckBox11.Checked, <Module>.smethod_6<string>(1264660879), <Module>.smethod_6<string>(1213418765));
											transaction8.Commit();
										}
									}
									DocumentExtension.CloseAndSave(SecondarySubFunction_AutoCAD.ThisDwg, SecondarySubFunction_AutoCAD.ThisDwg.Name);
								}
							}
							CS$<>8__locals2.$VB$Local_j++;
						}
						preferences.Display.LayoutCreateViewport = layoutCreateViewport;
						preferences.Display.LayoutShowPlotSetup = layoutShowPlotSetup;
						Autodesk.AutoCAD.ApplicationServices.Core.Application.SetSystemVariable(<Module>.smethod_6<string>(-261517183), num6);
						SecondarySubFunction_AutoCAD.Set_Active_Drawing(name, <Module>.smethod_3<string>(1908872598), ref SecondarySubFunction_AutoCAD.ThisDwg, false, false, true);
					}
					catch (Exception ex9)
					{
					}
					finally
					{
						Autodesk.AutoCAD.ApplicationServices.Core.Application.MainWindow.WindowState = 2;
						if (database != null && HostApplicationServices.WorkingDatabase != database)
						{
							HostApplicationServices.WorkingDatabase = database;
						}
					}
				}
			}
			catch (Exception ex10)
			{
			}
			finally
			{
				using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
				{
					using (Transaction transaction9 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
					{
						DBObjectCollection dbobjectCollection3;
						if (dbobjectCollection3 != null)
						{
							try
							{
								foreach (object obj5 in dbobjectCollection3)
								{
									Entity entity6 = (Entity)obj5;
									if (entity6 != null && !entity6.IsErased)
									{
										entity6 = (Entity)transaction9.GetObject(entity6.Id, 1);
										entity6.Erase();
									}
								}
							}
							finally
							{
								IEnumerator enumerator8;
								if (enumerator8 is IDisposable)
								{
									(enumerator8 as IDisposable).Dispose();
								}
							}
						}
						transaction9.Commit();
					}
				}
				base.Show();
			}
			checked
			{
				try
				{
					List<string> list10 = new List<string>();
					this.ListBox1.Items.Clear();
					int num30 = CS$<>8__locals1.$VB$Local_FrameInfo_List.Count - 1;
					for (int k = 0; k <= num30; k++)
					{
						if (CS$<>8__locals1.$VB$Local_FrameInfo_List[k].frame_DrawingPath != null)
						{
							list10.Add(CS$<>8__locals1.$VB$Local_FrameInfo_List[k].frame_DrawingPath);
						}
					}
					if (list10.Count > 0)
					{
						this.ListBox1.Items.AddRange(list10.ToArray());
						this.Button11_Click(this.Button11, new EventArgs(), this.ComboBox18.Text);
					}
					if (!this.TabControl1.Visible)
					{
						this.Button16_Click(this.Button16, new EventArgs());
					}
					if (Operators.CompareString(this.TabControl1.SelectedTab.Name, this.TabPage2.Name, false) != 0)
					{
						this.TabControl1.SelectedTab = this.TabPage2;
					}
					this.LastMode = 3;
					this.ProgressBar1.Value = this.ProgressBar1.Maximum;
					this.TextBox1.AppendText(<Module>.smethod_5<string>(429208423));
				}
				catch (Exception ex11)
				{
					this.TextBox1.AppendText(<Module>.smethod_3<string>(-1325829921));
				}
				finally
				{
					this.TextBox1.AppendText(<Module>.smethod_5<string>(1387217144) + DateTime.Now.ToString() + <Module>.smethod_3<string>(1120352198));
				}
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0003E4F8 File Offset: 0x0003C6F8
		private void Button18_Click(object sender, EventArgs e)
		{
			try
			{
				SecondarySubFunction_AutoCAD.ThisDwg = SecondarySubFunction_AutoCAD.Get_ActiveDocument(false, <Module>.smethod_2<string>(138206296));
				if (SecondarySubFunction_AutoCAD.ThisDwg != null)
				{
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					int lastMode = this.LastMode;
					if (lastMode == 1)
					{
						SecondarySubFunction_AutoCAD.ThisDrawingVBA = (AcadDocument)(DocumentExtension.GetAcadDocument(SecondarySubFunction_AutoCAD.ThisDwg) as IAcadDocument);
						SecondarySubFunction_AutoCAD.ThisDrawingVBA.SendCommand(<Module>.smethod_4<string>(-2123517341));
					}
					else if (lastMode != 3)
					{
						SecondarySubFunction_AutoCAD.ThisDrawingVBA = (AcadDocument)(DocumentExtension.GetAcadDocument(SecondarySubFunction_AutoCAD.ThisDwg) as IAcadDocument);
						SecondarySubFunction_AutoCAD.ThisDrawingVBA.SendCommand(<Module>.smethod_3<string>(-2020093776));
						base.Close();
					}
					else
					{
						SecondarySubFunction_AutoCAD.ThisDrawingVBA = (AcadDocument)(DocumentExtension.GetAcadDocument(SecondarySubFunction_AutoCAD.ThisDwg) as IAcadDocument);
						SecondarySubFunction_AutoCAD.ThisDrawingVBA.SendCommand(<Module>.smethod_4<string>(-2123517341));
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0003E5F8 File Offset: 0x0003C7F8
		private void Button19_Click(object sender, EventArgs e)
		{
			try
			{
				try
				{
					if (!SecondarySubFunction_NonCAD.Time_Check(SecondarySubFunction_NonCAD.Get_License_EndDate(12000)) && Strings.InStr(Assembly.GetExecutingAssembly().Location, <Module>.smethod_5<string>(-2145143008), CompareMethod.Binary) == 0)
					{
						if (Operators.CompareString(this.current_Language, <Module>.smethod_5<string>(-1341445091), false) != 0)
						{
							System.Windows.MessageBox.Show(<Module>.smethod_4<string>(-85525514), <Module>.smethod_2<string>(1882226435), MessageBoxButton.OK, MessageBoxImage.Asterisk);
						}
						else
						{
							System.Windows.MessageBox.Show(<Module>.smethod_6<string>(-1820489140), <Module>.smethod_4<string>(1025828671), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
						return;
					}
				}
				catch (Exception ex)
				{
					return;
				}
				try
				{
					if (SecondarySubFunction_NonCAD.Get_License_Verify_Result_SubLevel(SecondarySubFunction_NonCAD.NTCL_Current_LicenseText, SecondarySubFunction_NonCAD.NTCL_Trial_Expiry_Date, SecondarySubFunction_NonCAD.NTCL_Paid_Expiry_Date, ref SecondarySubFunction_NonCAD.NTCL_Remaining_Day) == 0)
					{
						this.Text = Conversions.ToString(this.Form_LicenseStatusCaption);
						System.Windows.MessageBox.Show(SecondarySubFunction_NonCAD.SubLevel_LicenseVerify_Fail_Message(this.myLicenseTypeConst, this.current_Language, this.Form_verifyResult), <Module>.smethod_3<string>(151784128), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						return;
					}
					if (SecondarySubFunction_NonCAD.NTCL_Remaining_Day < 14.0 && !SecondarySubFunction_NonCAD.NTCL_is_License_ONLINE)
					{
						this.Form_LicenseStatusCaption = SecondarySubFunction_NonCAD.NTCL_Remaining_Day.ToString(<Module>.smethod_5<string>(1069648660)) + <Module>.smethod_2<string>(-540066952);
						this.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(this.Form_LicenseStatusCaption, <Module>.smethod_2<string>(-929602186)), this.Form_BaseCaption));
					}
				}
				catch (Exception ex2)
				{
				}
				if (SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					SecondarySubFunction_AutoCAD.oCadDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
					SecondarySubFunction_AutoCAD.ThisDrawingVBA = DocumentExtension.GetAcadDocument(SecondarySubFunction_AutoCAD.ThisDwg) as AcadDocument;
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					TypedValue[] array = new TypedValue[2];
					array.SetValue(new TypedValue(0, <Module>.smethod_3<string>(1137459893)), 0);
					array.SetValue(new TypedValue(67, 0), 1);
					SelectionFilter selectionFilter = new SelectionFilter(array);
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							Transaction transaction2 = transaction;
							DBObjectCollection dbobjectCollection = SecondarySubFunction_AutoCAD.SelectAll(ref transaction2, false, selectionFilter, this.DefaultPlotAreaBlockName);
							if (dbobjectCollection == null || dbobjectCollection.Count < 1)
							{
								string[] array2 = new string[]
								{
									<Module>.smethod_6<string>(441639498),
									<Module>.smethod_6<string>(-833624966),
									<Module>.smethod_2<string>(46939540),
									<Module>.smethod_4<string>(-1714182625),
									<Module>.smethod_4<string>(1704140971),
									<Module>.smethod_6<string>(466579118),
									<Module>.smethod_2<string>(-2105583969)
								};
								System.Windows.MessageBox.Show(array2[this.LanguageIDNumber], <Module>.smethod_3<string>(151784128), MessageBoxButton.OK, MessageBoxImage.Exclamation);
								this.Button12.BackColor = Color.LightSalmon;
								this.Button12.ForeColor = Color.Black;
								return;
							}
							if (SecondarySubFunction_AutoCAD.Is_in_ModelSpace_or_PaperSpace_V2() == 1)
							{
								SecondarySubFunction_AutoCAD.ThisDwg.Database.TileMode = true;
							}
							else if (SecondarySubFunction_AutoCAD.Is_in_ModelSpace_or_PaperSpace_V2() == 2)
							{
								SecondarySubFunction_AutoCAD.Switch_To_PaperSpace();
								SecondarySubFunction_AutoCAD.ThisDwg.Database.TileMode = true;
							}
							transaction.Commit();
						}
					}
					base.Hide();
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction3 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							string text = <Module>.smethod_3<string>(-1906955604);
							Transaction transaction2 = transaction3;
							OpenMode openMode = 0;
							SelectionFilter selectionFilter2 = selectionFilter;
							Point3d point3d = default(Point3d);
							BlockReference blockReference = (BlockReference)SecondarySubFunction_AutoCAD.Select_Entity(text, ref transaction2, openMode, selectionFilter2, ref point3d);
							if (blockReference == null)
							{
								return;
							}
							DBObjectCollection dbobjectCollection2 = new DBObjectCollection();
							dbobjectCollection2.Add(blockReference);
							this.ToolStrip3_FrameInit1_Click(this.ToolStrip3_FrameInit1, new EventArgs(), dbobjectCollection2);
							transaction3.Commit();
						}
					}
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction4 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							Layout layout = SecondarySubFunction_AutoCAD.Get_Layout_From_TabOrder(transaction4, SecondarySubFunction_AutoCAD.ThisDwg.Database, checked(LayoutManager.Current.LayoutCount - 1), 0);
							if (layout != null && !layout.IsDisposed)
							{
								LayoutManager.Current.SetCurrentLayoutId(layout.Id);
							}
							transaction4.Commit();
						}
					}
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction5 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							SecondarySubFunction_AutoCAD.ThisDrawingVBA.SendCommand(<Module>.smethod_2<string>(1267135160));
							transaction5.Commit();
						}
					}
				}
			}
			catch (Exception ex3)
			{
			}
			finally
			{
				base.Show();
			}
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0003EC20 File Offset: 0x0003CE20
		private static void Set_Viewport_to_Fit_Frame_Backup(Document thisdwg, Model_Frame_Info currentFrameInfo, int selectedTabOrder, string strVPLayer, MediaBounds SelectedPaperBound, double[] Gap, bool isViewportFromTemplate, PlotSettings newPageSetup = null, bool printFit = false)
		{
			try
			{
				double x = SelectedPaperBound.PageSize.X;
				double y = SelectedPaperBound.PageSize.Y;
				Layout layout;
				using (Transaction transaction = thisdwg.Database.TransactionManager.StartTransaction())
				{
					layout = SecondarySubFunction_AutoCAD.Get_Layout_From_TabOrder(transaction, thisdwg.Database, selectedTabOrder, 1);
					ObjectId id = layout.Id;
					layout.LayoutName = currentFrameInfo.LayoutName;
					LayoutManager.Current.CurrentLayout = layout.LayoutName;
					transaction.Commit();
				}
				using (Transaction transaction2 = thisdwg.Database.TransactionManager.StartTransaction())
				{
					Viewport viewport = SecondarySubFunction_AutoCAD.Get_Largest_Viewport_From_Layout(transaction2, layout, true);
					if (!viewport.IsWriteEnabled)
					{
						viewport = (Viewport)transaction2.GetObject(viewport.Id, 1);
					}
					Entity entity = viewport;
					Transaction transaction3 = transaction2;
					SecondarySubFunction_AutoCAD.Set_Layer(ref entity, strVPLayer, ref transaction3);
					viewport = (Viewport)entity;
					if (printFit)
					{
						viewport.ResizeViewport(currentFrameInfo.ModelHeight, currentFrameInfo.ModelWidth, currentFrameInfo.fitScale, new Vector3d(0.0, 0.0, 0.0));
					}
					else
					{
						viewport.ResizeViewport(currentFrameInfo.ModelHeight, currentFrameInfo.ModelWidth, currentFrameInfo.dblViewPortCustomScale, new Vector3d(0.0, 0.0, 0.0));
					}
					if (!isViewportFromTemplate)
					{
						viewport.Move(viewport.CenterPoint, new Point3d(x / 2.0 + (Gap[2] - Gap[3]) / 2.0, y / 2.0 + (Gap[1] - Gap[0]) / 2.0, 0.0), null);
					}
					viewport.FitContentToViewport_V2(currentFrameInfo.ViewportModel_Extent, currentFrameInfo.Rotation_Angle);
					if (SecondarySubFunction_AutoCAD.Is_in_ModelSpace_or_PaperSpace_V2() == 2)
					{
						SecondarySubFunction_AutoCAD.Switch_To_PaperSpace();
					}
					if (layout.TabSelected)
					{
						NTCL.ThisDrawing.Application.ZoomWindow(viewport);
						NTCL.ThisDrawing.Application.ZoomCenter(0.5, SecondarySubFunction_AutoCAD.ed);
					}
					if (newPageSetup != null)
					{
						if (!layout.IsWriteEnabled)
						{
							layout = (Layout)transaction2.GetObject(layout.Id, 1);
						}
						layout.PlotSettingsName = newPageSetup.PlotSettingsName;
						layout.CopyFrom(newPageSetup);
						PlotSettingsValidator.Current.SetPlotType(layout, 5);
						int num = Conversions.ToInteger(Autodesk.AutoCAD.ApplicationServices.Core.Application.GetSystemVariable(<Module>.smethod_4<string>(-1908757671)));
						if (num == 1)
						{
							PlotSettingsValidator.Current.SetPlotOrigin(layout, new Point2d(0.0, 0.0));
						}
						else
						{
							Point2d point2d = Plot_SecondarySubFunction.Plot_Offset_Read_From_PaperBound(SelectedPaperBound);
							PlotSettingsValidator.Current.SetPlotOrigin(layout, Plot_SecondarySubFunction.Plot_Offset_Calibration(ref layout, new Point2d(-point2d.X, -point2d.Y)));
						}
						PlotSettingsValidator.Current.SetZoomToPaperOnUpdate(layout, true);
					}
					viewport.On = true;
					viewport.Locked = true;
					transaction2.Commit();
				}
				using (Transaction transaction4 = thisdwg.Database.TransactionManager.StartTransaction())
				{
					LayoutManager.Current.CurrentLayout = <Module>.smethod_5<string>(2102827294);
					transaction4.Commit();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0003EFB4 File Offset: 0x0003D1B4
		private static ObjectId Set_Viewport_to_Fit_Frame(Document thisdwg, Model_Frame_Info currentFrameInfo, int selectedTabOrder, string strVPLayer, MediaBounds SelectedPaperBound, double[] Gap, bool isViewportFromTemplate, double inchTomm, string templateLayoutName = null, PlotSettings newPageSetup = null, bool printFit = false, int activeGroupNo = 1, SortedDictionary<int, Point3d> ViewportCenDic = null)
		{
			ObjectId objectId2;
			try
			{
				double x = SelectedPaperBound.PageSize.X;
				double y = SelectedPaperBound.PageSize.Y;
				ObjectId id;
				ObjectId objectId;
				using (Transaction transaction = thisdwg.Database.TransactionManager.StartTransaction())
				{
					if (!isViewportFromTemplate)
					{
						objectId = SecondarySubFunction_AutoCAD.Create_Layout_byName_V2(transaction, thisdwg, currentFrameInfo.LayoutName, true, ref id);
						Layout layout = (Layout)transaction.GetObject(objectId, 1);
					}
					else
					{
						Layout layout;
						if (!LayoutManager.Current.LayoutExists(templateLayoutName))
						{
							layout = SecondarySubFunction_AutoCAD.Get_Layout_From_TabOrder(transaction, thisdwg.Database, 0, 1);
							objectId = layout.Id;
						}
						else
						{
							objectId = LayoutManager.Current.GetLayoutId(templateLayoutName);
							layout = (Layout)transaction.GetObject(objectId, 1);
						}
						if (layout.GetViewports().Count == 0)
						{
							LayoutManager.Current.SetCurrentLayoutId(objectId);
						}
						if (Operators.CompareString(layout.LayoutName, currentFrameInfo.LayoutName, false) != 0)
						{
							layout.LayoutName = currentFrameInfo.LayoutName;
						}
					}
					transaction.Commit();
				}
				using (Transaction transaction2 = thisdwg.Database.TransactionManager.StartTransaction())
				{
					Layout layout = (Layout)transaction2.GetObject(objectId, 1);
					Viewport viewport;
					if (isViewportFromTemplate)
					{
						if (ViewportCenDic == null || !ViewportCenDic.ContainsKey(activeGroupNo))
						{
							viewport = SecondarySubFunction_AutoCAD.Get_Largest_Viewport_From_Layout(transaction2, layout, true);
						}
						else
						{
							viewport = SecondarySubFunction_AutoCAD.Get_Viewport_From_Layout(transaction2, layout.LayoutName, thisdwg.Database, ViewportCenDic[activeGroupNo], true);
						}
					}
					else
					{
						viewport = (Viewport)transaction2.GetObject(id, 1);
					}
					if (viewport == null)
					{
						return ObjectId.Null;
					}
					id = viewport.Id;
					if (!viewport.IsWriteEnabled)
					{
						viewport = (Viewport)transaction2.GetObject(viewport.Id, 1);
					}
					short num = 34;
					Transaction transaction3 = transaction2;
					SecondarySubFunction_AutoCAD.Layer_Create(strVPLayer, num, ref transaction3, !isViewportFromTemplate, false, null);
					Entity entity = viewport;
					transaction3 = transaction2;
					SecondarySubFunction_AutoCAD.Set_Layer(ref entity, strVPLayer, ref transaction3);
					viewport = (Viewport)entity;
					if (printFit)
					{
						viewport.ResizeViewport(currentFrameInfo.ModelHeight, currentFrameInfo.ModelWidth, currentFrameInfo.fitScale, new Vector3d(0.0, 0.0, 0.0));
					}
					else
					{
						viewport.ResizeViewport(currentFrameInfo.ModelHeight, currentFrameInfo.ModelWidth, currentFrameInfo.dblViewPortCustomScale, new Vector3d(0.0, 0.0, 0.0));
					}
					if (!isViewportFromTemplate)
					{
						viewport.Move(viewport.CenterPoint, new Point3d((x / 2.0 + (Gap[2] - Gap[3]) / 2.0) / inchTomm, (y / 2.0 + (Gap[1] - Gap[0]) / 2.0) / inchTomm, 0.0), null);
					}
					viewport.FitContentToViewport_V2(currentFrameInfo.ViewportModel_Extent, currentFrameInfo.Rotation_Angle);
					if (newPageSetup != null)
					{
						if (!layout.IsWriteEnabled)
						{
							layout = (Layout)transaction2.GetObject(layout.Id, 1);
						}
						layout.CopyFrom(newPageSetup);
						Point3d point3d;
						Point3d point3d2;
						viewport.GetBoundingBox(ref point3d, ref point3d2);
						PlotSettingsValidator.Current.SetPlotWindowArea(layout, SecondarySubFunction_AutoCAD.WCS_To_PaperDCS(new Extents2d(point3d.X - Gap[2] / inchTomm, point3d.Y - Gap[1] / inchTomm, point3d2.X + Gap[3] / inchTomm, point3d2.Y + Gap[0] / inchTomm)));
						PlotSettingsValidator.Current.SetPlotType(layout, 4);
						PlotSettingsValidator.Current.SetPlotCentered(layout, true);
					}
					else if (!isViewportFromTemplate)
					{
						Point3d point3d3;
						Point3d point3d4;
						viewport.GetBoundingBox(ref point3d3, ref point3d4);
						if (!layout.IsWriteEnabled)
						{
							layout = (Layout)transaction2.GetObject(layout.Id, 1);
						}
						PlotSettingsValidator.Current.SetPlotWindowArea(layout, SecondarySubFunction_AutoCAD.WCS_To_PaperDCS(new Extents2d(point3d3.X - Gap[2] / inchTomm, point3d3.Y - Gap[1] / inchTomm, point3d4.X + Gap[3] / inchTomm, point3d4.Y + Gap[0] / inchTomm)));
						PlotSettingsValidator.Current.SetPlotType(layout, 4);
						PlotSettingsValidator.Current.SetPlotCentered(layout, true);
					}
					if (layout.TabSelected)
					{
						viewport.On = true;
					}
					viewport.Locked = true;
					transaction2.Commit();
				}
				objectId2 = id;
			}
			catch (Exception ex)
			{
				objectId2 = ObjectId.Null;
			}
			return objectId2;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0003F468 File Offset: 0x0003D668
		public static bool Open_Drawing_And_Activate_Layout(string drawingBPath, string layoutName)
		{
			DocumentCollection documentManager = Autodesk.AutoCAD.ApplicationServices.Core.Application.DocumentManager;
			Document mdiActiveDocument = documentManager.MdiActiveDocument;
			Document document = null;
			bool flag;
			try
			{
				if (!File.Exists(drawingBPath))
				{
					flag = false;
				}
				else
				{
					document = DocumentCollectionExtension.Open(documentManager, drawingBPath, false);
					documentManager.MdiActiveDocument = document;
					if (HostApplicationServices.WorkingDatabase != document.Database)
					{
						HostApplicationServices.WorkingDatabase = document.Database;
					}
					using (document.LockDocument())
					{
						using (Transaction transaction = document.Database.TransactionManager.StartTransaction())
						{
							DBDictionary dbdictionary = (DBDictionary)transaction.GetObject(document.Database.LayoutDictionaryId, 0);
							if (dbdictionary.Contains(layoutName))
							{
								LayoutManager.Current.CurrentLayout = layoutName;
							}
							transaction.Commit();
						}
						SecondarySubFunction_AutoCAD.Drawing_SaveAs(document, document.Name, true);
					}
					documentManager.MdiActiveDocument = mdiActiveDocument;
					if (HostApplicationServices.WorkingDatabase != mdiActiveDocument.Database)
					{
						HostApplicationServices.WorkingDatabase = mdiActiveDocument.Database;
					}
					flag = true;
				}
			}
			catch (Exception ex)
			{
				if (document != null && !document.IsDisposed)
				{
					try
					{
						DocumentExtension.CloseAndDiscard(document);
					}
					catch (Exception ex2)
					{
					}
				}
				try
				{
					documentManager.MdiActiveDocument = mdiActiveDocument;
				}
				catch (Exception ex3)
				{
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0003F5F4 File Offset: 0x0003D7F4
		private static ObjectId Set_Viewport_to_Fit_Frame_ManualZoom(Document thisdwg, Model_Frame_Info currentFrameInfo, int selectedTabOrder, string strVPLayer, MediaBounds SelectedPaperBound, double[] Gap, bool isViewportFromTemplate, double inchTomm, string templateLayoutName = null, PlotSettings newPageSetup = null, bool printFit = false)
		{
			ObjectId objectId3;
			try
			{
				double x = SelectedPaperBound.PageSize.X;
				double y = SelectedPaperBound.PageSize.Y;
				ObjectId objectId2;
				ObjectId objectId;
				using (Transaction transaction = thisdwg.Database.TransactionManager.StartTransaction())
				{
					if (!isViewportFromTemplate)
					{
						objectId = SecondarySubFunction_AutoCAD.Create_Layout_byName_V2(transaction, thisdwg, currentFrameInfo.LayoutName, true, ref objectId2);
						Layout layout = (Layout)transaction.GetObject(objectId, 1);
					}
					else
					{
						Layout layout;
						if (LayoutManager.Current.LayoutExists(templateLayoutName))
						{
							objectId = LayoutManager.Current.GetLayoutId(templateLayoutName);
							layout = (Layout)transaction.GetObject(objectId, 1);
						}
						else
						{
							layout = SecondarySubFunction_AutoCAD.Get_Layout_From_TabOrder(transaction, thisdwg.Database, 0, 1);
							objectId = layout.Id;
						}
						LayoutManager.Current.SetCurrentLayoutId(objectId);
						if (Operators.CompareString(layout.LayoutName, currentFrameInfo.LayoutName, false) != 0)
						{
							layout.LayoutName = currentFrameInfo.LayoutName;
						}
					}
					transaction.Commit();
				}
				using (Transaction transaction2 = thisdwg.Database.TransactionManager.StartTransaction())
				{
					Layout layout = (Layout)transaction2.GetObject(objectId, 1);
					Viewport viewport;
					if (isViewportFromTemplate)
					{
						viewport = SecondarySubFunction_AutoCAD.Get_Largest_Viewport_From_Layout(transaction2, layout, true);
					}
					else
					{
						viewport = (Viewport)transaction2.GetObject(objectId2, 1);
					}
					if (!viewport.IsWriteEnabled)
					{
						viewport = (Viewport)transaction2.GetObject(viewport.Id, 1);
					}
					short num = 34;
					Transaction transaction3 = transaction2;
					SecondarySubFunction_AutoCAD.Layer_Create(strVPLayer, num, ref transaction3, !isViewportFromTemplate, false, null);
					Entity entity = viewport;
					transaction3 = transaction2;
					SecondarySubFunction_AutoCAD.Set_Layer(ref entity, strVPLayer, ref transaction3);
					viewport = (Viewport)entity;
					if (!printFit)
					{
						viewport.ResizeViewport(currentFrameInfo.ModelHeight, currentFrameInfo.ModelWidth, currentFrameInfo.dblViewPortCustomScale, new Vector3d(0.0, 0.0, 0.0));
						if (layout.TabSelected)
						{
							NTCL.ThisDrawing.Application.ZoomWindow(viewport);
							NTCL.ThisDrawing.Application.ZoomCenter(0.5, SecondarySubFunction_AutoCAD.ed);
						}
						viewport.FitContentToViewport_V3_interop(currentFrameInfo.dblViewPortCustomScale, SecondarySubFunction_AutoCAD.ThisDrawingVBA, currentFrameInfo.ViewportModel_Extent, currentFrameInfo.Rotation_Angle);
					}
					else
					{
						viewport.ResizeViewport(currentFrameInfo.ModelHeight, currentFrameInfo.ModelWidth, currentFrameInfo.fitScale, new Vector3d(0.0, 0.0, 0.0));
						if (layout.TabSelected)
						{
							NTCL.ThisDrawing.Application.ZoomWindow(viewport);
							NTCL.ThisDrawing.Application.ZoomCenter(0.5, SecondarySubFunction_AutoCAD.ed);
						}
						viewport.FitContentToViewport_V3_interop(currentFrameInfo.fitScale, SecondarySubFunction_AutoCAD.ThisDrawingVBA, currentFrameInfo.ViewportModel_Extent, currentFrameInfo.Rotation_Angle);
					}
					if (!isViewportFromTemplate)
					{
						viewport.Move(viewport.CenterPoint, new Point3d((x / 2.0 + (Gap[2] - Gap[3]) / 2.0) / inchTomm, (y / 2.0 + (Gap[1] - Gap[0]) / 2.0) / inchTomm, 0.0), null);
					}
					if (newPageSetup == null)
					{
						if (!isViewportFromTemplate)
						{
							if (!layout.IsWriteEnabled)
							{
								layout = (Layout)transaction2.GetObject(layout.Id, 1);
							}
							PlotSettingsValidator.Current.SetPlotWindowArea(layout, SecondarySubFunction_AutoCAD.WCS_To_PaperDCS(viewport.GetBoundingBox()));
							PlotSettingsValidator.Current.SetPlotType(layout, 4);
							PlotSettingsValidator.Current.SetPlotCentered(layout, true);
						}
					}
					else
					{
						if (!layout.IsWriteEnabled)
						{
							layout = (Layout)transaction2.GetObject(layout.Id, 1);
						}
						layout.CopyFrom(newPageSetup);
						PlotSettingsValidator.Current.SetPlotWindowArea(layout, SecondarySubFunction_AutoCAD.WCS_To_PaperDCS(viewport.GetBoundingBox()));
						PlotSettingsValidator.Current.SetPlotType(layout, 4);
						PlotSettingsValidator.Current.SetPlotCentered(layout, true);
					}
					if (layout.TabSelected)
					{
						viewport.On = true;
					}
					viewport.Locked = true;
					transaction2.Commit();
				}
				objectId3 = objectId2;
			}
			catch (Exception ex)
			{
				objectId3 = ObjectId.Null;
			}
			return objectId3;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0003FA20 File Offset: 0x0003DC20
		private static bool Move_Rotate_Trim_objects_in_Drawing(Transaction m_trans, Document Thisdwg, Model_Frame_Info currentFrameInfo, string NorthBlockRef_name_Prefix = "NorthBlock", bool notRotate = true, List<string> non_RotateBlockLayerList = null, bool nonRotateBlock4 = false, List<string> non_RotateTextLayerList = null, bool keepTextHorizontal1 = false, bool correctUpsidedownText2 = false, bool fixText3 = false, bool Trimobjects = false, string strFrameLayer = "NTCL_FrameBoundary", string strVPLayer = "NTCL_PViewPort")
		{
			checked
			{
				bool flag;
				try
				{
					ObjectIdCollection objectIdCollection = new ObjectIdCollection();
					BlockTableRecord blockTableRecord = (BlockTableRecord)m_trans.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(Thisdwg.Database), 1);
					SecondarySubFunction_AutoCAD.Layer_Create(strVPLayer, 34, ref m_trans, true, false, null);
					SecondarySubFunction_AutoCAD.Layer_Create(strFrameLayer, 31, ref m_trans, true, false, null);
					Polyline polyline = ModelSpace.AddLightweightPolyline(currentFrameInfo.Frame_Coord.ToList<Point3d>(), ref m_trans, ref blockTableRecord, strFrameLayer, true);
					objectIdCollection = SecondarySubFunction_AutoCAD.Get_All_Raster_Image_IDs_intersect_cover(m_trans, polyline, Thisdwg, 0);
					polyline.Draw();
					NTCL.ThisDrawing.Application.ZoomWindow(SecondarySubFunction_AutoCAD.Get_Extents3d_From_Points(currentFrameInfo.Frame_Coord).Value);
					ObjectIdCollection objectIdCollection2 = SecondarySubFunction_AutoCAD.SelectPolygon_Crossing(currentFrameInfo.Frame_Coord, null);
					if (objectIdCollection != null)
					{
						try
						{
							foreach (object obj in objectIdCollection)
							{
								ObjectId objectId = ((obj != null) ? ((ObjectId)obj) : default(ObjectId));
								if (!objectIdCollection2.Contains(objectId))
								{
									objectIdCollection2.Add(objectId);
								}
							}
						}
						finally
						{
							IEnumerator enumerator;
							if (enumerator is IDisposable)
							{
								(enumerator as IDisposable).Dispose();
							}
						}
					}
					if (objectIdCollection2 != null && objectIdCollection2.Count >= 1)
					{
						int num = objectIdCollection2.Count - 1;
						for (int i = num; i >= 0; i += -1)
						{
							if (Strings.InStr(objectIdCollection2[i].ObjectClass.Name, <Module>.smethod_5<string>(-685649297), CompareMethod.Binary) > 0 || Strings.InStr(objectIdCollection2[i].ObjectClass.Name.ToUpper(), <Module>.smethod_6<string>(-2065206464), CompareMethod.Binary) > 0 || Strings.InStr(objectIdCollection2[i].ObjectClass.Name.ToUpper(), <Module>.smethod_6<string>(314370174), CompareMethod.Binary) > 0 || Strings.InStr(objectIdCollection2[i].ObjectClass.Name.ToUpper(), <Module>.smethod_3<string>(68679166), CompareMethod.Binary) > 0 || Operators.CompareString(objectIdCollection2[i].ObjectClass.DxfName, <Module>.smethod_4<string>(1707897325), false) == 0)
							{
								objectIdCollection2.RemoveAt(i);
							}
						}
						try
						{
							foreach (object obj2 in objectIdCollection2)
							{
								ObjectId objectId2 = ((obj2 == null) ? default(ObjectId) : ((ObjectId)obj2));
								Entity entity = (Entity)m_trans.GetObject(objectId2, 1);
								if (currentFrameInfo.Move_BasePoint.DistanceTo(currentFrameInfo.Move_DestPoint) > 1E-06)
								{
									entity.Move(currentFrameInfo.Move_BasePoint, currentFrameInfo.Move_DestPoint, null);
								}
								List<Point3d> list;
								unchecked
								{
									if (!(entity.GetType() == typeof(BlockReference)))
									{
										if (!(entity.GetType() == typeof(DBText)))
										{
											if (!(entity.GetType() == typeof(MText)))
											{
												if (!notRotate)
												{
													entity.Rotate(currentFrameInfo.Rotation_BasePoint, currentFrameInfo.Rotation_Angle, ref m_trans);
												}
											}
											else
											{
												MText mtext = (MText)entity;
												if (fixText3)
												{
													if (non_RotateTextLayerList.Contains(mtext.Layer))
													{
														if (!notRotate)
														{
															mtext.Rotate(currentFrameInfo.Rotation_BasePoint, currentFrameInfo.Rotation_Angle, ref m_trans);
														}
														mtext.Rotate(mtext.Location, -currentFrameInfo.Rotation_Angle, ref m_trans);
													}
													else if (!notRotate)
													{
														mtext.Rotate(currentFrameInfo.Rotation_BasePoint, currentFrameInfo.Rotation_Angle, ref m_trans);
													}
												}
												else if (keepTextHorizontal1)
												{
													if (non_RotateTextLayerList.Contains(mtext.Layer) && Math.Round(mtext.Rotation, 3) == 0.0)
													{
														if (!notRotate)
														{
															mtext.Rotate(currentFrameInfo.Rotation_BasePoint, currentFrameInfo.Rotation_Angle, ref m_trans);
														}
														mtext.Rotate(mtext.Location, -currentFrameInfo.Rotation_Angle, ref m_trans);
													}
													else if (!notRotate)
													{
														mtext.Rotate(currentFrameInfo.Rotation_BasePoint, currentFrameInfo.Rotation_Angle, ref m_trans);
													}
												}
												else if (!notRotate)
												{
													mtext.Rotate(currentFrameInfo.Rotation_BasePoint, currentFrameInfo.Rotation_Angle, ref m_trans);
												}
												if (correctUpsidedownText2 && SecondarySubFunction_AutoCAD.Is_MText_UpsideDown(mtext))
												{
													mtext.Rotate(mtext.Location, 3.141592653589793, ref m_trans);
												}
											}
										}
										else
										{
											DBText dbtext = (DBText)entity;
											if (fixText3)
											{
												if (non_RotateTextLayerList.Contains(dbtext.Layer))
												{
													if (!notRotate)
													{
														dbtext.Rotate(currentFrameInfo.Rotation_BasePoint, currentFrameInfo.Rotation_Angle, ref m_trans);
													}
													dbtext.Rotate(dbtext.GetTextBoxCenter(), -currentFrameInfo.Rotation_Angle, ref m_trans);
												}
												else if (!notRotate)
												{
													dbtext.Rotate(currentFrameInfo.Rotation_BasePoint, currentFrameInfo.Rotation_Angle, ref m_trans);
												}
											}
											else if (!keepTextHorizontal1)
											{
												if (!notRotate)
												{
													dbtext.Rotate(currentFrameInfo.Rotation_BasePoint, currentFrameInfo.Rotation_Angle, ref m_trans);
												}
											}
											else if (!non_RotateTextLayerList.Contains(dbtext.Layer) || Math.Round(dbtext.Rotation, 3) != 0.0)
											{
												if (!notRotate)
												{
													dbtext.Rotate(currentFrameInfo.Rotation_BasePoint, currentFrameInfo.Rotation_Angle, ref m_trans);
												}
											}
											else
											{
												if (!notRotate)
												{
													dbtext.Rotate(currentFrameInfo.Rotation_BasePoint, currentFrameInfo.Rotation_Angle, ref m_trans);
												}
												dbtext.Rotate(dbtext.GetTextBoxCenter(), -currentFrameInfo.Rotation_Angle, ref m_trans);
											}
											if (correctUpsidedownText2 && SecondarySubFunction_AutoCAD.Is_DBText_UpsideDown(dbtext))
											{
												dbtext.Rotate(dbtext.GetTextBoxCenter(), 3.141592653589793, ref m_trans);
											}
										}
									}
									else if (nonRotateBlock4)
									{
										if (non_RotateBlockLayerList.Contains(entity.Layer))
										{
											BlockReference blockReference = entity as BlockReference;
											if (Strings.InStr(SecondarySubFunction_AutoCAD.Get_Dynamic_Block_Effectivename(blockReference, m_trans), NorthBlockRef_name_Prefix, CompareMethod.Text) > 0)
											{
												entity.Rotate(currentFrameInfo.Rotation_BasePoint, currentFrameInfo.Rotation_Angle, ref m_trans);
											}
											else
											{
												if (!notRotate)
												{
													entity.Rotate(currentFrameInfo.Rotation_BasePoint, currentFrameInfo.Rotation_Angle, ref m_trans);
												}
												entity.Rotate((entity as BlockReference).Position, -currentFrameInfo.Rotation_Angle, ref m_trans);
											}
										}
										else if (!notRotate)
										{
											entity.Rotate(currentFrameInfo.Rotation_BasePoint, currentFrameInfo.Rotation_Angle, ref m_trans);
										}
									}
									else if (!notRotate)
									{
										entity.Rotate(currentFrameInfo.Rotation_BasePoint, currentFrameInfo.Rotation_Angle, ref m_trans);
									}
									entity.Draw();
									list = polyline.Get_Vertices_Point3d(null);
								}
								if (polyline.Id == entity.Id)
								{
									NTCL.ThisDrawing.Application.ZoomWindow(polyline);
									NTCL.ThisDrawing.Application.ZoomCenter(0.8, Thisdwg.Editor);
								}
								else
								{
									Entity entity2 = entity;
									Entity entity3 = polyline;
									double num2 = 1E-06;
									double num3 = 1E-06;
									double num4 = 0.0;
									double num5 = 0.0;
									if (SecondarySubFunction_AutoCAD.Entity_Overlap(entity2, entity3, num2, num3, ref num4, ref num5))
									{
										if (Trimobjects)
										{
											if (!(entity.GetType() == typeof(RasterImage)))
											{
												Entity entity4 = polyline;
												Entity entity5 = entity;
												double num6 = 1E-08;
												double num7 = 1E-08;
												num5 = 0.0;
												num4 = 0.0;
												if (SecondarySubFunction_AutoCAD.Entity_Overlap_V3(entity4, entity5, num6, num7, ref num5, ref num4, list))
												{
													if (entity.GetType().IsSubclassOf(typeof(Curve)))
													{
														Curve curve = polyline;
														Curve curve2 = (Curve)entity;
														Plane plane = null;
														if (!SecondarySubFunction_AutoCAD.Is_CurveObjects_CoPlanar(curve, curve2, ref plane))
														{
															Entity entity6 = polyline;
															Curve[] array = new Curve[] { entity as Curve };
															entity6.Trim3D(ref array, xTrimMode.KeepInside, ref m_trans, ref blockTableRecord, 0);
														}
														else
														{
															Entity entity7 = polyline;
															Curve[] array = new Curve[] { entity as Curve };
															entity7.Trim(ref array, xTrimMode.KeepInside, ref m_trans, ref blockTableRecord, 0);
														}
														entity.Erase();
													}
													else if (!(entity.GetType() == typeof(Hatch)))
													{
														if (!(entity.GetType() == typeof(Face)))
														{
															if (entity.GetType() == typeof(BlockReference))
															{
																BlockReference blockReference2 = entity as BlockReference;
																if (Strings.InStr(SecondarySubFunction_AutoCAD.Get_Dynamic_Block_Effectivename(blockReference2, m_trans), NorthBlockRef_name_Prefix, CompareMethod.Text) <= 0)
																{
																	SecondarySubFunction_AutoCAD.Clip_Block_Ref_by_Polyline(m_trans, entity as BlockReference, polyline);
																}
															}
														}
														else
														{
															Polyline3d polyline3d = SecondarySubFunction_AutoCAD.Face3D_To_Polyline3D(m_trans, entity as Face, blockTableRecord);
															if (polyline3d != null)
															{
																Entity entity8 = polyline;
																Curve[] array = new Curve[] { polyline3d };
																entity8.Trim3D(ref array, xTrimMode.KeepInside, ref m_trans, ref blockTableRecord, 0);
																polyline3d.Erase();
															}
															entity.Erase();
														}
													}
													else
													{
														Entity entity9 = polyline;
														Hatch hatch = entity as Hatch;
														Hatch[] array2 = entity9.Trim(ref hatch, xTrimMode.KeepInside, ref m_trans, ref blockTableRecord, 0);
														entity.Erase();
														if (array2 != null && array2.Length > 0)
														{
															int num8 = array2.Length - 1;
															for (int j = 0; j <= num8; j++)
															{
																SecondarySubFunction_AutoCAD.Set_Draw_Order(m_trans, array2[j], 2, null);
															}
														}
													}
												}
											}
											else
											{
												int num9 = SecondarySubFunction_AutoCAD.Entity_Overlap_V4(m_trans, polyline, entity as RasterImage);
												if (num9 == 1 || num9 == 3)
												{
													SecondarySubFunction_AutoCAD.Clip_Raster_Image_by_Polyline(m_trans, entity as RasterImage, polyline, false);
													SecondarySubFunction_AutoCAD.Set_Draw_Order(m_trans, entity, 2, null);
												}
											}
										}
									}
									else
									{
										entity.Erase();
									}
								}
							}
						}
						finally
						{
							IEnumerator enumerator2;
							if (enumerator2 is IDisposable)
							{
								(enumerator2 as IDisposable).Dispose();
							}
						}
						flag = true;
					}
					else
					{
						flag = false;
					}
				}
				catch (Exception ex)
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x000403D8 File Offset: 0x0003E5D8
		private void CheckBox8_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.CheckBox8.Checked)
				{
					double width;
					double height;
					using (ViewTableRecord currentView = SecondarySubFunction_AutoCAD.ed.GetCurrentView())
					{
						width = currentView.Width;
						height = currentView.Height;
					}
					MediaBounds mediaBounds = this.SinglePaperBoundListDic[this.ComboBox04.Text];
					double num;
					try
					{
						if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_2<string>(482978435), false) == 0)
						{
							num = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
							double num2 = 1.0 / SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 1000.0);
						}
						else
						{
							num = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
							double num3 = 1.0 / (SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 100.0) * 12.0);
						}
					}
					catch (Exception ex)
					{
						if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_2<string>(482978435), false) != 0)
						{
						}
					}
					double num4 = Math.Max(mediaBounds.PageSize.X / width, mediaBounds.PageSize.Y / height) * num;
					if (num4 >= 1E-11)
					{
						this.ComboBox02.Text = Conversions.ToString(SecondarySubFunction_NonCAD.RoundUP(1.0 / num4, 10.0));
					}
				}
				else
				{
					this.ComboBox02.Text = <Module>.smethod_4<string>(1527404754);
				}
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x000405E0 File Offset: 0x0003E7E0
		private void Button16_Click(object sender, EventArgs e)
		{
			if (this.Form_ExtendedStatus)
			{
				try
				{
					this.Form_ExtendedStatus = false;
					this.Button16.Text = <Module>.smethod_2<string>(199875936);
					if (Operators.CompareString(this.current_Language, <Module>.smethod_3<string>(1908872598), false) == 0)
					{
						this.ToolTip1.SetToolTip(this.Button16, <Module>.smethod_2<string>(1662855167));
					}
					else if (Operators.CompareString(this.current_Language, <Module>.smethod_6<string>(-1356303160), false) == 0)
					{
						this.ToolTip1.SetToolTip(this.Button16, <Module>.smethod_2<string>(1208397394));
					}
					this.TabControl1.Visible = false;
					this.AutoSize = true;
					base.SetAutoSizeMode(AutoSizeMode.GrowAndShrink);
					return;
				}
				catch (Exception ex)
				{
					return;
				}
			}
			try
			{
				this.Form_ExtendedStatus = true;
				this.Button16.Text = <Module>.smethod_3<string>(-163629085);
				if (Operators.CompareString(this.current_Language, <Module>.smethod_5<string>(1059068017), false) != 0)
				{
					if (Operators.CompareString(this.current_Language, <Module>.smethod_4<string>(556407701), false) == 0)
					{
						this.ToolTip1.SetToolTip(this.Button16, <Module>.smethod_6<string>(-1170387098));
					}
				}
				else
				{
					this.ToolTip1.SetToolTip(this.Button16, <Module>.smethod_6<string>(1209189540));
				}
				this.TabControl1.Visible = true;
				this.AutoSize = true;
				base.SetAutoSizeMode(AutoSizeMode.GrowAndShrink);
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00040784 File Offset: 0x0003E984
		private void ToolStrip3_FrameInit0_Paint(object sender, PaintEventArgs e)
		{
			try
			{
				ToolStripDropDownButton toolStripDropDownButton = sender as ToolStripDropDownButton;
				if (Operators.CompareString(toolStripDropDownButton.Name, <Module>.smethod_5<string>(-640286070), false) == 0 && toolStripDropDownButton.Pressed)
				{
					e.Graphics.FillRectangle(new SolidBrush(Color.SteelBlue), e.ClipRectangle);
					TextRenderer.DrawText(e.Graphics, toolStripDropDownButton.Text, toolStripDropDownButton.Font, toolStripDropDownButton.Bounds, toolStripDropDownButton.ForeColor);
				}
				if (Operators.CompareString(toolStripDropDownButton.Name, this.ToolStrip3_FrameInit0.Name, false) == 0 && toolStripDropDownButton.Pressed)
				{
					Rectangle clipRectangle = e.ClipRectangle;
					clipRectangle.Offset(-4, -1);
					e.Graphics.FillRectangle(new SolidBrush(Color.SteelBlue), e.ClipRectangle);
					TextRenderer.DrawText(e.Graphics, toolStripDropDownButton.Text, toolStripDropDownButton.Font, clipRectangle, toolStripDropDownButton.ForeColor);
				}
				if (Operators.CompareString(toolStripDropDownButton.Name, <Module>.smethod_6<string>(-1478739084), false) == 0 && toolStripDropDownButton.Pressed)
				{
					e.Graphics.FillRectangle(new SolidBrush(Color.SlateGray), e.ClipRectangle);
					TextRenderer.DrawText(e.Graphics, toolStripDropDownButton.Text, toolStripDropDownButton.Font, toolStripDropDownButton.Bounds, toolStripDropDownButton.ForeColor);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x000408F4 File Offset: 0x0003EAF4
		private void ListBox1_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				if (this.ListBox1.SelectedIndex != -1)
				{
					string text = this.ListBox1.SelectedItem.ToString();
					string[] array = new string[]
					{
						string.Format(<Module>.smethod_2<string>(98529458), this.LayoutSourcePath),
						string.Format(<Module>.smethod_2<string>(-680541010), this.LayoutSourcePath),
						string.Format(<Module>.smethod_5<string>(967109764), this.LayoutSourcePath),
						string.Format(<Module>.smethod_3<string>(1558331764), this.LayoutSourcePath),
						string.Format(<Module>.smethod_2<string>(477984970), this.LayoutSourcePath),
						string.Format(<Module>.smethod_5<string>(163411847), this.LayoutSourcePath),
						string.Format(<Module>.smethod_2<string>(-1404768661), this.LayoutSourcePath)
					};
					string[] array2 = new string[]
					{
						string.Format(<Module>.smethod_5<string>(724912177), text),
						string.Format(<Module>.smethod_4<string>(117263667), text),
						string.Format(<Module>.smethod_5<string>(1157836919), text),
						string.Format(<Module>.smethod_2<string>(-1000709498), text),
						string.Format(<Module>.smethod_4<string>(-759380033), text),
						string.Format(<Module>.smethod_2<string>(1521189801), text),
						string.Format(<Module>.smethod_2<string>(612274255), text)
					};
					if (Strings.InStr(text, <Module>.smethod_6<string>(1018889729), CompareMethod.Binary) <= 0)
					{
						if (Operators.CompareString(Strings.Mid(this.LayoutSourcePath, 1, 7), <Module>.smethod_6<string>(-2104505681), false) != 0 && (this.LayoutSourcePath == null || !File.Exists(this.LayoutSourcePath)))
						{
							System.Windows.MessageBox.Show(array[this.LanguageIDNumber], <Module>.smethod_4<string>(1025828671), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
						else
						{
							string text2 = SecondarySubFunction_AutoCAD.Set_Active_Drawing(this.LayoutSourcePath, this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg, false, false, true);
							if (Strings.InStr(text2, <Module>.smethod_6<string>(-1316399768), CompareMethod.Text) <= 0)
							{
								SecondarySubFunction_AutoCAD.ThisDwg = Autodesk.AutoCAD.ApplicationServices.Core.Application.DocumentManager.MdiActiveDocument;
								if (HostApplicationServices.WorkingDatabase != SecondarySubFunction_AutoCAD.ThisDwg.Database)
								{
									HostApplicationServices.WorkingDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
								}
								if (LayoutManager.Current.LayoutExists(text))
								{
									using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
									{
										using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
										{
											LayoutManager.Current.CurrentLayout = text;
											transaction.Commit();
										}
										goto IL_4F4;
									}
								}
								if (Operators.CompareString(Strings.Mid(text, 1, 1), <Module>.smethod_3<string>(1214634008), false) == 0 && Operators.CompareString(Strings.Mid(text, 4, 1), <Module>.smethod_6<string>(1937285841), false) == 0)
								{
									string text3 = Strings.Mid(text, 1, 3);
									using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
									{
										using (Transaction transaction2 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
										{
											if (!LayoutManager.Current.LayoutExists(text3))
											{
												this.TextBox1.AppendText(<Module>.smethod_6<string>(1791273171) + string.Format(<Module>.smethod_5<string>(-1096809801), text3));
												return;
											}
											LayoutManager.Current.CurrentLayout = text3;
											transaction2.Commit();
										}
									}
									int num = -1;
									int num2 = -1;
									int.TryParse(Strings.Mid(text, 2, 2), out num);
									int.TryParse(Strings.Mid(text, 6), out num2);
									using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
									{
										if (this.ViewportBoundDicDic != null && this.ViewportBoundDicDic.Count > 0 && this.ViewportBoundDicDic.ContainsKey(num) && this.ViewportBoundDicDic[num].ContainsKey(num2))
										{
											Extents3d extents3d = this.ViewportBoundDicDic[num][num2];
											NTCL.ThisDrawing.Application.ZoomWindow(extents3d.MinPoint, extents3d.MaxPoint, SecondarySubFunction_AutoCAD.ThisDwg.Editor);
											NTCL.ThisDrawing.Application.ZoomCenter(0.5, SecondarySubFunction_AutoCAD.ThisDwg.Editor);
										}
										goto IL_4F4;
									}
								}
								System.Windows.MessageBox.Show(<Module>.smethod_3<string>(-2128087007), <Module>.smethod_2<string>(1882226435), MessageBoxButton.OK, MessageBoxImage.Exclamation);
							}
							else
							{
								System.Windows.MessageBox.Show(array[this.LanguageIDNumber], <Module>.smethod_6<string>(1604752934), MessageBoxButton.OK, MessageBoxImage.Exclamation);
							}
						}
					}
					else if (!File.Exists(text))
					{
						System.Windows.MessageBox.Show(array2[this.LanguageIDNumber], <Module>.smethod_5<string>(1191815567), MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}
					else
					{
						string text2 = SecondarySubFunction_AutoCAD.Set_Active_Drawing(text, this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg, false, false, true);
						if (Strings.InStr(text2, <Module>.smethod_5<string>(-432670083), CompareMethod.Text) > 0)
						{
							System.Windows.MessageBox.Show(array2[this.LanguageIDNumber], <Module>.smethod_4<string>(1025828671), MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
					}
					IL_4F4:;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00040E9C File Offset: 0x0003F09C
		private void Button11_Click(object sender, EventArgs e, string strFileToSelect = null)
		{
			try
			{
				string text = this.ComboBox18.Text;
				if (Directory.Exists(text))
				{
					if (strFileToSelect != null && File.Exists(strFileToSelect))
					{
						if (File.Exists(strFileToSelect))
						{
							string text2 = <Module>.smethod_4<string>(630810239) + strFileToSelect + <Module>.smethod_4<string>(-972027717);
							Process.Start(<Module>.smethod_3<string>(1931175764), text2);
						}
					}
					else
					{
						Process.Start(<Module>.smethod_6<string>(-1088163614), text);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00040F38 File Offset: 0x0003F138
		private void ComboBox01_Click(object sender, EventArgs e)
		{
			try
			{
				this.ComboBox01.BackColor = System.Drawing.SystemColors.InactiveBorder;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00040F78 File Offset: 0x0003F178
		private void Button14_Click(object sender, EventArgs e)
		{
			try
			{
				if (SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					SecondarySubFunction_AutoCAD.oCadDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
					SecondarySubFunction_AutoCAD.GetBase_AutoCAD_Interop_Objects();
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					base.Hide();
					AcadPreferences preferences = SecondarySubFunction_AutoCAD.AcadApp.Preferences;
					string activeProfile = preferences.Profiles.ActiveProfile;
					double num = Conversions.ToDouble(this.ComboBox14.Text);
					double num2 = Conversions.ToDouble(this.ComboBox15.Text);
					double num3;
					if (num > num2)
					{
						num3 = num;
						num = num2;
						num2 = num3;
					}
					double[] array = new double[4];
					double num4;
					double num5;
					double num6;
					try
					{
						if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_4<string>(1274621631), false) != 0)
						{
							num4 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
							num5 = 1.0 / (SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 100.0) * 12.0);
							num6 = 25.4;
						}
						else
						{
							num4 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
							num5 = 1.0 / SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 1000.0);
							num6 = 1.0;
						}
					}
					catch (Exception ex)
					{
						if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_2<string>(482978435), false) != 0)
						{
							num5 = 0.0008333333333333334;
						}
						else
						{
							num5 = 0.001;
						}
					}
					double num7;
					try
					{
						num7 = Conversions.ToDouble(this.ComboBox5.Text);
					}
					catch (Exception ex2)
					{
						num7 = 0.0;
					}
					double num9;
					double num10;
					if (!this.RadioButton1.Checked && this.TemplateFullPath != null)
					{
						if (this.TemplateFullPath != null)
						{
							Document thisDwg = SecondarySubFunction_AutoCAD.ThisDwg;
							string templateFullPath = this.TemplateFullPath;
							string text = this.ComboBox01.Text;
							string text2 = "";
							List<double> list = SecondarySubFunction_AutoCAD.Get_Viewport_Info_From_Template_Drawing(thisDwg, templateFullPath, text, ref text2);
							if (list == null)
							{
								string[] array2 = new string[]
								{
									string.Format(<Module>.smethod_5<string>(1384678949), this.ComboBox01.Text, <Module>.smethod_6<string>(1791273171)),
									string.Format(<Module>.smethod_4<string>(1395261757), this.ComboBox01.Text, <Module>.smethod_3<string>(49797539)),
									string.Format(<Module>.smethod_3<string>(-1686711167), this.ComboBox01.Text, <Module>.smethod_3<string>(49797539)),
									string.Format(<Module>.smethod_4<string>(-1586029791), this.ComboBox01.Text, <Module>.smethod_4<string>(1695926836)),
									string.Format(<Module>.smethod_2<string>(-190850606), this.ComboBox01.Text, <Module>.smethod_4<string>(1695926836)),
									string.Format(<Module>.smethod_2<string>(-1748991542), this.ComboBox01.Text, <Module>.smethod_2<string>(1426577354)),
									string.Format(<Module>.smethod_4<string>(-1247107450), this.ComboBox01.Text, <Module>.smethod_4<string>(1695926836))
								};
								this.ComboBox01.BackColor = Color.LightSalmon;
								System.Windows.MessageBox.Show(array2[this.LanguageIDNumber], <Module>.smethod_4<string>(1025828671), MessageBoxButton.OK, MessageBoxImage.Exclamation);
								return;
							}
							double num8 = list[0];
							num9 = list[1];
							num5 = list[2] * num4;
							this.ComboBox02.Text = Conversions.ToString(1.0 / num5);
							num10 = num8 * (num4 / num5);
						}
					}
					else
					{
						MediaBounds mediaBounds = this.SinglePaperBoundListDic[this.ComboBox04.Text];
						double x = mediaBounds.PageSize.X;
						double y = mediaBounds.PageSize.Y;
						array[0] = Conversions.ToDouble(this.TextBox_Gap_Top.Text) * num6;
						array[1] = Conversions.ToDouble(this.TextBox_Gap_Bottom.Text) * num6;
						array[2] = Conversions.ToDouble(this.TextBox_Gap_Left.Text) * num6;
						array[3] = Conversions.ToDouble(this.TextBox_Gap_Right.Text) * num6;
						double num8 = x - array[2] - array[3];
						num9 = y - array[0] - array[1];
						num10 = num8 / num6 * (num4 / num5);
						if (this.TemplateFullPath == null)
						{
							this.RadioButton1.Checked = true;
						}
					}
					num3 = num10 - num7;
					List<Point3d> list2;
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							if (Strings.InStr(activeProfile, <Module>.smethod_2<string>(-2114472383), CompareMethod.Binary) > 0)
							{
								string text3 = <Module>.smethod_6<string>(920185075);
								Transaction transaction2 = transaction;
								OpenMode openMode = 0;
								SelectionFilter selectionFilter = null;
								Point3d point3d = default(Point3d);
								object obj = SecondarySubFunction_AutoCAD.Select_Entity(text3, ref transaction2, openMode, selectionFilter, ref point3d);
								if (obj == null)
								{
									return;
								}
								if (!Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, <Module>.smethod_4<string>(1760237062), new object[0], null, null, null), null, <Module>.smethod_6<string>(1907203773), new object[0], null, null, null), <Module>.smethod_2<string>(48680106), false))
								{
									if (obj.GetType() == typeof(Polyline) || obj.GetType() == typeof(Polyline2d) || obj.GetType() == typeof(Polyline3d))
									{
										if (obj.GetType() == typeof(Polyline3d))
										{
											obj = SecondarySubFunction_AutoCAD.Polyline3D_To_LWPolyline(transaction, obj as Polyline3d, 0.0);
										}
										Curve curve = obj as Curve;
										list2 = SecondarySubFunction_LateBinding.Station_to_coordinates(transaction, curve, num, num2, Math.Abs(num3), true);
									}
									else
									{
										System.Windows.MessageBox.Show(<Module>.smethod_5<string>(-1656173904), <Module>.smethod_3<string>(151784128), MessageBoxButton.OK, MessageBoxImage.Exclamation);
									}
								}
								else
								{
									list2 = SecondarySubFunction_LateBinding.Station_to_coordinates_LateBinding(transaction, RuntimeHelpers.GetObjectValue(obj), num, num2, Math.Abs(num3), true);
								}
							}
							else
							{
								string text4 = <Module>.smethod_2<string>(382823265);
								Transaction transaction2 = transaction;
								OpenMode openMode2 = 0;
								SelectionFilter selectionFilter2 = null;
								Point3d point3d = default(Point3d);
								object obj = SecondarySubFunction_AutoCAD.Select_Entity(text4, ref transaction2, openMode2, selectionFilter2, ref point3d);
								if (obj == null)
								{
									return;
								}
								if (!(obj.GetType() == typeof(Polyline)) && !(obj.GetType() == typeof(Polyline2d)) && !(obj.GetType() == typeof(Polyline3d)))
								{
									System.Windows.MessageBox.Show(<Module>.smethod_6<string>(543969202), <Module>.smethod_2<string>(1882226435), MessageBoxButton.OK, MessageBoxImage.Exclamation);
								}
								else
								{
									if (obj.GetType() == typeof(Polyline3d))
									{
										obj = SecondarySubFunction_AutoCAD.Polyline3D_To_LWPolyline(transaction, obj as Polyline3d, 0.0);
									}
									Curve curve2 = obj as Curve;
									list2 = SecondarySubFunction_LateBinding.Station_to_coordinates(transaction, curve2, num, num2, Math.Abs(num3), true);
								}
							}
							transaction.Commit();
						}
					}
					if (list2 != null && list2.Count >= 1)
					{
						double num11 = Conversions.ToDouble(this.ComboBox16.Text);
						double num12 = Conversions.ToDouble(this.ComboBox17.Text);
						if (num11 <= 0.0 && num12 <= 0.0)
						{
							num11 = num9 / 2.0 * num4 / num5;
							num12 = num9 / 2.0 * num4 / num5;
						}
						string text5 = <Module>.smethod_4<string>(1375077133) + this.ComboBox16.Text + <Module>.smethod_4<string>(-157816066) + this.ComboBox17.Text;
						using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
						{
							using (Transaction transaction3 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
							{
								ObjectId objectId = SecondarySubFunction_AutoCAD.Create_Mline_Style(transaction3, text5, SecondarySubFunction_AutoCAD.ThisDwg.Database, num11, num12);
								if (objectId != ObjectId.Null)
								{
									SecondarySubFunction_AutoCAD.Set_Current_Mline_Style(transaction3, text5, SecondarySubFunction_AutoCAD.ThisDwg.Database);
								}
								else
								{
									objectId = SecondarySubFunction_AutoCAD.ThisDwg.Database.CmlstyleID;
									SecondarySubFunction_AutoCAD.Get_MLine_Style_Width(transaction3, objectId);
								}
								TypedValue[] array3 = new TypedValue[1];
								array3.SetValue(new TypedValue(0, <Module>.smethod_4<string>(1707897325)), 0);
								SelectionFilter selectionFilter3 = new SelectionFilter(array3);
								Transaction transaction2 = transaction3;
								Point3d[] array4 = list2.ToArray();
								OpenMode openMode3 = 1;
								SelectionFilter selectionFilter4 = selectionFilter3;
								DBObjectCollection dbobjectCollection = null;
								DBObjectCollection dbobjectCollection2 = SecondarySubFunction_AutoCAD.SelectFence_Crossing(ref transaction2, array4, openMode3, selectionFilter4, ref dbobjectCollection);
								if (dbobjectCollection2 != null && dbobjectCollection2.Count > 0)
								{
									try
									{
										foreach (object obj2 in dbobjectCollection2)
										{
											Mline mline = (Mline)obj2;
											MlineStyle mlineStyle = (MlineStyle)transaction3.GetObject(mline.Style, 0);
											if (Strings.InStr(mlineStyle.Name, <Module>.smethod_5<string>(-1564014667), CompareMethod.Text) > 0)
											{
												mline.Erase();
											}
										}
									}
									finally
									{
										IEnumerator enumerator;
										if (enumerator is IDisposable)
										{
											(enumerator as IDisposable).Dispose();
										}
									}
								}
								List<Point3d> list3 = list2;
								ObjectId objectId2 = objectId;
								transaction2 = transaction3;
								BlockTableRecord blockTableRecord = null;
								Mline mline2 = ModelSpace.AddMLine(list3, objectId2, ref transaction2, ref blockTableRecord, Math.Abs(num11) + Math.Abs(num12));
								NTCL.ThisDrawing.Application.ZoomWindow(mline2);
								transaction3.Commit();
							}
						}
					}
				}
			}
			catch (Exception ex3)
			{
			}
			finally
			{
				base.Show();
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x000419E4 File Offset: 0x0003FBE4
		private void Button15_Click(object sender, EventArgs e)
		{
			try
			{
				if (SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					SecondarySubFunction_AutoCAD.oCadDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
					SecondarySubFunction_AutoCAD.GetBase_AutoCAD_Interop_Objects();
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					base.Hide();
					AcadPreferences preferences = SecondarySubFunction_AutoCAD.AcadApp.Preferences;
					string activeProfile = preferences.Profiles.ActiveProfile;
					double num = Conversions.ToDouble(this.ComboBox31.Text);
					double num2 = Conversions.ToDouble(this.ComboBox32.Text);
					double num3;
					if (num > num2)
					{
						num3 = num;
						num = num2;
						num2 = num3;
					}
					string defaultPlotAreaBlockName = this.DefaultPlotAreaBlockName;
					double[] array = new double[4];
					int num4 = Conversions.ToInteger(this.ComboBox08.Text);
					double num5;
					double num6;
					double num7;
					try
					{
						if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_4<string>(1274621631), false) != 0)
						{
							num5 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
							num6 = 1.0 / (SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 100.0) * 12.0);
							num7 = 25.4;
						}
						else
						{
							num5 = SecondarySubFunction_AutoCAD.Model_Scale_Calculated(this.current_MeasurementSystem, this.ComboBox1T1.Text);
							num6 = 1.0 / SecondarySubFunction_NonCAD.String_Formula_Calculate_To_double(this.ComboBox02.Text, 1000.0);
							num7 = 1.0;
						}
					}
					catch (Exception ex)
					{
						if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_6<string>(1420045222), false) == 0)
						{
							num6 = 0.001;
						}
						else
						{
							num6 = 0.0008333333333333334;
						}
					}
					double num8;
					try
					{
						num8 = Conversions.ToDouble(this.ComboBox5.Text);
					}
					catch (Exception ex2)
					{
						num8 = 0.0;
					}
					int num9;
					try
					{
						num9 = Conversions.ToInteger(this.ComboBox07.Text);
						if (num9 < 1)
						{
							num9 = 1;
						}
					}
					catch (Exception ex3)
					{
						num9 = 1;
					}
					int num10;
					try
					{
						num10 = Conversions.ToInteger(this.ComboBox08.Text);
						if (num10 < 1)
						{
							num10 = 1;
						}
					}
					catch (Exception ex4)
					{
						num10 = 1;
					}
					double num11;
					double num12;
					double num13;
					if (!this.RadioButton1.Checked && this.TemplateFullPath != null)
					{
						if (this.ViewportSizeScaleDic != null && this.ViewportSizeScaleDic.Count >= 1)
						{
							if (this.ViewportSizeScaleDic.ContainsKey(num4))
							{
								Point3d point3d = this.ViewportSizeScaleDic[num4];
								num11 = point3d.X;
								point3d = this.ViewportSizeScaleDic[num4];
								num12 = point3d.Y;
								point3d = this.ViewportSizeScaleDic[num4];
								num6 = point3d.Z * num5;
							}
							else
							{
								num4 = this.ViewportSizeScaleDic.Keys.Last<int>();
								this.ComboBox08.Text = Conversions.ToString(num4);
								Point3d point3d = this.ViewportSizeScaleDic[num4];
								num11 = point3d.X;
								point3d = this.ViewportSizeScaleDic[num4];
								num12 = point3d.Y;
								point3d = this.ViewportSizeScaleDic[num4];
								num6 = point3d.Z * num5;
							}
							num13 = num11 * (num5 / num6);
						}
						else if (this.TemplateFullPath != null)
						{
							Document thisDwg = SecondarySubFunction_AutoCAD.ThisDwg;
							string templateFullPath = this.TemplateFullPath;
							string text = this.ComboBox01.Text;
							string text2 = "";
							List<double> list = SecondarySubFunction_AutoCAD.Get_Viewport_Info_From_Template_Drawing(thisDwg, templateFullPath, text, ref text2);
							if (list == null)
							{
								string[] array2 = new string[]
								{
									string.Format(<Module>.smethod_3<string>(618909938), this.ComboBox01.Text, <Module>.smethod_3<string>(49797539)),
									string.Format(<Module>.smethod_5<string>(-1109627163), this.ComboBox01.Text, <Module>.smethod_4<string>(1695926836)),
									string.Format(<Module>.smethod_6<string>(1682747193), this.ComboBox01.Text, <Module>.smethod_6<string>(1791273171)),
									string.Format(<Module>.smethod_4<string>(-1586029791), this.ComboBox01.Text, <Module>.smethod_4<string>(1695926836)),
									string.Format(<Module>.smethod_6<string>(-1859788357), this.ComboBox01.Text, <Module>.smethod_6<string>(1791273171)),
									string.Format(<Module>.smethod_2<string>(-1748991542), this.ComboBox01.Text, <Module>.smethod_5<string>(1018278720)),
									string.Format(<Module>.smethod_2<string>(1218477116), this.ComboBox01.Text, <Module>.smethod_6<string>(1791273171))
								};
								this.ComboBox01.BackColor = Color.LightSalmon;
								System.Windows.MessageBox.Show(array2[this.LanguageIDNumber], <Module>.smethod_2<string>(1882226435), MessageBoxButton.OK, MessageBoxImage.Exclamation);
								return;
							}
							num11 = list[0];
							num12 = list[1];
							num6 = list[2] * num5;
							this.ComboBox02.Text = Conversions.ToString(1.0 / num6);
							num13 = num11 * (num5 / num6);
						}
						this.ComboBox33.Text = Conversions.ToString(num12 / 2.0 * (num5 / num6));
						this.ComboBox34.Text = Conversions.ToString(num12 / 2.0 * (num5 / num6));
					}
					else
					{
						MediaBounds mediaBounds = this.SinglePaperBoundListDic[this.ComboBox04.Text];
						double x = mediaBounds.PageSize.X;
						double y = mediaBounds.PageSize.Y;
						array[0] = Conversions.ToDouble(this.TextBox_Gap_Top.Text) * num7;
						array[1] = Conversions.ToDouble(this.TextBox_Gap_Bottom.Text) * num7;
						array[2] = Conversions.ToDouble(this.TextBox_Gap_Left.Text) * num7;
						array[3] = Conversions.ToDouble(this.TextBox_Gap_Right.Text) * num7;
						num11 = x - array[2] - array[3];
						num12 = y - array[0] - array[1];
						num11 /= num7;
						num12 /= num7;
						num13 = num11 * (num5 / num6);
						if (this.TemplateFullPath == null)
						{
							this.RadioButton1.Checked = true;
						}
					}
					Conversions.ToDouble(this.ComboBox33.Text);
					Conversions.ToDouble(this.ComboBox34.Text);
					double num14 = Conversions.ToDouble(this.ComboBox33.Text) * num6 / num5;
					double num15 = Conversions.ToDouble(this.ComboBox34.Text) * num6 / num5;
					if (num14 <= 0.0 && num15 <= 0.0)
					{
						num14 = num12 / 2.0;
						num15 = num12 / 2.0;
					}
					num3 = num13 - num8;
					if (num3 < 0.0)
					{
						num3 = num13;
					}
					object obj;
					List<Point3d> list2;
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							if (Strings.InStr(activeProfile, <Module>.smethod_6<string>(-565330896), CompareMethod.Binary) <= 0)
							{
								string text3 = <Module>.smethod_4<string>(648882877);
								Transaction transaction2 = transaction;
								OpenMode openMode = 0;
								SelectionFilter selectionFilter = null;
								Point3d point3d = default(Point3d);
								obj = SecondarySubFunction_AutoCAD.Select_Entity(text3, ref transaction2, openMode, selectionFilter, ref point3d);
								if (obj == null)
								{
									return;
								}
								if (!(obj.GetType() == typeof(Polyline)) && !(obj.GetType() == typeof(Polyline2d)) && !(obj.GetType() == typeof(Polyline3d)))
								{
									System.Windows.MessageBox.Show(<Module>.smethod_6<string>(543969202), <Module>.smethod_3<string>(151784128), MessageBoxButton.OK, MessageBoxImage.Exclamation);
								}
								else
								{
									if (obj.GetType() == typeof(Polyline3d))
									{
										obj = SecondarySubFunction_AutoCAD.Polyline3D_To_LWPolyline(transaction, obj as Polyline3d, 0.0);
									}
									Curve curve = obj as Curve;
									list2 = SecondarySubFunction_LateBinding.Station_to_coordinates(transaction, curve, num, num2, Math.Abs(num3), true);
								}
							}
							else
							{
								string text4 = <Module>.smethod_5<string>(-18770400);
								Transaction transaction2 = transaction;
								OpenMode openMode2 = 0;
								SelectionFilter selectionFilter2 = null;
								Point3d point3d = default(Point3d);
								obj = SecondarySubFunction_AutoCAD.Select_Entity(text4, ref transaction2, openMode2, selectionFilter2, ref point3d);
								if (obj == null)
								{
									return;
								}
								if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, <Module>.smethod_6<string>(-1923577543), new object[0], null, null, null), null, <Module>.smethod_6<string>(1907203773), new object[0], null, null, null), <Module>.smethod_4<string>(1260539156), false))
								{
									list2 = SecondarySubFunction_LateBinding.Station_to_coordinates_LateBinding(transaction, RuntimeHelpers.GetObjectValue(obj), num, num2, Math.Abs(num3), true);
								}
								else if (!(obj.GetType() == typeof(Polyline)) && !(obj.GetType() == typeof(Polyline2d)) && !(obj.GetType() == typeof(Polyline3d)))
								{
									System.Windows.MessageBox.Show(<Module>.smethod_6<string>(-1518038301), <Module>.smethod_6<string>(1604752934), MessageBoxButton.OK, MessageBoxImage.Exclamation);
								}
								else
								{
									if (obj.GetType() == typeof(Polyline3d))
									{
										obj = SecondarySubFunction_AutoCAD.Polyline3D_To_LWPolyline(transaction, obj as Polyline3d, 0.0);
									}
									Curve curve2 = obj as Curve;
									list2 = SecondarySubFunction_LateBinding.Station_to_coordinates(transaction, curve2, num, num2, Math.Abs(num3), true);
								}
							}
							transaction.Commit();
						}
					}
					checked
					{
						if (list2 != null && list2.Count >= 1)
						{
							string printAreaDrawingName = this.PrintAreaDrawingName;
							string text5 = this.strLAFrameLayer;
							string[] array3 = new string[]
							{
								<Module>.smethod_3<string>(1535192162),
								<Module>.smethod_6<string>(134046211),
								<Module>.smethod_2<string>(450998703),
								<Module>.smethod_5<string>(679950918)
							};
							object[] array4 = new object[]
							{
								num14,
								num15,
								num11,
								num12 / 5.0
							};
							string text6;
							SecondarySubFunction_NonCAD.Init_User_NTCL_Document_Folder(ref text6);
							using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
							{
								using (Transaction transaction3 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
								{
									if (!SecondarySubFunction_AutoCAD.Is_Block_Exist(defaultPlotAreaBlockName, transaction3) && text6 != null)
									{
										SecondarySubFunction_AutoCAD.Block_Definitions_Read_From_External_Drawing(text6 + <Module>.smethod_6<string>(1018889729) + printAreaDrawingName, 2, new string[] { defaultPlotAreaBlockName }, <Module>.smethod_2<string>(138206296));
										if (!SecondarySubFunction_AutoCAD.Is_Block_Exist(defaultPlotAreaBlockName, transaction3))
										{
											return;
										}
									}
									string text7 = text5;
									short num16 = 4;
									Transaction transaction2 = transaction3;
									SecondarySubFunction_AutoCAD.Layer_Create(text7, num16, ref transaction2, false, true, null);
									this.Form_Required_BlockName_Init = true;
									transaction3.Commit();
								}
							}
							double num17 = double.MinValue;
							if (this.CheckBox16.Checked)
							{
								using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
								{
									using (Transaction transaction4 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
									{
										TypedValue[] array5 = new TypedValue[1];
										array5.SetValue(new TypedValue(0, <Module>.smethod_3<string>(1137459893)), 0);
										SelectionFilter selectionFilter3 = new SelectionFilter(array5);
										Transaction transaction2 = transaction4;
										Point3d[] array6 = list2.ToArray();
										OpenMode openMode3 = 0;
										SelectionFilter selectionFilter4 = selectionFilter3;
										DBObjectCollection dbobjectCollection = null;
										DBObjectCollection dbobjectCollection2 = SecondarySubFunction_AutoCAD.SelectFence_Crossing(ref transaction2, array6, openMode3, selectionFilter4, ref dbobjectCollection);
										if (dbobjectCollection2 != null && dbobjectCollection2.Count > 0)
										{
											try
											{
												foreach (object obj2 in dbobjectCollection2)
												{
													BlockReference blockReference = (BlockReference)obj2;
													if (Operators.CompareString(SecondarySubFunction_AutoCAD.Get_Dynamic_Block_Effectivename(blockReference, transaction4), defaultPlotAreaBlockName, false) == 0)
													{
														blockReference = (BlockReference)transaction4.GetObject(blockReference.Id, 1);
														blockReference.Erase();
													}
												}
											}
											finally
											{
												IEnumerator enumerator;
												if (enumerator is IDisposable)
												{
													(enumerator as IDisposable).Dispose();
												}
											}
										}
										transaction2 = transaction4;
										DBObjectCollection dbobjectCollection3 = SecondarySubFunction_AutoCAD.SelectAll(ref transaction2, false, selectionFilter3, this.DefaultPlotAreaBlockName);
										if (dbobjectCollection3 != null && dbobjectCollection3.Count >= 1)
										{
											try
											{
												foreach (object obj3 in dbobjectCollection3)
												{
													BlockReference blockReference2 = (BlockReference)obj3;
													try
													{
														int num18 = 1;
														transaction2 = transaction4;
														int num19;
														if (int.TryParse(SecondarySubFunction_AutoCAD.Get_Attribute_Value(ref blockReference2, num18, ref transaction2), out num19))
														{
															int num20 = 0;
															transaction2 = transaction4;
															int num21;
															if (int.TryParse(SecondarySubFunction_AutoCAD.Get_Attribute_Value(ref blockReference2, num20, ref transaction2), out num21))
															{
																if (num21 == num10 && num17 < (double)num19)
																{
																	num17 = (double)num19;
																}
															}
														}
													}
													catch (Exception ex5)
													{
													}
												}
											}
											finally
											{
												IEnumerator enumerator2;
												if (enumerator2 is IDisposable)
												{
													(enumerator2 as IDisposable).Dispose();
												}
											}
											if ((double)num9 <= num17)
											{
												num9 = (int)Math.Round(unchecked(Conversion.Fix(num17) + 1.0));
											}
										}
										transaction4.Commit();
									}
								}
							}
							using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
							{
								using (Transaction transaction5 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
								{
									BlockTableRecord blockTableRecord;
									if (SecondarySubFunction_AutoCAD.Is_in_ModelSpace_or_PaperSpace() != 1)
									{
										blockTableRecord = (BlockTableRecord)transaction5.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database), 1);
									}
									else
									{
										SecondarySubFunction_AutoCAD.ThisDwg.Database.TileMode = true;
										blockTableRecord = (BlockTableRecord)transaction5.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database), 1);
									}
									int num22 = list2.Count - 2;
									int i;
									for (i = 0; i <= num22; i++)
									{
										Point3d point3d2 = list2[i];
										Point3d point3d3 = list2[i + 1];
										Point3d point3d4 = point3d2 - (point3d3 - point3d2).GetNormal() * (num8 / 2.0);
										double num23 = SecondarySubFunction_AutoCAD.Math_2DLine_Angle(point3d2, point3d3);
										double num24 = num5 / num6;
										Point3d point3d5 = point3d4;
										string text8 = defaultPlotAreaBlockName;
										double num25 = 1.0;
										double num26 = 1.0;
										double num27 = 1.0;
										double num28 = num23;
										Transaction transaction2 = transaction5;
										BlockReference blockReference3 = ModelSpace.InsertBlock(point3d5, text8, num25, num26, num27, num28, ref transaction2, ref blockTableRecord);
										if (blockReference3.IsDynamicBlock)
										{
											transaction2 = transaction5;
											SecondarySubFunction_AutoCAD.Set_Dynamic_Properties_All(ref transaction2, ref blockReference3, array3, array4, false);
										}
										BlockTableRecord blockTableRecord2 = (BlockTableRecord)transaction5.GetObject(blockReference3.BlockTableRecord, 0);
										Entity entity = blockReference3;
										string text9 = text5;
										transaction2 = transaction5;
										SecondarySubFunction_AutoCAD.Set_Layer(ref entity, text9, ref transaction2);
										blockReference3 = (BlockReference)entity;
										if (blockTableRecord2.Annotative != 0)
										{
											blockReference3.Scale(transaction5, num24, blockReference3.Position);
										}
										else
										{
											ObjectContextManager objectContextManager = SecondarySubFunction_AutoCAD.ThisDwg.Database.ObjectContextManager;
											ObjectContextCollection contextCollection = objectContextManager.GetContextCollection(<Module>.smethod_2<string>(1893497465));
											blockReference3.AddContext(contextCollection.CurrentContext);
											blockReference3.Scale(transaction5, num24, blockReference3.Position);
										}
										if (blockReference3.AttributeCollection.Count > 1)
										{
											int num29 = 0;
											try
											{
												foreach (object obj4 in blockReference3.AttributeCollection)
												{
													ObjectId objectId = ((obj4 != null) ? ((ObjectId)obj4) : default(ObjectId));
													AttributeReference attributeReference = (AttributeReference)transaction5.GetObject(objectId, 1);
													if (num29 == 0)
													{
														attributeReference.TextString = Strings.Format(num10, <Module>.smethod_3<string>(-666744217));
													}
													else if (num29 == 1)
													{
														attributeReference.TextString = Strings.Format(num9 + i, <Module>.smethod_6<string>(686202298));
													}
													num29++;
												}
											}
											finally
											{
												IEnumerator enumerator3;
												if (enumerator3 is IDisposable)
												{
													(enumerator3 as IDisposable).Dispose();
												}
											}
										}
									}
									this.ComboBox07.Text = Conversions.ToString(num9 + i);
									NTCL.ThisDrawing.Application.ZoomWindow(obj as Entity);
									NTCL.ThisDrawing.Application.ZoomCenter(0.5, SecondarySubFunction_AutoCAD.ThisDwg.Editor);
									transaction5.Commit();
								}
							}
						}
					}
				}
			}
			catch (Exception ex6)
			{
			}
			finally
			{
				base.Show();
			}
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00042BAC File Offset: 0x00040DAC
		private void Button23_Click(object sender, EventArgs e)
		{
			try
			{
				if (SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					SecondarySubFunction_AutoCAD.oCadDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
					SecondarySubFunction_AutoCAD.GetBase_AutoCAD_Interop_Objects_ForceUpdate(base.Modal);
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					if (this.PairedLayoutName.Length > 0 && Operators.CompareString(this.PairedLayoutName, this.ComboBox01.Text, false) == 0 && (this.ViewportCenterDic != null && this.ViewportCenterDic.Count > 0) && !LayoutManager.Current.LayoutExists(this.PairedLayoutName))
					{
						string[] array = new string[]
						{
							<Module>.smethod_2<string>(-915627515),
							<Module>.smethod_5<string>(-1315408399),
							<Module>.smethod_4<string>(-1401313248),
							<Module>.smethod_5<string>(1547836137),
							<Module>.smethod_6<string>(1075569418),
							<Module>.smethod_6<string>(-1709546462),
							<Module>.smethod_4<string>(-716898799)
						};
						MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show(array[this.LanguageIDNumber], <Module>.smethod_5<string>(1191815567), MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
						if (messageBoxResult == MessageBoxResult.No)
						{
							return;
						}
					}
					this.ViewportCenterDic = new SortedDictionary<int, Point3d>();
					this.ViewportSizeScaleDic = new SortedDictionary<int, Point3d>();
					string text;
					if (this.TemplateFullPath == null || !File.Exists(this.TemplateFullPath))
					{
						this.Button13_Click(this.Button13, new EventArgs());
						if (this.TemplateFullPath == null || !File.Exists(this.TemplateFullPath))
						{
							string[] array2 = new string[]
							{
								<Module>.smethod_4<string>(9295457),
								<Module>.smethod_2<string>(-346169618),
								<Module>.smethod_2<string>(-845390486),
								<Module>.smethod_4<string>(647238509),
								<Module>.smethod_5<string>(1453540673),
								<Module>.smethod_5<string>(-1111863882),
								<Module>.smethod_2<string>(-251007913)
							};
							this.ComboBox01.BackColor = Color.LightSalmon;
							System.Windows.MessageBox.Show(array2[this.LanguageIDNumber], <Module>.smethod_3<string>(151784128), MessageBoxButton.OK, MessageBoxImage.Exclamation);
							return;
						}
						if (this.LayoutNameList != null && this.LayoutNameList.Count >= 1)
						{
							if (this.LayoutNameList.Contains(<Module>.smethod_4<string>(470034674)))
							{
								this.LayoutNameList.Remove(<Module>.smethod_3<string>(1790589485));
							}
							if (this.LayoutNameList != null && this.LayoutNameList.Count >= 1)
							{
								using (NTCL_ComboBox_Selection_Form ntcl_ComboBox_Selection_Form = new NTCL_ComboBox_Selection_Form())
								{
									ntcl_ComboBox_Selection_Form.LanguageIDNumber = this.LanguageIDNumber;
									ntcl_ComboBox_Selection_Form.StartPosition = FormStartPosition.Manual;
									ntcl_ComboBox_Selection_Form.Location = Cursor.Position;
									ntcl_ComboBox_Selection_Form.ComboItemList = this.LayoutNameList;
									this.Form_Load_Finished = false;
									Autodesk.AutoCAD.ApplicationServices.Application.ShowModalDialog(this, ntcl_ComboBox_Selection_Form, false);
									this.Form_Load_Finished = true;
									if (ntcl_ComboBox_Selection_Form.selectedValue != null)
									{
										text = Conversions.ToString(ntcl_ComboBox_Selection_Form.selectedValue);
										ntcl_ComboBox_Selection_Form.Close();
										goto IL_3C3;
									}
									ntcl_ComboBox_Selection_Form.Close();
									return;
								}
							}
							string[] array3 = new string[]
							{
								<Module>.smethod_4<string>(-1274570973),
								<Module>.smethod_2<string>(1621665996),
								<Module>.smethod_6<string>(411107779),
								<Module>.smethod_6<string>(777347804),
								<Module>.smethod_6<string>(1329503891),
								<Module>.smethod_4<string>(-1300623937),
								<Module>.smethod_5<string>(997016942)
							};
							this.ComboBox01.BackColor = Color.LightSalmon;
							System.Windows.MessageBox.Show(array3[this.LanguageIDNumber], <Module>.smethod_6<string>(1604752934), MessageBoxButton.OK, MessageBoxImage.Exclamation);
							return;
						}
						return;
					}
					else
					{
						text = this.ComboBox01.Text;
					}
					IL_3C3:
					base.Hide();
					Interaction.AppActivate(SecondarySubFunction_AutoCAD.AcadApp.Caption);
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							if (LayoutManager.Current.LayoutExists(text))
							{
								SecondarySubFunction_AutoCAD.Delete_Layout_and_Rename_beforeDeleting(transaction, new string[] { text }, true);
							}
							string text2;
							ObjectId objectId = SecondarySubFunction_AutoCAD.Import_Layout_From_Template_To_Current_Drawing(SecondarySubFunction_AutoCAD.ThisDwg, this.TemplateFullPath, text, text, ref text2);
							if (objectId == ObjectId.Null)
							{
								string[] array4 = new string[]
								{
									string.Format(<Module>.smethod_3<string>(-738722861), text),
									string.Format(<Module>.smethod_5<string>(1333509993), text),
									string.Format(<Module>.smethod_3<string>(1354333321), text),
									string.Format(<Module>.smethod_6<string>(318149748), text),
									string.Format(<Module>.smethod_6<string>(-698192319), text),
									string.Format(<Module>.smethod_4<string>(-2048880994), text),
									string.Format(<Module>.smethod_2<string>(932121718), text)
								};
								this.ComboBox01.BackColor = Color.LightSalmon;
								System.Windows.MessageBox.Show(array4[this.LanguageIDNumber], <Module>.smethod_2<string>(1882226435), MessageBoxButton.OK, MessageBoxImage.Exclamation);
								return;
							}
							if (Operators.CompareString(text2, this.current_MeasurementSystem, false) != 0)
							{
								string[] array5 = new string[]
								{
									string.Format(<Module>.smethod_5<string>(-983288294), text, <Module>.smethod_4<string>(1695926836)),
									string.Format(<Module>.smethod_6<string>(396748182), text, <Module>.smethod_6<string>(1791273171)),
									string.Format(<Module>.smethod_2<string>(1302688816), text, <Module>.smethod_2<string>(1426577354)),
									string.Format(<Module>.smethod_3<string>(1406619167), text, <Module>.smethod_4<string>(1695926836)),
									string.Format(<Module>.smethod_4<string>(-2010857541), text, <Module>.smethod_3<string>(49797539)),
									string.Format(<Module>.smethod_5<string>(1198525724), text, <Module>.smethod_2<string>(1426577354)),
									string.Format(<Module>.smethod_6<string>(1501060356), text, <Module>.smethod_4<string>(1695926836))
								};
								MessageBoxResult messageBoxResult2 = System.Windows.MessageBox.Show(array5[this.LanguageIDNumber], <Module>.smethod_6<string>(1604752934), MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
								if (messageBoxResult2 == MessageBoxResult.No)
								{
									if (LayoutManager.Current.LayoutExists(text))
									{
										SecondarySubFunction_AutoCAD.Delete_Layout_and_Rename_beforeDeleting(transaction, new string[] { text }, true);
									}
									transaction.Commit();
									return;
								}
							}
							LayoutManager.Current.SetCurrentLayoutId(objectId);
							transaction.Commit();
						}
					}
					string text3 = <Module>.smethod_5<string>(-68104605);
					SortedDictionary<int, Point3d> sortedDictionary = new SortedDictionary<int, Point3d>();
					SortedDictionary<int, Point3d> sortedDictionary2 = new SortedDictionary<int, Point3d>();
					HashSet<Point3d> hashSet = new HashSet<Point3d>(new Point3d_Tolerant_Comparer2D(1E-06));
					int num = 1;
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction2 = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							string text4 = text3;
							short num2 = 31;
							Transaction transaction3 = transaction2;
							SecondarySubFunction_AutoCAD.Layer_Create(text4, num2, ref transaction3, false, false, null);
							DBObject dbobject;
							do
							{
								string[] array6 = new string[]
								{
									<Module>.smethod_4<string>(743470039),
									<Module>.smethod_4<string>(978180524),
									<Module>.smethod_6<string>(-453629519),
									<Module>.smethod_2<string>(-1279688815),
									<Module>.smethod_2<string>(2041440396),
									<Module>.smethod_3<string>(-554442481),
									<Module>.smethod_2<string>(353454382)
								};
								string text5 = array6[this.LanguageIDNumber];
								transaction3 = transaction2;
								bool flag = false;
								Point3d point3d = default(Point3d);
								dbobject = SecondarySubFunction_AutoCAD.Select_Entity(text5, ref transaction3, flag, ref point3d);
								if (dbobject != null && dbobject.GetType() == typeof(Viewport))
								{
									Viewport viewport = dbobject as Viewport;
									Extents3d? bounds = viewport.Bounds;
									if (bounds != null)
									{
										Point3d point3d2 = bounds.Value.MinPoint + (bounds.Value.MaxPoint - bounds.Value.MinPoint) / 2.0;
										if (hashSet.Add(point3d2))
										{
											sortedDictionary[num] = point3d2;
											sortedDictionary2[num] = new Point3d(viewport.Width, viewport.Height, viewport.CustomScale);
											point3d = bounds.Value.MaxPoint;
											double y = point3d.Y;
											point3d = bounds.Value.MinPoint;
											double num3 = (y - point3d.Y) / 2.5;
											string text6 = Conversions.ToString(num);
											Point3d point3d3 = sortedDictionary[num];
											double num4 = num3;
											transaction3 = transaction2;
											BlockTableRecord blockTableRecord = null;
											DBText dbtext = PaperSpace.AddText(text6, point3d3, num4, ref transaction3, ref blockTableRecord);
											Entity entity = dbtext;
											string text7 = text3;
											transaction3 = transaction2;
											SecondarySubFunction_AutoCAD.Set_Layer(ref entity, text7, ref transaction3);
											dbtext = (DBText)entity;
											dbtext.Justify = 5;
											dbtext.AlignmentPoint = sortedDictionary[num];
											dbtext.Draw();
											checked
											{
												num++;
											}
										}
									}
								}
							}
							while (dbobject != null);
							transaction2.Commit();
						}
					}
					if (sortedDictionary.Count <= 1)
					{
						if (sortedDictionary.Count == 1)
						{
							this.RadioButton6.Enabled = false;
							this.RadioButton6.Checked = false;
							this.RadioButton5.Checked = true;
							this.ComboBox08.SelectedIndex = 0;
							this.ViewportCenterDic = sortedDictionary;
							this.ViewportSizeScaleDic = sortedDictionary2;
						}
						else
						{
							this.RadioButton6.Enabled = false;
							this.RadioButton6.Checked = false;
							this.RadioButton5.Checked = true;
							this.ViewportCenterDic = sortedDictionary;
							this.ViewportSizeScaleDic = sortedDictionary2;
						}
					}
					else
					{
						this.RadioButton6.Enabled = true;
						this.RadioButton6.Checked = true;
						this.RadioButton5.Checked = false;
						this.ComboBox08.SelectedIndex = 0;
						this.ViewportCenterDic = sortedDictionary;
						this.ViewportSizeScaleDic = sortedDictionary2;
					}
					this.PairedLayoutName = text;
					this.Label39.Text = sortedDictionary.Count.ToString();
				}
			}
			catch (Exception ex)
			{
				this.PairedLayoutName = "";
				this.RadioButton5.Checked = true;
				this.RadioButton6.Checked = false;
				this.ComboBox08.SelectedIndex = 0;
			}
			finally
			{
				base.Show();
				if (this.ViewportCenterDic == null || this.ViewportCenterDic.Count < 2)
				{
					this.RadioButton5.Checked = true;
					this.RadioButton6.Checked = false;
					this.Label39.Text = "";
				}
			}
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x000436E4 File Offset: 0x000418E4
		private void CheckBox16_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (!this.CheckBox16.Checked)
				{
					this.ComboBox07.Enabled = true;
				}
				else
				{
					this.ComboBox07.Enabled = false;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0004373C File Offset: 0x0004193C
		private void ComboBox01_MouseEnter(object sender, EventArgs e)
		{
			try
			{
				NewLateBinding.LateSet(sender, null, <Module>.smethod_2<string>(-1062379138), new object[] { System.Drawing.SystemColors.InactiveBorder }, null, null);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00043790 File Offset: 0x00041990
		private void ComboBox01_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				this.ViewportCenterDic = new SortedDictionary<int, Point3d>();
				this.ViewportSizeScaleDic = new SortedDictionary<int, Point3d>();
				this.ViewportBoundDicDic = new SortedDictionary<int, SortedDictionary<int, Extents3d>>();
				this.Label39.Text = "";
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x000437F0 File Offset: 0x000419F0
		private void ComboBox08_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				this.ComboBox07.Text = <Module>.smethod_6<string>(1123031958);
				this.CheckBox16.Checked = true;
				this.ComboBox07.Enabled = false;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0004384C File Offset: 0x00041A4C
		private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			string text = <Module>.smethod_5<string>(-464612996);
			if (Autodesk.AutoCAD.ApplicationServices.Core.Application.Version.Major >= 25)
			{
				try
				{
					string text2 = <Module>.smethod_4<string>(-177299263);
					if (Operators.CompareString(text2, <Module>.smethod_2<string>(-1159923459), false) != 0)
					{
						try
						{
							Process.Start(new ProcessStartInfo(text2, text)
							{
								UseShellExecute = true
							});
							goto IL_89;
						}
						catch (Exception ex)
						{
							Process.Start(new ProcessStartInfo(text)
							{
								UseShellExecute = true
							});
							goto IL_89;
						}
					}
					Process.Start(new ProcessStartInfo(text)
					{
						UseShellExecute = true
					});
					IL_89:
					return;
				}
				catch (Exception ex2)
				{
					return;
				}
			}
			try
			{
				string text3 = <Module>.smethod_6<string>(328125596);
				if (Operators.CompareString(text3, <Module>.smethod_3<string>(-752434282), false) != 0)
				{
					try
					{
						Process.Start(text3, text);
						goto IL_E4;
					}
					catch (Exception ex3)
					{
						Process.Start(text);
						goto IL_E4;
					}
				}
				Process.Start(text);
				IL_E4:;
			}
			catch (Exception ex4)
			{
			}
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00043984 File Offset: 0x00041B84
		private void Button20_Click(object sender, EventArgs e)
		{
			try
			{
				base.Hide();
				NTCL_CAD_Common ntcl_CAD_Common = new NTCL_CAD_Common(<Module>.smethod_4<string>(40749143), <Module>.smethod_6<string>(-1093755713), <Module>.smethod_2<string>(-1464697735), this.Form_strAppCode, <Module>.smethod_4<string>(1996825724));
				ntcl_CAD_Common.NTCL_CopyBase_Object(this.LanguageIDNumber);
				base.Show();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00043A00 File Offset: 0x00041C00
		private void Button21_Click(object sender, EventArgs e)
		{
			try
			{
				base.Hide();
				NTCL_CAD_Common ntcl_CAD_Common = new NTCL_CAD_Common(<Module>.smethod_2<string>(-634037349), <Module>.smethod_5<string>(-61695924), <Module>.smethod_3<string>(-1727845430), this.Form_strAppCode, <Module>.smethod_2<string>(-1450173806));
				ntcl_CAD_Common.NTCL_MoveBase_Object(this.LanguageIDNumber);
				base.Show();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00043A7C File Offset: 0x00041C7C
		private void Button200_Click(object sender, EventArgs e)
		{
			object obj = null;
			try
			{
				SecondarySubFunction_AutoCAD.ThisDwg = SecondarySubFunction_AutoCAD.Get_ActiveDocument(false, <Module>.smethod_2<string>(138206296));
				if (SecondarySubFunction_AutoCAD.ThisDwg != null)
				{
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					base.Hide();
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							ComboBox comboBox = this.ComboBox9;
							if (Operators.CompareString(this.current_Language, <Module>.smethod_6<string>(1054409372), false) == 0)
							{
								string text = <Module>.smethod_5<string>(1513556013);
								Transaction transaction2 = transaction;
								bool flag = false;
								Point3d point3d = default(Point3d);
								SecondarySubFunction_AutoCAD.Ed_GetEntity_TransStart(ref SecondarySubFunction_AutoCAD.ed, ref obj, text, ref transaction2, flag, ref point3d);
							}
							else if (Operators.CompareString(this.current_Language, <Module>.smethod_3<string>(472342282), false) == 0)
							{
								string text2 = <Module>.smethod_5<string>(1730018384);
								Transaction transaction2 = transaction;
								bool flag2 = false;
								Point3d point3d = default(Point3d);
								SecondarySubFunction_AutoCAD.Ed_GetEntity_TransStart(ref SecondarySubFunction_AutoCAD.ed, ref obj, text2, ref transaction2, flag2, ref point3d);
							}
							if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(obj)))
							{
								BlockReference blockReference = obj as BlockReference;
								if (!Information.IsNothing(blockReference))
								{
									if (blockReference.IsDynamicBlock)
									{
										BlockTableRecord blockTableRecord = (BlockTableRecord)transaction.GetObject(blockReference.DynamicBlockTableRecord, 0);
										comboBox.Text = blockTableRecord.Name;
									}
									else
									{
										comboBox.Text = blockReference.Name;
									}
								}
								else
								{
									SecondarySubFunction_AutoCAD.ed.WriteMessage(<Module>.smethod_6<string>(1408102325));
								}
								transaction.Commit();
							}
							else
							{
								SecondarySubFunction_AutoCAD.ed.WriteMessage(<Module>.smethod_2<string>(-305850730));
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				base.Show();
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00043C9C File Offset: 0x00041E9C
		private void ComboBox1T1_TextChanged(object sender, EventArgs e)
		{
			try
			{
				string text = this.ComboBox1T1.Text;
				int selectedIndex = this.ComboBox1T1.SelectedIndex;
				List<string> list;
				string text2;
				if (Operators.CompareString(this.current_MeasurementSystem, <Module>.smethod_3<string>(-954734588), false) == 0)
				{
					list = new string[]
					{
						<Module>.smethod_6<string>(-822890419),
						<Module>.smethod_2<string>(-480779928),
						<Module>.smethod_4<string>(-1271048428)
					}.ToList<string>();
					text2 = <Module>.smethod_3<string>(-685600579);
				}
				else
				{
					list = new string[]
					{
						<Module>.smethod_3<string>(926618372),
						<Module>.smethod_4<string>(482238972),
						<Module>.smethod_3<string>(907762010)
					}.ToList<string>();
					text2 = <Module>.smethod_6<string>(1415057298);
				}
				if (text != null && list.Contains(text.ToLower()))
				{
					if (selectedIndex != this.ComboBox1T1.Items.IndexOf(text.ToLower()))
					{
						this.ComboBox1T1.SelectedIndex = this.ComboBox1T1.Items.IndexOf(text.ToLower());
					}
				}
				else if (selectedIndex != this.ComboBox1T1.Items.IndexOf(text2.ToLower()))
				{
					this.ComboBox1T1.SelectedIndex = this.ComboBox1T1.Items.IndexOf(text2.ToLower());
				}
				if (this.RadioButton1.Checked)
				{
					this.Combobox04_SelectedIndexChanged(this.ComboBox04, new EventArgs());
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00043E3C File Offset: 0x0004203C
		private void Button22_Click(object sender, EventArgs e)
		{
			try
			{
				SecondarySubFunction_AutoCAD.ThisDwg = SecondarySubFunction_AutoCAD.Get_ActiveDocument(false, <Module>.smethod_4<string>(2014898362));
				if (SecondarySubFunction_AutoCAD.ThisDwg != null)
				{
					SecondarySubFunction_AutoCAD.Cancel_active_command(SecondarySubFunction_AutoCAD.ThisDwg);
					string defaultPlotAreaBlockName = this.DefaultPlotAreaBlockName;
					int num = Conversions.ToInteger(this.ComboBox08.Text);
					Extents3d extents3d = new Extents3d();
					List<ObjectId> list = new List<ObjectId>();
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							BlockTable blockTable = (BlockTable)transaction.GetObject(SecondarySubFunction_AutoCAD.ThisDwg.Database.BlockTableId, 0);
							BlockTableRecord blockTableRecord;
							if (SecondarySubFunction_AutoCAD.Is_in_ModelSpace_or_PaperSpace() == 1)
							{
								blockTableRecord = (BlockTableRecord)transaction.GetObject(SymbolUtilityServices.GetBlockPaperSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database), 1);
							}
							else
							{
								blockTableRecord = (BlockTableRecord)transaction.GetObject(SymbolUtilityServices.GetBlockModelSpaceId(SecondarySubFunction_AutoCAD.ThisDwg.Database), 1);
							}
							if (blockTableRecord.IsLayout)
							{
								try
								{
									foreach (ObjectId objectId in blockTableRecord)
									{
										if (Operators.CompareString(objectId.ObjectClass.DxfName, <Module>.smethod_6<string>(1677759269), false) == 0)
										{
											BlockReference blockReference = (BlockReference)transaction.GetObject(objectId, 0);
											string text = SecondarySubFunction_AutoCAD.Get_Dynamic_Block_Effectivename(blockReference, transaction);
											if (string.Equals(text, defaultPlotAreaBlockName, StringComparison.OrdinalIgnoreCase))
											{
												int num2 = 0;
												Transaction transaction2 = transaction;
												string text2 = SecondarySubFunction_AutoCAD.Get_Attribute_Value(ref blockReference, num2, ref transaction2);
												if (text2 != null && Conversions.ToInteger(text2) == num)
												{
													list.Add(objectId);
													extents3d.AddExtents(blockReference.GeometryExtentsBestFit());
												}
											}
										}
									}
								}
								finally
								{
									BlockTableRecordEnumerator enumerator;
									if (enumerator != null)
									{
										enumerator.Dispose();
									}
								}
							}
							transaction.Commit();
						}
						SecondarySubFunction_AutoCAD.ed.SetImpliedSelection(new ObjectId[0]);
						if (list.Count > 0)
						{
							SecondarySubFunction_AutoCAD.ed.SetImpliedSelection(list.ToArray());
							if (extents3d.MinPoint.DistanceTo(extents3d.MaxPoint) > 0.1)
							{
								NTCL.ThisDrawing.Application.ZoomWindow(extents3d.MinPoint, extents3d.MaxPoint);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x000440E0 File Offset: 0x000422E0
		private void Button25_Click(object sender, EventArgs e)
		{
			try
			{
				if (SecondarySubFunction_AutoCAD.Check_Active_Drawing(this.current_Language, ref SecondarySubFunction_AutoCAD.ThisDwg))
				{
					SecondarySubFunction_AutoCAD.oCadDatabase = SecondarySubFunction_AutoCAD.ThisDwg.Database;
					SecondarySubFunction_AutoCAD.GetBase_AutoCAD_Interop_Objects();
					using (SecondarySubFunction_AutoCAD.ThisDwg.LockDocument())
					{
						using (Transaction transaction = SecondarySubFunction_AutoCAD.ThisDwg.Database.TransactionManager.StartTransaction())
						{
							string[] array = new string[]
							{
								<Module>.smethod_5<string>(182637890),
								<Module>.smethod_5<string>(1140646611),
								<Module>.smethod_5<string>(-1424757944),
								<Module>.smethod_2<string>(503458904),
								<Module>.smethod_5<string>(-1176151676),
								<Module>.smethod_6<string>(1144192004),
								<Module>.smethod_5<string>(1357108982)
							};
							Interaction.AppActivate(SecondarySubFunction_AutoCAD.AcadApp.Caption);
							double num = SecondarySubFunction_AutoCAD.Get_Value(array[this.LanguageIDNumber], false, false, true, 1.0);
							double num2 = (double)(checked((int)Math.Round(num)));
							if (num2 < 1.0)
							{
								num2 = 1.0;
							}
							TypedValue[] array2 = new TypedValue[1];
							array2.SetValue(new TypedValue(0, <Module>.smethod_5<string>(1939770598)), 0);
							SelectionFilter selectionFilter = new SelectionFilter(array2);
							DBObject dbobject;
							do
							{
								string[] array3 = new string[]
								{
									string.Format(<Module>.smethod_3<string>(114958370), Conversions.ToString(num2)),
									string.Format(<Module>.smethod_5<string>(-1763387222), Conversions.ToString(num2)),
									string.Format(<Module>.smethod_6<string>(-1744461930), Conversions.ToString(num2)),
									string.Format(<Module>.smethod_6<string>(1563486668), Conversions.ToString(num2)),
									string.Format(<Module>.smethod_4<string>(-1595654485), Conversions.ToString(num2)),
									string.Format(<Module>.smethod_6<string>(1680780144), Conversions.ToString(num2)),
									string.Format(<Module>.smethod_4<string>(671179487), Conversions.ToString(num2))
								};
								string text = array3[this.LanguageIDNumber];
								Transaction transaction2 = transaction;
								OpenMode openMode = 0;
								SelectionFilter selectionFilter2 = selectionFilter;
								Point3d point3d = default(Point3d);
								dbobject = SecondarySubFunction_AutoCAD.Select_Entity(text, ref transaction2, openMode, selectionFilter2, ref point3d);
								BlockReference blockReference;
								if (dbobject == null)
								{
									blockReference = null;
								}
								else
								{
									blockReference = dbobject as BlockReference;
								}
								if (blockReference == null)
								{
									break;
								}
								if (blockReference.AttributeCollection.Count >= 1 && Operators.CompareString(SecondarySubFunction_AutoCAD.Get_Dynamic_Block_Effectivename(blockReference, transaction), this.DefaultPlotAreaBlockName, false) == 0)
								{
									if (!blockReference.IsWriteEnabled)
									{
										blockReference = (BlockReference)transaction.GetObject(blockReference.Id, 1);
									}
									int num3 = 1;
									string text2 = Strings.Format(num2, <Module>.smethod_2<string>(970379015));
									transaction2 = transaction;
									SecondarySubFunction_AutoCAD.Set_Attributes_V2(ref blockReference, num3, text2, ref transaction2);
									AttributeReference attributeReference = (AttributeReference)transaction.GetObject(blockReference.AttributeCollection[1], 1);
									attributeReference.Draw();
									num2 += 1.0;
								}
							}
							while (dbobject != null);
							transaction.Commit();
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0000FD04 File Offset: 0x0000DF04
		private void Button13_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0400019B RID: 411
		private const string Form_strProductName = "Layout Maker";

		// Token: 0x0400019C RID: 412
		private const string Form_strProductDesc = "Batch create viewports, layouts and separated drawings from rectangle print areas in Model space";

		// Token: 0x0400019D RID: 413
		private const string Form_strPublicKey = "BgIAAACkAABSU0ExAAQAAAEAAQBVIP2VwwXxIt0NtghADkcB1CHAA4HVMYEHDzIAN7wUms3AjfEVcpaVV82xmv4GF8zEKMaDHvzycdzQPdyaiqh4XieNGDGbMzmQzz1qv/OMutXHZBTAfv5GjhgvT1JwE/Bthu/ik4ZMnK8mSttyq1jfAXPAgc1UeLpPQI6wCyon6A==";

		// Token: 0x0400019E RID: 414
		private string Form_strAppCode;

		// Token: 0x0400019F RID: 415
		private const string AppID_byAutodesk = "6803854651655799473";

		// Token: 0x040001A0 RID: 416
		private int intMaxDrawingNo;

		// Token: 0x040001A1 RID: 417
		private int intMaxFrameNo;

		// Token: 0x040001A2 RID: 418
		private bool DisabledByLicenseType;

		// Token: 0x040001A3 RID: 419
		private string myLicenseTypeConst;

		// Token: 0x040001A4 RID: 420
		private int intFreeMode;

		// Token: 0x040001A5 RID: 421
		internal string current_Language;

		// Token: 0x040001A6 RID: 422
		internal string current_LanguageCode;

		// Token: 0x040001A7 RID: 423
		internal string current_MeasurementSystem;

		// Token: 0x040001A8 RID: 424
		internal List<string> LanguageCodeArray;

		// Token: 0x040001A9 RID: 425
		internal int LanguageIDNumber;

		// Token: 0x040001AA RID: 426
		internal bool Form_ExtendedStatus;

		// Token: 0x040001AB RID: 427
		private string strXML;

		// Token: 0x040001AC RID: 428
		private XmlDocument XMLDoc;

		// Token: 0x040001AD RID: 429
		private List<XmlNode> SheetNodeList;

		// Token: 0x040001AE RID: 430
		private Dictionary<string, XmlNode> SheetNodeDic;

		// Token: 0x040001AF RID: 431
		private string strAppXLCaption;

		// Token: 0x040001B0 RID: 432
		private string strHKLMKeyPath;

		// Token: 0x040001B1 RID: 433
		private List<Control> Form_Control_List;

		// Token: 0x040001B2 RID: 434
		private List<float> Form_Control_List_FontSize;

		// Token: 0x040001B3 RID: 435
		private List<ToolStripItem> Form_ToolStripItem_List;

		// Token: 0x040001B4 RID: 436
		private List<float> Form_ToolStripItem_List_FontSize;

		// Token: 0x040001B5 RID: 437
		private List<Control> Form_Container_List;

		// Token: 0x040001B6 RID: 438
		private string strSingleSheetCellA1Prefix;

		// Token: 0x040001B7 RID: 439
		private string Worksheetname;

		// Token: 0x040001B8 RID: 440
		private string Form_BaseCaption;

		// Token: 0x040001B9 RID: 441
		private string[] Form_BaseCaptionArray;

		// Token: 0x040001BA RID: 442
		private Dictionary<string, List<string>> PaperListDic;

		// Token: 0x040001BB RID: 443
		private Dictionary<string, Dictionary<string, MediaBounds>> AllPaperBoundListDic;

		// Token: 0x040001BC RID: 444
		private Dictionary<string, MediaBounds> SinglePaperBoundListDic;

		// Token: 0x040001BD RID: 445
		private Dictionary<string, PlotPaperUnit> newPrinterUnitDic;

		// Token: 0x040001BE RID: 446
		private List<string> DefaultPaperList;

		// Token: 0x040001BF RID: 447
		private const string strDefaultPrinter = "DWG To PDF.pc3";

		// Token: 0x040001C0 RID: 448
		private PlotPaperUnit PaperSizeUnit;

		// Token: 0x040001C1 RID: 449
		private List<string> currentSessionDeviceList;

		// Token: 0x040001C2 RID: 450
		private Dictionary<string, bool> currentSessionDevicePlotToFile;

		// Token: 0x040001C3 RID: 451
		private List<string> currentSessionCTB_PlotStyles;

		// Token: 0x040001C4 RID: 452
		private List<string> currentSessionCTB_PlotStyles_Shorten;

		// Token: 0x040001C5 RID: 453
		private List<string> currentSessionSTB_PlotStyles;

		// Token: 0x040001C6 RID: 454
		private List<string> currentSessionSTB_PlotStyles_Shorten;

		// Token: 0x040001C7 RID: 455
		private List<string> currentSessionAutoCADPDFDevice;

		// Token: 0x040001C8 RID: 456
		private Dictionary<string, PlotSettings> PageSetupDic;

		// Token: 0x040001C9 RID: 457
		private string PlotterOverrideName;

		// Token: 0x040001CA RID: 458
		private string PC3Folder;

		// Token: 0x040001CB RID: 459
		private object strAppVersion;

		// Token: 0x040001CC RID: 460
		private object Form_LicenseStatusCaption;

		// Token: 0x040001CD RID: 461
		private string Form_verifyResult;

		// Token: 0x040001CE RID: 462
		private string strVirtualMachine;

		// Token: 0x040001CF RID: 463
		private bool Form_Load_Finished;

		// Token: 0x040001D0 RID: 464
		private bool Form_Required_BlockName_Init;

		// Token: 0x040001D1 RID: 465
		private bool Form_Required_Layer_Init;

		// Token: 0x040001D2 RID: 466
		private bool Form_Required_TextStyle_Init;

		// Token: 0x040001D3 RID: 467
		private bool Load_intermediate_TempFile;

		// Token: 0x040001D4 RID: 468
		private NTCL_CAD00810.AdvancedOptions_Class AdvancedOptions;

		// Token: 0x040001D5 RID: 469
		private Plot_SecondarySubFunction.Plot_AdvancedOptions_Structure MPRAdvancedOptions;

		// Token: 0x040001D6 RID: 470
		private Plot_SecondarySubFunction.Plot_AdvancedOptions_Structure DefaultAdvancedOptions;

		// Token: 0x040001D7 RID: 471
		private const string AlternateFolder = "DATA";

		// Token: 0x040001D8 RID: 472
		private const string AlternateFolder2 = "SampleDrawings";

		// Token: 0x040001D9 RID: 473
		private string DefaultPlotAreaBlockName;

		// Token: 0x040001DA RID: 474
		private string NorthBlockDrawingName;

		// Token: 0x040001DB RID: 475
		private string PrintAreaDrawingName;

		// Token: 0x040001DC RID: 476
		private string PairedLayoutName;

		// Token: 0x040001DD RID: 477
		private string TemplateFullPath;

		// Token: 0x040001DE RID: 478
		private List<string> LayoutNameList;

		// Token: 0x040001DF RID: 479
		private string LayoutSourcePath;

		// Token: 0x040001E0 RID: 480
		private string strViewportLayer;

		// Token: 0x040001E1 RID: 481
		private string strLAFrameLayer;

		// Token: 0x040001E2 RID: 482
		private string strTitleBlockLayer;

		// Token: 0x040001E3 RID: 483
		private string strNorthBlockLayer;

		// Token: 0x040001E4 RID: 484
		private SortedDictionary<int, Point3d> ViewportCenterDic;

		// Token: 0x040001E5 RID: 485
		private SortedDictionary<int, Point3d> ViewportSizeScaleDic;

		// Token: 0x040001E6 RID: 486
		private SortedDictionary<int, SortedDictionary<int, Extents3d>> ViewportBoundDicDic;

		// Token: 0x040001E7 RID: 487
		private int LastMode;

		// Token: 0x0200004C RID: 76
		private class AdvancedOptions_Class
		{
			// Token: 0x060003C7 RID: 967 RVA: 0x000444A4 File Offset: 0x000426A4
			public AdvancedOptions_Class()
			{
				this.lastDWGReadFolder = "";
				this.lastConfigWriteFolder = "";
				this.lastConfigReadFolder = "";
				this.lastTemplateFile = "";
				this.lastOpenFiles = new List<string>();
			}

			// Token: 0x040001E8 RID: 488
			public string lastDWGReadFolder;

			// Token: 0x040001E9 RID: 489
			public string lastConfigWriteFolder;

			// Token: 0x040001EA RID: 490
			public string lastConfigReadFolder;

			// Token: 0x040001EB RID: 491
			public string lastTemplateFile;

			// Token: 0x040001EC RID: 492
			public List<string> lastOpenFiles;
		}
	}
}
