using System.Text;
using System.Timers;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System;
using ScottPlot;
using System.Net.Sockets;
using System.Net;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace TRPIntegriCheck
{
    using static Constants;
    using static Constants.SharedMemoryPublic;

    public partial class MainForm : Form
    {
        private bool fTestMode = false;

        // Initialize pointers for shared memory
        private IntPtr _recvSharedMemoryClass;
        private IntPtr _sendSharedMemoryClass;

        // Core message object
        private CoreMessage _msg;

        // Buffer for sending data
        private byte[] sendBuf = new byte[YNum * XNum * 2];
        private int nRecveNumber = 0;

        // Data arrays and control variables
        private byte[] byteDataArray = new byte[YNum * XNum * sizeof(short)];
        private bool _IsThreadRunning = false;
        private bool _IsResultShowing = false;

        // Cancellation token for task management
        private Task dataCollectionTask;
        private CancellationTokenSource dataCollectionTokenSource;
        private Task fpsMonitorTask;
        private CancellationTokenSource fpsMonitorTokenSource;

        // Data lists and related variables
        private List<short> valuesList = new List<short>();
        private List<short> dvList = new List<short>();
        private List<int> touchList = new List<int>();
        private Queue<(short max, short min)> recentArrays = new Queue<(short max, short min)>();
        private int frame;
        private int recvCount = 0;
        private int showCount = 0;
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
        //private Stopwatch stopwatch = new Stopwatch();
        private static int _recvNumber = 0;
        private int dataArrayLength = YNum * XNum;
        private short[] dataArray = new short[YNum * XNum];
        private short[] dvArray = new short[YNum * XNum];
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
        Bitmap dataBitmap;
        private bool backgroundNeedsRedraw = true;
        private bool reverseY = false;

        // Coordinate buffer variables
        private List<string> coordinateBuffer = new List<string>();
        private readonly object bufferLock = new object();
        private readonly int bufferFlushInterval = 1000; // Buffer flush interval (ms)
        private readonly int maxBufferSize = 500;

        private readonly Font dataFont = new Font("Arial", 6);
        // Test mode-related variables
        private bool dataReady = false;
        Random random = new Random();
        private Logger _logger = new Logger();

        private readonly object dataLock = new object();
        private volatile bool isRendering = false;

        private DateTime lastRenderTime = DateTime.MinValue;
        private System.Windows.Forms.Timer renderTimer;

        private List<short[]> allFrames = new List<short[]>();
        private CheckedListBox checkedListBox1;
        private TrackBar trackBarStart;
        private TrackBar trackBarEnd;

        private bool _IsConnect = false;
        private SocketRawDataProvider _tcpProvider;
        private string _host;
        private Bitmap? backgroundBitmap = null;

        public MainForm()
        {
            int result;

            //AllocConsole();

            // Initialize
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            InitializeDeafaultValues(); // Initialize default values

            dataBitmap = new Bitmap(panelData.Width, panelData.Height);

            this.Text = $"TRPIntegriCheck {AppVersion.Version} ({AppVersion.ReleaseDate})";
            this.KeyPreview = true;

            debounceTimer = new System.Timers.Timer(debounceInterval);
            debounceTimer.Elapsed += OnDebounceTimerElapsed;
            debounceTimer.AutoReset = false;

            // Get screen size
            screenSize = Screen.PrimaryScreen.Bounds;
            this.DoubleBuffered = true;
            drawingSurface = new Bitmap(panelTrace.Width, panelTrace.Height);  // Create a new bitmap for drawing
        }

        #region Initialize Settings        
        private void InitializeDeafaultValues()
        {
            btnStartStop.Enabled = false;
            btnDisplay.Enabled = false;

            cmbTraceStyle.SelectedIndex = Properties.Settings.Default.cmbTraceStyle;
            txtXMajorOffset.Text = Properties.Settings.Default.txtXMajorOffset.ToString();
            txtYMajorOffset.Text = Properties.Settings.Default.txtYMajorOffset.ToString();
            txtXMinorOffset.Text = Properties.Settings.Default.txtXMinorOffset.ToString();
            txtYMinorOffset.Text = Properties.Settings.Default.txtYMinorOffset.ToString();

            cmbDataType.SelectedIndex = 0;
            cmbTouchType.SelectedIndex = 0;

            string lastIP = Properties.Settings.Default.IpList?.Cast<string>().FirstOrDefault() ?? "";
            if (!string.IsNullOrEmpty(lastIP))
            {
                _host = lastIP;
            }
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

        private void PlotData(bool useRawData)
        {
            var plot = formsPlot1.Plot;
            plot.Clear();

            List<short> source = useRawData ? valuesList : dvList;
            int frameCount = frame;
            int pointPerFrame = YNum * XNum;

            if (source == null || source.Count == 0 || source.Count < frameCount * pointPerFrame)
                return;

            double[][] yValues = new double[pointPerFrame][];
            for (int i = 0; i < pointPerFrame; i++)
            {
                yValues[i] = new double[frameCount + 1];

                yValues[i][0] = double.NaN;

                for (int f = 0; f < frameCount; f++)
                {
                    yValues[i][f + 1] = source[f * pointPerFrame + i];
                }
            }

            double[] xs = Enumerable.Range(0, frameCount + 1).Select(x => (double)x).ToArray();

            for (int i = 0; i < pointPerFrame; i++)
            {
                plot.Add.Scatter(xs, yValues[i]);
            }

            plot.Title($"Sensor Curves ({(useRawData ? "RawData" : "DVData")})");
            plot.XLabel("Frame Index");
            plot.YLabel("Value");
            plot.Axes.SetLimitsX(0, frameCount);
            formsPlot1.Refresh();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (!_IsConnect)
            {
                int result;
                string selectedDevice = Properties.Settings.Default.SelectedDevice;
                string exeDir = AppDomain.CurrentDomain.BaseDirectory;
                string imagePath = Path.Combine(exeDir, "frame.png");



                if (fTestMode)
                {

                }
                else if (selectedDevice == "TCLVanGogh")
                {
                    _tcpProvider = new SocketRawDataProvider();

                    LoadBackgroundImage(imagePath);
                }
                else
                {
                    _recvSharedMemoryClass = CreateCSharedMemoryClass();
                    _sendSharedMemoryClass = CreateCSharedMemoryClass();

                    // Connect to shared memory
                    result = InitializeSharedMemory(_recvSharedMemoryClass, SHARED_MEMORY_SERVICE2APP_NAME);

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
                }

                btnStartStop.Enabled = true;
                btnDisplay.Enabled = true;
                _IsConnect = true;

                btnConnect.BackgroundImage = Properties.Resources.link_off;
                lblConnect.Text = "DisConnect";
            }
            else
            {
                _IsConnect = false;

                btnConnect.BackgroundImage = Properties.Resources.link;
                lblConnect.Text = "Connect";
            }
        }


        private void LoadBackgroundImage(string path)
        {
            if (File.Exists(path))
            {
                backgroundBitmap?.Dispose();
                backgroundBitmap = new Bitmap(path);
            }
        }


        #region Raw Data Processing
        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (!_IsThreadRunning)
            {
                btnStartStop.BackgroundImage = Properties.Resources.stop;
                lblStartStop.Text = "Stop (S)";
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
            if (_IsConnect)
            {
                SetConfig();
            }
        }

        private void SetConfig()
        {
            if (fTestMode)
            {

            }
            else
            {
                SharedMemoryMsgId messageId = SharedMemoryMsgId.RequestSetConfig;

                int nDataType;
                if (cmbDataType.SelectedIndex > 1) //rawdata + dv
                    nDataType = 1 << cmbDataType.SelectedIndex + 1;
                else
                    nDataType = 3;

                int nTouchType = 1 << (cmbTouchType.SelectedIndex + 6);
                int nConfig = nDataType + nTouchType;
                string strNewConfig;

                if (chkRawTest.Checked)
                    strNewConfig = $"{{\r\n  \"ReportXYDataToSystemFlag\": 0,\r\n  \"ReportDataToAPPFlag\": {nConfig}\r\n}}";
                else
                    strNewConfig = $"{{\r\n  \"ReportXYDataToSystemFlag\": 54,\r\n  \"ReportDataToAPPFlag\": {nConfig}\r\n}}";
                byte[] byteArray = Encoding.UTF8.GetBytes(strNewConfig);
                SendMessage(messageId, byteArray);
            }
        }

        //--------------------------------------------------
        //MainThread
        //--------------------------------------------------
        private void StartThread()
        {
            _IsThreadRunning = true;
            dataReady = false;

            frame = 0;
            valuesList.Clear();
            dvList.Clear();
            touchList.Clear();

            string selectedDevice = Properties.Settings.Default.SelectedDevice;

            if (selectedDevice == "TCLVanGogh")
            {
                if (IPAddress.TryParse(_host, out _))
                    _tcpProvider.Start(_host);

                _tcpProvider.RawDataReceived += TcpProvider_RawDataReceived;
            }
            else
            {
                dataCollectionTokenSource = new CancellationTokenSource();
                dataCollectionTask = Task.Run(() => DataCollectionLoop(dataCollectionTokenSource.Token));
            }

            fpsMonitorTokenSource = new CancellationTokenSource();
            fpsMonitorTask = Task.Run(() => FpsMonitorLoop(fpsMonitorTokenSource.Token));
        }

        private void TcpProvider_RawDataReceived(object? sender, int[] data)
        {
            if (InvokeRequired)
            {
                Invoke(() => TcpProvider_RawDataReceived(sender, data));
                return;
            }

            for (int i = 0; i < dataArray.Length && i < data.Length; i++)
            {
                dataArray[i] = (short)data[i];
            }

            //recvCount++;

            if (isDataSave)
            {
                valuesList.AddRange(data.Select(d => (short)d));
                frame++;
                Invoke(() => DataToList());
            }
        }

        private async Task FpsMonitorLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(1000, token);

                int currentRecv, currentShow;
                lock (dataLock)
                {
                    currentRecv = recvCount;
                    currentShow = showCount;
                    recvCount = 0;
                    showCount = 0;
                }

                Invoke(() =>
                {
                    lblFrameRate.Text = $"FPS:\n{currentRecv} / {currentShow}";
                });
            }
        }

        //--------------------------------------------------
        //DataCollection
        //--------------------------------------------------
        private async Task DataCollectionLoop(CancellationToken token)
        {
            int result;

            while (!token.IsCancellationRequested)
            {
                if (fTestMode)
                {
                    result = await TestModeData();
                }
                else
                {
                    result = await ReadSharedMemoryAsync();
                }

                if (result <= 0) continue;

                recvCount++;

                if (isDataSave)
                {
                    Invoke(() => DataToList());
                }
            }
        }


        private async Task<int> TestModeData()
        {
            await Task.Delay(1);
            if (dataReady)
            {
                dataReady = false;
                return 1;
            }

            // Simulate data generation
            for (int i = 0; i < dataArray.Length; i++)
            {
                dataArray[i] = (short)random.Next(-200, 200);
            }

            if (isDataSave)
            {
                valuesList.AddRange(dataArray);
                frame++;
            }

            dataReady = true;
            return 1;
        }
        private async Task<int> ReadSharedMemoryAsync()
        {
            try
            {
                int nRet = await Task.Run(() => CallRecv(_recvSharedMemoryClass, ref _msg));
                if (nRet > 0)
                {
                    if (isDataSave)
                    {
                        frame++;
                    }

                    Interlocked.Increment(ref _recvNumber);

                    byte[] buffer = new byte[_msg.MsgLen];
                    Marshal.Copy(_msg.MsgBuf, buffer, 0, (int)_msg.MsgLen);

                    switch ((SharedMemoryMsgId)_msg.MsgID)
                    {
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
                                                        short* pShortData = (short*)pRawDataSync->szWaCHMRawData;
                                                        for (int i = 0; i < dataArray.Length; i++)
                                                        {
                                                            dataArray[i] = pShortData[i];
                                                        }

                                                        //Reverse2DArray(dataArray, YNum, XNum);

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

                                                                if (!fillScreenMode)
                                                                {
                                                                    UpdateUI(() => listBoxCoordinates.Items.Add($"FingerID: {currentFingerID} - X: {currentLogicX}, Y: {currentLogicY}"));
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

                                                        //Console.WriteLine($"Pressure: {pressure}");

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
                    return 1;
                }
                return 0;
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
                    /*
                    if (logMessage != null)
                    {
                        _logger.Log(logMessage);
                    }
                    */
                }));
            }
            else
            {
                action();
                /*
                if (logMessage != null)
                {
                    _logger.Log(logMessage);
                }
                */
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

        private void SendMessage(SharedMemoryMsgId messageId, byte[] buf)
        {
            int result;
            string selectedDevice = Properties.Settings.Default.SelectedDevice;

            if (fTestMode)
                result = 1;
            else if (selectedDevice == "TCLVanGogh")
                result = 1;
            else
                result = WithPinnedBuffer(buf, bufPtr => CallSend(_sendSharedMemoryClass, (uint)messageId, 0, bufPtr, (uint)buf.Length, 0));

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
        private void btnDisplay_Click(object sender, EventArgs e)
        {
            _IsResultShowing = !_IsResultShowing;

            threshold1 = Properties.Settings.Default.txtThreshold1;
            threshold2 = Properties.Settings.Default.txtThreshold2;
            threshold3 = Properties.Settings.Default.txtThreshold3;
            threshold1Color = Properties.Settings.Default.cmbThreshold1;
            threshold2Color = Properties.Settings.Default.cmbThreshold2;
            threshold3Color = Properties.Settings.Default.cmbThreshold3;

            if (_IsResultShowing)
            {
                btnDisplay.BackgroundImage = Properties.Resources.display_off;
                lblDisplay.Text = "Stop(D)";

                if (renderTimer == null)
                {
                    renderTimer = new System.Windows.Forms.Timer();
                    renderTimer.Tick += (s, args) =>
                    {
                        if (!isRendering)
                        {
                            TryRenderLatest();
                        }
                    };
                }

                renderTimer.Interval = chkShowData.Checked ? 60 : 30;
                renderTimer.Start();
            }
            else
            {
                btnDisplay.BackgroundImage = Properties.Resources.display;
                lblDisplay.Text = "Display(D)";

                if (renderTimer != null)
                {
                    renderTimer.Stop();
                }
            }
        }

        private void TryRenderLatest()
        {
            isRendering = true;
            lastRenderTime = DateTime.Now;

            BeginInvoke(() =>
            {
                UpdateDataBitmap();
                isRendering = false;
                showCount++;
            });
        }

        private void DataToList()
        {
            progressBarFrames.Maximum = frame;
            progressBarFrames.Value = frame;
            lblFrames.Text = $"Framenum：{frame}";
        }

        private void UpdateDataBitmap()
        {
            if (dataBitmap == null || dataBitmap.Width != panelData.Width || dataBitmap.Height != panelData.Height)
            {
                dataBitmap?.Dispose();
                dataBitmap = new Bitmap(panelData.Width, panelData.Height);
            }
			
            float cellWidth;
            float cellHeight;
            /*float offsetX = 0f;
            float offsetY = 0f;
            string selectedDevice = Properties.Settings.Default.SelectedDevice;*/

            using (Graphics graphics = Graphics.FromImage(dataBitmap))
            {
                graphics.Clear(System.Drawing.Color.White);

                /*if (backgroundBitmap != null)
                {
                    float panelW = panelData.Width;
                    float panelH = panelData.Height;
                    float imgW = backgroundBitmap.Width;
                    float imgH = backgroundBitmap.Height;

                    float scale = Math.Min(panelW / imgW, panelH / imgH);

                    float drawW = imgW * scale;
                    float drawH = imgH * scale;

                    offsetX = (panelW - drawW) / 2;
                    offsetY = (panelH - drawH) / 2;

                    graphics.DrawImage(backgroundBitmap, offsetX, offsetY, drawW, drawH);
                }

                if (selectedDevice == "TCLVanGogh")
                {
                    cellHeight = (float)panelData.Height / YNum;
                    cellWidth = cellHeight + 1;
                }
                else*/
                {
                    cellWidth = (float)panelData.Width / XNum;
                    cellHeight = (float)panelData.Height / YNum;
                }

                StringFormat stringFormat = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                double maxValue = threshold1;
                double minValue = threshold3;

                for (int row = 0; row < YNum; row++)
                {
                    for (int col = 0; col < XNum; col++)
                    {
                        int index = row * XNum + col;
                        short value = (cmbDataType.SelectedIndex == 0) ? dataArray[index] : dvArray[index];
                        double centerValue = (maxValue + minValue) / 2;
                        double clampedValue = Math.Max(minValue, Math.Min(maxValue, value));

                        int r = 255, g = 255, b = 255;
                        if (clampedValue >= centerValue)
                        {
                            double ratio = (clampedValue - centerValue) / (maxValue - centerValue);
                            g = b = (int)(255 * (1 - ratio));
                        }
                        else
                        {
                            double ratio = (centerValue - clampedValue) / (centerValue - minValue);
                            r = g = (int)(255 * (1 - ratio));
                        }
                        /*
                        using (Brush brush = new SolidBrush(System.Drawing.Color.FromArgb(r, g, b)))
                        {
                            graphics.FillRectangle(brush, col * cellWidth, row * cellHeight, cellWidth, cellHeight);
                        }
                        
                        if (chkShowData.Checked)
                        {
                            RectangleF cellRect = new RectangleF(col * cellWidth, row * cellHeight, cellWidth, cellHeight);
                            graphics.DrawString(value.ToString(), dataFont, Brushes.Black, cellRect, stringFormat);
                        }*/

                        /*if (chkShowData.Checked)
                        {
                            RectangleF cellRect = new RectangleF(
                                col * cellWidth + offsetX, 
                                row * cellHeight + offsetY,
                                cellWidth,
                                cellHeight);

                            using (Brush textBrush = new SolidBrush(System.Drawing.Color.FromArgb(r, g, b)))
                            {
                                graphics.DrawString(value.ToString(), dataFont, textBrush, cellRect, stringFormat);
                            }
                        }*/
						using (Brush brush = new SolidBrush(System.Drawing.Color.FromArgb(r, g, b)))
                        {
                            graphics.FillRectangle(brush, col * cellWidth, row * cellHeight, cellWidth, cellHeight);
                        }
						
						if (chkShowData.Checked)
                        {
                            RectangleF cellRect = new RectangleF(col * cellWidth, row * cellHeight, cellWidth, cellHeight);
                            graphics.DrawString(value.ToString(), dataFont, Brushes.Black, cellRect, stringFormat);
                        }
                    }
                }
            }

            panelData.Invalidate();
        }
        #endregion

        #region Stop and Close
        private void StopThread()
        {
            string selectedDevice = Properties.Settings.Default.SelectedDevice;
            if (selectedDevice == "TCLVanGogh")
            {
                _tcpProvider.Stop();
            }
            else
            {
                dataCollectionTokenSource.Cancel();
            }
            _IsThreadRunning = false;
            dataReady = true;
            fpsMonitorTokenSource?.Cancel();
            fpsMonitorTask = null;

            if (isPlaying)
            {
                StopPlay();
            }

            btnStartStop.BackgroundImage = Properties.Resources.start;
            lblStartStop.Text = "Start (S)";
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Properties.Settings.Default.cmbTraceStyle = cmbTraceStyle.SelectedIndex;
            Properties.Settings.Default.txtXMajorOffset = int.Parse(txtXMajorOffset.Text);
            Properties.Settings.Default.txtYMajorOffset = int.Parse(txtYMajorOffset.Text);
            Properties.Settings.Default.txtXMinorOffset = int.Parse(txtXMinorOffset.Text);
            Properties.Settings.Default.txtYMinorOffset = int.Parse(txtYMinorOffset.Text);
            Properties.Settings.Default.Save();

            string selectedDevice = Properties.Settings.Default.SelectedDevice;

            if (fTestMode)
            {
            }
            else if (selectedDevice == "TCLVanGogh")
            {
                _tcpProvider?.Stop();
            }
            else
            {
                DisposeCSharedMemoryClass(_recvSharedMemoryClass);
                DisposeCSharedMemoryClass(_sendSharedMemoryClass);
            }

            //FreeConsole();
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
                fullScreenForm.TopMost = true;
                fullScreenForm.KeyPreview = true;
                fullScreenForm.KeyDown += FullScreenForm_KeyDown;

                if (tabControl1.SelectedIndex == 0)
                {
                    originalDockStyle = panelData.Dock;
                    originalLocation = panelData.Location;
                    originalSize = panelData.Size;
                    originalParent = panelData.Parent;

                    if (panelData.Parent != null)
                    {
                        panelData.Parent.Controls.Remove(panelData);
                    }

                    fullScreenForm.Controls.Add(panelData);
                    panelData.Dock = DockStyle.Fill;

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
            if (isDebouncing) return;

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

                    case Keys.D1:
                        cmbDataType.SelectedIndex = 0;
                        break;

                    case Keys.D2:
                        cmbDataType.SelectedIndex = 1;
                        break;
                }
            }
            else
            {
                switch (e.KeyCode)
                {
                    case Keys.D1:
                        cmbDataType.SelectedIndex = 0;
                        break;

                    case Keys.D2:
                        cmbDataType.SelectedIndex = 1;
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
                    panelData.Dock = originalDockStyle;
                    panelData.Parent = originalParent;
                    panelData.Location = originalLocation;
                    panelData.Size = originalSize;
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

                        if (count % XNum == 0)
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

                            int dvIndex = (frameNumber - 1) * dataArrayLength + physicalY * XNum + physicalX;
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

                /*if (dataLoaded)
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
                }*/

            }
            else
            {
                MessageBox.Show($"未選擇文件", "取消", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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
                    frame = valuesList.Count / dataArrayLength;
                }
                else
                {
                    frame = dvList.Count / dataArrayLength;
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
            int dataArrayLength = YNum * XNum;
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

                UpdateDataBitmap();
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
            //if (touchList.Count == 0) return;
            progressBarFrames.Value = value;
            lblFrames.Text = $"Framenum：{value}";
            ExtractFrameData();
        }

        private void progressBarFrames_MouseClick(object sender, MouseEventArgs e)
        {
            if (_IsThreadRunning || tabControl1.SelectedTab != tabPage1)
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
            if (_IsThreadRunning || tabControl1.SelectedTab != tabPage1)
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
            if (_IsThreadRunning || tabControl1.SelectedTab != tabPage1)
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
            if (tabControl1.SelectedTab == tabPage2 && touchList.Count == 0) return;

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
                    g.Clear(System.Drawing.Color.White);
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
            BeginInvoke((Delegate)(() =>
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
                        g.Clear(System.Drawing.Color.White);

                        Font font = new Font("Arial", 12);
                        int height = screenSize.Height;

                        if (fullScreenForm != null)
                        {
                            // Draw the point
                            Point generatedCoord = ScaleToScreen(generatedX, generatedY, screenSize.Width, screenSize.Height);
                            using (Brush brush = new SolidBrush(System.Drawing.Color.LimeGreen))
                            {
                                g.FillEllipse(brush, generatedCoord.X - 19, generatedCoord.Y - 19, 38, 38);
                            }

                            using (Pen pen = new Pen(System.Drawing.Color.Black, 1))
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
                            using (Brush textBrush = new SolidBrush(System.Drawing.Color.Black))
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

                                using (Brush brush = new SolidBrush(System.Drawing.Color.Red))
                                {
                                    g.FillEllipse(brush, touchPoint.X - 10, touchPoint.Y - 10, 20, 20);
                                }
                                //Console.WriteLine($"Brush: {sw.Elapsed.TotalMilliseconds} ms");

                                if (fullScreenForm != null)
                                {
                                    string touchText = $"Report Coord1 : ({logicXs[0]}, {logicYs[0]})";
                                    PointF touchLocation = new PointF(100, height - 75);
                                    using (Brush textBrush = new SolidBrush(System.Drawing.Color.Black))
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
                                g.Clear(System.Drawing.Color.White);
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
                    g.Clear(System.Drawing.Color.White);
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
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabPage3)
            {
                PlotData(cmbDataType.SelectedIndex == 0 ? true : false);
                return;
            }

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
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (isDebouncing) return;

            isDebouncing = true;
            debounceTimer.Start();

            switch (e.KeyCode)
            {
                case Keys.S:
                    btnStartStop_Click(btnStartStop, EventArgs.Empty);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.D:
                    btnDisplay_Click(btnDisplay, EventArgs.Empty);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.R:
                    chkSaveFrame.Checked = !chkSaveFrame.Checked;
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.F:
                    btnFullScreen_Click(btnFullScreen, EventArgs.Empty);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;
            }
        }

        private void chkSaveFrame_CheckedChanged(object sender, EventArgs e)
        {
            isDataSave = chkSaveFrame.Checked;
        }

        private void panelData_Paint(object sender, PaintEventArgs e)
        {
            if (dataBitmap != null)
            {
                e.Graphics.DrawImage(dataBitmap, Point.Empty);
            }
        }

        private void chkShowData_CheckedChanged(object sender, EventArgs e)
        {
            if (renderTimer != null)
            {
                renderTimer.Interval = chkShowData.Checked ? 60 : 30;
            }
        }
    }

    public static class AppVersion
    {
        public const string Version = "v1.0.1.00";
        public const string ReleaseDate = "2025-04-18";
    }

    #region Logger
    public class Logger
    {
        private static readonly object lockObj = new object();
        private string logFilePath;

        public Logger()
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            logFilePath = Path.Combine(desktopPath, "TRPlog.txt");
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
