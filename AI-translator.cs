// AI-translator v3.6.54
// v3.6.54 PaddleOCR 下載修復：解壓改 .NET ZipArchive（原 Shell COM 對
// .part 副檔名不認 zip 回 E_FAIL），逐步 log 與中文步驟錯誤、重試。
// v3.6.53 PaddleOCR 升級：OCR 引擎可選 Windows 內建（預設）/PaddleOCR
// （PP-OCRv5 mobile+ONNX Runtime 下載至 ocr/，同 Piper 作法）；Muse.Root
// 等 WebView 程式框選 Ctrl+C 快速嘗試後直達截圖 OCR，跳過慢速失敗路徑。
// v3.6.53 Muse 框選強化：Muse.Root 專屬 profile（Ctrl+C 分段輪詢
// 250/450/700ms 三送、放開先截 OCR 圖、跳過無效 UIA 深搜/原生/
// WM_COPY 直達 OCR、OCR 放大至高 140px/對比拉伸/反白反轉加強）；
// 一般程式 UIA 間隔 80->40ms，失敗路徑總耗時壓縮，log 記 muse diag。
// Windows 浮動視窗 + 剪貼簿監控：複製純文字即自動雙向翻譯，滑鼠旁 Hint 顯示，
// 按 Esc 關閉 Hint 並把譯文放入剪貼簿（該次放入會被監控抑制，不會再次翻譯）。
// 中文 -> 原稿翻譯（英文）+ 原稿內文 + 二次翻譯（英文再翻回中文）+ 日文翻譯；外語 -> 繁體中文。
// 翻譯引擎可切換：MyMemory（預設、免 key）/ Gemini API（自填 API Key / model）/
// LibreTranslate（自架 endpoint）。譯文親切口語化、像日常對話（取代先前直譯規則），
// 意思準確不增刪資訊、不參考先前對話；MyMemory/LibreTranslate 為機器翻譯無法控制風格，
// 親切口語化效果以 Gemini 引擎最完整。
// 選 Gemini 但沒填 key 時不送出任何文字，只提示到設定區填寫或改用 MyMemory。
// 程式圖示使用 Muse 小圖示（musemoji），嵌入 exe 並用於視窗與系統匣。
// 目標：.NET Framework 4.x（Windows 10/11 內建），單檔 exe、免安裝、固定視窗大小、
// asInvoker 不要求管理員權限、未加殼未混淆。未經受信任憑證簽章，Windows 仍可能
// 跳 SmartScreen，目前採解除封鎖方式（見 README）。
// 設定原則：程式啟動第一步先讀取 INI（優先程式同目錄 AI-translator.ini，
// 不可寫入時退回 AppData），直接以 INI 值作為各設定預設並套用；INI 不存在
// 或缺鍵時用全開啟預設並建立/補齊 INI。設定介面沒有「儲存設定」按鈕：
// 任何設定一有變更就立即儲存到 INI 並立即生效，不需重啟。
// 舊 settings.json 首次自動遷移。
// Hint 顯示時間預設 5 秒（可調 1~10 秒），右上角 ✕ 左邊顯示剩餘倒數。Hint 本身
// 不搶焦點（NOACTIVATE）；滑鼠若在 Hint 範圍內，取消倒數與最長 10 秒上限，
// 倒數數字顯示完整設定秒數且不減少，Hint 不自動關閉，直到滑鼠離開 Hint 範圍。
// 離開後重新開始完整設定秒數倒數，之後即使滑鼠靜止、再點擊或切換視窗也持續減少、
// 不再重置秒數，到時自動關閉；再移入 Hint 再次取消，離開再重新完整倒數。
// 發音中、拖曳中、實際調整設定中、齒輪設定畫面為前景期間亦暫停倒數與上限；
// 暫停旗標每 tick 依實際狀態重新判定，殘留旗標自動清除。尚未進入 Hint 且滑鼠
// 在 Hint 外靜止時剩餘秒數不減少，但最長 10 秒上限照常計算。
// 喇叭朗讀語音引擎可選 Windows（預設）或 Piper 離線神經語音；Piper 語音包
// 下載至程式同目錄 voices/，不經 Windows 語音設定。
// 外語輸入呈現順序：中文譯文在前、原文在後（Hint 與主畫面一致）。
// 框選監控（預設開啟，可在設定區關閉）：全域滑鼠低階 hook（WH_MOUSE_LL）偵測
// 拖曳框選（位移 >8px）與雙擊選字。v3.6.48 起改以使用者提議流程為主：
// 框選放開當下立即備份原始剪貼簿全部格式 -> 模擬 Ctrl+C 複製框選文字
// 到剪貼簿 -> 讀取文字進行翻譯 -> 還原原始剪貼簿（strategy=ctrlc-first），
// 不先跑 UIA／原生控制項訊息／WM_COPY 拖延選取有效時機。Ctrl+C 優先
// 流程失敗後，才依序以 UIA TextPattern、原生控制項訊息（Scintilla/Edit/
// RichEdit/ComboBox/ListBox）、WM_COPY 備援，OCR 截圖辨識最後（截圖只在
// 記憶體處理不存檔）。Ctrl+C 與 WM_COPY 皆先備份剪貼簿全部格式、讀取後
// 立即還原並抑制自家監控誤觸，備份不完整則不執行，確保使用者最終剪貼簿
// 不變。背景：debug log 證實 Notepad++（Scintilla）UIA 不暴露選取，Muse
// 本體（WinUI/WebView）WM_COPY 不觸發複製，網頁框選又可能在 UIA 等待期間
// 失去選取，故把真正 Ctrl+C 提前到放開當下。五種讀法皆失敗才在狀態列提示；
// v3.6.49 修復（log：msedge drag px=141，ctrlc-first 兩次
// seqChanged=False、UIA len=0、WM_COPY 無、OCR
// NullReferenceException step=wait-result，五策略全失敗）：
// (1) Ctrl+C 送鍵改掃描碼 KEYEVENTF_SCANCODE（Ctrl 0x1D、C 0x2E），
// 送鍵前確認前景根視窗即框選程式（不搶焦點），log 記
// method=scancode 與前景標題/程序名；WH_MOUSE_LL 回呼一律
// CallNextHookEx 不攔截不吞事件，確保選取正常形成。
// (2) OCR WinRT 非同步等待防呆：operation/Status/GetResults
// 皆 null 檢查，diag 記 step/status/hr/lang/size，不再 NullReference。
// (3) 五策略皆讀不到（疑選取未形成）時 log 記錄並於狀態列提示
// 確認文字已反白選取再框選。
// v3.6.51 修復（log：成功案例 fg=msedge root=msedge ctrlc-first
// seqChanged=True len=9；失敗案例 root=msedge fg=Muse.Root
// ctrlc-first skipped fg-mismatch、OCR status=-2）：
// (1) 前景不一致不再跳過 Ctrl+C：先把框選按下點根視窗帶到前景
// （AttachThreadInput+SetForegroundWindow/BringWindowToTop），
// log 記錄帶前景結果，成功後照常送 Ctrl+C；送完不還原原前景
// （框選視窗本就該是前景），原前景程序名記入 log。
// (2) OCR status=-2：WinRT op 為 COM 物件，反射取不到
// Status/GetResults，改以 System.Runtime.WindowsRuntime
// WindowsRuntimeSystemExtensions.AsTask<OcrResult> 轉 Task 等待取結果。
// v3.6.52 框選 UIA 策略強化（借鑑 franklai-rise/InstantTranslate
// 之 Edge UIA 取詞作法概念，該專案 MIT License，Copyright (c) 2026
// Frank Lai；本版僅借鑑概念自行實作，未複製其程式碼）：
// (1) 選區節點多路徑：焦點元素先驗證屬框選視窗（同 PID 或根視窗
// 相同，PDF renderer 不同 PID 時以根視窗歸屬判定）才讀，避免讀錯
// 程式；祖先深度 12->32（Chromium PDF 文件節點常在深層）；密碼
// 欄位跳過；失效節點不中斷後續路徑。
// (2) Edge/PDF 可見文件優先搜尋：深搜改以 IsOffscreen=false
// TreeWalker + CacheRequest（只快取幾何/型別/密碼旗標，不快取
// 名稱與內文）有界遍歷（上限 256 節點），含框選點的 Document/
// TextPattern 節點優先、可見次之，離屏分支不展開，避免 PDF
// 數百離屏頁耗盡預算只試文件順序前段節點。
// (3) Edge 無障礙啟用恢復：msedge 框選且 UIA 讀不到時，以
// SPI_SETSCREENREADER 短脈衝（100ms，原本已開啟則不動、結束
// 還原原狀態）喚醒休眠的 renderer 無障礙樹後以全新節點重讀；
// 按視窗限頻（一般 15 秒內不重複、失敗恢復冷卻 250ms、最多
// 追蹤 64 視窗），捲動/縮放/渲染節點更換後仍可恢復。
// (4) 取詞逾時取消底層讀取：每次 UIA 嘗試在專屬背景執行緒
// （MTA + CoEnableCallCancellation）執行，逾時（800ms）以
// CoCancelCall 取消底層 COM 呼叫且不阻塞後續策略；同時最多
// 2 個實體讀取、同目標程序單飛，逾時不釋放名額（實體讀取
// 真正結束才釋放），壞掉的 provider 不會耗盡執行緒。
// (5) 失敗限頻/退避：同視窗深搜空結果 1 秒內不重複全樹遍歷
// （diag deep-throttled），避免連續框選反覆付出數百 ms。
// 五策略順序（Ctrl+C 優先->UIA->原生->WM_COPY->OCR）與 log
// 格式不變，log 只記長度/diag 不記內容。
// 錯誤 Log（v3.6.50）：程式（未處理例外/hook/熱鍵/剪貼簿/INI/覆蓋層/
// Hint 等）、翻譯（引擎請求失敗/429/404/金鑰/網路）、語音（Windows
// 語音/Piper 下載/執行/播放）發生任何錯誤時，一併寫入
// AI-translator-debug.log（時間＋類別 program/translation/voice/selection
// ＋錯誤訊息與必要診斷）；不記錄 API Key，翻譯/朗讀內容只記長度不記
// 全文。Log 輪替（>512KB 清除重寫）維持，寫入失敗不影響程式運作。
// 手動 Ctrl+C 仍走剪貼簿監控翻譯。前景判定放寬（v3.6.44）：框選後前景
// 變為其他程式（如 Muse.Root）不再略過，改以框選按下點視窗為準繼續
// 讀取（策略4 因按鍵送往前景視窗，前景非框選程式時不執行，避免複製錯程式）。
// 網址與路徑去除（v3.6.43 網址，v3.6.44 加路徑）：翻譯前先去除內文中的
// 網址（http/https/www./sandbox:// 等）與檔案路徑（Windows C:\...、
// UNC \\...、~/...、相對路徑 workspace/...、sandbox://... 等），
// 去除後修剪空白；若為空值不理會（不跳 Hint、不打 API），若有文字
// 內容就翻譯剩餘文字。框選與剪貼簿監控（及手動翻譯）皆適用；原文區
// 與 Hint 原稿保留原稿（含網址/路徑），翻譯只翻去除後的文字。
// Muse 等 Electron/WebView2 對話框選（v3.6.43）：轉譯子視窗
// （Chrome_RenderWidgetHostHWND）屬不同程序（renderer/WebView2 子程序），
// 候選視窗改以「根視窗子孫」判定而非同 PID，WM_COPY 才送得到轉譯視窗。
// 只偵測滑鼠拖曳、不側錄鍵盤內容。本程式視窗/Hint 內、監控暫停時不觸發。
// Hint 上緣邊框齒輪按鈕：點選開啟主程式「設定」頁簽並帶到前景，
// 開啟設定期間 Hint 暫停倒數與 10 秒上限，可邊看 Hint 邊改設定即時反映。
// Hint 可拖曳上緣邊框/標題留白區移動位置（避開齒輪/倒數/✕/喇叭/文字區），
// 拖曳中暫停倒數與 10 秒上限；拖曳後箭頭隱藏避免誤導，新 Hint 仍依游標定位。
// 所有開關型設定預設開啟（監控/框選/開啟時縮小/縮小到功能列/開機自動啟動）；
// 已有 INI 時以 INI 為準不覆蓋，僅無 INI/首次啟動用全開啟預設。
// Logo 畫面：程式開啟時顯示歡迎 Logo（隨機見面用語）、離開時顯示離別 Logo；
// 啟用/關閉監控時亦顯示 Logo，副標「翻譯監控已啟用/翻譯監控已關閉」（v3.6.27），
// 秒數同 Logo 設定；啟動時不另跳監控 Logo（開啟 Logo 優先，不疊加）。
// 每次程式啟動監控一律啟用（v3.6.38）：不論 INI 上次監控開關狀態，
// 讀完 INI 後強制啟用並寫回 INI；執行中手動關閉只影響本次執行。
// 開啟/縮小主畫面不顯示 Logo（v3.6.17 取消）。
// 翻譯錯誤（v3.6.29）：請求限制（429/額度）與其他錯誤（網路/404/金鑰等）
// 在 Hint 與主畫面翻譯區同步顯示中文原因與依引擎的解決方案，不丟英文/JSON 原始錯誤。
// Logo 顯示秒數預設 3 秒，設定區可調 1~10 秒存 INI，變更立即儲存生效；
// 執行中 Logo 非封鎖顯示（不搶焦點、點一下可關、重複觸發只更新同一張不疊加），
// 主畫面開啟/縮小流程不被卡住。名稱文字量測自動縮字不截斷。
// Logo 與主畫面抬頭（視窗標題列）顯示程式版本（v3.6.21），版本號以
// Assembly 版本為單一來源自動帶入（AppInfo.VersionText），不寫死。
// 系統匣（狀態列）小 icon 游標移上提示亦顯示版本與監控狀態（v3.6.34）：
// 「Ai-Translator vX.Y.Z（監控啟用/監控關閉）」，切換監控時同步更新。
// 「開啟時自動縮小到功能列」預設開啟，Logo 關閉後直接縮到系統匣、不出現主畫面，
// 監控照常運作，雙擊系統匣圖示開啟主畫面；關閉此設定則 Logo 後顯示主畫面。
// 監控游標標記（v3.6.37 改覆蓋層）：完全不碰系統游標，原本 Windows
// 游標（所有狀態含 I-beam）不改變、不重新繪製；啟用監控時以透明、
// 置頂、滑鼠穿透的 T 圈圈覆蓋層跟隨游標顯示在旁邊，關閉監控隱藏。
// 啟動首次以 SPI_SETCURSORS 重載一次，清除舊版替換游標殘留。
// // API Key 加密（v3.6.33）：Gemini/Libre API Key 以 Windows DPAPI
// （ProtectedData.CurrentUser）加密後 Base64 存 INI（GeminiApiKeyEnc/
// LibreApiKeyEnc），舊明文欄位讀到後自動加密遷移並清除明文；呼叫 API
// 帶入參數時才在記憶體解密，不寫回明文。DPAPI 綁同一 Windows 使用者
// 與電腦，換電腦/使用者需重新填 Key。Gemini model 設定改下拉選項
// （清單依 Google 官方 Gemini API Models 文件 2026-12-30 查證，僅列
// 適合文字翻譯的 generateContent 模型，預設 gemini-3.5-flash-lite）。
// 不限定使用程式（v3.6.41）：框選直接翻譯與剪貼簿監控在任何程式
// （瀏覽器、Office、記事本、PDF、Teams 等）都有效，無前景程式/視窗標題過濾；
// 只排除本程式主視窗/Hint 內的框選。
// 資安提醒：剪貼簿監控開啟時，複製或框選的純文字會自動送到所選翻譯引擎；
// 框選放開先備份原始剪貼簿、模擬 Ctrl+C 複製文字翻譯、再還原剪貼簿，
// 失敗才以 UIA／原生控制項訊息／WM_COPY／OCR 備援。公司敏感內容請先暫停
// 監控或確認公司政策。

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Speech.Synthesis;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Automation;
using System.Windows.Automation.Text;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("AI-translator")]
[assembly: AssemblyDescription("AI-translator：剪貼簿監控雙向翻譯工具，複製純文字即自動翻譯，滑鼠旁 Hint 顯示，按 Esc 把譯文放入剪貼簿。翻譯引擎 MyMemory / Gemini / LibreTranslate 可切換。")]
[assembly: AssemblyCompany("AI-translator")]
[assembly: AssemblyProduct("AI-translator")]
[assembly: AssemblyCopyright("AI-translator")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]
[assembly: AssemblyVersion("3.6.54.0")]
[assembly: AssemblyFileVersion("3.6.54.0")]
[assembly: AssemblyInformationalVersion("3.6.54")]

namespace AITranslator
{
    // ---------- 程式版本（單一來源：Assembly 版本） ----------
    // Logo 畫面與主畫面抬頭顯示版本皆由此帶入，避免寫死不一致。
    internal static class AppInfo
    {
        public static string VersionText
        {
            get
            {
                try
                {
                    Version v = Assembly.GetExecutingAssembly().GetName().Version;
                    if (v != null)
                        return "v" + v.Major + "." + v.Minor + "." + v.Build;
                }
                catch { }
                return "";
            }
        }

        public static string TitleText
        {
            get
            {
                string version = VersionText;
                return version.Length > 0 ? "Ai-Translator " + version : "Ai-Translator";
            }
        }
    }


    // ---------- 錯誤 Log（v3.6.50） ----------
    // 程式/翻譯/語音任何錯誤一併寫入 AI-translator-debug.log：
    // 時間 + [類別] + 錯誤訊息與必要診斷。不記錄 API Key（訊息中疑似
    // Key 一律遮罩），翻譯/朗讀內容只記長度不記全文（呼叫端負責）。
    // 輪替維持（>512KB 清除重寫）；寫入失敗（目錄不可寫等）退回
    // AppData，再失敗就放棄，絕不影響程式運作。
    internal static class AppLog
    {
        private static readonly object Gate = new object();
        private static string lastErrorKey = "";
        private static DateTime lastErrorUtc = DateTime.MinValue;

        public static void WriteRaw(string msg)
        {
            try
            {
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")
                    + " " + Sanitize(msg) + "\r\n";
                lock (Gate)
                {
                    if (!AppendTo(AppDomain.CurrentDomain.BaseDirectory, line))
                        AppendTo(Environment.GetFolderPath(
                            Environment.SpecialFolder.ApplicationData), line);
                }
            }
            catch { }
        }

        private static bool AppendTo(string dir, string line)
        {
            try
            {
                if (string.IsNullOrEmpty(dir)) return false;
                string path = System.IO.Path.Combine(dir, "AI-translator-debug.log");
                try
                {
                    if (System.IO.File.Exists(path)
                        && new System.IO.FileInfo(path).Length > 512 * 1024)
                        System.IO.File.Delete(path);
                }
                catch { }
                System.IO.File.AppendAllText(path, line, Encoding.UTF8);
                return true;
            }
            catch { return false; }
        }

        public static void Info(string message) { WriteRaw("INFO " + OneLine(message ?? "")); }

        // category: program / translation / voice / selection
        public static void Error(string category, string message)
        {
            Error(category, message, null);
        }

        public static void Error(string category, string message, Exception ex)
        {
            try
            {
                string msg = (message ?? "").Trim();
                string detail = "";
                if (ex != null)
                {
                    detail = " ex=" + ex.GetType().Name
                        + " hr=0x" + ex.HResult.ToString("X8")
                        + " exMsg=" + OneLine(ex.Message);
                    if (ex.InnerException != null)
                        detail += " inner=" + ex.InnerException.GetType().Name
                            + ": " + OneLine(ex.InnerException.Message);
                }
                string key = category + "|" + msg + "|" + detail;
                lock (Gate)
                {
                    // 同一錯誤 2 秒內重複觸發只記一次，避免洗版。
                    if (key == lastErrorKey
                        && (DateTime.UtcNow - lastErrorUtc).TotalSeconds < 2)
                        return;
                    lastErrorKey = key;
                    lastErrorUtc = DateTime.UtcNow;
                }
                WriteRaw("ERROR [" + (string.IsNullOrEmpty(category) ? "program" : category)
                    + "] " + OneLine(msg) + detail);
            }
            catch { }
        }

        private static string OneLine(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            string t = text.Replace("\r", " ").Replace("\n", " / ").Trim();
            if (t.Length > 600) t = t.Substring(0, 600) + "…(truncated len=" + text.Length + ")";
            return t;
        }

        // 遮罩疑似 API Key，避免任何路徑把 Key 寫進 log。
        private static string Sanitize(string msg)
        {
            if (string.IsNullOrEmpty(msg)) return "";
            try
            {
                string t = Regex.Replace(msg,
                    @"(?i)(api[_\- ]?key|key|token|authorization|bearer)(\s*[:=]\s*|\s+)[^\s,;]+",
                    "$1$2***");
                t = Regex.Replace(t, @"AIza[0-9A-Za-z_\-]{10,}", "***");
                t = Regex.Replace(t, @"(?i)([?&]key=)[^&\s]+", "$1***");
                return t;
            }
            catch { return msg; }
        }
    }

    // ---------- 設定檔（INI；舊 settings.json 首次自動遷移） ----------
    // API Key 加密（v3.6.33）：Windows DPAPI（ProtectedData.CurrentUser）
    // 加密後 Base64 存 INI；帶入 API 參數時才在記憶體解密。
    // DPAPI 綁同一 Windows 使用者與電腦，換電腦/使用者無法解密、需重新填 Key。
    internal static class SecretProtector
    {
        private static readonly byte[] Entropy =
            Encoding.UTF8.GetBytes("AI-translator.ApiKey.v1");

        public static string Encrypt(string plain)
        {
            string text = (plain ?? "").Trim();
            if (text.Length == 0) return "";
            try
            {
                byte[] cipher = ProtectedData.Protect(
                    Encoding.UTF8.GetBytes(text), Entropy, DataProtectionScope.CurrentUser);
                return Convert.ToBase64String(cipher);
            }
            catch { return ""; } // 加密失敗不回退明文，避免 Key 外露於 INI
        }

        public static string Decrypt(string encrypted, out bool failed)
        {
            failed = false;
            string text = (encrypted ?? "").Trim();
            if (text.Length == 0) return "";
            try
            {
                byte[] plain = ProtectedData.Unprotect(
                    Convert.FromBase64String(text), Entropy, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(plain);
            }
            catch { failed = true; return ""; }
        }
    }

    internal sealed class Settings
    {
        // 記憶體與 INI 皆只保存 DPAPI 加密後的值；明文僅在帶入 API 參數
        // 或填入設定畫面密碼框時短暫解密（v3.6.33）。
        public string GeminiApiKeyEnc = "";
        public string GeminiModel = "gemini-3.5-flash-lite";
        public bool AutoStart = true;               // 隨 Windows 開機自動啟用（所有開關預設開啟）
        public bool AutoMinimizeToTray = true;      // 自動縮小到功能列（系統匣，所有開關預設開啟）
        public bool StartMinimizedToTray = true;    // 開啟時自動縮小到功能列（預設開啟；Logo 後不出現主畫面）
        public int LogoDisplaySeconds = 3;          // Logo 顯示秒數（預設 3；可調 1~10，開啟/離開/監控狀態皆用此秒數）
        public bool MonitorClipboard = true;        // 剪貼簿監控（每次啟動一律啟用，v3.6.38）
        public bool SelectionAutoCopy = true;       // 框選直接翻譯（放開立即 Ctrl+C 備份還原優先，失敗才 UIA／原生訊息／WM_COPY／OCR 備援；INI 鍵名沿用舊版相容）
        public bool ShowCursorBadge = true;         // 顯示游標旁 T 圈圈覆蓋層（預設開啟，v3.6.47；關閉時覆蓋層完全不建立，可隔離驗證是否影響框選/UIA）
        public bool TopMost = true;
        public int HintDisplaySeconds = 5;          // Hint 顯示秒數（預設 5；可調 1~10）
        public int HintOpacityPercent = 95;         // Hint 背景不透明度 %（預設 95；50~100）
        // 語音模型選擇（空字串 = 自動依語言；格式 "System.Speech|語音名稱" 或 "SAPI|token Id"）
        public string VoiceZh = "";
        public string VoiceEn = "";
        public string VoiceJa = "";
        public string VoiceEngine = "Windows";     // 語音引擎：Windows（預設）/ Piper
        public string PiperVoiceZh = "zh_CN-huayan-medium";
        public string PiperVoiceEn = "en_US-amy-medium";
        public string PiperVoiceJa = "ja_JP-hi_fi_captain-medium";
        public string OcrEngine = "Windows";       // OCR 引擎：Windows（預設）/ PaddleOCR（v3.6.53，模型下載至 ocr/）
        public string Engine = "MyMemory";          // 翻譯引擎：MyMemory（預設免 key）/ Gemini / LibreTranslate
        public string LibreEndpoint = "https://libretranslate.com";
        public string LibreApiKeyEnc = "";
        public string Hotkey = "Ctrl+`";
        public string HotkeyTranslate = "Ctrl+Shift+T";
        public string HotkeyReply = "Ctrl+Shift+E";
        public string HotkeyTranslateKey = "T";
        public string HotkeyReplyKey = "E";
        public bool ApiKeyDecryptFailed;    // INI 加密 Key 無法解密（換電腦/使用者）時為 true，提示重新填寫

        public void SetGeminiApiKey(string plain)
        {
            GeminiApiKeyEnc = SecretProtector.Encrypt(plain);
            if (GeminiApiKeyEnc.Length > 0) ApiKeyDecryptFailed = false;
        }

        public string DecryptGeminiApiKey()
        {
            bool failed;
            string plain = SecretProtector.Decrypt(GeminiApiKeyEnc, out failed);
            if (failed) ApiKeyDecryptFailed = true;
            return plain;
        }

        public void SetLibreApiKey(string plain)
        {
            LibreApiKeyEnc = SecretProtector.Encrypt(plain);
            if (LibreApiKeyEnc.Length > 0) ApiKeyDecryptFailed = false;
        }

        public string DecryptLibreApiKey()
        {
            bool failed;
            string plain = SecretProtector.Decrypt(LibreApiKeyEnc, out failed);
            if (failed) ApiKeyDecryptFailed = true;
            return plain;
        }

        private static string iniFile;
        private static string iniLoadFile;
        private static bool iniUsingFallback;
        public static bool MigratedFromLegacyJson { get; private set; }
        public static string LastSaveError { get; private set; }

        public static string SettingsDir
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "TeamsHotkeyTranslator");
            }
        }

        // 舊版 JSON 路徑（僅供首次遷移讀取；之後以 INI 為準，不再寫 JSON）。
        public static string LegacySettingsFile
        {
            get { return Path.Combine(SettingsDir, "settings.json"); }
        }

        public static string PortableIniFile
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AI-translator.ini"); }
        }

        public static string FallbackIniFile
        {
            get { return Path.Combine(SettingsDir, "AI-translator.ini"); }
        }

        public static bool IniUsingFallback
        {
            get { ResolveIniFile(); return iniUsingFallback; }
        }

        public static string IniFile
        {
            get { ResolveIniFile(); return iniFile; }
        }

        private static void ResolveIniFile()
        {
            if (!string.IsNullOrEmpty(iniFile)) return;
            string portable = PortableIniFile;
            string fallback = FallbackIniFile;
            bool portableExists = false;
            bool fallbackExists = false;
            try { portableExists = File.Exists(portable); } catch { }
            try { fallbackExists = File.Exists(fallback); } catch { }

            if (portableExists && fallbackExists)
            {
                // 兩邊都有 INI（例如先前程式目錄唯讀而寫到 AppData）：
                // 以最後修改較新者為準，避免下次啟動讀回舊的可攜 INI。
                DateTime portableTime = DateTime.MinValue;
                DateTime fallbackTime = DateTime.MinValue;
                try { portableTime = File.GetLastWriteTimeUtc(portable); } catch { }
                try { fallbackTime = File.GetLastWriteTimeUtc(fallback); } catch { }
                if (fallbackTime > portableTime)
                {
                    iniFile = fallback;
                    iniLoadFile = fallback;
                    iniUsingFallback = true;
                }
                else
                {
                    iniFile = portable;
                    iniLoadFile = portable;
                    iniUsingFallback = false;
                }
                return;
            }
            if (portableExists)
            {
                iniFile = portable;
                iniLoadFile = portable;
                iniUsingFallback = false;
                return;
            }
            if (fallbackExists)
            {
                // 只有 AppData INI：先讀它保留設定；程式目錄可寫入時，
                // Load 後會寫回同目錄 AI-translator.ini，之後以可攜 INI 為準。
                iniLoadFile = fallback;
                if (IsDirectoryWritable(Path.GetDirectoryName(portable)))
                {
                    iniFile = portable;
                    iniUsingFallback = false;
                }
                else
                {
                    iniFile = fallback;
                    iniUsingFallback = true;
                }
                return;
            }
            // 尚無 INI：優先程式同目錄；目錄不可寫入才退回 AppData。
            iniLoadFile = null;
            if (IsDirectoryWritable(Path.GetDirectoryName(portable)))
            {
                iniFile = portable;
                iniUsingFallback = false;
            }
            else
            {
                iniFile = fallback;
                iniUsingFallback = true;
            }
        }

        private static bool IsDirectoryWritable(string directory)
        {
            string probe = null;
            try
            {
                if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory)) return false;
                probe = Path.Combine(directory,
                    ".AI-translator-write-test-" + Guid.NewGuid().ToString("N") + ".tmp");
                using (FileStream stream = new FileStream(probe, FileMode.CreateNew,
                    FileAccess.Write, FileShare.None))
                {
                    stream.WriteByte(0);
                }
                File.Delete(probe);
                return true;
            }
            catch
            {
                try { if (probe != null && File.Exists(probe)) File.Delete(probe); } catch { }
                return false;
            }
        }

        private static string GetString(Dictionary<string, object> dict, string key)
        {
            object value;
            if (dict != null && dict.TryGetValue(key, out value) && value != null)
                return value.ToString();
            return null;
        }

        private static bool? GetBool(Dictionary<string, object> dict, string key)
        {
            object value;
            if (dict != null && dict.TryGetValue(key, out value) && value != null)
            {
                if (value is bool) return (bool)value;
                bool parsed;
                if (bool.TryParse(value.ToString(), out parsed)) return parsed;
            }
            return null;
        }

        private static int? GetInt(Dictionary<string, object> dict, string key)
        {
            object value;
            if (dict != null && dict.TryGetValue(key, out value) && value != null)
            {
                try { return Convert.ToInt32(value, CultureInfo.InvariantCulture); }
                catch
                {
                    int parsed;
                    if (int.TryParse(value.ToString(), NumberStyles.Integer,
                        CultureInfo.InvariantCulture, out parsed)) return parsed;
                }
            }
            return null;
        }

        public static int NormalizeHintDisplaySeconds(int seconds)
        {
            // 新規則：預設 5 秒、可調 1~10 秒、Hint 最長顯示 10 秒。
            // 舊設定 0（不自動關閉）或負數一律視為 10；超過 10 夾限為 10。
            if (seconds <= 0) return 10;
            if (seconds > 10) return 10;
            return seconds;
        }

        public static int NormalizeLogoDisplaySeconds(int seconds)
        {
            // Logo 顯示秒數預設 3 秒、可調 1~10 秒；超出範圍夾限。
            if (seconds < 1) return 1;
            if (seconds > 10) return 10;
            return seconds;
        }

        public static int NormalizeHintOpacityPercent(int percent)
        {
            // 最低 50% 不透明，確保文字與發音圖示仍可讀可點。
            if (percent < 50) return 50;
            if (percent > 100) return 100;
            return percent;
        }

        public static string NormalizeEngine(string engine)
        {
            string value = (engine ?? "").Trim();
            if (string.Equals(value, "Gemini", StringComparison.OrdinalIgnoreCase)) return "Gemini";
            if (string.Equals(value, "LibreTranslate", StringComparison.OrdinalIgnoreCase)) return "LibreTranslate";
            return "MyMemory";
        }

        public Settings Clone()
        {
            Settings copy = new Settings();
            copy.GeminiApiKeyEnc = GeminiApiKeyEnc;
            copy.GeminiModel = GeminiModel;
            copy.AutoStart = AutoStart;
            copy.AutoMinimizeToTray = AutoMinimizeToTray;
            copy.StartMinimizedToTray = StartMinimizedToTray;
            copy.LogoDisplaySeconds = NormalizeLogoDisplaySeconds(LogoDisplaySeconds);
            copy.MonitorClipboard = MonitorClipboard;
            copy.SelectionAutoCopy = SelectionAutoCopy;
            copy.ShowCursorBadge = ShowCursorBadge;
            copy.TopMost = TopMost;
            copy.HintDisplaySeconds = NormalizeHintDisplaySeconds(HintDisplaySeconds);
            copy.HintOpacityPercent = NormalizeHintOpacityPercent(HintOpacityPercent);
            copy.VoiceZh = VoiceZh ?? "";
            copy.VoiceEn = VoiceEn ?? "";
            copy.VoiceJa = VoiceJa ?? "";
            copy.VoiceEngine = NormalizeVoiceEngine(VoiceEngine);
            copy.PiperVoiceZh = PiperVoiceZh ?? "";
            copy.PiperVoiceEn = PiperVoiceEn ?? "";
            copy.PiperVoiceJa = PiperVoiceJa ?? "";
            copy.OcrEngine = NormalizeOcrEngine(OcrEngine);
            copy.Engine = Engine;
            copy.LibreEndpoint = LibreEndpoint;
            copy.LibreApiKeyEnc = LibreApiKeyEnc;
            copy.ApiKeyDecryptFailed = ApiKeyDecryptFailed;
            copy.Hotkey = Hotkey;
            copy.HotkeyTranslate = HotkeyTranslate;
            copy.HotkeyReply = HotkeyReply;
            copy.HotkeyTranslateKey = HotkeyTranslateKey;
            copy.HotkeyReplyKey = HotkeyReplyKey;
            return copy;
        }

        public static string NormalizeOcrEngine(string engine)
        {
            return string.Equals((engine ?? "").Trim(), "PaddleOCR", StringComparison.OrdinalIgnoreCase)
                ? "PaddleOCR" : "Windows";
        }

        public static string NormalizeVoiceEngine(string engine)
        {
            return string.Equals((engine ?? "").Trim(), "Piper", StringComparison.OrdinalIgnoreCase)
                ? "Piper" : "Windows";
        }

        private void Normalize()
        {
            VoiceEngine = NormalizeVoiceEngine(VoiceEngine);
            OcrEngine = NormalizeOcrEngine(OcrEngine);
            if (string.IsNullOrWhiteSpace(PiperVoiceZh)) PiperVoiceZh = "zh_CN-huayan-medium";
            if (string.IsNullOrWhiteSpace(PiperVoiceEn)) PiperVoiceEn = "en_US-amy-medium";
            if (string.IsNullOrWhiteSpace(PiperVoiceJa)) PiperVoiceJa = "ja_JP-hi_fi_captain-medium";
            Engine = NormalizeEngine(Engine);
            LogoDisplaySeconds = NormalizeLogoDisplaySeconds(LogoDisplaySeconds);
            HintDisplaySeconds = NormalizeHintDisplaySeconds(HintDisplaySeconds);
            HintOpacityPercent = NormalizeHintOpacityPercent(HintOpacityPercent);
            if (string.IsNullOrWhiteSpace(GeminiModel)) GeminiModel = "gemini-3.5-flash-lite";
            // v3.6.24：Google 已停用 gemini-2.5-flash（新使用者 404），
            // 啟動讀 INI 時自動遷移舊預設模型並由 Load() 寫回 INI；
            // 使用者自訂的其他模型不覆蓋。
            else if (string.Equals(GeminiModel.Trim(), "gemini-2.5-flash", StringComparison.OrdinalIgnoreCase)
                || string.Equals(GeminiModel.Trim(), "models/gemini-2.5-flash", StringComparison.OrdinalIgnoreCase))
                GeminiModel = "gemini-3.5-flash-lite";
            if (string.IsNullOrWhiteSpace(Hotkey)) Hotkey = "Ctrl+`";
            VoiceZh = VoiceZh ?? "";
            VoiceEn = VoiceEn ?? "";
            VoiceJa = VoiceJa ?? "";
            GeminiApiKeyEnc = GeminiApiKeyEnc ?? "";
            LibreEndpoint = LibreEndpoint ?? "";
            LibreApiKeyEnc = LibreApiKeyEnc ?? "";
        }

        public static Settings Load()
        {
            Settings settings = new Settings();
            ResolveIniFile();
            bool iniExists = false;
            try { iniExists = !string.IsNullOrEmpty(iniLoadFile) && File.Exists(iniLoadFile); } catch { }

            if (iniExists)
            {
                try { settings.LoadIni(iniLoadFile); }
                catch { /* INI 損壞時保留已讀到的值/預設值，不閃退 */ }
                // 每次啟動監控一律啟用（v3.6.38）：不論 INI 上次狀態，
                // 強制啟用後寫回 INI；執行中手動關閉只影響本次執行。
                settings.MonitorClipboard = true;
                settings.Normalize();
                // 啟動先讀 INI 為預設；讀完立即寫回 INI：補齊缺漏鍵
                // （缺鍵用全開啟預設）、正規化舊值（例如秒數夾限）、
                // 或從 AppData INI 遷回可攜位置。
                settings.Save();
            }
            else
            {
                // 首次啟動尚無 INI：若有舊 settings.json，完整遷移舊值後寫入 INI。
                try
                {
                    if (File.Exists(LegacySettingsFile))
                    {
                        settings.LoadLegacyJson(LegacySettingsFile);
                        MigratedFromLegacyJson = true;
                    }
                }
                catch { /* 舊設定損壞時用預設值 */ }
                settings.MonitorClipboard = true; // 每次啟動一律啟用（v3.6.38）
                settings.Normalize();
                settings.Save(); // 建立 INI；程式目錄不可寫入時 Save 會退回 AppData
            }
            settings.Normalize();
            return settings;
        }

        private void LoadLegacyJson(string path)
        {
            string json = File.ReadAllText(path, Encoding.UTF8);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            Dictionary<string, object> loaded =
                serializer.DeserializeObject(json) as Dictionary<string, object>;
            if (loaded == null) return;
            string value;
            value = GetString(loaded, "GeminiApiKey"); if (value != null) SetGeminiApiKey(value); // 舊明文遷移：立即加密
            value = GetString(loaded, "GeminiModel"); if (value != null && value.Trim().Length > 0) GeminiModel = value;
            value = GetString(loaded, "Engine"); if (value != null) Engine = value;
            value = GetString(loaded, "LibreEndpoint"); if (value != null) LibreEndpoint = value;
            value = GetString(loaded, "LibreApiKey"); if (value != null) SetLibreApiKey(value); // 舊明文遷移：立即加密
            value = GetString(loaded, "Hotkey"); if (value != null) Hotkey = value;
            value = GetString(loaded, "HotkeyTranslate"); if (value != null) HotkeyTranslate = value;
            value = GetString(loaded, "HotkeyReply"); if (value != null) HotkeyReply = value;
            value = GetString(loaded, "HotkeyTranslateKey"); if (value != null) HotkeyTranslateKey = value;
            value = GetString(loaded, "HotkeyReplyKey"); if (value != null) HotkeyReplyKey = value;
            bool? flag;
            flag = GetBool(loaded, "AutoStart"); if (flag.HasValue) AutoStart = flag.Value;
            flag = GetBool(loaded, "AutoMinimizeToTray"); if (flag.HasValue) AutoMinimizeToTray = flag.Value;
            flag = GetBool(loaded, "StartMinimizedToTray"); if (flag.HasValue) StartMinimizedToTray = flag.Value;
            { int? logoSec = GetInt(loaded, "LogoDisplaySeconds"); if (logoSec.HasValue) LogoDisplaySeconds = logoSec.Value; }
            flag = GetBool(loaded, "MonitorClipboard"); if (flag.HasValue) MonitorClipboard = flag.Value;
            flag = GetBool(loaded, "SelectionAutoCopy"); if (flag.HasValue) SelectionAutoCopy = flag.Value;
            flag = GetBool(loaded, "ShowCursorBadge"); if (flag.HasValue) ShowCursorBadge = flag.Value;
            flag = GetBool(loaded, "TopMost"); if (flag.HasValue) TopMost = flag.Value;
            int? number;
            number = GetInt(loaded, "HintDisplaySeconds"); if (number.HasValue) HintDisplaySeconds = number.Value;
            number = GetInt(loaded, "HintOpacityPercent"); if (number.HasValue) HintOpacityPercent = number.Value;
            value = GetString(loaded, "VoiceZh"); if (value != null) VoiceZh = value;
            value = GetString(loaded, "VoiceEn"); if (value != null) VoiceEn = value;
            value = GetString(loaded, "VoiceJa"); if (value != null) VoiceJa = value;
            value = GetString(loaded, "VoiceEngine"); if (value != null) VoiceEngine = value;
            value = GetString(loaded, "PiperVoiceZh"); if (value != null) PiperVoiceZh = value;
            value = GetString(loaded, "PiperVoiceEn"); if (value != null) PiperVoiceEn = value;
            value = GetString(loaded, "PiperVoiceJa"); if (value != null) PiperVoiceJa = value;
            value = GetString(loaded, "OcrEngine"); if (value != null) OcrEngine = value;
        }

        private void LoadIni(string path)
        {
            Dictionary<string, string> values = new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase);
            string section = "";
            foreach (string rawLine in File.ReadAllLines(path, Encoding.UTF8))
            {
                string line = (rawLine ?? "").Trim();
                if (line.Length == 0 || line.StartsWith(";") || line.StartsWith("#")) continue;
                if (line.StartsWith("[") && line.EndsWith("]") && line.Length >= 2)
                {
                    section = line.Substring(1, line.Length - 2).Trim();
                    continue;
                }
                int equals = line.IndexOf('=');
                if (equals <= 0) continue;
                string key = line.Substring(0, equals).Trim();
                string value = UnescapeIniValue(line.Substring(equals + 1).Trim());
                values[section + "." + key] = value;
                // 相容手寫 INI：無分區或舊欄位名也可讀。
                if (!values.ContainsKey(key)) values[key] = value;
            }

            string text;
            bool flag;
            int number;
            if (TryIni(values, "General.AutoStart", "AutoStart", out text) && bool.TryParse(text, out flag)) AutoStart = flag;
            if (TryIni(values, "General.AutoMinimizeToTray", "AutoMinimizeToTray", out text) && bool.TryParse(text, out flag)) AutoMinimizeToTray = flag;
            if (TryIni(values, "General.StartMinimizedToTray", "StartMinimizedToTray", out text) && bool.TryParse(text, out flag)) StartMinimizedToTray = flag;
            if (TryIni(values, "General.LogoDisplaySeconds", "LogoDisplaySeconds", out text)
                && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out number))
                LogoDisplaySeconds = number;
            if (TryIni(values, "General.MonitorClipboard", "MonitorClipboard", out text) && bool.TryParse(text, out flag)) MonitorClipboard = flag;
            if (TryIni(values, "General.SelectionAutoCopy", "SelectionAutoCopy", out text) && bool.TryParse(text, out flag)) SelectionAutoCopy = flag;
            if (TryIni(values, "General.ShowCursorBadge", "ShowCursorBadge", out text) && bool.TryParse(text, out flag)) ShowCursorBadge = flag;
            if (TryIni(values, "General.TopMost", "TopMost", out text) && bool.TryParse(text, out flag)) TopMost = flag;
            if (TryIni(values, "General.Hotkey", "Hotkey", out text) && text.Trim().Length > 0) Hotkey = text;

            if (TryIni(values, "Hint.DisplaySeconds", "HintDisplaySeconds", out text)
                && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out number))
                HintDisplaySeconds = number;
            if (TryIni(values, "Hint.OpacityPercent", "HintOpacityPercent", out text)
                && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out number))
                HintOpacityPercent = number;

            if (TryIni(values, "Voice.Zh", "VoiceZh", out text)) VoiceZh = text;
            if (TryIni(values, "Voice.En", "VoiceEn", out text)) VoiceEn = text;
            if (TryIni(values, "Voice.Ja", "VoiceJa", out text)) VoiceJa = text;
            if (TryIni(values, "Voice.Engine", "VoiceEngine", out text)) VoiceEngine = text;
            if (TryIni(values, "Voice.PiperZh", "PiperVoiceZh", out text)) PiperVoiceZh = text;
            if (TryIni(values, "Voice.PiperEn", "PiperVoiceEn", out text)) PiperVoiceEn = text;
            if (TryIni(values, "Voice.PiperJa", "PiperVoiceJa", out text)) PiperVoiceJa = text;
            if (TryIni(values, "Ocr.Engine", "OcrEngine", out text)) OcrEngine = text;

            if (TryIni(values, "Engine.Engine", "Engine", out text)) Engine = text;
            // Gemini Key：優先讀加密欄位；舊明文欄位讀到後自動加密遷移，
            // Load() 隨後 Save() 只寫加密欄位，明文即被清除（v3.6.33）。
            if (TryIni(values, "Engine.GeminiApiKeyEnc", "GeminiApiKeyEnc", out text)
                && text.Trim().Length > 0)
            {
                GeminiApiKeyEnc = text.Trim();
                DecryptGeminiApiKey(); // 驗證可解密（換電腦/使用者時標記提示重填）
            }
            else if (TryIni(values, "Engine.GeminiApiKey", "GeminiApiKey", out text))
                SetGeminiApiKey(text);
            if (TryIni(values, "Engine.GeminiModel", "GeminiModel", out text) && text.Trim().Length > 0) GeminiModel = text;
            if (TryIni(values, "Engine.LibreEndpoint", "LibreEndpoint", out text)) LibreEndpoint = text;
            // Libre Key 同樣加密儲存（v3.6.33），舊明文自動遷移清除。
            if (TryIni(values, "Engine.LibreApiKeyEnc", "LibreApiKeyEnc", out text)
                && text.Trim().Length > 0)
            {
                LibreApiKeyEnc = text.Trim();
                DecryptLibreApiKey();
            }
            else if (TryIni(values, "Engine.LibreApiKey", "LibreApiKey", out text))
                SetLibreApiKey(text);

            if (TryIni(values, "Hotkeys.Translate", "HotkeyTranslate", out text)) HotkeyTranslate = text;
            if (TryIni(values, "Hotkeys.Reply", "HotkeyReply", out text)) HotkeyReply = text;
            if (TryIni(values, "Hotkeys.TranslateKey", "HotkeyTranslateKey", out text)) HotkeyTranslateKey = text;
            if (TryIni(values, "Hotkeys.ReplyKey", "HotkeyReplyKey", out text)) HotkeyReplyKey = text;
        }

        private static bool TryIni(Dictionary<string, string> values,
            string primary, string fallback, out string value)
        {
            if (values.TryGetValue(primary, out value)) return true;
            if (values.TryGetValue(fallback, out value)) return true;
            value = null;
            return false;
        }

        private static string EscapeIniValue(string value)
        {
            string text = value ?? "";
            text = text.Replace("\\", "\\\\")
                       .Replace("\r", "\\r")
                       .Replace("\n", "\\n")
                       .Replace(";", "\\;")
                       .Replace("#", "\\#");
            // 前後空白或含等號時加引號，避免手寫/解析時被 trim 或誤判。
            if (text.Length != text.Trim().Length || text.IndexOf('=') >= 0)
                text = "\"" + text.Replace("\"", "\\\"") + "\"";
            return text;
        }

        private static string UnescapeIniValue(string value)
        {
            string text = value ?? "";
            if (text.Length >= 2 && text[0] == '"' && text[text.Length - 1] == '"')
                text = text.Substring(1, text.Length - 2);
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '\\' && i + 1 < text.Length)
                {
                    char next = text[++i];
                    if (next == 'r') builder.Append('\r');
                    else if (next == 'n') builder.Append('\n');
                    else builder.Append(next);
                }
                else builder.Append(text[i]);
            }
            return builder.ToString();
        }

        private string BuildIniText()
        {
            Normalize();
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("; AI-translator 設定檔（UTF-8）");
            builder.AppendLine("; 程式開啟時先讀取本檔；設定區任何變更會立即寫回本檔。");
            builder.AppendLine("; 注意：API Key 以 Windows DPAPI 加密保存在本檔（綁同一使用者與電腦，換電腦需重新填寫），仍請勿分享。");
            builder.AppendLine();
            builder.AppendLine("[Meta]");
            builder.AppendLine("Version=3.6.53");
            builder.AppendLine();
            builder.AppendLine("[General]");
            builder.AppendLine("AutoStart=" + AutoStart.ToString().ToLowerInvariant());
            builder.AppendLine("AutoMinimizeToTray=" + AutoMinimizeToTray.ToString().ToLowerInvariant());
            builder.AppendLine("StartMinimizedToTray=" + StartMinimizedToTray.ToString().ToLowerInvariant());
            builder.AppendLine("; Logo 顯示秒數：預設 3 秒，可調 1~10 秒（開啟/離開/監控狀態皆用此秒數）");
            builder.AppendLine("LogoDisplaySeconds=" + LogoDisplaySeconds.ToString(CultureInfo.InvariantCulture));
            builder.AppendLine("MonitorClipboard=" + MonitorClipboard.ToString().ToLowerInvariant());
            builder.AppendLine("SelectionAutoCopy=" + SelectionAutoCopy.ToString().ToLowerInvariant());
            builder.AppendLine("; 游標旁 T 圈圈覆蓋層開關（預設 true；false 時覆蓋層完全不建立，可隔離驗證框選/UIA）");
            builder.AppendLine("ShowCursorBadge=" + ShowCursorBadge.ToString().ToLowerInvariant());
            builder.AppendLine("TopMost=" + TopMost.ToString().ToLowerInvariant());
            builder.AppendLine("Hotkey=" + EscapeIniValue(Hotkey));
            builder.AppendLine();
            builder.AppendLine("[Hint]");
            builder.AppendLine("; 預設 5 秒，可調 1~10 秒；Hint 最長顯示 10 秒");
            builder.AppendLine("DisplaySeconds=" + HintDisplaySeconds.ToString(CultureInfo.InvariantCulture));
            builder.AppendLine("OpacityPercent=" + HintOpacityPercent.ToString(CultureInfo.InvariantCulture));
            builder.AppendLine();
            builder.AppendLine("[Voice]");
            builder.AppendLine("; 空值 = 自動依語言");
            builder.AppendLine("Zh=" + EscapeIniValue(VoiceZh));
            builder.AppendLine("En=" + EscapeIniValue(VoiceEn));
            builder.AppendLine("Ja=" + EscapeIniValue(VoiceJa));
            builder.AppendLine("; 語音引擎：Windows（預設）或 Piper（語音包下載至程式同目錄 voices/）");
            builder.AppendLine("Engine=" + EscapeIniValue(NormalizeVoiceEngine(VoiceEngine)));
            builder.AppendLine("PiperZh=" + EscapeIniValue(PiperVoiceZh));
            builder.AppendLine("PiperEn=" + EscapeIniValue(PiperVoiceEn));
            builder.AppendLine("PiperJa=" + EscapeIniValue(PiperVoiceJa));
            builder.AppendLine();
            builder.AppendLine("[Ocr]");
            builder.AppendLine("; OCR 引擎：Windows（預設）或 PaddleOCR（PP-OCRv5 模型下載至程式同目錄 ocr/）");
            builder.AppendLine("Engine=" + EscapeIniValue(NormalizeOcrEngine(OcrEngine)));
            builder.AppendLine();
            builder.AppendLine("[Engine]");
            builder.AppendLine("Engine=" + EscapeIniValue(NormalizeEngine(Engine)));
            builder.AppendLine("; Gemini/Libre API Key：DPAPI 加密（Base64），不保存明文");
            builder.AppendLine("GeminiApiKeyEnc=" + EscapeIniValue(GeminiApiKeyEnc));
            builder.AppendLine("GeminiModel=" + EscapeIniValue(GeminiModel));
            builder.AppendLine("LibreEndpoint=" + EscapeIniValue(LibreEndpoint));
            builder.AppendLine("LibreApiKeyEnc=" + EscapeIniValue(LibreApiKeyEnc));
            builder.AppendLine();
            builder.AppendLine("[Hotkeys]");
            builder.AppendLine("Translate=" + EscapeIniValue(HotkeyTranslate));
            builder.AppendLine("Reply=" + EscapeIniValue(HotkeyReply));
            builder.AppendLine("TranslateKey=" + EscapeIniValue(HotkeyTranslateKey));
            builder.AppendLine("ReplyKey=" + EscapeIniValue(HotkeyReplyKey));
            return builder.ToString();
        }

        public bool Save()
        {
            ResolveIniFile();
            string content = BuildIniText();
            string error;
            if (TryWriteIni(iniFile, content, out error))
            {
                LastSaveError = null;
                return true;
            }
            LastSaveError = error;
            // 程式同目錄不可寫入（唯讀/公司政策）時退回 AppData，並記住之後都寫那裡。
            if (!iniUsingFallback)
            {
                iniFile = FallbackIniFile;
                iniUsingFallback = true;
                if (TryWriteIni(iniFile, content, out error))
                {
                    LastSaveError = null;
                    return true;
                }
                LastSaveError = error;
            }
            return false;
        }

        private static bool TryWriteIni(string path, string content, out string error)
        {
            error = null;
            string temp = null;
            try
            {
                string directory = Path.GetDirectoryName(path);
                if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
                temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
                File.WriteAllText(temp, content, new UTF8Encoding(true));
                if (File.Exists(path))
                {
                    try { File.Replace(temp, path, null); }
                    catch
                    {
                        File.Copy(temp, path, true);
                        File.Delete(temp);
                    }
                }
                else
                {
                    File.Move(temp, path);
                }
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Error("program", "INI 儲存失敗 path=" + path, ex);
                error = ex.Message;
                try { if (temp != null && File.Exists(temp)) File.Delete(temp); } catch { }
                return false;
            }
        }
    }

    // ---------- 網址與路徑去除（v3.6.43 網址，v3.6.44 加路徑） ----------
    // 翻譯前去除內文中的網址與檔案路徑，去除後修剪空白；結果為空值時
    // 呼叫端不理會（不跳 Hint、不打 API）。原文區/Hint 原稿保留原稿。
    // 路徑範圍：引號包住的路徑（含空白）、Windows 磁碟機 C:\... 與 C:/...、
    // UNC \\server\share\...、環境變數 %USERPROFILE%\... 與 $HOME/...、
    // ~/... 與 ~\...、./ ../ 開頭相對路徑、sandbox:// file:// 等 scheme、
    // Unix 絕對路徑 /home/...、相對路徑 workspace/your_files/...（至少
    // 兩個斜線，或單斜線加副檔名）、反斜線相對路徑 folder\file.txt。
    // 一般文字保護：日期 2026/12/30（全數字段）與 and/or（單斜線無副檔名）
    // 不去除。路徑字元不含空白與中英文標點，中文緊鄰路徑也可去除。
    internal static class UrlStripper
    {
        private const string Seg = @"[A-Za-z0-9_.\-~\u4e00-\u9fff]+";
        private const string PathTail = @"[^\s<>""'，。；：、！？（）【】「」『』\u3000]+";

        private static readonly Regex[] StripRegexes = new Regex[]
        {
            // 網址：http/https/www.（v3.6.43 原有）
            new Regex(@"(?i)(?:https?://|(?<!\w)www\.)[^\s<>""'\u3000]+",
                RegexOptions.Compiled),
            // 其他 scheme：sandbox:// file:// ftp:// 等（:// 前為英文字母）
            new Regex(@"(?i)(?<![A-Za-z0-9_])[a-z][a-z0-9+.\-]*://" + PathTail,
                RegexOptions.Compiled),
            // 引號包住的 Windows/UNC 路徑（可含空白，如 "C:\Program Files\a.txt"）
            new Regex(@"""(?:[A-Za-z]:[\\/]|\\\\)[^""]*""|'(?:[A-Za-z]:[\\/]|\\\\)[^']*'",
                RegexOptions.Compiled),
            // UNC：\\server\share\...
            new Regex(@"\\\\" + PathTail, RegexOptions.Compiled),
            // Windows 磁碟機：C:\... 或 C:/...（中文緊鄰也可，前字元非英數底線）
            new Regex(@"(?<![A-Za-z0-9_])[A-Za-z]:[\\/]" + PathTail,
                RegexOptions.Compiled),
            // 環境變數路徑：%USERPROFILE%\... $HOME/... ${HOME}/...
            new Regex(@"(?:%[A-Za-z0-9_]+%|\$\{?[A-Za-z0-9_]+\}?)[\\/]" + PathTail,
                RegexOptions.Compiled),
            // 家目錄與相對開頭：~/... ~\... ./... ../...
            new Regex(@"(?<![A-Za-z0-9_])(?:~|\.{1,2})[\\/]" + PathTail,
                RegexOptions.Compiled),
            // Unix 絕對路徑：/home/user/file、/tmp/x（至少兩段）
            new Regex(@"(?<![A-Za-z0-9_/])/(?:" + Seg + @"/)+(?:" + Seg + @")?",
                RegexOptions.Compiled),
            // 相對路徑（至少兩個斜線）：workspace/your_files/ai-translator.zip
            // 全數字段（日期 2026/12/30）由下方函式保護不去除
            new Regex(@"(?<![A-Za-z0-9_/.\-])" + Seg + @"(?:/" + Seg + @"){2,}",
                RegexOptions.Compiled),
            // 相對路徑（單斜線加副檔名）：src/main.cs、notes/readme.md
            new Regex(@"(?<![A-Za-z0-9_/.\-])" + Seg + @"/" + Seg +
                @"\.[A-Za-z0-9]{1,10}(?![A-Za-z0-9])", RegexOptions.Compiled),
            // 反斜線相對路徑：folder\file.txt、workspace\your_files\a.zip
            new Regex(@"(?<![A-Za-z0-9_\\.\-])" + Seg + @"(?:\\" + Seg + @")+",
                RegexOptions.Compiled),
        };

        // 相容舊呼叫：去除網址與路徑
        public static string StripUrls(string text)
        {
            return StripUrlsAndPaths(text);
        }

        public static string StripUrlsAndPaths(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            string cleanedText = text;
            foreach (Regex regex in StripRegexes)
            {
                cleanedText = regex.Replace(cleanedText, delegate(Match match)
                {
                    // 日期保護：2026/12/30 這類全數字斜線段不視為路徑
                    if (Regex.IsMatch(match.Value, @"^\d+(/\d+)+$"))
                        return match.Value;
                    // 路徑/網址尾隨中文句子保護：副檔名後緊鄰中文時，
                    // 中文是內文不是路徑一部分，保留下來翻譯
                    Match ext = Regex.Match(match.Value,
                        @"\.[A-Za-z0-9]{1,10}(?=[\u4e00-\u9fff])");
                    if (ext.Success)
                        return " " + match.Value.Substring(ext.Index + ext.Length);
                    return " ";
                });
            }
            // 逐行修剪、壓縮行內連續空白，去除網址/路徑留下的空行
            string[] lines = cleanedText.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            List<string> kept = new List<string>();
            foreach (string line in lines)
            {
                string cleaned = Regex.Replace(line, @"[ \t\u3000]+", " ").Trim();
                // 網址/路徑後常見的尾隨標點若整行只剩標點，視為無內容
                if (cleaned.Length > 0 && Regex.IsMatch(cleaned, @"^[\p{P}\p{S}]+$"))
                    cleaned = "";
                kept.Add(cleaned);
            }
            // 去除頭尾空行，連續空行最多保留一行
            StringBuilder builder = new StringBuilder();
            bool lastBlank = true; // 開頭空行直接略過
            foreach (string line in kept)
            {
                if (line.Length == 0)
                {
                    if (!lastBlank) { builder.Append("\n"); lastBlank = true; }
                    continue;
                }
                if (builder.Length > 0 && !lastBlank) builder.Append("\n");
                builder.Append(line);
                lastBlank = false;
            }
            return builder.ToString().Trim();
        }
    }

    // ---------- 語言判斷 ----------
    internal static class LanguageDetect
    {
        // 中文判斷：有漢字且不是日文（假名）/韓文（諺文）為主；
        // 英文訊息中夾少量中文名稱時（漢字少、英文多）判為外語。
        public static bool IsChinese(string text)
        {
            int han = 0, kana = 0, hangul = 0, latin = 0;
            foreach (char c in text)
            {
                if (c >= 0x4E00 && c <= 0x9FFF) han++;
                else if (c >= 0x3040 && c <= 0x30FF) kana++;
                else if (c >= 0xAC00 && c <= 0xD7AF) hangul++;
                else if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')) latin++;
            }
            if (kana > 0 || hangul > 0) return false;
            if (han == 0) return false;
            if (han >= 5) return true;
            return latin <= han * 3;
        }
    }

    // ---------- Gemini 翻譯（親切口語化、意思準確、單次獨立） ----------
    internal static class Translator
    {
        static Translator()
        {
            // 平行請求（英/日）不被預設連線數上限排隊（v3.6.29 加速）
            try { ServicePointManager.DefaultConnectionLimit = 10; } catch { }
            try { ServicePointManager.Expect100Continue = false; } catch { }
        }

        private static string HttpPostJson(string url, string jsonBody,
            Dictionary<string, string> headers, int timeoutMs)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(jsonBody);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.Timeout = timeoutMs;
            request.ContentType = "application/json; charset=utf-8";
            request.ContentLength = bytes.Length;
            request.UserAgent = "AI-translator/3.6.54";
            if (headers != null)
                foreach (KeyValuePair<string, string> header in headers)
                    request.Headers[header.Key] = header.Value;
            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(bytes, 0, bytes.Length);
            }
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }

        private static Dictionary<string, object> ParseJsonObject(string json)
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = int.MaxValue;
            Dictionary<string, object> dict =
                serializer.DeserializeObject(json) as Dictionary<string, object>;
            if (dict == null) throw new Exception("翻譯服務回傳格式無法解析。");
            return dict;
        }

        private static string JsonString(Dictionary<string, object> dict, string key)
        {
            object value;
            if (dict != null && dict.TryGetValue(key, out value) && value != null)
                return value.ToString();
            return null;
        }

        private static string LanguageName(string code)
        {
            switch (code)
            {
                case "zh-TW": return "Traditional Chinese (Taiwan)";
                case "en": return "English";
                case "ja": return "Japanese";
                default: return code;
            }
        }

        public static bool HasApiKey(Settings settings)
        {
            return settings != null && settings.DecryptGeminiApiKey().Trim().Length > 0;
        }

        public static string EngineName(Settings settings)
        {
            return Settings.NormalizeEngine(settings != null ? settings.Engine : null);
        }

        // 選 Gemini 但沒填 key 時為 true：此時不送出任何文字，提示填 key 或改用 MyMemory
        public static bool NeedsGeminiKey(Settings settings)
        {
            return EngineName(settings) == "Gemini" && !HasApiKey(settings);
        }

        private static string HttpGet(string url, int timeoutMs)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.Timeout = timeoutMs;
            request.UserAgent = "AI-translator/3.6.54";
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }

        private static List<string> SplitChunks(string text, int maxLength)
        {
            List<string> chunks = new List<string>();
            string[] lines = text.Replace("\r\n", "\n").Split('\n');
            foreach (string line in lines)
            {
                if (line.Length == 0) continue;
                string rest = line;
                while (rest.Length > maxLength)
                {
                    int cut = rest.LastIndexOf(' ', maxLength);
                    if (cut < 50) cut = maxLength;
                    chunks.Add(rest.Substring(0, cut).Trim());
                    rest = rest.Substring(cut).Trim();
                }
                if (rest.Length > 0) chunks.Add(rest);
            }
            if (chunks.Count == 0) chunks.Add(text);
            return chunks;
        }

        // 外語來源語言粗判（MyMemory/LibreTranslate 需要來源代碼；Gemini 用 auto 自行判斷）
        private static string DetectForeignCode(string text)
        {
            int kana = 0, hangul = 0;
            foreach (char c in text)
            {
                if (c >= 0x3040 && c <= 0x30FF) kana++;
                else if (c >= 0xAC00 && c <= 0xD7AF) hangul++;
            }
            if (kana > 0) return "ja";
            if (hangul > 0) return "ko";
            return "en";
        }

        // MyMemory 免 key 公開 API；單次 q 有長度限制，故分段翻譯。
        // 機器翻譯、無 prompt 可下風格指令，無法控制親切口語化，品質普通、免費額度有限；文字會送到 MyMemory 外部服務。
        private static string InvokeMyMemory(string text, string source, string target)
        {
            string from = source == "auto" ? DetectForeignCode(text) : source;
            string langPair = from + "|" + target;
            List<string> results = new List<string>();
            foreach (string chunk in SplitChunks(text, 400))
            {
                string url = "https://api.mymemory.translated.net/get?q="
                    + Uri.EscapeDataString(chunk) + "&langpair=" + Uri.EscapeDataString(langPair);
                Dictionary<string, object> resp = ParseJsonObject(HttpGet(url, 30000));
                string status = JsonString(resp, "responseStatus");
                if (status != "200")
                    throw new Exception("MyMemory 回應狀態 " + status + "：" + JsonString(resp, "responseDetails")
                        + "（免費額度可能已用完，可改用 Gemini 引擎）");
                Dictionary<string, object> data = resp["responseData"] as Dictionary<string, object>;
                string translated = JsonString(data, "translatedText");
                if (string.IsNullOrEmpty(translated))
                    throw new Exception("MyMemory 沒有回傳翻譯內容。");
                results.Add(translated);
            }
            return string.Join("\n", results.ToArray());
        }

        private static string InvokeLibreTranslate(Settings settings, string text, string source, string target)
        {
            string endpoint = (settings.LibreEndpoint ?? "").Trim().TrimEnd('/');
            if (endpoint.Length == 0)
                throw new Exception("尚未填 LibreTranslate endpoint（例如自架的 http://localhost:5000），或改用 MyMemory 引擎。");
            // LibreTranslate 語言代碼：中文 zh（多數實例為簡體，品質視實例而定）
            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["q"] = text;
            payload["source"] = source == "auto" ? "auto" : (source == "zh-TW" ? "zh" : source);
            payload["target"] = target == "zh-TW" ? "zh" : target;
            payload["format"] = "text";
            string libreKey = settings.DecryptLibreApiKey().Trim(); // 帶入參數時才解密
            if (libreKey.Length > 0) payload["api_key"] = libreKey;

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = int.MaxValue;
            Dictionary<string, object> resp = ParseJsonObject(HttpPostJson(
                endpoint + "/translate", serializer.Serialize(payload), null, 60000));
            string translated = JsonString(resp, "translatedText");
            if (string.IsNullOrEmpty(translated))
                throw new Exception("LibreTranslate 沒有回傳翻譯內容，請確認 endpoint 是否正確、該實例是否需要 API key。");
            return translated;
        }

        // 依設定引擎分派翻譯（source/target: "zh-TW" / "en" / "ja" / "auto"）
        public static string Translate(Settings settings, string text, string source, string target)
        {
            string engine = EngineName(settings);
            if (engine == "Gemini") return InvokeGemini(settings, text, source, target);
            if (engine == "LibreTranslate") return InvokeLibreTranslate(settings, text, source, target);
            return InvokeMyMemory(text, source, target);
        }

        // Gemini：親切口語化 prompt（source/target: "zh-TW" / "en" / "ja" / "auto"；
        // 中→英、中→日、外語→繁中、英→中二次翻譯全部經此，風格一致適用）
        private static string InvokeGemini(Settings settings, string text, string source, string target)
        {
            string apiKey = settings.DecryptGeminiApiKey().Trim(); // 帶入參數時才解密
            if (apiKey.Length == 0)
                throw new Exception("尚未填 Gemini API Key。請到「設定」頁簽填入（填入即立即儲存並生效），或改用 MyMemory 引擎（免 key）。");
            string model = (settings.GeminiModel ?? "").Trim();
            if (model.Length == 0
                || string.Equals(model, "gemini-2.5-flash", StringComparison.OrdinalIgnoreCase)
                || string.Equals(model, "models/gemini-2.5-flash", StringComparison.OrdinalIgnoreCase))
                model = "gemini-3.5-flash-lite";

            string sourceDesc = source == "auto"
                ? "the source language (detect it yourself)"
                : LanguageName(source);
            // 依使用者規格（v3.6.3）：譯文親切、口語化，像日常對話一樣自然，
            // 但意思準確不增刪資訊；不參考先前對話、只輸出譯文。
            string prompt =
                "You are a friendly translator. Translate the following text from " + sourceDesc
                + " into " + LanguageName(target) + ".\n"
                + "Rules:\n"
                + "1. Use a warm, friendly, conversational tone, the way people naturally talk in everyday conversation. "
                + "Prefer natural spoken phrasing over stiff, formal, or word-for-word literal wording.\n"
                + "2. Stay accurate: convey exactly the same meaning, tone of intent, and information. "
                + "Do NOT add, remove, summarize, or invent any information, and do not change facts, requests, or commitments.\n"
                + "3. Preserve proper nouns, product names, numbers, dates, URLs, file names, code, and the original line breaks exactly.\n"
                + "4. This is a single independent text. Do not refer to or use any previous conversation or context.\n"
                + "5. Output only the translation. No explanation, no notes, no quotation marks around the whole text.\n\n"
                + "---\n" + text;

            Dictionary<string, object> part = new Dictionary<string, object>();
            part["text"] = prompt;
            Dictionary<string, object> content = new Dictionary<string, object>();
            content["parts"] = new object[] { part };
            Dictionary<string, object> generationConfig = new Dictionary<string, object>();
            generationConfig["temperature"] = 0.1;
            Dictionary<string, object> body = new Dictionary<string, object>();
            body["contents"] = new object[] { content };
            body["generationConfig"] = generationConfig;

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = int.MaxValue;
            string uri = "https://generativelanguage.googleapis.com/v1beta/models/"
                + Uri.EscapeDataString(model) + ":generateContent";
            Dictionary<string, string> headers = new Dictionary<string, string>();
            headers["x-goog-api-key"] = apiKey;
            Dictionary<string, object> resp = ParseJsonObject(
                HttpPostJson(uri, serializer.Serialize(body), headers, 60000));

            StringBuilder sb = new StringBuilder();
            try
            {
                object[] candidates = resp["candidates"] as object[];
                Dictionary<string, object> first = candidates[0] as Dictionary<string, object>;
                Dictionary<string, object> respContent = first["content"] as Dictionary<string, object>;
                object[] parts = respContent["parts"] as object[];
                foreach (object item in parts)
                {
                    Dictionary<string, object> p = item as Dictionary<string, object>;
                    string t = JsonString(p, "text");
                    if (t != null) sb.Append(t);
                }
            }
            catch
            {
                // 下面統一處理無內容
            }
            if (sb.Length == 0)
                throw new Exception("Gemini 沒有回傳翻譯內容，請確認 model 名稱與 API Key 是否正確。");
            return sb.ToString().Trim();
        }

        // 翻譯錯誤一律轉成中文原因＋解決方案（v3.6.29）：Hint 與主畫面翻譯區
        // 同步顯示，不把英文/JSON 原始錯誤直接丟給使用者；依當下引擎給對應建議。
        public static string FriendlyError(Settings settings, Exception ex)
        {
            string engine = EngineName(settings);
            AppLog.Error("translation", "engine=" + engine
                + " model=" + (settings != null ? (settings.GeminiModel ?? "") : ""), ex);
            string detail = "";
            WebException webEx = ex as WebException;
            if (webEx != null && webEx.Response != null)
            {
                try
                {
                    using (StreamReader reader = new StreamReader(
                        webEx.Response.GetResponseStream(), Encoding.UTF8))
                    {
                        detail = reader.ReadToEnd();
                    }
                }
                catch { }
            }
            string msg = ex != null ? (ex.Message ?? "") : "";
            string combined = (msg + "\n" + detail).ToLowerInvariant();
            HttpWebResponse httpResponse = webEx != null ? webEx.Response as HttpWebResponse : null;
            int code = httpResponse != null ? (int)httpResponse.StatusCode : 0;

            bool rateLimited = code == 429
                || combined.Contains("429")
                || combined.Contains("rate limit")
                || combined.Contains("rate-limit")
                || combined.Contains("too many requests")
                || combined.Contains("resource_exhausted")
                || combined.Contains("quota")
                || combined.Contains("exhausted")
                || combined.Contains("daily limit")
                || combined.Contains("free translations")
                || combined.Contains("limit reached")
                || combined.Contains("額度");
            if (rateLimited)
            {
                if (engine == "Gemini")
                    return "【請求限制】目前使用 Gemini 引擎，已達 API 額度或請求太頻繁（429），所以這次無法翻譯。\n"
                        + "解決方案：\n"
                        + "1. 稍等一段時間再試；若是每日額度用完，需等額度重置。\n"
                        + "2. 到 Google AI Studio 檢查此 API Key 所屬專案的額度、用量與計費狀態，必要時換一組 Key 或提高額度。\n"
                        + "3. 暫時到「設定」改用 MyMemory（免 key）或自架 LibreTranslate（填 endpoint）。\n"
                        + "4. 降低連續複製/框選頻率；中文一次會送出多次請求（英文、日文、二次翻譯），更容易撞到限制。";
                if (engine == "LibreTranslate")
                    return "【請求限制】目前使用 LibreTranslate 引擎，伺服器已達請求上限或額度限制（429），所以這次無法翻譯。\n"
                        + "解決方案：\n"
                        + "1. 稍等一段時間再試，避免短時間連續複製/框選。\n"
                        + "2. 確認「設定」的 Libre endpoint 與 API Key 是否正確，並檢查該伺服器的額度/限流設定。\n"
                        + "3. 暫時到「設定」改用 Gemini（填自己的 API Key）或 MyMemory（免 key）。";
                return "【請求限制】目前使用 MyMemory 免費引擎，已達免費額度或請求太頻繁（429），所以這次無法翻譯。\n"
                    + "解決方案：\n"
                    + "1. 稍等一段時間再試；免費額度通常要等重置（可能隔天），公司共用網路 IP 時額度會更快用完。\n"
                    + "2. 到「設定」改用 Gemini 並填入自己的 API Key，額度獨立、較穩定。\n"
                    + "3. 或改用自架 LibreTranslate（在「設定」填 endpoint），不受 MyMemory 免費額度限制。\n"
                    + "4. 暫時縮短文字、降低連續複製/框選頻率；中文一次會送出多次請求（英文、日文、二次翻譯），更容易撞到限制。";
            }

            if (combined.Contains("api key not valid") || combined.Contains("api_key_invalid")
                || combined.Contains("invalid api key") || combined.Contains("api key expired"))
                return "【金鑰錯誤】Gemini API Key 無效或已失效，所以這次無法翻譯。\n"
                    + "解決方案：到「設定」重新貼上正確的 Gemini API Key（到 Google AI Studio 申請/檢查），"
                    + "確認該 Key 已啟用且沒有多貼空白；或暫時改用 MyMemory（免 key）。";
            if (msg.Contains("尚未填 Gemini API Key"))
                return "【尚未設定金鑰】目前引擎為 Gemini，但尚未填 API Key，文字未送出。\n"
                    + "解決方案：到「設定」填入 Gemini API Key（填入即立即儲存並生效），或把引擎改為 MyMemory（免 key）。";
            if (msg.Contains("尚未填 LibreTranslate endpoint"))
                return "【尚未設定伺服器】目前引擎為 LibreTranslate，但尚未填 endpoint，所以無法翻譯。\n"
                    + "解決方案：到「設定」填入自架 LibreTranslate 的 endpoint（例如 http://localhost:5000），"
                    + "或改用 Gemini（填 API Key）／MyMemory（免 key）。";
            if (code == 404 && engine == "Gemini"
                && (combined.Contains("model") || combined.Contains("not_found")))
                return "【模型不存在】Gemini 模型不存在或已停用（404），所以這次無法翻譯。\n"
                    + "解決方案：到「設定」把 model 改為 gemini-3.5-flash-lite（或目前可用的模型名稱）後再試；"
                    + "也可以暫時改用 MyMemory（免 key）或 LibreTranslate。";
            if (code == 404)
                return "【找不到服務】翻譯服務回傳 404（找不到對應頁面/模型），所以這次無法翻譯。\n"
                    + "解決方案：檢查「設定」的引擎設定（Gemini model 名稱或 Libre endpoint 是否正確）；"
                    + "確認無誤仍失敗時，暫時改用其他引擎。";
            if (code == 401 || code == 403)
            {
                if (engine == "Gemini")
                    return "【授權失敗】Gemini 拒絕這次請求（HTTP " + code + "），通常是 API Key 不正確、未啟用或專案權限問題。\n"
                        + "解決方案：到「設定」檢查 Gemini API Key 是否正確、是否已啟用；到 Google AI Studio 確認專案狀態；"
                        + "或暫時改用 MyMemory（免 key）。";
                if (engine == "LibreTranslate")
                    return "【授權失敗】LibreTranslate 伺服器拒絕這次請求（HTTP " + code + "），通常是 API Key 不正確或該實例需要 Key。\n"
                        + "解決方案：到「設定」檢查 Libre endpoint 與 API Key；若是公開實例可能已限制使用，"
                        + "建議改用自架 LibreTranslate，或暫時改用 Gemini／MyMemory。";
                return "【授權失敗】翻譯服務拒絕這次請求（HTTP " + code + "）。\n"
                    + "解決方案：稍後再試；若持續發生，到「設定」改用 Gemini（填自己的 API Key）或自架 LibreTranslate。";
            }
            if (code == 400)
                return "【請求不正確】翻譯服務無法接受這次請求（HTTP 400），可能是文字太長、語言/模型/endpoint 設定不正確。\n"
                    + "解決方案：先縮短文字再試；檢查「設定」的 Gemini model 或 Libre endpoint；仍失敗時改用其他引擎。";
            if (code >= 500)
                return "【服務暫時異常】翻譯服務端暫時出問題（HTTP " + code + "），所以這次無法翻譯。\n"
                    + "解決方案：稍等幾分鐘再試；若急著用，到「設定」暫時改用其他引擎（Gemini／MyMemory／LibreTranslate）。";
            if (webEx != null && (webEx.Status == WebExceptionStatus.Timeout
                || combined.Contains("timed out") || combined.Contains("timeout")))
                return "【連線逾時】等翻譯服務回應太久，所以這次無法翻譯。\n"
                    + "解決方案：檢查網路後再試一次；公司網路/VPN/防火牆可能擋外部 API，可換網路測試，"
                    + "或改用公司內部自架的 LibreTranslate。";
            if (webEx != null && (webEx.Status == WebExceptionStatus.NameResolutionFailure
                || webEx.Status == WebExceptionStatus.ConnectFailure
                || webEx.Status == WebExceptionStatus.ConnectionClosed
                || webEx.Status == WebExceptionStatus.SendFailure
                || webEx.Status == WebExceptionStatus.ReceiveFailure))
                return "【網路連線失敗】無法連到翻譯服務，所以這次無法翻譯。\n"
                    + "解決方案：檢查網路、VPN 與防火牆（公司網路可能擋外部 API）；LibreTranslate 請確認 endpoint 正確且伺服器有啟動；"
                    + "也可以暫時改用其他引擎。";
            if (ex is UriFormatException || combined.Contains("invalid uri") || combined.Contains("無法剖析"))
                return "【設定網址不正確】翻譯服務網址格式不正確，所以無法連線翻譯。\n"
                    + "解決方案：到「設定」檢查 Libre endpoint 是否為完整網址（例如 http://localhost:5000，不要多貼空白）；"
                    + "或改用 Gemini／MyMemory。";
            if (combined.Contains("沒有回傳翻譯內容") || combined.Contains("回傳格式無法解析"))
            {
                if (engine == "Gemini")
                    return "【沒有譯文】Gemini 沒有回傳可用譯文，所以這次翻譯失敗。\n"
                        + "解決方案：確認「設定」的 API Key 與 model（建議 gemini-3.5-flash-lite）正確後再試；"
                        + "文字太長時先縮短；或暫時改用 MyMemory／LibreTranslate。";
                if (engine == "LibreTranslate")
                    return "【沒有譯文】LibreTranslate 沒有回傳可用譯文，所以這次翻譯失敗。\n"
                        + "解決方案：確認「設定」的 endpoint 正確、伺服器有啟動、該實例是否需要 API Key；"
                        + "或暫時改用 Gemini／MyMemory。";
                return "【沒有譯文】MyMemory 沒有回傳可用譯文，所以這次翻譯失敗。\n"
                    + "解決方案：稍後再試或縮短文字；若經常發生，到「設定」改用 Gemini（填自己的 API Key）或自架 LibreTranslate。";
            }
            if (code > 0)
                return "【翻譯失敗】翻譯服務回傳 HTTP " + code + "，所以這次無法翻譯。\n"
                    + "解決方案：稍後再試；檢查「設定」的引擎、Key/model/endpoint 是否正確；仍失敗時改用其他引擎。";
            return "【翻譯失敗】這次翻譯沒有成功（" + engine + " 引擎）。\n"
                + "解決方案：稍後再試一次；檢查網路與「設定」的引擎設定（Key/model/endpoint）；"
                + "若持續失敗，暫時改用其他引擎（Gemini／MyMemory／LibreTranslate）。";
        }
    }

    // ---------- 翻譯結果 ----------
    internal sealed class TranslateResult
    {
        public bool IsChinese;
        public string Original = "";
        public string Japanese = "";   // 中文 -> 日文
        public string English = "";    // 中文 -> 英文
        public string Second = "";     // 英文 -> 繁中（二次翻譯）
        public string ForeignZh = "";  // 外語 -> 繁中
        public List<string> Errors = new List<string>();
        public bool RateLimited;
        public bool Pending; // 漸進顯示：尚有段落翻譯中，空段落顯示「翻譯中…」
        public string RateLimitMessage = "";

        // 同一錯誤（例如請求限制）只顯示一次，失敗段落名稱合併列出，避免 Hint 重複三遍。
        public void AddError(string segmentName, string message)
        {
            for (int i = 0; i < Errors.Count; i++)
            {
                int marker = Errors[i].IndexOf("失敗：\n", StringComparison.Ordinal);
                if (marker > 0 && Errors[i].Substring(marker + 4) == message)
                {
                    string names = Errors[i].Substring(0, marker);
                    if (!names.Contains(segmentName))
                        Errors[i] = names + "、" + segmentName + "失敗：\n" + message;
                    return;
                }
            }
            Errors.Add(segmentName + "失敗：\n" + message);
        }

        // Esc 時放入剪貼簿的「譯文」：中文輸入放英文譯文、==========、原文（各一行），
        // 外語輸入放中文譯文。
        public string CopyText
        {
            get
            {
                if (!IsChinese) return ForeignZh ?? "";
                string en = English ?? "";
                string orig = Original ?? "";
                if (en.Length == 0) return orig;
                if (orig.Length == 0) return en;
                return en + "\r\n==========\r\n" + orig;
            }
        }
    }

    // ---------- 段落模型（標題、內容、發音語言） ----------
    internal sealed class TextSegment
    {
        public string Title;
        public string Content;
        public string Language; // BCP-47：zh-TW / ja-JP / en-US / ko-KR

        public TextSegment(string title, string content, string language)
        {
            Title = title ?? "";
            Content = content ?? "";
            Language = string.IsNullOrEmpty(language) ? "zh-TW" : language;
        }
    }

    internal sealed class SegmentMark
    {
        public TextSegment Segment;
        public int HeadingStart;
        public int HeadingLength;
    }

    // ---------- 格式化呈現 ----------
    // 主畫面（翻譯視窗）與 Hint 一致：內文 9pt、【】標題 12pt（微軟正黑體）。
    internal static class FormatUtil
    {
        public const string FontName = "Microsoft JhengHei"; // 微軟正黑體
        public const float MainBodyFontSize = 9f;
        public const float MainHeadingFontSize = 12f;
        public const float HintBodyFontSize = 9f;
        public const float HintHeadingFontSize = 12f;

        public static Font UiFont(float size, bool bold)
        {
            return new Font(FontName, size, bold ? FontStyle.Bold : FontStyle.Regular);
        }

        public static string DetectSpeechLanguage(string text)
        {
            int han = 0;
            foreach (char c in text ?? "")
            {
                if (c >= 0x3040 && c <= 0x30FF) return "ja-JP";
                if (c >= 0xAC00 && c <= 0xD7AF) return "ko-KR";
                if (c >= 0x4E00 && c <= 0x9FFF) han++;
            }
            return han > 0 ? "zh-TW" : "en-US";
        }

        public static List<TextSegment> GetSegments(TranslateResult result, bool includeOriginalForForeign)
        {
            List<TextSegment> segments = new List<TextSegment>();
            // 翻譯錯誤與解決方案：Hint 與主畫面翻譯區同步顯示（v3.6.29），放在最前面先看到。
            if (result.Errors != null && result.Errors.Count > 0)
                segments.Add(new TextSegment("翻譯錯誤與解決方案",
                    string.Join("\n\n", result.Errors.ToArray()), "zh-TW"));
            if (result.IsChinese)
            {
                string pend = result.Pending ? "（翻譯中…）" : "";
                segments.Add(new TextSegment("原稿翻譯", string.IsNullOrEmpty(result.English) ? pend : result.English, "en-US"));
                segments.Add(new TextSegment("原稿內文", result.Original, "zh-TW"));
                segments.Add(new TextSegment("二次翻譯", string.IsNullOrEmpty(result.Second) ? pend : result.Second, "zh-TW"));
                segments.Add(new TextSegment("日文翻譯", string.IsNullOrEmpty(result.Japanese) ? pend : result.Japanese, "ja-JP"));
            }
            else
            {
                // 外語（英文等）輸入：先以中文為主、原文為後（Hint 與主畫面一致）。
                segments.Add(new TextSegment("外語翻中文",
                    string.IsNullOrEmpty(result.ForeignZh) && result.Pending ? "（翻譯中…）" : result.ForeignZh, "zh-TW"));
                if (includeOriginalForForeign)
                    segments.Add(new TextSegment("原文", result.Original,
                        DetectSpeechLanguage(result.Original)));
            }
            return segments;
        }

        public static void AppendRun(RichTextBox box, string text, float size, bool bold, Color color)
        {
            box.SelectionStart = box.TextLength;
            box.SelectionLength = 0;
            box.SelectionFont = UiFont(size, bold);
            box.SelectionColor = color;
            box.AppendText(text);
        }

        public static void AppendSegment(RichTextBox box, TextSegment segment, bool first,
            float bodySize, float headingSize, List<SegmentMark> marks)
        {
            if (!first) AppendRun(box, "\n", 8f, false, Color.Black); // 段落間斷行 8pt
            string heading = "【" + segment.Title + "】";
            if (marks != null)
            {
                SegmentMark mark = new SegmentMark();
                mark.Segment = segment;
                mark.HeadingStart = box.TextLength;
                mark.HeadingLength = heading.Length;
                marks.Add(mark);
            }
            AppendRun(box, heading, headingSize, true, Color.FromArgb(30, 58, 95));
            AppendRun(box, "\n", 8f, false, Color.Black);
            AppendRun(box, string.IsNullOrEmpty(segment.Content) ? "（無內容）" : segment.Content,
                bodySize, false, Color.Black);
            AppendRun(box, "\n", 8f, false, Color.Black);
        }

        public static void AppendSegment(RichTextBox box, string title, string content, bool first)
        {
            AppendSegment(box, new TextSegment(title, content, DetectSpeechLanguage(content)),
                first, MainBodyFontSize, MainHeadingFontSize, null);
        }

        public static List<SegmentMark> FillSegments(RichTextBox box, List<TextSegment> segments,
            float bodySize, float headingSize)
        {
            List<SegmentMark> marks = new List<SegmentMark>();
            box.Clear();
            for (int i = 0; i < segments.Count; i++)
                AppendSegment(box, segments[i], i == 0, bodySize, headingSize, marks);
            box.SelectionStart = 0;
            try { box.ScrollToCaret(); } catch { }
            return marks;
        }

        // 主畫面翻譯區（內文 9、標題 12，與 Hint 一致），回傳標題位置供發音圖示定位。
        public static List<SegmentMark> FillResult(RichTextBox box, TranslateResult result,
            bool includeOriginalForForeign)
        {
            return FillSegments(box, GetSegments(result, includeOriginalForForeign),
                MainBodyFontSize, MainHeadingFontSize);
        }

        // Hint（內文 9、標題 12），回傳標題位置供發音圖示定位。
        public static List<SegmentMark> FillHintResult(RichTextBox box, TranslateResult result)
        {
            return FillSegments(box, GetSegments(result, true),
                HintBodyFontSize, HintHeadingFontSize);
        }

        public static List<SegmentMark> FillHintMessage(RichTextBox box, string title, string message)
        {
            List<TextSegment> segments = new List<TextSegment>();
            segments.Add(new TextSegment(title, message, "zh-TW"));
            return FillSegments(box, segments, HintBodyFontSize, HintHeadingFontSize);
        }

        // 主畫面翻譯區顯示單一中文訊息（錯誤與解決方案），與 Hint 同步（v3.6.29）。
        public static List<SegmentMark> FillMainMessage(RichTextBox box, string title, string message)
        {
            List<TextSegment> segments = new List<TextSegment>();
            segments.Add(new TextSegment(title, message, "zh-TW"));
            return FillSegments(box, segments, MainBodyFontSize, MainHeadingFontSize);
        }
    }

    // ---------- 發音圖示按鈕（程式繪製喇叭，不依賴 emoji 字型） ----------
    internal sealed class SpeakerButton : Button
    {
        public TextSegment Segment;
        public Color IconColor = Color.FromArgb(31, 42, 55);
        private bool hovering;

        public SpeakerButton()
        {
            Size = new Size(24, 24);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            TabStop = false;
            Text = "";
            Cursor = Cursors.Hand;
            // 不取得鍵盤焦點，避免點發音時搶走目標程式輸入焦點。
            SetStyle(ControlStyles.Selectable, false);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hovering = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hovering = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush bg = new SolidBrush(BackColor))
                g.FillRectangle(bg, ClientRectangle);
            using (Pen border = new Pen(Color.FromArgb(hovering ? 200 : 90, IconColor), 1f))
                g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
            // 喇叭本體
            PointF[] speaker = new PointF[]
            {
                new PointF(3, 9), new PointF(7, 9), new PointF(12, 5),
                new PointF(12, 19), new PointF(7, 15), new PointF(3, 15)
            };
            using (SolidBrush brush = new SolidBrush(IconColor))
                g.FillPolygon(brush, speaker);
            // 聲波弧線
            using (Pen pen = new Pen(IconColor, 1.8f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawArc(pen, 12, 8, 6, 8, -55, 110);
                g.DrawArc(pen, 13, 5, 9, 14, -55, 110);
            }
        }
    }


    // ---------- 齒輪圖示按鈕（程式繪製，不依賴 emoji 字型） ----------
    // 放在 Hint 上緣邊框，點選開啟主程式設定畫面。
    internal sealed class GearButton : Button
    {
        public Color IconColor = Color.FromArgb(31, 42, 55);
        private bool hovering;

        public GearButton()
        {
            Size = new Size(30, 26);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            TabStop = false;
            Text = "";
            Cursor = Cursors.Hand;
            AccessibleName = "開啟設定";
            SetStyle(ControlStyles.Selectable, false);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hovering = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hovering = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush bg = new SolidBrush(BackColor))
                g.FillRectangle(bg, ClientRectangle);
            if (hovering)
            {
                using (Pen border = new Pen(Color.FromArgb(160, IconColor), 1f))
                    g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
            }
            // 齒輪：8 齒外框多邊形 + 中央圓孔（以背景色挖空）
            float cx = Width / 2f;
            float cy = Height / 2f;
            float rOuter = Math.Min(Width, Height) / 2f - 2f;
            float rRoot = rOuter * 0.78f;
            const int teeth = 8;
            List<PointF> points = new List<PointF>();
            for (int i = 0; i < teeth; i++)
            {
                double a = i * Math.PI * 2.0 / teeth;
                double step = Math.PI * 2.0 / teeth;
                // 每齒：齒根 -> 齒尖前 -> 齒尖後 -> 齒根
                double[] angles = new double[] { a, a + step * 0.18, a + step * 0.42, a + step * 0.60 };
                float[] radii = new float[] { rRoot, rOuter, rOuter, rRoot };
                for (int j = 0; j < angles.Length; j++)
                {
                    points.Add(new PointF(
                        cx + (float)(Math.Cos(angles[j]) * radii[j]),
                        cy + (float)(Math.Sin(angles[j]) * radii[j])));
                }
            }
            using (SolidBrush brush = new SolidBrush(IconColor))
                g.FillPolygon(brush, points.ToArray());
            float hole = rOuter * 0.42f;
            using (SolidBrush bg = new SolidBrush(BackColor))
                g.FillEllipse(bg, cx - hole, cy - hole, hole * 2, hole * 2);
            using (Pen pen = new Pen(IconColor, 1.4f))
                g.DrawEllipse(pen, cx - hole, cy - hole, hole * 2, hole * 2);
        }
    }

    // ---------- 離線語音朗讀（Windows 內建語音，不外送文字） ----------
    // v3.4.1 排除「按喇叭沒聲音」：
    // 舊版在選不到對應語言語音、SelectVoiceByHints 失敗、或系統只有 OneCore 語音而
    // System.Speech（SAPI5 桌面語音）看不到可用語音時，可能靜默無聲且無任何回饋。
    // 新版：單一 SpeechSynthesizer 全域保留不釋放；每次朗讀前 SetOutputToDefaultAudioDevice、
    // Volume=100、Rate=0；選語音失敗退回第一個可用語音仍朗讀；System.Speech 無可用語音/
    // 啟動失敗/逾時未開始朗讀時，自動改用 SAPI COM（SpVoice）備援路徑；所有狀態與錯誤
    // 都透過 SpeechStatus/SpeechError 回報到主畫面狀態列，不再靜默吞掉。
    // v3.4.2 排除「日文無法發音、其他語言有聲音」：舊版選不到日文語音時退回第一個
    // 可用語音（通常是中文語音）朗讀日文假名，中文語音會把假名靜默跳過、SpeakStarted
    // 照常觸發，看門狗不會切 SAPI，結果就是日文段完全無聲。新版把 System.Speech 與
    // SAPI 兩邊已安裝語音全部列舉，依 Culture、SAPI token Language LCID 與語音名稱
    // （Haruka/Ayumi 等）辨識語言；有日文語音（任一來源）就用它朗讀，系統真的沒有
    // 日文語音時明確提示安裝路徑，不再靜默無聲。設定區可下拉選中/英/日語音模型。
    // 一個已安裝語音模型（System.Speech 桌面語音或 SAPI token 擇一來源）。
    internal sealed class VoiceOption
    {
        public string Source;    // "System.Speech" 或 "SAPI"
        public string Id;        // System.Speech 語音名稱 / SAPI token Id
        public string Name;      // 顯示名稱
        public string Language;  // 語言標籤，如 zh-TW / ja-JP / en-US（未知為空）
        public string Prefix;    // 語言前綴 zh / en / ja / ko（未知為空）

        public string StoredValue { get { return Source + "|" + Id; } }
        public string Display
        {
            get
            {
                string lang = string.IsNullOrEmpty(Language) ? "語言未知" : Language;
                return Name + "（" + lang + "，" + Source + "）";
            }
        }
    }

    // ---------- Piper 離線神經語音（可選引擎，預設 Windows 語音） ----------
    // 語音包與 piper 執行檔下載後統一放在主程式同目錄 voices/ 子資料夾，
    // 不經 Windows 語音設定。模型來源 HuggingFace rhasspy/piper-voices，
    // 執行檔來源 GitHub rhasspy/piper 2023.11.14-2 piper_windows_amd64.zip。
    internal sealed class PiperVoiceInfo
    {
        public string Prefix; public string ModelId; public string Display;
        public string ModelUrl; public string ConfigUrl; public string SizeNote;
    }

    internal static class PiperService
    {
        public static readonly PiperVoiceInfo[] Catalog = new PiperVoiceInfo[]
        {
            new PiperVoiceInfo { Prefix="zh", ModelId="zh_CN-huayan-medium",
                Display="zh_CN-huayan-medium（中文女聲，約60MB）", SizeNote="約60MB",
                ModelUrl="https://huggingface.co/rhasspy/piper-voices/resolve/v1.0.0/zh/zh_CN/huayan/medium/zh_CN-huayan-medium.onnx",
                ConfigUrl="https://huggingface.co/rhasspy/piper-voices/resolve/v1.0.0/zh/zh_CN/huayan/medium/zh_CN-huayan-medium.onnx.json" },
            new PiperVoiceInfo { Prefix="en", ModelId="en_US-amy-medium",
                Display="en_US-amy-medium（英文女聲，約63MB）", SizeNote="約63MB",
                ModelUrl="https://huggingface.co/rhasspy/piper-voices/resolve/v1.0.0/en/en_US/amy/medium/en_US-amy-medium.onnx",
                ConfigUrl="https://huggingface.co/rhasspy/piper-voices/resolve/v1.0.0/en/en_US/amy/medium/en_US-amy-medium.onnx.json" },
            new PiperVoiceInfo { Prefix="en", ModelId="en_US-lessac-medium",
                Display="en_US-lessac-medium（英文，約63MB）", SizeNote="約63MB",
                ModelUrl="https://huggingface.co/rhasspy/piper-voices/resolve/v1.0.0/en/en_US/lessac/medium/en_US-lessac-medium.onnx",
                ConfigUrl="https://huggingface.co/rhasspy/piper-voices/resolve/v1.0.0/en/en_US/lessac/medium/en_US-lessac-medium.onnx.json" },
            new PiperVoiceInfo { Prefix="ja", ModelId="ja_JP-hi_fi_captain-medium",
                Display="ja_JP-hi_fi_captain-medium（日文，約77MB；需 OpenJTalk，見說明）", SizeNote="約77MB",
                ModelUrl="https://huggingface.co/rhasspy/piper-voices/resolve/main/ja/ja_JP/hi_fi_captain/medium/ja_JP-hi_fi_captain-medium.onnx",
                ConfigUrl="https://huggingface.co/rhasspy/piper-voices/resolve/main/ja/ja_JP/hi_fi_captain/medium/ja_JP-hi_fi_captain-medium.onnx.json" },
        };
        public const string RuntimeUrl =
            "https://github.com/rhasspy/piper/releases/download/2023.11.14-2/piper_windows_amd64.zip";

        public static string VoicesDir
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "voices"); }
        }
        public static string PiperExe
        {
            get
            {
                string[] candidates = {
                    Path.Combine(VoicesDir, "piper", "piper.exe"),
                    Path.Combine(VoicesDir, "piper.exe") };
                foreach (string c in candidates) if (File.Exists(c)) return c;
                return candidates[0];
            }
        }
        public static bool RuntimeInstalled { get { return File.Exists(PiperExe); } }
        public static PiperVoiceInfo Find(string modelId)
        {
            foreach (PiperVoiceInfo v in Catalog)
                if (string.Equals(v.ModelId, modelId, StringComparison.OrdinalIgnoreCase)) return v;
            return null;
        }
        public static string ModelPath(string modelId)
        { return Path.Combine(VoicesDir, modelId + ".onnx"); }
        public static bool IsInstalled(string modelId)
        {
            return !string.IsNullOrEmpty(modelId) && File.Exists(ModelPath(modelId))
                && File.Exists(ModelPath(modelId) + ".json");
        }
        public static string DescribeInstalled()
        {
            List<string> parts = new List<string>();
            parts.Add("Piper 執行檔：" + (RuntimeInstalled ? "已安裝" : "未下載（下載任一語音包時一併下載，約22MB）"));
            foreach (PiperVoiceInfo v in Catalog)
                parts.Add(v.ModelId + "：" + (IsInstalled(v.ModelId) ? "已安裝" : "未下載（" + v.SizeNote + "）"));
            parts.Add("存放位置：" + VoicesDir);
            return string.Join("；", parts.ToArray());
        }

        // 語音包版本紀錄：下載時保存 HuggingFace 回應的 ETag/大小/修改時間，
        // 啟動檢查更新時以 HEAD 比對（模型本身無版號，以雜湊/ETag 判斷）。
        private sealed class RemoteFileInfo
        {
            public string ETag = "";
            public long ContentLength = -1;
            public string LastModified = "";
        }

        private static string VersionFile
        { get { return Path.Combine(VoicesDir, "piper-voice-versions.txt"); } }

        private static Dictionary<string, string> LoadVersionRecords()
        {
            Dictionary<string, string> records = new Dictionary<string, string>();
            try
            {
                if (File.Exists(VersionFile))
                    foreach (string line in File.ReadAllLines(VersionFile))
                    {
                        int eq = line.IndexOf('=');
                        if (eq > 0) records[line.Substring(0, eq)] = line.Substring(eq + 1);
                    }
            }
            catch { }
            return records;
        }

        private static void SaveVersionRecord(string modelId, RemoteFileInfo model,
            RemoteFileInfo config)
        {
            try
            {
                Directory.CreateDirectory(VoicesDir);
                Dictionary<string, string> records = LoadVersionRecords();
                records[modelId] = (model.ETag ?? "") + "|" + model.ContentLength + "|"
                    + (model.LastModified ?? "") + "|" + (config.ETag ?? "") + "|"
                    + config.ContentLength;
                List<string> lines = new List<string>();
                foreach (KeyValuePair<string, string> kv in records)
                    lines.Add(kv.Key + "=" + kv.Value);
                File.WriteAllLines(VersionFile, lines.ToArray());
            }
            catch { }
        }

        private static string NormalizeETag(string etag)
        {
            return (etag ?? "").Trim().Trim('"').ToLowerInvariant();
        }

        private static bool IsSha256(string text)
        {
            if (text == null || text.Length != 64) return false;
            foreach (char c in text)
                if (!((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f'))) return false;
            return true;
        }

        private static string Sha256OfFile(string path)
        {
            using (System.Security.Cryptography.SHA256 sha =
                System.Security.Cryptography.SHA256.Create())
            using (FileStream fs = File.OpenRead(path))
            {
                byte[] hash = sha.ComputeHash(fs);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash) sb.Append(b.ToString("x2", CultureInfo.InvariantCulture));
                return sb.ToString();
            }
        }

        private static RemoteFileInfo HeadFile(string url)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "HEAD";
            req.UserAgent = "AI-translator/3.6.54";
            req.Timeout = 20000;
            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            {
                RemoteFileInfo info = new RemoteFileInfo();
                info.ETag = resp.Headers["X-Linked-ETag"] ?? resp.Headers["ETag"] ?? "";
                info.ContentLength = resp.ContentLength;
                info.LastModified = resp.Headers["Last-Modified"] ?? "";
                return info;
            }
        }

        // 檢查已下載語音包是否有更新（背景執行，不自動下載）：
        // 比對線上 ETag/雜湊與大小，有更新回呼提示訊息，否則回呼 null。
        public static void CheckUpdatesAsync(Action<string> done)
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                string notice = null;
                try
                {
                    Dictionary<string, string> records = LoadVersionRecords();
                    List<string> updates = new List<string>();
                    foreach (PiperVoiceInfo v in Catalog)
                    {
                        if (!IsInstalled(v.ModelId)) continue;
                        RemoteFileInfo remote = HeadFile(v.ModelUrl);
                        string remoteETag = NormalizeETag(remote.ETag);
                        string localPath = ModelPath(v.ModelId);
                        long localSize = new FileInfo(localPath).Length;
                        bool changed = false;
                        string record;
                        if (records.TryGetValue(v.ModelId, out record))
                        {
                            string[] parts = record.Split('|');
                            string savedETag = parts.Length > 0 ? NormalizeETag(parts[0]) : "";
                            if (savedETag.Length > 0 && remoteETag.Length > 0
                                && savedETag != remoteETag) changed = true;
                        }
                        else if (IsSha256(remoteETag))
                        {
                            // 舊安裝無版本紀錄：直接比對本機檔案 SHA-256 與線上雜湊
                            if (Sha256OfFile(localPath) != remoteETag) changed = true;
                            else SaveVersionRecord(v.ModelId, remote, HeadFile(v.ConfigUrl));
                        }
                        if (remote.ContentLength > 0 && remote.ContentLength != localSize)
                            changed = true;
                        if (changed) updates.Add(v.ModelId);
                    }
                    if (updates.Count > 0)
                        notice = "Piper 語音包有更新：" + string.Join("、", updates.ToArray())
                            + "。請在下方點「下載語音包」覆蓋重新下載（不會自動下載）。";
                }
                catch { notice = null; } // 檢查失敗（離線等）安靜略過，不打擾啟動
                if (done != null) done(notice);
            });
        }

        // 下載執行檔（如缺）+ 指定模型，progress(0~100, 訊息)，完成回呼 success/錯誤訊息。
        // 語音包已存在時覆蓋重新下載：先下載到 .part 暫存，全部成功才覆蓋，
        // 失敗不損壞原有語音包。
        public static void DownloadAsync(PiperVoiceInfo voice,
            Action<int, string> progress, Action<bool, string> done)
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    Directory.CreateDirectory(VoicesDir);
                    if (!RuntimeInstalled)
                    {
                        string zip = Path.Combine(VoicesDir, "piper_windows_amd64.zip.part");
                        DownloadFile(RuntimeUrl, zip, delegate(int pct)
                        { if (progress != null) progress(pct / 3, "下載 Piper 執行檔 " + pct + "%…"); });
                        if (progress != null) progress(34, "解壓縮 Piper 執行檔…");
                        ExtractZip(zip, VoicesDir);
                        try { File.Delete(zip); } catch { }
                        if (!RuntimeInstalled)
                            throw new InvalidOperationException("Piper 執行檔解壓後找不到 piper.exe。");
                    }
                    bool overwrite = IsInstalled(voice.ModelId);
                    RemoteFileInfo modelInfo = DownloadFile(voice.ModelUrl,
                        ModelPath(voice.ModelId) + ".part",
                        delegate(int pct)
                        { if (progress != null) progress(34 + pct * 60 / 100,
                            (overwrite ? "覆蓋重新下載 " : "下載 ") + voice.ModelId
                            + " " + pct + "%…"); });
                    RemoteFileInfo configInfo = DownloadFile(voice.ConfigUrl,
                        ModelPath(voice.ModelId) + ".json.part",
                        delegate(int pct)
                        { if (progress != null) progress(94 + pct * 6 / 100, "下載模型設定…"); });
                    if (new FileInfo(ModelPath(voice.ModelId) + ".part").Length == 0)
                        throw new InvalidOperationException("下載的模型檔案為空，已保留原語音包。");
                    MovePart(ModelPath(voice.ModelId) + ".part", ModelPath(voice.ModelId));
                    MovePart(ModelPath(voice.ModelId) + ".json.part", ModelPath(voice.ModelId) + ".json");
                    SaveVersionRecord(voice.ModelId, modelInfo, configInfo);
                    if (done != null) done(true, voice.ModelId
                        + (overwrite ? " 已覆蓋重新下載完成" : " 下載完成")
                        + "，已安裝於 " + VoicesDir);
                }
                catch (Exception ex)
                {
                    AppLog.Error("voice", "Piper 下載失敗 model=" + voice.ModelId, ex);
                    if (done != null) done(false, "Piper 下載失敗：" + ex.Message
                        + "（請確認網路後重試；檔案放在 " + VoicesDir + "）");
                }
            });
        }

        private static void MovePart(string part, string dest)
        {
            // 覆蓋：先把舊檔改名備份，新檔就定位後刪備份；失敗還原舊檔。
            string backup = dest + ".bak";
            try { if (File.Exists(backup)) File.Delete(backup); } catch { }
            bool hadDest = File.Exists(dest);
            if (hadDest) File.Move(dest, backup);
            try
            {
                File.Move(part, dest);
                try { if (File.Exists(backup)) File.Delete(backup); } catch { }
            }
            catch
            {
                try { if (File.Exists(dest)) File.Delete(dest); } catch { }
                if (hadDest && File.Exists(backup)) File.Move(backup, dest);
                throw;
            }
        }

        private static RemoteFileInfo DownloadFile(string url, string dest, Action<int> progress)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.UserAgent = "AI-translator/3.6.54";
            req.Timeout = 60000;
            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            using (Stream input = resp.GetResponseStream())
            using (FileStream output = new FileStream(dest, FileMode.Create, FileAccess.Write))
            {
                RemoteFileInfo info = new RemoteFileInfo();
                info.ETag = resp.Headers["X-Linked-ETag"] ?? resp.Headers["ETag"] ?? "";
                info.ContentLength = resp.ContentLength;
                info.LastModified = resp.Headers["Last-Modified"] ?? "";
                long total = resp.ContentLength;
                long read = 0;
                byte[] buffer = new byte[65536];
                int n;
                while ((n = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    output.Write(buffer, 0, n);
                    read += n;
                    if (progress != null && total > 0)
                        progress((int)Math.Min(100, read * 100 / total));
                }
                if (info.ContentLength <= 0) info.ContentLength = read;
                return info;
            }
        }

        private static void ExtractZip(string zipPath, string destDir)
        {
            // 使用 Windows 內建 Shell 解壓（免額外參考組件）。
            Type shellType = Type.GetTypeFromProgID("Shell.Application");
            if (shellType == null) throw new InvalidOperationException("無法使用系統解壓縮。");
            object shell = Activator.CreateInstance(shellType);
            object zipFolder = shellType.InvokeMember("NameSpace",
                BindingFlags.InvokeMethod, null, shell, new object[] { zipPath });
            object destFolder = shellType.InvokeMember("NameSpace",
                BindingFlags.InvokeMethod, null, shell, new object[] { destDir });
            object items = zipFolder.GetType().InvokeMember("Items",
                BindingFlags.InvokeMethod, null, zipFolder, null);
            // 4=不顯示進度、16=全部覆蓋、1024=不顯示錯誤對話框
            destFolder.GetType().InvokeMember("CopyHere",
                BindingFlags.InvokeMethod, null, destFolder, new object[] { items, 4 | 16 | 1024 });
            // Shell 解壓為非同步，等待 piper.exe 出現（最多 60 秒）。
            for (int i = 0; i < 120; i++)
            {
                if (RuntimeInstalled) return;
                Thread.Sleep(500);
            }
        }
    }

    // ---------- PaddleOCR 離線辨識（v3.6.53，可選引擎，預設 Windows OCR） ----------
    // PP-OCRv5 mobile（det 約4.8MB + rec 約16.5MB + 字典，PaddlePaddle/
    // RapidAI，Apache-2.0）+ ONNX Runtime 1.20.1（Microsoft，MIT）下載至
    // 程式同目錄 ocr/，同 Piper 語音包作法：設定頁下載按鈕+進度、已存在
    // 覆蓋重下（.part 暫存成功才覆蓋）、啟動背景檢查更新只提示不自動下載。
    // 推論以反射載入 ocr/Microsoft.ML.OnnxRuntime.dll（managed）+ 原生
    // onnxruntime.dll，維持單檔 exe、免編譯期參考。截圖只在記憶體，
    // log 只記長度/diag。模型未下載或推論失敗時呼叫端退回 Windows OCR。
    internal static class PaddleOcrService
    {
        public const string OrtVersion = "1.20.1";
        private const string OrtZipUrl =
            "https://github.com/microsoft/onnxruntime/releases/download/v1.20.1/onnxruntime-win-x64-1.20.1.zip";
        private const string OrtManagedUrl =
            "https://api.nuget.org/v3-flatcontainer/microsoft.ml.onnxruntime.managed/1.20.1/microsoft.ml.onnxruntime.managed.1.20.1.nupkg";
        private const string DetUrl =
            "https://www.modelscope.cn/models/RapidAI/RapidOCR/resolve/v3.4.0/onnx/PP-OCRv5/det/ch_PP-OCRv5_mobile_det.onnx";
        private const string RecUrl =
            "https://www.modelscope.cn/models/RapidAI/RapidOCR/resolve/v3.4.0/onnx/PP-OCRv5/rec/ch_PP-OCRv5_rec_mobile_infer.onnx";
        private const string DictUrl =
            "https://www.modelscope.cn/models/RapidAI/RapidOCR/resolve/v3.4.0/paddle/PP-OCRv5/rec/ch_PP-OCRv5_rec_mobile_infer/ppocrv5_dict.txt";

        public static string OcrDir
        { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ocr"); } }
        private static string NativeDll { get { return Path.Combine(OcrDir, "onnxruntime.dll"); } }
        private static string ManagedDll { get { return Path.Combine(OcrDir, "Microsoft.ML.OnnxRuntime.dll"); } }
        private static string DetModel { get { return Path.Combine(OcrDir, "ch_PP-OCRv5_mobile_det.onnx"); } }
        private static string RecModel { get { return Path.Combine(OcrDir, "ch_PP-OCRv5_rec_mobile_infer.onnx"); } }
        private static string DictFile { get { return Path.Combine(OcrDir, "ppocrv5_dict.txt"); } }
        public static bool IsInstalled
        {
            get
            {
                return File.Exists(NativeDll) && File.Exists(ManagedDll)
                    && File.Exists(DetModel) && File.Exists(RecModel)
                    && File.Exists(DictFile);
            }
        }
        public static string DescribeInstalled()
        {
            return "PaddleOCR（PP-OCRv5 mobile，中英日）：" + (IsInstalled
                ? "已安裝" : "未下載（模型約21MB + ONNX Runtime 約65MB，下載後解壓只保留 dll）")
                + "；存放位置：" + OcrDir;
        }

        private static long HeadLength(string url)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "HEAD"; req.UserAgent = "AI-translator/3.6.54"; req.Timeout = 20000;
            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                return resp.ContentLength;
        }

        // 啟動檢查更新：比對 det/rec 線上大小與本機，僅提示不自動下載。
        public static void CheckUpdatesAsync(Action<string> done)
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                string notice = null;
                try
                {
                    if (IsInstalled)
                    {
                        long det = HeadLength(DetUrl), rec = HeadLength(RecUrl);
                        bool changed = (det > 0 && det != new FileInfo(DetModel).Length)
                            || (rec > 0 && rec != new FileInfo(RecModel).Length);
                        if (changed)
                            notice = "PaddleOCR 模型有更新，請在設定頁 OCR 區塊點「下載 PaddleOCR」"
                                + "覆蓋重新下載（不會自動下載）。";
                    }
                }
                catch { notice = null; }
                if (done != null) done(notice);
            });
        }

        public static void DownloadAsync(Action<int, string> progress,
            Action<bool, string> done)
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                string step = "建立 ocr 資料夾";
                try
                {
                    Directory.CreateDirectory(OcrDir);
                    bool overwrite = IsInstalled;
                    string tag = overwrite ? "覆蓋重新下載 " : "下載 ";
                    // 1) ONNX Runtime 原生 zip（約65MB）解壓取 onnxruntime.dll
                    string zip = Path.Combine(OcrDir, "onnxruntime-win-x64.zip.part");
                    step = "下載 ONNX Runtime"; AppLog.Info("paddle-step " + step); DownloadFile(OrtZipUrl, zip, delegate(int pct)
                    { if (progress != null) progress(pct * 55 / 100, tag + "ONNX Runtime " + pct + "%…"); });
                    if (progress != null) progress(56, "解壓縮 ONNX Runtime…");
                    string extractDir = Path.Combine(OcrDir, "ort-extract");
                    step = "解壓 ONNX Runtime"; AppLog.Info("paddle-step " + step); ExtractZipTo(zip, extractDir);
                    string found = FindFile(extractDir, "onnxruntime.dll");
                    if (found == null) throw new InvalidOperationException("ONNX Runtime 解壓後找不到 onnxruntime.dll。");
                    MovePart(found, NativeDll + ".part2");
                    MovePart(NativeDll + ".part2", NativeDll);
                    try { Directory.Delete(extractDir, true); } catch { }
                    try { File.Delete(zip); } catch { }
                    // 2) managed dll（nupkg 為 zip，取 lib 內 dll）
                    string nupkg = Path.Combine(OcrDir, "ort-managed.nupkg.part");
                    step = "下載 ONNX Runtime managed"; AppLog.Info("paddle-step " + step); DownloadFile(OrtManagedUrl, nupkg, delegate(int pct)
                    { if (progress != null) progress(57 + pct * 3 / 100, tag + "ONNX Runtime managed " + pct + "%…"); });
                    string mDir = Path.Combine(OcrDir, "ort-managed-extract");
                    step = "解壓 ONNX Runtime managed"; AppLog.Info("paddle-step " + step); ExtractZipTo(nupkg, mDir);
                    string mFound = FindFile(mDir, "Microsoft.ML.OnnxRuntime.dll");
                    if (mFound == null) throw new InvalidOperationException("managed 套件內找不到 Microsoft.ML.OnnxRuntime.dll。");
                    MovePart(mFound, ManagedDll + ".part2");
                    MovePart(ManagedDll + ".part2", ManagedDll);
                    try { Directory.Delete(mDir, true); } catch { }
                    try { File.Delete(nupkg); } catch { }
                    // 3) det/rec/dict（.part 成功才覆蓋，失敗保留原檔）
                    step = "下載 det 模型"; AppLog.Info("paddle-step " + step); DownloadFile(DetUrl, DetModel + ".part", delegate(int pct)
                    { if (progress != null) progress(60 + pct * 10 / 100, tag + "PP-OCRv5 det 模型 " + pct + "%…"); });
                    step = "下載 rec 模型"; AppLog.Info("paddle-step " + step); DownloadFile(RecUrl, RecModel + ".part", delegate(int pct)
                    { if (progress != null) progress(70 + pct * 25 / 100, tag + "PP-OCRv5 rec 模型 " + pct + "%…"); });
                    step = "下載字典"; AppLog.Info("paddle-step " + step); DownloadFile(DictUrl, DictFile + ".part", delegate(int pct)
                    { if (progress != null) progress(95 + pct * 5 / 100, tag + "字典 " + pct + "%…"); });
                    foreach (string f in new string[] { DetModel, RecModel, DictFile })
                        if (new FileInfo(f + ".part").Length == 0)
                            throw new InvalidOperationException("下載檔案為空：" + Path.GetFileName(f));
                    MovePart(DetModel + ".part", DetModel);
                    MovePart(RecModel + ".part", RecModel);
                    MovePart(DictFile + ".part", DictFile);
                    ResetSessions();
                    if (done != null) done(true, "PaddleOCR " + (overwrite ? "已覆蓋重新下載完成" : "下載完成")
                        + "，已安裝於 " + OcrDir);
                }
                catch (Exception ex)
                {
                    AppLog.Error("program", "PaddleOCR 下載失敗 step=" + step, ex);
                    if (done != null) done(false, "PaddleOCR 下載失敗（步驟：" + step + "）：" + ex.Message
                        + "（請確認網路後重試；檔案放在 " + OcrDir + "）");
                }
            });
        }

        private static string FindFile(string dir, string name)
        {
            try
            {
                foreach (string f in Directory.GetFiles(dir, name, SearchOption.AllDirectories))
                    return f;
            }
            catch { }
            return null;
        }

        private static void ExtractZipTo(string zipPath, string destDir)
        {
            // v3.6.54：改用 .NET ZipArchive 解壓，不再用 Shell COM
            // （Shell 對 .part 副檔名不認 zip，NameSpace/CopyHere 回
            // COM E_FAIL 0x80004005，為 v3.6.53 下載失敗主因）。
            Directory.CreateDirectory(destDir);
            long zipSize = File.Exists(zipPath) ? new FileInfo(zipPath).Length : 0;
            AppLog.Info("paddle-extract start file=" + Path.GetFileName(zipPath)
                + " size=" + zipSize + " dest=" + destDir);
            if (zipSize == 0)
                throw new InvalidOperationException("解壓步驟失敗：壓縮檔為空（"
                    + Path.GetFileName(zipPath) + "），請重新下載。");
            int count = 0; long total = 0;
            using (FileStream fs = new FileStream(zipPath, FileMode.Open, FileAccess.Read))
            using (ZipArchive archive = new ZipArchive(fs, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (string.IsNullOrEmpty(entry.Name)) continue;
                    string dest = Path.GetFullPath(Path.Combine(destDir, entry.FullName));
                    if (!dest.StartsWith(Path.GetFullPath(destDir), StringComparison.OrdinalIgnoreCase))
                        continue; // 防路徑穿越
                    Directory.CreateDirectory(Path.GetDirectoryName(dest));
                    using (Stream input = entry.Open())
                    using (FileStream output = new FileStream(dest, FileMode.Create, FileAccess.Write))
                        input.CopyTo(output);
                    count++; total += entry.Length;
                }
            }
            AppLog.Info("paddle-extract done files=" + count + " bytes=" + total);
            if (count == 0)
                throw new InvalidOperationException("解壓步驟失敗：壓縮檔內無檔案，請重新下載。");
        }

        private static void MovePart(string part, string dest)
        {
            string backup = dest + ".bak";
            try { if (File.Exists(backup)) File.Delete(backup); } catch { }
            bool had = File.Exists(dest);
            if (had) File.Move(dest, backup);
            try
            {
                File.Move(part, dest);
                try { if (File.Exists(backup)) File.Delete(backup); } catch { }
            }
            catch
            {
                try { if (File.Exists(dest)) File.Delete(dest); } catch { }
                if (had && File.Exists(backup)) File.Move(backup, dest);
                throw;
            }
        }

        private static void DownloadFile(string url, string dest, Action<int> progress)
        {
            Exception last = null;
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                try
                {
                    ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                    HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                    req.UserAgent = "AI-translator/3.6.54"; req.Timeout = 120000;
                    req.ReadWriteTimeout = 120000;
                    using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                    using (Stream input = resp.GetResponseStream())
                    using (FileStream output = new FileStream(dest, FileMode.Create, FileAccess.Write))
                    {
                        long total = resp.ContentLength, read = 0;
                        byte[] buffer = new byte[65536]; int n;
                        while ((n = input.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            output.Write(buffer, 0, n); read += n;
                            if (progress != null && total > 0)
                                progress((int)Math.Min(100, read * 100 / total));
                        }
                        AppLog.Info("paddle-download file=" + Path.GetFileName(dest)
                            + " size=" + read + " expected=" + total + " attempt=" + attempt);
                        if (read == 0) throw new IOException("下載內容為空");
                        if (total > 0 && read != total)
                            throw new IOException("下載不完整（" + read + "/" + total + " bytes）");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    last = ex;
                    AppLog.Error("program", "PaddleOCR 下載重試 attempt=" + attempt
                        + " file=" + Path.GetFileName(dest), ex);
                    if (attempt < 3) Thread.Sleep(2000 * attempt);
                }
            }
            throw new InvalidOperationException("下載失敗（重試 3 次）：" + last.Message, last);
        }

        // ---------- 推論（反射 ONNX Runtime managed） ----------
        private static readonly object sessionLock = new object();
        private static object detSession, recSession;
        private static string[] dictChars;
        private static Assembly ortAssembly;

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool SetDllDirectory(string path);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr LoadLibrary(string path);

        private static void ResetSessions()
        {
            lock (sessionLock)
            {
                foreach (object s in new object[] { detSession, recSession })
                { try { IDisposable d = s as IDisposable; if (d != null) d.Dispose(); } catch { } }
                detSession = null; recSession = null; dictChars = null;
            }
        }

        private static bool EnsureSessions(out string diag)
        {
            diag = "";
            lock (sessionLock)
            {
                if (detSession != null && recSession != null && dictChars != null) return true;
                try
                {
                    SetDllDirectory(OcrDir);
                    LoadLibrary(NativeDll);
                    if (ortAssembly == null) ortAssembly = Assembly.LoadFrom(ManagedDll);
                    Type sessionType = ortAssembly.GetType("Microsoft.ML.OnnxRuntime.InferenceSession");
                    detSession = Activator.CreateInstance(sessionType, DetModel);
                    recSession = Activator.CreateInstance(sessionType, RecModel);
                    dictChars = File.ReadAllLines(DictFile, Encoding.UTF8);
                    return true;
                }
                catch (Exception ex)
                {
                    Exception inner = ex;
                    TargetInvocationException tie = ex as TargetInvocationException;
                    if (tie != null && tie.InnerException != null) inner = tie.InnerException;
                    diag = "paddle-init-ex=" + inner.GetType().Name + " " + inner.Message;
                    AppLog.Error("program", "PaddleOCR 初始化失敗 " + diag, inner);
                    detSession = null; recSession = null;
                    return false;
                }
            }
        }

        // 執行 session：input [1,3,H,W] float，回傳輸出 tensor 資料與 dims。
        private static float[] RunSession(object session, float[] input,
            int height, int width, out int[] dims, out string diag)
        {
            dims = null; diag = "";
            // 輸入名稱取 InputMetadata 第一個 key（PP-OCR 為 "x"）
            string inputName = "x";
            try
            {
                object meta = session.GetType().GetProperty("InputMetadata")
                    .GetValue(session, null);
                System.Collections.IDictionary dict = meta as System.Collections.IDictionary;
                if (dict != null)
                    foreach (System.Collections.DictionaryEntry e in dict)
                    { inputName = (string)e.Key; break; }
            }
            catch { }
            Type denseType = ortAssembly.GetType(
                "Microsoft.ML.OnnxRuntime.Tensors.DenseTensor`1")
                .MakeGenericType(typeof(float));
            object tensor = Activator.CreateInstance(denseType,
                new object[] { new int[] { 1, 3, height, width } });
            // DenseTensor.Buffer 為 Memory<float>，經 ToArray 不可寫；
            // 改以索引器逐點填入（框選圖不大，可接受）。
            PropertyInfo indexer = null;
            foreach (PropertyInfo p in denseType.GetProperties())
                if (p.GetIndexParameters().Length == 4) { indexer = p; break; }
            if (indexer == null) { diag = "paddle-tensor-indexer-missing"; return null; }
            int plane = height * width;
            for (int c = 0; c < 3; c++)
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                        indexer.SetValue(tensor, input[c * plane + y * width + x],
                            new object[] { 0, c, y, x });
            Type namedType = ortAssembly.GetType("Microsoft.ML.OnnxRuntime.NamedOnnxValue");
            MethodInfo create = null;
            foreach (MethodInfo m in namedType.GetMethods(BindingFlags.Public | BindingFlags.Static))
                if (m.Name == "CreateFromTensor" && m.IsGenericMethodDefinition)
                { create = m; break; }
            object named = create.MakeGenericMethod(typeof(float))
                .Invoke(null, new object[] { inputName, tensor });
            Array inputs = Array.CreateInstance(namedType, 1);
            inputs.SetValue(named, 0);
            MethodInfo run = null;
            foreach (MethodInfo m in session.GetType().GetMethods())
                if (m.Name == "Run" && m.GetParameters().Length == 1) { run = m; break; }
            object results = run.Invoke(session, new object[] { inputs });
            try
            {
                System.Collections.IEnumerable enumerable =
                    results as System.Collections.IEnumerable;
                object first = null;
                foreach (object item in enumerable) { first = item; break; }
                if (first == null) { diag = "paddle-no-output"; return null; }
                MethodInfo asTensor = null;
                foreach (MethodInfo m in first.GetType().GetMethods())
                    if (m.Name == "AsTensor" && m.IsGenericMethodDefinition)
                    { asTensor = m; break; }
                object outTensor = asTensor.MakeGenericMethod(typeof(float))
                    .Invoke(first, null);
                object dimObj = outTensor.GetType().GetProperty("Dimensions")
                    .GetValue(outTensor, null);
                // Dimensions 為 ReadOnlySpan<int>，反射取 Length/索引
                int rank = (int)dimObj.GetType().GetProperty("Length").GetValue(dimObj, null);
                dims = new int[rank];
                PropertyInfo dimIndexer = null;
                foreach (PropertyInfo p in dimObj.GetType().GetProperties())
                    if (p.GetIndexParameters().Length == 1) { dimIndexer = p; break; }
                long total = 1;
                for (int i = 0; i < rank; i++)
                {
                    dims[i] = (int)dimIndexer.GetValue(dimObj, new object[] { i });
                    total *= dims[i];
                }
                // 以索引器讀出（dims 2~4 維補 0）
                PropertyInfo outIndexer = null;
                foreach (PropertyInfo p in outTensor.GetType().GetProperties())
                    if (p.GetIndexParameters().Length == rank) { outIndexer = p; break; }
                if (outIndexer == null) { diag = "paddle-out-indexer-missing rank=" + rank; return null; }
                float[] data = new float[total];
                int[] idx = new int[rank];
                object[] idxObj = new object[rank];
                for (long n = 0; n < total; n++)
                {
                    long rem = n;
                    for (int i = rank - 1; i >= 0; i--)
                    { idx[i] = (int)(rem % dims[i]); rem /= dims[i]; }
                    for (int i = 0; i < rank; i++) idxObj[i] = idx[i];
                    data[n] = (float)outIndexer.GetValue(outTensor, idxObj);
                }
                return data;
            }
            finally
            {
                try { IDisposable d = results as IDisposable; if (d != null) d.Dispose(); } catch { }
            }
        }

        private static float[] BitmapToTensor(Bitmap bmp, int height, int width)
        {
            using (Bitmap resized = new Bitmap(width, height,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(resized))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.Clear(Color.White);
                    g.DrawImage(bmp, 0, 0, width, height);
                }
                System.Drawing.Imaging.BitmapData data = resized.LockBits(
                    new Rectangle(0, 0, width, height),
                    System.Drawing.Imaging.ImageLockMode.ReadOnly,
                    System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                try
                {
                    int stride = Math.Abs(data.Stride);
                    byte[] bytes = new byte[stride * height];
                    Marshal.Copy(data.Scan0, bytes, 0, bytes.Length);
                    float[] tensor = new float[3 * height * width];
                    int plane = height * width;
                    for (int y = 0; y < height; y++)
                        for (int x = 0; x < width; x++)
                        {
                            int i = y * stride + x * 4; // BGRA
                            tensor[y * width + x] = (bytes[i] / 255f - 0.5f) / 0.5f;
                            tensor[plane + y * width + x] = (bytes[i + 1] / 255f - 0.5f) / 0.5f;
                            tensor[2 * plane + y * width + x] = (bytes[i + 2] / 255f - 0.5f) / 0.5f;
                        }
                    return tensor;
                }
                finally { resized.UnlockBits(data); }
            }
        }

        // det 機率圖 -> 文字框（連通域 + 擴框近似 unclip），座標回原圖。
        private static List<Rectangle> DetectBoxes(Bitmap bmp, out string diag)
        {
            diag = "";
            double scale = 1.0;
            int longSide = Math.Max(bmp.Width, bmp.Height);
            if (longSide > 960) scale = 960.0 / longSide;
            else if (bmp.Height < 64) scale = Math.Min(3.0, 96.0 / Math.Max(1, bmp.Height));
            int w = Math.Max(32, (int)Math.Round(bmp.Width * scale / 32.0) * 32);
            int h = Math.Max(32, (int)Math.Round(bmp.Height * scale / 32.0) * 32);
            float[] input = BitmapToTensor(bmp, h, w);
            int[] dims; string runDiag;
            float[] prob = RunSession(detSession, input, h, w, out dims, out runDiag);
            if (prob == null) { diag = runDiag; return null; }
            int ph = dims.Length >= 3 ? dims[dims.Length - 2] : h;
            int pw = dims.Length >= 2 ? dims[dims.Length - 1] : w;
            bool[] mask = new bool[pw * ph];
            for (int i = 0; i < mask.Length && i < prob.Length; i++)
                mask[i] = prob[i] > 0.3f;
            bool[] seen = new bool[mask.Length];
            List<Rectangle> boxes = new List<Rectangle>();
            int[] stack = new int[mask.Length];
            for (int start = 0; start < mask.Length; start++)
            {
                if (!mask[start] || seen[start]) continue;
                int sp = 0; stack[sp++] = start; seen[start] = true;
                int minX = pw, maxX = 0, minY = ph, maxY = 0, count = 0;
                double scoreSum = 0;
                while (sp > 0)
                {
                    int cur = stack[--sp];
                    int cx = cur % pw, cy = cur / pw;
                    if (cx < minX) minX = cx; if (cx > maxX) maxX = cx;
                    if (cy < minY) minY = cy; if (cy > maxY) maxY = cy;
                    count++; scoreSum += prob[cur];
                    int[] nb = { cur - 1, cur + 1, cur - pw, cur + pw };
                    foreach (int next in nb)
                    {
                        if (next < 0 || next >= mask.Length || seen[next] || !mask[next]) continue;
                        int nx = next % pw;
                        if (Math.Abs(nx - cx) > 1) continue;
                        seen[next] = true; stack[sp++] = next;
                    }
                }
                if (count < 8 || scoreSum / count < 0.5) continue;
                double sx = (double)bmp.Width / pw, sy = (double)bmp.Height / ph;
                int bx = (int)(minX * sx), by = (int)(minY * sy);
                int bw = (int)((maxX - minX + 1) * sx), bh = (int)((maxY - minY + 1) * sy);
                int padX = Math.Max(2, bh / 2), padY = Math.Max(2, bh / 4);
                bx = Math.Max(0, bx - padX); by = Math.Max(0, by - padY);
                bw = Math.Min(bmp.Width - bx, bw + padX * 2);
                bh = Math.Min(bmp.Height - by, bh + padY * 2);
                if (bw >= 4 && bh >= 4) boxes.Add(new Rectangle(bx, by, bw, bh));
            }
            boxes.Sort(delegate(Rectangle a, Rectangle b)
            {
                int dy = a.Y - b.Y;
                if (Math.Abs(dy) > Math.Min(a.Height, b.Height) / 2) return dy;
                return a.X - b.X;
            });
            diag = "detBoxes=" + boxes.Count + " detSize=" + w + "x" + h;
            return boxes;
        }

        private static string RecognizeLine(Bitmap line, out string diag)
        {
            diag = "";
            int h = 48;
            int w = (int)Math.Round(48.0 * line.Width / Math.Max(1, line.Height));
            w = Math.Max(16, Math.Min(960, w));
            float[] input = BitmapToTensor(line, h, w);
            int[] dims; string runDiag;
            float[] logits = RunSession(recSession, input, h, w, out dims, out runDiag);
            if (logits == null) { diag = runDiag; return null; }
            // dims [1,T,C]，CTC greedy：0=blank，1..dict，末=空白字元
            int tSteps = dims.Length >= 2 ? dims[dims.Length - 2] : 0;
            int classes = dims.Length >= 1 ? dims[dims.Length - 1] : 0;
            if (tSteps <= 0 || classes <= 0) { diag = "paddle-rec-dims"; return null; }
            StringBuilder sb = new StringBuilder();
            int prev = 0;
            for (int t = 0; t < tSteps; t++)
            {
                int best = 0; float bestVal = float.MinValue;
                int baseIdx = t * classes;
                for (int c = 0; c < classes; c++)
                {
                    float v = logits[baseIdx + c];
                    if (v > bestVal) { bestVal = v; best = c; }
                }
                if (best != 0 && best != prev)
                {
                    if (best - 1 < dictChars.Length) sb.Append(dictChars[best - 1]);
                    else sb.Append(' ');
                }
                prev = best;
            }
            return sb.ToString().Trim();
        }

        public static string Recognize(Bitmap bitmap, out string diag)
        {
            diag = "";
            if (!IsInstalled) { diag = "paddle-not-installed"; return null; }
            string initDiag;
            if (!EnsureSessions(out initDiag)) { diag = initDiag; return null; }
            try
            {
                lock (sessionLock)
                {
                    string detDiag;
                    List<Rectangle> boxes = DetectBoxes(bitmap, out detDiag);
                    if (boxes == null) { diag = detDiag; return null; }
                    List<string> lines = new List<string>();
                    if (boxes.Count == 0)
                    {
                        string lineDiag;
                        string whole = RecognizeLine(bitmap, out lineDiag);
                        if (!string.IsNullOrWhiteSpace(whole)) lines.Add(whole);
                        diag = "engine=paddle " + detDiag + " whole-image";
                    }
                    else
                    {
                        foreach (Rectangle box in boxes)
                        {
                            using (Bitmap crop = bitmap.Clone(box,
                                System.Drawing.Imaging.PixelFormat.Format32bppArgb))
                            {
                                string lineDiag;
                                string text = RecognizeLine(crop, out lineDiag);
                                if (!string.IsNullOrWhiteSpace(text)) lines.Add(text);
                            }
                        }
                        diag = "engine=paddle " + detDiag + " lines=" + lines.Count;
                    }
                    string joined = string.Join("\n", lines.ToArray()).Trim();
                    return joined.Length > 0 ? joined : null;
                }
            }
            catch (Exception ex)
            {
                Exception inner = ex;
                TargetInvocationException tie = ex as TargetInvocationException;
                if (tie != null && tie.InnerException != null) inner = tie.InnerException;
                diag = "paddle-ex=" + inner.GetType().Name + " " + inner.Message;
                AppLog.Error("program", "PaddleOCR 辨識失敗 " + diag, inner);
                return null;
            }
        }
    }

    internal sealed class SpeechService : IDisposable
    {
        private SpeechSynthesizer synthesizer;
        private Prompt currentPrompt;
        private object sapiVoice;                 // SAPI.SpVoice（COM，晚期繫結）
        private System.Windows.Forms.Timer pollTimer;
        private int generation;
        private bool speaking;
        private bool disposed;
        private bool usingSapi;
        private bool promptStarted;
        private DateTime speakDeadline;
        private TextSegment currentSegment;
        private string currentText = "";
        private bool sapiFallbackTried;
        private string pendingWarning = ""; // 本次朗讀的提醒（未裝該語言語音等），併入狀態顯示

        // 使用者在設定區下拉選定的語音（空字串 = 自動依語言），由 MainForm 同步進來。
        public string SelectedVoiceZh = "";
        public string SelectedVoiceEn = "";
        public string SelectedVoiceJa = "";
        public string VoiceEngine = "Windows"; // Windows（預設）/ Piper
        public string PiperVoiceZh = "zh_CN-huayan-medium";
        public string PiperVoiceEn = "en_US-amy-medium";
        public string PiperVoiceJa = "ja_JP-hi_fi_captain-medium";
        private Process piperProcess;
        private System.Media.SoundPlayer piperPlayer;

        public event Action<bool> SpeakingChanged;
        public event Action<string> SpeechError;
        public event Action<string> SpeechStatus;

        public bool IsSpeaking { get { return speaking; } }

        private SpeechSynthesizer EnsureSynthesizer()
        {
            if (synthesizer == null)
            {
                synthesizer = new SpeechSynthesizer();
                synthesizer.SpeakStarted += OnSpeakStarted;
                synthesizer.SpeakCompleted += OnSpeakCompleted;
            }
            return synthesizer;
        }

        private void EnsurePollTimer()
        {
            if (pollTimer == null)
            {
                pollTimer = new System.Windows.Forms.Timer();
                pollTimer.Interval = 250;
                pollTimer.Tick += OnPollTick;
            }
        }

        private void SetSpeaking(bool value)
        {
            if (speaking == value) return;
            speaking = value;
            Action<bool> handler = SpeakingChanged;
            if (handler != null) handler(value);
        }

        private void ReportError(string message)
        {
            AppLog.Error("voice", message);
            Action<string> handler = SpeechError;
            if (handler != null) handler(message);
        }

        private void ReportStatus(string message)
        {
            Action<string> handler = SpeechStatus;
            if (handler != null) handler(message);
        }

        // 朗讀文字清理：去掉【標題】與 ========== 分隔線，避免把符號唸出來。
        private static string CleanForSpeech(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            string[] lines = text.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
            List<string> kept = new List<string>();
            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (line.Length == 0) continue;
                if (line.Length >= 2 && line[0] == '【' && line[line.Length - 1] == '】') continue;
                bool allEquals = true;
                foreach (char c in line) if (c != '=') { allEquals = false; break; }
                if (allEquals) continue;
                kept.Add(line);
            }
            return string.Join(" ", kept.ToArray()).Trim();
        }

        private static string LanguagePrefix(string language)
        {
            return (language ?? "zh-TW").Split('-')[0].ToLowerInvariant();
        }

        private static string PreferredCulture(string prefix)
        {
            if (prefix == "ja") return "ja-JP";
            if (prefix == "en") return "en-US";
            if (prefix == "ko") return "ko-KR";
            return "zh-TW";
        }

        private static string LanguageDisplayName(string prefix)
        {
            if (prefix == "ja") return "日文";
            if (prefix == "en") return "英文";
            if (prefix == "ko") return "韓文";
            return "中文";
        }

        private string SelectedFor(string prefix)
        {
            if (prefix == "ja") return SelectedVoiceJa ?? "";
            if (prefix == "en") return SelectedVoiceEn ?? "";
            if (prefix == "ko") return "";
            return SelectedVoiceZh ?? "";
        }

        // 由語音名稱辨識語言（Culture/LCID 缺失或不可靠時的輔助判斷）。
        private static string PrefixFromVoiceName(string name)
        {
            string n = (name ?? "").ToLowerInvariant();
            string[] ja = { "haruka", "ayumi", "sayaka", "nanami", "ichiro", "japanese", "日本語", "日本" };
            string[] zh = { "hanhan", "yating", "zhiwei", "kangkang", "yaoyao", "huihui",
                            "tracy", "danny", "chinese", "mandarin", "cantonese", "中文", "國語", "普通話" };
            string[] en = { "zira", "david", "microsoft mark", "eva", "aria", "jenny", "guy", "english" };
            string[] ko = { "heami", "korean", "한국" };
            foreach (string k in ja) if (n.Contains(k)) return "ja";
            foreach (string k in zh) if (n.Contains(k)) return "zh";
            foreach (string k in ko) if (n.Contains(k)) return "ko";
            foreach (string k in en) if (n.Contains(k)) return "en";
            return "";
        }

        // SAPI token Language 屬性：LCID 十六進位字串（可能多個以 ; 分隔，如 "411"、"404;409"）。
        // 取主語言 ID（LCID 低 10 bits）辨識，避免舊版 Contains 子字串誤判。
        private static string PrefixFromSapiLanguage(string attr, out string cultureName)
        {
            cultureName = "";
            if (string.IsNullOrWhiteSpace(attr)) return "";
            string[] parts = attr.Split(new char[] { ';', ',' });
            foreach (string raw in parts)
            {
                int lcid;
                if (!int.TryParse(raw.Trim(), NumberStyles.HexNumber,
                        CultureInfo.InvariantCulture, out lcid)) continue;
                int primary = lcid & 0x3FF;
                string prefix = primary == 0x11 ? "ja"
                    : primary == 0x04 ? "zh"
                    : primary == 0x09 ? "en"
                    : primary == 0x12 ? "ko" : "";
                if (prefix.Length == 0) continue;
                try { cultureName = CultureInfo.GetCultureInfo(lcid).Name; } catch { }
                if (cultureName.Length == 0) cultureName = PreferredCulture(prefix);
                return prefix;
            }
            return "";
        }

        // 列舉全部已安裝語音：System.Speech 桌面語音 + SAPI token（含 OneCore 語音），
        // 依 Culture / LCID / 名稱辨識語言。供下拉選單、自動選取與發音測試共用。
        public List<VoiceOption> GetVoiceCatalog()
        {
            List<VoiceOption> catalog = new List<VoiceOption>();
            try
            {
                SpeechSynthesizer synth = EnsureSynthesizer();
                foreach (InstalledVoice voice in synth.GetInstalledVoices())
                {
                    if (!voice.Enabled) continue;
                    VoiceOption opt = new VoiceOption();
                    opt.Source = "System.Speech";
                    opt.Id = voice.VoiceInfo.Name;
                    opt.Name = voice.VoiceInfo.Name;
                    CultureInfo culture = voice.VoiceInfo.Culture;
                    opt.Language = culture == null ? "" : culture.Name;
                    opt.Prefix = culture == null ? ""
                        : culture.TwoLetterISOLanguageName.ToLowerInvariant();
                    if (opt.Prefix.Length == 0 || opt.Prefix == "iv")
                        opt.Prefix = PrefixFromVoiceName(opt.Name);
                    catalog.Add(opt);
                }
            }
            catch { }
            try
            {
                object voice = EnsureSapiVoice();
                object tokens = ComCall(voice, "GetVoices");
                int count = Convert.ToInt32(ComGet(tokens, "Count"));
                for (int i = 0; i < count; i++)
                {
                    try
                    {
                        object token = ComCall(tokens, "Item", i);
                        string desc = "";
                        try { desc = Convert.ToString(ComCall(token, "GetDescription")); } catch { }
                        string name = "";
                        try { name = Convert.ToString(ComCall(token, "GetAttribute", "Name")); } catch { }
                        if (string.IsNullOrWhiteSpace(name)) name = desc;
                        string id = "";
                        try { id = Convert.ToString(ComGet(token, "Id")); } catch { }
                        if (string.IsNullOrWhiteSpace(id)) id = desc;
                        string langAttr = "";
                        try { langAttr = Convert.ToString(ComCall(token, "GetAttribute", "Language")); } catch { }
                        string cultureName;
                        string prefix = PrefixFromSapiLanguage(langAttr, out cultureName);
                        if (prefix.Length == 0)
                        {
                            prefix = PrefixFromVoiceName(name + " " + desc);
                            if (prefix.Length > 0) cultureName = PreferredCulture(prefix);
                        }
                        VoiceOption opt = new VoiceOption();
                        opt.Source = "SAPI";
                        opt.Id = id;
                        opt.Name = string.IsNullOrWhiteSpace(name) ? id : name;
                        opt.Language = cultureName;
                        opt.Prefix = prefix;
                        bool duplicate = false;
                        foreach (VoiceOption existing in catalog)
                            if (existing.Source == opt.Source && existing.Id == opt.Id)
                                duplicate = true;
                        if (!duplicate) catalog.Add(opt);
                    }
                    catch { }
                }
            }
            catch { }
            return catalog;
        }

        // 各語言可用語音數量與名稱摘要（設定區顯示用）。
        // 精簡摘要（設定區上下捲動顯示）：各語言數量與模型名稱，
        // 每語言最多列 3 個名稱，更多以「等 N 個」表示，完整清單見設定區下拉。
        public string DescribeVoiceCatalog(List<VoiceOption> catalog)
        {
            if (catalog == null) catalog = GetVoiceCatalog();
            List<string> parts = new List<string>();
            string[] prefixes = { "zh", "en", "ja", "ko" };
            foreach (string prefix in prefixes)
            {
                List<string> names = new List<string>();
                foreach (VoiceOption opt in catalog)
                    if (opt.Prefix == prefix) names.Add(opt.Display);
                string part = LanguageDisplayName(prefix) + "語音 " + names.Count + " 個";
                if (names.Count > 0)
                {
                    int show = Math.Min(3, names.Count);
                    part += "：" + string.Join("、", names.GetRange(0, show).ToArray());
                    if (names.Count > show) part += " 等 " + names.Count + " 個（見下拉）";
                }
                else if (prefix == "ja")
                    part += "（未安裝日文語音，請至 Windows「設定 > 時間與語言 > 語音」新增日文）";
                else if (prefix != "ko")
                    part += "（未偵測到，請至 Windows「設定 > 時間與語言 > 語音」安裝）";
                parts.Add(part);
            }
            int other = 0;
            foreach (VoiceOption opt in catalog)
                if (opt.Prefix.Length == 0) other++;
            if (other > 0) parts.Add("其他/語言未知語音 " + other + " 個");
            if (catalog.Count == 0)
                parts.Add("系統未偵測到任何桌面語音，請至 Windows「設定 > 時間與語言 > 語音」安裝中文（台灣）語音。");
            return string.Join("；", parts.ToArray()) + "。";
        }

        private static VoiceOption FindSelected(List<VoiceOption> catalog, string stored)
        {
            if (string.IsNullOrWhiteSpace(stored)) return null;
            string source = null;
            string id = stored.Trim();
            int bar = id.IndexOf('|');
            if (bar >= 0)
            {
                source = id.Substring(0, bar);
                id = id.Substring(bar + 1);
            }
            foreach (VoiceOption opt in catalog)
            {
                if (source != null && !string.Equals(opt.Source, source,
                        StringComparison.OrdinalIgnoreCase)) continue;
                if (string.Equals(opt.Id, id, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(opt.Name, id, StringComparison.OrdinalIgnoreCase))
                    return opt;
            }
            return null;
        }

        // 自動選取：該語言語音中，優先精確地區（zh-TW/ja-JP/en-US），
        // 同級優先 System.Speech；只有 SAPI 有該語言語音時就用 SAPI（日文無聲主因修法）。
        private static VoiceOption BestAutoVoice(List<VoiceOption> catalog, string prefix)
        {
            VoiceOption best = null;
            int bestScore = int.MaxValue;
            string preferred = PreferredCulture(prefix);
            foreach (VoiceOption opt in catalog)
            {
                if (opt.Prefix != prefix) continue;
                int score = (string.Equals(opt.Language, preferred,
                        StringComparison.OrdinalIgnoreCase) ? 0 : 10)
                    + (opt.Source == "System.Speech" ? 0 : 1);
                if (score < bestScore) { bestScore = score; best = opt; }
            }
            return best;
        }

        public void Speak(TextSegment segment)
        {
            if (disposed) return;
            string text = segment == null ? "" : CleanForSpeech(segment.Content);
            if (text.Length == 0)
            {
                ReportError("此段沒有可朗讀的內容（內容為空）。");
                return;
            }
            int myGeneration = ++generation;
            currentSegment = segment;
            currentText = text;
            sapiFallbackTried = false;
            usingSapi = false;
            promptStarted = false;
            pendingWarning = "";
            // 先同步通知暫停 Hint 逾時計時，避免語音啟動前 Hint 先被關閉。
            SetSpeaking(true);
            EnsurePollTimer();
            pollTimer.Stop();

            string prefix = LanguagePrefix(segment.Language);
            if (string.Equals(VoiceEngine, "Piper", StringComparison.OrdinalIgnoreCase)
                && SpeakWithPiper(myGeneration, segment, prefix, text))
                return;
            List<VoiceOption> catalog = GetVoiceCatalog();
            VoiceOption chosen = null;
            string stored = SelectedFor(prefix);
            if (!string.IsNullOrWhiteSpace(stored))
            {
                chosen = FindSelected(catalog, stored);
                if (chosen == null)
                    pendingWarning = "已選的" + LanguageDisplayName(prefix)
                        + "語音目前未偵測到，已退回自動選取。";
            }
            if (chosen == null) chosen = BestAutoVoice(catalog, prefix);
            if (chosen == null)
            {
                // 系統沒有該語言語音：明確提示安裝路徑（不再靜默無聲），
                // 仍以其他可用語音嘗試朗讀。
                string install = prefix == "ja"
                    ? "未安裝日文語音：請到 Windows「設定 > 時間與語言 > 語音」新增日文（日本語）語音後再試；目前先以其他可用語音嘗試朗讀，日文假名可能無聲。"
                    : "未偵測到" + LanguageDisplayName(prefix) + "語音：請到 Windows「設定 > 時間與語言 > 語音」安裝對應語言語音；目前先以其他可用語音嘗試朗讀。";
                pendingWarning = pendingWarning.Length > 0
                    ? pendingWarning + install : install;
                if (catalog.Count > 0) chosen = catalog[0];
            }
            ReportStatus("朗讀中：【" + segment.Title + "】"
                + (chosen != null ? "（語音：" + chosen.Name + "）" : "") + "…"
                + (pendingWarning.Length > 0 ? " 注意：" + pendingWarning : ""));

            if (chosen != null && chosen.Source == "SAPI")
            {
                SpeakWithSapi(myGeneration,
                    "朗讀中：【" + segment.Title + "】（SAPI 語音：" + chosen.Name + "）…",
                    chosen);
                return;
            }
            try
            {
                SpeechSynthesizer synth = EnsureSynthesizer();
                if (chosen == null)
                {
                    SpeakWithSapi(myGeneration,
                        "系統未偵測到可用語音，改用 SAPI 嘗試朗讀…", null);
                    return;
                }
                try { synth.SetOutputToDefaultAudioDevice(); } catch { }
                synth.Volume = 100;
                synth.Rate = 0;
                synth.SpeakAsyncCancelAll(); // 點新段落先停止上一段
                synth.SelectVoice(chosen.Name);
                currentPrompt = synth.SpeakAsync(text);
                if (myGeneration != generation)
                {
                    try { synth.SpeakAsyncCancel(currentPrompt); } catch { }
                    return;
                }
                // 看門狗：2.5 秒內沒有真正開始朗讀（SpeakStarted）就改走 SAPI 備援。
                speakDeadline = DateTime.Now.AddMilliseconds(2500);
                pollTimer.Start();
            }
            catch (Exception ex)
            {
                if (myGeneration != generation) return;
                SpeakWithSapi(myGeneration,
                    "System.Speech 啟動失敗（" + ex.Message + "），改用 SAPI 語音朗讀…",
                    BestAutoVoice(catalog, prefix));
            }
        }


        private string PiperModelFor(string prefix)
        {
            if (prefix == "ja") return PiperVoiceJa ?? "";
            if (prefix == "en") return PiperVoiceEn ?? "";
            return PiperVoiceZh ?? "";
        }

        // Piper 朗讀：piper.exe 合成 wav 後播放。未下載/失敗回 false 改走 Windows 語音並提示。
        private bool SpeakWithPiper(int myGeneration, TextSegment segment, string prefix, string text)
        {
            string modelId = PiperModelFor(prefix);
            if (!PiperService.RuntimeInstalled || !PiperService.IsInstalled(modelId))
            {
                pendingWarning = "Piper " + LanguageDisplayName(prefix) + "語音包尚未下載（"
                    + modelId + "），請到設定區「語音朗讀」點下載；本次先以 Windows 語音朗讀。";
                return false;
            }
            if (prefix == "ja")
            {
                pendingWarning = "Piper 日文模型需要 OpenJTalk 音素處理，獨立 piper.exe 不支援，"
                    + "本次改以 Windows 語音朗讀日文；中文/英文 Piper 可正常使用。";
                return false;
            }
            ReportStatus("朗讀中：【" + segment.Title + "】（Piper 語音：" + modelId + "）…");
            ThreadPool.QueueUserWorkItem(delegate
            {
                string wav = Path.Combine(Path.GetTempPath(),
                    "ai-translator-piper-" + Guid.NewGuid().ToString("N") + ".wav");
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = PiperService.PiperExe;
                    psi.Arguments = "--model \"" + PiperService.ModelPath(modelId)
                        + "\" --output_file \"" + wav + "\"";
                    psi.UseShellExecute = false;
                    psi.CreateNoWindow = true;
                    psi.RedirectStandardInput = true;
                    psi.RedirectStandardError = true;
                    Process proc = Process.Start(psi);
                    piperProcess = proc;
                    byte[] inputBytes = new UTF8Encoding(false).GetBytes(text + "\n");
                    proc.StandardInput.BaseStream.Write(inputBytes, 0, inputBytes.Length);
                    proc.StandardInput.Close();
                    string err = proc.StandardError.ReadToEnd();
                    proc.WaitForExit(60000);
                    if (myGeneration != generation) return;
                    if (!File.Exists(wav) || new FileInfo(wav).Length < 100)
                        throw new InvalidOperationException(
                            string.IsNullOrWhiteSpace(err) ? "Piper 未產生音訊。" : err.Trim());
                    piperPlayer = new System.Media.SoundPlayer(wav);
                    piperPlayer.PlaySync();
                    if (myGeneration != generation) return;
                    ReportStatus("朗讀完成（Piper：" + modelId + "）。");
                    SetSpeaking(false);
                }
                catch (Exception ex)
                {
                    if (myGeneration != generation) return;
                    ReportError("Piper 朗讀失敗：" + ex.Message
                        + " 請確認語音包完整（設定區可重新下載），或改用 Windows 語音。");
                    SetSpeaking(false);
                }
                finally
                {
                    try { if (File.Exists(wav)) File.Delete(wav); } catch { }
                }
            });
            return true;
        }

        private void OnSpeakStarted(object sender, SpeakStartedEventArgs e)
        {
            if (e.Prompt == currentPrompt)
            {
                promptStarted = true;
                SetSpeaking(true);
            }
        }

        private void OnSpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
            if (e.Prompt != currentPrompt) return; // 舊段落被取消的完成事件不影響新段落
            int myGeneration = generation;
            currentPrompt = null;
            if (pollTimer != null) pollTimer.Stop();
            if (e.Error != null && !e.Cancelled)
            {
                SpeakWithSapi(myGeneration,
                    "System.Speech 朗讀中斷（" + e.Error.Message + "），改用 SAPI 語音朗讀…", null);
                return;
            }
            if (!e.Cancelled) ReportStatus("朗讀完成。"
                + (pendingWarning.Length > 0 ? " 提醒：" + pendingWarning : ""));
            SetSpeaking(false);
        }

        private void OnPollTick(object sender, EventArgs e)
        {
            if (disposed) { pollTimer.Stop(); return; }
            if (usingSapi)
            {
                // SAPI 備援：輪詢 RunningState（1=已結束、2=朗讀中）偵測播完。
                if (!SapiIsSpeaking())
                {
                    pollTimer.Stop();
                    usingSapi = false;
                    ReportStatus("朗讀完成。"
                        + (pendingWarning.Length > 0 ? " 提醒：" + pendingWarning : ""));
                    SetSpeaking(false);
                }
                return;
            }
            // System.Speech 看門狗：逾時仍未開始朗讀 -> SAPI 備援。
            if (!promptStarted && currentPrompt != null && DateTime.Now >= speakDeadline)
            {
                pollTimer.Stop();
                int myGeneration = generation;
                try { if (synthesizer != null) synthesizer.SpeakAsyncCancelAll(); } catch { }
                currentPrompt = null;
                SpeakWithSapi(myGeneration, "System.Speech 未開始朗讀，改用 SAPI 語音朗讀…", null);
            }
        }

        // ---------- SAPI COM 備援（SpVoice，晚期繫結，不需 interop 參考） ----------
        private object EnsureSapiVoice()
        {
            if (sapiVoice == null)
            {
                Type type = Type.GetTypeFromProgID("SAPI.SpVoice");
                if (type == null) throw new InvalidOperationException("系統找不到 SAPI 語音元件（SAPI.SpVoice）。");
                sapiVoice = Activator.CreateInstance(type);
            }
            return sapiVoice;
        }

        private static object ComGet(object target, string property)
        {
            return target.GetType().InvokeMember(property,
                BindingFlags.GetProperty, null, target, null);
        }

        private static void ComSet(object target, string property, object value)
        {
            target.GetType().InvokeMember(property,
                BindingFlags.SetProperty, null, target, new object[] { value });
        }

        private static object ComCall(object target, string method, params object[] args)
        {
            return target.GetType().InvokeMember(method,
                BindingFlags.InvokeMethod, null, target, args);
        }

        private void SpeakWithSapi(int myGeneration, string note, VoiceOption preferred)
        {
            if (sapiFallbackTried || myGeneration != generation)
            {
                if (myGeneration == generation)
                {
                    SetSpeaking(false);
                    ReportError("語音朗讀失敗：System.Speech 與 SAPI 都無法朗讀。"
                        + (pendingWarning.Length > 0 ? pendingWarning : "")
                        + "請確認 Windows 已安裝對應語言語音（設定 > 時間與語言 > 語音），"
                        + "並到「設定」頁簽查看語音清單或按發音測試。");
                }
                return;
            }
            sapiFallbackTried = true;
            try
            {
                object voice = EnsureSapiVoice();
                ComSet(voice, "Volume", 100);
                ComSet(voice, "Rate", 0);
                // 選 SAPI 語音 token：優先使用者選定/自動辨識的那個，
                // 其次同語言（LCID 主語言 ID 或名稱辨識），找不到才用預設語音。
                try
                {
                    object tokens = ComCall(voice, "GetVoices");
                    int count = Convert.ToInt32(ComGet(tokens, "Count"));
                    string wantPrefix = LanguagePrefix(
                        currentSegment == null ? "zh-TW" : currentSegment.Language);
                    object chosenToken = null;
                    object languageToken = null;
                    for (int i = 0; i < count; i++)
                    {
                        object token = ComCall(tokens, "Item", i);
                        string desc = "";
                        try { desc = Convert.ToString(ComCall(token, "GetDescription")); } catch { }
                        string name = "";
                        try { name = Convert.ToString(ComCall(token, "GetAttribute", "Name")); } catch { }
                        string id = "";
                        try { id = Convert.ToString(ComGet(token, "Id")); } catch { }
                        if (preferred != null && preferred.Source == "SAPI"
                            && (string.Equals(id, preferred.Id, StringComparison.OrdinalIgnoreCase)
                                || string.Equals(desc, preferred.Id, StringComparison.OrdinalIgnoreCase)
                                || string.Equals(name, preferred.Name, StringComparison.OrdinalIgnoreCase)))
                        {
                            chosenToken = token;
                            break;
                        }
                        if (languageToken == null)
                        {
                            string langAttr = "";
                            try { langAttr = Convert.ToString(ComCall(token, "GetAttribute", "Language")); } catch { }
                            string cultureName;
                            string prefix = PrefixFromSapiLanguage(langAttr, out cultureName);
                            if (prefix.Length == 0)
                                prefix = PrefixFromVoiceName(name + " " + desc);
                            if (prefix == wantPrefix) languageToken = token;
                        }
                    }
                    object tokenToUse = chosenToken != null ? chosenToken : languageToken;
                    if (tokenToUse != null) ComSet(voice, "Voice", tokenToUse);
                }
                catch { }
                usingSapi = true;
                promptStarted = true;
                ReportStatus(note
                    + (pendingWarning.Length > 0 && !note.Contains(pendingWarning)
                        ? " 注意：" + pendingWarning : ""));
                // SVSFlagsAsync(1) | SVSFPurgeBeforeSpeak(2)：非同步朗讀並清除先前佇列。
                ComCall(voice, "Speak", currentText, 3);
                EnsurePollTimer();
                pollTimer.Stop();
                pollTimer.Start();
                SetSpeaking(true);
            }
            catch (Exception ex)
            {
                usingSapi = false;
                if (myGeneration != generation) return;
                SetSpeaking(false);
                ReportError("語音朗讀失敗：" + ex.Message + "。"
                    + (pendingWarning.Length > 0 ? pendingWarning : "")
                    + "請確認 Windows 已安裝對應語言語音（設定 > 時間與語言 > 語音），"
                    + "並到「設定」頁簽查看語音清單或按發音測試。");
            }
        }

        private bool SapiIsSpeaking()
        {
            try
            {
                if (sapiVoice == null) return false;
                object status = ComGet(sapiVoice, "Status");
                int runningState = Convert.ToInt32(ComGet(status, "RunningState"));
                return runningState == 2; // SRSEIsSpeaking
            }
            catch
            {
                return false;
            }
        }

        // 設定區發音測試：回傳各語言可用語音摘要，並以目前選定（或自動）語音朗讀測試句。
        public string TestSpeak(string prefix)
        {
            string summary = string.Equals(VoiceEngine, "Piper", StringComparison.OrdinalIgnoreCase)
                ? PiperService.DescribeInstalled()
                : DescribeVoiceCatalog(GetVoiceCatalog());
            string title, sentence, language;
            if (prefix == "ja")
            {
                title = "發音測試（日文）";
                sentence = "これは AI-translator の音声テストです。聞こえていれば日本語の音声は正常です。";
                language = "ja-JP";
            }
            else if (prefix == "en")
            {
                title = "發音測試（英文）";
                sentence = "This is an AI translator voice test. If you can hear this, English speech is working.";
                language = "en-US";
            }
            else
            {
                title = "發音測試（中文）";
                sentence = "這是 AI-translator 發音測試。如果你聽得到這句話，中文語音朗讀正常。";
                language = "zh-TW";
            }
            Speak(new TextSegment(title, sentence, language));
            return summary;
        }

        public string TestSpeak()
        {
            return TestSpeak("zh");
        }

        public void Stop()
        {
            generation++;
            currentPrompt = null;
            usingSapi = false;
            promptStarted = false;
            if (pollTimer != null) pollTimer.Stop();
            if (synthesizer != null)
            {
                try { synthesizer.SpeakAsyncCancelAll(); } catch { }
            }
            if (sapiVoice != null)
            {
                try { ComCall(sapiVoice, "Speak", "", 3); } catch { } // purge 佇列停止朗讀
            }
            if (piperPlayer != null) { try { piperPlayer.Stop(); } catch { } }
            if (piperProcess != null)
            {
                try { if (!piperProcess.HasExited) piperProcess.Kill(); } catch { }
                piperProcess = null;
            }
            SetSpeaking(false);
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            Stop();
            if (pollTimer != null) { pollTimer.Dispose(); pollTimer = null; }
            if (synthesizer != null)
            {
                try { synthesizer.Dispose(); } catch { }
                synthesizer = null;
            }
            if (sapiVoice != null)
            {
                try
                {
                    if (Marshal.IsComObject(sapiVoice)) Marshal.ReleaseComObject(sapiVoice);
                }
                catch { }
                sapiVoice = null;
            }
        }
    }

    // ---------- Hint 彈窗（黃色對話氣泡，箭頭指向游標，不搶焦點） ----------
    // 造型參考使用者提供的 quick tips 對話框圖（黃色圓角氣泡、深色描邊、半調網點陰影），
    // 以程式繪圖重現，不使用原圖素材；不要燈泡、不要 quick tips 文字。
    internal sealed class HintForm : Form
    {
        private enum TailDir { Left, Right, Up, Down } // 箭頭尖端指向的方向（朝向游標）

        private static readonly Color BubbleFill = Color.FromArgb(255, 194, 28);   // 黃色氣泡
        private static readonly Color BubbleStroke = Color.FromArgb(31, 42, 55);    // 深色描邊
        private static readonly Color TransparentKeyColor = Color.Magenta;

        private const int TailLength = 28;   // 箭頭長度
        private const int ShadowMargin = 12; // 半調網點陰影預留邊距
        private const int CursorGap = 4;     // 箭頭尖端與游標的距離
        private const int CornerRadius = 26;

        private readonly RichTextBox box;
        private readonly Button btnClose;
        private readonly GearButton btnSettings;
        private readonly Label lblCountdown;
        private readonly SpeechService speech;
        private readonly List<SpeakerButton> speakerButtons = new List<SpeakerButton>();
        private readonly ToolTip toolTip = new ToolTip();
        private List<SegmentMark> segmentMarks = new List<SegmentMark>();
        private Rectangle bodyRect;          // 氣泡本體（表單座標）
        private TailDir tailDir = TailDir.Left;
        private Point tailTip;               // 箭頭尖端（表單座標，指向游標）
        private float tailBaseCenter;        // 箭頭基部中心在該邊上的座標
        private readonly System.Windows.Forms.Timer hoverTimer;
        private bool cursorInside;
        // 拖曳移動：按住上緣邊框/標題留白區拖動整個 Hint。
        private bool dragging;
        private Point dragOffset;   // 按下點與表單左上角的偏移（螢幕座標）
        private bool tailHidden;    // 手動拖曳後隱藏箭頭，避免箭頭不再指向游標造成誤導
        public bool IsDragging { get { return dragging; } }
        public event EventHandler CloseClicked;
        // 齒輪按鈕：開啟主程式設定畫面。
        public event EventHandler SettingsClicked;
        // 滑鼠進入/離開 Hint 範圍（true=在範圍內）：MainForm 據此取消倒數／離開後重新完整倒數。
        public event Action<bool> HoverChanged;
        // 拖曳開始/結束（true=拖曳中）：MainForm 據此暫停倒數與 10 秒上限。
        public event Action<bool> DraggingChanged;

        public HintForm(SpeechService speechService)
        {
            speech = speechService;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = TransparentKeyColor;
            TransparencyKey = TransparentKeyColor;
            DoubleBuffered = true;
            Font = FormatUtil.UiFont(FormatUtil.HintBodyFontSize, false);
            Opacity = 0.95;

            btnClose = new Button();
            btnClose.Text = "✕";
            btnClose.Size = new Size(30, 26);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.BackColor = BubbleFill;
            btnClose.ForeColor = BubbleStroke;
            btnClose.Font = FormatUtil.UiFont(10f, false);
            btnClose.TabStop = false;
            btnClose.Click += delegate
            {
                EventHandler handler = CloseClicked;
                if (handler != null) handler(this, EventArgs.Empty);
            };
            Controls.Add(btnClose);

            // 齒輪按鈕：Hint 上緣邊框左側，點選開啟主程式「設定」頁簽；
            // 與右上角倒數秒數/✕ 分開不重疊，hover 提示「開啟設定」。
            btnSettings = new GearButton();
            btnSettings.BackColor = BubbleFill;
            btnSettings.IconColor = BubbleStroke;
            toolTip.SetToolTip(btnSettings, "開啟設定");
            btnSettings.Click += delegate
            {
                EventHandler handler = SettingsClicked;
                if (handler != null) handler(this, EventArgs.Empty);
            };
            Controls.Add(btnSettings);

            // 倒數時間：顯示在右上角離開（✕）按鍵左邊；滑鼠在 Hint 內取消倒數時顯示完整秒數。
            lblCountdown = new Label();
            lblCountdown.Text = "5秒";
            lblCountdown.Size = new Size(44, 26);
            lblCountdown.TextAlign = ContentAlignment.MiddleRight;
            lblCountdown.BackColor = BubbleFill;
            lblCountdown.ForeColor = BubbleStroke;
            lblCountdown.Font = FormatUtil.UiFont(10f, true);
            lblCountdown.TabStop = false;
            Controls.Add(lblCountdown);

            box = new RichTextBox();
            box.ReadOnly = true;
            box.WordWrap = true;
            box.ScrollBars = RichTextBoxScrollBars.Vertical;
            box.BorderStyle = BorderStyle.None;
            box.BackColor = BubbleFill;
            box.Font = FormatUtil.UiFont(FormatUtil.HintBodyFontSize, false);
            box.TabStop = false;
            box.VScroll += delegate { PositionSpeakerButtons(); };
            Controls.Add(box);

            // Hover 偵測：輪詢游標位置判斷是否在氣泡本體範圍內。
            // 用座標判斷而非 MouseEnter/Leave，滑鼠移到子控制項（喇叭按鈕、
            // 文字區、✕）上仍算在 Hint 範圍內，不會誤判離開。
            hoverTimer = new System.Windows.Forms.Timer();
            hoverTimer.Interval = 150;
            hoverTimer.Tick += delegate { CheckHover(); };
            // 拖曳移動：表單表面（上緣留白/邊框）滑鼠事件；子控制項（齒輪/倒數/✕/
            // 喇叭/文字區）各自處理點擊與選字，不會進到這裡，不受影響。
            MouseDown += OnHintMouseDown;
            MouseMove += OnHintMouseMove;
            MouseUp += OnHintMouseUp;
            // 拖曳中失去滑鼠擷取（切換視窗/系統介入）也要結束拖曳，
            // 避免 dragging 旗標卡住讓倒數永久暫停。
            MouseCaptureChanged += delegate { if (!Capture) EndDrag(); };
            VisibleChanged += delegate
            {
                if (Visible)
                {
                    hoverTimer.Start();
                    CheckHover();
                }
                else
                {
                    EndDrag();
                    hoverTimer.Stop();
                    if (cursorInside)
                    {
                        cursorInside = false;
                        Action<bool> handler = HoverChanged;
                        if (handler != null) handler(false);
                    }
                }
            };
        }

        // 滑鼠是否在 Hint 氣泡本體範圍內（含喇叭按鈕/文字區/✕ 所在區域）。
        public bool IsCursorInsideHint()
        {
            if (!Visible) return false;
            Rectangle bodyScreen = RectangleToScreen(bodyRect);
            bodyScreen.Inflate(4, 4);
            return bodyScreen.Contains(Cursor.Position);
        }

        private void CheckHover()
        {
            bool inside = IsCursorInsideHint();
            if (inside == cursorInside) return;
            cursorInside = inside;
            Action<bool> handler = HoverChanged;
            if (handler != null) handler(inside);
        }

        // 可拖曳區：氣泡本體上緣標題留白（文字區上方），避開齒輪（左）與倒數/✕（右）。
        private bool IsDragHandle(Point p)
        {
            if (bodyRect.Width <= 0) return false;
            Rectangle strip = new Rectangle(bodyRect.Left + 44, bodyRect.Top,
                Math.Max(0, bodyRect.Width - 44 - 92), 34);
            return strip.Contains(p);
        }

        private void OnHintMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || !IsDragHandle(e.Location)) return;
            dragging = true;
            dragOffset = new Point(Cursor.Position.X - Left, Cursor.Position.Y - Top);
            Capture = true; // 拖曳中滑鼠移出表單也持續收到移動/放開事件
            Cursor = Cursors.SizeAll;
            Action<bool> handler = DraggingChanged;
            if (handler != null) handler(true);
        }

        private void OnHintMouseMove(object sender, MouseEventArgs e)
        {
            if (!dragging)
            {
                // 停在可拖曳區顯示移動游標，其他位置恢復預設。
                Cursor = IsDragHandle(e.Location) ? Cursors.SizeAll : Cursors.Default;
                return;
            }
            Point cursor = Cursor.Position;
            int x = cursor.X - dragOffset.X;
            int y = cursor.Y - dragOffset.Y;
            // 夾限在游標所在螢幕工作區內，不超出螢幕。
            Rectangle wa = Screen.FromPoint(cursor).WorkingArea;
            x = Math.Max(wa.Left, Math.Min(x, Math.Max(wa.Left, wa.Right - Width)));
            y = Math.Max(wa.Top, Math.Min(y, Math.Max(wa.Top, wa.Bottom - Height)));
            if (x != Left || y != Top)
            {
                Location = new Point(x, y);
                if (!tailHidden)
                {
                    // 已手動移位：箭頭不再指向原游標位置，隱藏箭頭避免誤導。
                    tailHidden = true;
                    Invalidate();
                }
            }
        }

        private void OnHintMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) EndDrag();
        }

        private void EndDrag()
        {
            if (!dragging) return;
            dragging = false;
            Capture = false;
            Cursor = Cursors.Default;
            Action<bool> handler = DraggingChanged;
            if (handler != null) handler(false);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && hoverTimer != null) hoverTimer.Dispose();
            base.Dispose(disposing);
        }

        // 背景透明度：WinForms 子控制項（RichTextBox）不支援背景 alpha，
        // 故以視窗 Opacity 實現；下限 50% 確保文字與發音圖示可讀可點。
        public void SetOpacityPercent(int percent)
        {
            Opacity = Settings.NormalizeHintOpacityPercent(percent) / 100.0;
            btnClose.BackColor = BubbleFill;
            btnSettings.BackColor = BubbleFill;
            btnSettings.Invalidate();
            lblCountdown.BackColor = BubbleFill;
            box.BackColor = BubbleFill;
            foreach (SpeakerButton button in speakerButtons)
                button.BackColor = BubbleFill;
            Invalidate();
        }

        private SpeakerButton GetSpeakerButton(int index)
        {
            while (speakerButtons.Count <= index)
            {
                SpeakerButton button = new SpeakerButton();
                button.BackColor = BubbleFill;
                button.IconColor = BubbleStroke;
                button.Click += delegate
                {
                    if (button.Segment != null && speech != null)
                        speech.Speak(button.Segment);
                };
                speakerButtons.Add(button);
                Controls.Add(button);
            }
            return speakerButtons[index];
        }

        // 發音圖示放在每個【標題】右邊；捲動時跟著標題移動，捲出可視區就隱藏。
        private void PositionSpeakerButtons()
        {
            for (int i = 0; i < segmentMarks.Count; i++) GetSpeakerButton(i);
            for (int i = 0; i < speakerButtons.Count; i++)
            {
                SpeakerButton button = speakerButtons[i];
                if (i >= segmentMarks.Count || segmentMarks[i].Segment == null
                    || string.IsNullOrWhiteSpace(segmentMarks[i].Segment.Content))
                {
                    button.Visible = false;
                    continue;
                }
                SegmentMark mark = segmentMarks[i];
                button.Segment = mark.Segment;
                button.AccessibleName = "朗讀【" + mark.Segment.Title + "】";
                toolTip.SetToolTip(button, "朗讀【" + mark.Segment.Title + "】");
                int charIndex = Math.Min(mark.HeadingStart + mark.HeadingLength,
                    Math.Max(0, box.TextLength - 1));
                Point pos = box.GetPositionFromCharIndex(charIndex);
                int x = box.Left + pos.X + 4;
                int y = box.Top + pos.Y - 2;
                button.Location = new Point(x, y);
                button.Visible = Visible
                    && y + button.Height > box.Top
                    && y < box.Bottom
                    && x + button.Width <= bodyRect.Right - 4;
                if (button.Visible) button.BringToFront();
            }
            lblCountdown.BringToFront();
            btnClose.BringToFront();
            btnSettings.BringToFront();
        }

        public void SetCountdownSeconds(int seconds)
        {
            int value = Math.Max(0, Math.Min(10, seconds));
            string text = value.ToString(CultureInfo.InvariantCulture) + "秒";
            if (lblCountdown.Text != text) lblCountdown.Text = text;
            lblCountdown.Visible = true;
            lblCountdown.BringToFront();
            btnClose.BringToFront();
            btnSettings.BringToFront();
        }

        // 不搶焦點：顯示時不啟動視窗，目標程式輸入焦點保持不變
        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE
                cp.ExStyle |= 0x00000080; // WS_EX_TOOLWINDOW（不進 Alt+Tab）
                return cp;
            }
        }

        public void ShowResult(TranslateResult result)
        {
            segmentMarks = FormatUtil.FillHintResult(box, result);
            ShowAtCursor();
        }

        public void ShowMessage(string title, string message)
        {
            segmentMarks = FormatUtil.FillHintMessage(box, title, message);
            ShowAtCursor();
        }

        // 調整 Hint 背景透明度時（v3.6.21）：Hint 移到主程式視窗邊框旁顯示，
        // 不停留在螢幕邊框。優先貼主視窗右側，其次左側，都放不下才貼齊
        // 主視窗邊框內側；整體夾在工作區內且與螢幕邊緣至少留 8px。
        public void ShowMessageNearWindow(string title, string message, Rectangle anchor)
        {
            segmentMarks = FormatUtil.FillHintMessage(box, title, message);
            Rectangle wa = Screen.FromRectangle(anchor).WorkingArea;
            Size bodySize = MeasureBodySize(wa);
            int bodyW = bodySize.Width;
            int bodyH = bodySize.Height;
            int formW = ShadowMargin * 2 + TailLength + bodyW;
            int formH = ShadowMargin * 2 + bodyH;
            int y = Math.Max(wa.Top + 8,
                Math.Min(anchor.Top + 80, Math.Max(wa.Top + 8, wa.Bottom - formH - 8)));
            Rectangle formRect;
            TailDir chosen;
            Point tip;
            if (anchor.Right + 8 + formW <= wa.Right - 8)
            {
                // 貼主視窗右邊框外側，箭頭向左指向主視窗
                formRect = new Rectangle(anchor.Right + 8, y, formW, formH);
                chosen = TailDir.Left;
                tip = new Point(anchor.Right + 2, y + 80);
            }
            else if (anchor.Left - 8 - formW >= wa.Left + 8)
            {
                // 貼主視窗左邊框外側，箭頭向右指向主視窗
                formRect = new Rectangle(anchor.Left - 8 - formW, y, formW, formH);
                chosen = TailDir.Right;
                tip = new Point(anchor.Left - 2, y + 80);
            }
            else
            {
                // 兩側都放不下：貼齊主視窗右邊框內側顯示，隱藏箭頭，
                // 且不貼螢幕邊框（與工作區邊緣至少留 8px）。
                int x = Math.Max(wa.Left + 8,
                    Math.Min(anchor.Right - formW - 12, wa.Right - formW - 8));
                formRect = new Rectangle(x, y, formW, formH);
                chosen = TailDir.Left;
                tip = new Point(x, y + 80);
                LayoutAndShow(formRect, chosen, tip, bodyW, bodyH, true);
                return;
            }
            LayoutAndShow(formRect, chosen, tip, bodyW, bodyH, false);
        }

        // 已顯示的 Hint 移到主程式視窗邊框旁（調整透明度時用，內容/大小不變）。
        public void MoveNearWindow(Rectangle anchor)
        {
            if (!Visible) return;
            Rectangle wa = Screen.FromRectangle(anchor).WorkingArea;
            int y = Math.Max(wa.Top + 8,
                Math.Min(anchor.Top + 80, Math.Max(wa.Top + 8, wa.Bottom - Height - 8)));
            int x;
            if (anchor.Right + 8 + Width <= wa.Right - 8) x = anchor.Right + 8;
            else if (anchor.Left - 8 - Width >= wa.Left + 8) x = anchor.Left - 8 - Width;
            else x = Math.Max(wa.Left + 8,
                Math.Min(anchor.Right - Width - 12, wa.Right - Width - 8));
            Location = new Point(x, y);
            if (!tailHidden) { tailHidden = true; Invalidate(); }
            BringToFront();
        }

        // 原地更新內容（調整透明度/顯示時間時的預覽 Hint）：不重新定位、不閃爍，
        // 氣泡位置與大小維持，僅換文字並重排發音圖示，調整過程即時反映目前設定值。
        public void UpdateMessageInPlace(string title, string message)
        {
            segmentMarks = FormatUtil.FillHintMessage(box, title, message);
            Invalidate();
            PositionSpeakerButtons();
        }

        // 定位：依游標所在位置選氣泡方向，箭頭尖端指向游標，整體不超出工作區。
        // 游標靠右 -> 氣泡在游標左側、箭頭向右；靠左 -> 氣泡在右側、箭頭向左；
        // 靠下 -> 氣泡在上方、箭頭向下；靠上 -> 氣泡在下方、箭頭向上；四角以偏好順序組合。
        private void ShowAtCursor()
        {
            Point cursor = Cursor.Position;
            Screen screen = Screen.FromPoint(cursor);
            Rectangle wa = screen.WorkingArea;

            // 氣泡寬高隨譯文自動調整：短譯文小氣泡、長譯文在最大寬度內換行增高，
            // 超過最大高度才捲動；量測含內距與箭頭/陰影空間，不超出工作區。
            Size bodySize = MeasureBodySize(wa);
            int bodyW = bodySize.Width;
            int bodyH = bodySize.Height;

            // 候選方向（箭頭指向）：水平偏好依游標在螢幕左/右半，垂直偏好依上/下半
            TailDir horizPref = cursor.X < wa.Left + wa.Width / 2 ? TailDir.Left : TailDir.Right;
            TailDir vertPref = cursor.Y < wa.Top + wa.Height / 2 ? TailDir.Up : TailDir.Down;
            TailDir horizOther = horizPref == TailDir.Left ? TailDir.Right : TailDir.Left;
            TailDir vertOther = vertPref == TailDir.Up ? TailDir.Down : TailDir.Up;
            TailDir[] order = new TailDir[] { horizPref, vertPref, horizOther, vertOther };

            Rectangle formRect = Rectangle.Empty;
            TailDir chosen = horizPref;
            bool found = false;
            foreach (TailDir dir in order)
            {
                Rectangle r = FormRectFor(dir, cursor, wa, bodyW, bodyH);
                if (wa.Contains(r)) { formRect = r; chosen = dir; found = true; break; }
            }
            if (!found)
            {
                // 都放不下（工作區太小）：用水平偏好方向並夾回工作區內
                formRect = FormRectFor(horizPref, cursor, wa, bodyW, bodyH);
                chosen = horizPref;
                int x = Math.Max(wa.Left, Math.Min(formRect.X, wa.Right - formRect.Width));
                int y = Math.Max(wa.Top, Math.Min(formRect.Y, wa.Bottom - formRect.Height));
                formRect = new Rectangle(x, y, formRect.Width, formRect.Height);
            }

            LayoutAndShow(formRect, chosen, cursor, bodyW, bodyH, false);
        }

        // 依表單矩形/箭頭方向/尖端指向點排版氣泡並顯示。
        private void LayoutAndShow(Rectangle formRect, TailDir chosen, Point tipPoint,
            int bodyW, int bodyH, bool hideTail)
        {
            tailDir = chosen;
            tailHidden = hideTail;
            // 氣泡本體在表單內的座標：箭頭那一側多留 TailLength
            int bx = ShadowMargin + (chosen == TailDir.Left ? TailLength : 0);
            int by = ShadowMargin + (chosen == TailDir.Up ? TailLength : 0);
            bodyRect = new Rectangle(bx, by, bodyW, bodyH);

            // 箭頭尖端：朝指向點伸出本體，尖端座標對齊指向點（夾在表單範圍內）
            int relX = tipPoint.X - formRect.X;
            int relY = tipPoint.Y - formRect.Y;
            if (chosen == TailDir.Left)
            {
                tailTip = new Point(ShadowMargin, Clamp(relY, ShadowMargin + 8, formRect.Height - ShadowMargin - 8));
                tailBaseCenter = Clamp(relY, bodyRect.Top + CornerRadius + 18, bodyRect.Bottom - CornerRadius - 18);
            }
            else if (chosen == TailDir.Right)
            {
                tailTip = new Point(formRect.Width - ShadowMargin, Clamp(relY, ShadowMargin + 8, formRect.Height - ShadowMargin - 8));
                tailBaseCenter = Clamp(relY, bodyRect.Top + CornerRadius + 18, bodyRect.Bottom - CornerRadius - 18);
            }
            else if (chosen == TailDir.Up)
            {
                tailTip = new Point(Clamp(relX, ShadowMargin + 8, formRect.Width - ShadowMargin - 8), ShadowMargin);
                tailBaseCenter = Clamp(relX, bodyRect.Left + CornerRadius + 18, bodyRect.Right - CornerRadius - 18);
            }
            else // Down
            {
                tailTip = new Point(Clamp(relX, ShadowMargin + 8, formRect.Width - ShadowMargin - 8), formRect.Height - ShadowMargin);
                tailBaseCenter = Clamp(relX, bodyRect.Left + CornerRadius + 18, bodyRect.Right - CornerRadius - 18);
            }

            Size = formRect.Size;
            Location = formRect.Location;

            // 文字區避開箭頭與圓角：內縮在氣泡本體內，上方留關閉鈕空間
            btnClose.Location = new Point(bodyRect.Right - 36, bodyRect.Top + 6);
            lblCountdown.Location = new Point(bodyRect.Right - 84, bodyRect.Top + 6);
            // 齒輪在上緣邊框左側（內容區上方留白內），不與倒數/✕ 重疊。
            btnSettings.Location = new Point(bodyRect.Left + 8, bodyRect.Top + 4);
            box.Location = new Point(bodyRect.Left + 18, bodyRect.Top + 34);
            box.Size = new Size(bodyRect.Width - 36, bodyRect.Height - 48);

            Invalidate();
            if (!Visible) Show();
            else BringToFront();
            PositionSpeakerButtons();
        }

        // 依箭頭方向算表單矩形（含陰影邊距與箭頭長度），位置以游標為錨點
        private Rectangle FormRectFor(TailDir dir, Point cursor, Rectangle wa, int bodyW, int bodyH)
        {
            int formW, formH, x, y;
            if (dir == TailDir.Left || dir == TailDir.Right)
            {
                formW = ShadowMargin * 2 + TailLength + bodyW;
                formH = ShadowMargin * 2 + bodyH;
                // 箭頭尖端距游標 CursorGap；氣泡垂直大致對齊游標（游標約在氣泡上段）
                x = dir == TailDir.Left ? cursor.X + CursorGap - ShadowMargin
                                        : cursor.X - CursorGap - (formW - ShadowMargin);
                y = cursor.Y - 56;
                y = Math.Max(wa.Top, Math.Min(y, wa.Bottom - formH));
            }
            else
            {
                formW = ShadowMargin * 2 + bodyW;
                formH = ShadowMargin * 2 + TailLength + bodyH;
                x = cursor.X - 72;
                x = Math.Max(wa.Left, Math.Min(x, wa.Right - formW));
                y = dir == TailDir.Up ? cursor.Y + CursorGap - ShadowMargin
                                      : cursor.Y - CursorGap - (formH - ShadowMargin);
            }
            return new Rectangle(x, y, formW, formH);
        }

        private static int Clamp(int v, int lo, int hi)
        {
            if (hi < lo) return lo;
            return Math.Max(lo, Math.Min(v, hi));
        }

        // 依譯文實際排版量測氣泡本體尺寸（Hint 正黑體內文9、【】標題12、斷行8）：
        // 寬度 = 最長一行不換行寬度 + 左右內距，夾在 220~500 且不超過螢幕寬度 1/3；
        // 高度 = 依該寬度換行後的文字高度 + 上下內距，夾在 120~440 且不超過螢幕高度 1/3，超過才捲動。
        private Size MeasureBodySize(Rectangle wa)
        {
            const int padX = 36;        // 左右內距合計（文字區避開圓角）
            const int padY = 48;        // 上（關閉鈕）+ 下內距合計
            int thirdW = Math.Max(220, wa.Width / 3);
            int thirdH = Math.Max(120, wa.Height / 3);
            int maxBodyW = Math.Min(Math.Min(500, thirdW), Math.Max(200, wa.Width - TailLength - ShadowMargin * 2 - 16));
            int maxBodyH = Math.Min(Math.Min(440, thirdH), Math.Max(120, wa.Height - TailLength - ShadowMargin * 2 - 16));
            int maxTextW = Math.Max(120, maxBodyW - padX);

            string text = box.Text ?? "";
            string[] lines = text.Replace("\r\n", "\n").Split('\n');
            int desiredTextW = 0;
            using (Font bodyFont = FormatUtil.UiFont(FormatUtil.HintBodyFontSize, false))
            using (Font headFont = FormatUtil.UiFont(FormatUtil.HintHeadingFontSize, true))
            {
                foreach (string line in lines)
                {
                    if (line.Length == 0) continue;
                    Font f = IsHeadingLine(line) ? headFont : bodyFont;
                    int w = TextRenderer.MeasureText(line, f, new Size(int.MaxValue, int.MaxValue),
                        TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
                    if (IsHeadingLine(line)) w += 32; // 【標題】右邊發音圖示空間
                    if (w > desiredTextW) desiredTextW = w;
                }
                int textW = Math.Min(desiredTextW, maxTextW);
                int bodyW = Math.Max(220, Math.Min(maxBodyW, textW + padX));
                int wrapW = Math.Max(80, bodyW - padX);

                int textH = 0;
                foreach (string line in lines)
                {
                    if (line.Length == 0) { textH += 10; continue; } // 斷行（8pt）
                    if (IsHeadingLine(line))
                    {
                        textH += TextRenderer.MeasureText(line, headFont,
                            new Size(wrapW, int.MaxValue),
                            TextFormatFlags.NoPadding | TextFormatFlags.WordBreak).Height;
                    }
                    else
                    {
                        textH += TextRenderer.MeasureText(line, bodyFont,
                            new Size(wrapW, int.MaxValue),
                            TextFormatFlags.NoPadding | TextFormatFlags.WordBreak).Height;
                    }
                }
                int bodyH = Math.Max(120, Math.Min(maxBodyH, textH + padY + 8));
                return new Size(bodyW, bodyH);
            }
        }

        private static bool IsHeadingLine(string line)
        {
            string t = line.Trim();
            return t.Length >= 2 && t[0] == '【' && t[t.Length - 1] == '】';
        }

        // ---------- 氣泡繪圖 ----------
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = BuildBubblePath(bodyRect, tailHidden ? (TailDir?)null : tailDir, tailTip, tailBaseCenter))
            {
                DrawHalftoneShadow(g, path);
                using (SolidBrush fill = new SolidBrush(BubbleFill))
                    g.FillPath(fill, path);
                DrawInnerHalftone(g, path);
                using (Pen pen = new Pen(BubbleStroke, 3.5f))
                {
                    pen.LineJoin = LineJoin.Round;
                    g.DrawPath(pen, path);
                }
            }
        }

        // 半調網點陰影：氣泡輪廓往右下偏移的帶狀區域點上深色小點（參考圖的網點陰影）
        private void DrawHalftoneShadow(Graphics g, GraphicsPath path)
        {
            using (GraphicsPath shifted = (GraphicsPath)path.Clone())
            using (Matrix m = new Matrix())
            {
                m.Translate(9, 9);
                shifted.Transform(m);
                using (SolidBrush dot = new SolidBrush(Color.FromArgb(160, BubbleStroke)))
                {
                    for (int y = 4; y < Height - 2; y += 7)
                    {
                        for (int x = 4; x < Width - 2; x += 7)
                        {
                            if (shifted.IsVisible(x, y) && !path.IsVisible(x, y))
                                g.FillEllipse(dot, x - 1.4f, y - 1.4f, 2.8f, 2.8f);
                        }
                    }
                }
            }
        }

        // 氣泡內右下角的淡橘色網點點綴（文字區底色相同，不影響閱讀）
        private void DrawInnerHalftone(Graphics g, GraphicsPath path)
        {
            Region oldClip = g.Clip;
            g.SetClip(path);
            using (SolidBrush dot = new SolidBrush(Color.FromArgb(70, 230, 126, 0)))
            {
                int x0 = bodyRect.Left + bodyRect.Width / 2;
                int y0 = bodyRect.Top + bodyRect.Height / 2;
                for (int y = y0; y < bodyRect.Bottom; y += 8)
                    for (int x = x0; x < bodyRect.Right; x += 8)
                        g.FillEllipse(dot, x - 1.2f, y - 1.2f, 2.4f, 2.4f);
            }
            g.Clip = oldClip;
        }

        // 單一輪廓路徑：圓角矩形本體 + 一側尖角箭頭（箭頭基部寬 36，尖端指向游標）
        private static GraphicsPath BuildBubblePath(Rectangle r, TailDir? dir, Point tip, float baseCenter)
        {
            float rad = CornerRadius;
            float halfBase = 18f;
            GraphicsPath p = new GraphicsPath();
            // 上邊（左 -> 右），箭頭朝上時在此插入
            p.AddArc(r.Left, r.Top, rad * 2, rad * 2, 180, 90);
            if (dir == TailDir.Up)
            {
                p.AddLine(baseCenter - halfBase, r.Top, tip.X, tip.Y);
                p.AddLine(tip.X, tip.Y, baseCenter + halfBase, r.Top);
            }
            p.AddLine(r.Right - rad, r.Top, r.Right - rad, r.Top);
            // 右上角 + 右邊（上 -> 下），箭頭朝右時在此插入
            p.AddArc(r.Right - rad * 2, r.Top, rad * 2, rad * 2, 270, 90);
            if (dir == TailDir.Right)
            {
                p.AddLine(r.Right, baseCenter - halfBase, tip.X, tip.Y);
                p.AddLine(tip.X, tip.Y, r.Right, baseCenter + halfBase);
            }
            p.AddLine(r.Right, r.Bottom - rad, r.Right, r.Bottom - rad);
            // 右下角 + 下邊（右 -> 左），箭頭朝下時在此插入
            p.AddArc(r.Right - rad * 2, r.Bottom - rad * 2, rad * 2, rad * 2, 0, 90);
            if (dir == TailDir.Down)
            {
                p.AddLine(baseCenter + halfBase, r.Bottom, tip.X, tip.Y);
                p.AddLine(tip.X, tip.Y, baseCenter - halfBase, r.Bottom);
            }
            p.AddLine(r.Left + rad, r.Bottom, r.Left + rad, r.Bottom);
            // 左下角 + 左邊（下 -> 上），箭頭朝左時在此插入
            p.AddArc(r.Left, r.Bottom - rad * 2, rad * 2, rad * 2, 90, 90);
            if (dir == TailDir.Left)
            {
                p.AddLine(r.Left, baseCenter + halfBase, tip.X, tip.Y);
                p.AddLine(tip.X, tip.Y, r.Left, baseCenter - halfBase);
            }
            p.AddLine(r.Left, r.Top + rad, r.Left, r.Top + rad);
            p.CloseFigure();
            return p;
        }
    }


    // ---------- 監控游標標記（T 圈圈覆蓋層，不碰系統游標） ----------
    // v3.6.37：系統游標替換（SetSystemCursor）多次導致編輯游標 I-beam
    // 看不見，改為完全不碰系統游標。原本 Windows 游標（所有狀態含
    // I-beam、等待動畫、連結手形、調整大小、程式自訂游標）完全不改變、
    // 不重新繪製；只在游標旁邊以透明、置頂、滑鼠穿透的小覆蓋視窗
    // 顯示白底圓圈＋深藍「T」，跟隨游標位置（依目前游標圖形實際
    // 範圍動態偏移到圖形右側外側、至少 +14，完全不覆蓋游標圖形
    // 任何部分；靠螢幕右/下邊緣時改到左/上側外側，徽記不超出螢幕），不遮蓋游標
    // 主體、不搶焦點、不擋點擊。啟用監控顯示、關閉監控隱藏；啟動依
    // INI 同步；主畫面勾選/監控快速鍵/系統匣選單切換皆經
    // SetMonitorEnabled 同步。游標被程式隱藏時（打字/全螢幕影片）
    // 徽記一併隱藏，游標再現時自動恢復。
    // 舊版殘留清除：啟動首次 Apply 時以 SystemParametersInfo
    // (SPI_SETCURSORS) 依使用者游標配置重載一次，清除舊版
    // SetSystemCursor 可能殘留的替換游標；之後不再動系統游標。
    internal static class MonitorCursorIndicator
    {
        private const uint SPI_SETCURSORS = 0x0057;

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool SystemParametersInfo(uint uiAction, uint uiParam,
            IntPtr pvParam, uint fWinIni);

        private static CursorBadgeOverlayForm overlay;
        private static bool legacyCursorsRestored;

        // showBadge=false（設定關閉 T 圈圈，v3.6.47）時覆蓋層完全
        // 不建立、既有覆蓋層直接 Dispose，讓使用者隔離驗證覆蓋層
        // 是否影響框選/UIA；覆蓋層本身滑鼠穿透、不搶焦點，理論上
        // 不影響 UIA 選取讀取，關閉後若框選恢復才代表有關。
        public static bool Apply(bool monitoringEnabled, bool showBadge)
        {
            try
            {
                RestoreLegacyCursorsOnce();
                if (monitoringEnabled && showBadge)
                {
                    if (overlay == null || overlay.IsDisposed)
                        overlay = new CursorBadgeOverlayForm();
                    overlay.ShowBadge();
                }
                else if (!showBadge)
                {
                    if (overlay != null)
                    {
                        if (!overlay.IsDisposed) overlay.Dispose();
                        overlay = null;
                    }
                }
                else if (overlay != null && !overlay.IsDisposed)
                {
                    overlay.HideBadge();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool Restore()
        {
            try
            {
                RestoreLegacyCursorsOnce();
                if (overlay != null)
                {
                    if (!overlay.IsDisposed) overlay.Dispose();
                    overlay = null;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        // 清除舊版（<=v3.6.36）SetSystemCursor 殘留：每程序只做一次。
        private static void RestoreLegacyCursorsOnce()
        {
            if (legacyCursorsRestored) return;
            legacyCursorsRestored = true;
            try { SystemParametersInfo(SPI_SETCURSORS, 0, IntPtr.Zero, 0); }
            catch { }
        }
    }

    // T 圈圈覆蓋層：透明（UpdateLayeredWindow 逐像素 alpha）、置頂、
    // 滑鼠穿透（WS_EX_TRANSPARENT）、不啟用（WS_EX_NOACTIVATE）、
    // 不出現在工作列/Alt-Tab（WS_EX_TOOLWINDOW）的小視窗，只畫
    // 白底圓圈＋深藍 T，跟隨游標。完全不改變系統游標本身。
    internal sealed class CursorBadgeOverlayForm : Form
    {
        private const int BadgeSize = 22;   // 覆蓋視窗邊長（圓圈直徑 20）
        private const int CursorOffset = 14; // 徽記與游標熱點的偏移

        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_TOPMOST = 0x00000008;
        private const int WS_EX_LAYERED = 0x00080000;
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const int WM_NCHITTEST = 0x0084;
        private const int WM_MOUSEACTIVATE = 0x0021;
        private const int HTTRANSPARENT = -1;
        private const int MA_NOACTIVATE = 3;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_SHOWWINDOW = 0x0040;
        private const byte AC_SRC_OVER = 0x00;
        private const byte AC_SRC_ALPHA = 0x01;
        private const uint ULW_ALPHA = 0x00000002;
        private const uint CURSOR_SHOWING = 0x00000001;
        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

        [StructLayout(LayoutKind.Sequential)]
        private struct NativePoint { public int X; public int Y; }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeSize { public int Cx; public int Cy; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct BlendFunction
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct CursorInfo
        {
            public int cbSize;
            public uint flags;
            public IntPtr hCursor;
            public NativePoint ptScreenPos;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool GetCursorInfo(ref CursorInfo pci);

        [StructLayout(LayoutKind.Sequential)]
        private struct IconInfo
        {
            public bool fIcon;
            public int xHotspot;
            public int yHotspot;
            public IntPtr hbmMask;
            public IntPtr hbmColor;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct BitmapInfo
        {
            public int bmType;
            public int bmWidth;
            public int bmHeight;
            public int bmWidthBytes;
            public short bmPlanes;
            public short bmBitsPixel;
            public IntPtr bmBits;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool GetIconInfo(IntPtr hIcon, out IconInfo pIconInfo);

        [DllImport("gdi32.dll", SetLastError = true)]
        private static extern int GetObject(IntPtr hObject, int cbBuffer,
            out BitmapInfo lpvObject);

        [DllImport("gdi32.dll", SetLastError = true)]
        private static extern int GetBitmapBits(IntPtr hbmp, int cbBuffer,
            byte[] lpvBits);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter,
            int x, int y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst,
            ref NativePoint pptDst, ref NativeSize psize, IntPtr hdcSrc,
            ref NativePoint pptSrc, int crKey, ref BlendFunction pblend, uint dwFlags);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll", SetLastError = true)]
        private static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll", SetLastError = true)]
        private static extern bool DeleteDC(IntPtr hDC);

        [DllImport("gdi32.dll", SetLastError = true)]
        private static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll", SetLastError = true)]
        private static extern bool DeleteObject(IntPtr hObject);

        private readonly System.Windows.Forms.Timer followTimer;
        private bool badgeDesired;   // 監控啟用中（游標隱藏時暫時不顯示）
        private Point lastLocation = new Point(int.MinValue, int.MinValue);
        private IntPtr lastCursorHandle = IntPtr.Zero;
        private int cursorGraphicLeft = -CursorOffset;   // 圖形相對熱點左緣
        private int cursorGraphicRight = CursorOffset;   // 圖形相對熱點右緣

        public CursorBadgeOverlayForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            Size = new Size(BadgeSize, BadgeSize);
            // 低延遲跟隨：15ms 輪詢游標位置，位置未變不移動視窗。
            followTimer = new System.Windows.Forms.Timer();
            followTimer.Interval = 15;
            followTimer.Tick += delegate { UpdateBadgePosition(); };
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; } // 顯示時不搶焦點
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_TRANSPARENT | WS_EX_LAYERED
                    | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE | WS_EX_TOPMOST;
                return cp;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_NCHITTEST)
            {
                m.Result = new IntPtr(HTTRANSPARENT); // 滑鼠穿透，不擋點擊
                return;
            }
            if (m.Msg == WM_MOUSEACTIVATE)
            {
                m.Result = new IntPtr(MA_NOACTIVATE); // 不搶焦點
                return;
            }
            base.WndProc(ref m);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Layered 視窗內容由 UpdateLayeredWindow 提供，不自行繪製背景。
        }

        protected override void OnPaint(PaintEventArgs e)
        {
        }

        public void ShowBadge()
        {
            badgeDesired = true;
            UpdateBadgePosition();
            if (!followTimer.Enabled) followTimer.Start();
        }

        public void HideBadge()
        {
            badgeDesired = false;
            followTimer.Stop();
            if (Visible) Hide();
        }

        private void UpdateBadgePosition()
        {
            if (!badgeDesired || IsDisposed) return;
            Point cursorPos;
            IntPtr cursorHandle;
            bool cursorShowing = TryGetCursor(out cursorPos, out cursorHandle);
            if (!cursorShowing)
            {
                // 游標被隱藏（打字/全螢幕影片）時徽記一併隱藏，
                // timer 繼續輪詢，游標再現時自動恢復顯示。
                if (Visible) Hide();
                return;
            }

            // 徽記放在游標圖形右側外側：依目前游標圖形實際像素範圍
            // 動態偏移（圖形右緣 +3，至少 +14），箭頭/I-beam/手形/
            // 調整大小等任何狀態都完全不覆蓋游標圖形任何部分。
            // 靠螢幕右邊緣改到圖形左側外側，靠下邊緣改到上側，
            // 最後夾限在游標所在螢幕範圍內（多螢幕以游標所在螢幕為準）。
            UpdateCursorGraphicBounds(cursorHandle);
            Rectangle bounds = Screen.FromPoint(cursorPos).Bounds;
            int x = cursorPos.X + Math.Max(CursorOffset, cursorGraphicRight + 3);
            int y = cursorPos.Y + CursorOffset;
            if (x + BadgeSize > bounds.Right)
                x = cursorPos.X + Math.Min(-CursorOffset, cursorGraphicLeft - 3) - BadgeSize;
            if (y + BadgeSize > bounds.Bottom) y = cursorPos.Y - CursorOffset - BadgeSize;
            x = Math.Max(bounds.Left, Math.Min(x, bounds.Right - BadgeSize));
            y = Math.Max(bounds.Top, Math.Min(y, bounds.Bottom - BadgeSize));
            Point location = new Point(x, y);

            if (!Visible)
            {
                Location = location;
                lastLocation = location;
                Show(); // ShowWithoutActivation + NOACTIVATE，不搶焦點
                RenderBadge(location);
                return;
            }
            if (location != lastLocation)
            {
                lastLocation = location;
                SetWindowPos(Handle, HWND_TOPMOST, x, y, 0, 0,
                    SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW);
            }
        }

        private static bool TryGetCursor(out Point position, out IntPtr cursorHandle)
        {
            position = Cursor.Position;
            cursorHandle = IntPtr.Zero;
            try
            {
                CursorInfo info = new CursorInfo();
                info.cbSize = Marshal.SizeOf(typeof(CursorInfo));
                if (GetCursorInfo(ref info))
                {
                    position = new Point(info.ptScreenPos.X, info.ptScreenPos.Y);
                    cursorHandle = info.hCursor;
                    return (info.flags & CURSOR_SHOWING) != 0;
                }
            }
            catch { }
            return true; // 查不到時照常顯示，不因偵測失敗消失
        }

        // 計算目前游標圖形實際像素相對熱點的左右範圍（只讀取、不修改
        // 游標），徽記偏移到圖形外側，確保不蓋住游標任何部分。
        // 游標 handle 未變時用快取，不重複掃描。
        private void UpdateCursorGraphicBounds(IntPtr cursorHandle)
        {
            if (cursorHandle == IntPtr.Zero || cursorHandle == lastCursorHandle)
                return;
            lastCursorHandle = cursorHandle;
            // 查不到時用保守偏移（圖形右緣視為 +17，徽記至少 +20）。
            cursorGraphicLeft = -17;
            cursorGraphicRight = 17;
            IconInfo info;
            if (!GetIconInfo(cursorHandle, out info)) return;
            try
            {
                if (info.hbmMask == IntPtr.Zero) return;
                BitmapInfo maskBmp;
                if (GetObject(info.hbmMask, Marshal.SizeOf(typeof(BitmapInfo)),
                    out maskBmp) == 0) return;
                int width = maskBmp.bmWidth;
                int height = info.hbmColor != IntPtr.Zero
                    ? maskBmp.bmHeight : maskBmp.bmHeight / 2;
                if (width <= 0 || height <= 0) return;
                byte[] maskBits = new byte[maskBmp.bmWidthBytes * maskBmp.bmHeight];
                if (GetBitmapBits(info.hbmMask, maskBits.Length, maskBits) == 0)
                    return;

                byte[] colorBits = null;
                int colorStride = 0;
                if (info.hbmColor != IntPtr.Zero)
                {
                    BitmapInfo colorBmp;
                    if (GetObject(info.hbmColor, Marshal.SizeOf(typeof(BitmapInfo)),
                        out colorBmp) != 0 && colorBmp.bmBitsPixel == 32
                        && colorBmp.bmWidth == width && colorBmp.bmHeight == height)
                    {
                        colorStride = colorBmp.bmWidthBytes;
                        colorBits = new byte[colorStride * height];
                        if (GetBitmapBits(info.hbmColor, colorBits.Length,
                            colorBits) == 0) colorBits = null;
                    }
                }

                int minX = width, maxX = -1;
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        bool andBit = (maskBits[y * maskBmp.bmWidthBytes + x / 8]
                            & (0x80 >> (x % 8))) != 0;
                        bool occupied;
                        if (colorBits != null)
                        {
                            occupied = colorBits[y * colorStride + x * 4 + 3] != 0
                                || !andBit;
                        }
                        else if (info.hbmColor != IntPtr.Zero)
                        {
                            occupied = !andBit;
                        }
                        else
                        {
                            bool xorBit = (maskBits[(y + height)
                                * maskBmp.bmWidthBytes + x / 8]
                                & (0x80 >> (x % 8))) != 0;
                            occupied = !(andBit && !xorBit); // 透明以外皆圖形
                        }
                        if (!occupied) continue;
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                    }
                }
                if (maxX >= 0)
                {
                    cursorGraphicLeft = minX - info.xHotspot;
                    cursorGraphicRight = maxX - info.xHotspot + 1;
                }
            }
            catch { }
            finally
            {
                if (info.hbmColor != IntPtr.Zero) DeleteObject(info.hbmColor);
                if (info.hbmMask != IntPtr.Zero) DeleteObject(info.hbmMask);
            }
        }

        // 以逐像素 alpha 把白底圓圈＋深藍 T 寫入 layered 視窗。
        private void RenderBadge(Point location)
        {
            if (!IsHandleCreated) return;
            using (Bitmap bitmap = new Bitmap(BadgeSize, BadgeSize,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    Color darkBlue = Color.FromArgb(255, 25, 72, 140);
                    using (SolidBrush white = new SolidBrush(Color.White))
                        g.FillEllipse(white, 1f, 1f, BadgeSize - 2f, BadgeSize - 2f);
                    using (Pen border = new Pen(darkBlue, 2f))
                        g.DrawEllipse(border, 1f, 1f, BadgeSize - 2f, BadgeSize - 2f);
                    // T 字樣：橫槓＋直槓，深藍粗線，置於圓圈中央。
                    using (Pen tPen = new Pen(darkBlue, 2.6f))
                    {
                        tPen.StartCap = LineCap.Round;
                        tPen.EndCap = LineCap.Round;
                        float center = BadgeSize / 2f;
                        g.DrawLine(tPen, center - 4f, 7f, center + 4f, 7f);
                        g.DrawLine(tPen, center, 7f, center, 15.5f);
                    }
                }

                IntPtr screenDc = GetDC(IntPtr.Zero);
                IntPtr memDc = CreateCompatibleDC(screenDc);
                IntPtr hBitmap = bitmap.GetHbitmap(Color.FromArgb(0));
                IntPtr oldBitmap = SelectObject(memDc, hBitmap);
                try
                {
                    NativePoint dst = new NativePoint { X = location.X, Y = location.Y };
                    NativePoint src = new NativePoint { X = 0, Y = 0 };
                    NativeSize size = new NativeSize { Cx = BadgeSize, Cy = BadgeSize };
                    BlendFunction blend = new BlendFunction
                    {
                        BlendOp = AC_SRC_OVER,
                        BlendFlags = 0,
                        SourceConstantAlpha = 255,
                        AlphaFormat = AC_SRC_ALPHA
                    };
                    UpdateLayeredWindow(Handle, screenDc, ref dst,
                        ref size, memDc, ref src, 0, ref blend, ULW_ALPHA);
                }
                finally
                {
                    SelectObject(memDc, oldBitmap);
                    DeleteObject(hBitmap);
                    DeleteDC(memDc);
                    ReleaseDC(IntPtr.Zero, screenDc);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                followTimer.Stop();
                followTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // ---------- 主視窗 ----------
    internal sealed class MainForm : Form
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool AddClipboardFormatListener(IntPtr hwnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

        // ---------- 框選監控（WH_MOUSE_LL 全域滑鼠低階 hook） ----------
        // 只偵測滑鼠按下/拖曳/放開位置與時間，不側錄鍵盤內容；
        // v3.6.48 判定框選放開後立即備份原始剪貼簿、模擬 Ctrl+C
        // 複製框選文字翻譯、還原剪貼簿；失敗才 UIA／原生／WM_COPY／OCR。
        private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn,
            IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode,
            IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        private static extern IntPtr WindowFromPoint(POINT point);

        [DllImport("user32.dll")]
        private static extern IntPtr GetAncestor(IntPtr hwnd, uint gaFlags);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        // v3.6.51：前景不一致時把框選根視窗帶到前景再送 Ctrl+C。
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool BringWindowToTop(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool AttachThreadInput(uint idAttach,
            uint idAttachTo, bool fAttach);

        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentThreadId();

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd,
            StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern IntPtr GetTopWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left; public int Top; public int Right; public int Bottom; }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg,
            IntPtr wParam, IntPtr lParam, uint fuFlags, uint uTimeout, out IntPtr lpdwResult);

        // WM_GETTEXT/CB_GETLBTEXT/LB_GETTEXT 用 StringBuilder overload：
        // 系統跨程序封送緩衝，不需在目標程序配置記憶體（v3.6.42）。
        [DllImport("user32.dll", EntryPoint = "SendMessageTimeoutW",
            CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg,
            IntPtr wParam, StringBuilder lParam, uint fuFlags, uint uTimeout,
            out IntPtr lpdwResult);

        // ---------- 框選多策略讀取 P/Invoke（v3.6.42） ----------
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumChildWindows(IntPtr hWndParent,
            EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern IntPtr GetParent(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsChild(IntPtr hWndParent, IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool GetGUIThreadInfo(uint idThread,
            ref GUITHREADINFO lpgui);

        [StructLayout(LayoutKind.Sequential)]
        private struct GUITHREADINFO
        {
            public uint cbSize;
            public uint flags;
            public IntPtr hwndActive;
            public IntPtr hwndFocus;
            public IntPtr hwndCapture;
            public IntPtr hwndMenuOwner;
            public IntPtr hwndMoveSize;
            public IntPtr hwndCaret;
            public RECT rcCaret;
        }

        [DllImport("user32.dll")]
        private static extern uint GetClipboardSequenceNumber();

        // Ctrl+C 優先流程（v3.6.44 新增、v3.6.48 提前為主流程）：
        // 框選放開當下 SendInput 送 Ctrl+C 到前景視窗（即框選程式）
        // 觸發其複製，再讀剪貼簿翻譯並還原原內容。
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs,
            INPUT[] pInputs, int cbSize);

        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint type;
            public InputUnion U;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct InputUnion
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
            [FieldOffset(0)] public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        private const uint INPUT_KEYBOARD = 1;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        private const uint KEYEVENTF_SCANCODE = 0x0008;
        // v3.6.49：Ctrl+C 改以掃描碼送鍵（部分 Chromium/Electron
        // 程式對虛擬鍵碼合成事件不觸發複製，掃描碼較接近實體鍵盤）。
        private const ushort SCAN_CONTROL = 0x1D;
        private const ushort SCAN_C = 0x2E;
        private const int VK_CONTROL = 0x11;
        private const int VK_SHIFT = 0x10;
        private const int VK_MENU = 0x12;   // Alt
        private const int VK_LWIN = 0x5B;
        private const int VK_RWIN = 0x5C;
        private const int VK_C = 0x43;

        // Scintilla/RichEdit/ListBox 的指標參數訊息不能傳本程序指標：
        // 必須在目標程序 VirtualAllocEx 配置緩衝、ReadProcessMemory 讀回。
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint dwDesiredAccess,
            bool bInheritHandle, uint dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr VirtualAllocEx(IntPtr hProcess,
            IntPtr lpAddress, UIntPtr dwSize, uint flAllocationType,
            uint flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool VirtualFreeEx(IntPtr hProcess,
            IntPtr lpAddress, UIntPtr dwSize, uint dwFreeType);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadProcessMemory(IntPtr hProcess,
            IntPtr lpBaseAddress, byte[] lpBuffer, UIntPtr nSize,
            out UIntPtr lpNumberOfBytesRead);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        [DllImport("user32.dll")]
        private static extern uint GetDoubleClickTime();

        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int nIndex);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int X; public int Y; }

        [StructLayout(LayoutKind.Sequential)]
        private struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        private const int WH_MOUSE_LL = 14;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_LBUTTONUP = 0x0202;
        private const int WM_MOUSEMOVE = 0x0200;
        private const int WM_NCHITTEST = 0x0084;
        private const int HTCLIENT = 1;
        private const uint LLMHF_INJECTED = 0x00000001;
        private const uint GA_ROOT = 2;
        private const uint GA_ROOTOWNER = 3; // v3.6.52 UIA 焦點歸屬判定
        private const uint GW_HWNDNEXT = 2;
        private const uint SMTO_ABORTIFHUNG = 0x0002;
        private const int SM_CXDOUBLECLK = 36;
        private const int SM_CYDOUBLECLK = 37;
        private const int SelectionDragThresholdPx = 8; // 拖曳位移超過 8px 才判定框選

        // 框選多策略訊息常數（v3.6.42）
        private const uint WM_GETTEXT = 0x000D;
        private const uint WM_GETTEXTLENGTH = 0x000E;
        private const uint WM_COPY = 0x0301;
        private const uint EM_GETSEL = 0x00B0;
        private const uint EM_EXGETSEL = 0x0434;
        private const uint CB_GETEDITSEL = 0x0140;
        private const uint CB_GETCURSEL = 0x0147;
        private const uint CB_GETLBTEXT = 0x0148;
        private const uint CB_GETLBTEXTLEN = 0x0149;
        private const uint LB_GETCURSEL = 0x0188;
        private const uint LB_GETTEXT = 0x0189;
        private const uint LB_GETTEXTLEN = 0x018A;
        private const uint LB_GETSELCOUNT = 0x0190;
        private const uint LB_GETSELITEMS = 0x0191;
        private const uint SCI_GETCODEPAGE = 2137;
        private const uint SCI_GETSELECTIONSTART = 2143;
        private const uint SCI_GETSELECTIONEND = 2145;
        private const uint SCI_GETSELTEXT = 2161;
        private const uint PROCESS_VM_OPERATION = 0x0008;
        private const uint PROCESS_VM_READ = 0x0010;
        private const uint PROCESS_QUERY_INFORMATION = 0x0400;
        private const uint MEM_COMMIT = 0x1000;
        private const uint MEM_RESERVE = 0x2000;
        private const uint MEM_RELEASE = 0x8000;
        private const uint PAGE_READWRITE = 0x04;
        private const int MaxSelectionBytes = 2 * 1024 * 1024; // 框選讀取上限 2MB

        private const int WM_HOTKEY = 0x0312;
        private const int WM_CLIPBOARDUPDATE = 0x031D;
        private const int EscHotkeyId = 2;
        private const int MonitorHotkeyId = 3;
        private const uint MOD_NOREPEAT = 0x4000;
        private const uint MOD_ALT = 0x0001;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private const uint MOD_WIN = 0x0008;
        private const uint VK_ESCAPE = 0x1B;

        private readonly Settings settings;
        private bool translating;
        private bool loadingUi;
        private bool explicitExit;
        private bool clipboardListenerAdded;
        private bool escRegistered;
        private bool monitorHotkeyRegistered;
        private string registeredMonitorHotkey = "";
        private bool recordingHotkey;
        private string lastCopyText = "";
        private string lastProcessedText = null;   // 同一內容不重複翻譯
        private TranslateResult lastResult = null; // 同內容再複製時重秀 Hint，不重打 API
        private string pendingText = null;         // （保留相容）最新內容優先改以世代序號 supersede
        private int translateGeneration;           // 最新內容優先：舊翻譯結果直接丟棄
        private readonly Dictionary<string, TranslateResult> resultCache =
            new Dictionary<string, TranslateResult>(); // 譯文快取（相同文字立即顯示）
        private readonly List<string> resultCacheOrder = new List<string>();
        private string selfCopiedText = null;      // 程式自己放入剪貼簿的譯文（抑制監控）
        private DateTime suppressUntil = DateTime.MinValue;
        // Ctrl+C 優先／WM_COPY 備援（v3.6.42/v3.6.44/v3.6.48）：備份還原期間抑制
        // 剪貼簿監控，避免把讀到的選取文字或還原的原內容誤觸發翻譯（UTC）。
        private DateTime suppressClipboardMonitorUntil = DateTime.MinValue;

        private TabControl tabs;
        private TabPage tabMain;
        private TabPage tabSettings;
        private Label lblStatus;
        private Label lblMonitorHint;
        private CheckBox chkMonitor;
        private TextBox txtOriginal;
        private RichTextBox rtbTranslation;
        private SpeakerButton btnOriginalSpeaker;
        private Button btnCopyResult;

        private CheckBox chkAutoStart;
        private CheckBox chkAutoMinimize;
        private CheckBox chkStartMinimized;
        private NumericUpDown numLogoSeconds;
        private CheckBox chkSelectionAutoCopy;
        private CheckBox chkShowCursorBadge;
        private ComboBox cmbEngine;
        private TextBox txtGeminiKey;
        private ComboBox cmbGeminiModel;
        private TextBox txtLibreEndpoint;
        private TextBox txtLibreKey;
        private Label lblGeminiKey;
        private Label lblGeminiModel;
        private Label lblLibreEndpoint;
        private Label lblLibreKey;
        private TextBox txtMonitorHotkey;
        private Button btnRecordHotkey;
        private NumericUpDown numHintSeconds;
        private TrackBar trkHintOpacity;
        private Label lblHintOpacityValue;
        private ComboBox cmbVoiceZh;
        private ComboBox cmbVoiceEn;
        private ComboBox cmbVoiceJa;
        private bool voiceDropdownsLoaded;
        private Label lblVoiceInfo;
        private ComboBox cmbVoiceEngine;
        private ComboBox cmbPiperZh;
        private ComboBox cmbPiperEn;
        private ComboBox cmbPiperJa;
        private Label lblPiperInfo;
        private ComboBox cmbOcrEngine;
        private Label lblOcrInfo;
        private Button btnDownloadPaddle;
        private string ocrUpdateNotice = "";
        private bool ocrUpdateChecked;
        private string piperUpdateNotice = ""; // 啟動檢查到的語音包更新提示（顯示於 Piper 狀態區）
        private bool piperUpdateChecked;
        // 語音引擎欄位啟用邏輯（v3.6.19）：選 Windows 時 Piper 控制全部 Disabled，
        // 選 Piper 時 Windows 語音控制全部 Disabled；發音測試按鈕測目前引擎，兩邊皆可用。
        private readonly List<Control> piperSettingControls = new List<Control>();
        private readonly List<Control> windowsVoiceSettingControls = new List<Control>();
        private readonly HashSet<Button> piperDownloadingButtons = new HashSet<Button>();

        // 框選監控狀態（hook delegate 必須保持參考，避免被 GC 回收）
        private IntPtr mouseHookHandle = IntPtr.Zero;
        private LowLevelMouseProc mouseHookProc;
        private bool mouseLeftDown;
        private Point mouseDownPoint;
        private int mouseMaxExcursion;          // 本次按下期間最大位移
        private IntPtr mouseDownRootWindow;     // 按下時所在視窗（根視窗）
        private bool mouseDownEligible;         // 按下位置可判定框選（非本程式/非捲軸標題列等）
        private DateTime lastClickUpTime = DateTime.MinValue;
        private Point lastClickUpPoint;
        private System.Windows.Forms.Timer selectionCopyTimer;
        private System.Windows.Forms.Timer selectionHookWatchdogTimer; // hook 自我修復巡檢
        private DateTime mouseHookInstalledUtc = DateTime.MinValue;
        private int selectionGeneration;        // 去抖動：只處理最後一次框選
        private IntPtr pendingSelectionRoot;
        private Point pendingSelectionDownPoint; // 框選按下位置（延後判定資格用）
        private Point pendingSelectionPoint;    // 框選放開位置（UIA FromPoint 用）
        private DateTime lastSelectionFailNoticeUtc = DateTime.MinValue;
        private bool selectionHookWarned;

        private NotifyIcon trayIcon;
        private bool startupHiddenPending; // 開啟時自動縮小：攔截第一次顯示，主畫面不出現
        private bool startupInitialized;   // 啟動初始化（剪貼簿監控/快速鍵/hook）只做一次
        private ToolStripMenuItem trayMonitorItem;
        private HintForm hintForm;
        private System.Windows.Forms.Timer debounceTimer;
        private System.Windows.Forms.Timer hintTimer;
        private double hintRemainingMs;      // 倒數剩餘（暫停條件見 OnHintTimerTick）
        private double hintMaxRemainingMs;   // 最長顯示剩餘（上限 10 秒；發音/調整時暫停）
        private DateTime hintLastTickUtc = DateTime.MinValue;
        private Point hintLastCursorPosition;
        private bool hintSpeaking;
        private bool hintHovering; // 滑鼠停留在 Hint 範圍內：取消倒數與 10 秒上限，直到離開
        private bool hintWasInside; // 上一次判定的滑鼠位置，用於偵測進入/離開 Hint 的轉換
        private bool hintIsPreview; // 目前 Hint 為調整透明度/時間用的預覽（Esc 不放剪貼簿）
        private bool adjustingHintOpacity; // 正在調整 Hint 背景透明度：不逾時關閉
        private bool adjustingHintSeconds; // 正在調整 Hint 顯示時間：不逾時關閉
        private bool hintSettingsPause; // 由 Hint 齒輪開啟設定期間：暫停倒數與 10 秒上限
        private bool hintDragging; // 拖曳移動 Hint 中：暫停倒數與 10 秒上限
        private bool hintFocusLost; // 倒數已啟動（滑鼠在 Hint 外移動/點外/切換前景/離開 Hint）：靜止也持續倒數、不重置
        private DateTime hintLastAdjustUtc = DateTime.MinValue; // 最後一次調整透明度/時間的時刻（調整暫停租約）
        private bool hintOutsideClickPending; // hook 偵測到點擊 Hint 外，交給 timer 處理
        private IntPtr hintForegroundRoot = IntPtr.Zero; // Hint 出現/上次確認時的前景根視窗
        private bool HintAdjusting { get { return adjustingHintOpacity || adjustingHintSeconds; } }
        private readonly SpeechService speech = new SpeechService();
        private readonly List<SpeakerButton> mainSpeakerButtons = new List<SpeakerButton>();
        private readonly ToolTip mainToolTip = new ToolTip();
        private List<SegmentMark> mainSegmentMarks = new List<SegmentMark>();

        // 語音下拉選項（Value 空字串 = 自動依語言）。
        private sealed class VoiceComboItem
        {
            public string Value;
            public string Text;
            public override string ToString() { return Text; }
        }

        public MainForm()
        {
            settings = Settings.Load();
            Program.LogoDisplaySeconds = settings.LogoDisplaySeconds;
            // 程式啟用時監控一律啟用（v3.6.38，Settings.Load 已強制並寫回
            // INI），立即同步 T 圈圈覆蓋層顯示。完全不碰系統游標，
            // 啟動首次另以 SPI_SETCURSORS 清除舊版替換游標殘留。
            MonitorCursorIndicator.Apply(settings.MonitorClipboard, settings.ShowCursorBadge);
            startupHiddenPending = settings.StartMinimizedToTray;
            BuildUi();
            BuildTray();
            hintForm = new HintForm(speech);
            hintForm.SetOpacityPercent(settings.HintOpacityPercent);
            hintForm.CloseClicked += delegate { DismissHint(false); };
            hintForm.SettingsClicked += delegate { OpenSettingsFromHint(); };
            hintForm.HoverChanged += OnHintHoverChanged;
            hintForm.DraggingChanged += OnHintDraggingChanged;
            ApplyVoiceSettingsToSpeech();
            speech.SpeakingChanged += OnSpeechSpeakingChanged;
            speech.SpeechError += delegate(string message)
            {
                if (InvokeRequired) BeginInvoke(new Action(delegate { SetStatus(message, true); }));
                else SetStatus(message, true);
            };
            speech.SpeechStatus += delegate(string message)
            {
                if (InvokeRequired) BeginInvoke(new Action(delegate { SetStatus(message, false); }));
                else SetStatus(message, false);
            };
            hintTimer = new System.Windows.Forms.Timer();
            hintTimer.Interval = 100; // 輪詢滑鼠是否移動與倒數/最長 10 秒
            hintTimer.Tick += OnHintTimerTick;
            debounceTimer = new System.Windows.Forms.Timer();
            debounceTimer.Interval = 120; // 去抖動 120ms（v3.6.29 加速，原 350ms）：剪貼簿事件即時觸發，只短暫合併連續變化
            debounceTimer.Tick += delegate
            {
                debounceTimer.Stop();
                OnClipboardDebounced();
            };
            // 框選放開後短延遲再讀取選取文字（等目標程式完成選取；去抖動以最後一次為準）
            selectionCopyTimer = new System.Windows.Forms.Timer();
            selectionCopyTimer.Interval = 10;
            selectionCopyTimer.Tick += OnSelectionCopyTimerTick;
            // hook 自我修復巡檢（v3.6.41）：WH_MOUSE_LL 回呼若逾時，
            // Windows 會靜默移除 hook 且不通知，程式旗標仍以為已安裝，
            // 框選就默默失效。每 5 秒巡檢：需要的 hook 不在就重裝，
            // 已安裝超過 60 秒且未在拖曳中就主動卸載重裝，確保永遠有效。
            selectionHookWatchdogTimer = new System.Windows.Forms.Timer();
            selectionHookWatchdogTimer.Interval = 5000;
            selectionHookWatchdogTimer.Tick += delegate
            {
                bool wantSelection = settings.MonitorClipboard && settings.SelectionAutoCopy;
                bool want = wantSelection || (hintForm != null && hintForm.Visible);
                if (!want) return;
                if (mouseHookHandle == IntPtr.Zero)
                    UpdateSelectionHook();
                else if (!mouseLeftDown
                    && (DateTime.UtcNow - mouseHookInstalledUtc).TotalSeconds >= 60)
                    UpdateSelectionHook(true);
            };
            selectionHookWatchdogTimer.Start();
            SyncUiFromSettings();
            // 同步開機自動啟動註冊（新名稱 AI-translator，並清掉舊 AITranslator 避免重複）
            ApplyAutoStart(settings.AutoStart);
            Shown += delegate { InitializeStartup(); };
            // 啟動初始化（InitializeStartup）：主畫面顯示時（Shown）或開啟時
            // 自動縮小到系統匣（主畫面不顯示，SetVisibleCore 攔截後呼叫）
            // 皆執行一次，確保縮在系統匣時監控/快速鍵/框選 hook 照常運作。
            // v3.6.24 修復熱鍵沒反應：ShowInTaskbar 切換（縮到系統匣/還原）
            // 會銷毀並重建視窗 Handle，RegisterHotKey 綁在舊 HWND 上隨之失效，
            // 但旗標仍為 true 導致不再註冊。故 Handle 重建時一律重新註冊，
            // Handle 銷毀時清除旗標；確保縮在系統匣/背景時全域組合鍵有效。
            HandleCreated += delegate
            {
                EnsureClipboardListener();
                monitorHotkeyRegistered = false;
                registeredMonitorHotkey = "";
                if (!recordingHotkey && !RegisterMonitorHotkey(settings.Hotkey, true) && startupInitialized)
                    SetStatus("監控開關快速鍵 " + settings.Hotkey + " 註冊失敗，可能已被其他程式占用，請到設定錄製換一組。", true);
                // Handle 重建（縮到系統匣/還原）後框選 hook 一併強制重裝，
                // 避免監控看似啟用、hook 實際已失效（v3.6.41）。
                if (startupInitialized) UpdateSelectionHook(true);
            };
            HandleDestroyed += delegate
            {
                clipboardListenerAdded = false;
                monitorHotkeyRegistered = false;
                registeredMonitorHotkey = "";
                escRegistered = false;
            };
        }

        private void InitializeStartup()
        {
            if (startupInitialized) return;
            startupInitialized = true;
            EnsureClipboardListener();
            bool cursorOk = MonitorCursorIndicator.Apply(settings.MonitorClipboard, settings.ShowCursorBadge);
            bool hotkeyOk = RegisterMonitorHotkey(settings.Hotkey, true);
            UpdateSelectionHook();
            UpdateTrayVisibility();
            SetStatus((Settings.MigratedFromLegacyJson
                    ? "已將舊 settings.json 設定遷移至 INI（" + Settings.IniFile + "）。 "
                    : "設定檔：" + Settings.IniFile
                        + (Settings.IniUsingFallback ? "（程式目錄不可寫入，已退回 AppData）" : "") + "。 ")
                + (settings.MonitorClipboard
                ? "就緒。監控開啟中：複製純文字即自動翻譯"
                    + (settings.SelectionAutoCopy ? "，框選文字放開滑鼠也會直接翻譯" : "")
                    + "，Hint 出現在滑鼠旁，按 Esc 把譯文放入剪貼簿。"
                : "就緒。剪貼簿監控已暫停，可用按鈕手動翻譯。")
                + (settings.ApiKeyDecryptFailed
                    ? " 注意：INI 內加密的 API Key 無法解密（DPAPI 綁同一 Windows 使用者與電腦，換電腦/使用者需到設定重新填寫 Key）。"
                    : ""), settings.ApiKeyDecryptFailed);
            if (!cursorOk)
                SetStatus(settings.MonitorClipboard
                    ? "監控已啟用，但游標旁 T 圈圈覆蓋層顯示失敗；監控功能不受影響，系統游標未被改變。"
                    : "游標旁 T 圈圈覆蓋層隱藏失敗；系統游標未被改變。", true);
            if (!hotkeyOk)
                SetStatus("監控開關快速鍵 " + settings.Hotkey + " 註冊失敗，可能已被其他程式占用，請到「設定」點「錄製快速鍵」換一組。監控本身仍依主畫面勾選運作。", true);
            if (Translator.NeedsGeminiKey(settings))
                SetStatus("目前引擎為 Gemini 但尚未填 API Key：請到「設定」頁簽填入，或改用 MyMemory（免 key）。填好前不會送出任何文字。", true);
            CheckPiperUpdatesOnStartup();
            CheckOcrUpdatesOnStartup();
        }

        // 開啟時自動縮小到功能列（預設開啟）：攔截 Application.Run 的第一次
        // 顯示請求，主畫面完全不出現，直接縮在系統匣（監控照常初始化）；
        // 之後雙擊系統匣圖示/第二次啟動喚回時正常顯示。
        protected override void SetVisibleCore(bool value)
        {
            if (startupHiddenPending && value)
            {
                startupHiddenPending = false;
                if (!IsHandleCreated) CreateHandle();
                ShowInTaskbar = false;
                base.SetVisibleCore(false);
                if (trayIcon != null) trayIcon.Visible = true;
                InitializeStartup();
                return;
            }
            base.SetVisibleCore(value);
        }

        private void EnsureClipboardListener()
        {
            if (clipboardListenerAdded || !IsHandleCreated) return;
            try
            {
                clipboardListenerAdded = AddClipboardFormatListener(Handle);
            }
            catch
            {
                clipboardListenerAdded = false;
            }
        }

        // ---------- 框選監控：拖曳框選/雙擊選字 -> 四策略讀取翻譯 ----------
        // 安裝條件：剪貼簿監控開啟且「框選直接翻譯」開啟，或 Hint 顯示中
        // （偵測點擊 Hint 以外＝失去焦點，開始倒數）。兩者皆不需要時立即卸載，
        // 程式結束時也卸載，不殘留。
        private void UpdateSelectionHook()
        {
            UpdateSelectionHook(false);
        }

        private void UpdateSelectionHook(bool forceReinstall)
        {
            bool wantSelection = settings.MonitorClipboard && settings.SelectionAutoCopy;
            bool want = wantSelection || (hintForm != null && hintForm.Visible);
            if (!wantSelection)
            {
                // 框選功能關閉/監控暫停：作廢已排程框選翻譯；hook 若只為
                // Hint 失去焦點偵測而保留，不再處理框選判定。
                if (selectionCopyTimer != null) selectionCopyTimer.Stop();
                selectionGeneration++;
                mouseLeftDown = false;
            }
            if (want && forceReinstall && mouseHookHandle != IntPtr.Zero)
            {
                // 主動卸載重裝：Windows 靜默移除逾時 hook 時舊 handle 已失效，
                // Unhook 失敗無妨，重點是重新安裝一支確定有效的 hook。
                try { UnhookWindowsHookEx(mouseHookHandle); } catch { }
                mouseHookHandle = IntPtr.Zero;
            }
            if (want && mouseHookHandle == IntPtr.Zero)
            {
                try
                {
                    mouseHookProc = MouseHookCallback;
                    IntPtr module = GetModuleHandle(null);
                    mouseHookHandle = SetWindowsHookEx(WH_MOUSE_LL, mouseHookProc, module, 0);
                }
                catch
                {
                    mouseHookHandle = IntPtr.Zero;
                }
                if (mouseHookHandle != IntPtr.Zero)
                {
                    mouseHookInstalledUtc = DateTime.UtcNow;
                    selectionHookWarned = false; // 重裝成功後下次失敗仍要提示
                }
                if (mouseHookHandle == IntPtr.Zero && !selectionHookWarned)
                {
                    selectionHookWarned = true;
                    SetStatus(wantSelection
                        ? "框選監控啟動失敗（滑鼠 hook 無法安裝），框選不會自動翻譯；複製文字仍可自動翻譯。"
                        : "滑鼠 hook 無法安裝，點擊 Hint 外可能無法即時開始倒數；滑鼠離開 Hint 或切換視窗仍會倒數。", true);
                }
            }
            else if (!want)
            {
                RemoveSelectionHook();
            }
        }

        private void RemoveSelectionHook()
        {
            if (selectionCopyTimer != null) selectionCopyTimer.Stop();
            selectionGeneration++; // 作廢已排程的自動複製
            mouseLeftDown = false;
            if (mouseHookHandle != IntPtr.Zero)
            {
                try { UnhookWindowsHookEx(mouseHookHandle); } catch { }
                mouseHookHandle = IntPtr.Zero;
            }
        }

        // hook 回呼必須快速返回：只記錄位置/時間與判定，實際 UIA 讀取交給計時器。
        private IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            try
            {
                if (nCode >= 0)
                {
                    MSLLHOOKSTRUCT info = (MSLLHOOKSTRUCT)Marshal.PtrToStructure(
                        lParam, typeof(MSLLHOOKSTRUCT));
                    // 忽略程式模擬注入的滑鼠事件，避免自我觸發
                    if ((info.flags & LLMHF_INJECTED) == 0)
                    {
                        Point point = new Point(info.pt.X, info.pt.Y);
                        int msg = wParam.ToInt32();
                        // 失去焦點：左鍵點在 Hint 範圍外。hook 內只設旗標，
                        // 實際重設計時交給 hintTimer tick，避免在 hook 做 UI 工作。
                        if (msg == WM_LBUTTONDOWN && hintForm != null && hintForm.Visible
                            && !hintForm.Bounds.Contains(point))
                            hintOutsideClickPending = true;
                        if (settings.MonitorClipboard && settings.SelectionAutoCopy)
                        {
                        if (msg == WM_LBUTTONDOWN)
                        {
                            // hook 回呼必須極快返回（v3.6.41）：只記錄位置，
                            // 不在此做 WindowFromPoint/SendMessageTimeout
                            // 命中測試——回呼逾時 Windows 會靜默移除
                            // WH_MOUSE_LL hook，框選從此默默失效。
                            // 資格判定延後到放開後的計時器（UI 執行緒）。
                            mouseLeftDown = true;
                            mouseDownPoint = point;
                            mouseMaxExcursion = 0;
                            mouseDownRootWindow = IntPtr.Zero;
                            mouseDownEligible = true; // 候選，資格延後判定
                        }
                        else if (msg == WM_MOUSEMOVE && mouseLeftDown)
                        {
                            int excursion = Math.Max(
                                Math.Abs(point.X - mouseDownPoint.X),
                                Math.Abs(point.Y - mouseDownPoint.Y));
                            if (excursion > mouseMaxExcursion) mouseMaxExcursion = excursion;
                        }
                        else if (msg == WM_LBUTTONUP && mouseLeftDown)
                        {
                            mouseLeftDown = false;
                            int excursion = Math.Max(mouseMaxExcursion, Math.Max(
                                Math.Abs(point.X - mouseDownPoint.X),
                                Math.Abs(point.Y - mouseDownPoint.Y)));
                            bool dragged = excursion > SelectionDragThresholdPx;
                            DateTime now = DateTime.Now;
                            if (mouseDownEligible && dragged)
                            {
                                // 拖曳框選：放開後直接讀取翻譯（去抖動，只處理最後一次）
                                lastClickUpTime = DateTime.MinValue;
                                ScheduleSelectionTranslate(mouseDownPoint, point);
                            }
                            else if (mouseDownEligible && !dragged)
                            {
                                // 雙擊選字：短時間內同位置第二次點擊放開才觸發，
                                // 單純點擊不觸發。
                                int doubleMs = (int)GetDoubleClickTime();
                                if (doubleMs <= 0) doubleMs = 500;
                                int cx = Math.Max(4, GetSystemMetrics(SM_CXDOUBLECLK));
                                int cy = Math.Max(4, GetSystemMetrics(SM_CYDOUBLECLK));
                                bool isDoubleClick =
                                    (now - lastClickUpTime).TotalMilliseconds <= doubleMs
                                    && Math.Abs(point.X - lastClickUpPoint.X) <= cx
                                    && Math.Abs(point.Y - lastClickUpPoint.Y) <= cy;
                                if (isDoubleClick)
                                {
                                    lastClickUpTime = DateTime.MinValue;
                                    ScheduleSelectionTranslate(mouseDownPoint, point);
                                }
                                else
                                {
                                    lastClickUpTime = now;
                                    lastClickUpPoint = point;
                                }
                            }
                            else
                            {
                                lastClickUpTime = DateTime.MinValue;
                            }
                            mouseDownEligible = false;
                        }
                        }
                    }
                }
            }
            catch
            {
                // hook 內任何例外都吞掉，絕不影響系統滑鼠
            }
            // v3.6.49 確認：本回呼所有路徑一律 CallNextHookEx，
            // 不攔截、不吞事件（無 return 1/0 等其他路徑），
            // 確保目標程式選取正常形成。
            return CallNextHookEx(mouseHookHandle, nCode, wParam, lParam);
        }

        private static IntPtr RootWindowAt(Point point)
        {
            try
            {
                POINT pt;
                pt.X = point.X;
                pt.Y = point.Y;
                IntPtr hwnd = WindowFromPoint(pt);
                if (hwnd == IntPtr.Zero) return IntPtr.Zero;
                IntPtr root = GetAncestor(hwnd, GA_ROOT);
                if (root == IntPtr.Zero) root = hwnd;
                // 點到本程式覆蓋層（T 圈圈）/Hint/Logo 上方時，找其下
                // 真正的目標程式視窗，不可因此誤判框選不合格（v3.6.41）。
                if (IsOwnProcessWindow(root))
                {
                    IntPtr below = TopLevelWindowBelowOwn(point);
                    if (below != IntPtr.Zero) return below;
                }
                return root;
            }
            catch
            {
                return IntPtr.Zero;
            }
        }

        // 找指定點下方第一個非本程式的可見頂層視窗（跳過 T 圈圈
        // 覆蓋層、Hint、Logo 等自家視窗）。
        private static IntPtr TopLevelWindowBelowOwn(Point point)
        {
            try
            {
                IntPtr hwnd = GetTopWindow(IntPtr.Zero);
                for (int guard = 0; hwnd != IntPtr.Zero && guard < 500; guard++)
                {
                    if (!IsOwnProcessWindow(hwnd) && IsWindowVisible(hwnd)
                        && !IsIconic(hwnd))
                    {
                        RECT rect;
                        if (GetWindowRect(hwnd, out rect)
                            && point.X >= rect.Left && point.X < rect.Right
                            && point.Y >= rect.Top && point.Y < rect.Bottom)
                            return hwnd;
                    }
                    hwnd = GetWindow(hwnd, GW_HWNDNEXT);
                }
            }
            catch { }
            return IntPtr.Zero;
        }

        private static bool IsOwnProcessWindow(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return false;
            try
            {
                uint processId;
                GetWindowThreadProcessId(hwnd, out processId);
                return processId == (uint)System.Diagnostics.Process.GetCurrentProcess().Id;
            }
            catch
            {
                return false;
            }
        }

        // 防誤觸：本程式主視窗/Hint/設定區內、標題列/邊框/捲軸/滑桿等
        // 非內容區（WM_NCHITTEST 不是 HTCLIENT，或控制項類別為捲軸/滑桿）不判定框選。
        private bool IsSelectionEligiblePoint(Point point, IntPtr rootWindow)
        {
            try
            {
                if (rootWindow == IntPtr.Zero) return false;
                // 只排除真正自家互動視窗（主視窗/Hint 內）；T 圈圈覆蓋層
                // 等自家非互動視窗不誤擋其他程式框選（v3.6.41）。
                if (Visible && Bounds.Contains(point)) return false;
                if (hintForm != null && hintForm.Visible && hintForm.Bounds.Contains(point))
                    return false;

                POINT pt;
                pt.X = point.X;
                pt.Y = point.Y;
                IntPtr hwnd = WindowFromPoint(pt);
                if (hwnd == IntPtr.Zero) return false;
                if (IsOwnProcessWindow(hwnd))
                {
                    // 點在覆蓋層/Hint/Logo 上：改以其下目標視窗判定，
                    // 主視窗/Hint 範圍已在上方排除。
                    hwnd = TopLevelWindowBelowOwn(point);
                    if (hwnd == IntPtr.Zero) return false;
                }

                StringBuilder className = new StringBuilder(256);
                if (GetClassName(hwnd, className, className.Capacity) > 0)
                {
                    string cls = className.ToString();
                    if (string.Equals(cls, "ScrollBar", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(cls, "msctls_trackbar32", StringComparison.OrdinalIgnoreCase)
                        || cls.IndexOf("TrackBar", StringComparison.OrdinalIgnoreCase) >= 0
                        || cls.IndexOf("ScrollBar", StringComparison.OrdinalIgnoreCase) >= 0)
                        return false;
                }

                // 命中測試：標題列/邊框/捲軸/最小化最大化等回傳非 HTCLIENT，
                // 拖曳視窗或捲軸不會觸發；逾時/失敗時不阻擋（內容區多為 HTCLIENT）。
                IntPtr lParam = new IntPtr((point.Y << 16) | (point.X & 0xFFFF));
                IntPtr result;
                IntPtr ok = SendMessageTimeout(hwnd, WM_NCHITTEST, IntPtr.Zero, lParam,
                    SMTO_ABORTIFHUNG, 50, out result);
                if (ok != IntPtr.Zero && result.ToInt32() != HTCLIENT)
                    return false;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void ScheduleSelectionTranslate(Point downPoint, Point point)
        {
            pendingSelectionRoot = IntPtr.Zero; // 根視窗延後到計時器判定
            pendingSelectionDownPoint = downPoint;
            pendingSelectionPoint = point;
            selectionGeneration++;
            if (selectionCopyTimer == null) return;
            selectionCopyTimer.Stop();
            selectionCopyTimer.Interval = 10; // 放開立即讀取（v3.6.45，原 30ms，趁選取還在）
            selectionCopyTimer.Start();
        }

        // 框選讀取（v3.6.48 Ctrl+C 優先）：計時器當下（UI 執行緒）先做
        // 必要資格/前景判定，隨即備份原始剪貼簿全部格式、模擬 Ctrl+C
        // 複製框選文字、讀取後還原原始剪貼簿，成功立即翻譯；不先跑
        // UIA／原生控制項訊息／WM_COPY，避免等待期間選取被清除。
        // Ctrl+C 優先流程失敗後，才擷取 OCR 截圖與候選視窗，背景跑
        // UIA + 原生控制項訊息，皆失敗再回 UI 執行緒跑 WM_COPY，OCR 最後。
        // v3.6.53：Muse（Muse.Root，WinUI/WebView）專屬判定。
        private static bool IsMuseRoot(IntPtr root)
        {
            string name = ProcessNameOf(root);
            return name != null && (name.IndexOf("Muse",
                StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("webview", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private void OnSelectionCopyTimerTick(object sender, EventArgs e)
        {
            selectionCopyTimer.Stop();
            if (!settings.MonitorClipboard || !settings.SelectionAutoCopy) return;
            System.Diagnostics.Stopwatch selWatch =
                System.Diagnostics.Stopwatch.StartNew();
            int generation = selectionGeneration;
            Point point = pendingSelectionPoint;
            Point downPoint = pendingSelectionDownPoint;
            int dragPx = Math.Max(Math.Abs(point.X-downPoint.X), Math.Abs(point.Y-downPoint.Y));
            pendingSelectionRoot = RootWindowAt(downPoint);
            string fgName = ProcessNameOf(GetForegroundWindow());
            SelectionLog("drag px=" + dragPx + " down=" + downPoint + " up=" + point
                + " rootProc=" + ProcessNameOf(pendingSelectionRoot) + " fgProc=" + fgName);
            if (!IsSelectionEligiblePoint(downPoint, pendingSelectionRoot))
            { SelectionLog("skip: not eligible point"); return; }
            // 前景判定放寬（v3.6.44）：框選後前景變為其他程式（如在
            // LINE/msedge 框選時前景變 Muse.Root）不再直接略過；但
            // Ctrl+C 按鍵送往前景視窗，僅前景即框選程式時執行，避免
            // 複製錯程式。前景不符時 Ctrl+C 優先流程會 skipped，
            // 再以框選按下點視窗為準跑 UIA／原生／WM_COPY／OCR 備援。
            IntPtr foreground = GetForegroundWindow();
            IntPtr foregroundRoot = foreground == IntPtr.Zero ? IntPtr.Zero : GetAncestor(foreground, GA_ROOT);
            if (foregroundRoot == IntPtr.Zero) foregroundRoot = foreground;
            bool sameProcess = ProcessIdOf(foregroundRoot) != 0
                && ProcessIdOf(foregroundRoot) == ProcessIdOf(pendingSelectionRoot);
            if (pendingSelectionRoot != IntPtr.Zero
                && foregroundRoot != pendingSelectionRoot && !sameProcess)
            {
                SelectionLog("foreground differs fg=" + fgName
                    + " root=" + ProcessNameOf(pendingSelectionRoot)
                    + " continue by down-point window");
            }
            IntPtr rootForUia = pendingSelectionRoot;
            bool museProfile = IsMuseRoot(rootForUia);
            Bitmap musePreShot = null;
            if (museProfile)
            {
                // Muse：放開當下先截 OCR 圖（選取反白/畫面未變），
                // Ctrl+C 成功即釋放；失敗直達 OCR 不等 UIA/WM_COPY。
                string preDiag;
                musePreShot = CaptureSelectionBitmap(downPoint, point,
                    out preDiag);
                SelectionLog("muse-profile=1 ocr-pre-capture " + preDiag
                    + " elapsed=" + selWatch.ElapsedMilliseconds);
            }

            // 主流程（v3.6.48）：保留原始剪貼簿 > 框選文字 > 複製到
            // 剪貼簿 > 進行翻譯 > 還原剪貼簿。TryGetSelectedTextViaCtrlC
            // 內含完整備份（不完整不執行）、前景/修飾鍵保護與監控抑制；
            // 讀到文字當下先呼叫 HandleIncomingText 啟動翻譯，之後才在
            // finally 還原原始剪貼簿，順序與使用者提議一致。
            string ctrlDiag;
            bool ctrlHandled = false;
            long ctrlStart = selWatch.ElapsedMilliseconds;
            string ctrlText = TryGetSelectedTextViaCtrlC(
                rootForUia, true, museProfile, delegate(string copiedText)
                {
                    if (generation != selectionGeneration
                        || !settings.MonitorClipboard
                        || !settings.SelectionAutoCopy)
                        return;
                    ctrlHandled = true;
                    SelectionLog("success strategy=ctrlc-first len="
                        + copiedText.Length
                        + " elapsed=" + selWatch.ElapsedMilliseconds
                        + " totalMs=" + selWatch.ElapsedMilliseconds);
                    HandleIncomingText(copiedText);
                }, out ctrlDiag);
            long ctrlElapsed = selWatch.ElapsedMilliseconds;
            SelectionLog("ctrlc-first done ms="
                + (ctrlElapsed - ctrlStart)
                + " elapsed=" + ctrlElapsed
                + " totalMs=" + ctrlElapsed);
            if (generation != selectionGeneration
                || !settings.MonitorClipboard || !settings.SelectionAutoCopy)
            { if (musePreShot != null) musePreShot.Dispose(); return; }
            if (ctrlHandled || !string.IsNullOrWhiteSpace(ctrlText))
            { if (musePreShot != null) musePreShot.Dispose(); return; }

            // Ctrl+C 優先流程失敗後才做備援準備，避免拖延主流程：
            // 先擷取 OCR 截圖（選取反白可能仍在），再收集候選視窗。
            string ocrCaptureDiag = "";
            Bitmap ocrBitmap = musePreShot != null ? musePreShot
                : CaptureSelectionBitmap(downPoint, point,
                    out ocrCaptureDiag);
            if (musePreShot == null)
                SelectionLog("ocr capture " + ocrCaptureDiag
                    + " elapsed=" + selWatch.ElapsedMilliseconds);
            else
                SelectionLog("muse-skip uia/native/wmcopy -> ocr direct"
                    + " elapsed=" + selWatch.ElapsedMilliseconds);
            List<IntPtr> candidates = museProfile
                ? new List<IntPtr>()
                : CollectSelectionCandidates(downPoint, point, rootForUia);
            SelectionLog("candidates=" + candidates.Count
                + " classes=" + CandidateClasses(candidates)
                + " elapsed=" + selWatch.ElapsedMilliseconds);
            string failCtrlFirst = ctrlDiag;
            ThreadPool.QueueUserWorkItem(delegate
            {
                string text = null; string diag = ""; string strategy = null;
                // 備援1：UIA TextPattern。Ctrl+C 優先流程已失敗才跑，
                // 最多 2 次嘗試（間隔 80ms），空選取即提早進後續備援。
                int[] delays = museProfile ? new int[0] : new int[]{0,40}; // v3.6.53 Muse 跳過 UIA 深搜；一般間隔 80->40ms
                for (int attempt = 0; attempt < delays.Length && string.IsNullOrWhiteSpace(text); attempt++)
                {
                    if (delays[attempt] > 0) Thread.Sleep(delays[attempt]);
                    long attemptStart = selWatch.ElapsedMilliseconds;
                    text = TryGetSelectedTextViaUia(downPoint, point, rootForUia, attempt > 0, out diag);
                    SelectionLog("uia attempt=" + (attempt+1) + " len=" + (text==null?0:text.Length)
                        + " ms=" + (selWatch.ElapsedMilliseconds-attemptStart)
                        + " elapsed=" + selWatch.ElapsedMilliseconds + " " + diag);
                    if (!string.IsNullOrWhiteSpace(text)) { strategy = "uia"; break; }
                }
                if (strategy == null && !museProfile)
                    SelectionLog("uia empty-selection early-exit elapsed="
                        + selWatch.ElapsedMilliseconds + " -> native/wmcopy/ocr");
                // 備援2：原生控制項訊息（不動剪貼簿）
                string nativeDiag = museProfile ? "muse-skip" : "";
                if (strategy == null && !museProfile)
                {
                    long nativeStart = selWatch.ElapsedMilliseconds;
                    text = TryGetSelectedTextNative(candidates, out nativeDiag);
                    SelectionLog("native result len=" + (text==null?0:text.Length)
                        + " ms=" + (selWatch.ElapsedMilliseconds-nativeStart)
                        + " elapsed=" + selWatch.ElapsedMilliseconds
                        + " diag=" + nativeDiag);
                    if (!string.IsNullOrWhiteSpace(text)) strategy = "native";
                }
                string finalText = text; string finalStrategy = strategy;
                string uiaDiag = diag;
                try { BeginInvoke((MethodInvoker)delegate
                {
                    if (generation != selectionGeneration
                        || !settings.MonitorClipboard || !settings.SelectionAutoCopy)
                    {
                        if (ocrBitmap != null) ocrBitmap.Dispose();
                        return;
                    }
                    if (finalStrategy != null && !string.IsNullOrWhiteSpace(finalText))
                    {
                        if (ocrBitmap != null) ocrBitmap.Dispose();
                        SelectionLog("success strategy=" + finalStrategy
                            + " len=" + finalText.Trim().Length);
                        HandleIncomingText(finalText.Trim());
                        return;
                    }
                    // 備援3：WM_COPY 備份還原（UI 執行緒，剪貼簿需 STA）
                    string wmDiag = museProfile ? "muse-skip" : "";
                    long wmStart = selWatch.ElapsedMilliseconds;
                    string wmText = museProfile ? null
                        : TryGetSelectedTextViaWmCopy(candidates, out wmDiag);
                    SelectionLog("wmcopy done ms=" + (selWatch.ElapsedMilliseconds-wmStart)
                        + " elapsed=" + selWatch.ElapsedMilliseconds);
                    if (!string.IsNullOrWhiteSpace(wmText))
                    {
                        if (ocrBitmap != null) ocrBitmap.Dispose();
                        SelectionLog("success strategy=wmcopy len=" + wmText.Trim().Length);
                        HandleIncomingText(wmText.Trim());
                        return;
                    }
                    // 備援4（最後）：OCR 截圖辨識。Ctrl+C 優先流程與
                    // UIA／原生／WM_COPY 皆失敗時，對 Ctrl+C 失敗後
                    // 立即擷取的框選矩形截圖以 Windows 內建 OCR 辨識；
                    // 背景執行緒辨識不卡 UI，辨識到文字走
                    // HandleIncomingText（同樣去除網址/路徑、空值不理會）。
                    // 截圖只在記憶體、辨識後立即釋放。
                    Bitmap ocrShot = ocrBitmap;
                    string failUia = uiaDiag, failNative = nativeDiag;
                    string failWm = wmDiag, failCtrl = failCtrlFirst;
                    ThreadPool.QueueUserWorkItem(delegate
                    {
                        string ocrDiag = "";
                        long ocrStart = selWatch.ElapsedMilliseconds;
                        string ocrText = ocrShot == null ? null
                            : TryGetSelectedTextViaOcr(ocrShot, museProfile, out ocrDiag);
                        if (ocrShot == null) ocrDiag = "capture-failed";
                        if (ocrShot != null) ocrShot.Dispose();
                        SelectionLog((museProfile ? "muse-ocr len=" : "ocr len=") + (ocrText == null ? 0 : ocrText.Trim().Length)
                            + " ms=" + (selWatch.ElapsedMilliseconds - ocrStart)
                            + " elapsed=" + selWatch.ElapsedMilliseconds
                            + " diag=" + ocrDiag);
                        try { BeginInvoke((MethodInvoker)delegate
                        {
                            if (generation != selectionGeneration) return;
                            if (!settings.MonitorClipboard || !settings.SelectionAutoCopy) return;
                            if (!string.IsNullOrWhiteSpace(ocrText))
                            {
                                SelectionLog("success strategy=ocr len="
                                    + ocrText.Trim().Length);
                                HandleIncomingText(ocrText.Trim());
                                return;
                            }
                            SelectionLog("selection-not-found hint=confirm-highlighted-selection dragPx="
                                + dragPx + " rootProc="
                                + ProcessNameOf(rootForUia));
                            SelectionLog("failed all strategies ctrlc-first=" + failCtrl
                                + " uia=" + failUia
                                + " native=" + failNative + " wmcopy=" + failWm
                                + " ocr=" + ocrDiag
                                + " totalMs=" + selWatch.ElapsedMilliseconds);
                            NotifySelectionFailure("框選未翻譯：請確認文字已反白選取再框選（拖曳未形成選取時讀不到文字）。放開立即模擬 Ctrl+C（掃描碼）（備份還原剪貼簿）、UIA、原生控制項訊息、WM_COPY、OCR 截圖辨識皆讀不到選取文字（Ctrl+C: "
                                + TruncateDiag(failCtrl)
                                + "；UIA: " + TruncateDiag(failUia) + "；原生: " + TruncateDiag(failNative)
                                + "；WM_COPY: " + TruncateDiag(failWm)
                                + "；OCR: " + TruncateDiag(ocrDiag)
                                + "）。診斷已寫入 AI-translator-debug.log，請將 log 回報；暫時可手動 Ctrl+C，仍會自動翻譯。剪貼簿已還原原內容（備份不完整時不會執行 Ctrl+C/WM_COPY）。若 OCR 顯示無辨識語言，請到 Windows 設定安裝中文（繁體）OCR 語言套件。");
                        }); } catch { }
                    });
                }); } catch { }
            });
        }

        private static string TruncateDiag(string diag)
        {
            if (string.IsNullOrEmpty(diag)) return "-";
            string trimmed = diag.Trim();
            return trimmed.Length <= 100 ? trimmed : trimmed.Substring(0, 100) + "…";
        }

        private static string CandidateClasses(List<IntPtr> candidates)
        {
            if (candidates == null || candidates.Count == 0) return "-";
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < candidates.Count && i < 12; i++)
            {
                if (builder.Length > 0) builder.Append(",");
                string cls = ClassNameOf(candidates[i]);
                builder.Append(cls.Length > 0 ? cls : "?");
            }
            if (candidates.Count > 12) builder.Append(",…");
            return builder.ToString();
        }

        private static string ClassNameOf(IntPtr hwnd)
        {
            try
            {
                StringBuilder className = new StringBuilder(256);
                if (GetClassName(hwnd, className, className.Capacity) > 0)
                    return className.ToString();
            }
            catch { }
            return "";
        }

        // 原生控制項種類判定（class 名稱包含比對；richedit 含 edit，
        // 必須先判 richedit）。回傳 null = 非原生文字控制項。
        private static string NativeKindOf(string className)
        {
            if (string.IsNullOrEmpty(className)) return null;
            string cls = className.ToLowerInvariant();
            if (cls.IndexOf("scintilla", StringComparison.Ordinal) >= 0) return "scintilla";
            if (cls.IndexOf("richedit", StringComparison.Ordinal) >= 0) return "richedit";
            if (cls.IndexOf("combobox", StringComparison.Ordinal) >= 0) return "combobox";
            if (cls.IndexOf("listbox", StringComparison.Ordinal) >= 0) return "listbox";
            if (cls.IndexOf("edit", StringComparison.Ordinal) >= 0) return "edit";
            return null;
        }

        // 候選視窗（v3.6.42，v3.6.43 修 Electron/WebView2）：前景執行緒
        // 焦點/caret、放開點/按下點 WindowFromPoint、根視窗
        // EnumChildWindows 中原生文字控制項與 Chromium 轉譯子視窗、
        // 按下/放開點祖先與根視窗；以「根視窗子孫或同 PID」判定歸屬
        // （Electron/WebView2 轉譯視窗屬不同程序，只認同 PID 會把
        // Chrome_RenderWidgetHostHWND 濾掉，Muse 等對話框選因此失效）、
        // 排除自家視窗、去重。Ctrl+C 優先失敗後的 WM_COPY 備援最多試前 8 個。
        private List<IntPtr> CollectSelectionCandidates(Point downPoint,
            Point upPoint, IntPtr rootHwnd)
        {
            List<IntPtr> list = new List<IntPtr>();
            HashSet<IntPtr> seen = new HashSet<IntPtr>();
            uint rootPid = ProcessIdOf(rootHwnd); // 僅供 log/備援判定，歸屬以子孫為主
            // 焦點/caret：前景執行緒與框選根視窗執行緒都擷取（v3.6.44
            // 前景放寬後，前景已切換時仍以框選程式執行緒焦點為準；
            // AddCandidate 歸屬判定會濾掉不屬框選程式的視窗）。
            foreach (IntPtr threadWindow in new IntPtr[]
                { GetForegroundWindow(), rootHwnd })
            {
                try
                {
                    uint threadPid;
                    uint threadId = threadWindow == IntPtr.Zero ? 0
                        : GetWindowThreadProcessId(threadWindow,
                            out threadPid);
                    if (threadId != 0)
                    {
                        GUITHREADINFO info = new GUITHREADINFO();
                        info.cbSize = (uint)Marshal.SizeOf(
                            typeof(GUITHREADINFO));
                        if (GetGUIThreadInfo(threadId, ref info))
                        {
                            AddCandidate(list, seen, info.hwndFocus,
                                rootHwnd, rootPid);
                            AddCandidate(list, seen, info.hwndCaret,
                                rootHwnd, rootPid);
                        }
                    }
                }
                catch { }
            }
            IntPtr upHwnd = WindowAtPointRaw(upPoint);
            IntPtr downHwnd = WindowAtPointRaw(downPoint);
            AddCandidate(list, seen, upHwnd, rootHwnd, rootPid);
            AddCandidate(list, seen, downHwnd, rootHwnd, rootPid);
            if (rootHwnd != IntPtr.Zero)
            {
                List<IntPtr> children = new List<IntPtr>();
                EnumWindowsProc proc = delegate(IntPtr child, IntPtr lParam)
                {
                    if (children.Count < 64)
                    {
                        string childClass = ClassNameOf(child);
                        // 原生文字控制項 + Chromium/Electron/WebView2
                        // 轉譯子視窗（WM_COPY 要送到轉譯視窗才複製得到
                        // Muse 等對話選取，v3.6.43）
                        if (NativeKindOf(childClass) != null
                            || childClass.IndexOf("Chrome_RenderWidgetHostHWND", StringComparison.OrdinalIgnoreCase) >= 0
                            || childClass.IndexOf("Chrome_WidgetWin", StringComparison.OrdinalIgnoreCase) >= 0
                            || childClass.IndexOf("Intermediate D3D Window", StringComparison.OrdinalIgnoreCase) >= 0)
                            children.Add(child);
                    }
                    return true;
                };
                try { EnumChildWindows(rootHwnd, proc, IntPtr.Zero); }
                catch { }
                GC.KeepAlive(proc);
                foreach (IntPtr child in children)
                    AddCandidate(list, seen, child, rootHwnd, rootPid);
            }
            AddAncestors(list, seen, upHwnd, rootHwnd, rootPid);
            AddAncestors(list, seen, downHwnd, rootHwnd, rootPid);
            AddCandidate(list, seen, rootHwnd, rootHwnd, rootPid);
            return list;
        }

        private static IntPtr WindowAtPointRaw(Point point)
        {
            try
            {
                POINT pt;
                pt.X = point.X;
                pt.Y = point.Y;
                return WindowFromPoint(pt);
            }
            catch { return IntPtr.Zero; }
        }

        private static void AddCandidate(List<IntPtr> list,
            HashSet<IntPtr> seen, IntPtr hwnd, IntPtr rootHwnd, uint rootPid)
        {
            try
            {
                if (hwnd == IntPtr.Zero || seen.Contains(hwnd)) return;
                if (!IsWindow(hwnd)) return;
                if (IsOwnProcessWindow(hwnd)) return;
                // 歸屬判定（v3.6.43）：根視窗本身、根視窗子孫、或同
                // PID 才接受。Electron/WebView2（Muse 等）轉譯子視窗
                // 屬不同程序，只認同 PID 會濾掉真正持有選取的視窗。
                bool belongs = hwnd == rootHwnd
                    || (rootHwnd != IntPtr.Zero && IsChild(rootHwnd, hwnd))
                    || (rootPid != 0 && ProcessIdOf(hwnd) == rootPid);
                if (!belongs) return;
                seen.Add(hwnd);
                list.Add(hwnd);
            }
            catch { }
        }

        private static void AddAncestors(List<IntPtr> list,
            HashSet<IntPtr> seen, IntPtr hwnd, IntPtr rootHwnd, uint rootPid)
        {
            try
            {
                IntPtr current = hwnd == IntPtr.Zero ? IntPtr.Zero : GetParent(hwnd);
                for (int depth = 0; current != IntPtr.Zero && depth < 32; depth++)
                {
                    AddCandidate(list, seen, current, rootHwnd, rootPid);
                    current = GetParent(current);
                }
            }
            catch { }
        }

        // SendMessageTimeout 300ms SMTO_ABORTIFHUNG 包裝（目標程式
        // 無回應時不卡住讀取流程）。
        private static bool SendMsg300(IntPtr hwnd, uint msg, IntPtr wParam,
            IntPtr lParam, out IntPtr result)
        {
            result = IntPtr.Zero;
            try
            {
                return SendMessageTimeout(hwnd, msg, wParam, lParam,
                    SMTO_ABORTIFHUNG, 300, out result) != IntPtr.Zero;
            }
            catch { return false; }
        }

        private static bool SendMsgText300(IntPtr hwnd, uint msg,
            IntPtr wParam, StringBuilder buffer, out IntPtr result)
        {
            result = IntPtr.Zero;
            try
            {
                return SendMessageTimeout(hwnd, msg, wParam, buffer,
                    SMTO_ABORTIFHUNG, 300, out result) != IntPtr.Zero;
            }
            catch { return false; }
        }

        // 指標參數訊息的跨程序緩衝往返：在目標程序 VirtualAllocEx
        // 配置、送訊息（lParam = 遠端指標）、ReadProcessMemory 讀回、
        // VirtualFreeEx 釋放。指標絕不能傳本程序位址。
        private static bool RemoteBufferRoundTrip(IntPtr hwnd, uint msg,
            IntPtr wParam, int size, out byte[] bytes, out IntPtr msgResult,
            out string diag)
        {
            bytes = null;
            msgResult = IntPtr.Zero;
            diag = "";
            uint pid = ProcessIdOf(hwnd);
            if (pid == 0) { diag = "no-pid"; return false; }
            IntPtr process = OpenProcess(PROCESS_VM_OPERATION
                | PROCESS_VM_READ | PROCESS_QUERY_INFORMATION, false, pid);
            if (process == IntPtr.Zero)
            {
                diag = "openprocess-fail err=" + Marshal.GetLastWin32Error();
                return false;
            }
            IntPtr remote = IntPtr.Zero;
            try
            {
                remote = VirtualAllocEx(process, IntPtr.Zero,
                    new UIntPtr((ulong)size), MEM_COMMIT | MEM_RESERVE,
                    PAGE_READWRITE);
                if (remote == IntPtr.Zero)
                {
                    diag = "virtualalloc-fail err=" + Marshal.GetLastWin32Error();
                    return false;
                }
                if (!SendMsg300(hwnd, msg, wParam, remote, out msgResult))
                {
                    diag = "send-timeout msg=" + msg;
                    return false;
                }
                byte[] buffer = new byte[size];
                UIntPtr read;
                if (!ReadProcessMemory(process, remote, buffer,
                        new UIntPtr((ulong)size), out read)
                    || read.ToUInt64() == 0)
                {
                    diag = "readmem-fail err=" + Marshal.GetLastWin32Error();
                    return false;
                }
                bytes = buffer;
                return true;
            }
            finally
            {
                if (remote != IntPtr.Zero)
                {
                    try { VirtualFreeEx(process, remote, UIntPtr.Zero, MEM_RELEASE); }
                    catch { }
                }
                try { CloseHandle(process); } catch { }
            }
        }

        // 策略2：原生控制項訊息（不動剪貼簿）。逐一試候選視窗中
        // class 為 scintilla/edit/richedit/combobox/listbox 者，
        // 每個記錄 class/len/diag（不記內容）。
        private static string TryGetSelectedTextNative(List<IntPtr> candidates,
            out string diag)
        {
            diag = "";
            if (candidates == null || candidates.Count == 0)
            {
                diag = "no-candidates";
                return null;
            }
            foreach (IntPtr hwnd in candidates)
            {
                string cls = ClassNameOf(hwnd);
                string kind = NativeKindOf(cls);
                if (kind == null) continue;
                string d = "";
                string text = null;
                try
                {
                    if (kind == "scintilla") text = ReadScintillaSelection(hwnd, out d);
                    else if (kind == "richedit") text = ReadRichEditSelection(hwnd, out d);
                    else if (kind == "combobox") text = ReadComboBoxSelection(hwnd, out d);
                    else if (kind == "listbox") text = ReadListBoxSelection(hwnd, out d);
                    else text = ReadEditSelection(hwnd, out d);
                }
                catch (Exception ex) { d = "ex=" + ex.GetType().Name; }
                SelectionLog("native class=" + cls + " kind=" + kind
                    + " len=" + (text == null ? 0 : text.Length) + " diag=" + d);
                diag += kind + ":" + d + " ";
                if (!string.IsNullOrWhiteSpace(text)) return text;
            }
            if (diag.Length == 0) diag = "no-native-control";
            return null;
        }

        // Scintilla（如 Notepad++）：SCI_GETSELECTIONSTART/END 取位元組
        // 範圍，SCI_GETSELTEXT 寫入目標程序遠端緩衝再讀回；
        // SCI_GETCODEPAGE 決定 UTF-8 或系統預設編碼。上限 2MB，
        // 超過不讀（緩衝不足會寫爆目標程序，不可截斷硬讀）。
        private static string ReadScintillaSelection(IntPtr hwnd, out string diag)
        {
            diag = "";
            IntPtr resultStart;
            IntPtr resultEnd;
            if (!SendMsg300(hwnd, SCI_GETSELECTIONSTART, IntPtr.Zero, IntPtr.Zero, out resultStart)
                || !SendMsg300(hwnd, SCI_GETSELECTIONEND, IntPtr.Zero, IntPtr.Zero, out resultEnd))
            {
                diag = "selpos-timeout";
                return null;
            }
            long start = resultStart.ToInt64();
            long end = resultEnd.ToInt64();
            diag = "start=" + start + " end=" + end;
            if (end <= start) { diag += " empty-sel"; return null; }
            long byteLength = end - start;
            if (byteLength > MaxSelectionBytes)
            {
                diag += " too-large bytes=" + byteLength;
                return null;
            }
            byte[] bytes;
            IntPtr msgResult;
            string remoteDiag;
            if (!RemoteBufferRoundTrip(hwnd, SCI_GETSELTEXT, IntPtr.Zero,
                    (int)byteLength + 1, out bytes, out msgResult, out remoteDiag))
            {
                diag += " " + remoteDiag;
                return null;
            }
            int count = (int)byteLength + 1;
            int nul = Array.IndexOf(bytes, (byte)0, 0, count);
            if (nul >= 0) count = nul;
            IntPtr resultCodePage;
            int codePage = 0;
            if (SendMsg300(hwnd, SCI_GETCODEPAGE, IntPtr.Zero, IntPtr.Zero, out resultCodePage))
                codePage = resultCodePage.ToInt32();
            Encoding encoding = codePage == 65001 ? Encoding.UTF8 : Encoding.Default;
            diag += " codepage=" + codePage;
            return encoding.GetString(bytes, 0, count);
        }

        // WM_GETTEXT 全文（StringBuilder overload，系統跨程序封送），
        // 上限 1M 字元（約 2MB）。
        private static string WindowTextViaWmGetText(IntPtr hwnd, out string diag)
        {
            diag = "";
            IntPtr resultLength;
            if (!SendMsg300(hwnd, WM_GETTEXTLENGTH, IntPtr.Zero, IntPtr.Zero, out resultLength))
            {
                diag = "gettextlen-timeout";
                return null;
            }
            long length = resultLength.ToInt64();
            if (length <= 0) { diag = "empty-text"; return null; }
            if (length > 1024 * 1024) length = 1024 * 1024;
            StringBuilder buffer = new StringBuilder((int)length + 1);
            IntPtr resultCopied;
            if (!SendMsgText300(hwnd, WM_GETTEXT, new IntPtr(length + 1), buffer, out resultCopied))
            {
                diag = "gettext-timeout";
                return null;
            }
            diag = "textlen=" + length;
            return buffer.ToString();
        }

        private static string SubstringSelection(string full, long start,
            long end, ref string diag)
        {
            if (string.IsNullOrEmpty(full)) return null;
            if (start < 0) start = 0;
            if (start > full.Length) start = full.Length;
            if (end < 0 || end > full.Length) end = full.Length;
            if (end <= start) { diag += " empty-range"; return null; }
            return full.Substring((int)start, (int)(end - start));
        }

        // Edit：EM_GETSEL 回傳打包 start/end（低/高 16 位元）+
        // WM_GETTEXT 全文子字串。
        private static string ReadEditSelection(IntPtr hwnd, out string diag)
        {
            diag = "";
            IntPtr result;
            if (!SendMsg300(hwnd, EM_GETSEL, IntPtr.Zero, IntPtr.Zero, out result))
            {
                diag = "em-getsel-timeout";
                return null;
            }
            long packed = result.ToInt64();
            int start = (int)(packed & 0xFFFF);
            int end = (int)((packed >> 16) & 0xFFFF);
            diag = "start=" + start + " end=" + end;
            if (end <= start) { diag += " empty-sel"; return null; }
            string textDiag;
            string full = WindowTextViaWmGetText(hwnd, out textDiag);
            diag += " " + textDiag;
            return SubstringSelection(full, start, end, ref diag);
        }

        // RichEdit：EM_EXGETSEL 遠端緩衝 CHARRANGE + WM_GETTEXT
        // 子字串；遠端緩衝失敗時退回 EM_GETSEL 打包值。
        private static string ReadRichEditSelection(IntPtr hwnd, out string diag)
        {
            diag = "";
            long start = -1;
            long end = -1;
            byte[] bytes;
            IntPtr msgResult;
            string remoteDiag;
            if (RemoteBufferRoundTrip(hwnd, EM_EXGETSEL, IntPtr.Zero, 8,
                    out bytes, out msgResult, out remoteDiag))
            {
                start = BitConverter.ToInt32(bytes, 0); // CHARRANGE.cpMin
                end = BitConverter.ToInt32(bytes, 4);   // CHARRANGE.cpMax
                diag = "exstart=" + start + " exend=" + end;
            }
            else
            {
                diag = "exgetsel-" + remoteDiag;
                IntPtr result;
                if (SendMsg300(hwnd, EM_GETSEL, IntPtr.Zero, IntPtr.Zero, out result))
                {
                    long packed = result.ToInt64();
                    start = (int)(packed & 0xFFFF);
                    end = (int)((packed >> 16) & 0xFFFF);
                    diag += " fallback start=" + start + " end=" + end;
                }
            }
            if (start < 0 || (end != -1 && end <= start))
            {
                diag += " empty-sel";
                return null;
            }
            string textDiag;
            string full = WindowTextViaWmGetText(hwnd, out textDiag);
            diag += " " + textDiag;
            return SubstringSelection(full, start, end, ref diag);
        }

        // ComboBox/ListBox 項目文字（StringBuilder overload 封送）。
        private static string ItemTextViaMessage(IntPtr hwnd, uint lengthMsg,
            uint textMsg, int index, ref string diag)
        {
            IntPtr resultLength;
            if (!SendMsg300(hwnd, lengthMsg, new IntPtr(index), IntPtr.Zero, out resultLength))
            {
                diag += " itemlen-timeout";
                return null;
            }
            long length = resultLength.ToInt64();
            if (length < 0) { diag += " itemlen-err"; return null; }
            if (length > 1024 * 1024) length = 1024 * 1024;
            StringBuilder buffer = new StringBuilder((int)length + 1);
            IntPtr resultCopied;
            if (!SendMsgText300(hwnd, textMsg, new IntPtr(index), buffer, out resultCopied))
            {
                diag += " itemtext-timeout";
                return null;
            }
            return buffer.ToString();
        }

        // ComboBox：CB_GETEDITSEL 打包 start/end + WM_GETTEXT 子字串；
        // 無編輯選取時退回 CB_GETCURSEL + CB_GETLBTEXT 目前項目。
        private static string ReadComboBoxSelection(IntPtr hwnd, out string diag)
        {
            diag = "";
            IntPtr result;
            if (SendMsg300(hwnd, CB_GETEDITSEL, IntPtr.Zero, IntPtr.Zero, out result))
            {
                long packed = result.ToInt64();
                int start = (int)(packed & 0xFFFF);
                int end = (int)((packed >> 16) & 0xFFFF);
                diag = "editstart=" + start + " editend=" + end;
                if (end > start)
                {
                    string textDiag;
                    string full = WindowTextViaWmGetText(hwnd, out textDiag);
                    diag += " " + textDiag;
                    string selected = SubstringSelection(full, start, end, ref diag);
                    if (!string.IsNullOrWhiteSpace(selected)) return selected;
                }
            }
            IntPtr resultSel;
            if (!SendMsg300(hwnd, CB_GETCURSEL, IntPtr.Zero, IntPtr.Zero, out resultSel)
                || resultSel.ToInt64() < 0)
            {
                diag += " no-cursel";
                return null;
            }
            int index = (int)resultSel.ToInt64();
            diag += " cursel=" + index;
            return ItemTextViaMessage(hwnd, CB_GETLBTEXTLEN, CB_GETLBTEXT, index, ref diag);
        }

        // ListBox：多選 LB_GETSELCOUNT/LB_GETSELITEMS（遠端緩衝存
        // 索引陣列）逐項 LB_GETTEXT 以換行串接；單選退回
        // LB_GETCURSEL + LB_GETTEXT。
        private static string ReadListBoxSelection(IntPtr hwnd, out string diag)
        {
            diag = "";
            IntPtr resultCount;
            if (SendMsg300(hwnd, LB_GETSELCOUNT, IntPtr.Zero, IntPtr.Zero, out resultCount)
                && resultCount.ToInt64() > 0)
            {
                int count = (int)Math.Min(resultCount.ToInt64(), 10000);
                diag = "selcount=" + count;
                byte[] bytes;
                IntPtr msgResult;
                string remoteDiag;
                if (RemoteBufferRoundTrip(hwnd, LB_GETSELITEMS,
                        new IntPtr(count), count * 4, out bytes,
                        out msgResult, out remoteDiag))
                {
                    int copied = (int)msgResult.ToInt64();
                    if (copied < 0 || copied > count) copied = count;
                    StringBuilder joined = new StringBuilder();
                    for (int i = 0; i < copied; i++)
                    {
                        int index = BitConverter.ToInt32(bytes, i * 4);
                        string item = ItemTextViaMessage(hwnd, LB_GETTEXTLEN,
                            LB_GETTEXT, index, ref diag);
                        if (string.IsNullOrEmpty(item)) continue;
                        if (joined.Length > 0) joined.Append("\n");
                        joined.Append(item);
                        if (joined.Length > 1024 * 1024) break;
                    }
                    if (joined.Length > 0) return joined.ToString();
                    diag += " selitems-empty";
                }
                else diag += " selitems-" + remoteDiag;
            }
            IntPtr resultSel;
            if (!SendMsg300(hwnd, LB_GETCURSEL, IntPtr.Zero, IntPtr.Zero, out resultSel)
                || resultSel.ToInt64() < 0)
            {
                diag += " no-cursel";
                return null;
            }
            int curIndex = (int)resultSel.ToInt64();
            diag += " cursel=" + curIndex;
            return ItemTextViaMessage(hwnd, LB_GETTEXTLEN, LB_GETTEXT, curIndex, ref diag);
        }

        // WM_COPY 備援（UI 執行緒，v3.6.43 候選含 Chromium 轉譯視窗；v3.6.48 在 Ctrl+C 優先失敗後才跑）。先備份剪貼簿全部格式
        // 並深複製，備份不完整（任一格式 GetData/複製失敗）則不執行
        // WM_COPY，確保不遺失使用者剪貼簿內容；對候選視窗（最多 8 個）
        // 逐一送 WM_COPY，以剪貼簿序號變化判定是否複製成功；
        // finally 一律還原（原本空則 Clear）。
        private string TryGetSelectedTextViaWmCopy(List<IntPtr> candidates,
            out string diag)
        {
            diag = "";
            if (candidates == null || candidates.Count == 0)
            {
                diag = "no-candidates";
                SelectionLog("wmcopy skipped diag=" + diag);
                return null;
            }
            List<KeyValuePair<string, object>> backup;
            bool originallyEmpty;
            string backupDiag;
            if (!TryBackupClipboard(out backup, out originallyEmpty, out backupDiag))
            {
                diag = "backup-incomplete " + backupDiag;
                SelectionLog("wmcopy skipped diag=" + diag);
                return null;
            }
            diag += " backup formats=" + backup.Count;
            string found = null;
            // WM_COPY 前抑制剪貼簿監控 2 秒（還原後再延長 800ms）
            suppressClipboardMonitorUntil = DateTime.UtcNow.AddSeconds(2);
            try
            {
                int tried = 0;
                foreach (IntPtr hwnd in candidates)
                {
                    if (tried >= 8) break; // Electron/WebView2 候選較多（v3.6.43）
                    tried++;
                    string cls = ClassNameOf(hwnd);
                    uint sequenceBefore = GetClipboardSequenceNumber();
                    IntPtr result;
                    bool sent = SendMsg300(hwnd, WM_COPY, IntPtr.Zero,
                        IntPtr.Zero, out result);
                    bool changed = false;
                    DateTime deadline = DateTime.UtcNow.AddMilliseconds(80); // v3.6.45 原300ms/候選太慢，選取會消失
                    while (DateTime.UtcNow < deadline)
                    {
                        if (GetClipboardSequenceNumber() != sequenceBefore)
                        {
                            changed = true;
                            break;
                        }
                        Thread.Sleep(10);
                    }
                    if (!changed
                        && GetClipboardSequenceNumber() != sequenceBefore)
                        changed = true;
                    string text = null;
                    string d = "sent=" + sent + " seqChanged=" + changed;
                    if (changed)
                    {
                        try
                        {
                            if (Clipboard.ContainsText())
                                text = Clipboard.GetText();
                        }
                        catch (Exception ex)
                        {
                            d += " readEx=" + ex.GetType().Name;
                        }
                    }
                    SelectionLog("wmcopy class=" + cls
                        + " len=" + (text == null ? 0 : text.Length)
                        + " diag=" + d);
                    diag += " [" + cls + " " + d + "]";
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        found = text;
                        break;
                    }
                }
            }
            finally
            {
                RestoreClipboardBackup(backup, originallyEmpty, "wmcopy",
                    ref diag);
            }
            return found;
        }

        // 還原剪貼簿備份（Ctrl+C 優先／WM_COPY 備援共用）：原本空則 Clear，否則
        // 全部格式寫回；還原後抑制監控 800ms，避免誤觸發翻譯。
        private void RestoreClipboardBackup(
            List<KeyValuePair<string, object>> backup, bool originallyEmpty,
            string logPrefix, ref string diag)
        {
            try
            {
                if (originallyEmpty)
                {
                    Clipboard.Clear();
                }
                else
                {
                    DataObject data = new DataObject();
                    foreach (KeyValuePair<string, object> pair in backup)
                        data.SetData(pair.Key, pair.Value);
                    Clipboard.SetDataObject(data, true, 5, 50);
                }
                SelectionLog(logPrefix + " clipboard restored formats="
                    + backup.Count + " empty=" + originallyEmpty);
            }
            catch (Exception ex)
            {
                SelectionLog(logPrefix + " clipboard restore FAILED ex="
                    + ex.GetType().Name + " formats=" + backup.Count);
                diag += " restore-failed";
            }
            suppressClipboardMonitorUntil =
                DateTime.UtcNow.AddMilliseconds(800);
        }

        private static bool IsKeyHeld(int vKey)
        {
            try { return (GetAsyncKeyState(vKey) & 0x8000) != 0; }
            catch { return false; }
        }

        // v3.6.49：以掃描碼送鍵（KEYEVENTF_SCANCODE，wVk=0）。
        private static INPUT ScanKeyInput(ushort scanCode, bool keyUp)
        {
            INPUT input = new INPUT();
            input.type = INPUT_KEYBOARD;
            input.U.ki.wVk = 0;
            input.U.ki.wScan = scanCode;
            input.U.ki.dwFlags = KEYEVENTF_SCANCODE
                | (keyUp ? KEYEVENTF_KEYUP : 0);
            input.U.ki.time = 0;
            input.U.ki.dwExtraInfo = IntPtr.Zero;
            return input;
        }

        private static string WindowTitleOf(IntPtr hwnd)
        {
            try
            {
                if (hwnd == IntPtr.Zero) return "";
                StringBuilder title = new StringBuilder(256);
                if (GetWindowText(hwnd, title, title.Capacity) > 0)
                    return title.ToString();
            }
            catch { }
            return "";
        }

        // v3.6.51：確保框選根視窗在前景。前景已是框選視窗（或同
        // 程序）直接成功；不一致時以 AttachThreadInput（本執行緒＋
        // 原前景執行緒＋目標執行緒）配合 SetForegroundWindow /
        // BringWindowToTop 帶到前景，log 記錄原前景與結果。送完不
        // 還原原前景（框選視窗本就該是前景）。
        private bool EnsureRootForeground(IntPtr rootHwnd,
            string logPrefix, out string diag)
        {
            diag = "";
            IntPtr foreground = GetForegroundWindow();
            IntPtr foregroundRoot = foreground == IntPtr.Zero
                ? IntPtr.Zero : GetAncestor(foreground, GA_ROOT);
            if (foregroundRoot == IntPtr.Zero) foregroundRoot = foreground;
            bool sameProcess = ProcessIdOf(foregroundRoot) != 0
                && ProcessIdOf(foregroundRoot) == ProcessIdOf(rootHwnd);
            if (foregroundRoot == rootHwnd || sameProcess)
            {
                diag = "fg-ok fg=" + ProcessNameOf(foregroundRoot);
                return true;
            }
            string originalFg = ProcessNameOf(foregroundRoot);
            uint pid;
            uint targetThread = GetWindowThreadProcessId(rootHwnd, out pid);
            uint fgThread = foregroundRoot == IntPtr.Zero ? 0
                : GetWindowThreadProcessId(foregroundRoot, out pid);
            uint currentThread = GetCurrentThreadId();
            bool attachedFg = false, attachedTarget = false;
            bool setOk = false, topOk = false;
            try
            {
                if (fgThread != 0 && fgThread != currentThread)
                    attachedFg = AttachThreadInput(currentThread,
                        fgThread, true);
                if (targetThread != 0 && targetThread != currentThread
                    && targetThread != fgThread)
                    attachedTarget = AttachThreadInput(currentThread,
                        targetThread, true);
                if (IsIconic(rootHwnd)) ShowWindow(rootHwnd, 9); // SW_RESTORE
                topOk = BringWindowToTop(rootHwnd);
                setOk = SetForegroundWindow(rootHwnd);
                if (!setOk)
                {
                    // 再試一次：先 SetForegroundWindow 後 BringWindowToTop
                    Thread.Sleep(30);
                    setOk = SetForegroundWindow(rootHwnd);
                    topOk = BringWindowToTop(rootHwnd) || topOk;
                }
            }
            catch (Exception ex)
            {
                diag = "bring-fg ex=" + ex.GetType().Name
                    + " origFg=" + originalFg
                    + " root=" + ProcessNameOf(rootHwnd);
                SelectionLog(logPrefix + " " + diag);
                return false;
            }
            finally
            {
                try
                {
                    if (attachedTarget)
                        AttachThreadInput(currentThread, targetThread, false);
                    if (attachedFg)
                        AttachThreadInput(currentThread, fgThread, false);
                }
                catch { }
            }
            // 等前景切換生效（最多 300ms）
            DateTime deadline = DateTime.UtcNow.AddMilliseconds(300);
            bool nowOk = false;
            while (DateTime.UtcNow < deadline)
            {
                IntPtr fgNow = GetForegroundWindow();
                IntPtr fgRootNow = fgNow == IntPtr.Zero
                    ? IntPtr.Zero : GetAncestor(fgNow, GA_ROOT);
                if (fgRootNow == IntPtr.Zero) fgRootNow = fgNow;
                if (fgRootNow == rootHwnd
                    || (ProcessIdOf(fgRootNow) != 0
                        && ProcessIdOf(fgRootNow) == ProcessIdOf(rootHwnd)))
                { nowOk = true; break; }
                Thread.Sleep(15);
            }
            diag = "bring-fg origFg=" + originalFg
                + " root=" + ProcessNameOf(rootHwnd)
                + " setFg=" + setOk + " bringTop=" + topOk
                + " attachedFg=" + attachedFg
                + " attachedTarget=" + attachedTarget
                + " nowFgOk=" + nowOk
                + " nowFg=" + ProcessNameOf(GetForegroundWindow());
            SelectionLog(logPrefix + " " + diag);
            return nowOk;
        }

        // Ctrl+C 優先流程（UI 執行緒，v3.6.44 新增、v3.6.48 提前為主流程）。
        // 框選放開當下立即備份原始剪貼簿全部格式（備份不完整不執行），
        // 模擬 Ctrl+C 複製框選文字到剪貼簿、讀取文字並先啟動翻譯，
        // finally 再還原原始剪貼簿並抑制自家監控誤觸，確保最終剪貼簿不變。
        // 前景保護：按鍵送往前景視窗，前景根視窗須即框選按下點視窗
        // （或同程序），否則不執行，避免複製錯程式或干擾使用者操作。
        // 修飾鍵保護：Shift/Alt/Win 按住時先等放開（最多 600ms），
        // 仍按住則不執行；Ctrl 已按住時只送 C 按下/放開、不動 Ctrl
        // 狀態；Ctrl 未按住時一批送 Ctrl↓ C↓ C↑ Ctrl↑，不殘留按鍵。
        private string TryGetSelectedTextViaCtrlC(IntPtr rootHwnd,
            bool ctrlFirst, bool museProfile,
            Action<string> copiedTextHandler, out string diag)
        {
            string logPrefix = ctrlFirst ? "ctrlc-first" : "ctrlc";
            diag = "";
            if (rootHwnd == IntPtr.Zero || IsOwnProcessWindow(rootHwnd))
            {
                diag = "skipped invalid-root root="
                    + ProcessNameOf(rootHwnd);
                SelectionLog(logPrefix + " " + diag);
                return null;
            }
            // v3.6.51：前景不一致（如前景 Muse.Root、框選在第二螢幕
            // Edge）不再跳過：先把框選按下點根視窗帶到前景再送
            // Ctrl+C；帶前景失敗才跳過，避免複製錯程式。
            string bringDiag;
            if (!EnsureRootForeground(rootHwnd, logPrefix, out bringDiag))
            {
                diag = "skipped bring-fg-failed " + bringDiag;
                SelectionLog(logPrefix + " " + diag);
                return null;
            }
            diag = bringDiag;
            // 等 Shift/Alt/Win 放開，避免變成 Ctrl+Shift+C 等其他快捷鍵
            DateTime waitDeadline = DateTime.UtcNow.AddMilliseconds(600);
            while ((IsKeyHeld(VK_SHIFT) || IsKeyHeld(VK_MENU)
                    || IsKeyHeld(VK_LWIN) || IsKeyHeld(VK_RWIN))
                && DateTime.UtcNow < waitDeadline)
                Thread.Sleep(10);
            if (IsKeyHeld(VK_SHIFT) || IsKeyHeld(VK_MENU)
                || IsKeyHeld(VK_LWIN) || IsKeyHeld(VK_RWIN))
            {
                diag = "skipped modifiers-held";
                SelectionLog(logPrefix + " " + diag);
                return null;
            }
            List<KeyValuePair<string, object>> backup;
            bool originallyEmpty;
            string backupDiag;
            if (!TryBackupClipboard(out backup, out originallyEmpty,
                    out backupDiag))
            {
                diag = "backup-incomplete " + backupDiag;
                SelectionLog(logPrefix + " skipped diag=" + diag);
                return null;
            }
            diag = "backup formats=" + backup.Count;
            string found = null;
            // Ctrl+C 前抑制剪貼簿監控 2 秒（還原後再延長 800ms，避免複製/還原誤觸）
            suppressClipboardMonitorUntil = DateTime.UtcNow.AddSeconds(2);
            try
            {
                bool ctrlHeld = IsKeyHeld(VK_CONTROL);
                // v3.6.49：掃描碼送鍵；Ctrl 已按住只送 C，不動 Ctrl。
                INPUT[] inputs = ctrlHeld
                    ? new INPUT[]
                      {
                          ScanKeyInput(SCAN_C, false),
                          ScanKeyInput(SCAN_C, true)
                      }
                    : new INPUT[]
                      {
                          ScanKeyInput(SCAN_CONTROL, false),
                          ScanKeyInput(SCAN_C, false),
                          ScanKeyInput(SCAN_C, true),
                          ScanKeyInput(SCAN_CONTROL, true)
                      };
                // v3.6.45：送鍵後輪詢剪貼簿序號，400ms 無變化重送
                // 一次再輪詢 600ms（網頁選取/焦點競態時第一次可能
                // 被吃掉）；log 記錄前景/根視窗程式確認送鍵目標。
                uint sequenceBefore = GetClipboardSequenceNumber();
                uint sent = 0; int sendError = 0; bool changed = false;
                int sends = 0;
                int maxSends = museProfile ? 3 : 2;
                for (int sendAttempt = 0; sendAttempt < maxSends && !changed; sendAttempt++)
                {
                    if (sendAttempt > 0) Thread.Sleep(60);
                    // v3.6.49：每次送鍵前不搶焦點地確認前景根視窗
                    // 仍即框選程式（或同程序）；前景已變則不送，
                    // 避免複製錯程式。log 記方式/前景標題/程序名。
                    IntPtr fgNow = GetForegroundWindow();
                    IntPtr fgRootNow = fgNow == IntPtr.Zero
                        ? IntPtr.Zero : GetAncestor(fgNow, GA_ROOT);
                    if (fgRootNow == IntPtr.Zero) fgRootNow = fgNow;
                    bool fgOk = fgRootNow == rootHwnd
                        || (ProcessIdOf(fgRootNow) != 0
                            && ProcessIdOf(fgRootNow)
                                == ProcessIdOf(rootHwnd));
                    SelectionLog(logPrefix + " sendAttempt=" + (sendAttempt+1)
                        + " method=scancode fgOk=" + fgOk
                        + " fgProc=" + ProcessNameOf(fgRootNow)
                        + " fgTitle=\"" + WindowTitleOf(fgRootNow) + "\""
                        + " root=" + ProcessNameOf(rootHwnd));
                    if (!fgOk || IsOwnProcessWindow(fgRootNow))
                    {
                        // v3.6.51：前景又被搶走時再帶一次框選視窗
                        string bringDiag2;
                        if (EnsureRootForeground(rootHwnd, logPrefix,
                                out bringDiag2))
                        {
                            diag += " " + bringDiag2;
                        }
                        else
                        {
                            diag += " fg-changed-before-send "
                                + bringDiag2;
                            break;
                        }
                    }
                    sent = SendInput((uint)inputs.Length, inputs,
                        Marshal.SizeOf(typeof(INPUT)));
                    sends++;
                    sendError = sent == (uint)inputs.Length
                        ? 0 : Marshal.GetLastWin32Error();
                    // v3.6.53 Muse 分段輪詢：250/450/700ms 三送，
                    // 早重送早成功、總等待延長；一般程式 400/600ms。
                    int waitMs = museProfile
                        ? (sendAttempt == 0 ? 250
                            : sendAttempt == 1 ? 450 : 700)
                        : (sendAttempt == 0 ? 400 : 600);
                    DateTime deadline = DateTime.UtcNow.AddMilliseconds(waitMs);
                    while (DateTime.UtcNow < deadline)
                    {
                        if (GetClipboardSequenceNumber() != sequenceBefore)
                        { changed = true; break; }
                        Thread.Sleep(10);
                    }
                    if (!changed
                        && GetClipboardSequenceNumber() != sequenceBefore)
                        changed = true;
                    SelectionLog(logPrefix + " sendAttempt=" + (sendAttempt+1)
                        + " method=scancode seqChanged=" + changed
                        + " fg=" + ProcessNameOf(GetForegroundWindow())
                        + " root=" + ProcessNameOf(rootHwnd));
                }
                string d = (museProfile ? "muse-profile=1 " : "")
                    + "method=scancode sent=" + sent + "/" + inputs.Length
                    + " sends=" + sends
                    + " ctrlHeld=" + ctrlHeld
                    + " seqChanged=" + changed
                    + (sendError != 0 ? " err=" + sendError : "");
                if (changed)
                {
                    try
                    {
                        if (Clipboard.ContainsText())
                            found = Clipboard.GetText();
                    }
                    catch (Exception ex)
                    {
                        d += " readEx=" + ex.GetType().Name;
                    }
                }
                SelectionLog(logPrefix + " len="
                    + (found == null ? 0 : found.Length) + " diag=" + d);
                diag += " " + d;
                if (string.IsNullOrWhiteSpace(found)) found = null;
                // 順序：讀到複製文字後先啟動翻譯，finally 才還原原始剪貼簿。
                if (found != null && copiedTextHandler != null)
                    copiedTextHandler(found.Trim());
            }
            finally
            {
                RestoreClipboardBackup(backup, originallyEmpty, logPrefix,
                    ref diag);
            }
            return found;
        }

        // 備份剪貼簿全部格式（GetFormats(false) 原生格式）並深複製；
        // 任一格式 GetData 或複製失敗回傳 false（備份不完整）。
        private static bool TryBackupClipboard(
            out List<KeyValuePair<string, object>> backup,
            out bool originallyEmpty, out string diag)
        {
            backup = new List<KeyValuePair<string, object>>();
            originallyEmpty = false;
            diag = "";
            IDataObject data;
            try { data = Clipboard.GetDataObject(); }
            catch (Exception ex)
            {
                diag = "getdataobject-ex=" + ex.GetType().Name;
                return false;
            }
            if (data == null)
            {
                originallyEmpty = true;
                diag = "empty";
                return true;
            }
            string[] formats;
            try { formats = data.GetFormats(false); }
            catch (Exception ex)
            {
                diag = "getformats-ex=" + ex.GetType().Name;
                return false;
            }
            if (formats == null || formats.Length == 0)
            {
                originallyEmpty = true;
                diag = "empty";
                return true;
            }
            foreach (string format in formats)
            {
                object value;
                try { value = data.GetData(format, false); }
                catch (Exception ex)
                {
                    diag = "getdata-failed format=" + format
                        + " ex=" + ex.GetType().Name;
                    return false;
                }
                if (value == null)
                {
                    diag = "getdata-null format=" + format;
                    return false;
                }
                object cloned;
                if (!TryDeepCloneClipboardValue(value, out cloned))
                {
                    diag = "clone-failed format=" + format
                        + " type=" + value.GetType().FullName;
                    return false;
                }
                backup.Add(new KeyValuePair<string, object>(format, cloned));
            }
            diag = "formats=" + backup.Count;
            return true;
        }

        private static bool TryDeepCloneClipboardValue(object value,
            out object cloned)
        {
            cloned = null;
            try
            {
                if (value is string) { cloned = value; return true; }
                string[] stringArray = value as string[];
                if (stringArray != null)
                {
                    cloned = (string[])stringArray.Clone();
                    return true;
                }
                byte[] byteArray = value as byte[];
                if (byteArray != null)
                {
                    cloned = (byte[])byteArray.Clone();
                    return true;
                }
                MemoryStream stream = value as MemoryStream;
                if (stream != null)
                {
                    MemoryStream copy = new MemoryStream(stream.ToArray());
                    try
                    {
                        copy.Position = Math.Min(stream.Position, copy.Length);
                    }
                    catch { }
                    cloned = copy;
                    return true;
                }
                Image image = value as Image;
                if (image != null)
                {
                    cloned = image.Clone();
                    return cloned != null;
                }
                ICloneable cloneable = value as ICloneable;
                if (cloneable != null)
                {
                    cloned = cloneable.Clone();
                    return cloned != null;
                }
                if (value.GetType().IsValueType)
                {
                    cloned = value;
                    return true;
                }
                return false;
            }
            catch { cloned = null; return false; }
        }

        private static uint ProcessIdOf(IntPtr hwnd){ if(hwnd==IntPtr.Zero) return 0; uint id; try{GetWindowThreadProcessId(hwnd,out id);return id;}catch{return 0;} }
        private static string ProcessNameOf(IntPtr hwnd){ try{ uint id=ProcessIdOf(hwnd); if(id==0) return "?"; return System.Diagnostics.Process.GetProcessById((int)id).ProcessName; }catch{ return "?"; } }

        // OCR 最後備援（v3.6.46，v3.6.48 改在 Ctrl+C 優先失敗後擷取）：
        // 擷取框選矩形截圖（按下點到放開點，左右外擴 10px、上下外擴
        // 6px；雙擊選字等小範圍至少 120x28 以含完整字詞），裁切到
        // 虛擬螢幕範圍。截圖只存記憶體
        // Bitmap、不存檔；四策略全失敗時才 OCR，成功路徑直接釋放。
        private static Bitmap CaptureSelectionBitmap(Point downPoint,
            Point upPoint, out string diag)
        {
            diag = "";
            try
            {
                Rectangle rect = Rectangle.FromLTRB(
                    Math.Min(downPoint.X, upPoint.X),
                    Math.Min(downPoint.Y, upPoint.Y),
                    Math.Max(downPoint.X, upPoint.X),
                    Math.Max(downPoint.Y, upPoint.Y));
                rect.Inflate(10, 6);
                if (rect.Width < 120)
                {
                    int cx = rect.X + rect.Width / 2;
                    rect.X = cx - 60; rect.Width = 120;
                }
                if (rect.Height < 28)
                {
                    int cy = rect.Y + rect.Height / 2;
                    rect.Y = cy - 14; rect.Height = 28;
                }
                rect.Intersect(SystemInformation.VirtualScreen);
                if (rect.Width <= 0 || rect.Height <= 0)
                {
                    diag = "empty-rect";
                    return null;
                }
                Bitmap bitmap = new Bitmap(rect.Width, rect.Height,
                    System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.CopyFromScreen(rect.Location, Point.Empty, rect.Size,
                        CopyPixelOperation.SourceCopy);
                }
                diag = "rect=" + rect.X + "," + rect.Y + " "
                    + rect.Width + "x" + rect.Height;
                return bitmap;
            }
            catch (Exception ex)
            {
                diag = "capture-ex=" + ex.GetType().Name;
                return null;
            }
        }

        // OCR 最後備援：Windows 內建 OCR（Windows.Media.Ocr，Win10/11 內建、
        // 免下載）辨識框選截圖。以晚期繫結（Type.GetType
        // ContentType=WindowsRuntime + 反射）呼叫 WinRT，不需編譯期
        // 參考 Windows.winmd、不新增檔案相依；系統無 OCR 辨識語言
        // 或 WinRT 不可用時回傳 null 並在 diag 說明原因（狀態列提示
        // 安裝中文 OCR 語言套件）。Tesseract 需另下載引擎與語言檔
        // （數十 MB）且中文效果未必較佳，先以內建為主（規格書說明）。
        // 辨識語言依序 zh-Hant、zh-TW、en-US、en，使用者設定檔語言
        // 為最後備援。截圖前處理：小圖放大至高約 90px（最多 3 倍）、
        // 灰階化、深底（選取反白）自動反轉，提高辨識率。辨識結果
        // 交 HandleIncomingText 同樣去除網址/路徑、空值不理會。
        private string TryGetSelectedTextViaOcr(Bitmap bitmap,
            bool museProfile, out string diag)
        {
            // v3.6.53：OCR 引擎可選。PaddleOCR 已選且已下載先本地推論，
            // 未下載/失敗提示並退回 Windows 內建 OCR。
            if (Settings.NormalizeOcrEngine(settings.OcrEngine) == "PaddleOCR")
            {
                string paddleDiag;
                string paddleText = PaddleOcrService.Recognize(bitmap, out paddleDiag);
                if (!string.IsNullOrWhiteSpace(paddleText))
                { diag = paddleDiag; return paddleText; }
                SelectionLog("paddle-ocr fallback-windows diag=" + paddleDiag);
                AppLog.Error("program", "PaddleOCR 未取得文字，退回 Windows OCR diag=" + paddleDiag, null);
                string winDiag;
                string winText = TryGetSelectedTextViaWindowsOcr(bitmap, museProfile, out winDiag);
                diag = paddleDiag + " fallback-windows " + winDiag;
                return winText;
            }
            return TryGetSelectedTextViaWindowsOcr(bitmap, museProfile, out diag);
        }

        private static string TryGetSelectedTextViaWindowsOcr(Bitmap bitmap,
            bool museProfile, out string diag)
        {
            diag = "";
            // v3.6.47 修復 ArgumentException 0x80070057：log 顯示
            // OCR 在建立 SoftwareBitmap/辨識時參數錯誤。主因是
            // CreateCopyFromBuffer 的 width/height 參數型別為 Int32，
            // 舊版以 (uint) 傳入經反射呼叫被 WinRT 拒絕。另加防呆：
            // 尺寸夾在引擎 MaxImageDimension 內、像素長度驗證、
            // 每一步記錄 step 於 diag，例外時可判定卡在哪一步；
            // CreateCopyFromBuffer 失敗時改用建構子＋CopyFromBuffer。
            string step = "init";
            object softwareBitmap = null;
            // v3.6.49：diag 上下文提升至 try 外，例外時一併記錄
            // step/status/hr/lang/size，不再只有 NullReference。
            string langUsed = "";
            string ocrSize = "";
            int ocrStatus = -1;
            try
            {
                if (bitmap == null || bitmap.Width <= 0 || bitmap.Height <= 0)
                { diag = "ocr-empty-bitmap"; return null; }
                step = "get-winrt-types";
                Type ocrEngineType = Type.GetType(
                    "Windows.Media.Ocr.OcrEngine, Windows, ContentType=WindowsRuntime");
                Type languageType = Type.GetType(
                    "Windows.Globalization.Language, Windows, ContentType=WindowsRuntime");
                Type softwareBitmapType = Type.GetType(
                    "Windows.Graphics.Imaging.SoftwareBitmap, Windows, ContentType=WindowsRuntime");
                Type dataWriterType = Type.GetType(
                    "Windows.Storage.Streams.DataWriter, Windows, ContentType=WindowsRuntime");
                if (ocrEngineType == null || languageType == null
                    || softwareBitmapType == null || dataWriterType == null)
                {
                    diag = "winrt-ocr-unavailable step=" + step;
                    return null;
                }
                step = "create-engine";
                object engine = null;
                MethodInfo tryCreate = ocrEngineType.GetMethod(
                    "TryCreateFromLanguage");
                foreach (string tag in new string[]
                    { "zh-Hant", "zh-TW", "en-US", "en" })
                {
                    try
                    {
                        object language = Activator.CreateInstance(
                            languageType, tag);
                        engine = tryCreate.Invoke(null,
                            new object[] { language });
                    }
                    catch { engine = null; }
                    if (engine != null) { langUsed = tag; break; }
                }
                if (engine == null)
                {
                    try
                    {
                        engine = ocrEngineType.GetMethod(
                            "TryCreateFromUserProfileLanguages")
                            .Invoke(null, null);
                        if (engine != null) langUsed = "user-profile";
                    }
                    catch { engine = null; }
                }
                if (engine == null)
                {
                    diag = "no-ocr-recognizer-language step=" + step;
                    return null;
                }
                int maxDimension = 10000;
                try
                {
                    PropertyInfo maxProp = ocrEngineType
                        .GetProperty("MaxImageDimension");
                    if (maxProp != null)
                    {
                        int v = Convert.ToInt32(
                            maxProp.GetValue(engine, null));
                        if (v > 0) maxDimension = v;
                    }
                }
                catch { }
                using (Bitmap prepared0 = PrepareBitmapForOcr(bitmap, museProfile))
                using (Bitmap prepared = ClampBitmapForOcr(prepared0, maxDimension))
                {
                    ocrSize = prepared.Width + "x" + prepared.Height;
                    step = "pixels";
                    byte[] pixels = BitmapToBgraBytes(prepared);
                    if (pixels == null
                        || pixels.Length != prepared.Width * prepared.Height * 4)
                    {
                        diag = "ocr-pixel-length-mismatch step=" + step
                            + " size=" + prepared.Width + "x" + prepared.Height
                            + " bytes=" + (pixels == null ? 0 : pixels.Length);
                        return null;
                    }
                    step = "datawriter";
                    object writer = Activator.CreateInstance(dataWriterType);
                    object buffer;
                    try
                    {
                        dataWriterType.GetMethod("WriteBytes").Invoke(writer,
                            new object[] { pixels });
                        buffer = dataWriterType.GetMethod("DetachBuffer")
                            .Invoke(writer, null);
                    }
                    finally { DisposeWinRt(writer); }
                    if (buffer == null)
                    { diag = "ocr-buffer-null step=" + step; return null; }
                    // BitmapPixelFormat.Bgra8=87、BitmapAlphaMode.Ignore=2
                    // width/height 必須是 Int32（v3.6.47 修復，舊版誤傳 uint）
                    step = "create-softwarebitmap";
                    MethodInfo create = null;
                    foreach (MethodInfo m in softwareBitmapType.GetMethods())
                    {
                        if (m.Name == "CreateCopyFromBuffer"
                            && m.GetParameters().Length == 5)
                        { create = m; break; }
                    }
                    if (create != null)
                    {
                        ParameterInfo[] ps = create.GetParameters();
                        try
                        {
                            softwareBitmap = create.Invoke(null, new object[]
                            {
                                buffer,
                                Enum.ToObject(ps[1].ParameterType, 87),
                                prepared.Width,
                                prepared.Height,
                                Enum.ToObject(ps[4].ParameterType, 2)
                            });
                        }
                        catch { softwareBitmap = null; }
                    }
                    if (softwareBitmap == null)
                    {
                        // 備援：建構子 SoftwareBitmap(format,w,h,alpha)
                        // ＋ CopyFromBuffer(buffer)
                        step = "create-softwarebitmap-ctor";
                        foreach (System.Reflection.ConstructorInfo ctor
                            in softwareBitmapType.GetConstructors())
                        {
                            ParameterInfo[] cp = ctor.GetParameters();
                            if (cp.Length != 4) continue;
                            softwareBitmap = ctor.Invoke(new object[]
                            {
                                Enum.ToObject(cp[0].ParameterType, 87),
                                prepared.Width,
                                prepared.Height,
                                Enum.ToObject(cp[3].ParameterType, 2)
                            });
                            break;
                        }
                        if (softwareBitmap == null)
                        {
                            diag = "softwarebitmap-create-missing step=" + step;
                            return null;
                        }
                        step = "copy-from-buffer";
                        softwareBitmapType.GetMethod("CopyFromBuffer")
                            .Invoke(softwareBitmap, new object[] { buffer });
                    }
                    step = "recognize-async";
                    MethodInfo recognize = ocrEngineType
                        .GetMethod("RecognizeAsync");
                    if (recognize == null)
                    {
                        diag = "ocr-recognize-missing step=" + step
                            + " lang=" + langUsed + " size=" + ocrSize;
                        return null;
                    }
                    object op = recognize.Invoke(engine,
                        new object[] { softwareBitmap });
                    if (op == null)
                    {
                        diag = "ocr-op-null step=" + step
                            + " lang=" + langUsed + " size=" + ocrSize;
                        return null;
                    }
                    // v3.6.51 修復 status=-2：WinRT op 為 COM 物件
                    // （__ComObject），op.GetType() 反射取不到
                    // Status/GetResults（舊版 status=-2、
                    // ocr-getresults-missing）。改以
                    // System.Runtime.WindowsRuntime 的
                    // WindowsRuntimeSystemExtensions.AsTask<OcrResult>
                    // 轉成 Task 等待取結果；失敗再退回介面反射。
                    step = "wait-result-astask";
                    object result = null;
                    string waitDiag = "";
                    result = WaitWinRtAsyncResult(op,
                        "Windows.Media.Ocr.OcrResult, Windows, ContentType=WindowsRuntime",
                        10000, out waitDiag);
                    if (result == null)
                    {
                        diag = "ocr-astask-failed step=" + step
                            + " " + waitDiag
                            + " lang=" + langUsed + " size=" + ocrSize;
                        return null;
                    }
                    ocrStatus = 1;
                    step = "get-results";
                    PropertyInfo textProp = result.GetType()
                        .GetProperty("Text");
                    string text = textProp == null ? null
                        : textProp.GetValue(result, null) as string;
                    diag = "lang=" + langUsed + " size=" + prepared.Width
                        + "x" + prepared.Height + " maxDim=" + maxDimension;
                    return text;
                }
            }
            catch (Exception ex)
            {
                Exception inner = ex;
                System.Reflection.TargetInvocationException tie =
                    ex as System.Reflection.TargetInvocationException;
                if (tie != null && tie.InnerException != null)
                    inner = tie.InnerException;
                diag = "ocr-ex=" + inner.GetType().Name
                    + " hr=0x" + inner.HResult.ToString("X8")
                    + " step=" + step + " status=" + ocrStatus
                    + " lang=" + langUsed + " size=" + ocrSize;
                return null;
            }
            finally { DisposeWinRt(softwareBitmap); }
        }

        // v3.6.51：WinRT IAsyncOperation<T> 經
        // WindowsRuntimeSystemExtensions.AsTask<T> 轉 Task 等待。
        // op 為 COM 物件不能直接反射 Status/GetResults。
        private static object WaitWinRtAsyncResult(object op,
            string resultTypeName, int timeoutMs, out string diag)
        {
            diag = "";
            try
            {
                Type resultType = Type.GetType(resultTypeName);
                if (resultType == null)
                { diag = "result-type-missing"; return null; }
                System.Reflection.Assembly asm = null;
                try
                {
                    asm = System.Reflection.Assembly.Load(
                        "System.Runtime.WindowsRuntime, Version=4.0.0.0, "
                        + "Culture=neutral, PublicKeyToken=b77a5c561934e089");
                }
                catch (Exception ex)
                {
                    diag = "load-winrt-asm-ex=" + ex.GetType().Name;
                    return null;
                }
                Type extType = asm.GetType(
                    "System.WindowsRuntimeSystemExtensions");
                if (extType == null)
                { diag = "extensions-type-missing"; return null; }
                MethodInfo asTask = null;
                foreach (MethodInfo m in extType.GetMethods(
                    BindingFlags.Public | BindingFlags.Static))
                {
                    if (m.Name != "AsTask" || !m.IsGenericMethodDefinition)
                        continue;
                    ParameterInfo[] ps = m.GetParameters();
                    if (ps.Length == 1
                        && m.GetGenericArguments().Length == 1)
                    { asTask = m; break; }
                }
                if (asTask == null)
                { diag = "astask-method-missing"; return null; }
                object task = asTask.MakeGenericMethod(resultType)
                    .Invoke(null, new object[] { op });
                if (task == null)
                { diag = "astask-null"; return null; }
                System.Threading.Tasks.Task t =
                    task as System.Threading.Tasks.Task;
                if (t == null)
                { diag = "astask-not-task type=" + task.GetType().Name; return null; }
                bool completed;
                try { completed = t.Wait(timeoutMs); }
                catch (AggregateException ae)
                {
                    Exception inner = ae.InnerException ?? ae;
                    diag = "astask-wait-ex=" + inner.GetType().Name
                        + " hr=0x" + inner.HResult.ToString("X8")
                        + " status=" + t.Status;
                    return null;
                }
                if (!completed)
                {
                    diag = "astask-timeout status=" + t.Status;
                    return null;
                }
                if (t.IsFaulted)
                {
                    Exception inner = t.Exception == null ? null
                        : (t.Exception.InnerException ?? t.Exception);
                    diag = "astask-faulted status=" + t.Status
                        + (inner == null ? ""
                            : " ex=" + inner.GetType().Name
                              + " hr=0x" + inner.HResult.ToString("X8"));
                    return null;
                }
                PropertyInfo resultProp = task.GetType()
                    .GetProperty("Result");
                object result = resultProp == null ? null
                    : resultProp.GetValue(task, null);
                diag = "astask-ok status=" + t.Status;
                return result;
            }
            catch (Exception ex)
            {
                Exception inner = ex;
                System.Reflection.TargetInvocationException tie =
                    ex as System.Reflection.TargetInvocationException;
                if (tie != null && tie.InnerException != null)
                    inner = tie.InnerException;
                diag = "astask-ex=" + inner.GetType().Name
                    + " hr=0x" + inner.HResult.ToString("X8");
                return null;
            }
        }

        private static void DisposeWinRt(object obj)
        {
            try
            {
                IDisposable d = obj as IDisposable;
                if (d != null) { d.Dispose(); return; }
                if (obj != null)
                {
                    MethodInfo m = obj.GetType().GetMethod("Dispose",
                        Type.EmptyTypes);
                    if (m != null) m.Invoke(obj, null);
                }
            }
            catch { }
        }

        // OCR 尺寸防呆（v3.6.47）：寬高夾在引擎 MaxImageDimension
        // 內，超過等比縮小；未超過回傳原圖複本（呼叫端統一釋放）。
        private static Bitmap ClampBitmapForOcr(Bitmap source, int maxDimension)
        {
            if (maxDimension <= 0) maxDimension = 10000;
            if (source.Width <= maxDimension && source.Height <= maxDimension)
                return new Bitmap(source);
            double scale = Math.Min((double)maxDimension / source.Width,
                (double)maxDimension / source.Height);
            int width = Math.Max(1, (int)Math.Floor(source.Width * scale));
            int height = Math.Max(1, (int)Math.Floor(source.Height * scale));
            Bitmap clamped = new Bitmap(width, height,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(clamped))
            {
                g.InterpolationMode =
                    System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.Clear(Color.White);
                g.DrawImage(source, 0, 0, width, height);
            }
            return clamped;
        }

        // OCR 前處理：放大（高 <90px 時放大至約 90px、最多 3 倍，
        // 寬上限 4000px）、灰階化、平均亮度偏暗（選取反白深底）
        // 時反轉為黑字白底。回傳新 Bitmap，呼叫端釋放。
        private static Bitmap PrepareBitmapForOcr(Bitmap source,
            bool museProfile)
        {
            // v3.6.53 Muse OCR 加強：放大至高約 140px（最多 4 倍）、
            // 對比拉伸（百分位 2/98）＋反白反轉，提升小字辨識。
            double targetH = museProfile ? 140.0 : 90.0;
            double maxScale = museProfile ? 4.0 : 3.0;
            double scale = 1.0;
            if (source.Height < targetH)
                scale = Math.Min(maxScale, targetH / Math.Max(1, source.Height));
            if (source.Width * scale > 4000)
                scale = 4000.0 / source.Width;
            int width = Math.Max(1, (int)Math.Round(source.Width * scale));
            int height = Math.Max(1, (int)Math.Round(source.Height * scale));
            Bitmap prepared = new Bitmap(width, height,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(prepared))
            {
                g.InterpolationMode =
                    System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.Clear(Color.White);
                g.DrawImage(source, 0, 0, width, height);
            }
            System.Drawing.Imaging.BitmapData data = prepared.LockBits(
                new Rectangle(0, 0, width, height),
                System.Drawing.Imaging.ImageLockMode.ReadWrite,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            try
            {
                int stride = Math.Abs(data.Stride);
                byte[] bytes = new byte[stride * height];
                Marshal.Copy(data.Scan0, bytes, 0, bytes.Length);
                long luminanceSum = 0;
                long pixelCount = 0;
                for (int y = 0; y < height; y++)
                {
                    int row = y * stride;
                    for (int x = 0; x < width; x++)
                    {
                        int i = row + x * 4;
                        int gray = (bytes[i] * 29 + bytes[i + 1] * 150
                            + bytes[i + 2] * 77) >> 8;
                        luminanceSum += gray;
                        pixelCount++;
                    }
                }
                bool invert = pixelCount > 0
                    && (luminanceSum / pixelCount) < 128;
                int loCut = 0, hiCut = 255;
                if (museProfile && pixelCount > 0)
                {
                    int[] hist = new int[256];
                    for (int y = 0; y < height; y++)
                    {
                        int row = y * stride;
                        for (int x = 0; x < width; x++)
                        {
                            int i = row + x * 4;
                            int g0 = (bytes[i] * 29 + bytes[i + 1] * 150
                                + bytes[i + 2] * 77) >> 8;
                            if (invert) g0 = 255 - g0;
                            hist[g0]++;
                        }
                    }
                    long loTarget = pixelCount * 2 / 100;
                    long hiTarget = pixelCount * 98 / 100;
                    long acc = 0;
                    for (int v = 0; v < 256; v++)
                    { acc += hist[v]; if (acc >= loTarget) { loCut = v; break; } }
                    acc = 0;
                    for (int v = 0; v < 256; v++)
                    { acc += hist[v]; if (acc >= hiTarget) { hiCut = v; break; } }
                    if (hiCut <= loCut) { loCut = 0; hiCut = 255; }
                }
                for (int y = 0; y < height; y++)
                {
                    int row = y * stride;
                    for (int x = 0; x < width; x++)
                    {
                        int i = row + x * 4;
                        int gray = (bytes[i] * 29 + bytes[i + 1] * 150
                            + bytes[i + 2] * 77) >> 8;
                        if (invert) gray = 255 - gray;
                        if (museProfile && hiCut > loCut)
                        {
                            gray = (gray - loCut) * 255 / (hiCut - loCut);
                            if (gray < 0) gray = 0;
                            if (gray > 255) gray = 255;
                        }
                        bytes[i] = (byte)gray;
                        bytes[i + 1] = (byte)gray;
                        bytes[i + 2] = (byte)gray;
                        bytes[i + 3] = 255;
                    }
                }
                Marshal.Copy(bytes, 0, data.Scan0, bytes.Length);
            }
            finally
            {
                prepared.UnlockBits(data);
            }
            return prepared;
        }

        // Bitmap（Format32bppArgb，記憶體序 BGRA）轉緊密 BGRA 位元組。
        private static byte[] BitmapToBgraBytes(Bitmap bitmap)
        {
            System.Drawing.Imaging.BitmapData data = bitmap.LockBits(
                new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                System.Drawing.Imaging.ImageLockMode.ReadOnly,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            try
            {
                int stride = Math.Abs(data.Stride);
                int rowBytes = bitmap.Width * 4;
                byte[] pixels = new byte[rowBytes * bitmap.Height];
                for (int y = 0; y < bitmap.Height; y++)
                {
                    Marshal.Copy(new IntPtr(data.Scan0.ToInt64()
                        + (long)y * stride), pixels, y * rowBytes, rowBytes);
                }
                return pixels;
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
        }

        internal static void SelectionLog(string msg)
        {
            AppLog.WriteRaw(msg);
        }

        // 框選失敗提示（10 秒節流）：不再默默無反應，狀態列說明原因。
        private void NotifySelectionFailure(string message)
        {
            if ((DateTime.UtcNow - lastSelectionFailNoticeUtc).TotalSeconds < 10)
                return;
            lastSelectionFailNoticeUtc = DateTime.UtcNow;
            SetStatus(message, true);
        }

        // ---------- UIA 備援（v3.6.52 強化） ----------
        // 借鑑 franklai-rise/InstantTranslate（MIT License，
        // Copyright (c) 2026 Frank Lai）Edge UIA 取詞作法概念，
        // 自行實作、未複製其程式碼：選區節點多路徑搜尋、Edge PDF
        // 可見文件優先、無障礙啟用恢復限頻、逾時取消底層 COM
        // 讀取、實體讀取名額上限。五策略順序與 log 格式不變。
        private const int UiaMaxAncestorDepth = 32;
        private const int UiaMaxDocumentNodes = 256;
        private const int UiaMaxTextLength = 20000;
        private const int UiaAttemptTimeoutMs = 800;
        private const int UiaMaxConcurrentReads = 2;
        private static readonly Semaphore UiaReadSlots =
            new Semaphore(UiaMaxConcurrentReads, UiaMaxConcurrentReads);
        private static readonly object UiaGateLock = new object();
        private static readonly System.Collections.Generic.HashSet<uint>
            UiaActiveTargetPids = new System.Collections.Generic.HashSet<uint>();
        // Edge 啟用限頻：key=pid|hwnd，value=上次啟用 TickCount
        private static readonly Dictionary<string, int> EdgeActivationGate =
            new Dictionary<string, int>();
        private static readonly object EdgeActivationLock = new object();
        // 深搜退避：key=hwnd，value=上次深搜空結果 TickCount
        private static readonly Dictionary<long, int> UiaDeepEmptyGate =
            new Dictionary<long, int>();

        [DllImport("ole32.dll")]
        private static extern int CoInitializeEx(IntPtr reserved, uint coInit);
        [DllImport("ole32.dll")]
        private static extern void CoUninitialize();
        [DllImport("ole32.dll")]
        private static extern int CoEnableCallCancellation(IntPtr reserved);
        [DllImport("ole32.dll")]
        private static extern int CoDisableCallCancellation(IntPtr reserved);
        [DllImport("ole32.dll")]
        private static extern int CoCancelCall(uint threadId, uint timeoutSeconds);
        [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW",
            SetLastError = true)]
        private static extern bool SystemParametersInfoGetScreenReader(
            uint uiAction, uint uiParam, ref int pvParam, uint fWinIni);
        [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW",
            SetLastError = true)]
        private static extern bool SystemParametersInfoSetScreenReader(
            uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);

        // UIA 嘗試包裝（逾時取消底層讀取）：專屬背景執行緒跑實體
        // 讀取，呼叫端最多等 UiaAttemptTimeoutMs；逾時以
        // CoCancelCall 取消該執行緒的 COM 呼叫並立即回傳（diag
        // 記 uia-timeout），後續原生/WM_COPY/OCR 不被卡住。
        // 名額（同時最多 2、同目標程序單飛）由實體執行緒結束時
        // 才釋放，逾時不釋放，避免壞 provider 累積執行緒。
        private static string TryGetSelectedTextViaUia(Point downPoint,
            Point upPoint, IntPtr rootHwnd, bool deepSearch, out string diag)
        {
            uint targetPid = ProcessIdOf(rootHwnd);
            lock (UiaGateLock)
            {
                if (targetPid != 0 && UiaActiveTargetPids.Contains(targetPid))
                { diag = "uia-busy same-target "; return null; }
            }
            if (!UiaReadSlots.WaitOne(0))
            { diag = "uia-busy slots-full "; return null; }
            lock (UiaGateLock)
            {
                if (targetPid != 0) UiaActiveTargetPids.Add(targetPid);
            }
            string result = null;
            string innerDiag = "";
            uint workerThreadId = 0;
            ManualResetEventSlim done = new ManualResetEventSlim(false);
            Thread worker = new Thread((ThreadStart)delegate
            {
                bool comInit = false;
                bool cancelEnabled = false;
                try
                {
                    workerThreadId = GetCurrentThreadId();
                    comInit = CoInitializeEx(IntPtr.Zero, 0x0) >= 0; // MTA
                    if (comInit)
                        cancelEnabled =
                            CoEnableCallCancellation(IntPtr.Zero) >= 0;
                    result = TryGetSelectedTextViaUiaCore(downPoint, upPoint,
                        rootHwnd, deepSearch, out innerDiag);
                }
                catch (Exception ex)
                { innerDiag = "uia-worker-ex=" + ex.GetType().Name + " "; }
                finally
                {
                    if (cancelEnabled)
                    { try { CoDisableCallCancellation(IntPtr.Zero); } catch { } }
                    if (comInit)
                    { try { CoUninitialize(); } catch { } }
                    lock (UiaGateLock)
                    {
                        if (targetPid != 0)
                            UiaActiveTargetPids.Remove(targetPid);
                    }
                    try { UiaReadSlots.Release(); } catch { }
                    done.Set();
                }
            });
            worker.IsBackground = true;
            worker.Name = "AI-translator.UIAutomationRead";
            try { worker.Start(); }
            catch (Exception ex)
            {
                lock (UiaGateLock)
                {
                    if (targetPid != 0) UiaActiveTargetPids.Remove(targetPid);
                }
                try { UiaReadSlots.Release(); } catch { }
                diag = "uia-start-ex=" + ex.GetType().Name + " ";
                return null;
            }
            if (done.Wait(UiaAttemptTimeoutMs))
            {
                diag = innerDiag;
                return result;
            }
            // 逾時：取消底層 COM 呼叫，不等實體讀取結束。
            if (workerThreadId != 0)
            { try { CoCancelCall(workerThreadId, 0); } catch { } }
            diag = "uia-timeout ms=" + UiaAttemptTimeoutMs + " ";
            return null;
        }

        // Edge 無障礙啟用恢復：Edge 未偵測到輔助科技時 renderer
        // 無障礙樹休眠，UIA 常 len=0。短脈衝 SPI_SETSCREENREADER
        // （100ms）喚醒後還原原狀態；原本已開啟（真螢幕閱讀器
        // 使用中）則不動。按視窗限頻：一般啟用 15 秒內不重複，
        // 失敗後恢復（refresh）冷卻 250ms，最多追蹤 64 視窗。
        // 只對 msedge 執行。回傳 true=本次有送脈衝，呼叫端應以
        // 全新節點重讀（捲動/縮放後舊節點可能已失效）。
        private static bool TryActivateEdgeAccessibility(IntPtr rootHwnd,
            bool refresh, ref string diag)
        {
            try
            {
                if (rootHwnd == IntPtr.Zero) return false;
                if (!string.Equals(ProcessNameOf(rootHwnd), "msedge",
                        StringComparison.OrdinalIgnoreCase))
                    return false;
                if (!Monitor.TryEnter(EdgeActivationLock))
                { diag += "edge-activate-busy "; return false; }
                try
                {
                    uint pid = ProcessIdOf(rootHwnd);
                    string key = pid + "|" + rootHwnd.ToInt64();
                    int now = Environment.TickCount;
                    int cooldown = refresh ? 250 : 15000;
                    int last;
                    if (EdgeActivationGate.TryGetValue(key, out last)
                        && now - last >= 0 && now - last < cooldown)
                    { diag += "edge-activate-throttled "; return false; }
                    const uint SPI_GETSCREENREADER = 0x0046;
                    const uint SPI_SETSCREENREADER = 0x0047;
                    const uint SPIF_SENDCHANGE = 0x0002;
                    int original = 0;
                    if (!SystemParametersInfoGetScreenReader(
                            SPI_GETSCREENREADER, 0, ref original, 0))
                    { diag += "edge-activate-get-failed "; return false; }
                    if (original != 0)
                    { diag += "edge-activate-sr-already-on "; return false; }
                    if (EdgeActivationGate.Count >= 64
                        && !EdgeActivationGate.ContainsKey(key))
                    {
                        string oldestKey = null; int oldest = int.MaxValue;
                        foreach (KeyValuePair<string, int> kv
                            in EdgeActivationGate)
                            if (kv.Value < oldest)
                            { oldest = kv.Value; oldestKey = kv.Key; }
                        if (oldestKey != null)
                            EdgeActivationGate.Remove(oldestKey);
                    }
                    EdgeActivationGate[key] = now;
                    if (!SystemParametersInfoSetScreenReader(
                            SPI_SETSCREENREADER, 1, IntPtr.Zero,
                            SPIF_SENDCHANGE))
                    { diag += "edge-activate-set-failed "; return false; }
                    try { Thread.Sleep(100); }
                    finally
                    {
                        SystemParametersInfoSetScreenReader(
                            SPI_SETSCREENREADER, 0, IntPtr.Zero,
                            SPIF_SENDCHANGE);
                    }
                    diag += refresh ? "edge-activate-refresh "
                                    : "edge-activate ";
                    return true;
                }
                finally { Monitor.Exit(EdgeActivationLock); }
            }
            catch (Exception ex)
            { diag += "edge-activate-ex=" + ex.GetType().Name + " "; return false; }
        }

        // UIA 多路徑讀取本體：焦點（先驗證歸屬）/放開點/按下點
        // 元素與祖先（深度 32）；deepSearch 時再做可見文件優先
        // 有界搜尋。Edge 讀不到時啟用恢復後以全新節點重讀一次。
        private static string TryGetSelectedTextViaUiaCore(Point downPoint,
            Point upPoint, IntPtr rootHwnd, bool deepSearch, out string diag)
        {
            diag = "";
            TryActivateEdgeAccessibility(rootHwnd, false, ref diag);
            string t = TryGetSelectedTextViaUiaOnce(downPoint, upPoint,
                rootHwnd, deepSearch, ref diag);
            if (!string.IsNullOrWhiteSpace(t)) return t;
            // 失敗恢復：限頻脈衝喚醒後不重用任何舊節點/範圍重讀。
            if (TryActivateEdgeAccessibility(rootHwnd, true, ref diag))
            {
                t = TryGetSelectedTextViaUiaOnce(downPoint, upPoint,
                    rootHwnd, deepSearch, ref diag);
                if (!string.IsNullOrWhiteSpace(t)) return t;
            }
            if (diag.Length == 0) diag = "no-selection";
            return null;
        }

        private static string TryGetSelectedTextViaUiaOnce(Point downPoint,
            Point upPoint, IntPtr rootHwnd, bool deepSearch, ref string diag)
        {
            var tried = new System.Collections.Generic.HashSet<int>();
            string t;
            // 焦點元素：驗證屬框選視窗才讀（同 PID，或根視窗相同
            // ——PDF renderer 可能不同 PID；無具體根視窗證據且同
            // PID 時接受，Chromium 焦點節點常無 NativeWindowHandle）。
            try
            {
                AutomationElement focused = AutomationElement.FocusedElement;
                if (focused != null && IsFocusedInTargetWindow(focused,
                        rootHwnd, ref diag))
                {
                    t = SelectedTextOfAncestors(focused, tried, ref diag);
                    if (!string.IsNullOrWhiteSpace(t)) return t;
                }
            }
            catch (Exception ex)
            { diag += "focusEx=" + ex.GetType().Name + " "; }
            foreach (Point pt in new Point[] { upPoint, downPoint })
            {
                try
                {
                    var el = AutomationElement.FromPoint(
                        new System.Windows.Point(pt.X, pt.Y));
                    t = SelectedTextOfAncestors(el, tried, ref diag);
                    if (!string.IsNullOrWhiteSpace(t)) return t;
                }
                catch (Exception ex)
                { diag += "fromPointEx=" + ex.GetType().Name + " "; }
            }
            if (!deepSearch)
            { diag += "fast-path "; return null; }
            // 深搜退避：同視窗 1 秒內深搜空結果不重複遍歷。
            long gateKey = rootHwnd.ToInt64();
            lock (UiaGateLock)
            {
                int lastEmpty;
                if (gateKey != 0 && UiaDeepEmptyGate.TryGetValue(
                        gateKey, out lastEmpty)
                    && Environment.TickCount - lastEmpty >= 0
                    && Environment.TickCount - lastEmpty < 1000)
                { diag += "deep-throttled "; return null; }
            }
            t = TryGetSelectedTextFromVisibleDocuments(downPoint, upPoint,
                rootHwnd, tried, ref diag);
            if (!string.IsNullOrWhiteSpace(t)) return t;
            lock (UiaGateLock)
            {
                if (UiaDeepEmptyGate.Count >= 64
                    && !UiaDeepEmptyGate.ContainsKey(gateKey))
                    UiaDeepEmptyGate.Clear();
                if (gateKey != 0)
                    UiaDeepEmptyGate[gateKey] = Environment.TickCount;
            }
            return null;
        }

        private static bool IsFocusedInTargetWindow(
            AutomationElement focused, IntPtr rootHwnd, ref string diag)
        {
            try
            {
                uint rootPid = ProcessIdOf(rootHwnd);
                int focusedPid = 0;
                try { focusedPid = focused.Current.ProcessId; } catch { }
                IntPtr focusedRoot = RootOwnerOfElement(focused);
                IntPtr expectedRoot = rootHwnd == IntPtr.Zero
                    ? IntPtr.Zero : GetAncestor(rootHwnd, GA_ROOTOWNER);
                if (expectedRoot == IntPtr.Zero) expectedRoot = rootHwnd;
                if (expectedRoot != IntPtr.Zero
                    && focusedRoot == expectedRoot)
                    return true;
                if (rootPid != 0 && focusedPid == (int)rootPid)
                {
                    // 同程序但具體根視窗證明屬另一頂層視窗則拒絕。
                    if (expectedRoot != IntPtr.Zero
                        && focusedRoot != IntPtr.Zero
                        && focusedRoot != expectedRoot)
                    { diag += "focusSkip=other-window "; return false; }
                    return true;
                }
                diag += "focusSkip=pid-mismatch ";
                return false;
            }
            catch (Exception ex)
            { diag += "focusCheckEx=" + ex.GetType().Name + " "; return false; }
        }

        private static IntPtr RootOwnerOfElement(AutomationElement element)
        {
            AutomationElement el = element;
            for (int depth = 0; el != null
                    && depth < UiaMaxAncestorDepth; depth++)
            {
                try
                {
                    IntPtr hwnd = new IntPtr(el.Current.NativeWindowHandle);
                    if (hwnd != IntPtr.Zero)
                    {
                        IntPtr owner = GetAncestor(hwnd, GA_ROOTOWNER);
                        return owner != IntPtr.Zero ? owner
                            : GetAncestor(hwnd, GA_ROOT);
                    }
                    el = TreeWalker.RawViewWalker.GetParent(el);
                }
                catch { return IntPtr.Zero; }
            }
            return IntPtr.Zero;
        }

        // 可見文件優先搜尋（Edge PDF）：IsOffscreen=false
        // TreeWalker 在 provider 端先濾掉離屏頁，CacheRequest 只
        // 快取幾何/型別/密碼/離屏旗標（不快取名稱與內文）；
        // 有界遍歷上限 256 節點，候選依「含框選點 > 可見 >
        // 離屏但含點」排序後逐一讀選取，失效節點跳過不中斷。
        private static string TryGetSelectedTextFromVisibleDocuments(
            Point downPoint, Point upPoint, IntPtr rootHwnd,
            System.Collections.Generic.HashSet<int> tried, ref string diag)
        {
            try
            {
                AutomationElement root = rootHwnd != IntPtr.Zero
                    ? AutomationElement.FromHandle(rootHwnd) : null;
                if (root == null) { diag += "root=null "; return null; }
                string t = SelectedTextOfAncestors(root, tried, ref diag);
                if (!string.IsNullOrWhiteSpace(t)) return t;
                Point mid = new Point((downPoint.X + upPoint.X) / 2,
                    (downPoint.Y + upPoint.Y) / 2);
                TreeWalker visibleWalker = new TreeWalker(
                    new PropertyCondition(
                        AutomationElement.IsOffscreenProperty, false));
                CacheRequest cache = new CacheRequest();
                cache.TreeScope = TreeScope.Element;
                cache.Add(AutomationElement.ControlTypeProperty);
                cache.Add(AutomationElement.IsOffscreenProperty);
                cache.Add(AutomationElement.BoundingRectangleProperty);
                cache.Add(AutomationElement.IsPasswordProperty);
                cache.Add(AutomationElement.IsTextPatternAvailableProperty);
                // 候選：rank 0=含框選點，1=可見，2=離屏但含點
                List<KeyValuePair<int, AutomationElement>> candidates =
                    new List<KeyValuePair<int, AutomationElement>>();
                Queue<KeyValuePair<AutomationElement, int>> pending =
                    new Queue<KeyValuePair<AutomationElement, int>>();
                pending.Enqueue(new KeyValuePair<AutomationElement, int>(
                    root, 0));
                int examined = 0;
                while (pending.Count > 0
                    && examined < UiaMaxDocumentNodes)
                {
                    KeyValuePair<AutomationElement, int> item =
                        pending.Dequeue();
                    AutomationElement el = item.Key;
                    int depth = item.Value;
                    if (depth >= UiaMaxAncestorDepth) continue;
                    examined++;
                    bool isDocument = false, isOffscreen = false;
                    bool hasTextPattern = false, isPassword = false;
                    System.Windows.Rect rect = System.Windows.Rect.Empty;
                    try
                    {
                        AutomationElement.AutomationElementInformation info =
                            object.ReferenceEquals(el, root)
                                ? el.Current : el.Cached;
                        isDocument = info.ControlType
                            == ControlType.Document;
                        isOffscreen = info.IsOffscreen;
                        isPassword = info.IsPassword;
                        rect = info.BoundingRectangle;
                        object tp = object.ReferenceEquals(el, root)
                            ? el.GetCurrentPropertyValue(
                                AutomationElement.IsTextPatternAvailableProperty)
                            : el.GetCachedPropertyValue(
                                AutomationElement.IsTextPatternAvailableProperty);
                        hasTextPattern = tp is bool && (bool)tp;
                    }
                    catch { continue; } // 失效節點跳過，不中斷搜尋
                    if (isPassword) continue;
                    bool containsPoint =
                        (!rect.IsEmpty && rect.Contains(mid.X, mid.Y))
                        || (!rect.IsEmpty && rect.Contains(upPoint.X, upPoint.Y))
                        || (!rect.IsEmpty && rect.Contains(downPoint.X, downPoint.Y));
                    if ((isDocument || hasTextPattern)
                        && (!isOffscreen || containsPoint)
                        && !object.ReferenceEquals(el, root))
                    {
                        int rank = containsPoint ? 0
                            : (isOffscreen ? 2 : 1);
                        candidates.Add(
                            new KeyValuePair<int, AutomationElement>(
                                rank, el));
                    }
                    if (isOffscreen && !containsPoint) continue;
                    // 展開可見子節點（provider 端已濾離屏）
                    try
                    {
                        AutomationElement child =
                            visibleWalker.GetFirstChild(el, cache);
                        while (child != null
                            && examined + pending.Count
                                < UiaMaxDocumentNodes)
                        {
                            pending.Enqueue(
                                new KeyValuePair<AutomationElement, int>(
                                    child, depth + 1));
                            try
                            {
                                child = visibleWalker.GetNextSibling(
                                    child, cache);
                            }
                            catch { break; }
                        }
                    }
                    catch { /* 子樹失效，繼續其他分支 */ }
                }
                diag += "visibleDocNodes=" + examined
                    + " textPatternElems=" + candidates.Count + " ";
                candidates.Sort(delegate(
                    KeyValuePair<int, AutomationElement> a,
                    KeyValuePair<int, AutomationElement> b)
                { return a.Key.CompareTo(b.Key); });
                foreach (KeyValuePair<int, AutomationElement> cand
                    in candidates)
                {
                    int key = 0;
                    try { key = cand.Value.GetHashCode(); } catch { }
                    if (key != 0 && !tried.Add(key)) continue;
                    t = SelectedTextOf(cand.Value, ref diag);
                    if (!string.IsNullOrWhiteSpace(t)) return t;
                }
            }
            catch (Exception ex)
            { diag += "rootSearchEx=" + ex.GetType().Name + " "; }
            return null;
        }

        private static string SelectedTextOfAncestors(
            AutomationElement element,
            System.Collections.Generic.HashSet<int> tried, ref string diag)
        {
            foreach (TreeWalker walker in new TreeWalker[] {
                TreeWalker.ControlViewWalker, TreeWalker.RawViewWalker })
            {
                AutomationElement el = element;
                for (int depth = 0; el != null
                        && depth < UiaMaxAncestorDepth; depth++)
                {
                    int key = 0;
                    try { key = el.GetHashCode(); } catch { }
                    if (key == 0 || tried.Add(key))
                    {
                        string t = SelectedTextOf(el, ref diag);
                        if (!string.IsNullOrWhiteSpace(t)) return t;
                    }
                    try { el = walker.GetParent(el); }
                    catch { break; } // 失效節點：換另一 walker 路徑
                }
            }
            return null;
        }

        private static string SelectedTextOf(AutomationElement element,
            ref string diag)
        {
            if (element == null) return null;
            try
            {
                try
                {
                    if (element.Current.IsPassword) return null;
                }
                catch { /* 屬性讀不到不阻擋選取讀取 */ }
                object patternObject;
                if (!element.TryGetCurrentPattern(TextPattern.Pattern,
                        out patternObject))
                    return null;
                TextPattern textPattern = patternObject as TextPattern;
                if (textPattern == null) return null;
                TextPatternRange[] ranges = textPattern.GetSelection();
                if (ranges == null || ranges.Length == 0) return null;
                StringBuilder builder = new StringBuilder();
                foreach (TextPatternRange range in ranges)
                {
                    int remaining = UiaMaxTextLength - builder.Length;
                    if (remaining <= 0) break;
                    string part = range.GetText(remaining);
                    if (!string.IsNullOrEmpty(part))
                    {
                        if (builder.Length > 0) builder.Append("\n");
                        builder.Append(part);
                    }
                }
                if (builder.Length > 0
                    && string.IsNullOrWhiteSpace(builder.ToString()))
                    return null;
                return builder.Length > 0 ? builder.ToString() : null;
            }
            catch (Exception ex)
            { diag += "selEx=" + ex.GetType().Name + " "; return null; }
        }

        private Font UiFont(float size, bool bold)
        {
            return FormatUtil.UiFont(size, bold);
        }

        private Label MakeLabel(Control parent, string text, int x, int y, int width, int height, bool bold)
        {
            Label label = new Label();
            label.AutoSize = false; // 固定寬度自動換行，不被遮蔽/截斷
            label.UseMnemonic = false;
            label.TextAlign = ContentAlignment.TopLeft;
            label.Text = text;
            label.Location = new Point(x, y);
            label.Font = UiFont(11f, bold);
            label.Size = new Size(width, Math.Max(height, MeasureWrapHeight(text, label.Font, width)));
            parent.Controls.Add(label);
            return label;
        }

        // 說明文字 Label：依容器寬度自動斷行，高度以實際排版量測，
        // 說明文字依寬度自動換行並量測高度，不遮蔽、不截斷。
        private Label MakeWrapLabel(Control parent, string text, int x, int y, int width,
            float fontSize, bool bold, Color color)
        {
            Label label = new Label();
            label.AutoSize = false;
            label.UseMnemonic = false;
            label.TextAlign = ContentAlignment.TopLeft;
            label.Text = text;
            label.Location = new Point(x, y);
            label.Font = UiFont(fontSize, bold);
            label.ForeColor = color;
            label.Size = new Size(width, MeasureWrapHeight(text, label.Font, width));
            parent.Controls.Add(label);
            return label;
        }

        private static int MeasureWrapHeight(string text, Font font, int width)
        {
            if (string.IsNullOrEmpty(text)) return font.Height + 2;
            Size measured = TextRenderer.MeasureText(text, font,
                new Size(Math.Max(40, width), int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            return measured.Height + 2;
        }

        private Button MakeButton(Control parent, string text, int x, int y, int width)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(width, 34);
            button.Font = UiFont(11f, false);
            parent.Controls.Add(button);
            return button;
        }

        // 程式圖示：Muse 小圖示已嵌入 exe（win32icon），視窗與系統匣都取 exe 圖示
        private static Icon AppIcon()
        {
            try
            {
                Icon icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (icon != null) return icon;
            }
            catch { }
            return SystemIcons.Application;
        }


        // v3.5.1 版面修正：高 DPI／字型放大時，固定座標與固定行高會讓標籤
        // 被截斷、控制項互相重疊。主畫面與設定區改用 TableLayoutPanel 相對佈局，
        // 每列 AutoSize 依實際字型高度長高；設定區另提供上下滾軸（AutoScroll）。
        private Label MakeLayoutLabel(string text, float fontSize, bool bold, Color color, int maxWidth)
        {
            Label label = new Label();
            label.AutoSize = true;
            label.UseMnemonic = false;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Text = text;
            label.Font = UiFont(fontSize, bold);
            label.ForeColor = color;
            label.MaximumSize = new Size(maxWidth, 0); // 超過寬度自動換行，高度隨內容長高
            label.Dock = DockStyle.Fill;
            label.Margin = new Padding(4, 4, 4, 4);
            return label;
        }

        private Label MakeSectionLabel(string text)
        {
            Label label = MakeLayoutLabel(text, 12f, true, Color.Black, 560);
            label.Margin = new Padding(4, 12, 4, 2);
            return label;
        }

        private Button MakeLayoutButton(string text)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = UiFont(10.5f, false);
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(4, 4, 4, 4);
            button.MinimumSize = new Size(0, 40);
            return button;
        }

        private CheckBox MakeLayoutCheckBox(string text)
        {
            CheckBox checkBox = new CheckBox();
            checkBox.Text = text;
            checkBox.Font = UiFont(10.5f, false);
            checkBox.AutoSize = false;
            checkBox.Dock = DockStyle.Fill;
            checkBox.Margin = new Padding(4, 2, 4, 2);
            checkBox.MinimumSize = new Size(0, 34);
            return checkBox;
        }

        private TextBox MakeLayoutTextBox(bool password)
        {
            TextBox textBox = new TextBox();
            textBox.Font = UiFont(10.5f, false);
            textBox.Dock = DockStyle.Fill;
            textBox.Margin = new Padding(4, 4, 4, 4);
            textBox.MinimumSize = new Size(0, 34);
            if (password) textBox.UseSystemPasswordChar = true;
            return textBox;
        }

        private static void AddLayoutRow(TableLayoutPanel layout, int row, Control left, Control right)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            if (left != null) layout.Controls.Add(left, 0, row);
            if (right != null) layout.Controls.Add(right, 1, row);
        }

        private static void AddLayoutFullRow(TableLayoutPanel layout, int row, Control control)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(control, 0, row);
            layout.SetColumnSpan(control, 2);
        }

        private TableLayoutPanel settingsLayout;
        private int settingsRow;

        private void AddSettingsFull(Control control)
        {
            AddLayoutFullRow(settingsLayout, settingsRow, control);
            settingsRow++;
        }

        // 設定列標籤維持原本位置（靠左，v3.6.22 修正）：不靠右貼冒號；
        // 下拉放寬並左移（標籤欄縮窄），下拉右邊一律對齊設定區右緣。
        private Label MakeSettingsRowLabel(string labelText)
        {
            Label label = MakeLayoutLabel(labelText, 10.5f, false, Color.Black, 162);
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Margin = new Padding(4, 4, 4, 4);
            return label;
        }

        private void AddSettingsRow(string labelText, Control control)
        {
            if (control is ComboBox)
            {
                // 下拉放寬填滿右欄、右邊一律對齊設定區右緣（右邊距統一 4）。
                control.Dock = DockStyle.Fill;
                control.Margin = new Padding(4, 4, 4, 4);
            }
            AddLayoutRow(settingsLayout, settingsRow,
                MakeSettingsRowLabel(labelText), control);
            settingsRow++;
        }

        private Label AddSettingsRowLabeled(string labelText, Control control)
        {
            if (control is ComboBox)
            {
                // 下拉放寬填滿右欄、右邊一律對齊設定區右緣（右邊距統一 4）。
                control.Dock = DockStyle.Fill;
                control.Margin = new Padding(4, 4, 4, 4);
            }
            Label label = MakeSettingsRowLabel(labelText);
            AddLayoutRow(settingsLayout, settingsRow, label, control);
            settingsRow++;
            return label;
        }

        private void RefreshSettingsLayout()
        {
            if (settingsLayout != null) settingsLayout.PerformLayout();
            if (tabSettings != null) tabSettings.PerformLayout();
        }

        private void BuildUi()
        {
            Text = AppInfo.TitleText; // 主畫面抬頭顯示程式版本
            Icon = AppIcon();
            ShowIcon = true;
            // 固定視窗大小：不可拖邊框縮放、不可最大化。
            // 版面以 TableLayoutPanel 相對佈局，列高依實際字型自動調整，
            // 高 DPI／字型放大時不重疊、不截斷；設定區內容超出時上下捲動。
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = true;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(660, 900);
            StartPosition = FormStartPosition.Manual;
            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            Location = new Point(Math.Max(screen.Left, screen.Right - 680), Math.Max(screen.Top, 20));
            TopMost = settings.TopMost;
            Font = UiFont(11f, false);
            KeyPreview = true; // 錄製監控開關快速鍵時攔截按鍵
            KeyDown += OnFormKeyDownRecordHotkey; // v3.6.25 修復：先前未掛事件，錄製按鍵無人接收

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 2;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(root);

            tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            tabs.Margin = new Padding(8, 8, 8, 4);
            tabs.Font = UiFont(12f, false);
            root.Controls.Add(tabs, 0, 0);

            tabMain = new TabPage("主畫面");
            tabSettings = new TabPage("設定");
            tabs.TabPages.Add(tabMain);
            tabs.TabPages.Add(tabSettings);
            tabs.SelectedIndexChanged += delegate
            {
                if (tabs.SelectedTab == tabSettings) PopulateVoiceDropdowns(false);
                else CloseHintForMainTab(); // 顯示主畫面：Hint 直接關閉
            };

            BuildMainTab();
            BuildSettingsTab();

            // 狀態列：整行寬自動換行，高度依訊息長度自動長高，不截斷。
            lblStatus = MakeLayoutLabel("就緒。", 10f, false, Color.DarkSlateGray, 636);
            lblStatus.TextAlign = ContentAlignment.TopLeft;
            lblStatus.Margin = new Padding(8, 4, 8, 8);
            lblStatus.MinimumSize = new Size(0, 44);
            root.Controls.Add(lblStatus, 0, 1);
        }

        private void BuildMainTab()
        {
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210f));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            layout.Padding = new Padding(8, 4, 8, 8);
            tabMain.Controls.Add(layout);
            int row = 0;

            chkMonitor = MakeLayoutCheckBox("監控剪貼簿（複製純文字即自動翻譯）");
            chkMonitor.Font = UiFont(11f, true);
            chkMonitor.CheckedChanged += delegate
            {
                if (loadingUi) return;
                SetMonitorEnabled(chkMonitor.Checked, true);
            };
            AddLayoutFullRow(layout, row++, chkMonitor);

            lblMonitorHint = MakeLayoutLabel("", 10f, false, Color.DarkOrange, 600);
            lblMonitorHint.TextAlign = ContentAlignment.TopLeft;
            AddLayoutFullRow(layout, row++, lblMonitorHint);

            // 原文標題 + 喇叭（點選朗讀原文區目前內容，依內容自動判斷語言）。
            FlowLayoutPanel originalHeader = new FlowLayoutPanel();
            originalHeader.AutoSize = true;
            originalHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            originalHeader.Dock = DockStyle.Fill;
            originalHeader.Margin = new Padding(0);
            originalHeader.WrapContents = false;
            Label originalLabel = MakeLayoutLabel("原文", 11f, true, Color.Black, 120);
            originalLabel.Dock = DockStyle.None;
            originalHeader.Controls.Add(originalLabel);
            btnOriginalSpeaker = new SpeakerButton();
            btnOriginalSpeaker.Size = new Size(30, 30);
            btnOriginalSpeaker.Margin = new Padding(4, 2, 4, 2);
            btnOriginalSpeaker.BackColor = Color.FromArgb(255, 243, 205);
            btnOriginalSpeaker.AccessibleName = "朗讀原文";
            mainToolTip.SetToolTip(btnOriginalSpeaker, "朗讀原文");
            btnOriginalSpeaker.Click += delegate
            {
                string original = txtOriginal.Text ?? "";
                speech.Speak(new TextSegment("原文", original,
                    FormatUtil.DetectSpeechLanguage(original)));
            };
            originalHeader.Controls.Add(btnOriginalSpeaker);
            AddLayoutFullRow(layout, row++, originalHeader);

            txtOriginal = new TextBox();
            txtOriginal.Multiline = true;
            txtOriginal.ScrollBars = ScrollBars.Vertical;
            txtOriginal.WordWrap = true;
            txtOriginal.Font = UiFont(FormatUtil.MainBodyFontSize, false); // 原文區內文 9pt
            txtOriginal.Dock = DockStyle.Fill;
            txtOriginal.Margin = new Padding(4, 4, 4, 4);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96f));
            layout.Controls.Add(txtOriginal, 0, row);
            layout.SetColumnSpan(txtOriginal, 2);
            row++;

            TableLayoutPanel buttons = new TableLayoutPanel();
            buttons.ColumnCount = 3;
            buttons.AutoSize = true;
            buttons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buttons.Dock = DockStyle.Fill;
            buttons.Margin = new Padding(0);
            for (int i = 0; i < 3; i++)
                buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            buttons.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Button btnClipboard = MakeLayoutButton("翻譯剪貼簿內容");
            btnClipboard.Click += delegate { TranslateClipboardManually(); };
            buttons.Controls.Add(btnClipboard, 0, 0);
            Button btnOriginal = MakeLayoutButton("翻譯原文區內容");
            btnOriginal.Click += delegate { StartTranslate(txtOriginal.Text, false, true); };
            buttons.Controls.Add(btnOriginal, 1, 0);
            btnCopyResult = MakeLayoutButton("複製譯文");
            btnCopyResult.Enabled = false;
            btnCopyResult.Click += delegate
            {
                if (string.IsNullOrWhiteSpace(lastCopyText))
                {
                    SetStatus("目前沒有譯文可複製。", true);
                    return;
                }
                if (CopyToClipboardSuppressed(lastCopyText))
                    SetStatus("譯文已複製到剪貼簿（不會觸發再次翻譯），可貼回原程式。", false);
            };
            buttons.Controls.Add(btnCopyResult, 2, 0);
            AddLayoutFullRow(layout, row++, buttons);

            AddLayoutFullRow(layout, row++,
                MakeLayoutLabel("翻譯（每個【標題】旁喇叭可點選朗讀該段）", 11f, true, Color.Black, 600));

            rtbTranslation = new RichTextBox();
            // 下方獨立「二次翻譯」區已刪除（與翻譯區內【二次翻譯】段重複）。
            rtbTranslation.ReadOnly = true;
            rtbTranslation.WordWrap = true;
            rtbTranslation.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbTranslation.Font = UiFont(FormatUtil.MainBodyFontSize, false); // 翻譯區內文 9pt
            rtbTranslation.Dock = DockStyle.Fill;
            rtbTranslation.Margin = new Padding(4, 4, 4, 4);
            rtbTranslation.VScroll += delegate { PositionMainSpeakerButtons(); };
            rtbTranslation.Resize += delegate { PositionMainSpeakerButtons(); };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            layout.Controls.Add(rtbTranslation, 0, row);
            layout.SetColumnSpan(rtbTranslation, 2);
            row++;

            // 主畫面說明：整行寬自動換行，高度依字型自動調整，不遮蔽不截斷
            // （原文/翻譯內容區本身的長文捲動不在此限）。
            Label usage = MakeLayoutLabel(
                "用法：複製純文字（或框選文字放開滑鼠直接翻譯，設定區可關）即自動翻譯，譯文 Hint 出現在滑鼠旁；按 Esc 關閉 Hint 並把譯文放入剪貼簿（不會再次翻譯），貼回原程式即可。敏感內容前請先取消上方監控。",
                10f, false, Color.DarkSlateGray, 600);
            usage.TextAlign = ContentAlignment.TopLeft;
            AddLayoutFullRow(layout, row++, usage);
        }

        // 設定區：上下滾軸（AutoScroll 垂直捲動）+ TableLayoutPanel 相對佈局。
        // 標籤欄固定寬、控制項欄填滿剩餘寬度，每列高度依實際字型自動調整，
        // 說明文字整行寬自動換行；高 DPI／字型放大時不重疊、不截斷，
        // 內容超出頁簽高度時以右側上下滾軸捲動查看（v3.5.1 取代先前不捲動排版）。
        private void BuildSettingsTab()
        {
            tabSettings.AutoScroll = true;
            tabSettings.HorizontalScroll.Enabled = false;
            tabSettings.HorizontalScroll.Visible = false;

            settingsLayout = new TableLayoutPanel();
            settingsLayout.Dock = DockStyle.Top;
            settingsLayout.AutoSize = true;
            settingsLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            settingsLayout.ColumnCount = 2;
            // 標籤欄縮窄（210->170）：Label 靠左原位不動，下拉左移放寬，
            // 右欄填滿剩餘寬度，下拉右邊一律對齊設定區右緣（v3.6.22）。
            settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170f));
            settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            settingsLayout.Padding = new Padding(8, 4, 8, 16);
            settingsLayout.Margin = new Padding(0);
            tabSettings.Controls.Add(settingsLayout);
            settingsRow = 0;

            AddSettingsFull(MakeSectionLabel("一般"));

            chkAutoStart = MakeLayoutCheckBox("隨 Windows 開機自動啟用");
            chkAutoStart.CheckedChanged += delegate
            {
                if (loadingUi) return;
                settings.AutoStart = chkAutoStart.Checked;
                string error = ApplyAutoStart(chkAutoStart.Checked);
                settings.Save();
                if (error == null)
                    SetStatus(chkAutoStart.Checked
                        ? "已設定隨 Windows 開機自動啟用（目前使用者登入時啟動）。"
                        : "已取消開機自動啟用。", false);
                else
                    SetStatus("自動啟用設定失敗：" + error, true);
            };
            AddSettingsFull(chkAutoStart);

            chkAutoMinimize = MakeLayoutCheckBox("自動縮小到功能列（系統匣）");
            mainToolTip.SetToolTip(chkAutoMinimize, "最小化／關閉時縮到右下角系統匣圖示，雙擊圖示還原，右鍵圖示可開啟／暫停監控／結束");
            chkAutoMinimize.CheckedChanged += delegate
            {
                if (loadingUi) return;
                settings.AutoMinimizeToTray = chkAutoMinimize.Checked;
                settings.Save();
                UpdateTrayVisibility();
                SetStatus(chkAutoMinimize.Checked
                    ? "已啟用縮小到功能列：最小化或關閉視窗會縮到系統匣，雙擊圖示還原，右鍵圖示可結束。"
                    : "已停用縮小到功能列：最小化到工作列，關閉視窗即結束程式。", false);
            };
            AddSettingsFull(chkAutoMinimize);

            chkStartMinimized = MakeLayoutCheckBox("開啟時自動縮小到功能列（系統匣）");
            mainToolTip.SetToolTip(chkStartMinimized, "程式啟動先在螢幕中間顯示 Logo（秒數見下方 Logo 顯示時間設定，預設 3 秒）；開啟時 Logo 後直接縮到系統匣、不出現主畫面（監控照常運作，雙擊圖示開啟），關閉時 Logo 後顯示主畫面");
            chkStartMinimized.CheckedChanged += delegate
            {
                if (loadingUi) return;
                settings.StartMinimizedToTray = chkStartMinimized.Checked;
                settings.Save();
                SetStatus(chkStartMinimized.Checked
                    ? "已啟用開啟時自動縮小到功能列：下次啟動顯示 Logo 後直接縮到系統匣、不出現主畫面，雙擊圖示開啟。"
                    : "已停用開啟時自動縮小到功能列：下次啟動顯示 Logo 後出現主畫面。", false);
            };
            AddSettingsFull(chkStartMinimized);

            numLogoSeconds = new NumericUpDown();
            numLogoSeconds.Minimum = 1;
            numLogoSeconds.Maximum = 10;
            numLogoSeconds.Value = 3;
            numLogoSeconds.Font = UiFont(10.5f, false);
            numLogoSeconds.Dock = DockStyle.Fill;
            numLogoSeconds.Margin = new Padding(4, 4, 4, 4);
            numLogoSeconds.MinimumSize = new Size(0, 34);
            mainToolTip.SetToolTip(numLogoSeconds,
                "程式開啟、離開與監控啟用/關閉時顯示的 Logo 秒數，預設 3 秒、可調 1~10 秒；變更立即儲存到 INI 並生效");
            numLogoSeconds.ValueChanged += delegate
            {
                if (loadingUi) return;
                settings.LogoDisplaySeconds = Settings.NormalizeLogoDisplaySeconds(
                    (int)numLogoSeconds.Value);
                Program.LogoDisplaySeconds = settings.LogoDisplaySeconds;
                settings.Save();
                SplashForm.ApplySecondsToCurrent(settings.LogoDisplaySeconds);
                SetStatus("Logo 顯示時間已設為 " + settings.LogoDisplaySeconds
                    + " 秒並寫入 INI；程式開啟、離開與監控啟用/關閉時的 Logo 皆用此秒數，立即生效。", false);
            };
            TableLayoutPanel logoSecondsPanel = new TableLayoutPanel();
            logoSecondsPanel.ColumnCount = 2;
            logoSecondsPanel.AutoSize = true;
            logoSecondsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            logoSecondsPanel.Dock = DockStyle.Fill;
            logoSecondsPanel.Margin = new Padding(0);
            logoSecondsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120f));
            logoSecondsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            logoSecondsPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            logoSecondsPanel.Controls.Add(numLogoSeconds, 0, 0);
            logoSecondsPanel.Controls.Add(
                MakeLayoutLabel("預設 3 秒；可調 1~10 秒，開啟/離開/監控狀態 Logo 皆用此秒數", 9.5f, false, Color.DarkSlateGray, 300), 1, 0);
            AddSettingsRow("Logo 顯示時間（秒）：", logoSecondsPanel);

            chkSelectionAutoCopy = MakeLayoutCheckBox("框選直接翻譯");
            mainToolTip.SetToolTip(chkSelectionAutoCopy,
                "在其他程式拖曳框選文字（或雙擊選字）放開滑鼠後，立即備份原始剪貼簿、模擬 Ctrl+C 複製框選文字翻譯、再還原原始剪貼簿；失敗才依序以 UI Automation、原生控制項訊息（Scintilla/Edit 等）、WM_COPY、OCR 截圖辨識備援。Ctrl+C 與 WM_COPY 前先備份剪貼簿全部格式、讀取後還原，備份不完整則不執行，確保不遺失原剪貼簿內容；OCR 為最後備援，截圖只在記憶體處理不存檔");
            chkSelectionAutoCopy.CheckedChanged += delegate
            {
                if (loadingUi) return;
                settings.SelectionAutoCopy = chkSelectionAutoCopy.Checked;
                settings.Save();
                UpdateSelectionHook();
                UpdateMonitorHint();
                SetStatus(chkSelectionAutoCopy.Checked
                    ? "已開啟框選直接翻譯：框選文字放開滑鼠即備份原始剪貼簿、模擬 Ctrl+C 複製翻譯、還原剪貼簿；失敗才以 UIA／原生訊息／WM_COPY／OCR 備援；監控暫停時不觸發。"
                    : "已關閉框選直接翻譯：框選不會自動翻譯，複製文字仍可自動翻譯。", false);
            };
            AddSettingsFull(chkSelectionAutoCopy);
            AddSettingsFull(MakeLayoutLabel(
                "框選放開後立即備份原始剪貼簿全部格式、模擬 Ctrl+C 複製框選文字到剪貼簿、讀取翻譯、再還原原始剪貼簿；失敗才依序以 UI Automation、原生控制項訊息（Scintilla/Edit/RichEdit/ComboBox/ListBox）、WM_COPY、OCR 截圖辨識備援。Ctrl+C 與 WM_COPY 前先備份、讀取後還原，備份不完整則不執行，確保不遺失原內容；OCR 為最後備援（Windows 內建辨識，截圖只在記憶體不存檔）。皆讀不到時狀態列提示，請手動 Ctrl+C。敏感內容請暫停監控或關閉此功能。",
                9.5f, false, Color.DarkSlateGray, 560));

            chkShowCursorBadge = MakeLayoutCheckBox("顯示游標旁 T 圈圈");
            mainToolTip.SetToolTip(chkShowCursorBadge,
                "監控啟用時在游標旁顯示 T 圈圈覆蓋層（滑鼠穿透、不搶焦點、不改變系統游標）；取消勾選時覆蓋層完全不建立，可隔離驗證框選/UIA 是否受覆蓋層影響");
            chkShowCursorBadge.CheckedChanged += delegate
            {
                if (loadingUi) return;
                settings.ShowCursorBadge = chkShowCursorBadge.Checked;
                settings.Save();
                MonitorCursorIndicator.Apply(settings.MonitorClipboard,
                    settings.ShowCursorBadge);
                SetStatus(chkShowCursorBadge.Checked
                    ? "已開啟游標旁 T 圈圈：監控啟用時顯示（滑鼠穿透、不搶焦點）。"
                    : "已關閉游標旁 T 圈圈：覆蓋層完全不建立，請再框選測試 UIA 是否恢復，以隔離驗證覆蓋層影響。", false);
            };
            AddSettingsFull(chkShowCursorBadge);

            txtMonitorHotkey = MakeLayoutTextBox(false);
            txtMonitorHotkey.Enabled = false; // v3.6.24：唯讀顯示，只能點「錄製快速鍵」設定
            txtMonitorHotkey.TabStop = false;
            btnRecordHotkey = MakeLayoutButton("錄製快速鍵");
            btnRecordHotkey.Click += delegate { ToggleRecordHotkey(); };
            TableLayoutPanel hotkeyPanel = new TableLayoutPanel();
            hotkeyPanel.ColumnCount = 2;
            hotkeyPanel.AutoSize = true;
            hotkeyPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            hotkeyPanel.Dock = DockStyle.Fill;
            hotkeyPanel.Margin = new Padding(0);
            hotkeyPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            hotkeyPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160f));
            hotkeyPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            hotkeyPanel.Controls.Add(txtMonitorHotkey, 0, 0);
            hotkeyPanel.Controls.Add(btnRecordHotkey, 1, 0);
            AddSettingsRow("監控開關快速鍵：", hotkeyPanel);
            AddSettingsFull(MakeLayoutLabel(
                "快速鍵開關監控（預設 Ctrl+`）：欄位唯讀顯示，點「錄製快速鍵」後按組合鍵即顯示於欄位並註冊為全域組合鍵（Esc 取消），立即生效並寫入 INI。熱鍵啟用監控時主畫面「監控剪貼簿」打勾，暫停則取消勾選。",
                9.5f, false, Color.DarkSlateGray, 560));

            AddSettingsFull(MakeSectionLabel("Hint 顯示"));

            numHintSeconds = new NumericUpDown();
            numHintSeconds.Minimum = 1;
            numHintSeconds.Maximum = 10;
            numHintSeconds.Value = 5;
            numHintSeconds.Font = UiFont(10.5f, false);
            numHintSeconds.Dock = DockStyle.Fill;
            numHintSeconds.Margin = new Padding(4, 4, 4, 4);
            numHintSeconds.MinimumSize = new Size(0, 34);
            numHintSeconds.ValueChanged += delegate
            {
                if (loadingUi) return;
                // 調整顯示時間期間：Hint 不自動關閉（暫停計時），新時間即時生效；
                // 目前沒有 Hint 時顯示預覽 Hint，調整結束/離開控制項後倒數恢復。
                BeginHintAdjusting(false);
                settings.HintDisplaySeconds = Settings.NormalizeHintDisplaySeconds(
                    (int)numHintSeconds.Value);
                settings.Save();
                if (hintForm != null && hintForm.Visible)
                {
                    hintRemainingMs = settings.HintDisplaySeconds * 1000.0;
                    UpdateHintCountdownLabel();
                }
                RefreshHintPreview();
                SetStatus("Hint 顯示時間已設為 " + settings.HintDisplaySeconds
                    + " 秒並寫入 INI；調整中 Hint 不關閉，滑鼠在 Hint 內取消倒數與 10 秒上限，離開後重新完整倒數且靜止也繼續，逾時自動關閉且不放譯文到剪貼簿。", false);
            };
            numHintSeconds.Leave += delegate { EndHintAdjusting(false); };
            TableLayoutPanel secondsPanel = new TableLayoutPanel();
            secondsPanel.ColumnCount = 2;
            secondsPanel.AutoSize = true;
            secondsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            secondsPanel.Dock = DockStyle.Fill;
            secondsPanel.Margin = new Padding(0);
            secondsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120f));
            secondsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            secondsPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            secondsPanel.Controls.Add(numHintSeconds, 0, 0);
            secondsPanel.Controls.Add(
                MakeLayoutLabel("預設 5 秒；可調 1~10 秒，最長顯示 10 秒", 9.5f, false, Color.DarkSlateGray, 300), 1, 0);
            AddSettingsRow("Hint 顯示時間（秒）：", secondsPanel);

            trkHintOpacity = new TrackBar();
            trkHintOpacity.Minimum = 50;
            trkHintOpacity.Maximum = 100;
            trkHintOpacity.TickFrequency = 10;
            trkHintOpacity.SmallChange = 5;
            trkHintOpacity.LargeChange = 10;
            trkHintOpacity.Value = 95;
            trkHintOpacity.Dock = DockStyle.Fill;
            trkHintOpacity.Margin = new Padding(4, 4, 4, 4);
            trkHintOpacity.MinimumSize = new Size(0, 44);
            trkHintOpacity.MouseDown += delegate { BeginHintAdjusting(true); };
            trkHintOpacity.MouseUp += delegate { EndHintAdjusting(true); };
            trkHintOpacity.Leave += delegate { EndHintAdjusting(true); };
            trkHintOpacity.ValueChanged += delegate
            {
                if (loadingUi) return;
                // 調整透明度期間：Hint 不自動關閉（暫停計時），透明度即時套用到
                // 目前顯示的 Hint 隨調整改變；沒有 Hint 時顯示預覽 Hint。
                BeginHintAdjusting(true);
                settings.HintOpacityPercent = Settings.NormalizeHintOpacityPercent(
                    trkHintOpacity.Value);
                lblHintOpacityValue.Text = "不透明度 " + settings.HintOpacityPercent + "%";
                if (hintForm != null) hintForm.SetOpacityPercent(settings.HintOpacityPercent);
                settings.Save();
                RefreshHintPreview();
            };
            lblHintOpacityValue = MakeLayoutLabel("不透明度 95%", 9.5f, false, Color.Black, 160);
            TableLayoutPanel opacityPanel = new TableLayoutPanel();
            opacityPanel.ColumnCount = 2;
            opacityPanel.AutoSize = true;
            opacityPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            opacityPanel.Dock = DockStyle.Fill;
            opacityPanel.Margin = new Padding(0);
            opacityPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            opacityPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150f));
            opacityPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            opacityPanel.Controls.Add(trkHintOpacity, 0, 0);
            opacityPanel.Controls.Add(lblHintOpacityValue, 1, 0);
            AddSettingsRow("Hint 背景透明度：", opacityPanel);
            AddSettingsFull(MakeLayoutLabel(
                "預設不透明度 95%，可調 50%~100%（最低 50% 確保可讀可點）。調整透明度或顯示時間時 Hint 不自動關閉並即時反映；沒有 Hint 時顯示預覽，調整結束後倒數恢復。滑鼠在 Hint 內時取消倒數與最長 10 秒上限，離開 Hint 範圍後重新完整倒數，之後滑鼠靜止也繼續；尚未進入 Hint 且滑鼠靜止時受最長 10 秒上限。",
                9.5f, false, Color.DarkSlateGray, 560));

            AddSettingsFull(MakeSectionLabel("語音朗讀"));
            cmbVoiceEngine = new ComboBox();
            cmbVoiceEngine.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVoiceEngine.Font = UiFont(10.5f, false);
            cmbVoiceEngine.Dock = DockStyle.Fill;
            cmbVoiceEngine.Margin = new Padding(4, 4, 4, 4);
            cmbVoiceEngine.MinimumSize = new Size(0, 34);
            cmbVoiceEngine.DropDownWidth = 560;
            cmbVoiceEngine.Items.Add("Windows 語音（預設）");
            cmbVoiceEngine.Items.Add("Piper 語音（離線神經語音，需下載語音包）");
            cmbVoiceEngine.SelectedIndexChanged += delegate
            {
                if (loadingUi) return;
                settings.VoiceEngine = cmbVoiceEngine.SelectedIndex == 1 ? "Piper" : "Windows";
                settings.Save();
                ApplyVoiceSettingsToSpeech();
                UpdateVoiceEngineFieldEnabled();
                RefreshPiperInfo();
                SetStatus("語音引擎已改為 " + settings.VoiceEngine + "，立即生效並寫入 INI。"
                    + (settings.VoiceEngine == "Piper"
                        ? "請在下方 Piper 區塊點選下載中/英/日語音包（放在程式同目錄 voices/，已存在會覆蓋重新下載）。"
                        : "下方顯示 Windows 已安裝語音偵測結果。"), false);
            };
            AddSettingsRow("語音引擎：", cmbVoiceEngine);
            // Windows 語音：中/英/日下拉列出系統已安裝該語言語音，預設「自動（依語言）」；
            // 未安裝的語言明確標示「未偵測到○文語音」。
            cmbVoiceZh = MakeVoiceCombo("中文語音：", "zh");
            cmbVoiceEn = MakeVoiceCombo("英文語音：", "en");
            cmbVoiceJa = MakeVoiceCombo("日文語音：", "ja");
            Label lblWindowsVoiceDesc = MakeLayoutLabel(
                "下拉列出已安裝的該語言語音模型，選定即生效存檔，不存在時退回自動。日文只有「自動」=未安裝日文語音，請至 Windows 設定>時間與語言>語音 新增日文，再按「重新偵測語音」。",
                9.5f, false, Color.DarkSlateGray, 560);
            AddSettingsFull(lblWindowsVoiceDesc);
            windowsVoiceSettingControls.Add(lblWindowsVoiceDesc);

            TableLayoutPanel voiceButtons = new TableLayoutPanel();
            voiceButtons.ColumnCount = 4;
            voiceButtons.AutoSize = true;
            voiceButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            voiceButtons.Dock = DockStyle.Fill;
            voiceButtons.Margin = new Padding(0);
            for (int i = 0; i < 4; i++)
                voiceButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            voiceButtons.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Button btnTestZh = MakeLayoutButton("測試中文語音");
            btnTestZh.MinimumSize = new Size(0, 48);
            btnTestZh.Click += delegate { TestVoice("zh", "中文"); };
            voiceButtons.Controls.Add(btnTestZh, 0, 0);
            Button btnTestEn = MakeLayoutButton("測試英文語音");
            btnTestEn.MinimumSize = new Size(0, 48);
            btnTestEn.Click += delegate { TestVoice("en", "英文"); };
            voiceButtons.Controls.Add(btnTestEn, 1, 0);
            Button btnTestJa = MakeLayoutButton("測試日文語音");
            btnTestJa.MinimumSize = new Size(0, 48);
            btnTestJa.Click += delegate { TestVoice("ja", "日文"); };
            voiceButtons.Controls.Add(btnTestJa, 2, 0);
            Button btnVoiceRefresh = MakeLayoutButton("重新偵測語音");
            btnVoiceRefresh.MinimumSize = new Size(0, 48);
            btnVoiceRefresh.Click += delegate
            {
                PopulateVoiceDropdowns(true);
                SetStatus("已重新偵測系統語音，下拉選項與下方清單已更新。", false);
            };
            voiceButtons.Controls.Add(btnVoiceRefresh, 3, 0);
            AddSettingsFull(voiceButtons);
            windowsVoiceSettingControls.Add(btnVoiceRefresh);

            Button btnOpenWindowsSpeechSettings = MakeLayoutButton("開啟 Windows 語音設定");
            btnOpenWindowsSpeechSettings.MinimumSize = new Size(0, 48);
            btnOpenWindowsSpeechSettings.Click += delegate { OpenWindowsSpeechSettings(); };
            AddSettingsFull(btnOpenWindowsSpeechSettings);
            windowsVoiceSettingControls.Add(btnOpenWindowsSpeechSettings);

            lblVoiceInfo = MakeLayoutLabel("（開啟設定頁簽時自動偵測可用語音）",
                9.5f, false, Color.DarkSlateGray, 560);
            lblVoiceInfo.TextAlign = ContentAlignment.TopLeft;
            AddSettingsFull(lblVoiceInfo);

            // Piper 區塊（說明/中英日選擇與下載/狀態）放在翻譯引擎與金鑰正上方（v3.6.21）；
            // 語音引擎選擇與 Windows 語音設定維持在上方語音朗讀區，互斥 Disabled 不變。
            Label lblPiperDesc = MakeLayoutLabel(
                "Piper 語音包下載後統一放在與主程式同一個目錄的 voices/ 子資料夾，不經 Windows 語音設定；"
                + "未下載的語言朗讀時會提示並先以 Windows 語音朗讀。Piper 日文模型需 OpenJTalk，獨立 piper.exe 不支援，日文將改以 Windows 語音朗讀。",
                9.5f, false, Color.DarkSlateGray, 560);
            AddSettingsFull(lblPiperDesc);
            piperSettingControls.Add(lblPiperDesc);
            cmbPiperZh = MakePiperRow("Piper 中文：", "zh");
            cmbPiperEn = MakePiperRow("Piper 英文：", "en");
            cmbPiperJa = MakePiperRow("Piper 日文：", "ja");
            lblPiperInfo = MakeLayoutLabel("", 9.5f, false, Color.DarkSlateGray, 560);
            AddSettingsFull(lblPiperInfo);
            piperSettingControls.Add(lblPiperInfo);

            AddSettingsFull(MakeSectionLabel("OCR 辨識（框選截圖）"));
            cmbOcrEngine = new ComboBox();
            cmbOcrEngine.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOcrEngine.Font = UiFont(10.5f, false);
            cmbOcrEngine.Dock = DockStyle.Fill;
            cmbOcrEngine.Margin = new Padding(4, 4, 4, 4);
            cmbOcrEngine.MinimumSize = new Size(0, 34);
            cmbOcrEngine.DropDownWidth = 560;
            cmbOcrEngine.Items.Add("Windows 內建 OCR（預設，免下載）");
            cmbOcrEngine.Items.Add("PaddleOCR（PP-OCRv5 離線，中英日，需下載模型）");
            cmbOcrEngine.SelectedIndexChanged += delegate
            {
                if (loadingUi) return;
                settings.OcrEngine = cmbOcrEngine.SelectedIndex == 1 ? "PaddleOCR" : "Windows";
                settings.Save();
                RefreshOcrInfo();
                SetStatus("OCR 引擎已改為 " + settings.OcrEngine + "，立即生效並寫入 INI。"
                    + (settings.OcrEngine == "PaddleOCR" && !PaddleOcrService.IsInstalled
                        ? "模型尚未下載，請點「下載 PaddleOCR」（放在程式同目錄 ocr/）；未下載前框選 OCR 會退回 Windows 內建。"
                        : ""), false);
            };
            AddSettingsRow("OCR 引擎：", cmbOcrEngine);
            AddSettingsFull(MakeLayoutLabel(
                "PaddleOCR 模型與 ONNX Runtime 下載後放在與主程式同一個目錄的 ocr/ 子資料夾（同 Piper 語音包作法）；"
                + "已存在會覆蓋重新下載。Muse 等 WebView 程式框選會在 Ctrl+C 快速嘗試後直接截圖 OCR。"
                + "截圖只在記憶體辨識不存檔；模型未下載或辨識失敗時退回 Windows 內建 OCR。",
                9.5f, false, Color.DarkSlateGray, 560));
            btnDownloadPaddle = MakeLayoutButton("下載 PaddleOCR（模型約21MB + Runtime 約65MB）");
            btnDownloadPaddle.MinimumSize = new Size(0, 48);
            btnDownloadPaddle.Click += delegate
            {
                bool overwrite = PaddleOcrService.IsInstalled;
                btnDownloadPaddle.Enabled = false;
                SetStatus((overwrite ? "開始覆蓋重新下載 PaddleOCR" : "開始下載 PaddleOCR")
                    + " 到程式同目錄 ocr/ …", false);
                PaddleOcrService.DownloadAsync(
                    delegate(int pct, string msg)
                    {
                        BeginInvoke(new Action(delegate
                        {
                            SetStatus(msg + "（" + pct + "%）", false);
                            if (lblOcrInfo != null) lblOcrInfo.Text = msg + "（" + pct + "%）";
                        }));
                    },
                    delegate(bool ok, string msg)
                    {
                        BeginInvoke(new Action(delegate
                        {
                            btnDownloadPaddle.Enabled = true;
                            SetStatus(msg, !ok);
                            RefreshOcrInfo();
                        }));
                    });
            };
            AddSettingsFull(btnDownloadPaddle);
            lblOcrInfo = MakeLayoutLabel("", 9.5f, false, Color.DarkSlateGray, 560);
            AddSettingsFull(lblOcrInfo);

            AddSettingsFull(MakeSectionLabel("翻譯引擎與金鑰"));

            cmbEngine = new ComboBox();
            cmbEngine.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEngine.Font = UiFont(10.5f, false);
            cmbEngine.Dock = DockStyle.Fill;
            cmbEngine.Margin = new Padding(4, 4, 4, 4);
            cmbEngine.MinimumSize = new Size(0, 34);
            cmbEngine.DropDownWidth = 560;
            cmbEngine.Items.Add("MyMemory（免 key，預設）");
            cmbEngine.Items.Add("Gemini（自填 API Key，親切口語化效果最完整）");
            cmbEngine.Items.Add("LibreTranslate（自架 endpoint）");
            cmbEngine.SelectedIndexChanged += delegate
            {
                if (loadingUi) return;
                ReadEngineSettingsFromUi();
                UpdateEngineFieldEnabled();
                settings.Save();
                UpdateMonitorHint();
                SetStatus("翻譯引擎已改為 " + Translator.EngineName(settings)
                    + "，已立即寫入 INI。", false);
            };
            AddSettingsRow("引擎：", cmbEngine);
            AddSettingsFull(MakeLayoutLabel(
                "譯文風格：親切、口語化，像日常對話一樣自然，意思準確不增刪資訊。親切口語化效果以 Gemini 引擎最完整；MyMemory／LibreTranslate 為機器翻譯，無法控制風格，屬一般機翻。",
                9.5f, false, Color.DarkSlateGray, 560));

            txtGeminiKey = MakeLayoutTextBox(true);
            lblGeminiKey = AddSettingsRowLabeled("Gemini Key：", txtGeminiKey);

            // Gemini model 下拉選項（v3.6.33）：清單依 Google 官方 Gemini API
            // Models 文件（ai.google.dev/gemini-api/docs/models，2026-12-30 查證），
            // 僅列適合文字翻譯的 generateContent 模型（不含 Live/TTS/影像/轉錄/
            // 影片模型）；預設 gemini-3.5-flash-lite。可直接下拉選擇，也可自行
            // 輸入清單外模型名稱；INI 既有自訂模型不在清單時保留為選項不覆蓋。
            cmbGeminiModel = new ComboBox();
            cmbGeminiModel.DropDownStyle = ComboBoxStyle.DropDown;
            cmbGeminiModel.Font = UiFont(10.5f, false);
            cmbGeminiModel.Dock = DockStyle.Fill;
            cmbGeminiModel.Margin = new Padding(4, 4, 4, 4);
            cmbGeminiModel.MinimumSize = new Size(0, 34);
            cmbGeminiModel.DropDownWidth = 560;
            cmbGeminiModel.Items.AddRange(new object[]
            {
                "gemini-3.5-flash-lite",
                "gemini-helium",
                "gemini-4-hydrogen",
                "gemini-4-neon",
                "gemini-4-carbon",
                "gemini-3.8-flash",
                "gemini-3.6-flash",
                "gemini-3.1-flash-lite",
                "gemini-3.1-pro-preview",
                "gemini-3-flash-preview",
                "gemini-2.5-flash-lite"
            });
            mainToolTip.SetToolTip(cmbGeminiModel,
                "Gemini model：下拉選擇（預設 gemini-3.5-flash-lite），也可自行輸入其他模型名稱");
            lblGeminiModel = AddSettingsRowLabeled("model：", cmbGeminiModel);

            txtLibreEndpoint = MakeLayoutTextBox(false);
            lblLibreEndpoint = AddSettingsRowLabeled("Libre endpoint：", txtLibreEndpoint);

            txtLibreKey = MakeLayoutTextBox(true);
            mainToolTip.SetToolTip(txtLibreKey, "LibreTranslate API Key（選填）");
            lblLibreKey = AddSettingsRowLabeled("Libre Key：", txtLibreKey);

            // 設定區任何文字資料被改變，立即同步到 settings 並寫入 INI。
            txtGeminiKey.TextChanged += delegate
            {
                if (loadingUi) return;
                settings.SetGeminiApiKey(txtGeminiKey.Text.Trim()); // 存入前 DPAPI 加密
                settings.Save();
            };
            cmbGeminiModel.TextChanged += delegate
            {
                if (loadingUi) return;
                string model = cmbGeminiModel.Text.Trim();
                if (model.Length == 0) return; // 清空輸入中不覆蓋既有模型
                settings.GeminiModel = model;
                settings.Save();
            };
            cmbGeminiModel.SelectedIndexChanged += delegate
            {
                if (loadingUi) return;
                string model = (cmbGeminiModel.SelectedItem as string ?? "").Trim();
                if (model.Length == 0) return;
                settings.GeminiModel = model;
                settings.Save();
            };
            txtLibreEndpoint.TextChanged += delegate
            {
                if (loadingUi) return;
                settings.LibreEndpoint = txtLibreEndpoint.Text.Trim();
                settings.Save();
            };
            txtLibreKey.TextChanged += delegate
            {
                if (loadingUi) return;
                settings.SetLibreApiKey(txtLibreKey.Text.Trim()); // 存入前 DPAPI 加密
                settings.Save();
            };
            // v3.6.24：快速鍵欄位 Disabled 唯讀，不再手動輸入，只經錄製設定。

            // 設定介面沒有「儲存設定」按鈕：任何變更立即儲存到 INI 並立即生效。
            AddSettingsFull(MakeLayoutLabel(
                "設定變更即儲存、即生效：不需要按儲存，改完當下就寫入 INI 並套用。",
                9.5f, false, Color.DarkSlateGray, 560));

            AddSettingsFull(MakeLayoutLabel(
                "Gemini Key 至 Google AI Studio（aistudio.google.com）申請；預設 MyMemory 免 key，選 Gemini 未填 key 時不送出文字。Libre Key 選填。",
                9.5f, false, Color.DarkSlateGray, 560));

            Label warning = MakeLayoutLabel(
                "資安警告：監控開啟時複製或框選的純文字會自動送到所選引擎（框選放開先備份原始剪貼簿、模擬 Ctrl+C 複製翻譯、還原剪貼簿，失敗才 UIA／原生訊息／WM_COPY／OCR 備援）；敏感內容請先取消監控或確認公司政策。"
                + "Key 只存本機 INI 並以 Windows DPAPI 加密（綁同一使用者與電腦，換電腦需重新填寫），仍請勿分享 INI。程式啟動先讀 INI 作為預設；設定區任何變更立即儲存到 INI 並立即生效，沒有儲存按鈕。設定檔："
                + Settings.IniFile
                + (Settings.IniUsingFallback ? "（程式目錄不可寫入，已退回 AppData）" : "（程式同目錄，可攜）"),
                9.5f, false, Color.DarkOrange, 560);
            warning.TextAlign = ContentAlignment.TopLeft;
            AddSettingsFull(warning);
        }

        private ComboBox MakeVoiceCombo(string label, string prefix)
        {
            ComboBox combo = new ComboBox();
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Font = UiFont(10.5f, false);
            combo.Dock = DockStyle.Fill;
            combo.Margin = new Padding(4, 4, 4, 4);
            combo.MinimumSize = new Size(0, 34);
            combo.DropDownWidth = 560;
            combo.Items.Add(new VoiceComboItem { Value = "", Text = "自動（依語言）" });
            combo.SelectedIndex = 0;
            combo.SelectedIndexChanged += delegate
            {
                if (loadingUi) return;
                VoiceComboItem item = combo.SelectedItem as VoiceComboItem;
                if (item == null) return;
                if (prefix == "ja") settings.VoiceJa = item.Value;
                else if (prefix == "en") settings.VoiceEn = item.Value;
                else settings.VoiceZh = item.Value;
                ApplyVoiceSettingsToSpeech();
                settings.Save();
                SetStatus(SpeechServiceLanguageName(prefix) + "語音已設為："
                    + item.Text + "，下次朗讀生效。", false);
            };
            Label rowLabel = AddSettingsRowLabeled(label, combo);
            windowsVoiceSettingControls.Add(rowLabel);
            windowsVoiceSettingControls.Add(combo);
            return combo;
        }

        private static string SpeechServiceLanguageName(string prefix)
        {
            if (prefix == "ja") return "日文";
            if (prefix == "en") return "英文";
            return "中文";
        }

        private void OpenWindowsSpeechSettings()
        {
            // 直接開啟 Windows 語音設定（新增日文等語言語音）；失敗時退回時間與語言頁，
            // 再失敗就顯示手動路徑，不崩潰。
            string[] uris = new string[] { "ms-settings:speech", "ms-settings:timeandlanguage" };
            foreach (string uri in uris)
            {
                try
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    startInfo.FileName = uri;
                    startInfo.UseShellExecute = true;
                    Process.Start(startInfo);
                    SetStatus("已開啟 Windows 語音設定：新增需要的語言語音（例如日文）後，回到這裡按「重新偵測語音」。", false);
                    return;
                }
                catch
                {
                    // 繼續嘗試下一個設定頁
                }
            }
            SetStatus("無法自動開啟 Windows 語音設定，請手動開啟 Windows「設定 > 時間與語言 > 語音」新增語言語音，裝好後按「重新偵測語音」。", true);
        }

        private void ApplyVoiceSettingsToSpeech()
        {
            speech.SelectedVoiceZh = settings.VoiceZh ?? "";
            speech.SelectedVoiceEn = settings.VoiceEn ?? "";
            speech.SelectedVoiceJa = settings.VoiceJa ?? "";
            speech.VoiceEngine = Settings.NormalizeVoiceEngine(settings.VoiceEngine);
            speech.PiperVoiceZh = settings.PiperVoiceZh ?? "";
            speech.PiperVoiceEn = settings.PiperVoiceEn ?? "";
            speech.PiperVoiceJa = settings.PiperVoiceJa ?? "";
        }

        private ComboBox MakePiperRow(string label, string prefix)
        {
            ComboBox combo = new ComboBox();
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Font = UiFont(10.5f, false);
            combo.Dock = DockStyle.Fill;
            combo.Margin = new Padding(4, 4, 4, 4);
            combo.MinimumSize = new Size(0, 34);
            combo.DropDownWidth = 560;
            combo.Margin = new Padding(4, 4, 4, 4); // 下拉填滿、右邊與下載按鈕欄切齊，整列右緣對齊設定區右緣
            foreach (PiperVoiceInfo v in PiperService.Catalog)
            {
                if (v.Prefix != prefix) continue;
                combo.Items.Add(new VoiceComboItem { Value = v.ModelId, Text = v.Display });
            }
            combo.SelectedIndexChanged += delegate
            {
                if (loadingUi) return;
                VoiceComboItem item = combo.SelectedItem as VoiceComboItem;
                if (item == null) return;
                if (prefix == "zh") settings.PiperVoiceZh = item.Value;
                else if (prefix == "en") settings.PiperVoiceEn = item.Value;
                else settings.PiperVoiceJa = item.Value;
                settings.Save();
                ApplyVoiceSettingsToSpeech();
                RefreshPiperInfo();
            };
            Button btnDownload = MakeLayoutButton("下載語音包");
            btnDownload.MinimumSize = new Size(0, 40);
            btnDownload.Click += delegate
            {
                VoiceComboItem item = combo.SelectedItem as VoiceComboItem;
                PiperVoiceInfo voice = item == null ? null : PiperService.Find(item.Value);
                if (voice == null) return;
                // 語音包已存在也覆蓋重新下載（先下載到暫存，成功才覆蓋，失敗保留原檔）。
                bool overwrite = PiperService.IsInstalled(voice.ModelId);
                btnDownload.Enabled = false;
                piperDownloadingButtons.Add(btnDownload);
                SetStatus((overwrite ? "開始覆蓋重新下載 Piper 語音包 " : "開始下載 Piper 語音包 ")
                    + voice.ModelId + "（" + voice.SizeNote
                    + "）到程式同目錄 voices/ …", false);
                PiperService.DownloadAsync(voice,
                    delegate(int pct, string msg)
                    {
                        BeginInvoke(new Action(delegate
                        {
                            SetStatus(msg + "（" + pct + "%）", false);
                            if (lblPiperInfo != null) lblPiperInfo.Text = msg + "（" + pct + "%）";
                        }));
                    },
                    delegate(bool ok, string msg)
                    {
                        BeginInvoke(new Action(delegate
                        {
                            piperDownloadingButtons.Remove(btnDownload);
                            UpdateVoiceEngineFieldEnabled();
                            SetStatus(msg, !ok);
                            RefreshPiperInfo();
                        }));
                    });
            };
            TableLayoutPanel panel = new TableLayoutPanel();
            panel.ColumnCount = 2;
            panel.AutoSize = true;
            panel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel.Dock = DockStyle.Fill;
            panel.Margin = new Padding(0);
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150f));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(combo, 0, 0);
            panel.Controls.Add(btnDownload, 1, 0);
            Label rowLabel = AddSettingsRowLabeled(label, panel);
            piperSettingControls.Add(rowLabel);
            piperSettingControls.Add(combo);
            piperSettingControls.Add(btnDownload);
            return combo;
        }

        private void RefreshPiperInfo()
        {
            if (lblPiperInfo != null)
                lblPiperInfo.Text = PiperService.DescribeInstalled()
                    + (piperUpdateNotice.Length > 0 ? "；" + piperUpdateNotice : "");
            RefreshSettingsLayout();
        }

        private void RefreshOcrInfo()
        {
            if (lblOcrInfo != null)
                lblOcrInfo.Text = PaddleOcrService.DescribeInstalled()
                    + (ocrUpdateNotice.Length > 0 ? "；" + ocrUpdateNotice : "");
            RefreshSettingsLayout();
        }

        // 啟動時若設定 PaddleOCR，背景檢查模型更新，只提示不自動下載。
        private void CheckOcrUpdatesOnStartup()
        {
            if (ocrUpdateChecked) return;
            ocrUpdateChecked = true;
            if (Settings.NormalizeOcrEngine(settings.OcrEngine) != "PaddleOCR") return;
            PaddleOcrService.CheckUpdatesAsync(delegate(string notice)
            {
                if (string.IsNullOrEmpty(notice)) return;
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        ocrUpdateNotice = notice;
                        RefreshOcrInfo();
                        SetStatus(notice, false);
                    }));
                }
                catch { }
            });
        }

        private void SyncOcrUiFromSettings()
        {
            if (cmbOcrEngine != null)
                cmbOcrEngine.SelectedIndex =
                    Settings.NormalizeOcrEngine(settings.OcrEngine) == "PaddleOCR" ? 1 : 0;
            RefreshOcrInfo();
        }

        // 每次程式執行時，若設定為 Piper 語音，背景檢查已下載語音包更新
        // （比對 HuggingFace ETag/雜湊/大小）；有更新在 Piper 狀態區提示
        // 可覆蓋重新下載，不自動下載、不卡啟動；Windows 語音模式不檢查。
        private void CheckPiperUpdatesOnStartup()
        {
            if (piperUpdateChecked) return;
            piperUpdateChecked = true;
            if (Settings.NormalizeVoiceEngine(settings.VoiceEngine) != "Piper") return;
            PiperService.CheckUpdatesAsync(delegate(string notice)
            {
                if (string.IsNullOrEmpty(notice)) return;
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        piperUpdateNotice = notice;
                        RefreshPiperInfo();
                        SetStatus(notice, false);
                    }));
                }
                catch { }
            });
        }

        private void SyncPiperUiFromSettings()
        {
            if (cmbVoiceEngine != null)
                cmbVoiceEngine.SelectedIndex =
                    Settings.NormalizeVoiceEngine(settings.VoiceEngine) == "Piper" ? 1 : 0;
            SelectPiperCombo(cmbPiperZh, settings.PiperVoiceZh);
            SelectPiperCombo(cmbPiperEn, settings.PiperVoiceEn);
            SelectPiperCombo(cmbPiperJa, settings.PiperVoiceJa);
            RefreshPiperInfo();
        }

        private static void SelectPiperCombo(ComboBox combo, string modelId)
        {
            if (combo == null) return;
            for (int i = 0; i < combo.Items.Count; i++)
            {
                VoiceComboItem item = combo.Items[i] as VoiceComboItem;
                if (item != null && item.Value == modelId) { combo.SelectedIndex = i; return; }
            }
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        }

        // 列舉系統語音填入三個下拉；force=true 時重新偵測（裝了新語音後用）。
        private void PopulateVoiceDropdowns(bool force)
        {
            if (voiceDropdownsLoaded && !force) return;
            if (cmbVoiceZh == null) return;
            List<VoiceOption> catalog = speech.GetVoiceCatalog();
            FillVoiceCombo(cmbVoiceZh, catalog, "zh", settings.VoiceZh);
            FillVoiceCombo(cmbVoiceEn, catalog, "en", settings.VoiceEn);
            FillVoiceCombo(cmbVoiceJa, catalog, "ja", settings.VoiceJa);
            voiceDropdownsLoaded = true;
            if (lblVoiceInfo != null)
            {
                lblVoiceInfo.Text = speech.DescribeVoiceCatalog(catalog);
                RefreshPiperInfo();
                RefreshSettingsLayout();
            }
        }

        private void FillVoiceCombo(ComboBox combo, List<VoiceOption> catalog,
            string prefix, string savedValue)
        {
            bool wasLoading = loadingUi;
            loadingUi = true;
            try
            {
                combo.Items.Clear();
                int count = 0;
                foreach (VoiceOption opt in catalog)
                    if (opt.Prefix == prefix) count++;
                combo.Items.Add(new VoiceComboItem
                {
                    Value = "",
                    Text = count > 0 ? "自動（依語言）"
                        : "自動（依語言）— 未偵測到" + SpeechServiceLanguageName(prefix) + "語音"
                });
                foreach (VoiceOption opt in catalog)
                {
                    if (opt.Prefix != prefix) continue;
                    combo.Items.Add(new VoiceComboItem
                    {
                        Value = opt.StoredValue,
                        Text = opt.Display
                    });
                }
                // 已選語音目前未偵測到：保留該選項，不擅自改掉使用者設定。
                if (!string.IsNullOrWhiteSpace(savedValue))
                {
                    bool found = false;
                    foreach (object raw in combo.Items)
                    {
                        VoiceComboItem item = raw as VoiceComboItem;
                        if (item != null && item.Value == savedValue) found = true;
                    }
                    if (!found)
                        combo.Items.Add(new VoiceComboItem
                        {
                            Value = savedValue,
                            Text = "（已選語音目前未偵測到，朗讀時退回自動）"
                        });
                }
                combo.SelectedIndex = 0;
                for (int i = 0; i < combo.Items.Count; i++)
                {
                    VoiceComboItem item = combo.Items[i] as VoiceComboItem;
                    if (item != null && item.Value == (savedValue ?? ""))
                    {
                        combo.SelectedIndex = i;
                        break;
                    }
                }
            }
            finally
            {
                loadingUi = wasLoading;
            }
        }

        private void TestVoice(string prefix, string displayName)
        {
            // 發音測試測目前選定的語音引擎；摘要顯示在該引擎的資訊列。
            string summary = speech.TestSpeak(prefix);
            if (Settings.NormalizeVoiceEngine(settings.VoiceEngine) == "Piper")
            {
                if (lblPiperInfo != null) lblPiperInfo.Text = summary;
            }
            else lblVoiceInfo.Text = summary;
            RefreshSettingsLayout();
            SetStatus(displayName + "發音測試中：應聽到" + displayName
                + "測試句；下方顯示各語言可用語音數量。"
                + (prefix == "ja"
                    ? "若無聲且日文語音為 0 個，請到 Windows「設定 > 時間與語言 > 語音」新增日文。"
                    : "若無聲且該語言語音為 0 個，請到 Windows「設定 > 時間與語言 > 語音」安裝。"),
                false);
        }

        private SpeakerButton GetMainSpeakerButton(int index)
        {
            while (mainSpeakerButtons.Count <= index)
            {
                SpeakerButton button = new SpeakerButton();
                button.Size = new Size(30, 30);
                button.BackColor = Color.FromArgb(255, 243, 205);
                button.Click += delegate
                {
                    if (button.Segment != null) speech.Speak(button.Segment);
                };
                mainSpeakerButtons.Add(button);
                tabMain.Controls.Add(button);
            }
            return mainSpeakerButtons[index];
        }

        // 主畫面每個【標題】右邊的發音圖示；捲動時跟隨標題，捲出可視區隱藏。
        private void PositionMainSpeakerButtons()
        {
            if (rtbTranslation == null) return;
            for (int i = 0; i < mainSegmentMarks.Count; i++) GetMainSpeakerButton(i);
            for (int i = 0; i < mainSpeakerButtons.Count; i++)
            {
                SpeakerButton button = mainSpeakerButtons[i];
                if (i >= mainSegmentMarks.Count || mainSegmentMarks[i].Segment == null
                    || string.IsNullOrWhiteSpace(mainSegmentMarks[i].Segment.Content))
                {
                    button.Visible = false;
                    continue;
                }
                SegmentMark mark = mainSegmentMarks[i];
                button.Segment = mark.Segment;
                button.AccessibleName = "朗讀【" + mark.Segment.Title + "】";
                mainToolTip.SetToolTip(button, "朗讀【" + mark.Segment.Title + "】");
                int charIndex = Math.Min(mark.HeadingStart + mark.HeadingLength,
                    Math.Max(0, rtbTranslation.TextLength - 1));
                Point pos = rtbTranslation.GetPositionFromCharIndex(charIndex);
                // 翻譯區在 TableLayoutPanel 內：換算成 tabMain 座標再放喇叭圖示。
                Point origin = tabMain.PointToClient(
                    rtbTranslation.PointToScreen(Point.Empty));
                int x = origin.X + pos.X + 4;
                int y = origin.Y + pos.Y - 5; // 30px 喇叭對齊 12pt 標題行置中
                button.Location = new Point(x, y);
                button.Visible = y + button.Height > origin.Y
                    && y < origin.Y + rtbTranslation.Height
                    && x + button.Width <= origin.X + rtbTranslation.Width - 4;
                if (button.Visible) button.BringToFront();
            }
        }

        private void BuildTray()
        {
            trayIcon = new NotifyIcon();
            UpdateTrayToolTip(); // 提示顯示版本與監控狀態（v3.6.34）
            trayIcon.Icon = AppIcon();
            ContextMenuStrip menu = new ContextMenuStrip();
            ToolStripMenuItem itemOpen = new ToolStripMenuItem("開啟 AI-translator");
            itemOpen.Click += delegate { RestoreFromTray(); };
            trayMonitorItem = new ToolStripMenuItem("監控剪貼簿");
            trayMonitorItem.CheckOnClick = true;
            trayMonitorItem.Click += delegate { SetMonitorEnabled(trayMonitorItem.Checked, true); };
            ToolStripMenuItem itemExit = new ToolStripMenuItem("結束");
            itemExit.Click += delegate
            {
                explicitExit = true;
                trayIcon.Visible = false;
                Close();
            };
            menu.Items.Add(itemOpen);
            menu.Items.Add(trayMonitorItem);
            menu.Items.Add(itemExit);
            trayIcon.ContextMenuStrip = menu;
            trayIcon.DoubleClick += delegate { RestoreFromTray(); };
            trayIcon.Visible = false;
        }

        // 系統匣（狀態列）小 icon 游標移上提示（v3.6.34）：顯示程式版本
        // （Assembly 單一來源 AppInfo.TitleText）與監控狀態，如
        // 「Ai-Translator v3.6.34（監控啟用）」；切換監控時同步更新。
        private void UpdateTrayToolTip()
        {
            if (trayIcon == null) return;
            trayIcon.Text = AppInfo.TitleText
                + (settings.MonitorClipboard ? "（監控啟用）" : "（監控關閉）");
        }

        private void UpdateTrayVisibility()
        {
            if (trayIcon != null)
                trayIcon.Visible = settings.AutoMinimizeToTray || !Visible;
        }


        // Hint 齒輪：開啟主程式「設定」頁簽並帶到前景（縮小到系統匣則還原）；
        // 開啟設定期間 Hint 暫停倒數與 10 秒上限，可邊看 Hint 邊改設定即時反映。
        // 切回主畫面頁簽時 Hint 直接關閉；最小化/隱藏/切換到其他視窗後，倒數恢復（上限接續計算）。
        private void OpenSettingsFromHint()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(OpenSettingsFromHint));
                return;
            }
            hintSettingsPause = true;
            PauseHintCountdownClock();
            if (tabs != null && tabSettings != null)
                tabs.SelectedTab = tabSettings;
            RestoreFromTray(); // Show + 還原最小化 + Activate 帶到前景
            BringToFront();
            Activate();
            if (hintForm != null && hintForm.Visible)
                hintForm.BringToFront(); // Hint 維持置頂可見，邊看邊改
            SetStatus("已開啟設定：Hint 倒數暫停，調整透明度/顯示時間會即時反映；切回主畫面時 Hint 直接關閉，最小化或切換到其他視窗後倒數恢復。", false);
        }

        private void EndHintSettingsPause()
        {
            if (!hintSettingsPause) return;
            hintSettingsPause = false;
            // 離開齒輪開啟的設定（最小化/隱藏/切換到其他視窗；切回主畫面則直接
            // 關閉 Hint）：倒數恢復並啟動，之後滑鼠靜止也繼續減少，不重置秒數。
            hintFocusLost = true;
            PauseHintCountdownClock(); // 重置量測基準並確保計時器運轉
        }

        // 主視窗失去前景（點到其他程式視窗）：齒輪設定/調整暫停一律結束，
        // 避免暫停旗標殘留讓之後的 Hint 永遠不倒數。
        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            EndHintSettingsPause();
            if (HintAdjusting)
            {
                adjustingHintOpacity = false;
                adjustingHintSeconds = false;
                hintFocusLost = true;
                PauseHintCountdownClock();
            }
        }

        // 顯示主畫面時 Hint 直接關閉（不放剪貼簿、不觸發翻譯、停止發音）：
        // 從系統匣還原且停在主畫面頁簽、切回主畫面頁簽、主視窗帶到前景且
        // 主畫面頁簽為目前頁簽時皆適用。齒輪開啟設定頁簽不走此路徑，Hint 維持顯示。
        private void CloseHintForMainTab()
        {
            if (tabs == null || tabMain == null || tabs.SelectedTab != tabMain) return;
            if (hintForm != null && hintForm.Visible) DismissHint(false);
        }

        private void RestoreFromTray()
        {
            // 開啟主畫面（系統匣雙擊/選單、第二次啟動喚回、Hint 齒輪開啟）：不顯示 Logo。
            Show();
            ShowInTaskbar = true;
            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Normal;
            Activate();
            UpdateTrayVisibility();
            CloseHintForMainTab(); // 還原後停在主畫面：Hint 直接關閉（設定頁簽則維持）
            // 開啟主畫面不顯示 Logo（v3.6.17 取消；Logo 只在程式開啟/離開時出現）
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            // 主視窗被帶到前景且主畫面頁簽為目前頁簽：Hint 直接關閉。
            if (Visible && WindowState != FormWindowState.Minimized)
                CloseHintForMainTab();
        }

        private void HideToTray(bool showTip)
        {
            trayIcon.Visible = true;
            Hide();
            ShowInTaskbar = false;
            // 縮小主畫面不顯示 Logo（v3.6.17 取消）
            if (showTip)
            {
                try
                {
                    trayIcon.ShowBalloonTip(2500, "AI-translator",
                        "已縮小到功能列（系統匣）。雙擊圖示還原，右鍵圖示可暫停監控或結束；剪貼簿監控仍依主畫面設定運作。",
                        ToolTipIcon.Info);
                }
                catch { }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (WindowState == FormWindowState.Minimized)
            {
                EndHintSettingsPause();
                if (settings.AutoMinimizeToTray)
                    HideToTray(false); // 縮小不顯示 Logo
            }
            else if (Visible)
            {
                CloseHintForMainTab(); // 從最小化還原且停在主畫面：Hint 直接關閉
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!Visible) EndHintSettingsPause();
            else CloseHintForMainTab(); // 主視窗顯示且停在主畫面：Hint 直接關閉
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!explicitExit && settings.AutoMinimizeToTray
                && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray(true);
                return;
            }
            if (e.CloseReason == CloseReason.WindowsShutDown
                || e.CloseReason == CloseReason.TaskManagerClosing)
                Program.SuppressFarewellSplash = true;
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            MonitorCursorIndicator.Restore(); // 程式正常結束移除 T 圈圈覆蓋層（系統游標未被改變）
            RemoveSelectionHook(); // 程式結束卸載框選 hook，不殘留
            if (selectionCopyTimer != null) selectionCopyTimer.Dispose();
            if (selectionHookWatchdogTimer != null) selectionHookWatchdogTimer.Dispose();
            if (monitorHotkeyRegistered)
            {
                try { UnregisterHotKey(Handle, MonitorHotkeyId); } catch { }
                monitorHotkeyRegistered = false;
            }
            DismissHint(false);
            if (debounceTimer != null) debounceTimer.Dispose();
            if (hintTimer != null) hintTimer.Dispose();
            speech.Dispose();
            if (hintForm != null) hintForm.Dispose();
            if (trayIcon != null)
            {
                trayIcon.Visible = false;
                trayIcon.Dispose();
            }
            base.OnFormClosed(e);
        }

        // 開機自動啟用：HKCU Run，名稱 AI-translator；一律清掉舊名 AITranslator 避免重複啟動。
        // 回傳 null 表示成功，否則錯誤訊息。
        private string ApplyAutoStart(bool enable)
        {
            try
            {
                using (RegistryKey runKey = Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (runKey == null) return "無法開啟登錄機碼 Run。";
                    runKey.DeleteValue("AITranslator", false); // 舊版註冊，避免兩支一起啟動
                    if (enable)
                    {
                        string exePath = Application.ExecutablePath;
                        runKey.SetValue("AI-translator", "\"" + exePath + "\"");
                    }
                    else
                    {
                        runKey.DeleteValue("AI-translator", false);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        private void SetStatus(string text, bool isError)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(delegate { SetStatus(text, isError); }));
                return;
            }
            lblStatus.Text = text;
            lblStatus.ForeColor = isError ? Color.Firebrick : Color.DarkSlateGray;
            if (isError && !string.IsNullOrWhiteSpace(text))
            {
                string t = text;
                string category =
                    (t.Contains("語音") || t.Contains("Piper") || t.Contains("朗讀")
                        || t.Contains("發音")) ? "voice"
                    : (t.Contains("翻譯") || t.Contains("引擎") || t.Contains("API Key")
                        || t.Contains("額度") || t.Contains("請求限制")) ? "translation"
                    : "program";
                AppLog.Error(category, "status: " + t);
            }
        }

        // INI 既有自訂模型不在下拉清單時，保留為選項不覆蓋（v3.6.33）。
        private void EnsureGeminiModelOption(string model)
        {
            string value = (model ?? "").Trim();
            if (value.Length == 0 || cmbGeminiModel == null) return;
            foreach (object item in cmbGeminiModel.Items)
                if (string.Equals(item as string, value, StringComparison.OrdinalIgnoreCase))
                    return;
            cmbGeminiModel.Items.Add(value);
        }

        private void SyncUiFromSettings()
        {
            loadingUi = true;
            try
            {
                chkAutoStart.Checked = settings.AutoStart;
                chkAutoMinimize.Checked = settings.AutoMinimizeToTray;
                chkStartMinimized.Checked = settings.StartMinimizedToTray;
                numLogoSeconds.Value = Settings.NormalizeLogoDisplaySeconds(settings.LogoDisplaySeconds);
                chkSelectionAutoCopy.Checked = settings.SelectionAutoCopy;
                chkShowCursorBadge.Checked = settings.ShowCursorBadge;
                chkMonitor.Checked = settings.MonitorClipboard;
                string engine = Settings.NormalizeEngine(settings.Engine);
                cmbEngine.SelectedIndex = engine == "Gemini" ? 1 : (engine == "LibreTranslate" ? 2 : 0);
                // Key 欄位密碼遮罩：解密後填入密碼框，不以明文存 INI。
                txtGeminiKey.Text = settings.DecryptGeminiApiKey();
                EnsureGeminiModelOption(settings.GeminiModel);
                cmbGeminiModel.Text = settings.GeminiModel;
                txtLibreEndpoint.Text = settings.LibreEndpoint;
                txtLibreKey.Text = settings.DecryptLibreApiKey();
                txtMonitorHotkey.Text = string.IsNullOrWhiteSpace(settings.Hotkey) ? "Ctrl+`" : settings.Hotkey;
                numHintSeconds.Value = Settings.NormalizeHintDisplaySeconds(settings.HintDisplaySeconds);
                trkHintOpacity.Value = Settings.NormalizeHintOpacityPercent(settings.HintOpacityPercent);
                lblHintOpacityValue.Text = "不透明度 " + settings.HintOpacityPercent + "%";
            }
            finally
            {
                loadingUi = false;
            }
            UpdateEngineFieldEnabled();
            loadingUi = true;
            try { SyncPiperUiFromSettings(); SyncOcrUiFromSettings(); } finally { loadingUi = false; }
            UpdateVoiceEngineFieldEnabled();
            ApplyVoiceSettingsToSpeech();
            if (voiceDropdownsLoaded) PopulateVoiceDropdowns(true);
            if (trayMonitorItem != null) trayMonitorItem.Checked = settings.MonitorClipboard;
            UpdateTrayToolTip();
            UpdateMonitorHint();
            UpdateTrayVisibility();
        }

        private void UpdateMonitorHint()
        {
            lblMonitorHint.Text = settings.MonitorClipboard
                ? "監控開啟：複製" + (settings.SelectionAutoCopy ? "或框選" : "")
                    + "純文字自動送 " + Translator.EngineName(settings) + " 翻譯，敏感內容請先取消監控。"
                : "監控已暫停：複製或框選不會自動翻譯，可用下方按鈕手動翻譯。";
        }

        private void SetMonitorEnabled(bool enabled, bool save)
        {
            bool changed = settings.MonitorClipboard != enabled;
            settings.MonitorClipboard = enabled;
            loadingUi = true;
            chkMonitor.Checked = enabled;
            loadingUi = false;
            if (trayMonitorItem != null) trayMonitorItem.Checked = enabled;
            UpdateTrayToolTip(); // 切換監控同步系統匣提示版本/狀態（v3.6.34）
            UpdateMonitorHint();
            UpdateSelectionHook(); // 暫停監控時卸載框選 hook，不殘留
            bool cursorOk = MonitorCursorIndicator.Apply(enabled, settings.ShowCursorBadge);
            if (save) settings.Save();
            // 啟用/關閉監控顯示狀態 Logo（主畫面勾選/快速鍵/系統匣皆經此路徑）；
            // 啟動初始化前不顯示，避免與開啟 Logo 疊加重複；狀態未變不重跳。
            if (changed && startupInitialized)
                SplashForm.ShowMonitorStatus(enabled, settings.LogoDisplaySeconds);
            if (!cursorOk)
            {
                SetStatus(enabled
                    ? "監控已啟用，但游標旁 T 圈圈覆蓋層顯示失敗；監控功能不受影響，系統游標未被改變。"
                    : "監控已暫停，但游標旁 T 圈圈覆蓋層隱藏失敗；系統游標未被改變。", true);
                return;
            }
            SetStatus(enabled
                ? "監控已啟用：複製" + (settings.SelectionAutoCopy ? "或框選" : "")
                    + "純文字即自動翻譯"
                    + (settings.ShowCursorBadge
                        ? "；游標旁顯示 T 圈圈（系統游標不改變）。"
                        : "；T 圈圈已關閉（覆蓋層未建立）。")
                : "監控已暫停：複製或框選不會自動翻譯；游標旁 T 圈圈已隱藏。", false);
        }

        // 語音引擎欄位啟用邏輯（v3.6.19）：語音引擎區塊在「翻譯引擎與金鑰」上方；
        // 選 Windows 語音時 Piper 控制（語音選擇/下載語音包/資訊）全部 Disabled，
        // Windows 語音設定（中/英/日下拉、重新偵測、開啟 Windows 語音設定）啟用；
        // 選 Piper 時反之。發音測試按鈕測目前引擎，兩邊皆可用。
        // Disabled 只影響操作，不清除已下載語音包或已選設定；下載中的按鈕維持停用。
        private void UpdateVoiceEngineFieldEnabled()
        {
            bool piperEnabled =
                Settings.NormalizeVoiceEngine(settings.VoiceEngine) == "Piper";
            foreach (Control control in piperSettingControls)
            {
                Button button = control as Button;
                control.Enabled = piperEnabled
                    && (button == null || !piperDownloadingButtons.Contains(button));
            }
            foreach (Control control in windowsVoiceSettingControls)
                control.Enabled = !piperEnabled;
        }

        // 翻譯引擎欄位啟用邏輯（v3.6.19）：選 MyMemory 時 Gemini 與 Libre 欄位全部
        // Disabled；選 Gemini 時 Libre Disabled；選 Libre 時 Gemini Disabled。
        // Disabled 只影響編輯（灰色），不清除已填的 Key/endpoint 值。
        private void UpdateEngineFieldEnabled()
        {
            string engine = Settings.NormalizeEngine(settings.Engine);
            bool geminiEnabled = engine == "Gemini";
            bool libreEnabled = engine == "LibreTranslate";
            if (txtGeminiKey != null) txtGeminiKey.Enabled = geminiEnabled;
            if (cmbGeminiModel != null) cmbGeminiModel.Enabled = geminiEnabled;
            if (txtLibreEndpoint != null) txtLibreEndpoint.Enabled = libreEnabled;
            if (txtLibreKey != null) txtLibreKey.Enabled = libreEnabled;
            if (lblGeminiKey != null) lblGeminiKey.Enabled = geminiEnabled;
            if (lblGeminiModel != null) lblGeminiModel.Enabled = geminiEnabled;
            if (lblLibreEndpoint != null) lblLibreEndpoint.Enabled = libreEnabled;
            if (lblLibreKey != null) lblLibreKey.Enabled = libreEnabled;
        }

        private string EngineFromUi()
        {
            if (cmbEngine.SelectedIndex == 1) return "Gemini";
            if (cmbEngine.SelectedIndex == 2) return "LibreTranslate";
            return "MyMemory";
        }

        private void ReadEngineSettingsFromUi()
        {
            settings.Engine = EngineFromUi();
            settings.SetGeminiApiKey(txtGeminiKey.Text.Trim());
            settings.GeminiModel = cmbGeminiModel.Text.Trim();
            if (settings.GeminiModel.Length == 0) settings.GeminiModel = "gemini-3.5-flash-lite";
            settings.LibreEndpoint = txtLibreEndpoint.Text.Trim();
            settings.SetLibreApiKey(txtLibreKey.Text.Trim());
        }

        private bool ApplyHotkeyFromUi()
        {
            string hotkeyText = txtMonitorHotkey.Text.Trim();
            if (hotkeyText.Length == 0) hotkeyText = "Ctrl+`";
            uint mods, vk;
            if (!TryParseHotkey(hotkeyText, out mods, out vk))
            {
                SetStatus("監控開關快速鍵格式不正確（需至少一個 Ctrl/Alt/Shift/Win + 主鍵，如 Ctrl+` 或 Ctrl+Alt+M），未寫入 INI，維持 " + settings.Hotkey + "。", true);
                txtMonitorHotkey.Text = settings.Hotkey;
                return false;
            }
            string normalized = NormalizeHotkey(mods, vk);
            if (!RegisterMonitorHotkey(normalized, true))
            {
                SetStatus("快速鍵 " + normalized + " 已被其他程式占用，已保留舊快速鍵 " + registeredMonitorHotkey + "，未寫入 INI，請換一組再試。", true);
                txtMonitorHotkey.Text = settings.Hotkey;
                return false;
            }
            settings.Hotkey = normalized;
            txtMonitorHotkey.Text = normalized;
            settings.Save();
            return true;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == SingleInstance.WmShowExisting)
            {
                // 第二次啟動通知：把既有視窗喚回前景（縮在系統匣/最小化也會還原顯示）
                try { RestoreFromTray(); } catch { }
                return;
            }
            if (m.Msg == WM_CLIPBOARDUPDATE)
            {
                // Ctrl+C 優先／WM_COPY 備援備份還原期間：抑制監控，
                // 不把讀到的選取文字或還原的原內容誤觸發翻譯。
                if (DateTime.UtcNow <= suppressClipboardMonitorUntil)
                {
                    if (debounceTimer != null) debounceTimer.Stop();
                    base.WndProc(ref m);
                    return;
                }
                // 剪貼簿有變化：去抖動後再判斷是否為純文字並翻譯
                if (settings.MonitorClipboard)
                {
                    debounceTimer.Stop();
                    debounceTimer.Start();
                }
                base.WndProc(ref m);
                return;
            }
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == MonitorHotkeyId)
            {
                // 監控開關快速鍵：開關是否監控剪貼簿
                SetMonitorEnabled(!settings.MonitorClipboard, true);
                return;
            }
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == EscHotkeyId)
            {
                // Hint 顯示期間的暫時 Esc：關閉 Hint 並把譯文放入剪貼簿（抑制監控，不再次翻譯）
                DismissHint(true);
                return;
            }
            base.WndProc(ref m);
        }

        // ---------- 剪貼簿監控 ----------
        private void OnClipboardDebounced()
        {
            if (!settings.MonitorClipboard) return;
            // Ctrl+C 優先／WM_COPY 備援備份還原抑制期內不處理
            if (DateTime.UtcNow <= suppressClipboardMonitorUntil) return;
            string text;
            if (!TryReadClipboardPureText(out text)) return; // 非純文字/空白：不處理、不打擾

            // 程式自己放入的譯文（Esc/複製譯文按鈕）：抑制監控，絕不再次翻譯，避免無限循環
            if (selfCopiedText != null && text == selfCopiedText
                && DateTime.Now <= suppressUntil)
            {
                return;
            }

            HandleIncomingText(text.Trim());
        }

        // 剪貼簿複製與框選五策略讀取共用：去重、翻譯中只留最新、顯示 Hint
        private void HandleIncomingText(string trimmed)
        {
            if (string.IsNullOrEmpty(trimmed)) return;

            // 網址與路徑去除（v3.6.43/v3.6.44）：先去除內文網址與檔案
            // 路徑，去除後為空值不理會（不跳 Hint、不打 API）；
            // 有文字內容才翻譯剩餘文字。
            string stripped = UrlStripper.StripUrlsAndPaths(trimmed);
            if (stripped.Length == 0)
            {
                SelectionLog("skip: only-urls-paths len=" + trimmed.Length);
                return;
            }

            // 快取命中（含同一內容再次圈選/複製）：立即顯示 Hint，不重打 API（v3.6.29）
            // 快取以去除網址/路徑後的文字為鍵；原文區保留原稿（含網址/路徑）。
            TranslateResult cached;
            if (TryGetCachedResult(stripped, out cached))
            {
                translateGeneration++; // 作廢進行中的舊翻譯（最新內容優先）
                translating = false;
                lastProcessedText = stripped;
                cached.Original = trimmed; // 原稿保留原稿（含網址/路徑）
                lastResult = cached;
                txtOriginal.Text = trimmed;
                mainSegmentMarks = FormatUtil.FillResult(rtbTranslation, cached, true);
                PositionMainSpeakerButtons();
                lastCopyText = cached.CopyText ?? "";
                btnCopyResult.Enabled = !string.IsNullOrWhiteSpace(lastCopyText);
                SetStatus("已顯示快取譯文（相同內容不重複請求）。Hint 在滑鼠旁，按 Esc 把譯文放入剪貼簿。", false);
                ShowHintForResult(cached);
                return;
            }
            // 最新內容優先：翻譯中又圈選/複製新內容，直接開始新翻譯，
            // 舊結果以世代序號丟棄，不再等舊的全部翻完（v3.6.29）。
            StartTranslate(trimmed, true);
        }

        // 僅純文字才回傳 true（圖片/檔案/音訊/混合/空白都不處理）
        private bool TryReadClipboardPureText(out string text)
        {
            text = null;
            try
            {
                bool hasText = Clipboard.ContainsText();
                bool hasNonText = Clipboard.ContainsImage()
                    || Clipboard.ContainsFileDropList()
                    || Clipboard.ContainsAudio();
                if (!hasText || hasNonText) return false;
                text = Clipboard.GetText();
                return !string.IsNullOrWhiteSpace(text);
            }
            catch
            {
                return false; // 剪貼簿被其他程式占用等：這次跳過
            }
        }

        private void TranslateClipboardManually()
        {
            string text;
            if (!TryReadClipboardPureText(out text))
            {
                SetStatus("剪貼簿內容不是純文字（或為空白），不進行翻譯。請先複製純文字內容。", true);
                return;
            }
            // 手動按鈕不受「同一內容」去重限制，強制重翻
            lastProcessedText = null;
            StartTranslate(text, false, true); // 手動強制重翻，略過快取
        }

        // 把譯文放入剪貼簿並抑制監控：這次放入不會觸發再次翻譯
        private bool CopyToClipboardSuppressed(string text)
        {
            try
            {
                selfCopiedText = text;
                suppressUntil = DateTime.Now.AddSeconds(2);
                Clipboard.SetText(text);
                return true;
            }
            catch (Exception ex)
            {
                SetStatus("複製到剪貼簿失敗：" + ex.Message, true);
                return false;
            }
        }

        // ---------- Hint 與 Esc ----------
        private void ShowHintForResult(TranslateResult result)
        {
            DismissHint(false);
            hintIsPreview = false;
            hintForm.SetOpacityPercent(settings.HintOpacityPercent);
            hintForm.ShowResult(result);
            RegisterEscHotkey();
            ResetHintCountdown(true);
        }

        private void ShowHintMessage(string title, string message)
        {
            DismissHint(false);
            hintIsPreview = false;
            hintForm.SetOpacityPercent(settings.HintOpacityPercent);
            hintForm.ShowMessage(title, message);
            RegisterEscHotkey();
            ResetHintCountdown(true);
        }

        // ---------- 調整透明度/顯示時間：Hint 不關閉、即時反映、無 Hint 時預覽 ----------
        private string HintPreviewMessage()
        {
            int opacity = Settings.NormalizeHintOpacityPercent(settings.HintOpacityPercent);
            int seconds = Settings.NormalizeHintDisplaySeconds(settings.HintDisplaySeconds);
            return "這是預覽 Hint：調整背景透明度與顯示時間時不會自動關閉，效果即時反映在這裡。\n"
                + "目前不透明度 " + opacity + "%（透明度 " + (100 - opacity) + "%），顯示時間：" + seconds + " 秒。\n"
                + "右上角 ✕ 左邊顯示倒數；滑鼠在 Hint 內時取消倒數與最長 10 秒上限，離開 Hint 範圍後重新完整倒數且靜止也繼續。"
                + "按 Esc 或點 ✕ 關閉預覽，不會放入剪貼簿、不觸發翻譯。";
        }

        private void ShowHintPreview()
        {
            ShowHintPreview(false);
        }

        private void ShowHintPreview(bool nearMainWindow)
        {
            hintIsPreview = true;
            hintForm.SetOpacityPercent(settings.HintOpacityPercent);
            // 調整透明度時預覽 Hint 貼主程式視窗邊框，不停留在螢幕邊框。
            if (nearMainWindow)
                hintForm.ShowMessageNearWindow("Hint 預覽", HintPreviewMessage(), Bounds);
            else
                hintForm.ShowMessage("Hint 預覽", HintPreviewMessage());
            RegisterEscHotkey();
            ResetHintCountdown(true); // 調整中由 tick 暫停倒數與 10 秒上限
        }

        // 預覽內容隨調整即時更新（目前值）；真譯文 Hint 不改內容，只套用透明度。
        private void RefreshHintPreview()
        {
            if (hintForm == null || !hintForm.Visible || !hintIsPreview) return;
            hintForm.SetOpacityPercent(settings.HintOpacityPercent);
            hintForm.UpdateMessageInPlace("Hint 預覽", HintPreviewMessage());
        }

        // 開始調整（滑桿拖動/數值改變）：暫停逾時計時，Hint 不自動關閉；
        // 目前沒有 Hint 顯示時，顯示預覽 Hint 讓使用者即時看到效果。
        private void BeginHintAdjusting(bool isOpacity)
        {
            if (isOpacity) adjustingHintOpacity = true;
            else adjustingHintSeconds = true;
            hintLastAdjustUtc = DateTime.UtcNow; // 調整暫停租約起算
            PauseHintCountdownClock();
            if (hintForm == null) return;
            if (!hintForm.Visible) ShowHintPreview(isOpacity);
            else
            {
                // 調整透明度時把 Hint 移到主程式畫面邊框旁，不停留在螢幕邊框。
                if (isOpacity) hintForm.MoveNearWindow(Bounds);
                RefreshHintPreview();
            }
        }

        // 調整結束（放開滑桿/離開控制項）：倒數恢復（接續剩餘秒數，不重置）；
        // 調整期間倒數與 10 秒上限都暫停，結束後上限接續計算。
        private void EndHintAdjusting(bool isOpacity)
        {
            if (isOpacity)
            {
                if (!adjustingHintOpacity) return;
                adjustingHintOpacity = false;
            }
            else
            {
                if (!adjustingHintSeconds) return;
                adjustingHintSeconds = false;
            }
            if (HintAdjusting) return; // 另一項還在調整
            if (hintSettingsPause) { PauseHintCountdownClock(); return; }
            // 調整結束、離開設定控制項：倒數恢復並啟動，之後滑鼠靜止也繼續
            // 減少；滑鼠回到 Hint 內則取消倒數，離開後重新完整倒數。
            hintFocusLost = true;
            PauseHintCountdownClock();
        }

        // Hint 顯示計時（v3.6.8 hover 取消倒數狀態機）：
        // 根因：舊版暫停旗標（調整中/齒輪設定/發音/拖曳）只靠事件清除，任一旗標
        // 殘留（例如調整秒數後直接最小化、齒輪開設定後點回其他程式）就讓倒數與
        // 10 秒上限永久暫停；且失去焦點/hover 離開會反覆重置完整秒數，使用者
        // 移動/點擊中倒數永遠回滿。新版原則：
        // - 暫停與否每 tick 依「實際狀態」重新判定，不信任殘留旗標：滑鼠是否在
        //   Hint 內（座標）、speech.IsSpeaking、hintForm.IsDragging、設定畫面是否
        //   真的是前景且控制項真的在調整（聚焦/按住滑桿/2 秒內剛調整）。旗標與
        //   實際狀態不符時當場清除，絕不卡住。
        // - 滑鼠在 Hint 範圍內：取消倒數與最長 10 秒上限，剩餘秒數回復完整
        //   設定秒數並顯示完整秒數，Hint 不自動關閉，直到滑鼠離開 Hint 範圍。
        // - 滑鼠離開 Hint 範圍：重新開始完整設定秒數倒數（10 秒上限亦重新起算），
        //   之後每 tick 持續減少：滑鼠靜止、再點擊、再切換視窗都不重置秒數；
        //   再移入 Hint 再次取消，離開再重新完整倒數。
        // - 尚未進入 Hint 且滑鼠在外靜止時剩餘秒數不減少，但最長 10 秒上限
        //   照常計算；滑鼠在 Hint 外一移動（或點 Hint 外/切換前景）即啟動倒數。
        // - 發音中/拖曳中/實際調整中/齒輪設定為前景期間：倒數與上限都暫停，
        //   結束後接續剩餘秒數恢復（若滑鼠在 Hint 內則依 hover 取消規則）。
        private void ResetHintCountdown(bool resetMax)
        {
            int seconds = Settings.NormalizeHintDisplaySeconds(settings.HintDisplaySeconds);
            hintRemainingMs = seconds * 1000.0;
            if (resetMax || hintMaxRemainingMs <= 0) hintMaxRemainingMs = 10000.0;
            hintLastTickUtc = DateTime.UtcNow;
            hintLastCursorPosition = Cursor.Position;
            if (resetMax)
            {
                // 新 Hint：倒數尚未啟動，以目前前景視窗為基準偵測切換；
                // 若滑鼠一開始就在 Hint 內，tick 會取消倒數直到離開。
                hintFocusLost = false;
                hintOutsideClickPending = false;
                hintForegroundRoot = ForegroundRootWindow();
                hintWasInside = hintForm != null && hintForm.Visible
                    && hintForm.IsCursorInsideHint();
                hintHovering = hintWasInside;
            }
            UpdateHintCountdownLabel();
            EnsureHintTimerRunning();
        }

        // 計時器生命週期：Hint 顯示期間計時器必須運轉；任何狀態切換都呼叫此處
        // 自我修復（舊版計時器若被停掉，沒有任何路徑會重啟）。
        private void EnsureHintTimerRunning()
        {
            if (hintTimer != null && hintForm != null && hintForm.Visible)
            {
                if (!hintTimer.Enabled) hintTimer.Start();
                UpdateSelectionHook(); // 確保點擊 Hint 外的偵測 hook 已安裝
            }
        }

        private static IntPtr ForegroundRootWindow()
        {
            try
            {
                IntPtr foreground = GetForegroundWindow();
                if (foreground == IntPtr.Zero) return IntPtr.Zero;
                IntPtr root = GetAncestor(foreground, GA_ROOT);
                return root != IntPtr.Zero ? root : foreground;
            }
            catch
            {
                return IntPtr.Zero;
            }
        }

        // 設定畫面是否真的在前景操作中：主視窗可見、未最小化、停在設定頁簽，
        // 且前景根視窗就是主視窗。齒輪設定/調整暫停只在此成立時有效；
        // 使用者點回其他程式視窗後暫停自動失效，倒數恢復。
        private bool SettingsUiActive()
        {
            return Visible && WindowState != FormWindowState.Minimized
                && tabs != null && tabSettings != null && tabs.SelectedTab == tabSettings
                && IsHandleCreated && ForegroundRootWindow() == Handle;
        }

        private void PauseHintCountdownClock()
        {
            // 狀態切換時重置量測基準，避免暫停期間被算進下一 tick。
            hintLastTickUtc = DateTime.UtcNow;
            hintLastCursorPosition = Cursor.Position;
            UpdateHintCountdownLabel();
            EnsureHintTimerRunning();
        }

        private void StopHintTimer()
        {
            hintRemainingMs = 0;
            hintMaxRemainingMs = 0;
            hintFocusLost = false;
            hintOutsideClickPending = false;
            hintForegroundRoot = IntPtr.Zero;
            hintWasInside = false;
            hintHovering = false;
            if (hintTimer != null) hintTimer.Stop();
        }

        private void UpdateHintCountdownLabel()
        {
            if (hintForm == null) return;
            int seconds = (int)Math.Ceiling(Math.Max(0, hintRemainingMs) / 1000.0);
            if (seconds < 1 && hintForm.Visible) seconds = 1;
            hintForm.SetCountdownSeconds(seconds);
        }

        // 滑鼠在 Hint 範圍內：取消倒數與最長 10 秒上限。剩餘秒數回復完整
        // 設定秒數（倒數數字顯示完整秒數、不減少），Hint 不自動關閉，
        // 直到滑鼠離開 Hint 範圍才重新完整倒數。
        private void CancelHintCountdownForHover()
        {
            int seconds = Settings.NormalizeHintDisplaySeconds(settings.HintDisplaySeconds);
            hintRemainingMs = seconds * 1000.0;
            hintMaxRemainingMs = 10000.0;
            hintFocusLost = false;
            hintOutsideClickPending = false;
            hintLastTickUtc = DateTime.UtcNow;
            hintLastCursorPosition = Cursor.Position;
            UpdateHintCountdownLabel();
            EnsureHintTimerRunning();
        }

        // 滑鼠離開 Hint 範圍：重新開始完整設定秒數倒數（10 秒上限亦重新
        // 起算），之後依失去焦點規則持續倒數到關閉，滑鼠靜止也繼續。
        private void RestartHintCountdownAfterHoverLeave()
        {
            int seconds = Settings.NormalizeHintDisplaySeconds(settings.HintDisplaySeconds);
            hintRemainingMs = seconds * 1000.0;
            hintMaxRemainingMs = 10000.0;
            hintFocusLost = true;
            hintOutsideClickPending = false;
            hintLastTickUtc = DateTime.UtcNow;
            hintLastCursorPosition = Cursor.Position;
            UpdateHintCountdownLabel();
            EnsureHintTimerRunning();
        }

        private void OnHintTimerTick(object sender, EventArgs e)
        {
            if (hintForm == null || !hintForm.Visible)
            {
                if (hintTimer != null) hintTimer.Stop();
                return;
            }
            DateTime now = DateTime.UtcNow;
            double elapsedMs = (now - hintLastTickUtc).TotalMilliseconds;
            if (elapsedMs < 0) elapsedMs = 0;
            if (elapsedMs > 1000) elapsedMs = 1000; // 系統忙碌/休眠後不一次跳完
            hintLastTickUtc = now;

            Point cursor = Cursor.Position;
            bool mouseMoved = cursor != hintLastCursorPosition;
            hintLastCursorPosition = cursor;

            // Hover 取消倒數（最高優先）：滑鼠在 Hint 範圍內時取消倒數與
            // 最長 10 秒上限，數字顯示完整秒數，Hint 不自動關閉；滑鼠離開
            // Hint 範圍的轉換當下重新開始完整設定秒數倒數。
            bool inside = hintForm.IsCursorInsideHint();
            bool wasInside = hintWasInside;
            hintHovering = inside;
            hintWasInside = inside;
            if (inside)
            {
                CancelHintCountdownForHover();
                return;
            }
            if (wasInside)
            {
                RestartHintCountdownAfterHoverLeave();
                return; // 本 tick 只起算，下一 tick 起每 100ms 持續減少
            }

            // 啟動倒數的事件（只啟動、不重置秒數、不中斷本 tick）：
            // 點擊 Hint 以外、切換前景視窗。
            if (hintOutsideClickPending)
            {
                hintOutsideClickPending = false;
                hintFocusLost = true;
            }
            IntPtr foregroundRoot = ForegroundRootWindow();
            if (foregroundRoot != IntPtr.Zero)
            {
                if (hintForegroundRoot != IntPtr.Zero && foregroundRoot != hintForegroundRoot)
                    hintFocusLost = true;
                hintForegroundRoot = foregroundRoot;
            }

            // 暫停判定：全部依實際狀態，殘留旗標當場清除，絕不卡住倒數。
            // （滑鼠在 Hint 內的 hover 取消已在上方處理並 return。）
            bool speaking = speech.IsSpeaking;
            hintSpeaking = speaking;
            bool dragging = hintForm.IsDragging;
            hintDragging = dragging;
            bool settingsActive = SettingsUiActive();
            bool adjusting = false;
            if (HintAdjusting)
            {
                bool controlActive =
                    (adjustingHintOpacity && trkHintOpacity != null
                        && (trkHintOpacity.Focused
                            || (Control.MouseButtons & MouseButtons.Left) != 0))
                    || (adjustingHintSeconds && numHintSeconds != null
                        && numHintSeconds.Focused);
                bool recent = (now - hintLastAdjustUtc).TotalMilliseconds < 2000;
                adjusting = settingsActive && (controlActive || recent);
                if (!adjusting)
                {
                    // 調整旗標殘留（調整後最小化/切換視窗/鍵盤調整未離開欄位等）：
                    // 清除並啟動倒數，之後的 Hint 不再被舊旗標卡住。
                    adjustingHintOpacity = false;
                    adjustingHintSeconds = false;
                    hintFocusLost = true;
                }
            }
            bool settingsPause = false;
            if (hintSettingsPause)
            {
                settingsPause = settingsActive;
                if (!settingsPause)
                {
                    // 齒輪設定已不是前景（點回其他程式/最小化等）：暫停失效，倒數啟動。
                    hintSettingsPause = false;
                    hintFocusLost = true;
                }
            }

            // 發音中/拖曳中/實際調整中/齒輪設定為前景：倒數與 10 秒上限都暫停。
            if (speaking || dragging || adjusting || settingsPause)
            {
                UpdateHintCountdownLabel();
                return;
            }

            // 最長顯示 10 秒：滑鼠在 Hint 外靜止時照常計算上限；
            // hover 在 Hint 內時已於上方取消上限，直到離開才重新起算。
            hintMaxRemainingMs -= elapsedMs;
            if (hintMaxRemainingMs <= 0)
            {
                DismissHint(false); // 到最長顯示時間，只關閉、不放譯文到剪貼簿
                return;
            }

            // 滑鼠在 Hint 外一移動即啟動倒數；啟動後每 tick 持續減少，
            // 滑鼠靜止、再點擊、再切換視窗都不重置，必定在設定秒數到時關閉。
            if (mouseMoved) hintFocusLost = true;
            if (hintFocusLost)
            {
                hintRemainingMs -= elapsedMs;
                if (hintRemainingMs <= 0)
                {
                    DismissHint(false); // 倒數結束，只關閉、不放譯文到剪貼簿
                    return;
                }
            }
            // 尚未啟動且滑鼠靜止：剩餘秒數停住（10 秒上限仍會關閉）。
            UpdateHintCountdownLabel();
        }

        private void OnHintHoverChanged(bool inside)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(delegate { OnHintHoverChanged(inside); }));
                return;
            }
            if (hintForm == null || !hintForm.Visible)
            {
                // Hint 隱藏時 HintForm 也會送出離開事件：只清狀態，
                // 不可重新起算倒數或重啟計時器。
                hintHovering = false;
                hintWasInside = false;
                return;
            }
            bool wasInside = hintWasInside;
            hintHovering = inside;
            hintWasInside = inside;
            if (inside)
            {
                // 進入 Hint 範圍：取消倒數與 10 秒上限，顯示完整秒數。
                CancelHintCountdownForHover();
            }
            else if (wasInside)
            {
                // 離開 Hint 範圍：重新開始完整設定秒數倒數。
                RestartHintCountdownAfterHoverLeave();
            }
            else
            {
                hintFocusLost = true;
                EnsureHintTimerRunning();
            }
        }

        private void OnHintDraggingChanged(bool dragging)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(delegate { OnHintDraggingChanged(dragging); }));
                return;
            }
            hintDragging = dragging;
            if (!dragging && hintForm != null && hintForm.Visible)
                hintFocusLost = !hintForm.IsCursorInsideHint(); // 放開在 Hint 內由 hover 取消倒數、在外啟動倒數
            PauseHintCountdownClock(); // 重置量測基準並確保計時器運轉
        }

        private void OnSpeechSpeakingChanged(bool speaking)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(delegate { OnSpeechSpeakingChanged(speaking); }));
                return;
            }
            hintSpeaking = speaking;
            if (!speaking) hintFocusLost = true; // 播完倒數恢復；滑鼠仍在 Hint 內時由 hover 取消倒數
            PauseHintCountdownClock();
        }

        // ---------- 監控開關快速鍵（設定區可自訂，預設 Ctrl+`） ----------
        private void ToggleRecordHotkey()
        {
            recordingHotkey = !recordingHotkey;
            btnRecordHotkey.Text = recordingHotkey ? "請按組合鍵…（Esc 取消）" : "錄製快速鍵";
            if (recordingHotkey)
            {
                // 錄製期間先解除全域快速鍵，避免按到舊組合誤觸開關
                if (monitorHotkeyRegistered)
                {
                    try { UnregisterHotKey(Handle, MonitorHotkeyId); } catch { }
                    monitorHotkeyRegistered = false;
                }
                Activate();
                btnRecordHotkey.Focus(); // Edit 已 Disabled，焦點放按鈕，靠 KeyPreview 攔截
                txtMonitorHotkey.Text = "請按組合鍵…";
                SetStatus("錄製中：直接按想要的組合鍵（至少一個 Ctrl/Alt/Shift/Win），按下的組合鍵會顯示在欄位上，Esc 取消。", false);
            }
            else
            {
                txtMonitorHotkey.Text = settings.Hotkey;
                RegisterMonitorHotkey(settings.Hotkey, false);
            }
        }

        // v3.6.25：錄製時以 ProcessCmdKey 優先攔截（焦點在按鈕/下拉/設定頁都抓得到，
        // 也避免 Space/Enter 誤觸按鈕 Click 把錄製狀態切掉）；KeyDown 為備援，兩者共用處理。
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (recordingHotkey)
            {
                Keys keyCode = keyData & Keys.KeyCode;
                bool ctrl = (keyData & Keys.Control) == Keys.Control;
                bool alt = (keyData & Keys.Alt) == Keys.Alt;
                bool shift = (keyData & Keys.Shift) == Keys.Shift;
                HandleRecordHotkeyKey(keyCode, ctrl, alt, shift);
                return true; // 已處理，不再往下傳（不觸發按鈕/選單）
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OnFormKeyDownRecordHotkey(object sender, KeyEventArgs e)
        {
            if (!recordingHotkey) return;
            e.Handled = true;
            e.SuppressKeyPress = true;
            HandleRecordHotkeyKey(e.KeyCode, e.Control, e.Alt, e.Shift);
        }

        private void HandleRecordHotkeyKey(Keys keyCode, bool ctrl, bool alt, bool shift)
        {
            if (!recordingHotkey) return;
            if (keyCode == Keys.Escape)
            {
                recordingHotkey = false;
                btnRecordHotkey.Text = "錄製快速鍵";
                txtMonitorHotkey.Text = settings.Hotkey;
                RegisterMonitorHotkey(settings.Hotkey, false);
                SetStatus("已取消錄製快速鍵，維持 " + settings.Hotkey + "。", false);
                return;
            }
            if (keyCode == Keys.ControlKey || keyCode == Keys.Menu
                || keyCode == Keys.ShiftKey || keyCode == Keys.LWin || keyCode == Keys.RWin)
            {
                // 只按修飾鍵：即時顯示已按下的修飾鍵，等主鍵
                string preview = "";
                if (ctrl) preview += "Ctrl+";
                if (alt) preview += "Alt+";
                if (shift) preview += "Shift+";
                if (keyCode == Keys.LWin || keyCode == Keys.RWin) preview += "Win+";
                txtMonitorHotkey.Text = preview + "…";
                return;
            }
            uint mods = 0;
            if (ctrl) mods |= MOD_CONTROL;
            if (alt) mods |= MOD_ALT;
            if (shift) mods |= MOD_SHIFT;
            try { if ((GetAsyncKeyState(0x5B) & 0x8000) != 0 || (GetAsyncKeyState(0x5C) & 0x8000) != 0) mods |= MOD_WIN; } catch { }
            uint vk = VkFromKeys(keyCode);
            if (mods == 0 || vk == 0)
            {
                SetStatus("快速鍵需至少一個 Ctrl/Alt/Shift/Win 加主鍵（字母/數字/F1~F12/常用符號），請重按或 Esc 取消。", true);
                return;
            }
            txtMonitorHotkey.Text = NormalizeHotkey(mods, vk);
            recordingHotkey = false;
            btnRecordHotkey.Text = "錄製快速鍵";
            if (ApplyHotkeyFromUi())
                SetStatus("監控開關快速鍵已設為 " + settings.Hotkey + "，已立即生效並寫入 INI。", false);
        }

        private bool RegisterMonitorHotkey(string hotkey, bool reportFailure)
        {
            uint mods, vk;
            if (!TryParseHotkey(hotkey, out mods, out vk)) return false;
            string normalized = NormalizeHotkey(mods, vk);
            if (monitorHotkeyRegistered && registeredMonitorHotkey == normalized) return true;
            string old = registeredMonitorHotkey;
            if (monitorHotkeyRegistered)
            {
                try { UnregisterHotKey(Handle, MonitorHotkeyId); } catch { }
                monitorHotkeyRegistered = false;
            }
            bool ok = false;
            try { ok = RegisterHotKey(Handle, MonitorHotkeyId, mods | MOD_NOREPEAT, vk); } catch { }
            if (ok)
            {
                monitorHotkeyRegistered = true;
                registeredMonitorHotkey = normalized;
                return true;
            }
            // 占用失敗：回復舊快速鍵，不讓開關功能失效
            if (old.Length > 0 && old != normalized)
            {
                uint om, ov;
                if (TryParseHotkey(old, out om, out ov))
                {
                    try { monitorHotkeyRegistered = RegisterHotKey(Handle, MonitorHotkeyId, om | MOD_NOREPEAT, ov); } catch { }
                    if (monitorHotkeyRegistered) registeredMonitorHotkey = old;
                }
            }
            if (reportFailure) { /* 呼叫端顯示錯誤 */ }
            return false;
        }

        private static bool TryParseHotkey(string text, out uint mods, out uint vk)
        {
            mods = 0; vk = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;
            string[] parts = text.Split('+');
            if (parts.Length < 2) return false;
            for (int i = 0; i < parts.Length; i++)
            {
                string p = parts[i].Trim();
                if (p.Length == 0) return false;
                if (i < parts.Length - 1)
                {
                    if (string.Equals(p, "Ctrl", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(p, "Control", StringComparison.OrdinalIgnoreCase)) mods |= MOD_CONTROL;
                    else if (string.Equals(p, "Alt", StringComparison.OrdinalIgnoreCase)) mods |= MOD_ALT;
                    else if (string.Equals(p, "Shift", StringComparison.OrdinalIgnoreCase)) mods |= MOD_SHIFT;
                    else if (string.Equals(p, "Win", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(p, "Windows", StringComparison.OrdinalIgnoreCase)) mods |= MOD_WIN;
                    else return false;
                }
                else
                {
                    vk = VkFromName(p);
                    if (vk == 0) return false;
                }
            }
            return mods != 0 && vk != 0;
        }

        private static string NormalizeHotkey(uint mods, uint vk)
        {
            List<string> parts = new List<string>();
            if ((mods & MOD_CONTROL) != 0) parts.Add("Ctrl");
            if ((mods & MOD_ALT) != 0) parts.Add("Alt");
            if ((mods & MOD_SHIFT) != 0) parts.Add("Shift");
            if ((mods & MOD_WIN) != 0) parts.Add("Win");
            parts.Add(NameFromVk(vk));
            return string.Join("+", parts.ToArray());
        }

        private static uint VkFromName(string name)
        {
            string n = name.Trim();
            if (n.Length == 1)
            {
                char c = char.ToUpperInvariant(n[0]);
                if ((c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9')) return (uint)c;
                switch (n[0])
                {
                    case '`': return 0xC0;
                    case '-': return 0xBD;
                    case '=': return 0xBB;
                    case '[': return 0xDB;
                    case ']': return 0xDD;
                    case '\\': return 0xDC;
                    case ';': return 0xBA;
                    case '\'': return 0xDE;
                    case ',': return 0xBC;
                    case '.': return 0xBE;
                    case '/': return 0xBF;
                }
                return 0;
            }
            if ((n[0] == 'F' || n[0] == 'f'))
            {
                int num;
                if (int.TryParse(n.Substring(1), out num) && num >= 1 && num <= 12)
                    return (uint)(0x70 + num - 1);
            }
            return 0;
        }

        private static string NameFromVk(uint vk)
        {
            if (vk >= 0x70 && vk <= 0x7B) return "F" + (vk - 0x70 + 1).ToString();
            if ((vk >= 'A' && vk <= 'Z') || (vk >= '0' && vk <= '9')) return ((char)vk).ToString();
            switch (vk)
            {
                case 0xC0: return "`";
                case 0xBD: return "-";
                case 0xBB: return "=";
                case 0xDB: return "[";
                case 0xDD: return "]";
                case 0xDC: return "\\";
                case 0xBA: return ";";
                case 0xDE: return "'";
                case 0xBC: return ",";
                case 0xBE: return ".";
                case 0xBF: return "/";
            }
            return vk.ToString();
        }

        private static uint VkFromKeys(Keys key)
        {
            if (key >= Keys.A && key <= Keys.Z) return (uint)('A' + (key - Keys.A));
            if (key >= Keys.D0 && key <= Keys.D9) return (uint)('0' + (key - Keys.D0));
            if (key >= Keys.F1 && key <= Keys.F12) return (uint)(0x70 + (key - Keys.F1));
            switch (key)
            {
                case Keys.Oemtilde: return 0xC0;
                case Keys.OemMinus: return 0xBD;
                case Keys.Oemplus: return 0xBB;
                case Keys.OemOpenBrackets: return 0xDB;
                case Keys.OemCloseBrackets: return 0xDD;
                case Keys.OemPipe: return 0xDC;
                case Keys.OemSemicolon: return 0xBA;
                case Keys.OemQuotes: return 0xDE;
                case Keys.Oemcomma: return 0xBC;
                case Keys.OemPeriod: return 0xBE;
                case Keys.OemQuestion: return 0xBF;
            }
            return 0;
        }

        private void RegisterEscHotkey()
        {
            UnregisterEscHotkey();
            // Hint 顯示期間才暫時全域註冊 Esc（焦點在其他程式也收得到），Hint 消失立即解除，
            // 不長期攔截 Esc。註冊失敗（被占用）時仍可用 Hint 右上 ✕ 關閉。
            try
            {
                escRegistered = RegisterHotKey(Handle, EscHotkeyId, MOD_NOREPEAT, VK_ESCAPE);
            }
            catch
            {
                escRegistered = false;
            }
            if (!escRegistered)
                SetStatus("Esc 已被其他程式占用，Hint 請點右上 ✕ 關閉，再用「複製譯文」按鈕複製。", true);
        }

        private void UnregisterEscHotkey()
        {
            if (escRegistered)
            {
                try { UnregisterHotKey(Handle, EscHotkeyId); } catch { }
                escRegistered = false;
            }
        }

        // copyResult=true（按 Esc）：Hint 消失並把譯文放入剪貼簿，且不觸發再次翻譯。
        // copyResult=false（✕/逾時/新內容取代/結束）：只關閉，不動剪貼簿。
        // 預覽 Hint 按 Esc/✕ 都只關閉，不放剪貼簿、不觸發翻譯。
        private void DismissHint(bool copyResult)
        {
            bool wasPreview = hintIsPreview;
            hintIsPreview = false;
            StopHintTimer();
            hintSettingsPause = false;
            hintDragging = false;
            hintSpeaking = false;
            hintHovering = false;
            // 調整旗標也必須清除：舊版漏清，調整後殘留會讓之後每個 Hint 都不倒數。
            adjustingHintOpacity = false;
            adjustingHintSeconds = false;
            speech.Stop(); // Hint 關閉時停止發音
            UnregisterEscHotkey();
            if (hintForm != null && hintForm.Visible) hintForm.Hide();
            UpdateSelectionHook(); // Hint 已關：框選功能關閉時卸載僅供失去焦點偵測的 hook
            if (copyResult && !wasPreview && !string.IsNullOrWhiteSpace(lastCopyText))
            {
                if (CopyToClipboardSuppressed(lastCopyText))
                    SetStatus("譯文已放入剪貼簿（不會再次翻譯），可直接貼上。", false);
            }
        }

        // ---------- 翻譯流程 ----------
        private string CacheKey(string text)
        {
            ReadEngineSettingsFromUi();
            return Translator.EngineName(settings) + "|" + (settings.GeminiModel ?? "")
                + "|" + (settings.LibreEndpoint ?? "") + "|" + text;
        }

        private bool TryGetCachedResult(string text, out TranslateResult cached)
        {
            cached = null;
            string key = CacheKey(text);
            if (!resultCache.TryGetValue(key, out cached)) return false;
            resultCacheOrder.Remove(key);
            resultCacheOrder.Add(key); // LRU
            return true;
        }

        private void StoreCachedResult(string text, TranslateResult result)
        {
            if (result == null || result.Errors.Count > 0) return; // 錯誤不快取
            string key = CacheKey(text);
            resultCache[key] = result;
            resultCacheOrder.Remove(key);
            resultCacheOrder.Add(key);
            while (resultCacheOrder.Count > 50)
            {
                string old = resultCacheOrder[0];
                resultCacheOrder.RemoveAt(0);
                resultCache.Remove(old);
            }
        }

        private void StartTranslate(string rawText, bool fromMonitor)
        {
            StartTranslate(rawText, fromMonitor, false);
        }

        private void StartTranslate(string rawText, bool fromMonitor, bool force)
        {
            string displayOriginal = (rawText ?? "").Trim();
            // 網址與路徑去除（v3.6.43/v3.6.44）：翻譯只翻去除網址與
            // 檔案路徑後的文字；去除後為空值不理會（監控/框選不跳
            // Hint、不打 API）。原文區與 Hint 原稿保留原稿（含網址/路徑）。
            string text = UrlStripper.StripUrlsAndPaths(displayOriginal);
            if (text.Length == 0)
            {
                if (!fromMonitor)
                    SetStatus(displayOriginal.Length == 0
                        ? "沒有可翻譯的文字。"
                        : "去除網址與路徑後沒有可翻譯的文字，不進行翻譯。", true);
                return;
            }

            // 選 Gemini 但沒填 key：不送出文字，清楚提示（預設 MyMemory 免 key 不受影響）
            ReadEngineSettingsFromUi();
            if (Translator.NeedsGeminiKey(settings))
            {
                txtOriginal.Text = displayOriginal;
                string noKeyMessage = "【尚未設定金鑰】目前引擎為 Gemini，但尚未填 API Key，文字未送出。\n"
                    + "解決方案：到「設定」填入 Gemini API Key（填入即立即儲存並生效），或把引擎改為 MyMemory（免 key）。";
                mainSegmentMarks = FormatUtil.FillMainMessage(rtbTranslation, "翻譯錯誤與解決方案", noKeyMessage);
                PositionMainSpeakerButtons();
                lastCopyText = "";
                btnCopyResult.Enabled = false;
                SetStatus("引擎為 Gemini 但尚未填 API Key，文字未送出。中文錯誤與解決方案已顯示在 Hint 與主畫面翻譯區。", true);
                ShowHintMessage("翻譯錯誤與解決方案", noKeyMessage + "\n按 Esc 關閉此提示。");
                return;
            }

            if (!force)
            {
                TranslateResult cached;
                if (TryGetCachedResult(text, out cached))
                {
                    translateGeneration++;
                    translating = false;
                    lastProcessedText = text;
                    cached.Original = displayOriginal;
                    lastResult = cached;
                    txtOriginal.Text = displayOriginal;
                    mainSegmentMarks = FormatUtil.FillResult(rtbTranslation, cached, true);
                    PositionMainSpeakerButtons();
                    lastCopyText = cached.CopyText ?? "";
                    btnCopyResult.Enabled = !string.IsNullOrWhiteSpace(lastCopyText);
                    SetStatus("已顯示快取譯文（相同內容不重複請求）。", false);
                    ShowHintForResult(cached);
                    return;
                }
            }

            Settings snapshot = settings.Clone();
            translating = true;
            lastProcessedText = text;
            DismissHint(false); // 新內容取代舊 Hint
            txtOriginal.Text = displayOriginal;
            rtbTranslation.Clear();
            mainSegmentMarks = new List<SegmentMark>();
            PositionMainSpeakerButtons();
            lastCopyText = "";
            btnCopyResult.Enabled = false;
            bool isChinese = LanguageDetect.IsChinese(text);
            string engineName = Translator.EngineName(snapshot);
            SetStatus(isChinese
                ? "翻譯中（" + engineName + "）：中文 → 英文／二次翻譯／日文…"
                : "翻譯中（" + engineName + "）：外語 → 繁體中文…", false);

            int generation = ++translateGeneration; // 最新內容優先
            // 立即跳 Hint（漸進顯示 v3.6.29）：先顯示原文與「翻譯中…」，
            // 各段完成即補上，不等全部完成。
            TranslateResult partial = new TranslateResult();
            partial.IsChinese = isChinese;
            partial.Original = displayOriginal;
            partial.Pending = true;
            ShowHintForResult(partial);

            Thread worker = new Thread(delegate()
            {
                TranslateResult result = new TranslateResult();
                result.IsChinese = isChinese;
                result.Original = displayOriginal;
                result.Pending = true;
                Action showPartial = delegate
                {
                    try
                    {
                        BeginInvoke(new Action(delegate
                        {
                            if (generation != translateGeneration) return;
                            mainSegmentMarks = FormatUtil.FillResult(rtbTranslation, result, true);
                            PositionMainSpeakerButtons();
                            lastCopyText = result.CopyText ?? "";
                            btnCopyResult.Enabled = !string.IsNullOrWhiteSpace(lastCopyText);
                            ShowHintForResult(result);
                        }));
                    }
                    catch { }
                };
                if (isChinese)
                {
                    // 英文與日文平行請求（v3.6.29，原循序 ja→en→二次）；
                    // 二次翻譯依英文結果，在英文執行緒接續。
                    Thread jaThread = new Thread((ThreadStart)delegate
                    {
                        result.Japanese = SafeTranslate(snapshot, text, "zh-TW", "ja", result, "日文翻譯");
                        showPartial();
                    });
                    jaThread.IsBackground = true;
                    jaThread.Start();
                    result.English = SafeTranslate(snapshot, text, "zh-TW", "en", result, "原稿翻譯（英文）");
                    showPartial();
                    if (!string.IsNullOrEmpty(result.English))
                    {
                        result.Second = SafeTranslate(snapshot, result.English, "en", "zh-TW", result, "二次翻譯");
                        showPartial();
                    }
                    jaThread.Join();
                }
                else
                {
                    result.ForeignZh = SafeTranslate(snapshot, text, "auto", "zh-TW", result, "外語翻中文");
                }
                result.Pending = false;
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        if (generation != translateGeneration) return; // 已有更新內容，丟棄舊結果
                        ShowResult(result);
                    }));
                }
                catch { }
            });
            worker.IsBackground = true;
            worker.Start();
        }

        private string SafeTranslate(Settings snapshot, string text, string source, string target,
            TranslateResult result, string segmentName)
        {
            // 已撞到請求限制就不要再連打後續段落（中文一次多次請求），直接併入同一錯誤訊息。
            lock (result)
            {
                if (result.RateLimited)
                {
                    result.AddError(segmentName, result.RateLimitMessage);
                    return "";
                }
            }
            try
            {
                return Translator.Translate(snapshot, text, source, target);
            }
            catch (Exception ex)
            {
                string friendly = Translator.FriendlyError(snapshot, ex);
                lock (result)
                {
                    if (friendly.StartsWith("【請求限制】", StringComparison.Ordinal))
                    {
                        result.RateLimited = true;
                        result.RateLimitMessage = friendly;
                    }
                    result.AddError(segmentName, friendly);
                }
                return "";
            }
        }

        private void ShowResult(TranslateResult result)
        {
            translating = false;
            lastResult = result;
            StoreCachedResult(UrlStripper.StripUrlsAndPaths(result.Original), result); // 快取鍵=去除網址/路徑後文字（v3.6.43/v3.6.44）
            mainSegmentMarks = FormatUtil.FillResult(rtbTranslation, result, true); // 與 Hint 一致：外語中文譯文在前、原文在後
            PositionMainSpeakerButtons();

            lastCopyText = result.CopyText ?? "";
            btnCopyResult.Enabled = !string.IsNullOrWhiteSpace(lastCopyText);

            if (result.Errors.Count > 0)
                SetStatus("翻譯失敗或部分失敗：中文錯誤原因與解決方案已顯示在 Hint 與主畫面翻譯區最上方。", true);
            else
                SetStatus("翻譯完成。Hint 在滑鼠旁，按 Esc 把譯文放入剪貼簿（不會再次翻譯）。", false);

            // 翻譯完成直接在滑鼠旁顯示 Hint（不搶焦點，主畫面同步有完整版）
            ShowHintForResult(result);

            // 最新內容優先已由世代序號處理，不再排隊等舊翻譯完成。
        }
    }

    // ---------- 單一執行個體 ----------
    // 開機自動啟用後使用者再雙擊 exe 時，不開第二支程式（避免兩支同時監控
    // 剪貼簿、重複翻譯、設定互相覆寫）：通知已在執行的那支把主視窗喚回前景，
    // 第二支自行結束。
    internal static class SingleInstance
    {
        // Local\ 範圍：同一登入工作階段內只允許一支（不同使用者互不影響）。
        // 沿用舊 mutex 名稱，舊版還在執行時新版也不會開第二支。
        private const string MutexName = "Local\\AITranslator.SingleInstance";
        // 自訂訊息（WM_APP = 0x8000）：請既有視窗還原顯示並移到前景
        public const int WmShowExisting = 0x8000 + 1;

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool AllowSetForegroundWindow(int dwProcessId);

        public static bool TryAcquire(out Mutex mutex)
        {
            mutex = null;
            try
            {
                bool createdNew;
                mutex = new Mutex(true, MutexName, out createdNew);
                if (!createdNew)
                {
                    mutex.Dispose();
                    mutex = null;
                    return false;
                }
                return true;
            }
            catch
            {
                if (mutex != null) { try { mutex.Dispose(); } catch { } mutex = null; }
                return true;
            }
        }

        // 通知已在執行的那支喚回主視窗（新舊視窗標題都試）。
        public static bool NotifyExisting()
        {
            string[] titles = new string[] { AppInfo.TitleText, "AI-translator", "AI翻譯" };
            for (int attempt = 0; attempt < 10; attempt++)
            {
                foreach (string title in titles)
                {
                    IntPtr hwnd = FindWindow(null, title);
                    if (hwnd != IntPtr.Zero)
                    {
                        try { AllowSetForegroundWindow(-1); } catch { }
                        return PostMessage(hwnd, WmShowExisting, IntPtr.Zero, IntPtr.Zero);
                    }
                }
                Thread.Sleep(200);
            }
            return false;
        }
    }

    // ---------- Logo 畫面（splash） ----------
    // 程式開啟（見面用語）與離開（離別用語）時，
    // 在螢幕中間顯示 Logo（秒數設定區可調，預設 3 秒）：可愛親切風格圓角泡泡卡片，
    // 程式 Icon 放大呈現 + 「Ai-Translator」字樣，柔和粉彩配色與小星星裝飾，
    // 程式繪製（不使用外部圖片）。時間到自動關閉，不搶輸入焦點太久。
    internal sealed class SplashForm : Form
    {
        private readonly System.Windows.Forms.Timer closeTimer;
        private string subtitle;

        // 見面用語（程式開啟時隨機一句）
        private static readonly string[] Greetings = new string[]
        {
            "你好呀，今天也要順利溝通喔 ♡",
            "哈囉，我來幫你翻譯啦 ♡",
            "早安午安晚安，隨時都在喔 ♡",
            "見到你真好，開始翻譯吧 ♡",
            "嗨嗨，翻譯小幫手上線啦 ♡",
            "你好，語言的事交給我 ♡",
            "歡迎回來，今天想聊什麼呢 ♡",
            "哈囉哈囉，我準備好了 ♡"
        };

        // 離別用語（程式離開時隨機一句）
        private static readonly string[] Farewells = new string[]
        {
            "掰掰，下次見 ♡",
            "辛苦了，休息一下吧 ♡",
            "先告辭啦，隨時找我喔 ♡",
            "再見，祝你一切順利 ♡",
            "我先休息囉，有需要再叫我 ♡",
            "掰掰，今天也謝謝你 ♡",
            "下次見，保重身體喔 ♡",
            "先下線啦，期待再相見 ♡"
        };

        private static readonly Random Rng = new Random();

        public static string RandomGreeting()
        {
            return Greetings[Rng.Next(Greetings.Length)];
        }

        public static string RandomFarewell()
        {
            return Farewells[Rng.Next(Farewells.Length)];
        }

        // 執行中 Logo（保留機制，目前開啟/縮小主畫面不觸發）：非封鎖顯示，不搶焦點、
        // 不卡主畫面開啟/縮小流程；同一時間只顯示一張，重複觸發只更新
        // 副標並重新計時，不疊加多個 Logo。點一下 Logo 可立即關閉。
        private static SplashForm currentLogo;

        public static void ShowWelcome(int seconds)
        {
            ShowLogo(RandomGreeting(), seconds);
        }

        public static void ShowFarewell(int seconds)
        {
            ShowLogo(RandomFarewell(), seconds);
        }

        // 監控狀態 Logo（v3.6.27）：樣式同開啟/離開 Logo，副標改狀態文字；
        // 非封鎖顯示（不搶焦點、點一下提前關閉），秒數同 Logo 設定，
        // 同一時間只一張、重複觸發更新副標重新計時，不疊加、不阻擋操作。
        public static void ShowMonitorStatus(bool enabled, int seconds)
        {
            ShowLogo(enabled ? "翻譯監控已啟用" : "翻譯監控已關閉", seconds);
        }

        private static void ShowLogo(string subtitle, int seconds)
        {
            try
            {
                int ms = Settings.NormalizeLogoDisplaySeconds(seconds) * 1000;
                if (currentLogo != null && !currentLogo.IsDisposed)
                {
                    currentLogo.UpdateLogo(subtitle, ms);
                    currentLogo.BringToFront();
                    return;
                }
                SplashForm form = new SplashForm(subtitle, ms);
                currentLogo = form;
                form.FormClosed += delegate
                {
                    if (currentLogo == form) currentLogo = null;
                    form.Dispose();
                };
                form.Show(); // 無 owner：主畫面縮小/隱藏時 Logo 不會跟著消失
                form.BringToFront();
            }
            catch { /* Logo 顯示失敗不影響主畫面開啟/縮小 */ }
        }

        // 設定區變更 Logo 秒數時，目前顯示中的 Logo 立即套用新秒數重新計時。
        public static void ApplySecondsToCurrent(int seconds)
        {
            try
            {
                if (currentLogo != null && !currentLogo.IsDisposed)
                    currentLogo.UpdateLogo(currentLogo.subtitle,
                        Settings.NormalizeLogoDisplaySeconds(seconds) * 1000);
            }
            catch { }
        }

        private void UpdateLogo(string newSubtitle, int showMilliseconds)
        {
            subtitle = newSubtitle;
            closeTimer.Stop();
            closeTimer.Interval = showMilliseconds;
            Invalidate();
            if (Visible) closeTimer.Start();
        }

        // Logo 不搶輸入焦點（目標程式輸入不受影響）
        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        public SplashForm(string subtitle, int showMilliseconds)
        {
            this.subtitle = subtitle;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = false;
            TopMost = true;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(640, 380);
            BackColor = Color.FromArgb(255, 248, 240);
            DoubleBuffered = true;
            // 圓角外框
            using (GraphicsPath path = RoundedRect(new Rectangle(0, 0, Width, Height), 44))
                Region = new Region(path);
            closeTimer = new System.Windows.Forms.Timer();
            closeTimer.Interval = showMilliseconds; // 顯示指定秒數後自動關閉
            closeTimer.Tick += delegate { closeTimer.Stop(); Close(); };
            MouseDown += delegate { closeTimer.Stop(); Close(); }; // 點一下立即關閉，不擋操作
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            closeTimer.Start();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && closeTimer != null) closeTimer.Dispose();
            base.Dispose(disposing);
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void DrawSparkle(Graphics g, float cx, float cy, float r, Color color)
        {
            using (SolidBrush brush = new SolidBrush(color))
            {
                PointF[] pts = new PointF[]
                {
                    new PointF(cx, cy - r), new PointF(cx + r * 0.28f, cy - r * 0.28f),
                    new PointF(cx + r, cy), new PointF(cx + r * 0.28f, cy + r * 0.28f),
                    new PointF(cx, cy + r), new PointF(cx - r * 0.28f, cy + r * 0.28f),
                    new PointF(cx - r, cy), new PointF(cx - r * 0.28f, cy - r * 0.28f)
                };
                g.FillPolygon(brush, pts);
            }
        }

        // 置中繪製文字：量測後自動縮小字級直到完整放進卡片寬度（左右各留 32px），不截斷。
        private void DrawCenteredFitted(Graphics g, string text, float startSize,
            FontStyle style, Color color, float y, float height)
        {
            float maxWidth = Width - 96;
            float size = startSize;
            Font font = new Font("Microsoft JhengHei", size, style);
            while (size > 9f && (g.MeasureString(text, font).Width > maxWidth || g.MeasureString(text, font).Height > height))
            {
                size -= 1f;
                font.Dispose();
                font = new Font("Microsoft JhengHei", size, style);
            }
            using (font)
            using (SolidBrush brush = new SolidBrush(color))
            using (StringFormat center = new StringFormat())
            {
                center.Alignment = StringAlignment.Center;
                center.LineAlignment = StringAlignment.Center;
                center.FormatFlags = StringFormatFlags.NoWrap;
                center.Trimming = StringTrimming.None;
                g.DrawString(text, font, brush, new RectangleF(48, y, maxWidth, height), center);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle full = new Rectangle(0, 0, Width, Height);
            // 柔和粉彩漸層底（蜜桃粉 -> 奶油黃）
            using (LinearGradientBrush bg = new LinearGradientBrush(full,
                Color.FromArgb(255, 241, 246), Color.FromArgb(255, 248, 220),
                LinearGradientMode.ForwardDiagonal))
            using (GraphicsPath path = RoundedRect(full, 44))
            {
                // 無邊框：只填柔和底色，不描邊
                g.FillPath(bg, path);
            }
            // 可愛小圓點與星星裝飾
            DrawSparkle(g, 66, 58, 16, Color.FromArgb(255, 183, 197));
            DrawSparkle(g, Width - 68, 76, 13, Color.FromArgb(255, 205, 130));
            DrawSparkle(g, Width - 104, Height - 54, 10, Color.FromArgb(173, 216, 230));
            using (SolidBrush dot = new SolidBrush(Color.FromArgb(255, 205, 220)))
            {
                g.FillEllipse(dot, 84, Height - 72, 18, 18);
                g.FillEllipse(dot, Width - 88, 138, 13, 13);
            }
            // Icon 放在白色圓角泡泡裡放大呈現
            Rectangle bubble = new Rectangle(Width / 2 - 72, 36, 144, 144);
            using (GraphicsPath bubblePath = RoundedRect(bubble, 40))
            {
                using (SolidBrush white = new SolidBrush(Color.White))
                    g.FillPath(white, bubblePath);
                // Icon 泡泡亦無邊框
            }
            try
            {
                using (Icon icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath))
                {
                    if (icon != null)
                        g.DrawIcon(icon, new Rectangle(Width / 2 - 56, 52, 112, 112));
                }
            }
            catch { }
            // Logo 字樣 Ai-Translator（圓潤粗體、深梅色）+ 隨機見面/離別副標。
            // 先量測文字寬度、自動縮小字級，確保完整顯示不被截斷（DPI 差異亦適用）。
            DrawCenteredFitted(g, "Ai-Translator", 40f, FontStyle.Bold,
                Color.FromArgb(122, 62, 110), 188, 64);
            // 程式版本小字（名稱下方，Assembly 版本自動帶入，量測縮字不遮住）
            DrawCenteredFitted(g, AppInfo.VersionText, 15f, FontStyle.Bold,
                Color.FromArgb(190, 130, 170), 254, 32);
            DrawCenteredFitted(g, subtitle, 17f, FontStyle.Regular,
                Color.FromArgb(160, 110, 140), 292, 52);
        }
    }

    internal static class Program
    {
        // Windows 關機等強制關閉時由 MainForm 設定，離開 Logo 不顯示。
        internal static bool SuppressFarewellSplash;

        // Logo 顯示秒數（預設 3，設定區可調 1~10 存 INI）；啟動先讀 INI
        // 取得，MainForm 與設定變更時同步更新，離開 Logo 用最新值。
        internal static int LogoDisplaySeconds = 3;

        [STAThread]
        private static void Main()
        {
            // 未處理例外一併寫入 log（v3.6.50），不改變原本行為。
            try
            {
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                Application.ThreadException += delegate(object sender,
                    System.Threading.ThreadExceptionEventArgs e)
                {
                    AppLog.Error("program", "未處理例外（UI 執行緒）", e.Exception);
                };
                AppDomain.CurrentDomain.UnhandledException += delegate(object sender,
                    UnhandledExceptionEventArgs e)
                {
                    AppLog.Error("program", "未處理例外（terminating="
                        + e.IsTerminating + "）", e.ExceptionObject as Exception);
                };
                System.Threading.Tasks.TaskScheduler.UnobservedTaskException +=
                    delegate(object sender,
                        System.Threading.Tasks.UnobservedTaskExceptionEventArgs e)
                    {
                        AppLog.Error("program", "未觀察的背景工作例外", e.Exception);
                    };
            }
            catch { }
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            }
            catch (Exception ex) { AppLog.Error("program", "TLS 設定失敗", ex); }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Mutex mutex;
            if (!SingleInstance.TryAcquire(out mutex))
            {
                if (!SingleInstance.NotifyExisting())
                {
                    MessageBox.Show("AI-translator 已在執行中，請查看工作列或右下角系統匣圖示。",
                        "AI-translator", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            // 啟動第一步先讀 INI 作為設定預設（含 Logo 秒數，預設 3 秒）。
            try { LogoDisplaySeconds = Settings.Load().LogoDisplaySeconds; }
            catch (Exception ex)
            {
                AppLog.Error("program", "啟動讀取 INI 失敗，Logo 秒數用預設 3", ex);
                LogoDisplaySeconds = 3;
            }

            // 啟動 Logo：螢幕中間顯示 Icon + Ai-Translator + 隨機見面用語，
            // 顯示設定秒數（預設 3 秒）後關閉；之後依「開啟時自動縮小到
            // 功能列」設定（預設開啟）直接縮到系統匣不出現主畫面，或顯示
            // 主畫面。開機自動啟動同樣適用。
            try
            {
                using (SplashForm splash = new SplashForm(SplashForm.RandomGreeting(),
                    Settings.NormalizeLogoDisplaySeconds(LogoDisplaySeconds) * 1000))
                    splash.ShowDialog();
            }
            catch (Exception ex) { AppLog.Error("program", "啟動 Logo 顯示失敗（不影響啟動）", ex); }

            try
            {
                Application.Run(new MainForm());
                // 離開 Logo：程式真正結束時（系統匣「結束」或關閉主畫面結束）顯示，
                // 隨機一句離別用語，顯示設定秒數（預設 3 秒）後真正結束。
                // Windows 關機/工作管理員強制關閉時不顯示，避免拖延系統。
                if (!SuppressFarewellSplash)
                {
                    try
                    {
                        using (SplashForm splash = new SplashForm(SplashForm.RandomFarewell(),
                            Settings.NormalizeLogoDisplaySeconds(LogoDisplaySeconds) * 1000))
                            splash.ShowDialog();
                    }
                    catch (Exception ex) { AppLog.Error("program", "離開 Logo 顯示失敗（不影響結束）", ex); }
                }
            }
            finally
            {
                if (mutex != null)
                {
                    try { mutex.ReleaseMutex(); } catch { }
                    mutex.Dispose();
                }
            }
        }
    }
}
