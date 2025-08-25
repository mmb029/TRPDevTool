using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TRPIntegriCheck
{
    public sealed class SocketRawDataProvider : IRawDataProvider, IDisposable
    {
        /*────────── Socket 參數 ──────────*/
        private const string DEFAULT_HOST = "127.0.0.1";
        private const int PORT = 12345;
        private const int BUF = 1024 * 180;

        /*────────── share‑memory MsgID ──────────*/
        private const long MSG_REQUEST_GET_VERSION = 0;
        private const long MSG_RESPONSE_GET_VERSION = 1;
        private const long MSG_BEGIN_RECV_DATA = 22;
        private const long MSG_END_RECV_DATA = 23;
        private const long MSG_SEND_REPORTDATA = 24;

        /*────────── REPORT_DATA_TYPE ──────────*/
        private const int REPORT_DATA_TYPE_RAWDATA = 0x01;
        private const int REPORT_DATA_TYPE_DVDATA  = 0x02;

        /*────────── 欄位 ──────────*/
        private readonly byte[] _rx = new byte[BUF];     // 共用接收緩衝
        private int[] _latest = Array.Empty<int>();      // 576 筆最新資料

        private Socket? _sock;
        private NetworkStream? _ns;
        private CancellationTokenSource? _cts;
        private Task? _worker;
        private bool _manualStopping;
        private bool _receivingRaw;
        private string _host = DEFAULT_HOST;
        private int _seq = 0;                            // Sequence ID 1‑255

        /*────────── Events ──────────*/
        public event EventHandler<string>? VersionReceived;
        public event EventHandler<int[]>? RawDataReceived;
        public bool IsConnected => _sock?.Connected == true;

        /*────────── Public API ──────────*/
        public void Start(string host)
        {
            if (_cts != null) return;
            _host = host;
            _manualStopping = false;
            _cts = new CancellationTokenSource();
            _worker = Task.Run(() => LoopAsync(_cts.Token));
        }
        public void Start() => Start(_host);

        public void Stop()
        {
            if (_cts == null) return;

            if (IsConnected && _receivingRaw)
            {
                try { SendMsg(MSG_END_RECV_DATA); } catch { /* ignore */ }
            }

            _manualStopping = true;
            _cts.Cancel();
            try { _worker?.Wait(500); } catch { /* ignore */ }
            _cts.Dispose();
            _cts = null;

            _ns?.Dispose(); _ns = null;
            _sock?.Dispose(); _sock = null;
            _latest = Array.Empty<int>();
            NotifyDisconnected();
        }

        public int[] GetRawData(int length) =>
            _latest.Length == length ? _latest : Array.Empty<int>();

        public void Dispose() => Stop();

        /*────────── 背景收發 ──────────*/
        private async Task LoopAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    _sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    await _sock.ConnectAsync(_host, PORT, token).ConfigureAwait(false);
                    _ns = new NetworkStream(_sock, ownsSocket: true) { ReadTimeout = 1000 };
                    _receivingRaw = false;

                    SendMsg(MSG_REQUEST_GET_VERSION);

                    int offset = 0;
                    var buf = _rx;   // array reference─同步處理

                    while (!token.IsCancellationRequested && _sock.Connected)
                    {
                        int read = await _ns.ReadAsync(buf.AsMemory(offset), token).ConfigureAwait(false);
                        if (read <= 0) break;
                        offset += read;

                        /* 至少可取得 frame 長度 (4 bytes, BE) */
                        while (offset >= 4)
                        {
                            int frameLen = BinaryPrimitives.ReadInt32BigEndian(buf);
                            if (offset < frameLen) break;   // 尚未收齊

                            long cmdId = BinaryPrimitives.ReadInt64LittleEndian(buf.AsSpan(4));
                            long msgLen = BinaryPrimitives.ReadInt64LittleEndian(buf.AsSpan(4 + 56));
                            int payloadStart = 4 + 64;

                            switch (cmdId)
                            {
                                case MSG_RESPONSE_GET_VERSION:
                                    if (msgLen > 0)
                                    {
                                        string ver = Encoding.UTF8.GetString(buf, payloadStart, (int)msgLen);
                                        VersionReceived?.Invoke(this, ver);
                                        if (!_receivingRaw)
                                        {
                                            SendMsg(MSG_BEGIN_RECV_DATA);
                                            _receivingRaw = true;
                                        }
                                    }
                                    break;

                                case MSG_SEND_REPORTDATA:
                                    if (msgLen >= 8)
                                    {
                                        // 直接以 AsSpan 呼叫，不宣告 local ReadOnlySpan 變數 → 避開 CS9202
                                        TryParseReportData(buf.AsSpan(payloadStart, (int)msgLen));
                                    }
                                    break;
                            }

                            /* 移除 frame */
                            int remain = offset - frameLen;
                            if (remain > 0)
                                Buffer.BlockCopy(buf, frameLen, buf, 0, remain);
                            offset = remain;
                        }
                    }
                }
                catch
                {
                    // ignored – 斷線重試
                }
                finally
                {
                    _ns?.Dispose(); _ns = null;
                    _sock?.Dispose(); _sock = null;
                    _latest = Array.Empty<int>();

                    if (!_manualStopping)
                    {
                        NotifyDisconnected();
                        try { await Task.Delay(1000, token).ConfigureAwait(false); } catch { }
                    }
                }
            }
        }

        /*────────── ReportData 解析 ──────────*/
        private void TryParseReportData(ReadOnlySpan<byte> data)
        {
            if (!TryExtractRawData(data, out var vals)) return;
            _latest = vals;
            RawDataReceived?.Invoke(this, vals);
        }
        const int HEADER_SHORTS = 4;          // 需忽略的 short 數
        private static bool TryExtractRawData(ReadOnlySpan<byte> buf, out int[] data)
        {
            data = Array.Empty<int>();
            if (buf.Length < 8) return false;

            int dtype = BinaryPrimitives.ReadInt32LittleEndian(buf);
            int dsize = BinaryPrimitives.ReadInt32LittleEndian(buf.Slice(4));
            if (dsize < 0 || buf.Length < 8 + dsize) return false;

            var body = buf.Slice(8, dsize);

            if (dtype == REPORT_DATA_TYPE_RAWDATA || dtype == REPORT_DATA_TYPE_DVDATA)
            {

                if (dsize - (4 * 2) < 576 * 2) return false;
                int[] vals = new int[576];
                for (int i = 0; i < 576; i++)
                {
                    int idx = (i + HEADER_SHORTS) * 2;
                    vals[i] = body[idx] | (body[idx + 1] << 8);
                }
                data = vals;
                return true;
            }

            // 可能巢狀 – 向內遞迴
            return TryExtractRawData(body, out data);
        }

        /*────────── 傳送指令 (無 Payload) ──────────*/
        private void SendMsg(long cmdId)
        {
            if (_ns == null) return;

            Span<byte> hdr = stackalloc byte[4 + 8 * 8];
            BinaryPrimitives.WriteInt32BigEndian(hdr, hdr.Length);
            BinaryPrimitives.WriteInt64LittleEndian(hdr.Slice(4), cmdId);
            BinaryPrimitives.WriteInt64LittleEndian(hdr.Slice(12), NextSeq());
            _ns.Write(hdr);
            _ns.Flush();
        }

        private long NextSeq()
        {
            _seq = (_seq % 255) + 1;
            return _seq;
        }

        /*────────── 離線事件 ──────────*/
        private void NotifyDisconnected() => VersionReceived?.Invoke(this, string.Empty);
    }
}
