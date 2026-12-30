# AI-translator v3.6.54

Windows 剪貼簿即時翻譯工具：**複製純文字就自動翻譯**（**框選文字放開滑鼠也會直接翻譯**，設定區可關），譯文 Hint 直接出現在滑鼠旁，
按 **Esc** 關閉 Hint 並把譯文放入剪貼簿，貼回原程式即可。
**不限定使用程式**：在瀏覽器、Office、記事本、PDF、Teams 等任何程式複製或框選文字都有效。
免安裝、單檔 exe，Windows 10/11 雙擊 `AI-translator.exe` 執行（使用系統內建 .NET Framework 4.x，不需另外安裝）。
程式圖示使用 Muse 小圖示（視窗、系統匣與 exe 檔案圖示相同）。

## 第一次執行：解除封鎖（SmartScreen）

本程式未經受信任憑證簽章，Windows 可能跳 SmartScreen「Windows 已保護您的電腦」警告。
目前採用 **Windows 內建的「解除封鎖」** 方式處理（這是使用者對自己下載檔案的信任確認，
與在警告畫面點「仍要執行」同等級）：

1. **解壓前（建議）**：對下載的 `ai-translator.zip` 按右鍵 →「內容」→
   在下方勾選「解除封鎖」→「確定」，再解壓縮，雙擊 `AI-translator.exe` 執行。
2. **已解壓縮**：對 `AI-translator.exe` 按右鍵 →「內容」→ 勾選「解除封鎖」→「確定」，再執行。
   （若「內容」視窗下方沒有「解除封鎖」勾選項，表示該檔案沒有被標記封鎖，直接執行即可。）
3. **PowerShell 指令**（擇一，路徑依實際存放位置調整）：

   ```powershell
   Unblock-File -Path "$env:USERPROFILE\Downloads\ai-translator.zip"
   Unblock-File -Path "$env:USERPROFILE\Downloads\AI-translator\AI-translator.exe"
   ```

注意：

- **每一版新下載的檔案都要重新做一次**解除封鎖，舊版的信任確認不會沿用到新版檔案。
- 解除封鎖只移除下載標記，不會改變 exe 本體內容。
- 若公司電腦以政策封鎖未簽章程式（AppLocker／WDAC 等），解除封鎖也無法執行，
  此時仍需 IT 放行，請不要繞過公司管控。

## 用法

1. 第一次使用：預設翻譯引擎 **MyMemory（免 key）**，雙擊 exe 後直接複製文字即可翻譯，不用先設定。
   想要親切、口語化的譯文，可到「設定」頁簽把引擎切換為 **Gemini** 並填入 API Key
   （到 Google AI Studio：aistudio.google.com 申請），model 為下拉選項（預設 `gemini-3.5-flash-lite`；清單依 Google 官方 Gemini API Models 文件 2026-12-30 查證，僅列適合文字翻譯的模型：gemini-3.5-flash-lite、gemini-helium、gemini-4-hydrogen、gemini-4-neon、gemini-4-carbon、gemini-3.8-flash、gemini-3.6-flash、gemini-3.1-flash-lite、gemini-3.1-pro-preview、gemini-3-flash-preview、gemini-2.5-flash-lite；也可自行輸入清單外模型，INI 既有自訂模型保留為選項不覆蓋；舊 INI 的 gemini-2.5-flash 啟動時自動遷移更新並寫回 INI）（填入即立即儲存並生效，沒有儲存按鈕）。
   選 Gemini 但沒填 key 時，複製的文字不會被送出，只會跳提示。
2. 在任何程式（瀏覽器、Office、記事本、PDF、Teams 等）**複製純文字**（Ctrl+C），或**拖曳框選文字後放開滑鼠**（雙擊選字也可以；
   框選放開當下程式立即依「**保留原始剪貼簿 → 框選文字 → 複製到剪貼簿 → 進行翻譯 → 還原剪貼簿**」流程處理（v3.6.48）：
   先備份原始剪貼簿全部格式，備份不完整則不執行；前景即框選程式且修飾鍵保護通過時以掃描碼（KEYEVENTF_SCANCODE，Ctrl 0x1D／C 0x2E，v3.6.49）模擬 Ctrl+C（送鍵前確認前景根視窗即框選程式、不搶焦點，log 記 `method=scancode` 與前景標題／程序名；全域滑鼠 hook 一律 CallNextHookEx 不攔截不吞事件），
   讀到文字先啟動翻譯、再還原原始剪貼簿，還原期間抑制自家監控誤觸，確保最終剪貼簿不變。
   Ctrl+C 失敗後才依序以 **UI Automation** → **原生控制項訊息**（Scintilla/Edit/RichEdit/ComboBox/ListBox）→
   **WM_COPY**（同樣備份還原）備援，**OCR 截圖辨識最後**（Windows 內建 OCR，截圖只在記憶體不存檔）；
   可在設定區關閉「框選直接翻譯」；全部讀法皆讀不到時狀態列會提示「請確認文字已反白選取再框選」並請手動 Ctrl+C（v3.6.49）），
   程式自動判斷語言並翻譯：
   - **中文內容** → 依序呈現【原稿翻譯】中文翻英文、【原稿內文】原本提供的原稿、
     【二次翻譯】英文譯文再翻回繁體中文、【日文翻譯】中文翻日文。
   - **外語（非中文）內容** → 先以中文為主、原文為後：【外語翻中文】繁體中文譯文在前、
     【原文】外語原文在後（Hint 與主畫面翻譯區順序一致，兩段旁都有喇叭可朗讀）。
3. 翻譯完成後 **Hint 以黃色對話氣泡出現在滑鼠游標旁**（圓角氣泡、深色描邊、半調網點陰影，
   造型參考 quick tips 對話框圖以程式繪圖重現，沒有燈泡、沒有 quick tips 文字），
   譯文放在氣泡框框內，**氣泡尖角箭頭指向游標**，不搶目標程式的輸入焦點。
   氣泡方向依游標位置自動選擇：游標靠右時氣泡在游標左側、箭頭向右指游標；
   靠左時氣泡在右側、箭頭向左；靠下時氣泡在上方、箭頭向下；靠上時氣泡在下方、箭頭向上，
   四角組合也會反方向呈現，Hint 整體不會超出游標所在螢幕工作區。
   **氣泡寬高隨譯文自動調整**：短譯文小氣泡；長譯文先在最大寬度內換行增高，
   超過最大高度才在氣泡內捲動（主畫面有完整版）。寬度上限 500 且不超過螢幕寬度 1/3、
   高度上限 440 且不超過螢幕高度 1/3，寬度下限 220、高度下限 120。
   量測以 Hint 正黑體內文 9pt、【】標題 12pt 的實際排版計算，含內距、箭頭與發音圖示空間。
   每個【標題】右邊有**喇叭發音圖示**，點選即以所選語音引擎（Windows 預設／Piper）離線朗讀該段內容
   （中文／日文／英文依段落語言選語音，找不到對應語音用系統預設；點新段落會停止上一段，
   發音期間 Hint 不會逾時關閉；播完後滑鼠仍在 Hint 內則取消倒數，離開後重新完整倒數）。
4. **Hint 預設顯示 5 秒**（設定頁簽可調 1~10 秒），右上角 ✕ 左邊會顯示剩餘倒數秒數。
   **滑鼠若在 Hint 範圍內，則取消倒數**（移到喇叭、文字區、✕ 上都算）：倒數停止、不減少，
   數字顯示完整設定秒數，Hint 不自動關閉，**最長 10 秒上限在 hover 期間也一併取消**，
   直到滑鼠離開 Hint 範圍。**離開後重新開始完整設定秒數倒數**，之後即使滑鼠靜止不動、
   再點擊或再切換視窗也持續倒數、不再重置秒數，設定秒數（預設 5）到時自動消失；
   再移入 Hint 再次取消倒數，離開再重新完整倒數。
   Hint 本身不搶焦點；尚未進入 Hint 時，點擊 Hint 以外任何地方、切換前景視窗，
   或滑鼠在 Hint 範圍外移動，也會啟動倒數。尚未啟動且滑鼠在 Hint 外靜止時剩餘秒數不減少，
   但受最長 10 秒上限，到時自動關閉。
   發音中、調整設定中、拖曳中與齒輪開啟設定期間暫停倒數及 10 秒上限。
   逾時關閉**不會**把譯文放入剪貼簿。
5. 按 **Esc**：Hint 消失，並把**譯文放入剪貼簿**（中文輸入放英文譯文、換行 `==========`、換行原文；
   外語輸入放中文譯文），直接 Ctrl+V 貼回原程式。
   **Esc 放入剪貼簿的譯文不會觸發再次翻譯**（程式會抑制這次監控，不會無限循環）。
6. 不想放譯文時，點 Hint 右上 **✕** 只關閉、不動剪貼簿；複製新內容也會自動取代舊 Hint。
7. Hint **上緣邊框左側有齒輪圖示**，點選直接開啟主程式「設定」頁簽並帶到前景（縮小到系統匣也會還原）；開啟設定期間 Hint 倒數與 10 秒上限暫停，可邊看 Hint 邊調整透明度／顯示時間即時反映，切回主畫面時 Hint 直接關閉（不放剪貼簿、停止發音），最小化或切換到其他視窗後倒數恢復；從系統匣還原或把主視窗帶到前景且停在主畫面頁簽時，Hint 也會直接關閉。
8. Hint **可以拖曳移動**：按住上緣邊框／標題留白區（避開齒輪、倒數、✕、喇叭與文字區）拖動整個 Hint，游標會顯示移動樣式；拖曳中倒數與 10 秒上限暫停，放開後滑鼠仍在 Hint 內則取消倒數，直到離開 Hint 範圍才重新完整倒數。拖曳後箭頭會隱藏（不再指向原游標），Hint 不會超出螢幕工作區；下次新 Hint 仍出現在滑鼠旁，手動位置不會固定。

翻譯原則為親切、口語化：譯文自然像日常對話、語氣親切，但意思準確不增刪資訊；
不參考先前對話，只對單次複製的內容翻譯，保留專有名詞、數字、連結、程式碼與原有斷行，
只輸出譯文不加解釋。Gemini 引擎以親切口語化 prompt 執行上述原則（中翻英、中翻日、
外語翻繁中、英翻中二次翻譯皆適用）；MyMemory／LibreTranslate 為機器翻譯，無法控制風格，
屬一般機翻，親切口語化效果以 Gemini 引擎最完整。MyMemory 品質普通且免費額度有限，長文會自動分段。
呈現字型為微軟正黑體；主畫面（翻譯視窗）原文區與翻譯區內文 9pt、【】標題 12pt，與 Hint 一致（內文 9pt、【】標題 12pt），段落間斷行 8pt。主畫面原文與翻譯區每個【標題】右邊都有發音圖示。

**翻譯錯誤提示（v3.6.28）**：若因請求限制（429／額度用完／請求太頻繁）無法翻譯，Hint 內會在最上方顯示【翻譯錯誤與解決方案】中文訊息，說明目前引擎的額度限制並提供解決方案（稍後再試／等額度重置、到「設定」改用 Gemini 並填 API Key、改用自架 LibreTranslate、縮短文字與降低連續複製頻率等，依當下引擎給對應建議）；主畫面翻譯區同步顯示相同中文錯誤與解決方案。其他翻譯錯誤（網路連線、逾時、404 模型不存在、金鑰錯誤、授權失敗、服務暫時異常、沒有譯文等）同樣在 Hint 與主畫面顯示中文簡要原因與建議，不會只丟英文或 JSON 原始錯誤。中文一次會送出多次請求（英文、日文、二次翻譯），撞到請求限制後程式不會再連打後續段落，同一錯誤只顯示一次（失敗段落合併列出）。

## 主畫面

- **原文／翻譯**兩區，固定視窗大小，不能拖邊框縮放、不能最大化。
  （下方獨立「二次翻譯」區已刪除，【二次翻譯】段就在翻譯區內，不再重複顯示。）
- **喇叭發音圖示**：原文標題旁有喇叭，點選朗讀原文區內容；翻譯區每個【標題】
  （【原稿翻譯】【原稿內文】【二次翻譯】【日文翻譯】或【外語翻中文】）旁都有喇叭，
  點選朗讀該段。朗讀時主畫面下方狀態列會顯示「朗讀中：【標題】…」，失敗會顯示原因，不會靜默無聲。
- **監控剪貼簿**勾選框：啟用監控時，游標旁以透明、置頂、滑鼠穿透的覆蓋層顯示白底圓圈深藍「T」（v3.6.37；完全不碰系統游標，原本 Windows 游標所有狀態含編輯游標 I-beam 完全不改變、不重新繪製，T 圈圈依游標圖形實際範圍動態偏移到圖形外側跟隨顯示，完全不覆蓋游標圖形任何部分，滑鼠穿透不擋點擊、不搶焦點；靠螢幕邊緣自動改到圖形另一側外側不超出螢幕），方便一眼看出監控中；取消勾選即暫停監控（複製與框選都不會自動翻譯）並隱藏 T 圈圈，可用「翻譯剪貼簿內容」、
  「翻譯原文區內容」按鈕手動翻譯；「複製譯文」按鈕把目前譯文放入剪貼簿（同樣不會觸發再次翻譯）。
- 系統匣圖示右鍵選單也可開關監控。

## 設定

- **所有開關預設開啟**：監控、框選直接翻譯、開啟時自動縮小到功能列、自動縮小到功能列、
  隨 Windows 開機自動啟用，預設皆開啟；已有 INI 時以 INI 為準不覆蓋，僅首次啟動用全開啟預設。例外：**監控每次程式啟動一律啟用**（v3.6.38），不論 INI 上次監控開關狀態，啟動後主畫面「監控剪貼簿」打勾、T 圈圈顯示、系統匣提示監控啟用，並將 INI 寫為啟用；執行中手動關閉只影響本次執行，下次啟動再自動啟用，啟動不跳監控狀態 Logo（開啟 Logo 優先）。
- **Logo（程式開啟／離開／監控狀態）**：程式開啟（隨機見面用語）、離開（隨機離別用語），以及啟用監控（副標「翻譯監控已啟用」）／關閉監控（副標「翻譯監控已關閉」）時於螢幕中間顯示，開啟/縮小主畫面不顯示；監控狀態 Logo 樣式同開啟/離開 Logo、秒數同 Logo 設定、點一下提前關閉、不阻擋操作，主畫面勾選／監控快速鍵／系統匣選單切換皆會顯示，程式啟動時不另跳監控 Logo（開啟 Logo 優先，不疊加）。顯示秒數預設 3 秒（設定區可調 1~10 秒，存 INI、變更立即生效；舊 INI 已有值以 INI 為準）。圖框 640×380、無邊框，名稱下方小字顯示程式版本（如 v3.6.54），名稱、版本與用語完整顯示不被遮住；主畫面抬頭（視窗標題列）顯示「Ai-Translator v3.6.52」，版本號以 Assembly 版本自動帶入；游標移到系統匣（狀態列）小 icon 時，提示文字亦顯示版本號與監控狀態，如「Ai-Translator v3.6.50（監控啟用）」，切換監控時同步更新。
- **開啟時自動縮小到功能列**：預設開啟。Logo 關閉後直接縮到右下角系統匣、不出現主畫面
  （監控照常運作，雙擊圖示開啟主畫面）；取消勾選則 Logo 後顯示主畫面。開機自動啟動同樣適用。
- **隨 Windows 開機自動啟用**：預設開啟，勾選後目前使用者登入時自動啟動（HKCU Run 註冊 `AI-translator`，
  舊版 `AITranslator` 註冊會自動清除，避免兩支一起啟動）。
- **翻譯引擎**：可切換 **MyMemory（預設、免 key）／Gemini（自填 API Key、model）／
  LibreTranslate（自架 endpoint，API Key 選填）**。舊設定已選的引擎會保留，不會被擅自改掉；
  只有新安裝／無設定時預設 MyMemory。欄位啟用邏輯：選 MyMemory 時 Gemini 與 Libre 欄位全部
  Disabled（灰色）；選 Gemini 時 Libre Disabled；選 Libre 時 Gemini Disabled；Disabled 不清除已填值。
  Key 只存本機 INI 並以 Windows DPAPI 加密（Gemini/Libre 皆同，綁同一 Windows 使用者與電腦，換電腦需重新填寫；舊明文 Key 啟動時自動加密遷移並清除），仍請勿分享 INI 檔。
- **框選直接翻譯**：預設開啟。在其他程式拖曳框選文字（位移超過 8px）或雙擊選字，
  放開滑鼠當下立即依「**保留原始剪貼簿 → 框選文字 → 複製到剪貼簿 → 進行翻譯 → 還原剪貼簿**」流程處理（v3.6.48），Hint 出現在滑鼠旁：
  先備份原始剪貼簿全部格式並深複製，備份不完整則不執行 Ctrl+C；前景不一致時先把框選視窗帶到前景再送（v3.6.51，log 記 bring-fg），Shift/Alt/Win 按住先等放開、仍按住不執行；
  模擬 Ctrl+C 後以剪貼簿序號變化判定成功，讀到文字先啟動翻譯、finally 還原原始剪貼簿（原本空還原為空），
  執行與還原期間抑制自家剪貼簿監控誤觸，確保使用者最終剪貼簿不變；log 記錄 `success strategy=ctrlc-first` 與耗時。
  Ctrl+C 失敗後才依序備援：**UI Automation**（TextPattern）→ **原生控制項訊息**
  （Scintilla/Edit/RichEdit/ComboBox/ListBox）→ **WM_COPY 備份還原** → **OCR 截圖辨識**（最後，截圖只在記憶體不存檔）。
  不先跑 UIA／原生／WM_COPY，避免等待期間選取被清除。框選後前景變為其他程式（如 Muse 視窗在前景、框選第二螢幕 Edge）時，先把框選視窗帶到前景再送 Ctrl+C（v3.6.51），帶不到才跳過並跑備援；OCR 改以 AsTask 等待 WinRT 結果（修 status=-2）。
  全部讀法皆讀不到時狀態列會提示原因，需要時手動 Ctrl+C 仍會自動翻譯。單純點擊、拖曳視窗標題列／捲軸／滑桿、在 AI-translator 自己視窗或
  Hint 內框選都不會觸發；監控暫停時框選不觸發。敏感內容請先暫停監控或關閉此功能。
  程式只偵測滑鼠拖曳、不側錄鍵盤內容；暫停監控／關閉此功能／結束程式時滑鼠 hook 立即卸載。
  診斷 log `AI-translator-debug.log`（程式目錄旁）記錄 Ctrl+C 優先與各備援的 class／文字長度／diag、成功策略
  （`success strategy=ctrlc-first/uia/native/wmcopy/ocr`）與耗時，不記內容。
- **監控開關快速鍵**：全域快速鍵開關是否監控剪貼簿，預設 `Ctrl+\``，縮在系統匣/背景時亦有效。
  快速鍵欄位唯讀（Disabled），點「錄製快速鍵」（按鈕改顯示「請按組合鍵…」）後按組合鍵，當下即顯示於欄位、按鈕改回「錄製快速鍵」、寫入 INI 並註冊為全域組合鍵，不需再按按鈕確認；Esc 取消
  （至少一個 Ctrl/Alt/Shift/Win + 主鍵，Esc 取消恢復原值），立即生效並寫入 INI；
  被其他程式占用時狀態列提示並保留舊快速鍵。熱鍵啟用監控時主畫面「監控剪貼簿」打勾，
  暫停則取消勾選。主畫面勾選、監控快速鍵、系統匣選單切換監控時，游標旁 T 圈圈覆蓋層會同步出現/消失；
  啟動時監控一律啟用，T 圈圈同步顯示。完全不碰系統游標（不替換、不重新繪製），
  原本 Windows 游標所有狀態（含 I-beam、等待動畫、程式自訂游標）保持原樣；
  啟動首次會重載一次 Windows 游標配置，清除舊版替換游標殘留。
- **Hint 顯示時間**：預設 5 秒，可設 1~10 秒（舊設定 0 視為 10、超過 10 夾限 10），調整後立即生效並寫入 INI。Hint 右上角 ✕ 左邊顯示倒數；滑鼠在 Hint 內時取消倒數與最長 10 秒上限（數字顯示完整秒數），離開 Hint 範圍後重新完整倒數，之後滑鼠靜止、再點擊或再切換視窗也持續倒數、不再重置秒數；尚未進入 Hint 且滑鼠在外靜止時受最長 10 秒上限。逾時自動關閉且不放譯文到剪貼簿。調整顯示時間或透明度時 Hint 不會自動關閉並即時反映變化；調整透明度時 Hint 移到主程式視窗邊框旁、不停留在螢幕邊框；當下沒有 Hint 時會顯示預覽 Hint，調整結束或離開控制項後倒數恢復，預覽按 Esc／✕ 關閉且不放剪貼簿。
- **Hint 背景透明度**：滑桿調整不透明度，預設 95%（透明度 5%），範圍 50%~100%，調整後立即生效並寫入 INI。
  因 WinForms 文字控制項不支援背景 alpha，透明度以視窗 Opacity 實現，文字會同步略淡；最低 50% 確保可讀可點。
- **語音引擎**：語音引擎選擇與 Windows 語音設定在「語音朗讀」段，Piper 區塊（說明/中英日選擇與下載/狀態）在「翻譯引擎與金鑰」正上方；Label 靠左原位不動，下拉放寬左移、右邊一律對齊設定區右緣；Windows 語音（預設）／Piper 語音下拉選擇、立即生效存 INI。選 Windows 語音時 Piper 控制（語音選擇／下載語音包）全部 Disabled，選 Piper 時 Windows 語音設定（中/英/日下拉、重新偵測、開啟 Windows 語音設定）全部 Disabled；發音測試測目前引擎。Disabled 不清除已下載語音包或已選設定。
- **Piper 語音包**：選 Piper 時可點選下載中/英/日語音包（中文 zh_CN-huayan-medium 約60MB、英文 en_US-amy-medium／en_US-lessac-medium 約63MB、日文 ja_JP-hi_fi_captain-medium 約77MB；來源 HuggingFace rhasspy/piper-voices；piper 執行檔約22MB 來源 GitHub rhasspy/piper 2023.11.14-2，下載語音包時一併下載）。全部放在主程式同目錄 `voices/`，不經 Windows 語音設定；下載有進度/完成/失敗提示，已安裝可直接選用測試，已存在時點下載會覆蓋重新下載（失敗保留原檔）。每次程式執行時若設定為 Piper，會背景檢查語音包更新（比對線上雜湊/大小），有更新在 Piper 狀態區提示、不自動下載。日文模型需 OpenJTalk、獨立 piper.exe 不支援，日文改以 Windows 語音朗讀。
- **Windows 語音模型下拉選項**：中文語音、英文語音、日文語音各一個下拉，列出系統已安裝該語言的
  全部語音模型（名稱、語言、來源），預設「自動（依語言）」；有多個模型可自行挑選，
  選定後立即生效並寫入 INI，選定語音不存在時自動退回辨識。
- **發音測試**：「測試中文／英文／日文語音」分別以目前選定（或自動）語音朗讀該語言測試句，
  下方顯示各語言可用語音數量與名稱；裝了新語音後按「重新偵測語音」更新下拉與清單。
  語音朗讀說明下方有「**開啟 Windows 語音設定**」按鈕，點選直接開啟 Windows 語音設定畫面
  新增語言語音（開啟失敗會退回時間與語言頁或顯示手動路徑）。
  某語言沒聲音時先看這裡：該語言語音 0 個 = 系統未安裝，請到 Windows
  「設定 > 時間與語言 > 語音」安裝（中文選中文（台灣）；**日文無聲請新增日文（日本語）**，
  裝好後回來按「重新偵測語音」，日文下拉就會出現日文模型）。
- **自動縮小到功能列**：預設開啟，勾選時最小化或關閉視窗會縮到右下角系統匣（監控與 Hint 照常運作），
  雙擊圖示還原，右鍵圖示可開啟／暫停監控／結束；未勾選時最小化到工作列、關閉即結束。
- **設定檔 INI（變更即儲存、即生效）**：程式啟動第一步先讀取 INI，直接以 INI 的設定作為預設值並套用；INI 不存在或缺鍵時用全開啟預設並建立／補齊 INI。設定介面沒有「儲存設定」按鈕：任何設定一有變更，當下就立即儲存到 INI 並立即生效，不需重啟。
  INI 優先放在程式同目錄 `AI-translator.ini`（可攜，解壓目錄內）；同目錄不可寫入時退回
  `%APPDATA%\TeamsHotkeyTranslator\AI-translator.ini`，狀態列與設定區會顯示實際路徑。
  首次啟動若無 INI 但有舊 `%APPDATA%\TeamsHotkeyTranslator\settings.json`，會自動遷移全部舊值
  （引擎/key/model/自動啟用/縮小/透明度等保留）寫入 INI，之後以 INI 為準、不再寫 JSON。
  INI 為 UTF-8，分區 `[Meta]`／`[General]`／`[Hint]`／`[Voice]`／`[Engine]`／`[Hotkeys]`，範例：

  ```ini
  [General]
  AutoStart=true
  AutoMinimizeToTray=true
  StartMinimizedToTray=true
  MonitorClipboard=true
  SelectionAutoCopy=true
  TopMost=true
  Hotkey=Ctrl+`

  [Hint]
  DisplaySeconds=5
  OpacityPercent=90

  [Voice]
  Zh=
  En=
  Ja=

  [Engine]
  Engine=MyMemory
  GeminiApiKeyEnc=
  GeminiModel=gemini-3.5-flash-lite
  LibreEndpoint=https://libretranslate.com
  LibreApiKeyEnc=
  ```

  注意：**API Key 以 Windows DPAPI 加密保存在 INI**（`GeminiApiKeyEnc`／`LibreApiKeyEnc`，綁同一使用者與電腦，換電腦需重新填寫），仍請勿分享或上傳 INI 檔。
- 設定區提供上下滾軸：內容以表格相對佈局排版（標籤欄＋控制項欄、每列高度依字型自動調整），說明文字整行寬自動換行，超出頁簽高度時以右側滾軸上下捲動，不重疊、不截斷（高 DPI／字型放大也適用）。主畫面說明與狀態列同樣自動換行完整顯示（原文／翻譯內容區長文捲動不在此限）。

## 資安警告（重要）

**剪貼簿監控開啟時，複製或框選的純文字會自動送到所選翻譯引擎（MyMemory／Gemini／LibreTranslate）；
框選放開先備份原始剪貼簿、模擬 Ctrl+C 複製文字翻譯、還原剪貼簿，失敗才 UIA／原生控制項訊息／WM_COPY／OCR 備援
（Ctrl+C/WM_COPY 備份不完整則不執行），確保不遺失原剪貼簿內容。**
複製／框選公司敏感內容（密碼、客戶資料、機密文件）前，請先在主畫面取消「監控剪貼簿」或用系統匣選單暫停
（或在設定區關閉「框選直接翻譯」），
並確認公司政策允許把對話送到外部翻譯服務。圖片、檔案、空白內容不會被處理。

## 其他說明

- **監控游標 T 圈圈**：v3.6.37 起改為覆蓋層，完全不替換系統游標，編輯游標 I-beam 等原本游標不改變；
  關閉監控或結束程式即隱藏/移除覆蓋層，異常結束也隨程序消失不殘留。
  啟動首次重載 Windows 游標配置一次，清除舊版（<=v3.6.36）替換游標可能殘留。
- 單一執行個體：程式已在執行時再雙擊 exe，只會喚回原視窗，不會開第二支搶剪貼簿監控。
- 同一內容重複複製不會重複翻譯（直接重秀上次 Hint）；翻譯中又複製新內容，會接著翻最新一筆。
- 安全性提示：程式已嵌入完整版本資訊（產品名 AI-translator、版本 3.6.52）與 Muse 圖示，
  manifest 為 asInvoker（不要求管理員權限），未加殼、未混淆，盡量降低 Windows 安全性提示觸發。
  程式**未經受信任憑證簽章**，目前採用「解除封鎖」方式處理 SmartScreen（步驟見上方
  「第一次執行：解除封鎖」），不走簽章或 IT 白名單；每版新檔案要重新解除封鎖。
  公司電腦若被政策封鎖，解除封鎖也無法執行，仍需 IT 放行，不要繞過管控。
- 發音離線合成、不外送文字：預設 Windows 內建語音，選 Piper 用同目錄 voices/ 模型合成。Windows 路徑：System.Speech 與 SAPI COM（SpVoice）
  兩邊已安裝語音都列舉，依 Culture、LCID 與語音名稱辨識語言，有該語言語音就用它朗讀
  （設定區下拉可指定中／英／日模型）；System.Speech 失敗時自動改用 SAPI 同語言語音。
  系統沒有該語言語音時狀態列會明確提示安裝路徑，不再靜默無聲——
  日文段沒聲音通常就是未安裝日文語音，請到 Windows「設定 > 時間與語言 > 語音」新增日文，
  再到設定區按「重新偵測語音」並用「測試日文語音」確認。
- Esc 在 Hint 顯示期間才暫時全域註冊，Hint 消失立即解除，不會長期攔截 Esc；
  若 Esc 被其他程式占用，Hint 請點 ✕ 關閉，再用主畫面「複製譯文」。
- zip 內建 `AI-translator` 目錄，程式與附檔都放在該目錄內，解壓後進目錄雙擊 exe。
- 附 `AI-translator.cs` 原始碼、`hint-preview.png` 氣泡造型示意圖（離線渲染，非實機截圖）、`app.manifest` 與 `app.ico`（Muse 小圖示），可自行檢視。
- 框選失效修復（v3.6.40）：滑鼠 hook 回呼改為只記錄位置（原本在回呼內做命中測試，逾時會被 Windows 靜默移除 hook，框選默默失效），資格判定延後到放開後處理；新增 hook 巡檢自我修復（每 5 秒檢查、遺失即重裝、每 60 秒主動重裝、視窗 Handle 重建時重裝）；T 圈圈覆蓋層/Hint/Logo 不再誤擋其下程式的框選；框選失敗（前景切換/UIA 不支援）狀態列提示原因。仍不動剪貼簿。
- 翻譯速度加速（v3.6.29）：剪貼簿以 WM_CLIPBOARDUPDATE 事件即時觸發、去抖動由 350ms 降至 120ms；框選放開後等待由 150ms 降至 30ms、UIA 讀取重試間隔由 120ms 降至 40ms；中文翻譯英文與日文平行請求（二次翻譯依英文結果接續），Hint 翻譯開始即先顯示原文與「翻譯中…」、各段完成即漸進補上，不等全部完成才跳出；譯文快取（最近 50 筆、依引擎/模型區分），相同文字再次圈選/複製立即顯示快取 Hint 不重打 API（手動按鈕強制重翻略過快取，錯誤不快取）；翻譯中又圈選/複製新內容以最新內容優先直接開始新翻譯，舊結果丟棄不再排隊等待。實際速度仍受引擎網路回應影響（MyMemory 免費服務較慢，Gemini 通常較快）。
- 程式啟用時監控一律啟用（v3.6.38）：不論 INI 上次狀態，強制啟用並寫回 INI，主畫面勾選打勾、T 圈圈立即顯示、系統匣提示監控啟用；執行中手動關閉只影響本次執行。系統游標完全不改變。

- 框選多策略讀取（v3.6.42）：debug log 證實 Notepad++（Scintilla）框選 UIA 5 次皆 len=0、`textPatternElems=0`（UIA 不暴露選取），框選改依序三策略：策略1 UIA TextPattern（連續 2 次 `textPatternElems=0` 提早結束重試）；策略2 原生控制項訊息（Scintilla SCI_GETSELTEXT 跨程序遠端緩衝、Edit EM_GETSEL、RichEdit EM_EXGETSEL、ComboBox CB_GETEDITSEL/CB_GETCURSEL、ListBox LB_GETSELITEMS/LB_GETCURSEL，不動剪貼簿）；策略3 WM_COPY 備份還原（備份全部格式深複製，備份不完整不執行，讀取後還原，監控抑制避免誤觸發）。log 記錄每策略 class/len/diag 與 `success strategy=uia/native/wmcopy`，不記內容；三策略皆失敗狀態列說明。設定區標籤改為「框選直接翻譯」。
- 不限定程式（v3.6.41）：移除 Teams 限定描述，框選直接翻譯與剪貼簿監控在任何程式（瀏覽器、Office、記事本、PDF、Teams 等）都有效，無前景程式/視窗標題過濾（程式邏輯原本即無 Teams 過濾，僅文件/提示文字以 Teams 為例，現改為不限定程式；舊 AppData 資料夾名 TeamsHotkeyTranslator 保留供舊設定遷移）。
- 框選強化（v3.6.40）：UIA 多路徑讀取（焦點/按下點/放開點元素與祖先、根元素搜尋所有 TextPattern 喚醒 Chromium/Electron UIA 樹）、重試延長至約 1.1 秒、前景同程式不誤擋；框選診斷寫入程式目錄旁 `AI-translator-debug.log`（只記拖曳距離、前景程式、UIA 結果與文字長度，不記內容），失敗時狀態列顯示原因。仍不動剪貼簿、不模擬 Ctrl+C；若 log 顯示 textPatternElems=0，代表該程式 UIA 根本不暴露選取，需使用者同意才可改用「複製後還原剪貼簿」替代模式（尚未啟用）。
- 網址去除與 Muse 框選修復（v3.6.43）：翻譯前先去除內文中的網址（http/https/www. 開頭），去除後若為空值（只有網址）不理會、不跳 Hint、不打 API，若有文字內容就翻譯剩餘文字；框選與剪貼簿監控皆適用，原文區與 Hint 原稿保留原稿（含網址）。Muse 等 Electron/WebView2 對話框選修復：轉譯子視窗屬不同程序，候選視窗改以「根視窗子孫或同 PID」判定歸屬並收集 Chromium 轉譯子視窗，WM_COPY 最多試 8 個候選，框選可自動翻譯。
- Muse 框選 Ctrl+C 策略、前景放寬與路徑去除（v3.6.44）：debug log 判定 Muse 本體（WinUI/WebView，rootProc=Muse.Root）UIA textPatternElems=0、無原生控制項、WM_COPY 三候選皆 seqChanged=False，三策略全失敗；另多次因前景變 Muse.Root 被略過。新增策略4 模擬 Ctrl+C（SendInput，僅前三策略全失敗且前景即框選程式時執行，備份還原剪貼簿、抑制監控、修飾鍵保護，log 顯示 `success strategy=ctrlc`）；前景判定放寬，改以框選按下點視窗為準繼續讀取。內文路徑去除：翻譯前除網址外也去除檔案路徑（`C:\...`、UNC `\\...`、`~/...`、相對路徑 `workspace/...`、`sandbox://...` 等），去除後為空值不理會、有文字只翻文字、原文區/Hint 原稿保留原稿；日期 `2026/12/30` 與 `and/or` 不去除。
- 網頁框選修復（v3.6.45）：失敗路徑原本約3.45秒（UIA 重試1.7秒＋WM_COPY＋Ctrl+C），選取在複製前消失；改為放開10ms即讀、UIA 最多2次空選取提早進後續策略、WM_COPY 每候選等80ms、Ctrl+C 無變化重送一次，log 記錄每策略耗時。
- OCR 截圖辨識備援（v3.6.46）：log 證實網頁框選選取從一開始就讀不到（msedge UIA attempt1 len=0、WM_COPY/Ctrl+C 兩次皆 seqChanged=False），新增策略5：放開當下擷取框選矩形截圖（按下點到放開點左右外擴10px、上下外擴6px，小範圍至少120x28）存記憶體，四策略全失敗時以 Windows 內建 OCR（Windows.Media.Ocr，晚期繫結 WinRT、不需額外檔案；辨識語言 zh-Hant/zh-TW/en-US/en/使用者設定檔）辨識，前處理放大/灰階/深底反轉；截圖不存檔、log 只記長度；辨識結果同樣去除網址/路徑、空值不理會；無辨識語言時狀態列提示安裝中文 OCR 語言套件。Tesseract 需下載引擎與語言檔（數十 MB），先以內建為主。

- OCR 修復與 T 圈圈開關（v3.6.47）：修復 OCR ArgumentException 0x80070057（CreateCopyFromBuffer 寬高須 Int32，舊版誤傳 uint）；加尺寸上限防呆、備援建立方式與 step 診斷。設定新增「顯示游標旁 T 圈圈」預設開啟，關閉時覆蓋層完全不建立，可隔離測試框選/UIA 是否受影響（覆蓋層滑鼠穿透、不搶焦點，理論上不影響 UIA）。UIA 第一次嘗試改快速路徑不做全樹搜尋，第二次才深搜。

- 框選 Ctrl+C 優先（v3.6.48）：依使用者提議改為保留原始剪貼簿 → 框選文字 → 複製到剪貼簿 → 進行翻譯 → 還原剪貼簿。放開當下立即備份全部格式、模擬 Ctrl+C、讀取文字先啟動翻譯、finally 還原；備份不完整不執行，前景/修飾鍵保護維持，還原期間抑制監控誤觸，log 記錄 `success strategy=ctrlc-first` 與耗時。Ctrl+C 失敗後才 UIA → 原生控制項訊息 → WM_COPY 備援，OCR 最後。

- 框選三項修復（v3.6.49）：log 判定 msedge 框選 drag px=141，ctrlc-first 兩次送鍵皆 seqChanged=False、UIA len=0、WM_COPY 無、OCR NullReferenceException（hr=0x80004003，step=wait-result），五策略全失敗。修復：(1) Ctrl+C 送鍵改掃描碼 KEYEVENTF_SCANCODE（Ctrl 0x1D、C 0x2E，含按下／放開，Ctrl 已按住只送 C），每次送鍵前不搶焦點地確認前景根視窗即框選程式（或同程序），前景已變不送；log 記 `method=scancode`、前景視窗標題與程序名。全域滑鼠 hook（WH_MOUSE_LL）回呼確認一律 CallNextHookEx、不攔截不吞事件，確保選取正常形成。(2) OCR WinRT 非同步等待防呆：RecognizeAsync 的 operation、Status 屬性與值、GetResults、result、Text 逐一 null 檢查，例外 diag 記 step／status／hr／lang／size，不再 NullReferenceException。(3) 五策略皆讀不到（疑拖曳未形成選取）時 log 記 `selection-not-found hint=confirm-highlighted-selection`，狀態列提示「請確認文字已反白選取再框選」。
- 錯誤 Log（v3.6.50）：程式（未處理例外、hook／熱鍵／剪貼簿／INI／覆蓋層／Hint 等）、翻譯（引擎失敗、429、404、金鑰、網路）、語音（Windows 語音／Piper 下載／執行／播放）有任何錯誤時，錯誤訊息一併寫入程式目錄旁 `AI-translator-debug.log`（時間＋類別 program/translation/voice＋訊息與例外診斷）；不記錄 API Key（自動遮罩），翻譯／朗讀內容只記長度；Log >512KB 輪替，寫入失敗不影響程式運作。
- 前景帶回與 OCR 修復（v3.6.51）：前景不一致不再跳過 Ctrl+C，先把框選視窗帶到前景再送；OCR 以 AsTask 等待結果，修 status=-2。
- 框選 UIA 策略強化（v3.6.52）：借鑑 franklai-rise/InstantTranslate（MIT License，Copyright (c) 2026 Frank Lai）Edge UIA 取詞作法概念、自行實作未複製程式碼。焦點元素先驗證屬框選視窗才讀（同 PID 或根視窗相同，PDF renderer 不同 PID 以根視窗歸屬判定）、祖先深度 12→32、密碼欄位跳過、失效節點不中斷後續路徑；深搜改可見文件優先有界搜尋（IsOffscreen 過濾＋CacheRequest 只快取幾何/型別/密碼旗標、上限 256 節點、含框選點節點優先，離屏 PDF 頁不耗盡預算）；Edge 讀不到時以 SPI_SETSCREENREADER 100ms 短脈衝喚醒休眠無障礙樹後以全新節點重讀（原本螢幕閱讀器已開啟則不動、結束還原；按視窗限頻一般 15 秒、失敗恢復冷卻 250ms）；每次 UIA 嘗試專屬背景執行緒執行、逾時 800ms 以 CoCancelCall 取消底層 COM 讀取不阻塞後續策略，同時最多 2 個實體讀取、同目標程序單飛；同視窗深搜空結果 1 秒內不重複遍歷。五策略順序（Ctrl+C 優先→UIA→原生→WM_COPY→OCR）與 log 格式不變，log 只記長度/diag（新增 edge-activate/visibleDocNodes/uia-timeout/uia-busy/deep-throttled/focusSkip 等 diag）不記內容。
- PaddleOCR 升級與 Muse 框選強化（v3.6.53）：OCR 引擎可選 Windows 內建（預設）/PaddleOCR（INI `[Ocr] Engine`，設定頁「OCR 辨識」區塊下拉＋下載按鈕＋進度）。PaddleOCR 為 PP-OCRv5 mobile（det 約4.8MB＋rec 約16.5MB＋字典，中英日，PaddlePaddle/RapidAI Apache-2.0）＋ONNX Runtime 1.20.1（Microsoft MIT，原生 zip 約65MB 解壓只保留 dll），下載至程式同目錄 `ocr/`（同 Piper 作法：已存在覆蓋重下、.part 暫存成功才覆蓋、啟動背景檢查模型更新只提示不自動下載）；推論反射載入 managed dll 維持單檔 exe，截圖只在記憶體、log 只記長度，模型未下載/辨識失敗退回 Windows OCR 並寫 ERROR [program] log。Muse.Root 等 WebView 程式框選：放開先截圖、Ctrl+C 分段輪詢快速嘗試，失敗跳過 UIA 深搜/原生/WM_COPY 直達截圖 OCR；一般程式維持五策略順序。Linux 無法實測 Windows GUI/ONNX 推論，需實機驗證下載與辨識（log diag engine=paddle/detBoxes/lines）。

## 授權
本專案以 MIT License 授權，詳見 [LICENSE](LICENSE)。

## Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

本專案申請 SignPath Foundation 免費開源程式碼簽章；簽章版本由 GitHub Actions（`.github/workflows/build.yml`）在 GitHub-hosted Windows runner 上自本 repo 原始碼建置，每次發佈簽章均經維護者人工核准。

Team roles:

- Authors (committers): [@rickliu1974](https://github.com/rickliu1974)
- Reviewers: [@rickliu1974](https://github.com/rickliu1974) — 非 committer 的 pull request 均經維護者審查後才合併。
- Approvers: [@rickliu1974](https://github.com/rickliu1974) — 每次簽章請求均由維護者人工核准。

Privacy policy: This program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it. 例外為使用者啟用翻譯功能時，複製／框選的文字會送至使用者選定的翻譯引擎（MyMemory、Gemini API 或使用者自架的 LibreTranslate）以取得譯文；語音朗讀預設在本機合成。程式不收集分析資料、不含廣告或追蹤。

System changes and uninstallation: 本程式為免安裝單檔 exe；設定存於同目錄 `AI-translator.ini`（不可寫時改存 AppData）。使用者可在設定中啟用「開機自動啟動」（寫入 HKCU Run 登錄值）與下載 Piper 語音包／PaddleOCR 模型至同目錄 `voices/`、`ocr/`。移除方式：關閉程式、取消開機自動啟動後，刪除程式目錄即可完整移除。

- PaddleOCR 下載修復（v3.6.54）：解壓改 .NET ZipArchive，不再用 Shell COM（.part 副檔名不認 zip 回 E_FAIL 為失敗主因）；下載逐步 log（paddle-step/paddle-download/paddle-extract 含檔案大小）、失敗中文說明步驟、每檔重試 3 次並驗證完整大小，.part 覆蓋邏輯維持。
