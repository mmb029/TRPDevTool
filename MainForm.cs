using System.Text;
using System.Timers;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System;

namespace TRPIntegriCheck
{
    using static Constants;
    using static Constants.SharedMemoryPublic;

    public partial class MainForm : Form
    {
        // Initialize pointers for shared memory
        private readonly IntPtr _recvSharedMemoryClass = CreateCSharedMemoryClass();
        private readonly IntPtr _sendSharedMemoryClass = CreateCSharedMemoryClass();

        // Core message object
        private CoreMessage _msg;

        // Buffer for sending data
        private byte[] sendBuf = new byte[Rows * Columns * 2];
        private int nRecveNumber = 0;

        // Data arrays and control variables
        private byte[] byteDataArray = new byte[Rows * Columns * sizeof(short)];
        private bool isThreadRunning = false;
        private bool isResultShowing = false;

        // Cancellation token for task management
        private CancellationTokenSource cancellationTokenSource;

        // Data lists and related variables
        private List<short> valuesList = new List<short>();
        private List<short> dvList = new List<short>();
        private List<int> touchList = new List<int>();
        private Queue<(short max, short min)> recentArrays = new Queue<(short max, short min)>();
        private int frame;
        private int frameCount = 0;
        private int showCount = 0;
        private int rate = 1;
        private bool isPlaying = false;
        private bool isDataSave = false;

        // Threshold variables
        private int threshold1;
        private int threshold2;
        private int threshold3;
        private int threshold1Color;
        private int threshold2Color;
        private int threshold3Color;
        private int physicalColor;
        private bool showPhysical;

        // Fullscreen mode variables
        private bool fillScreenMode;
        private Form fullScreenForm;
        private Rectangle screenSize;
        private DockStyle originalDockStyle;
        private Point originalLocation;
        private Size originalSize;
        private int originalColumnWidth;
        private int originalRowHeight;
        private int originalRowHeaderWidth;
        private Padding originalRowHeaderPadding;
        private Control originalParent;

        // Stopwatch and data-related variables
        private Stopwatch stopwatch = new Stopwatch();
        private static int _recvNumber = 0;
        private short[] dataArray = new short[Rows * Columns];
        private short[] dvArray = new short[Rows * Columns];
        private ushort _recvID;
        private double _signalNoise;

        // Touch-related variables
        private int generatedX;
        private int generatedY;
        private int xMajorOffset;
        private int yMajorOffset;
        private int xMinorOffset;
        private int yMinorOffset;
        private bool isMajor = true;
        private int fingerCount;
        private int[] fingerIDs = new int[10];
        private int[] physicalXs = new int[10];
        private int[] physicalYs = new int[10];
        private int[] logicXs = new int[10];
        private int[] logicYs = new int[10];
        private int[] majors = new int[10];
        private int[] fingerID;
        private int[] physicalX;
        private int[] physicalY;
        private int[] logicX;
        private int[] logicY;
        private int[] major;
        private uint[] touchcount = new uint[10];
        private System.Timers.Timer debounceTimer;
        private const int debounceInterval = 200; // Debounce interval (ms)
        private bool isDebouncing = false;
        private string csvFilePath;
        private Point[] beginPoint = new Point[10];
        private Point[] endPoint = new Point[10];
        Bitmap drawingSurface;
        Bitmap backgroundImage;
        private bool backgroundNeedsRedraw = true;
        private bool reverseY = true;

        // Coordinate buffer variables
        private List<string> coordinateBuffer = new List<string>();
        private readonly object bufferLock = new object();
        private readonly int bufferFlushInterval = 1000; // Buffer flush interval (ms)
        private readonly int maxBufferSize = 500;

        // Test mode-related variables
        private bool dataReady = false;
        Random random = new Random();
        private bool isTest = false;
        private Logger _logger = new Logger();

        public MainForm()
        {
            AllocConsole();

            // Initialize
            InitializeComponent();
            InitializeDataGridView(); // Initialize DataGridView
            InitializeDeafaultValues(); // Initialize default values

            debounceTimer = new System.Timers.Timer(debounceInterval);
            debounceTimer.Elapsed += OnDebounceTimerElapsed;
            debounceTimer.AutoReset = false;

            // Get screen size
            screenSize = Screen.PrimaryScreen.Bounds;
            this.DoubleBuffered = true;
            drawingSurface = new Bitmap(panelTrace.Width, panelTrace.Height);  // Create a new bitmap for drawing

            // Connect to shared memory
            int result = InitializeSharedMemory(_recvSharedMemoryClass, SHARED_MEMORY_SERVICE2APP_NAME);

            if (result > 0)
            {
                result = InitializeSharedMemory(_sendSharedMemoryClass, SHARED_MEMORY_APP2SERVICE_NAME);
            }

            if (result <= 0)
            {
                lblMessage.Text = $"Failed to initialize SharedMemory";
                return;
            }
            else
            {
                lblMessage.Text = $"Device is connected";
                lblTraceMessage.Text = "Device is connected";
            }

            // Configure settings
            SendMessage(SharedMemoryMsgId.RequestGetConfig, sendBuf);
            SetConfig();

            btnStartStop.Enabled = true;
            btnDisplay.Enabled = true;
        }

        #region Initialize Settings
        private void InitializeDataGridView()
        {
            dataGridViewMain.Rows.Clear();
            dataGridViewMain.Columns.Clear();

            dataGridViewMain.BorderStyle = BorderStyle.None;
            dataGridViewMain.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridViewMain.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewMain.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            dataGridViewMain.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMain.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewMain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridViewMain.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dataGridViewMain.RowHeadersVisible = true;
            dataGridViewMain.ColumnHeadersVisible = true;
            dataGridViewMain.AllowUserToAddRows = false;
            dataGridViewMain.ReadOnly = true;
            dataGridViewMain.AllowUserToResizeColumns = false;
            dataGridViewMain.AllowUserToResizeRows = false;


            dataGridViewMain.RowHeadersDefaultCellStyle.Padding = new Padding(2);
            dataGridViewMain.RowHeadersWidth = 45;

            int fixedColumnWidth = 40;
            int fixedRowHeight = 20;

            dataGridViewMain.DefaultCellStyle = new DataGridViewCellStyle
            {
                Padding = new Padding(0),
                Font = new Font(dataGridViewMain.Font.FontFamily, 7F, FontStyle.Regular),
                Alignment = DataGridViewContentAlignment.TopCenter,
                BackColor = Color.White,
                ForeColor = Color.Black,
                WrapMode = DataGridViewTriState.False,
            };

            for (int col = 0; col < Columns; col++)
            {
                var column = new DataGridViewTextBoxColumn();
                column.Name = "rx" + col;
                column.HeaderText = $"R{col}";
                column.Width = fixedColumnWidth;
                dataGridViewMain.Columns.Add(column);
            }

            for (int row = 0; row < Rows; row++)
            {
                int rowIndex = dataGridViewMain.Rows.Add();
                dataGridViewMain.Rows[rowIndex].HeaderCell.Value = $"T{row}";
                dataGridViewMain.Rows[rowIndex].Height = fixedRowHeight;
            }
        }

        private void InitializeDeafaultValues()
        {
            btnStartStop.Enabled = false;
            btnDisplay.Enabled = false;

            cmbTraceStyle.SelectedIndex = Properties.Settings.Default.cmbTraceStyle;
            txtXMajorOffset.Text = Properties.Settings.Default.txtXMajorOffset.ToString();
            txtYMajorOffset.Text = Properties.Settings.Default.txtYMajorOffset.ToString();
            txtXMinorOffset.Text = Properties.Settings.Default.txtXMinorOffset.ToString();
            txtYMinorOffset.Text = Properties.Settings.Default.txtYMinorOffset.ToString();
        }

        private void OnDebounceTimerElapsed(object sender, ElapsedEventArgs e)
        {
            isDebouncing = false;
        }

        private int InitializeSharedMemory(IntPtr sharedMemoryClass, string name)
        {
            int nRet = CallInit(sharedMemoryClass, 0, name, SHARED_MEMORY_SIZE);
            if (nRet <= 0)
            {
                throw new Exception($"CallInit {name} failed");
            }

            return nRet;
        }
        #endregion

        #region Raw Data Processing
        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (!isThreadRunning)
            {
                btnStartStop.BackgroundImage = Properties.Resources.stop;
                lblStartStop.Text = "Stop";
                SendMessage(SharedMemoryMsgId.BeginReceiveData, sendBuf);
                StartThread();
            }
            else
            {
                //SendMessage(SharedMemoryMsgId.EndReceiveData, sendBuf);
                StopThread();
            }
        }

        private void cmbDataType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetConfig();
        }

        private void SetConfig()
        {
            SharedMemoryMsgId messageId = SharedMemoryMsgId.RequestSetConfig;

            int nDataType;
            if (cmbDataType.SelectedIndex > 1) //rawdata + dv
                nDataType = 1 << cmbDataType.SelectedIndex + 1;
            else
                nDataType = 3;

            int nTouchType = 1 << (cmbTouchType.SelectedIndex + 6);
            int nConfig = nDataType + nTouchType;

            string strNewConfig = $"{{\r\n  \"ReportXYDataToSystemFlag\": 54,\r\n  \"ReportDataToAPPFlag\": {nConfig}\r\n}}";
            byte[] byteArray = Encoding.UTF8.GetBytes(strNewConfig);
            SendMessage(messageId, byteArray);
        }

        private void StartThread()
        {
            isThreadRunning = true;
            dataReady = false;
            cancellationTokenSource = new CancellationTokenSource();
            frame = 0;
            valuesList.Clear();
            dvList.Clear();
            touchList.Clear();

            stopwatch.Start();

            Task.Run(() => DataCollectionLoop(cancellationTokenSource.Token));
            //Task.Run(() => FlushBufferPeriodically(cancellationTokenSource.Token));
        }

        private async Task DataCollectionLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                int result = await ReadSharedMemoryAsync();
                if (result <= 0)
                {
                    StopThread();

                    BeginInvoke(new Action(() =>
                    {
                        lblMessage.Text = $"ReadSharedMemoryAsync Error";
                    }));

                    return;
                }

                if (!isResultShowing)
                {
                    if (isDataSave)
                    {
                        Invoke(new Action(() =>
                        {
                            DataToList();
                        }));
                    }

                    if (stopwatch.ElapsedMilliseconds >= 1000)
                    {
                        Invoke(new Action(() =>
                        {
                            lblFrameRate.Text = $"FPS：{frameCount}";
                            frameCount = 0;
                            stopwatch.Restart();
                        }));
                    }
                }
            }
        }

        private async Task<int> ReadSharedMemoryAsync()
        {
            try
            {
                int nRet = await Task.Run(() => CallRecv(_recvSharedMemoryClass, ref _msg));
                if (nRet > 0)
                {
                    //UpdateUI(() => listBoxInfo.Items.Clear());

                    frameCount++;
                    if (isDataSave)
                    {
                        frame++;
                    }

                    Interlocked.Increment(ref _recvNumber);

                    byte[] buffer = new byte[_msg.MsgLen];
                    Marshal.Copy(_msg.MsgBuf, buffer, 0, (int)_msg.MsgLen);

                    switch ((SharedMemoryMsgId)_msg.MsgID)
                    {
                        #region Invalid
                        case SharedMemoryMsgId.ResponseGetVersion:
                            {
                                string szVersion = Encoding.UTF8.GetString(buffer);
                                UpdateUI(() => lblMessage.Text = $"Version: {szVersion}");

                                break;
                            }

                        case SharedMemoryMsgId.ResponseGetOsEventMask:
                            {
                                bool bMaskOSEvent = BitConverter.ToBoolean(buffer, 0);
                                UpdateUI(() => lblMessage.Text = $"OSEventMask: {bMaskOSEvent}");

                                break;
                            }

                        case SharedMemoryMsgId.ResponseSetOsEventMask:
                            {
                                nRet = BitConverter.ToInt32(buffer, 0);
                                UpdateUI(() => lblMessage.Text = $"OSEventMask: {nRet}");

                                break;
                            }

                        case SharedMemoryMsgId.SendAllRawData:
                            {
                                //TRPDriverRawDataSync allRawData = WithPinnedBuffer(buffer, Marshal.PtrToStructure<TRPDriverRawDataSync>);
                                //Buffer.BlockCopy(allRawData.RawData, 0, dataArray, 0, allRawData.RawData.Length);

                                //_recvID = allRawData.RawDataID;
                                //frameCount++;

                                //_signalNoise = CalculateSNR(dataArray);

                                //UpdateUI(() => lblMessage.Text = $"OnReceiveSharedMemoryFunc: usRawDataID = {allRawData.RawDataID}");
                                break;
                            }

                        case SharedMemoryMsgId.SendXyData:
                            {
                                //SharedMemoryXyData xyData = WithPinnedBuffer(buffer, Marshal.PtrToStructure<SharedMemoryXyData>);

                                //UpdateUI(() => listBoxCoordinates.Items.Clear());

                                //var fingerData = xyData.XyData.ReportHidFingerData[0];
                                //fingerID = ((fingerData.FingerID & ~0x83) >> 2) - 1;
                                //touchX = fingerData.LogicX;
                                //touchY = fingerData.LogicY;

                                //if (fingerID >= 0)
                                //{
                                //    if (coordTest)
                                //    {
                                //        lock (bufferLock)
                                //        {
                                //            coordinateBuffer.Add($"{touchX},{touchY}");
                                //            if (coordinateBuffer.Count >= maxBufferSize)
                                //            {
                                //                _ = FlushBufferAsync(); // 在背景執行非同步批次寫入
                                //            }
                                //        }
                                //    }
                                //    else
                                //    {
                                //        UpdateUI(() => listBoxCoordinates.Items.Add($"FingerID: {fingerID} - X: {touchX}, Y: {touchY}"));
                                //    }
                                //}
                                break;
                            }
                        #endregion

                        case SharedMemoryMsgId.ResponseGetConfig:
                            {
                                string szConfig = Encoding.UTF8.GetString(buffer);
                                UpdateUI(() => lblMessage.Text = $"Config: {szConfig}", $"Config: {szConfig}");

                                break;
                            }

                        case SharedMemoryMsgId.ResponseSetConfig:
                            {
                                nRet = BitConverter.ToInt32(buffer, 0);
                                UpdateUI(() => lblMessage.Text = $"Config: {nRet}");

                                break;
                            }

                        case SharedMemoryMsgId.SendReportData:
                            {
                                SharedMemoryReportDataArray reportDataArray = WithPinnedBuffer(buffer, Marshal.PtrToStructure<SharedMemoryReportDataArray>);
                                uint nOffsetLength = reportDataArray.TotalLength;
                                unsafe
                                {
                                    fixed (byte* pBuffer = buffer)
                                    {
                                        byte* pCurrent = pBuffer;
                                        while (nOffsetLength > 0)
                                        {
                                            pCurrent += 8;
                                            SharedMemoryReportDataItem* pReportDataItem = (SharedMemoryReportDataItem*)pCurrent;
                                            byte* pdata = pCurrent;
                                            pdata += 8;

                                            switch ((ReportDataType)pReportDataItem->ItemType)
                                            {
                                                case ReportDataType.RawData:
                                                    {
                                                        TRPDriverRawDataSync* pRawDataSync = (TRPDriverRawDataSync*)pdata;
                                                        short* pShortData = (short*)pRawDataSync->RawData;
                                                        for (int i = 0; i < dataArray.Length; i++)
                                                        {
                                                            dataArray[i] = pShortData[i];
                                                        }

                                                        //Reverse2DArray(dataArray, Rows, Columns);

                                                        if (isDataSave)
                                                        {
                                                            valuesList.AddRange(dataArray);
                                                        }
                                                        break;
                                                    }

                                                case ReportDataType.DVData:
                                                case ReportDataType.Baseline:
                                                case ReportDataType.Noise:
                                                case ReportDataType.ADC:
                                                case ReportDataType.Avg:
                                                    {
                                                        short* pShortData = (short*)pdata;
                                                        for (int i = 0; i < dvArray.Length; i++)
                                                        {
                                                            dvArray[i] = pShortData[i];
                                                        }

                                                        if (isDataSave)
                                                        {
                                                            dvList.AddRange(dvArray);
                                                        }

                                                        //UpdateUI(() => lblMessage.Text = "ReportDataType.DVData");
                                                        break;
                                                    }

                                                case ReportDataType.TouchXY:
                                                    {
                                                        UpdateUI(() => listBoxCoordinates.Items.Clear());
                                                        SharedMemoryXyData* pXyData = (SharedMemoryXyData*)pdata;
                                                        fingerCount = pXyData->XyData.ReportFingerNumber;

                                                        for (int i = 0; i < fingerCount; i++)
                                                        {
                                                            HidFingerData* pFingerData = pXyData->XyData.GetFingerData(i);

                                                            int currentFingerID = ((pFingerData->FingerID & ~0x83) >> 2) - 1;
                                                            int currentPhysicalX = pFingerData->PhysicalX;
                                                            int currentPhysicalY = pFingerData->PhysicalY;
                                                            int currentLogicX = pFingerData->LogicX;
                                                            int currentLogicY = pFingerData->LogicY;
                                                            //int currentMajor = pFingerData->Major;

                                                            if (currentFingerID >= 0)
                                                            {
                                                                fingerIDs[i] = currentFingerID;
                                                                physicalXs[i] = currentPhysicalX;
                                                                physicalYs[i] = currentPhysicalY;
                                                                logicXs[i] = currentLogicX;
                                                                logicYs[i] = currentLogicY;
                                                                //majors[i] = currentMajor;

                                                                //if (coordTest)
                                                                //{
                                                                //    lock (bufferLock)
                                                                //    {
                                                                //        coordinateBuffer.Add($"{touchX},{touchY}");
                                                                //        if (coordinateBuffer.Count >= maxBufferSize)
                                                                //        {
                                                                //            _ = FlushBufferAsync(); // 在背景執行非同步批次寫入
                                                                //        }
                                                                //    }
                                                                //}
                                                                //else
                                                                {
                                                                    if (!fillScreenMode)
                                                                    {
                                                                        UpdateUI(() => listBoxCoordinates.Items.Add($"FingerID: {currentFingerID} - X: {currentLogicX}, Y: {currentLogicY}"));
                                                                    }
                                                                }
                                                            }
                                                        }

                                                        if (isDataSave)
                                                        {
                                                            touchList.Add(fingerCount);
                                                            for (int i = 0; i < 10; i++)
                                                            {
                                                                if (i < fingerCount)
                                                                {
                                                                    touchList.Add(fingerIDs[i]);
                                                                    touchList.Add(physicalXs[i]);
                                                                    touchList.Add(physicalYs[i]);
                                                                    touchList.Add(logicXs[i]);
                                                                    touchList.Add(logicYs[i]);
                                                                }
                                                                else
                                                                {
                                                                    touchList.Add(0);
                                                                    touchList.Add(0);
                                                                    touchList.Add(0);
                                                                    touchList.Add(0);
                                                                    touchList.Add(0);
                                                                }
                                                            }
                                                        }

                                                        //if (frameCount % 2 == 0)
                                                        DrawToBitmap();

                                                        break;
                                                    }

                                                case ReportDataType.FingerONNX:
                                                    {
                                                        UpdateUI(() => listBoxInfo.Items.Clear());
                                                        KrishanFingerOnnxResult* pFingerOnnxResult = (KrishanFingerOnnxResult*)pdata;

                                                        int touchNumber = pFingerOnnxResult->TouchNumber;
                                                        string fingerResultString = Encoding.UTF8.GetString(pFingerOnnxResult->FingerResult, 260).TrimEnd('\0');

                                                        string[] lines = fingerResultString.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                                                        UpdateUI(() => listBoxInfo.Items.Add($"({touchNumber})"));
                                                        UpdateUI(() =>
                                                        {
                                                            foreach (string line in lines)
                                                            {
                                                                listBoxInfo.Items.Add(line.Trim());
                                                            }
                                                        });

                                                        break;
                                                    }

                                                case ReportDataType.GestureONNX:
                                                    {
                                                        UpdateUI(() => listBoxInfo.Items.Clear());
                                                        KrishanGestureOnnxResult* pGestureOnnxResult = (KrishanGestureOnnxResult*)pdata;
                                                        int gestureResultIndex = pGestureOnnxResult->GestureResult;
                                                        string gestureResultText = Encoding.UTF8.GetString(pGestureOnnxResult->GestureResultText, 64).TrimEnd('\0');

                                                        UpdateUI(() => listBoxInfo.Items.Add($"{gestureResultText}"));

                                                        break;
                                                    }

                                                case ReportDataType.ActivePen:
                                                    {
                                                        break;
                                                    }

                                                case ReportDataType.TouchRecord:
                                                    {
                                                        TouchRecord* pTouchRecord = (TouchRecord*)pdata;
                                                        ushort pressure = pTouchRecord->Pressure;

                                                        Console.WriteLine($"Pressure: {pressure}");

                                                        break;
                                                    }

                                                default:
                                                    break;
                                            }

                                            pCurrent += pReportDataItem->DataLength;
                                            nOffsetLength -= 8;
                                            nOffsetLength -= pReportDataItem->DataLength;

                                        }
                                    }
                                }
                                break;
                            }

                        default:
                            UpdateUI(() => lblMessage.Text = $"OnReceiveSharedMemoryFunc: unknown msgid");

                            break;
                    }
                }
                return 1;
            }
            catch (Exception ex)
            {
                return 0;
            }

        }

        private T WithPinnedBuffer<T>(byte[] buffer, Func<IntPtr, T> action)
        {
            GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
            try
            {
                IntPtr bufPtr = handle.AddrOfPinnedObject();
                return action(bufPtr);
            }
            finally
            {
                handle.Free();
            }
        }

        private void UpdateUI(Action action, string logMessage = null)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() =>
                {
                    action();
                    if (logMessage != null)
                    {
                        _logger.Log(logMessage);
                    }
                }));
            }
            else
            {
                action();
                if (logMessage != null)
                {
                    _logger.Log(logMessage);
                }
            }
        }

        private void Reverse2DArray(short[] array, int rows, int columns)
        {
            for (int i = 0; i < rows / 2; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    int topIndex = i * columns + j;
                    int bottomIndex = (rows - i - 1) * columns + j;

                    short temp = array[topIndex];
                    array[topIndex] = array[bottomIndex];
                    array[bottomIndex] = temp;
                }
            }
        }

        private async Task FlushBufferPeriodically(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(bufferFlushInterval, token);
                await FlushBufferAsync();
            }
        }

        private async Task FlushBufferAsync()
        {
            List<string> bufferCopy;
            lock (bufferLock)
            {
                bufferCopy = new List<string>(coordinateBuffer);
                coordinateBuffer.Clear();
            }

            if (bufferCopy.Count > 0)
            {
                using (StreamWriter writer = new StreamWriter(csvFilePath, true))
                {
                    foreach (var line in bufferCopy)
                    {
                        await writer.WriteLineAsync(line);
                    }
                }
            }
        }

        private double CalculateSNR(short[] dataArray)
        {
            (short max, short min) = FindMaxAndMinValue(dataArray);
            if (recentArrays.Count == 100)
            {
                recentArrays.Dequeue();
            }
            recentArrays.Enqueue((max, min));

            double maxAverage = recentArrays.Average(x => x.max);
            double minAverage = recentArrays.Average(x => x.min);

            double signal = maxAverage + (maxAverage - minAverage);
            double noise = maxAverage;

            return 20 * Math.Log10(signal / noise);
        }

        private (short max, short min) FindMaxAndMinValue(short[] array)
        {
            if (array.Length != 3024)
                throw new ArgumentException("Data array must have a length of 3024");

            short max = array[0];
            short min = array[0];

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > max)
                {
                    max = array[i];
                }
                if (array[i] < min)
                {
                    min = array[i];
                }
            }

            return (max, min);
        }

        private void SendMessage(SharedMemoryMsgId messageId, byte[] buf)
        {
            int result = WithPinnedBuffer(buf, bufPtr => CallSend(_sendSharedMemoryClass, (uint)messageId, 0, bufPtr, (uint)buf.Length, 0));

            if (result > 0)
            {
                UpdateUI(() => lblMessage.Text = $"Data sent successfully for {messageId}", $"Data sent successfully for {messageId}");
            }
            else
            {
                UpdateUI(() => lblMessage.Text = $"Failed to send for {messageId}", $"Failed to send for {messageId}");
            }
        }

        #region Touch Display
        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (isResultShowing)
            {
                UpdateDataGridView();
            }
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            isResultShowing = !isResultShowing;

            showPhysical = Properties.Settings.Default.chkPhysical;
            physicalColor = Properties.Settings.Default.cmbPhysical;
            threshold1 = Properties.Settings.Default.txtThreshold1;
            threshold2 = Properties.Settings.Default.txtThreshold2;
            threshold3 = Properties.Settings.Default.txtThreshold3;
            threshold1Color = Properties.Settings.Default.cmbThreshold1;
            threshold2Color = Properties.Settings.Default.cmbThreshold2;
            threshold3Color = Properties.Settings.Default.cmbThreshold3;

            if (isResultShowing)
            {
                if (isTest)
                    rate = 10;
                else
                    rate = 50;

                btnDisplay.BackgroundImage = Properties.Resources.display_off;
                lblDisplay.Text = "Stop";

                showCount = 0;
                tmrRefreshData.Interval = (int)(1000.0 / rate);
                tmrRefreshData.Tick += Timer1_Tick;
                tmrRefreshData.Start();
            }
            else
            {
                tmrRefreshData.Stop();
                tmrRefreshData.Tick -= Timer1_Tick;

                frameCount = 0;
                btnDisplay.BackgroundImage = Properties.Resources.display;
                lblDisplay.Text = "Display";
            }
        }

        private void DataToList()
        {
            progressBarFrames.Maximum = frame;
            progressBarFrames.Value = frame;
            lblFrames.Text = $"Framenum：{frame}";
        }

        private void UpdateDataGridView()
        {
            Invoke(new MethodInvoker(delegate ()
            {
                if (isDataSave)
                {
                    //DataToList();
                }
                UpdateDataGridViewData();
                showCount++;
                if (stopwatch.ElapsedMilliseconds >= 1000)
                {
                    Invoke(new Action(() =>
                    {
                        lblSNR.Text = $"SNR：{_signalNoise}";
                        lblFrameRate.Text = $"FPS：{showCount}";
                        showCount = 0;
                        stopwatch.Restart();
                    }));
                }
            }));
        }

        private void UpdateDataGridViewData()
        {
            int row, col, revrow;

            for (row = 0; row < Rows; row++)
            {
                if(reverseY)
                {
                    revrow = Rows - row - 1;
                }
                else
                {
                    revrow = row;
                }

                for (col = 0; col < Columns; col++)
                {
                    if (cmbDataType.SelectedIndex == 0)
                        dataGridViewMain.Rows[revrow].Cells[col].Value = dataArray[row * RxNum + col];
                    else
                        dataGridViewMain.Rows[revrow].Cells[col].Value = dvArray[row * RxNum + col];
                }
            }
        }


        private void OutputDataGridViewData()
        {
            Color cellColor;
            int cellWidth = 30;
            int cellHeight = 20;
            int labelWidth = 40;
            int labelHeight = 20;
            Bitmap bitmap = new Bitmap(Columns * cellWidth + labelWidth, Rows * cellHeight + labelHeight);

            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.White);
                g.DrawString("TX\\RX", SystemFonts.DefaultFont, Brushes.Black, 0, 0);

                for (int col = 0; col < Columns; col++)
                {
                    string rxLabel = $"{col}";
                    g.DrawString(rxLabel, SystemFonts.DefaultFont, Brushes.Black, labelWidth + col * cellWidth, 0);
                }

                for (int row = 0; row < Rows; row++)
                {
                    string txLabel = $"{row}";
                    g.DrawString(txLabel, SystemFonts.DefaultFont, Brushes.Black, 0, labelHeight + row * cellHeight);
                }

                for (int row = 0; row < Rows; row++)
                {
                    for (int col = 0; col < Columns; col++)
                    {
                        int cellValue = dataArray[row * RxNum + col];

                        if (cellValue > threshold1)
                        {
                            cellColor = pointColors[threshold1Color];
                        }
                        else if (cellValue >= threshold3 && cellValue <= threshold1)
                        {
                            cellColor = pointColors[threshold2Color];
                        }
                        else
                        {
                            cellColor = pointColors[threshold3Color];
                        }

                        using (Brush brush = new SolidBrush(cellColor))
                        {
                            g.FillRectangle(brush, labelWidth + col * cellWidth, labelHeight + row * cellHeight, cellWidth, cellHeight);
                        }

                        if (chkShowData.Checked)
                        {
                            g.DrawString(cellValue.ToString(), SystemFonts.DefaultFont, Brushes.Black, labelWidth + col * cellWidth, labelHeight + row * cellHeight);
                        }
                    }
                }
            }

            SaveBitmapWithUniqueName(bitmap);
        }

        private void SaveBitmapWithUniqueName(Bitmap bitmap)
        {
            string currentDirectory = Directory.GetCurrentDirectory();
            string imagesDirectory = Path.Combine(currentDirectory, "Picture");
            Directory.CreateDirectory(imagesDirectory);

            string fileName = "DataGridViewOutput.png";
            string filePath = Path.Combine(imagesDirectory, fileName);
            int count = 1;

            while (File.Exists(filePath))
            {
                fileName = $"DataGridViewOutput_{count}.png";
                filePath = Path.Combine(imagesDirectory, fileName);
                count++;
            }

            bitmap.Save(filePath);
        }

        private void dataGridViewMain_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            double cellValue;

            if (e.Value != null && e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (showPhysical && !isThreadRunning)
                {
                    for (int i = 0; i < physicalX.Length; i++)
                    {
                        if (e.RowIndex == physicalY[i] && e.ColumnIndex == physicalX[i])
                        {
                            e.CellStyle.BackColor = pointColors[physicalColor];
                            break;
                        }
                    }
                }
                else
                {
                    if (double.TryParse(e.Value.ToString(), out cellValue))
                    {
                        /*
                        if (cellValue > threshold1)
                        {
                            e.CellStyle.BackColor = pointColors[threshold1Color];
                        }
                        else if (cellValue >= threshold3 && cellValue <= threshold1)
                        {
                            e.CellStyle.BackColor = pointColors[threshold2Color];
                        }
                        else if (cellValue < threshold3)
                        {
                            e.CellStyle.BackColor = pointColors[threshold3Color];
                        }
                        */

                        double maxValue = threshold1;
                        double minValue = -threshold3;

                        if (cellValue > maxValue) cellValue = maxValue;
                        if (cellValue < minValue) cellValue = minValue;

                        // 計算顏色漸變
                        int r = 255, g = 255, b = 255;
                        if (cellValue >= 0)
                        {
                            // 正數 -> r 固定為 255，g 和 b 遞減
                            g = b = 255 - (int)(255 * (double)cellValue / maxValue);
                        }
                        else
                        {
                            // 負數 -> b 固定為 255，r 和 g 遞減
                            r = g = 255 - (int)(255 * (double)-cellValue / -minValue);
                        }

                        e.CellStyle.BackColor = Color.FromArgb(r, g, b);


                        if (!chkShowData.Checked)
                            e.Value = "";
                    }
                }
            }
        }
        #endregion

        #region Stop and Close
        private void StopThread()
        {
            cancellationTokenSource.Cancel();
            stopwatch.Stop();
            isThreadRunning = false;
            dataReady = true;

            if (isPlaying)
            {
                StopPlay();
            }

            btnStartStop.BackgroundImage = Properties.Resources.start;
            lblStartStop.Text = "Start";
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Properties.Settings.Default.cmbTraceStyle = cmbTraceStyle.SelectedIndex;
            Properties.Settings.Default.txtXMajorOffset = int.Parse(txtXMajorOffset.Text);
            Properties.Settings.Default.txtYMajorOffset = int.Parse(txtYMajorOffset.Text);
            Properties.Settings.Default.txtXMinorOffset = int.Parse(txtXMinorOffset.Text);
            Properties.Settings.Default.txtYMinorOffset = int.Parse(txtYMinorOffset.Text);
            Properties.Settings.Default.Save();

            DisposeCSharedMemoryClass(_recvSharedMemoryClass);
            DisposeCSharedMemoryClass(_sendSharedMemoryClass);

            FreeConsole();
        }
        #endregion

        #region FullScreen Mode
        private void btnFullScreen_Click(object sender, EventArgs e)
        {
            generatedX = 0;
            generatedY = 0;
            if (int.TryParse(txtXMajorOffset.Text, out xMajorOffset) && int.TryParse(txtYMajorOffset.Text, out yMajorOffset) &&
                int.TryParse(txtXMinorOffset.Text, out xMinorOffset) && int.TryParse(txtYMinorOffset.Text, out yMinorOffset))
            {
                EnterFullScreenMode();
            }
        }

        private void EnterFullScreenMode()
        {
            if (fullScreenForm == null)
            {
                fullScreenForm = new Form();
                fullScreenForm.FormBorderStyle = FormBorderStyle.None;
                fullScreenForm.WindowState = FormWindowState.Maximized;

                fullScreenForm.KeyPreview = true;
                fullScreenForm.KeyDown += FullScreenForm_KeyDown;

                if (tabControl1.SelectedIndex == 0)
                {
                    originalDockStyle = dataGridViewMain.Dock;
                    originalLocation = dataGridViewMain.Location;
                    originalSize = dataGridViewMain.Size;
                    originalColumnWidth = dataGridViewMain.Columns[0].Width;
                    originalRowHeight = dataGridViewMain.Rows[0].Height;
                    originalRowHeaderWidth = dataGridViewMain.RowHeadersWidth;
                    originalRowHeaderPadding = dataGridViewMain.RowHeadersDefaultCellStyle.Padding;
                    originalParent = dataGridViewMain.Parent;

                    dataGridViewMain.ColumnHeadersVisible = false;
                    dataGridViewMain.RowHeadersVisible = false;

                    int cellWidth = screenSize.Width / Columns;
                    int cellHeight = screenSize.Height / Rows;
                    int remainingWidthPixels = screenSize.Width % Columns;
                    int remainingHeightPixels = screenSize.Height % Rows;

                    for (int col = 0; col < Columns; col++)
                    {
                        dataGridViewMain.Columns[col].Width = cellWidth;
                    }

                    for (int row = 0; row < Rows; row++)
                    {
                        dataGridViewMain.Rows[row].Height = cellHeight;
                    }

                    int midColPoint = Columns / 2;
                    for (int i = 0; i < remainingWidthPixels; i++)
                    {
                        int index = midColPoint + ((i % 2 == 0) ? i / 2 : -(i / 2) - 1);
                        dataGridViewMain.Columns[index].Width += 1;
                    }

                    int midRowPoint = Rows / 2;
                    for (int i = 0; i < remainingHeightPixels; i++)
                    {
                        int index = midRowPoint + ((i % 2 == 0) ? i / 2 : -(i / 2) - 1);
                        dataGridViewMain.Rows[index].Height += 1;
                    }

                    dataGridViewMain.Parent = fullScreenForm;
                    dataGridViewMain.Dock = DockStyle.Fill;
                }
                else
                {
                    originalDockStyle = panelTrace.Dock;
                    originalLocation = panelTrace.Location;
                    originalSize = panelTrace.Size;
                    originalParent = panelTrace.Parent;

                    panelTrace.SuspendLayout();
                    panelTrace.Parent = fullScreenForm;
                    panelTrace.Dock = DockStyle.Fill;
                    panelTrace.ResumeLayout();
                }

                csvFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "coordinates.csv");
                using (StreamWriter writer = new StreamWriter(csvFilePath, false))
                {
                    writer.WriteLine("X,Y");
                    writer.WriteLine($"{generatedX},{generatedY}");
                }
                fillScreenMode = true;

                fullScreenForm.ShowDialog();
            }
        }

        private void FullScreenForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (isDebouncing)
            {
                return;
            }

            isDebouncing = true;
            debounceTimer.Start();

            if (tabControl1.SelectedIndex == 1)
            {
                switch (e.KeyCode)
                {
                    case Keys.C:
                        ClearDrawing();
                        break;

                    case Keys.ControlKey:
                        ToggleMajorMinor();
                        break;

                    case Keys.Left:
                    case Keys.Right:
                    case Keys.Up:
                    case Keys.Down:
                        NextCoordinate(e.KeyCode);
                        break;
                }
            }

            if (e.KeyCode == Keys.Escape)
            {
                ExitFullScreenMode();
            }
        }

        private void ExitFullScreenMode()
        {
            if (fullScreenForm != null)
            {
                if (tabControl1.SelectedIndex == 0)
                {
                    dataGridViewMain.ColumnHeadersVisible = true;
                    dataGridViewMain.RowHeadersVisible = true;

                    foreach (DataGridViewColumn col in dataGridViewMain.Columns)
                    {
                        col.Width = originalColumnWidth;
                    }
                    foreach (DataGridViewRow row in dataGridViewMain.Rows)
                    {
                        row.Height = originalRowHeight;
                    }

                    dataGridViewMain.Dock = originalDockStyle;
                    dataGridViewMain.Parent = originalParent;
                    dataGridViewMain.Location = originalLocation;
                    dataGridViewMain.Size = originalSize;
                }
                else
                {
                    panelTrace.SuspendLayout();
                    panelTrace.Dock = originalDockStyle;
                    panelTrace.Parent = originalParent;
                    panelTrace.Location = originalLocation;
                    panelTrace.Size = originalSize;
                    panelTrace.ResumeLayout();
                }

                fullScreenForm.Close();
                fullScreenForm.Dispose();
                fullScreenForm = null;
            }

            fillScreenMode = false;
            isMajor = true;
        }
        #endregion

        #region Data Export
        private void btnSave_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                folderBrowserDialog.Description = "選擇儲存位置";
                folderBrowserDialog.SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    string folderPath = folderBrowserDialog.SelectedPath;

                    string filePath1 = Path.Combine(folderPath, "rawdata.csv");
                    string filePath2 = Path.Combine(folderPath, "dvdata.csv");
                    string filePath3 = Path.Combine(folderPath, "touchdata.csv");
                    string filePath4 = Path.Combine(folderPath, "coorddata.csv");

                    SaveDataToCsvFile(valuesList, filePath1);
                    SaveDataToCsvFile(dvList, filePath2);
                    SaveTouchDataToCsvFile(touchList, dvList, filePath3);
                    SaveCoordDataToCsvFile(touchList, filePath4);
                }
            }
        }

        private void SaveDataToCsvFile(List<short> datalist, string filePath)
        {
            int dataArrayLength = 3024;
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                int count = 0;

                if (datalist.Count == 0)
                    return;

                for (int i = 0; i < datalist.Count; i += dataArrayLength)
                {
                    for (int j = i; j < i + dataArrayLength && j < datalist.Count; j++)
                    {
                        sw.Write(datalist[j] + ",");
                        count++;

                        if (count % 72 == 0)
                        {
                            sw.WriteLine();
                        }
                    }

                    sw.WriteLine();
                }
            }
        }

        private void SaveTouchDataToCsvFile(List<int> touchDataList, List<short> dvDataList, string filePath)
        {
            int touchDataLength = 10;
            int frameNumber = 1;
            int dataArrayLength = 3024;

            using (StreamWriter sw = new StreamWriter(filePath))
            {
                int index = 0;

                if (touchDataList.Count == 0)
                    return;

                while (index < touchDataList.Count)
                {
                    int fingerCount = touchDataList[index++];

                    sw.WriteLine("===========");
                    sw.WriteLine($"Frame:{frameNumber++}");
                    sw.WriteLine($"touchNum:{fingerCount}");

                    for (int i = 0; i < touchDataLength; i++)
                    {
                        int fingerID = touchDataList[index++];
                        int physicalX = touchDataList[index++];
                        int physicalY = touchDataList[index++];
                        int logicX = touchDataList[index++];
                        int logicY = touchDataList[index++];

                        if (i < fingerCount)
                        {
                            sw.WriteLine($"FingerID:{fingerID}");
                            sw.WriteLine($"xCenter:{physicalX}, yCenter:{physicalY}, xLogic:{logicX}, yLogic:{logicY}");

                            int dvIndex = (frameNumber - 1) * dataArrayLength + physicalY * Columns + physicalX;
                            short dvValue = dvDataList[dvIndex];
                            sw.WriteLine($"DV:{dvValue}");
                        }
                    }
                    sw.WriteLine("===========");
                }
            }
        }

        private void SaveCoordDataToCsvFile(List<int> touchDataList, string filePath)
        {
            int touchDataLength = 10;

            using (StreamWriter sw = new StreamWriter(filePath))
            {
                int index = 0;
                sw.WriteLine($"X,Y");

                if (touchDataList.Count == 0)
                    return;

                while (index < touchDataList.Count)
                {
                    int fingerCount = touchDataList[index++];

                    for (int i = 0; i < touchDataLength; i++)
                    {
                        int fingerID = touchDataList[index++];
                        int physicalX = touchDataList[index++];
                        int physicalY = touchDataList[index++];
                        int logicX = touchDataList[index++];
                        int logicY = touchDataList[index++];

                        if (i < fingerCount)
                        {
                            sw.WriteLine($"{logicX},{logicY}");
                        }
                    }
                }
            }
        }

        private void SaveToCsvFile(List<short> list, string filePath)
        {
            int dataArrayLength = 3024;
            int touchDataLength = 10;
            int frameSize = dataArrayLength + 1 + 4 * touchDataLength;

            using (StreamWriter sw = new StreamWriter(filePath))
            {
                if (list.Count == 0)
                    return;

                for (int i = 0; i < list.Count; i += frameSize)
                {
                    int currentIndex = i;

                    for (int j = 0; j < dataArrayLength; j++)
                    {
                        sw.Write(list[currentIndex++] + ",");

                        if ((j + 1) % 72 == 0)
                        {
                            sw.WriteLine();
                        }
                    }

                    int fingerCount = list[currentIndex++];
                    sw.Write(fingerCount + ",");

                    for (int j = 0; j < touchDataLength; j++)
                    {
                        if (j < fingerCount)
                        {
                            sw.Write(list[currentIndex++] + ",");
                            sw.Write(list[currentIndex++] + ",");
                            sw.Write(list[currentIndex++] + ",");
                            sw.Write(list[currentIndex++] + ",");
                        }
                        else
                        {
                            currentIndex += 4;
                        }
                    }

                    sw.WriteLine();
                }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            DialogResult result = MessageBox.Show("請選擇要載入的資料類型：\n選擇 '是' 載入 RawData\n選擇 '否' 載入 DVData",
                                          "選擇資料類型",
                                          MessageBoxButtons.YesNoCancel,
                                          MessageBoxIcon.Question);

            if (result == DialogResult.Cancel)
            {
                MessageBox.Show("操作已取消。", "取消", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool loadRawData = (result == DialogResult.Yes);
            bool dataLoaded;
            string dataName;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string dataFilePath = openFileDialog.FileName;
                dataLoaded = loadRawData ? LoadRawOrDvDataFromCsv(dataFilePath, true) : LoadRawOrDvDataFromCsv(dataFilePath, false);
                dataName = loadRawData ? "RawData" : "DVData";

                if (dataLoaded)
                {
                    MessageBox.Show("請選擇 TouchData 文件。", "步驟 2", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string touchDataFilePath = openFileDialog.FileName;
                        LoadTouchDataFromCsv(touchDataFilePath);
                        dataReady = true;
                        SetProgressBarValue(1);
                    }
                    else
                    {
                        MessageBox.Show("未選擇 TouchData 文件", "取消", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show($"載入 {dataName} 資料失敗", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
            {
                MessageBox.Show($"未選擇文件", "取消", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadDataFromCsv(string filePath)
        {
            valuesList.Clear();
            dvList.Clear();
            touchList.Clear();

            int dataArrayLength = 3024;
            int touchDataLength = 10;
            int frameSize = dataArrayLength + 1 + 4 * touchDataLength;
            int framesCount = 0;
            int currentIndex = 0;
            frame = 0;

            using (StreamReader sr = new StreamReader(filePath))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    line = line.TrimEnd(',');
                    string[] values = line.Split(',');

                    foreach (var value in values)
                    {
                        if (short.TryParse(value, out short v))
                        {
                            valuesList.Add(v);
                            currentIndex++;
                        }

                        if (currentIndex == dataArrayLength)
                        {
                            if ((line = sr.ReadLine()) != null)
                            {
                                line = line.TrimEnd(',');
                                string[] touchValues = line.Split(',');

                                if (touchValues.Length > 0 && short.TryParse(touchValues[0], out short fingerCount))
                                {
                                    valuesList.Add(fingerCount);
                                }

                                for (int i = 0; i < touchDataLength; i++)
                                {
                                    if (i * 4 + 1 < touchValues.Length && short.TryParse(touchValues[i * 4 + 1], out short PhysicalX))
                                    {
                                        valuesList.Add(PhysicalX);
                                    }
                                    else
                                    {
                                        valuesList.Add(0);
                                    }

                                    if (i * 4 + 2 < touchValues.Length && short.TryParse(touchValues[i * 4 + 2], out short PhysicalY))
                                    {
                                        valuesList.Add(PhysicalY);
                                    }
                                    else
                                    {
                                        valuesList.Add(0);
                                    }

                                    if (i * 4 + 3 < touchValues.Length && short.TryParse(touchValues[i * 4 + 3], out short LogicX))
                                    {
                                        valuesList.Add(LogicX);
                                    }
                                    else
                                    {
                                        valuesList.Add(0);
                                    }

                                    if (i * 4 + 4 < touchValues.Length && short.TryParse(touchValues[i * 4 + 4], out short LogicY))
                                    {
                                        valuesList.Add(LogicY);
                                    }
                                    else
                                    {
                                        valuesList.Add(0);
                                    }
                                }

                                currentIndex = 0;
                                framesCount++;
                                frame++;
                            }
                        }
                    }
                }
            }

            progressBarFrames.Maximum = framesCount;
            progressBarFrames.Value = 1;
            lblFrames.Text = $"Framenum：{progressBarFrames.Value}";
            ExtractFrameData();
        }

        private bool LoadRawOrDvDataFromCsv(string filePath, bool isRawData)
        {
            try
            {
                valuesList.Clear();
                dvList.Clear();
                frame = 0;

                using (StreamReader sr = new StreamReader(filePath))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        line = line.TrimEnd(',');
                        string[] values = line.Split(',');

                        foreach (var value in values)
                        {
                            if (short.TryParse(value, out short v))
                            {
                                if (isRawData)
                                {
                                    valuesList.Add(v);
                                }
                                else
                                {
                                    dvList.Add(v);
                                }
                            }
                        }
                    }
                }

                if (isRawData)
                {
                    frame = valuesList.Count / 3024;
                }
                else
                {
                    frame = dvList.Count / 3024;
                }

                progressBarFrames.Maximum = frame;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private bool LoadTouchDataFromCsv(string filePath)
        {
            try
            {
                touchList.Clear();

                using (StreamReader sr = new StreamReader(filePath))
                {
                    string line;
                    int touchDataLength = 10;
                    int fingerCount = 0;
                    bool framestart = false;

                    while ((line = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line) || line.StartsWith("Frame:") || line.StartsWith("DV:"))
                            continue;

                        if (line.StartsWith("===========") && framestart == false)
                        {
                            framestart = true;
                            continue;
                        }

                        if (line.StartsWith("touchNum:"))
                        {
                            fingerCount = int.Parse(line.Split(':')[1].Trim());
                            touchList.Add(fingerCount);
                            continue;
                        }

                        if (line.StartsWith("FingerID:"))
                        {
                            int fingerID = int.Parse(line.Split(':')[1].Trim());
                            touchList.Add(fingerID);
                            continue;
                        }

                        if (line.StartsWith("xCenter:"))
                        {
                            string[] coords = line.Split(',');
                            int physicalX = int.Parse(coords[0].Split(':')[1].Trim());
                            int physicalY = int.Parse(coords[1].Split(':')[1].Trim());
                            int logicX = int.Parse(coords[2].Split(':')[1].Trim());
                            int logicY = int.Parse(coords[3].Split(':')[1].Trim());

                            touchList.Add(physicalX);
                            touchList.Add(physicalY);
                            touchList.Add(logicX);
                            touchList.Add(logicY);

                            continue;
                        }

                        if (line.StartsWith("===========") && framestart == true)
                        {
                            for (int i = fingerCount; i < touchDataLength; i++)
                            {
                                touchList.Add(0);
                                touchList.Add(0);
                                touchList.Add(0);
                                touchList.Add(0);
                                touchList.Add(0);
                            }
                            framestart = false;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion

        #region Progress Bar
        private void ExtractFrameData()
        {
            if (dataReady = false || progressBarFrames.Value < 1 || progressBarFrames.Value > progressBarFrames.Maximum)
                return;

            int frameIndex = progressBarFrames.Value - 1;
            int dataArrayLength = 3024;
            int touchDataLength = 10;

            if (tabControl1.SelectedTab == tabPage1)
            {
                for (int i = 0; i < dataArrayLength; i++)
                {
                    if (cmbDataType.SelectedIndex == 0)
                    {
                        dataArray[i] = valuesList[frameIndex * dataArrayLength + i];
                    }
                    else
                    {
                        dvArray[i] = dvList[frameIndex * dataArrayLength + i];
                    }
                }

                UpdateDataGridViewData();
            }
            else
            {
                int currentIndex = frameIndex * touchDataLength * 5 + frameIndex;
                int dataoutput;

                fingerCount = touchList[currentIndex++];

                if (fingerCount > 0)
                {
                    fingerID = new int[fingerCount];
                    physicalX = new int[fingerCount];
                    physicalY = new int[fingerCount];
                    logicX = new int[fingerCount];
                    logicY = new int[fingerCount];

                    for (int i = 0; i < fingerCount; i++)
                    {
                        dataoutput = touchList[currentIndex++];
                        fingerIDs[i] = dataoutput;

                        dataoutput = touchList[currentIndex++];
                        physicalXs[i] = dataoutput;

                        dataoutput = touchList[currentIndex++];
                        physicalYs[i] = dataoutput;

                        dataoutput = touchList[currentIndex++];
                        logicXs[i] = dataoutput;

                        dataoutput = touchList[currentIndex++];
                        logicYs[i] = dataoutput;

                        //int recfingerID = fingerID[i];
                        //int recPhysicalX = PhysicalXs[i];
                        //int recPhysicalY = PhysicalYs[i];
                        //int recLogicX = LogicXs[i];
                        //int recLogicY = LogicYs[i];

                        //fingerID[i] = recfingerID;
                        //physicalX[i] = recPhysicalX;
                        //physicalY[i] = recPhysicalX;
                        //logicX[i] = recLogicX;
                        //logicY[i] = recLogicY;
                    }
                }

                for (int i = fingerCount; i < touchDataLength; i++)
                {
                    fingerIDs[i] = 0;
                    physicalXs[i] = 0;
                    physicalYs[i] = 0;
                    logicXs[i] = 0;
                    logicYs[i] = 0;
                }

                DrawToBitmap();
            }
        }

        private void SetProgressBarValue(int value)
        {
            if (touchList.Count == 0)
                return;

            progressBarFrames.Value = value;
            lblFrames.Text = $"Framenum：{value}";
            ExtractFrameData();
        }

        private void progressBarFrames_MouseClick(object sender, MouseEventArgs e)
        {
            if (isThreadRunning || tabControl1.SelectedTab != tabPage1)
            {
                return;
            }
            int num = e.X * frame / progressBarFrames.Width;
            if (num == progressBarFrames.Value)
            {
                return;
            }
            if (num <= progressBarFrames.Minimum)
            {
                progressBarFrames.Value = 0;
            }
            else if (num > progressBarFrames.Maximum)
            {
                progressBarFrames.Value = progressBarFrames.Maximum;
            }
            else
            {
                progressBarFrames.Value = num;
                lblFrames.Text = $"Framenum：{num}";
                ExtractFrameData();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (isThreadRunning || tabControl1.SelectedTab != tabPage1)
            {
                return;
            }
            if (progressBarFrames.Value < progressBarFrames.Maximum)
            {
                SetProgressBarValue(progressBarFrames.Value + 1);
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (isThreadRunning || tabControl1.SelectedTab != tabPage1)
            {
                return;
            }
            if (progressBarFrames.Value > 1)
            {
                SetProgressBarValue(progressBarFrames.Value - 1);
            }
        }

        private void btnRewind_Click(object sender, EventArgs e)
        {
            if (progressBarFrames.Value > 1)
            {
                SetProgressBarValue(1);
            }
        }

        private void btnPlayPause_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabPage2 && touchList.Count == 0)
            {
                return;
            }

            if (progressBarFrames.Value < progressBarFrames.Maximum)
            {
                if (!isPlaying)
                {
                    tmrPlayFrames.Start();
                    btnPlayPause.BackgroundImage = Properties.Resources.pause;
                    isPlaying = true;
                }
                else
                {
                    StopPlay();
                }
            }
        }

        private void StopPlay()
        {
            tmrPlayFrames.Stop();
            btnPlayPause.BackgroundImage = Properties.Resources.play;
            isPlaying = false;
        }

        private void tmrPlayFrames_Tick(object sender, EventArgs e)
        {
            if (progressBarFrames.Value < progressBarFrames.Maximum)
            {
                SetProgressBarValue(progressBarFrames.Value + 1);
            }
            else
            {
                tmrPlayFrames.Stop();
                btnPlayPause.BackgroundImage = Properties.Resources.play;
                isPlaying = false;
            }
        }
        #endregion

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if (dataGridViewMain.Rows.Count > 0)
            {
                int totalRowHeight = dataGridViewMain.ColumnHeadersHeight;
                foreach (DataGridViewRow row in dataGridViewMain.Rows)
                {
                    totalRowHeight += row.Height;
                }

                int desiredRowHeight = (dataGridViewMain.ClientRectangle.Height - dataGridViewMain.ColumnHeadersHeight) / dataGridViewMain.Rows.Count;
                foreach (DataGridViewRow row in dataGridViewMain.Rows)
                {
                    row.Height = desiredRowHeight;
                }

                dataGridViewMain.RowHeadersDefaultCellStyle.Padding = new Padding(3);
                dataGridViewMain.RowHeadersWidth = 45;
            }
        }
        #endregion

        #region Drawing
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearDrawing();
        }

        private void ClearDrawing()
        {
            if (drawingSurface != null)
            {
                using (Graphics g = Graphics.FromImage(drawingSurface))
                {
                    g.Clear(Color.White);
                }

                panelTrace.Invalidate();
                backgroundNeedsRedraw = true;
                DrawToBitmap();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif";
                openFileDialog.Title = "選擇背景圖片";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    if (backgroundImage != null)
                    {
                        backgroundImage.Dispose();
                    }

                    backgroundImage = new Bitmap(openFileDialog.FileName);
                    backgroundNeedsRedraw = true;
                    DrawToBitmap();
                }
            }
        }

        private Point ScaleToScreen(int x, int y, int screenWidth, int screenHeight)
        {
            int scaledX = (x * screenWidth) / 3408;
            int scaledY = (y * screenHeight) / 1968;
            return new Point(scaledX, scaledY);
        }

        private void DrawToBitmap()
        {
            BeginInvoke(new MethodInvoker(delegate ()
            {
                if (drawingSurface.Width != panelTrace.Width || drawingSurface.Height != panelTrace.Height)
                {
                    drawingSurface = new Bitmap(panelTrace.Width, panelTrace.Height);
                    backgroundNeedsRedraw = true;
                }

                using (Graphics g = Graphics.FromImage(drawingSurface))
                {
                    g.SmoothingMode = SmoothingMode.HighQuality;

                    if (cmbTraceStyle.SelectedIndex == 0)
                    {
                        g.Clear(Color.White);

                        Font font = new Font("Arial", 12);
                        int height = screenSize.Height;

                        if (fullScreenForm != null)
                        {
                            // Draw the point
                            Point generatedCoord = ScaleToScreen(generatedX, generatedY, screenSize.Width, screenSize.Height);
                            using (Brush brush = new SolidBrush(Color.LimeGreen))
                            {
                                g.FillEllipse(brush, generatedCoord.X - 19, generatedCoord.Y - 19, 38, 38);
                            }

                            using (Pen pen = new Pen(Color.Black, 1))
                            {
                                g.DrawLine(pen, generatedCoord.X, generatedCoord.Y - 17, generatedCoord.X, generatedCoord.Y + 17);
                                g.DrawLine(pen, generatedCoord.X - 17, generatedCoord.Y, generatedCoord.X + 17, generatedCoord.Y);
                            }

                            string style;
                            if (isMajor)
                            {
                                style = "Major";
                            }
                            else
                            {
                                style = "Minor";
                            }

                            // Move Reference Point
                            string infoText = $"Use Left/Right/Up/Down to move the reference point";
                            PointF infoTextLocation = new PointF(100, height - 150);

                            string offsetText = $"Offset : {style} (Press Ctrl to toggle)";
                            PointF offsetTextLocation = new PointF(100, height - 125);

                            string coordText = $"Reference Coord : ({generatedX}, {generatedY})";
                            PointF coordTextLocation = new PointF(100, height - 100);
                            using (Brush textBrush = new SolidBrush(Color.Black))
                            {
                                g.DrawString(infoText, font, textBrush, infoTextLocation);
                                g.DrawString(offsetText, font, textBrush, offsetTextLocation);
                                g.DrawString(coordText, font, textBrush, coordTextLocation);
                            }
                        }

                        for (int i = 0; i < fingerCount; i++)
                        {
                            if (fingerIDs[i] >= 0)
                            {
                                Point touchPoint = ScaleToScreen(logicXs[i], logicYs[i], screenSize.Width, screenSize.Height);

                                using (Brush brush = new SolidBrush(Color.Red))
                                {
                                    g.FillEllipse(brush, touchPoint.X - 10, touchPoint.Y - 10, 20, 20);
                                }
                                //Console.WriteLine($"Brush: {sw.Elapsed.TotalMilliseconds} ms");

                                if (fullScreenForm != null)
                                {
                                    string touchText = $"Report Coord1 : ({logicXs[0]}, {logicYs[0]})";
                                    PointF touchLocation = new PointF(100, height - 75);
                                    using (Brush textBrush = new SolidBrush(Color.Black))
                                    {
                                        g.DrawString(touchText, font, textBrush, touchLocation);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        if (backgroundNeedsRedraw)
                        {
                            if (backgroundImage != null)
                            {
                                g.DrawImage(backgroundImage, 0, 0, panelTrace.Width, panelTrace.Height);
                            }
                            else
                            {
                                g.Clear(Color.White);
                            }

                            backgroundNeedsRedraw = false;
                        }

                        for (int i = 0; i < fingerCount; i++)
                        {
                            if (fingerIDs[i] >= 0)
                            {
                                Point touchPoint = ScaleToScreen(logicXs[i], logicYs[i], screenSize.Width, screenSize.Height);
                                int size = 3;

                                using (var pen = new Pen(traceColors[fingerIDs[i]], size))
                                {
                                    if (touchcount[fingerIDs[i]] == 0)
                                        beginPoint[fingerIDs[i]] = touchPoint;

                                    touchcount[fingerIDs[i]]++;
                                    endPoint[fingerIDs[i]] = touchPoint;

                                    g.DrawLine(pen, beginPoint[fingerIDs[i]], endPoint[fingerIDs[i]]);
                                }
                                beginPoint[fingerIDs[i]] = endPoint[fingerIDs[i]];
                            }
                        }

                        if (fingerCount == 0)
                        {
                            for (int i = 0; i < 10; i++)
                            {
                                touchcount[i] = 0;
                            }
                        }
                    }
                }

                panelTrace.Invalidate();
            }));
        }

        private void ToggleMajorMinor()
        {
            if (isMajor)
            {
                isMajor = false;
            }
            else
            {
                isMajor = true;
            }
        }

        private void NextCoordinate(Keys keyCode)
        {
            int xLimit = 3408;
            int yLimit = 1968;
            int xOffset;
            int yOffset;

            if (isMajor)
            {
                xOffset = xMajorOffset;
                yOffset = yMajorOffset;
            }
            else
            {
                xOffset = xMinorOffset;
                yOffset = yMinorOffset;
            }

            switch (keyCode)
            {
                case Keys.Left:
                    if (generatedX - xOffset >= 0)
                        generatedX -= xOffset;
                    break;

                case Keys.Right:
                    if (generatedX + xOffset <= xLimit)
                        generatedX += xOffset;
                    break;

                case Keys.Up:
                    if (generatedY - yOffset >= 0)
                        generatedY -= yOffset;
                    break;

                case Keys.Down:
                    if (generatedY + yOffset <= yLimit)
                        generatedY += yOffset;
                    break;
            }

            using (StreamWriter writer = new StreamWriter(csvFilePath, true))
            {
                writer.WriteLine();
                writer.WriteLine($"{generatedX},{generatedY}");
            }
        }

        private void panelTrace_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(drawingSurface, Point.Empty);
        }

        private void panelTrace_Resize(object sender, EventArgs e)
        {
            if (drawingSurface != null)
            {
                Bitmap newSurface = new Bitmap(panelTrace.Width, panelTrace.Height);

                using (Graphics g = Graphics.FromImage(newSurface))
                {
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.Clear(Color.White);
                    if (drawingSurface != null)
                    {
                        g.DrawImage(drawingSurface, 0, 0);
                    }
                }

                if (drawingSurface != null)
                {
                    drawingSurface.Dispose();
                }
                drawingSurface = newSurface;
                panelTrace.Invalidate();
            }
        }
        #endregion

        private void btnSetting_Click(object sender, EventArgs e)
        {
            int selectedTabIndex = 0;
            if (sender == btnSetting)
            {
                selectedTabIndex = 0;
            }
            else if (sender == btnTraceSetting)
            {
                selectedTabIndex = 1;
            }
            SettingsForm settingsForm = new SettingsForm(selectedTabIndex);
            settingsForm.ShowDialog();
        }

        private void chkSaveFrame_Click(object sender, EventArgs e)
        {
            isDataSave = !isDataSave;
        }

        private void dataGridViewMain_SelectionChanged(object sender, EventArgs e)
        {
            dataGridViewMain.ClearSelection();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabPage1)
            {
                tableLayoutPanel11.Parent = tableLayoutPanel2;
                btnNext.Enabled = true;
                btnPrevious.Enabled = true;
            }
            else
            {
                tableLayoutPanel11.Parent = tableLayoutPanel7;
                btnNext.Enabled = false;
                btnPrevious.Enabled = false;
            }
            SetProgressBarValue(1);
        }
    }

    #region Logger
    public class Logger
    {
        private static readonly object lockObj = new object();
        private string logFilePath;

        public Logger()
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            logFilePath = Path.Combine(desktopPath, "log.txt");
        }

        public void Log(string log, bool isPrepend = false)
        {
            string time = $"[{DateTime.Now:yyyy-MM-dd-HH-mm-ss}] ";
            log = time + log;

            lock (lockObj)
            {
                if (!File.Exists(logFilePath))
                {
                    File.WriteAllText(logFilePath, log + Environment.NewLine);
                    return;
                }

                if (isPrepend)
                {
                    var lines = File.ReadAllLines(logFilePath);
                    File.WriteAllText(logFilePath, log + Environment.NewLine + string.Join(Environment.NewLine, lines));
                }
                else
                {
                    File.AppendAllText(logFilePath, log + Environment.NewLine);
                }
            }
        }
    }
    #endregion
}
