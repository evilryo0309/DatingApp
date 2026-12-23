# DatingApp

跟著 Neil Cummings 的課程寫的交友網站，再加上我自己做的一個功能：接話。

*English: A dating site built along Neil Cummings' ASP.NET Core and Angular course. The extension is mine: the first message to someone has to answer a line they wrote.*

[作品頁 Work page](https://evilryo0309.github.io/work/datingapp/) · [怎麼執行 Run it yourself](#怎麼執行)

![阿岑登入，挑了寧寧寫的一句「我有六把傘，沒有一把是完整的。」接下去。寧寧登入後在對話頁看到，回了一句。](docs/tour.gif)

## 接話

對陌生人說「嗨」，對方很難回。這裡每個人的頁面上是他寫的幾句話，要開口，得先挑一句接下去。那一句會跟著第一則訊息送到對方那裡，對方一看就知道你在回哪句。

- 還沒說過話時，第一則訊息一定要接在對方寫過的一句後面，不然 API 回 400。
- 其中一個人接了話以後，兩個人都可以直接寫。
- 對話頁把輪到你回的對話標成「換你接話」。

規則寫在 [`API/Domain/Conversation.cs`](API/Domain/Conversation.cs)，把自我介紹切成句子的是 [`API/Domain/ProfileLines.cs`](API/Domain/ProfileLines.cs)。

## 哪些是課程的，哪些是我的

課程是 Neil Cummings 在 Udemy 開的 [Build an app with ASPNET Core and Angular from scratch](https://www.udemy.com/course/build-an-app-with-aspnet-core-and-angular-from-scratch/)，課程各版本的程式碼在 [TryCatchLearn](https://github.com/TryCatchLearn)。我在 2022 年 10 月到 12 月跟著寫完 section 2 到 section 9，每個 commit 是一個段落：

| Section | 內容 |
| --- | --- |
| 2 | 建 API 專案、`AppUser` 與 SQLite 資料庫 |
| 3 | 建 Angular 用戶端 |
| 4 | 註冊、登入與 JWT |
| 5 | 用戶端的導覽列、登入與註冊表單 |
| 6 | 用戶端的路由與 `AuthGuard` |
| 7 | 前後端的錯誤處理 |
| 8 | 擴充使用者資料、`Photo`、repository 模式、AutoMapper、範例資料 |
| 9 | 會員清單與會員詳細頁、JWT 攔截器 |

這些是我後來自己做的：

- 接話：訊息的資料表、API、規則與它的三個畫面。課程後面也有訊息功能，我沒有跟著寫，這裡的是另外設計的。
- 整個介面的設計，取代課程用的 Bootstrap 主題。
- 十個範例會員。人和句子都是編的，肖像是畫出來的 SVG，沒有用任何真人的照片。
- API 與用戶端的測試。

## 怎麼執行

需要 [.NET SDK](https://dotnet.microsoft.com/download) 6 以上，以及 [Node.js](https://nodejs.org/) 18 以上。開兩個終端機，都從 repo 的根目錄開始。

第一個跑 API，看到 `Now listening on: http://localhost:5001` 就好了。第一次啟動會建好 SQLite 資料庫，並放進十個會員。

```
cd API
dotnet run
```

第二個跑用戶端，看到 `Compiled successfully` 就好了。

```
cd client
npm ci
npm start
```

打開 <http://localhost:4200>，用帳號 `lin`、密碼 `Pa$$w0rd` 登入。其他會員是 `mai`、`hao`、`ning`、`kuo`、`sasa`、`zhi`、`yun`、`wen`、`qiao`，密碼都一樣，所以可以換一個人登入，看看剛才寫的話送到了沒有。

想從頭來過，先停掉 API，刪掉 `API/datingapp.db`，再跑一次 `dotnet run`。

這是開發用的設定，簽 JWT 的金鑰就放在 `appsettings.Development.json`，不要直接拿去上線。

## 測試

API 的測試在 repo 根目錄跑，用戶端的在 `client/` 跑。用戶端的測試需要 Chrome。

```
dotnet test
```

```
npm test
```

## 技術

- 後端：C#、ASP.NET Core 6、Entity Framework Core 6（SQLite）、AutoMapper、JWT Bearer、Swagger（<http://localhost:5001/swagger>）、xUnit
- 前端：Angular 12、TypeScript、RxJS、ngx-toastr、Jasmine 與 Karma。換頁動畫用瀏覽器的 View Transitions API
- 字型：Noto Serif TC、Noto Sans TC、Anybody，都是 SIL Open Font License（[授權](client/src/assets/fonts/LICENSE.txt)）

課程用來練習錯誤處理的頁面還在，網址是 <http://localhost:4200/errors>。
