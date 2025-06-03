using System.Runtime.InteropServices;

namespace TRPIntegriCheck
{
    public static class Constants
    {
        // 常量定義        
        public const int XNum = 16;
        public const int YNum = 36;
        /*
        public const int RxNum = 67;
        public const int TxNum = 43;
        public const int XNum = 67;
        public const int YNum = 43;*/

        // 顏色定義
        public static Color[] pointColors = {Color.White, Color.Red, Color.OrangeRed, Color.Orange, Color.Gold, Color.HotPink, Color.Purple,
            Color.GreenYellow, Color.Green, Color.DarkGreen, Color.Aqua, Color.Blue, Color.SteelBlue, Color.Brown, Color.Black };
        public static Color[] traceColors = {Color.Black, Color.Red, Color.Orange, Color.Gold, Color.HotPink, Color.Purple, Color.GreenYellow,
            Color.Green, Color.Aqua, Color.Blue, Color.SteelBlue, Color.Brown };

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool AllocConsole();

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool FreeConsole();

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern void GetSystemTimePreciseAsFileTime(out FILETIME lpSystemTimeAsFileTime);

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct FILETIME
        {
            public uint dwLowDateTime;
            public uint dwHighDateTime;

            public ulong ToUInt64()
            {
                return ((ulong)dwHighDateTime << 32) | dwLowDateTime;
            }
        }

        public static class SharedMemoryPublic
        {
            public const string SHARED_MEMORY_SERVICE2APP_NAME = "Global\\Serivce2AppMemoryQueue";
            public const string SHARED_MEMORY_APP2SERVICE_NAME = "Global\\APP2ServiceMemoryQueue";
            public const int SHARED_MEMORY_SIZE = 1024 * 1024;

            public enum SharedMemoryMsgId
            {
                RequestGetVersion = 0,
                ResponseGetVersion = 1,
                RequestGetOsEventMask = 2,
                ResponseGetOsEventMask = 3,
                RequestSetOsEventMask = 4,
                ResponseSetOsEventMask = 5,
                RequestGetConfig = 6,
                ResponseGetConfig = 7,
                RequestSetConfig = 8,
                ResponseSetConfig = 9,
                SendAllRawData = 10,
                SendDealRawData = 11,
                SendSigAvgData = 12,
                SendSigIirData = 13,
                SendBaselineData = 14,
                SendNioseData = 15,
                SendVariancesigAnalData = 16,
                SendSingleDeltaData = 17,
                SendDoubleDeltaData = 18,
                SendRecoveryData = 19,
                SendGestureData = 20,
                SendXyData = 21,
                BeginReceiveData = 22,
                EndReceiveData = 23,
                SendReportData = 24,
            }

            [StructLayout(LayoutKind.Sequential)]
            public struct CoreMessage
            {
                public const uint MSG_FROM_UDP = 1;
                public const uint MSG_FROM_TCP = 2;

                public uint MsgID;
                public uint SequenceID;
                public uint Result;
                public uint From;
                public uint Param1;
                public uint Param2;
                public uint MsgTime;
                public uint MsgLen;
                public IntPtr MsgBuf;
            }

            //[StructLayout(LayoutKind.Sequential, Pack = 1)]
            //public struct TRPDriverRawDataSync
            //{
            //    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 30)]
            //    public byte[] Header;

            //    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6048)]
            //    public byte[] RawData;

            //    public ushort RawDataCRC;
            //    public ushort RawDataID;
            //}

            [StructLayout(LayoutKind.Sequential, Pack = 1)]
            public unsafe struct TRPDriverRawDataSync
            {
                //public fixed byte Header[30];
                //public fixed byte RawData[6048];
                //public ushort RawDataCRC;
                //public ushort RawDataID;

                public byte ucReportID;
                public ushort usVendorID;
                public byte ucVersion;
                public ushort usScanTime;
                public fixed byte szFFU[55];
                public fixed byte szWaCHMRawData[72 * 46 * 2];
            }

            [StructLayout(LayoutKind.Sequential, Pack = 1)]
            public unsafe struct ReadReportHeader
            {
                public byte ReportId;                     // ucReportHdr_00_ReportID
                public ushort VendorId;                   // usReportHdr_01_VendorID
                public uint ScanTime;                     // ulReportHdr_03_ScanTime
                public uint TotalBytesInFrame;            // ulReportHdr_07_TotalBytesInFrame
                public ushort RootType;                   // usReportHdr_0B_RootType
                public byte RootVersion;                  // ucReportHdr_0D_RootVersion
                public uint TotalBytesInHeatmap;          // ulReportHdr_0E_TotalBytesInTouchHeatmapContainer
                public ushort ContainerType;              // usReportHdr_12_ContainerType
                public byte ContainerVersion;             // ucReportHdr_14_ContainerVersion
                public byte Reserved1;                    // ucReportHdr_15_Reserved
                public fixed byte Reserved2[4];           // ucReportHdr_16_Reserved[4]
                public uint TotalWordsInRunLength;        // ulReportHdr_1A_TotalWordsInRunLength
            }

            //[StructLayout(LayoutKind.Sequential, Pack = 1)]
            //public struct HidFingerData
            //{
            //    public byte FingerID;
            //    public byte Major;
            //    public byte Minor;
            //    public ushort LogicX;
            //    public ushort PhysicalX;
            //    public ushort LogicY;
            //    public ushort PhysicalY;
            //}

            //[StructLayout(LayoutKind.Sequential, Pack = 1)]
            //public struct HidXyData
            //{
            //    public byte ReportID;

            //    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
            //    public HidFingerData[] ReportHidFingerData;

            //    public uint ReportScanTime;
            //    public byte ReportFingerNumber;
            //}

            //[StructLayout(LayoutKind.Sequential, Pack = 1)]
            //public struct SharedMemoryXyData
            //{
            //    public HidXyData XyData;
            //    public ushort FrameID;
            //}

            [StructLayout(LayoutKind.Sequential, Pack = 1)]
            public unsafe struct HidFingerData
            {
                public byte FingerID;
                public byte Major;
                public byte Minor;
                public ushort LogicX;
                public ushort PhysicalX;
                public ushort LogicY;
                public ushort PhysicalY;
            }

            [StructLayout(LayoutKind.Sequential, Pack = 1)]
            public unsafe struct HidXyData
            {
                public byte ReportID;
                public fixed byte ReportHidFingerData[10 * 11];
                public uint ReportScanTime;
                public byte ReportFingerNumber;

                public HidFingerData* GetFingerData(int index)
                {
                    if (index < 0 || index >= 10)
                        throw new ArgumentOutOfRangeException(nameof(index));

                    fixed (byte* p = ReportHidFingerData)
                    {
                        return (HidFingerData*)(p + index * sizeof(HidFingerData));
                    }
                }
            }

            [StructLayout(LayoutKind.Sequential, Pack = 1)]
            public unsafe struct SharedMemoryXyData
            {
                public HidXyData XyData;
                public ushort FrameID;
            }


            [StructLayout(LayoutKind.Sequential, Pack = 1)]
            public struct SharedMemoryReportDataItem
            {
                public uint ItemType;
                public uint DataLength;
                public IntPtr DataBuf;
            }

            [StructLayout(LayoutKind.Sequential, Pack = 1)]
            public struct SharedMemoryReportDataArray
            {
                public uint TotalType;
                public uint TotalLength;
                public IntPtr ItemBuf;
            }

            [StructLayout(LayoutKind.Sequential, Pack = 1)]
            public unsafe struct KrishanFingerOnnxResult
            {
                public byte TouchNumber;
                public fixed byte FingerResult[260];
                public fixed byte ResultData[10];
            }

            [StructLayout(LayoutKind.Sequential, Pack = 1)]
            public unsafe struct KrishanGestureOnnxResult
            {
                public int GestureResult;
                public fixed byte GestureResultText[64];
                public fixed short ResultData[5];
            }

            [Flags]
            public enum ReportDataType
            {
                RawData = 0x01,         // 原始數據
                DVData = 0x02,          // DV數據
                Baseline = 0x04,        // 基線數據
                Noise = 0x08,           // 噪聲數據
                ADC = 0x10,             // ADC數據
                Avg = 0x20,             // 平均數據
                TouchXY = 0x40,         // 觸摸座標數據
                FingerONNX = 0x80,      // 手指ONNX數據
                GestureONNX = 0x100,    // 手勢ONNX數據
                ActivePen = 0x200,      // 主動筆數據
                TouchRecord = 0x400,    // 觸摸壓感數據
            }

            [StructLayout(LayoutKind.Sequential, Pack = 1)]
            public unsafe struct TouchRecord
            {
                public ushort Age;              //Age of touch in number of frames.
                public ushort X;                //X-axis position of touch.
                public ushort Y;                //Y-axis position of touch.
                public byte Z;                  //Z-axis intensity of touch.
                public byte MajorAxisLength;    //Touch area major axis length
                public byte MinorAxisLength;    //Touch area minor axis length.
                public sbyte Angle;             //Contact area major axis angle, w.r.t y-axis.
                public byte DebounceCount;      //Tracks touchdown/liftoff debounce progress.
                public byte Id;                 //Id of touch.
                public byte Type;               //Finger or Stylus touch.
                public byte XCenter;            //Touch zone central sensor X index for 5x5 centroid calculation.
                public byte YCenter;            //Touch zone central sensor Y index for 5x5 centroid calculation.
                public ushort Pressure;         //Pressure of the touch.
            }

            [DllImport("SharedMemoryDLL.dll")]
            public static extern IntPtr CreateCSharedMemoryClass();

            [DllImport("SharedMemoryDLL.dll")]
            public static extern void DisposeCSharedMemoryClass(IntPtr pSharedMemoryClass);

            [DllImport("SharedMemoryDLL.dll")]
            public static extern int CallInit(IntPtr pSharedMemoryClass, int bCreate, string szName, int dwQueueLen);

            [DllImport("SharedMemoryDLL.dll")]
            public static extern int CallSend(IntPtr pSharedMemoryClass, uint dwMsgID, uint dwSequenceID, IntPtr pBuf, uint dwLen, uint dwResult);

            [DllImport("SharedMemoryDLL.dll")]
            public static extern int CallRecv(IntPtr pSharedMemoryClass, ref CoreMessage msg);
        }
    }
}
