# DatingApp

用 ASP.NET Core Web API 加 Angular 做的交友網站練習專案。

*English: A dating site practice project with an ASP.NET Core 6 Web API (Entity Framework Core, SQLite, JWT) and an Angular 12 client, built section by section through section 9.*

## 這是什麼

一個前後端分離的練習專案。

- `API/`：ASP.NET Core 6 Web API。用 Entity Framework Core 存取 SQLite，啟動時自動套用 migration，使用者資料表是空的時候才從 `UserSeedData.json` 寫入範例使用者。repo 內的 `API/datingapp.db` 已經有資料。
- `client/`：Angular 12 單頁應用程式，用 Bootstrap 與 Bootswatch 的 united 主題。

目前做到的功能：

- 註冊與登入（`api/account/register`、`api/account/login`），密碼用 HMACSHA512 加鹽雜湊，登入後發 JWT。
- 需要登入才能讀的會員清單與會員資料（`UsersController` 掛 `[Authorize]`），資料經 AutoMapper 轉成 DTO。
- 統一的例外處理 middleware，以及測試各種錯誤回應的 `BuggyController`。
- 前端有路由守衛（`AuthGuard`）、JWT 與錯誤攔截器、會員清單與會員詳細頁。`lists` 與 `messages` 頁面只有路由與元件骨架。

## 我學了什麼

2022 年 10 月到 12 月寫的。commit 以「End of section N」為單位，從 section 2 到 section 9，每個 commit 是一個段落的完成點。各段落的內容：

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

## 技術

- 後端：C#、ASP.NET Core 6、Entity Framework Core 6（SQLite）、AutoMapper、JWT Bearer、Swagger
- 前端：Angular 12、TypeScript、RxJS、Bootstrap 4、Bootswatch、ngx-bootstrap、ngx-toastr、ngx-gallery

## 怎麼執行

後端需要 .NET 6 SDK。API 會開在 `https://localhost:5001`，Swagger 在 `/swagger`。

```
cd API
dotnet run
```

前端需要 Node.js。

```
cd client
npm install
npm start
```

`angular.json` 把開發伺服器設成 HTTPS，並指向 `client/ssl/server.key` 與 `client/ssl/server.crt`。repo 沒有收這兩個檔，要先自己產生憑證放進去。API 的 CORS 只允許 `https://localhost:4200`。
