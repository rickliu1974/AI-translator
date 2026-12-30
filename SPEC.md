# AI-translator 規格書

版本：v3.6.54（2026/12/30）
用途：不限定使用程式，在任何應用程式（瀏覽器、Office、記事本、PDF、Microsoft Teams 等）中，複製文字（或框選文字放開滑鼠直接讀取翻譯）即自動雙向翻譯，譯文以 Hint 氣泡顯示在滑鼠旁。框選讀取以 Ctrl+C 備份還原為主（v3.6.48）：框選放開當下立即備份原始剪貼簿全部格式 → 模擬 Ctrl+C 複製框選文字到剪貼簿 → 讀取文字進行翻譯 → 還原原始剪貼簿（備份不完整則不執行，log 記錄 `success strategy=ctrlc-first` 與耗時）；Ctrl+C 失敗後才依序以 UIA TextPattern → 原生控制項訊息（Scintilla/Edit/RichEdit/ComboBox/ListBox）→ WM_COPY（同樣備份還原）備援，OCR 截圖辨識最後（Windows 內建 Windows.Media.Ocr，截圖只在記憶體不存檔）。

## 1. 程式基本

- 名稱：AI-translator
- 有頁簽：主畫面／設定
- 畫面固定大小，不能拖拉上下左右邊框縮放，不可最大化
- 能自動縮小到功能列（Windows 系統匣）
- Logo 畫面（程式開啟、離開與啟用/關閉監控時出現；開啟主畫面、縮小主畫面不顯示 Logo，v3.6.17 取消）：啟用監控顯示 Logo 副標「翻譯監控已啟用」、關閉監控副標「翻譯監控已關閉」（v3.6.27），樣式同開啟/離開 Logo（640×380 無邊框、圖示、Ai-Translator、版本、副標完整顯示），秒數同 Logo 設定、到時自動關閉、點擊提前關閉、不阻擋操作；主畫面勾選、監控快速鍵、系統匣選單切換皆觸發，程式啟動時監控一律啟用（v3.6.38，不論 INI 上次開關狀態；執行中手動關閉只影響本次執行，下次啟動再自動啟用）且不另跳監控 Logo（開啟 Logo 優先，不疊加重複）。Logo 顯示秒數預設 3 秒，設定區「Logo 顯示時間（秒）」可調 1~10 秒，存 INI `[General] LogoDisplaySeconds`，變更立即儲存生效，舊 INI 已有值以 INI 為準、缺鍵補 3。程式開啟時螢幕中間顯示歡迎 Logo＋隨機見面用語，到時自動關閉；程式離開（真正結束）顯示離別 Logo＋隨機離別用語，Windows 關機／強制關閉不顯示。Logo 可愛親切圓角泡泡、圖框 640×380、去除邊框，名稱下方小字顯示程式版本（如 v3.6.54），名稱、版本與用語量測縮字置中完整顯示不被遮住（DPI 差異亦適用）；程式主畫面抬頭（視窗標題列）顯示「Ai-Translator v3.6.52」，Logo 與抬頭版本號皆以 Assembly 版本為單一來源自動帶入、不寫死（v3.6.20）；系統匣（狀態列）小 icon 游標移上時的提示文字亦顯示版本號與監控狀態，如「Ai-Translator v3.6.50（監控啟用）」／「Ai-Translator v3.6.50（監控關閉）」（v3.6.34），版本號同以 Assembly 單一來源自動帶入，主畫面勾選／監控快速鍵／系統匣選單切換監控時同步更新提示
- 所有開關型設定預設開啟：監控、框選直接翻譯、開啟時自動縮小到功能列、自動縮小到功能列、隨 Windows 開機自動啟用，預設皆為開啟；已有 INI 時以 INI 為準不覆蓋，僅無 INI／首次啟動用全開啟預設；例外：監控每次程式啟動一律啟用（v3.6.38），不論 INI 上次監控開關狀態，啟動後主畫面「監控剪貼簿」打勾、T 圈圈覆蓋層顯示、系統匣提示監控啟用，並將 INI 監控狀態寫為啟用，執行中手動關閉只影響本次執行。數值型預設維持規格（Hint 5 秒、不透明度 95%、Logo 3 秒）
- 程式 icon 圖示使用 Muse 小圖示（exe、視窗、系統匣一致）
- 安全性提示處理（目前採用方案）：程式未經受信任憑證簽章，Windows SmartScreen 可能跳「Windows 已保護您的電腦」警告；採用 Windows 內建「解除封鎖」方式，不走簽章或 IT 白名單。步驟：解壓前對 zip 右鍵→內容→勾選「解除封鎖」→確定→再解壓執行；已解壓則對 AI-translator.exe 右鍵→內容→解除封鎖；或以 PowerShell `Unblock-File` 指令解除。這是使用者對下載檔案的信任確認（與點「仍要執行」同等級），不改變 exe 本體；每一版新下載的檔案都要重新做一次。程式本身嵌入完整版本資訊與圖示、不要求管理員權限、未加殼未混淆。限制：公司政策封鎖未簽章程式時，解除封鎖也無法執行，仍需 IT 放行，不繞過管控。
-

## 2. 主畫面

- 原文（標題旁有喇叭發音圖示，點選朗讀原文區內容）
- 翻譯（每個【標題】旁有喇叭發音圖示，點選朗讀該段；【二次翻譯】段在此區內，
  不另設下方獨立二次翻譯區，避免重複）
- 監控暫停／啟用開關（安全設計，預設啟用監控）；啟用監控時游標旁以覆蓋層顯示 T 圈圈（系統游標完全不改變），關閉監控隱藏（詳見第 8 節）
- 主畫面以 TableLayoutPanel 相對佈局排版（列高依實際字型自動調整）；所有說明／狀態文字隨視窗寬度自動換行完整顯示不遮蔽不截斷（原文／翻譯內容區本身的長文捲動不在此限）；下方狀態列長訊息同樣自動換行並自動長高

## 3. 設定區

- 設定原則（v3.6.12 重新整理）：程式啟動第一步先讀取 INI，直接抓取 INI 的設定作為各設定預設值並套用（監控例外：每次啟動一律啟用並寫回 INI，v3.6.38）；INI 不存在或缺鍵時用全開啟預設並建立／補齊 INI。每個設定皆為立即有效：設定介面任何資料被改變（開機啟用、縮小到功能列、開啟時縮小、框選直接翻譯、監控開關、監控快速鍵、Hint 時間、透明度、語音下拉、引擎、Gemini Key/model、Libre endpoint/key 等），當下立即生效（不需重啟）並同時立即儲存到 INI。設定介面不需要、也不得有「儲存設定」按鈕，設定一有變更就直接儲存並生效。INI 優先放在程式同目錄 `AI-translator.ini`（可攜）；同目錄不可寫入時退回 `%APPDATA%\TeamsHotkeyTranslator\AI-translator.ini`，狀態列與設定區顯示實際路徑。首次啟動若無 INI 但有舊 `%APPDATA%\TeamsHotkeyTranslator\settings.json`，自動遷移全部舊值寫入 INI（保留透明度等設定），之後以 INI 為準、不再寫 JSON。INI 為 UTF-8，分區 `[Meta]`／`[General]`／`[Hint]`／`[Voice]`／`[Engine]`／`[Hotkeys]`；API Key 以 Windows DPAPI（ProtectedData.CurrentUser）加密後 Base64 保存（`GeminiApiKeyEnc`／`LibreApiKeyEnc`，v3.6.33；舊明文 `GeminiApiKey`／`LibreApiKey` 讀到後自動加密遷移並清除明文，舊 settings.json 明文同樣遷移加密），帶入 API 參數時才在記憶體解密、不寫回明文、不顯示於狀態/錯誤訊息；設定畫面 Key 欄位密碼遮罩（解密填入密碼框）。DPAPI 綁同一 Windows 使用者與電腦，換電腦/使用者無法解密、需重新填 Key（狀態列提示）。仍請勿分享 INI
- 是否隨 Windows 開機自動啟用（預設開啟；首次啟動即寫入 HKCU Run 註冊，之後以 INI 為準）
- 翻譯引擎可切換，預設 MyMemory（免 key）。設定區欄位啟用邏輯（v3.6.18）：選 MyMemory 時 Gemini（Key/model）與 Libre（endpoint/Key）欄位全部 Disabled（灰色不可編輯）；選 Gemini 時 Gemini 欄位啟用、Libre Disabled；選 Libre 時 Libre 欄位啟用、Gemini Disabled。切換當下立即套用並存 INI，啟動讀 INI 後依所選引擎呈現；Disabled 只影響編輯，不清除已填值
    - MyMemory：免 key、機器翻譯、長文自動分段，品質與額度有限；無法控制譯文風格，屬一般機翻
    - Gemini：自填 API Key（DPAPI 加密存 INI，見上）、model 下拉選項（v3.6.33；清單依 Google 官方 Gemini API Models 文件 ai.google.dev/gemini-api/docs/models 於 2026-12-30 查證，僅列適合文字翻譯的 generateContent 模型：gemini-3.5-flash-lite（預設）、gemini-helium、gemini-4-hydrogen、gemini-4-neon、gemini-4-carbon、gemini-3.8-flash、gemini-3.6-flash、gemini-3.1-flash-lite、gemini-3.1-pro-preview、gemini-3-flash-preview、gemini-2.5-flash-lite（舊版，官方註明存取受限於過去使用者）；不含 Live/TTS/影像/轉錄/影片模型。可下拉選擇也可自行輸入清單外模型；INI 既有自訂模型不在清單時保留為選項不覆蓋；下拉版面同其他下拉（Label 原位、下拉放寬右緣對齊）。預設 gemini-3.5-flash-lite，v3.6.24；Google 已停用 gemini-2.5-flash，啟動讀 INI 時若模型為舊 gemini-2.5-flash 自動遷移更新為 gemini-3.5-flash-lite 並寫回 INI，使用者自訂其他模型不覆蓋），親切口語化 prompt（效果最完整）；選 Gemini 但未填 key 時不送出文字並提示；Gemini 404 模型不存在/已停用時提示檢查/更新 model 名稱，不只丟原始 JSON
    - LibreTranslate：自架 endpoint（選填 key）；機器翻譯無法控制譯文風格，屬一般機翻
- Gemini API Key、model 設定
- 是否自動縮小到功能列（系統匣：最小化或關閉時縮到系統匣，雙擊圖示還原，右鍵可開啟／暫停監控／結束；預設開啟）
- 開啟時是否自動縮小到功能列（系統匣）：預設開啟，存 INI `[General] StartMinimizedToTray`，設定區開關變更立即寫 INI。開啟時：啟動 Logo（預設 3 秒，設定區可調）關閉後直接縮到系統匣、不出現主畫面，監控／快速鍵／框選照常運作，雙擊系統匣圖示開啟主畫面；關閉時：Logo 後顯示主畫面。開機自動啟動同樣適用此設定
- Logo 顯示時間（秒）：預設 3 秒，可調 1~10 秒，存 INI `[General] LogoDisplaySeconds`（舊 INI 已有值以 INI 為準、缺鍵補 3）；用於程式開啟、離開與監控啟用/關閉的 Logo，開啟/縮小主畫面不顯示 Logo，變更立即儲存生效（無儲存按鈕）
- 框選直接翻譯：開關預設開啟，存入設定（INI 鍵名沿用 SelectionAutoCopy 相容舊設定，缺欄位預設開啟）；開啟時在其他程式拖曳框選文字（或雙擊選字）放開滑鼠後，立即依「保留原始剪貼簿 → 框選文字 → 複製到剪貼簿 → 進行翻譯 → 還原剪貼簿」流程處理（v3.6.48）：先備份原始剪貼簿全部格式並深複製，備份不完整則不執行 Ctrl+C；前景須即框選程式且修飾鍵保護通過時模擬 Ctrl+C，讀到文字先啟動翻譯、再還原原始剪貼簿，還原期間抑制自家剪貼簿監控誤觸，確保使用者最終剪貼簿不變，log 記錄 `success strategy=ctrlc-first` 與耗時。Ctrl+C 失敗後才依序以 UIA TextPattern → 原生控制項訊息（Scintilla/Edit/RichEdit/ComboBox/ListBox）→ WM_COPY（同樣備份還原）備援，OCR 截圖辨識最後（截圖只在記憶體不存檔）。設定區標籤「框選直接翻譯」，說明文字整行寬自動換行，誠實說明 Ctrl+C 優先順序、剪貼簿備份還原保證與敏感內容請暫停監控或關閉此功能
- 快速鍵設定（v3.6.25 修復錄製：點「錄製快速鍵」按鈕改顯示「請按組合鍵…」進入錄製，監控使用者按下的組合鍵；按下完整組合鍵當下立即顯示於 Edit、按鈕改回「錄製快速鍵」、寫入 INI 並註冊全域熱鍵生效，不需再按按鈕確認；Esc 取消恢復原值、INI 不變）：全域快速鍵開關是否監控剪貼簿，預設 Ctrl+\`，縮在系統匣/背景時亦有效（視窗 Handle 重建時自動重新註冊）；註冊失敗（被其他程式占用）狀態列明確提示。設定區快速鍵 Edit 元件 Disabled 唯讀顯示，只能點「錄製快速鍵」設定：按下組合鍵即顯示於 Edit（修飾鍵即時預覽），錄製完成註冊為全域組合鍵、立即生效並寫入 INI，Esc 取消恢復原值（至少一個 Ctrl/Alt/Shift/Win + 主鍵，被占用保留舊快速鍵）。熱鍵啟用監控時主畫面「監控剪貼簿」打勾、暫停取消勾選，主畫面勾選變更亦同步狀態與系統匣選單
- Hint 顯示時間：預設 5 秒，可設定 1\~10 秒（不再提供 0；舊設定 0/負數視為 10，超過 10 夾限 10），寫入 INI `[Hint] DisplaySeconds`。Hint 右上角離開（✕）按鍵左邊顯示剩餘倒數秒數。滑鼠若在 Hint 範圍內（包含喇叭按鈕、文字區、✕ 上），則取消倒數：倒數停止、不減少，數字顯示完整設定秒數，Hint 不自動關閉，最長 10 秒上限在 hover 期間也一併取消，直到滑鼠離開 Hint 範圍。滑鼠離開 Hint 範圍後重新開始完整設定秒數倒數（10 秒上限亦重新起算），之後即使滑鼠靜止不動、再點擊或再切換視窗也持續減少、不再重置秒數；再移入 Hint 再次取消倒數，離開再重新完整倒數。Hint 本身不搶焦點（NOACTIVATE）；尚未進入 Hint 時，「失去焦點」（點擊 Hint 以外任何地方或切換前景視窗）或滑鼠在 Hint 範圍外移動同樣啟動倒數，尚未啟動且滑鼠在 Hint 外靜止時剩餘秒數不減少，但受最長 10 秒上限。倒數結束自動關閉且不將譯文放入剪貼簿。發音中、調整設定中、齒輪開啟設定中與拖曳中暫停倒數及 10 秒上限計時，避免中斷朗讀/設定操作，結束後接續剩餘秒數恢復（滑鼠仍在 Hint 內時依 hover 取消規則）
- Hint 背景透明度：可調整，預設不透明度 95%（透明度 5%），範圍不透明度 50%\~100%，調整後立即生效並存入設定；最低 50% 確保文字與發音圖示可讀可點
- 調整 Hint 背景透明度或顯示時間時，Hint 不要關閉並隨著調整即時改變：調整期間暫停逾時計時，透明度即時套用到目前顯示的 Hint、新顯示時間即時生效；調整結束或離開控制項後倒數接續剩餘秒數恢復（調整期間倒數與 10 秒上限暫停）。調整當下沒有 Hint 顯示時，顯示預覽 Hint（範例文字標明預覽，內容即時顯示目前不透明度與顯示時間）供即時查看效果；調整背景透明度時 Hint（或預覽）移到主程式視窗邊框旁顯示（優先貼右邊框外側、其次左側、都放不下貼邊框內側），不停留在螢幕邊框，整體在工作區內且與螢幕邊緣至少留 8px；預覽同樣遵守滑鼠在 Hint 內取消倒數不關閉、調整中不關閉，離開 Hint 後重新完整倒數自動關閉，Esc／✕ 可關，預覽不放剪貼簿、不觸發翻譯
- 設定區提供上下滾軸（AutoScroll 垂直捲動，v3.5.1 取代先前不捲動排版）：以 TableLayoutPanel 相對佈局排版（標籤欄＋控制項欄，每列高度依實際字型自動調整，控制項寬度配合視窗），一般區勾選框各一行、快速鍵／Hint 時間／透明度／語音下拉／引擎與金鑰欄位各一行不重疊，說明文字整行寬自動換行並預留足夠高度；內容超出頁簽高度時以右側滾軸上下捲動，高 DPI／字型放大時不遮蔽、不截斷。使用者既有設定值（如透明度）升級時保留不重置
- 語音引擎選擇（v3.6.19）：語音引擎選擇與 Windows 語音設定在「語音朗讀」段；Piper 區塊（說明、Piper 中/英/日語音選擇與下載按鈕、Piper 執行檔/語音包狀態）整塊放在「翻譯引擎與金鑰」區塊正上方（v3.6.21）。設定畫面版面（v3.6.22）：Label 維持原本位置靠左不動（不靠右貼冒號）；下拉選項放寬並左移（標籤欄縮窄、右欄填滿），所有下拉（語音引擎、中/英/日語音、Piper 中/英/日、翻譯引擎）右邊一律對齊設定區右緣，輸入框等欄位右緣比照對齊。Windows 語音（預設）／Piper 語音，設定區下拉選擇，存 INI `[Voice] Engine`，變更立即儲存生效。欄位啟用邏輯：選 Windows 語音時 Piper 相關控制（Piper 中/英/日語音選擇、下載語音包按鈕、Piper 資訊與說明）全部 Disabled（灰色不可操作），Windows 語音設定（中/英/日下拉、重新偵測語音、開啟 Windows 語音設定）啟用；選 Piper 時 Windows 語音設定控制全部 Disabled，Piper 控制啟用。發音測試按鈕測目前選定引擎，兩邊皆可用，摘要顯示在該引擎資訊列。切換當下立即套用並存 INI，啟動讀 INI 後依所選引擎呈現；Disabled 不清除已下載語音包或已選設定，下載中的語音包按鈕維持停用至下載完成
- Piper 語音（選 Piper 時）：設定區可點選下載中/英/日語音包，下載進度/完成/失敗於狀態列與語音區顯示，已下載顯示已安裝可直接選用並測試發音，語音包已存在時點下載以覆蓋方式重新下載（先下載到暫存、全部成功才覆蓋，失敗保留原語音包）；每次程式執行時若設定為 Piper 語音，背景檢查已下載語音包是否有更新（比對 HuggingFace ETag/雜湊/大小，下載時保存版本紀錄於 voices/piper-voice-versions.txt），有更新在 Piper 狀態區提示可覆蓋重新下載，不自動下載、不卡啟動，Windows 語音模式不檢查；語音包與 piper 執行檔統一放在與主程式同一個目錄的 `voices/` 子資料夾，程式直接使用、不經 Windows 語音設定。模型來源 HuggingFace `rhasspy/piper-voices`：中文 `zh_CN-huayan-medium`（約60MB）、英文 `en_US-amy-medium`／`en_US-lessac-medium`（約63MB）、日文 `ja_JP-hi_fi_captain-medium`（約77MB）；執行檔來源 GitHub `rhasspy/piper` 2023.11.14-2 `piper_windows_amd64.zip`（約22MB，下載任一語音包時一併下載解壓至 `voices/piper/`）。每語言下拉選模型存 INI（PiperZh/PiperEn/PiperJa）。未下載的語言朗讀時提示下載並先以 Windows 語音朗讀。限制：Piper 日文模型需 OpenJTalk 音素處理，獨立 piper.exe 不支援，日文改以 Windows 語音朗讀（中文/英文 Piper 正常）
- Windows 語音模型下拉選項（選 Windows 時依系統當下已安裝語音顯示）：中文語音、英文語音、日文語音各一個下拉選單，列出系統已安裝該語言的全部語音模型（名稱、語言、來源 System.Speech／SAPI），另有「自動（依語言）」選項為預設；選擇立即生效並存入設定（VoiceZh／VoiceEn／VoiceJa，舊設定缺欄位預設自動），朗讀時優先用選定語音，選定語音不存在時退回自動辨識，已選但未偵測到的語音保留選項不擅自改掉
- 發音測試：測試中文／英文／日文語音三個按鈕，分別以目前選定（或自動）語音朗讀該語言測試句，並顯示各語言可用語音數量與名稱；「重新偵測語音」按鈕在安裝新語音後重新列舉更新下拉與清單；語音朗讀說明下方另有「開啟 Windows 語音設定」按鈕，點選直接開啟 Windows 語音設定畫面（`ms-settings:speech`，失敗退回 `ms-settings:timeandlanguage`，再失敗顯示手動路徑提示，不崩潰）

## 4. 翻譯觸發

- 框選監控（預設開啟，設定區可關）：全域滑鼠低階 hook（WH\_MOUSE\_LL）偵測框選——左鍵按下後拖曳位移超過 8px 再放開判定為框選，雙擊選字（系統雙擊時間內同位置第二次點擊放開）也觸發；放開後 10ms 計時器先做必要資格/前景判定，隨即執行 Ctrl+C 優先主流程（v3.6.48）：備份原始剪貼簿全部格式（GetFormats(false) 並深複製 string/string[]/byte[]/MemoryStream/Image/ICloneable，任一格式 GetData/複製失敗即備份不完整、不執行）→ 模擬 Ctrl+C 複製框選文字到剪貼簿 → 讀取文字並先啟動翻譯 → finally 還原原始剪貼簿（原本空則 Clear，否則 DataObject 全部格式寫回；執行前抑制剪貼簿監控 2 秒、還原後 800ms，避免複製/還原誤觸發翻譯）。前景處理（v3.6.51）：前景不一致（如前景 Muse.Root、框選在第二螢幕 Edge）不再跳過 Ctrl+C，先把框選按下點根視窗帶到前景（AttachThreadInput＋SetForegroundWindow/BringWindowToTop，log 記 bring-fg origFg/setFg/nowFgOk），成功後照常送 Ctrl+C、送完不還原原前景，帶前景失敗才跳過避免複製錯程式；修飾鍵保護：Shift/Alt/Win 按住先等放開最多 600ms、仍按住不執行，Ctrl 已按住只送 C 按下/放開，未按住一批送 Ctrl↓ C↓ C↑ Ctrl↑ 不殘留按鍵；送鍵方式 v3.6.49 改掃描碼 KEYEVENTF_SCANCODE（Ctrl 0x1D、C 0x2E，wVk=0），每次送鍵前確認前景根視窗即框選程式（或同程序），前景又被搶走時再帶一次框選視窗到前景、帶不到才不送，log 記 `method=scancode`、fgOk、前景視窗標題與程序名；WH_MOUSE_LL 回呼一律 CallNextHookEx、不攔截不吞事件，確保選取正常形成；以剪貼簿序號變化判定成功，400ms 無變化重送一次再輪詢 600ms；log 記錄 `ctrlc-first` 每步、`success strategy=ctrlc-first`、len 與 elapsed/totalMs（不記內容）。不先跑 UIA／原生／WM_COPY，避免等待期間選取被清除。Ctrl+C 失敗後才擷取 OCR 截圖與候選視窗（前景與框選根視窗執行緒焦點/caret、放開/按下點 WindowFromPoint 及祖先、根視窗 EnumChildWindows 中原生文字控制項或 Chromium 轉譯子視窗；歸屬以根視窗子孫或同 PID 判定、排除自家視窗、去重），背景依序跑 UIA（焦點/按下/放開點元素與祖先、根元素搜尋 TextPattern，最多 2 次）與原生控制項訊息（Scintilla SCI_GETSELTEXT 遠端緩衝、Edit EM_GETSEL、RichEdit EM_EXGETSEL、ComboBox/ListBox 選取訊息），皆失敗才回 UI 執行緒跑 WM_COPY 備份還原（候選最多 8 個、每候選輪詢序號 80ms），OCR 截圖辨識最後（Ctrl+C 失敗後擷取框選矩形、外擴且至少 120x28，Windows.Media.Ocr zh-Hant/zh-TW/en，截圖只在記憶體不存檔；無辨識語言提示安裝中文 OCR 語言套件；v3.6.51 OCR status=-2 修復：WinRT op 為 COM 物件、反射取不到 Status/GetResults，改以 System.Runtime.WindowsRuntime WindowsRuntimeSystemExtensions.AsTask<OcrResult> 轉 Task 等待取結果，diag 記 astask 狀態/例外/lang/size）。成功顯示 Hint，log 記錄各備援 class/len/diag 與 `success strategy=ctrlc-first/uia/native/wmcopy/ocr`。只偵測滑鼠拖曳，不側錄鍵盤內容（Ctrl+C 只送出按鍵，不讀取使用者按鍵內容）
- 框選防誤觸：單純點擊不觸發；本程式主視窗／Hint／設定區內的框選不觸發；標題列／邊框／捲軸／滑桿等非內容區（WM\_NCHITTEST 非 HTCLIENT 或捲軸／滑桿類別）的拖曳不觸發；監控暫停或關閉框選功能時不觸發並卸載 hook；快速連續框選以最後一次為準去抖動；前景判定放寬（v3.6.44）與 Ctrl+C 優先（v3.6.48）：框選後前景變為其他程式不再直接略過；Ctrl+C 因按鍵送往前景視窗、僅前景即框選程式時執行，前景不符或 Ctrl+C 失敗時改以框選按下點視窗為準跑 UIA／原生／WM_COPY／OCR 備援；全部讀法皆讀不到選取文字時不翻譯，log 記 `selection-not-found hint=confirm-highlighted-selection` 與 dragPx／rootProc，狀態列先提示「請確認文字已反白選取再框選」（v3.6.49，拖曳未形成選取時讀不到文字），再提示 Ctrl+C 優先與各備援 diag 摘要、請手動 Ctrl+C（10 秒節流），手動 Ctrl+C 仍走剪貼簿監控翻譯；log 判定：`textPatternElems=0` 代表該程式（如 Notepad++/Scintilla、Muse 本體 WinUI/WebView）UIA 不暴露選取，Ctrl+C 優先或後續備援應接手，`success strategy=` 顯示實際成功策略；內容與上次相同時既有去重只重秀 Hint 不重打 API
- Hook 生命週期：剪貼簿監控開啟且框選功能開啟時安裝 WH\_MOUSE\_LL；Hint 顯示期間也保留 hook 偵測點擊 Hint 以外（失去焦點開始倒數），即使框選功能關閉亦然，Hint 關閉且框選不需要時立即卸載；程式結束時卸載，不殘留。hook 回呼只記錄位置/時間、極快返回，資格判定（命中測試等）延後到放開後計時器處理——回呼逾時 Windows 會靜默移除 WH\_MOUSE\_LL 且不通知（v3.6.40 修復框選默默失效）；巡檢自我修復：每 5 秒檢查，需要的 hook 不在即重裝，已安裝逾 60 秒且未拖曳中主動卸載重裝，視窗 Handle 重建（縮到系統匣/還原）時強制重裝。T 圈圈覆蓋層/Hint/Logo 等自家非互動視窗不誤擋其下程式框選（只排除主視窗/Hint 內）；框選失敗（Ctrl+C 優先與備援皆讀不到）狀態列提示原因（10 秒節流），不默默無反應；Ctrl+C/WM_COPY 執行時剪貼簿先備份後還原，備份不完整則不執行
- 程式監控剪貼簿內容
- 剪貼簿內容全部為文字才處理，非文字（圖片／檔案／音訊／空白）不處理
- 網址與路徑去除（v3.6.43 網址，v3.6.44 加路徑）：翻譯前先去除內文中的網址（http://、https://、www.、sandbox://、file:// 等 scheme）與檔案路徑（引號包住的路徑含空白、Windows 磁碟機 `C:\...` 與 `C:/...`、UNC `\\server\share\...`、環境變數 `%USERPROFILE%\...` 與 `$HOME/...`、`~/...`、`./` `../` 相對路徑、Unix 絕對路徑 `/home/...`、相對路徑 `workspace/your_files/...` 至少兩個斜線或單斜線加副檔名、反斜線相對路徑 `folder\file.txt`），去除後修剪空白並清理空行；去除後若為空值（內文只有網址/路徑）則不理會，不跳 Hint、不打 API；若有文字內容就翻譯剩餘文字。日期 `2026/12/30`（全數字段）與 `and/or`（單斜線無副檔名）不去除；路徑/網址尾隨中文句子（副檔名後緊鄰中文）保留中文翻譯。框選與剪貼簿監控皆適用（手動翻譯同樣去除，去除後為空時狀態列提示）。原文區與 Hint 原稿保留原稿（含網址/路徑），翻譯只翻去除後的文字；快取以去除後的文字為鍵；log 記錄 `skip: only-urls-paths`
- 內容一律視為要翻譯的內文，進行雙向翻譯：
    - 中文 → 英文
    - 其他語言 → 繁體中文
    - 英文譯文再翻回中文（二次翻譯）
- 同一內容不重複翻譯；翻譯中複製新內容以最新一筆為準

## 5. 翻譯原則

- 譯文親切、口語化（v3.6.3 取代先前直譯規則）：自然像日常對話、語氣親切，避免生硬逐字直譯
- 意思準確不增刪資訊：不加料、不省略、不摘要、不改變事實／請求／承諾
- 不參考之前的對話，僅翻譯單次提供的內容
- 保留專有名詞、數字、連結、程式碼與原有斷行，只輸出譯文不加解釋
- Gemini 引擎 prompt 明確要求親切口語化，中翻英、中翻日、外語翻繁中、英翻中二次翻譯皆適用，二次翻譯同樣口語自然
- MyMemory／LibreTranslate 為機器翻譯無法控制風格，屬一般機翻；親切口語化效果以 Gemini 引擎最完整（README 與設定區說明註明）
- 翻譯錯誤提示（v3.6.28）：因請求限制（429／額度用完／rate limit）無法翻譯時，Hint 內最上方顯示【翻譯錯誤與解決方案】中文錯誤訊息，說明目前引擎額度限制並提供解決方案（稍後再試／等額度重置、到設定改用 Gemini 並填 API Key、改用自架 LibreTranslate、縮短文字/降低連續複製頻率），依當下引擎給對應建議（MyMemory 免費額度/共用 IP、Gemini 專案額度與 Key、Libre 伺服器限流與 endpoint/Key）；主畫面翻譯區同步顯示相同中文錯誤與解決方案。其他翻譯錯誤（網路連線失敗、逾時、404 模型不存在、金鑰錯誤/未填、授權失敗、請求不正確、服務暫時異常、沒有譯文、endpoint 未填/格式不正確）同樣在 Hint 與主畫面顯示中文簡要原因與建議，不只丟英文/JSON 原始錯誤。同一錯誤只顯示一次、失敗段落合併列出；撞到請求限制後不連打後續段落（中文一次多次請求）；部分段落成功時譯文照常顯示、錯誤段落置於最上方

## 6. 呈現格式

- 微軟正黑體；主畫面（翻譯視窗）原文區與翻譯區內文字型大小 9、【】標題字型大小 12
- Hint 內文字型大小 9、【】標題字型大小 12（主畫面與 Hint 一致：內文 9／標題 12）
- 斷行（段落間空行）字型大小 8
- 主畫面原文標題旁、翻譯區每個【標題】右邊、Hint 每個【標題】右邊都有喇叭發音圖示，點選後以所選語音引擎（Windows 預設／Piper）離線播出該段內容（不外送）；依段落語言選語音（中文 zh、日文 ja、英文 en），優先用設定區下拉選定語音，未選或選定不存在時自動辨識：System.Speech 與 SAPI 兩邊已安裝語音全部列舉，依 Culture、SAPI token Language LCID 與語音名稱辨識語言，有該語言語音（任一來源）就用它朗讀；系統沒有該語言語音時在狀態列明確提示安裝路徑（日文：Windows「設定 > 時間與語言 > 語音」新增日文），並以其他可用語音嘗試朗讀，不靜默無聲；點新段落停止上一段，Hint 關閉時停止發音，發音期間 Hint 不逾時自動關閉，播完後滑鼠仍在 Hint 內則取消倒數、離開後重新完整倒數；朗讀中（顯示所用語音名稱）／完成／失敗狀態顯示於主畫面狀態列
- 外語（英文等）內容呈現以及順序：先以中文為主、原文為後，Hint 與主畫面翻譯區順序一致，兩段旁都有喇叭（中文段中文語音、原文段依原文語言語音）：
    - 【外語翻中文】外語翻繁體中文
    - 【原文】外語原文
- 中文內容呈現以及順序：
    - 【原稿翻譯】中文翻英文
    - 【原稿內文】原本提供的原稿
    - 【二次翻譯】英文譯文再翻回中文
    - 【日文翻譯】中文翻日文

## 7. Hint 顯示

- 翻譯後直接在滑鼠旁邊以 Hint 顯示原文與譯文，不搶目標程式輸入焦點、置頂顯示
- Hint 造型：黃色對話氣泡（參考 quick tips 對話框圖以程式繪圖重現，不使用含浮水印原圖），不要燈泡、不要 quick tips 文字
- 氣泡尖角箭頭指向滑鼠游標，框框內擺放譯文
- Hint 氣泡的高度與寬度隨譯文自動調整：短譯文小氣泡；長譯文在最大寬度內換行增高；超過最大高度才在氣泡內捲動（主畫面保留完整版）。寬度上限 500 且不超過螢幕寬度 1/3、高度上限 440 且不超過螢幕高度 1/3，寬度下限 220、高度下限 120（依螢幕工作區夾限）
- Hint 不能超出螢幕寬度與工作區；滑鼠靠近螢幕邊框時，Hint 反方向呈現（靠右氣泡在左、靠左氣泡在右、靠下氣泡在上、靠上氣泡在下，四角組合處理），避免被遮蔽；多螢幕以游標所在螢幕為準
- Hint 顯示時間預設 5 秒（設定區可調 1\~10 秒）；右上角 ✕ 左邊顯示倒數秒數。滑鼠若在 Hint 範圍內，則取消倒數：倒數停止、不減少，數字顯示完整設定秒數，Hint 不自動關閉，最長 10 秒上限在 hover 期間也一併取消，直到滑鼠離開 Hint 範圍。離開後重新開始完整設定秒數倒數，之後即使滑鼠沒有動作（靜止）、再點擊或再切換視窗也持續倒數、不再重置秒數；再移入 Hint 再次取消倒數，離開再重新完整倒數。Hint 不搶焦點（NOACTIVATE）；尚未進入 Hint 時，滑鼠在 Hint 範圍外移動、點擊 Hint 以外或切換前景視窗也會啟動倒數，尚未啟動且滑鼠在 Hint 外靜止時剩餘秒數不減少，但受最長 10 秒上限，到時自動關閉且不將譯文放入剪貼簿；發音中/調整設定中/拖曳中/由齒輪開啟設定中暫停倒數與 10 秒上限。Esc／✕ 仍可手動關閉
- Hint 背景透明度可在設定區調整（預設不透明度 95%，範圍 50%\~100%）；調整透明度或顯示時間時 Hint 不自動關閉並即時反映變化，沒有 Hint 時顯示預覽 Hint，調整結束後倒數恢復
- 按 Esc：Hint 消失，並將譯文放入剪貼簿（中文輸入放英文譯文換行 `==========` 換行原文、外語輸入放中文譯文）
- Esc 放入剪貼簿的譯文，不再觸發翻譯（抑制監控，不無限循環）
- Hint 右上 ✕ 只關閉、不動剪貼簿；複製新內容自動取代舊 Hint
- Hint 上緣邊框左側有齒輪圖示按鈕（程式繪製，hover 提示「開啟設定」，與右上角倒數秒數／✕ 不重疊，大小好點）：點選開啟主程式並切到「設定」頁簽、視窗帶到前景（若縮小到系統匣則還原顯示）；開啟設定期間 Hint 暫停倒數與 10 秒上限，可邊看 Hint 邊改設定，透明度／顯示時間即時反映；顯示主畫面時 Hint 直接關閉（不放剪貼簿、不觸發翻譯、發音一併停止）：包含從系統匣還原開啟主視窗且停在主畫面頁簽、從設定頁簽切回主畫面頁簽、主視窗被帶到前景且主畫面頁簽為目前頁簽；只有主畫面頁簽顯示才關 Hint，齒輪開啟設定頁簽時 Hint 維持顯示。最小化、隱藏或切換到其他視窗後倒數恢復（10 秒上限接續計算）。齒輪點擊不觸發框選翻譯（Hint 內點擊本就不觸發）
- Hint 可用滑鼠拖曳移動位置：按住上緣邊框／標題留白區（避開齒輪、倒數秒數、✕、喇叭按鈕與文字選取區）拖動整個 Hint，游標在可拖曳區顯示移動樣式；拖曳中暫停倒數與 10 秒上限，放開後停在新位置；滑鼠仍在 Hint 內則取消倒數與上限，直到離開 Hint 範圍才重新開始完整設定秒數倒數且靜止也繼續。拖曳後氣泡箭頭隱藏（不再指向原游標位置，避免誤導），Hint 夾限在游標所在螢幕工作區內不超出螢幕；拖曳不觸發框選翻譯、不搶焦點。新 Hint 出現仍依滑鼠游標位置定位並恢復箭頭，手動位置不永久固定

## 8. 安全與其他設計

- 監控暫停開關：主畫面與系統匣選單可暫停／啟用，避免複製敏感內容時自動外送
- 監控游標標記（v3.6.37 改覆蓋層）：完全不碰系統游標——移除所有 SetSystemCursor 系統游標替換/備份/還原邏輯，原本 Windows 游標（所有狀態含編輯游標 I-beam、等待動畫、連結手形、調整大小、程式自訂游標）完全不改變、不重新繪製。啟用監控時以透明、置頂、滑鼠穿透（WS_EX_TRANSPARENT｜WS_EX_LAYERED｜WS_EX_TOOLWINDOW｜WS_EX_NOACTIVATE）小覆蓋視窗，只畫白底圓圈＋深藍「T」，跟隨游標位置顯示在游標圖形右側外側（依目前游標圖形實際像素範圍動態偏移、至少 +14，箭頭/I-beam/手形/調整大小等任何狀態都完全不覆蓋游標圖形任何部分），滑鼠穿透不擋點擊、不搶焦點；游標靠螢幕右邊緣時徽記改到圖形左側外側、靠下改到上側，不超出螢幕，多螢幕以游標所在螢幕為準；游標被程式隱藏時（打字/全螢幕影片）徽記一併隱藏、游標再現自動恢復。關閉監控隱藏覆蓋層；啟動時監控一律啟用並同步顯示（v3.6.38），主畫面勾選、監控快速鍵、系統匣選單切換皆同步。啟動首次以 SystemParametersInfo(SPI_SETCURSORS) 依使用者游標配置重載一次，清除舊版（<=v3.6.36）SetSystemCursor 可能殘留的替換游標，之後不再動系統游標；程式異常結束覆蓋層隨程序消失，不殘留。覆蓋層顯示/隱藏失敗時狀態列明確提示，監控功能本身不受影響
- 單一執行個體：再雙擊 exe 只喚回原視窗，不開第二支搶剪貼簿監控
- 資安提醒：監控開啟時複製或框選的文字會送到所選翻譯引擎（MyMemory／Gemini／LibreTranslate），框選放開先備份原始剪貼簿、模擬 Ctrl+C 複製文字翻譯、還原剪貼簿，失敗才 UIA／原生控制項訊息／WM_COPY／OCR 備援（Ctrl+C/WM_COPY 備份不完整則不執行），確保不遺失原剪貼簿內容；公司敏感內容請先暫停監控（或關閉框選功能）或確認公司政策
- 設定存於 INI（優先程式同目錄 `AI-translator.ini`，不可寫入退回 `%APPDATA%\TeamsHotkeyTranslator\AI-translator.ini`）：程式啟動先讀 INI 作為預設並套用（缺鍵補齊全開啟預設寫回 INI），設定區任何變更立即儲存到 INI 並立即生效，無儲存按鈕；首次無 INI 時自動遷移舊 settings.json 全部舊值（API key、model、引擎、自動啟用、縮小、透明度等保留），之後以 INI 為準。欄位缺失時用預設：所有開關開啟（監控／框選／開啟時縮小／縮小到功能列／開機自動啟用）／Hint 5 秒／不透明度 95%／Logo 3 秒／語音自動／引擎 MyMemory；已有 INI 值不覆蓋；已選引擎不擅自更改
- 發音離線合成、不把文字外送：預設 Windows 內建語音；選 Piper 時以同目錄 `voices/` 的 piper.exe + onnx 模型合成 wav 播放（日文模型需 OpenJTalk、獨立執行檔不支援，改 Windows 語音）。Windows 路徑：System.Speech 與 SAPI COM（SpVoice）兩邊語音都列舉辨識，依段落語言與使用者下拉選擇決定用哪個模型朗讀；System.Speech 啟動失敗／逾時未開始朗讀時自動改用 SAPI 同語言語音備援。實際語音取決於系統已安裝的語言語音（設定 > 時間與語言 > 語音）；日文段無聲通常是未安裝日文語音，程式會在狀態列提示新增日文，設定區可看各語言語音數量並分別測試中／英／日
- API Key 只存本機 INI 並以 Windows DPAPI（CurrentUser）加密（Gemini 與 Libre 皆同，v3.6.33），不寫死在程式內；DPAPI 綁同一使用者與電腦，換電腦需重新填寫；仍請勿分享 INI 檔
- zip 內建一個目錄並將程式放入於此目錄,目錄名稱與程式名稱相同
- 翻譯速度加速（v3.6.29）：剪貼簿以 WM_CLIPBOARDUPDATE 事件即時觸發、去抖動由 350ms 降至 120ms；框選放開後等待由 150ms 降至 30ms、UIA 讀取重試間隔由 120ms 降至 40ms；中文翻譯英文與日文平行請求（二次翻譯依英文結果接續），Hint 翻譯開始即先顯示原文與「翻譯中…」、各段完成即漸進補上，不等全部完成才跳出；譯文快取（最近 50 筆、依引擎/模型區分），相同文字再次圈選/複製立即顯示快取 Hint 不重打 API（手動按鈕強制重翻略過快取，錯誤不快取）；翻譯中又圈選/複製新內容以最新內容優先直接開始新翻譯，舊結果丟棄不再排隊等待。實際速度仍受引擎網路回應影響（MyMemory 免費服務較慢，Gemini 通常較快）。
- 程式啟用時監控一律啟用（v3.6.38）：不論 INI 上次監控開關狀態，讀完 INI 後強制啟用並寫回 INI，主畫面「監控剪貼簿」打勾、T 圈圈覆蓋層立即顯示、系統匣提示監控啟用；執行中手動關閉只影響本次執行，下次啟動再自動啟用；啟動不跳監控狀態 Logo（開啟 Logo 優先）。系統游標完全不改變。

- v3.6.42 框選多策略讀取：debug log 證實 Notepad++（Scintilla）框選 UIA 5 次皆 len=0、`textPatternElems=0`，框選改三策略依序讀取（UIA 連續 2 次 `textPatternElems=0` 提早結束重試 → 原生控制項訊息 Scintilla/Edit/RichEdit/ComboBox/ListBox 不動剪貼簿 → WM_COPY 備份還原，備份不完整不執行、監控抑制防誤觸發）；候選視窗於計時器當下擷取，策略1+2 背景執行緒、策略3 UI 執行緒；log 記錄每策略 class/len/diag 與 `success strategy=uia/native/wmcopy`（不記內容），三策略皆失敗狀態列說明；設定區標籤改「框選直接翻譯」，tooltip/說明改三策略與剪貼簿還原保證。
- v3.6.41 不限定程式：移除 Teams 限定，框選直接翻譯與剪貼簿監控在任何程式（瀏覽器、Office、記事本、PDF、Teams 等）都有效，無前景程式名稱/視窗標題/process 過濾（檢查確認程式邏輯原本即無 Teams 過濾，僅文件與提示文字以 Teams 為例；舊 AppData 資料夾名 TeamsHotkeyTranslator 保留供舊設定遷移，不屬使用限定）。
- v3.6.40 框選強化：UIA 多路徑（焦點/按下/放開點+祖先 Control/Raw、根元素 FindAll TextPattern 喚醒 Chromium/Electron）、5 次重試約 1.1 秒、前景同 process 不誤擋；診斷 log `AI-translator-debug.log`（程式目錄旁，>512KB 輪替，只記距離/程式名/UIA 結果/長度不記內容），狀態列顯示失敗原因。保持不動剪貼簿、不模擬 Ctrl+C；若 UIA 不暴露選取（log textPatternElems=0），替代方案為使用者同意才啟用的複製後還原剪貼簿模式，未擅自啟用。
- v3.6.43 網址去除與 Muse 框選修復：翻譯前去除內文網址（http/https/www.），去除後為空值不理會（不跳 Hint、不打 API），有文字內容翻譯剩餘文字，框選與剪貼簿監控皆適用，原文區/Hint 原稿保留原稿（含網址）。Muse 等 Electron/WebView2 對話框選不翻譯修復：轉譯子視窗（Chrome_RenderWidgetHostHWND）屬不同程序，候選視窗歸屬改以「根視窗子孫或同 PID」判定（原只認同 PID 會濾掉轉譯視窗），EnumChildWindows 一併收集 Chromium 轉譯子視窗，WM_COPY 最多試 8 個候選；自家視窗判定以 PID 為準（IsOwnProcessWindow），Muse 程式名稱不影響判定。debug log 記錄每策略結果與 only-urls 略過。
- v3.6.44 Muse 框選 Ctrl+C 策略、前景放寬與路徑去除：debug log 判定 Muse 本體框選 rootProc=Muse.Root、candidates=Chrome_WidgetWin_0/Microsoft.UI.Content.DesktopChildSiteBridge/WinUIDesktopWin32WindowClass，UIA textPatternElems=0、native=no-native-control、WM_COPY 三候選皆 seqChanged=False（WinUI/WebView 的 WM_COPY 不觸發複製），三策略全失敗；另多次 skip: foreground changed fg=Muse.Root（其他程式框選時前景變 Muse.Root 被略過）。修復：新增策略4 模擬 Ctrl+C（SendInput，僅前三策略全失敗且前景即框選程式時執行，備份還原剪貼簿、抑制監控、修飾鍵保護，log 記錄 strategy=ctrlc）；前景判定放寬，改以框選按下點視窗為準繼續讀取（候選焦點同時擷取前景與框選根視窗執行緒）；內文路徑去除（C:\、UNC、~/、相對路徑、sandbox:// 等，去除後空值不理會、有文字只翻文字、原稿保留，日期與 and/or 不去除）。
- v3.6.45 網頁框選修復：log 判定 msedge 框選 UIA 5 次重試約1.7秒（textPatternElems=6 但 len=0）、WM_COPY 三候選各等300ms、Ctrl+C 等800ms，失敗路徑共約3.45秒，選取在複製前已被清除而全失敗（先前同 Edge 曾 UIA 成功）。修復：框選放開計時器 30→10ms；UIA 最多2次嘗試（間隔80ms）空選取即提早進後續策略；WM_COPY 每候選等待 300→80ms；Ctrl+C 送鍵後輪詢400ms無變化重送一次再輪詢600ms，log 記錄每次送鍵 seqChanged 與前景/根視窗程式；log 增加每策略 ms/elapsed 與 totalMs 耗時。
- v3.6.46 OCR 截圖辨識備援：log 證實網頁框選選取從一開始就讀不到（msedge drag px=135，UIA attempt1 len=0（445ms）、WM_COPY 三候選與 Ctrl+C 兩次皆 seqChanged=False，四策略全失敗）。新增策略5：放開當下擷取框選矩形截圖（外擴、至少120x28）存記憶體，四策略全失敗時以 Windows 內建 OCR（Windows.Media.Ocr，zh-Hant/zh-TW/en）辨識翻譯，截圖不存檔、log 只記長度，結果同樣去除網址/路徑、空值不理會；無辨識語言狀態列提示安裝中文 OCR 語言套件；Tesseract 需下載、先以內建為主。

- v3.6.47 OCR 修復與 T 圈圈開關：log 顯示 OCR diag=ocr-ex=ArgumentException hr=0x80070057，主因 CreateCopyFromBuffer 寬高參數型別為 Int32、舊版誤傳 uint 經反射被 WinRT 拒絕；改傳 Int32，另加尺寸夾在引擎 MaxImageDimension 內、像素長度驗證、建構子＋CopyFromBuffer 備援、每步 step 記錄於 diag。新增設定「顯示游標旁 T 圈圈」預設開啟（INI [General] ShowCursorBadge）；關閉時覆蓋層完全不建立/既有直接 Dispose，可隔離驗證覆蓋層是否影響框選/UIA——覆蓋層滑鼠穿透（WS_EX_TRANSPARENT）、不啟用（WS_EX_NOACTIVATE）、不搶焦點，理論上不影響 UIA 選取讀取，關閉後框選若恢復才代表有關。UIA 第一次嘗試改快速路徑（只查焦點/放開/按下點與祖先，不做 FindAll 全樹搜尋，祖先深度 12），第二次才深搜，縮短 attempt1 耗時。

- v3.6.48 框選 Ctrl+C 優先：依使用者提議改為保留原始剪貼簿 → 框選文字 → 複製到剪貼簿 → 進行翻譯 → 還原剪貼簿。框選放開當下立即備份原始剪貼簿全部格式、模擬 Ctrl+C、讀取文字先啟動翻譯、finally 還原原始剪貼簿；備份不完整不執行，前景/修飾鍵保護維持，還原期間抑制自家監控誤觸，log 記錄 `success strategy=ctrlc-first` 與耗時。不先跑 UIA／原生／WM_COPY 拖延選取時機；Ctrl+C 失敗後才依序 UIA → 原生控制項訊息 → WM_COPY 備援，OCR 最後。

- v3.6.49 框選三項修復：log 判定 msedge 框選 drag px=141，ctrlc-first 兩次送鍵皆 seqChanged=False、UIA len=0（textPatternElems=6）、native=no-native-control、WM_COPY 三候選皆 seqChanged=False、OCR NullReferenceException hr=0x80004003 step=wait-result，五策略全失敗。修復：(1) Ctrl+C 送鍵改掃描碼 KEYEVENTF_SCANCODE（Ctrl 0x1D、C 0x2E，含按下/放開，ctrlHeld 時只送 C）；每次送鍵前不搶焦點地確認前景根視窗即框選程式（或同程序），前景已變不送；log 記 method=scancode、fgOk、前景視窗標題與程序名。WH_MOUSE_LL 回呼檢查確認所有路徑一律 CallNextHookEx、不攔截不吞事件（原本即如此，本版加註保證），確保選取正常形成。(2) OCR WinRT IAsyncOperation 等待防呆：RecognizeAsync 方法、operation、Status 屬性與其值、GetResults 方法、result、Text 屬性逐一 null 檢查；Status 取不到時短等後直接試 GetResults；例外 diag 記 step/status/hr/lang/size，不可再 NullReference。(3) 選取不存在（五策略皆讀不到）時 log 記 selection-not-found hint=confirm-highlighted-selection，狀態列提示「請確認文字已反白選取再框選」。Assembly/File/Informational 版本、INI Version、UserAgent 全升 3.6.49。
- v3.6.50 錯誤 Log：程式（未處理例外含 UI 執行緒/AppDomain/背景工作、hook/熱鍵/剪貼簿/INI 儲存/覆蓋層/Hint/Logo 等狀態列錯誤）、翻譯（引擎請求失敗、429 請求限制、404 模型、金鑰/授權、網路，含引擎與 model）、語音（Windows 語音/SAPI/Piper 下載/執行/播放）發生任何錯誤時，一併寫入程式目錄旁 `AI-translator-debug.log`，格式 `時間 ERROR [program/translation/voice] 錯誤訊息 ex=例外型別 hr=HRESULT exMsg=...`；狀態列顯示的錯誤訊息同步寫入並依內容分類。Log 不記錄 API Key（疑似 Key/token 一律遮罩 ***），翻譯/朗讀內容只記長度不記全文；同一錯誤 2 秒內重複只記一次防洗版；輪替維持（>512KB 清除重寫），目錄不可寫退回 AppData，寫入失敗不影響程式運作。Assembly/File/Informational 版本、INI Version、UserAgent 全升 3.6.50。
- v3.6.51 前景帶回與 OCR AsTask：log 證實 fg=msedge 時 ctrlc-first 成功（len=9），但 root=msedge、fg=Muse.Root（第二螢幕）時 ctrlc-first skipped fg-mismatch 直接跳過、其餘策略全失敗，且 OCR status=-2（ocr-getresults-missing）。修復：前景不一致時先以 AttachThreadInput＋SetForegroundWindow/BringWindowToTop 把框選根視窗帶到前景再送 Ctrl+C（log 記 bring-fg origFg/setFg/bringTop/nowFgOk，送完不還原原前景，帶不到才跳過）；OCR 改以 WindowsRuntimeSystemExtensions.AsTask<OcrResult> 轉 Task 等待取結果（COM 物件反射取不到 Status/GetResults）。Assembly/File/Informational 版本、INI Version、UserAgent 全升 3.6.51。
- v3.6.52 框選 UIA 策略強化（借鑑 InstantTranslate 概念）：借鑑 franklai-rise/InstantTranslate（MIT License，Copyright (c) 2026 Frank Lai）Edge UIA 取詞作法概念、自行實作未複製程式碼，維持五策略順序（Ctrl+C 優先→UIA→原生控制項訊息→WM_COPY→OCR）與 log 格式（只記長度/diag 不記內容、錯誤寫入 AI-translator-debug.log）。(1) 選區節點多路徑：焦點元素先驗證屬框選視窗（同 PID 或根視窗相同，Edge PDF renderer 不同 PID 時以根視窗歸屬判定，同程序但屬另一頂層視窗拒絕）才讀、祖先深度 12→32、密碼欄位跳過、失效節點不中斷後續路徑、選取文字上限 20000。(2) Edge/PDF 可見文件優先搜尋：深搜改 IsOffscreen=false TreeWalker＋CacheRequest（只快取 ControlType/IsOffscreen/BoundingRectangle/IsPassword/IsTextPatternAvailable，不快取名稱與內文）有界遍歷上限 256 節點，候選依含框選點＞可見＞離屏但含點排序，離屏分支不展開，diag 記 visibleDocNodes/textPatternElems。(3) Edge 無障礙啟用恢復：僅 msedge，SPI_GETSCREENREADER 原本已開啟則不動，否則 SPI_SETSCREENREADER 100ms 短脈衝（SPIF_SENDCHANGE）喚醒休眠 renderer 無障礙樹、結束還原 0，讀不到時 refresh 後以全新節點重讀（不重用舊節點/範圍）；按視窗（PID+HWND）限頻一般 15 秒、失敗恢復冷卻 250ms、最多追蹤 64 視窗，diag 記 edge-activate/edge-activate-refresh/edge-activate-throttled。(4) 取詞逾時取消底層讀取：每次 UIA 嘗試專屬背景執行緒（CoInitializeEx MTA＋CoEnableCallCancellation），逾時 800ms 以 CoCancelCall 取消底層 COM 呼叫、diag uia-timeout、立即進後續策略不阻塞；同時最多 2 個實體讀取、同目標程序單飛（diag uia-busy），名額實體讀取結束才釋放（逾時不釋放）。(5) 失敗限頻/退避：同視窗深搜空結果 1 秒內不重複遍歷（diag deep-throttled）。Assembly/File 版本 3.6.52.0、Informational/INI Version/UserAgent 3.6.52。Linux 無法實測 Windows GUI/UIA，需 Windows 實機驗證 Edge 網頁/PDF 框選與 log diag。
- PaddleOCR 升級與 Muse 框選強化（v3.6.53）：OCR 引擎可選 Windows 內建（預設）/PaddleOCR（INI `[Ocr] Engine`，設定頁「OCR 辨識」區塊下拉＋下載按鈕＋進度）。PaddleOCR 為 PP-OCRv5 mobile（det 約4.8MB＋rec 約16.5MB＋字典，中英日，PaddlePaddle/RapidAI Apache-2.0）＋ONNX Runtime 1.20.1（Microsoft MIT，原生 zip 約65MB 解壓只保留 dll），下載至程式同目錄 `ocr/`（同 Piper 作法：已存在覆蓋重下、.part 暫存成功才覆蓋、啟動背景檢查模型更新只提示不自動下載）；推論反射載入 managed dll 維持單檔 exe，截圖只在記憶體、log 只記長度，模型未下載/辨識失敗退回 Windows OCR 並寫 ERROR [program] log。Muse.Root 等 WebView 程式框選：放開先截圖、Ctrl+C 分段輪詢快速嘗試，失敗跳過 UIA 深搜/原生/WM_COPY 直達截圖 OCR；一般程式維持五策略順序。Linux 無法實測 Windows GUI/ONNX 推論，需實機驗證下載與辨識（log diag engine=paddle/detBoxes/lines）。

- PaddleOCR 下載修復（v3.6.54）：解壓改 .NET ZipArchive，不再用 Shell COM（.part 副檔名不認 zip 回 E_FAIL 為失敗主因）；下載逐步 log（paddle-step/paddle-download/paddle-extract 含檔案大小）、失敗中文說明步驟、每檔重試 3 次並驗證完整大小，.part 覆蓋邏輯維持。
