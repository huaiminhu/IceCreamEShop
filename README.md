# 線上冰品購物網站

這是一個包含 **.NET Core MVC** 與 **SQL Server** 開發的線上冰品購物電子商務網站，採用 N 層架構設計，並整合 LINE Pay 串接與前後端互動功能。

## 畫面展示

### 首頁
![首頁](docs/images/首頁.png)

### 商品加入購物車
![首頁](docs/images/商品加入購物車.png)

### 購物車
![首頁](docs/images/購物車.png)

### 訂單付款
![首頁](docs/images/訂單付款.png)

### LinePay付款
<img src="docs/images/LinePay付款.jpg" alt="LinePay付款" height="800">

### Bootstrap Modal
![首頁](docs/images/修改密碼Modal.png?v=2)

## 主要功能

* **使用者管理**：提供會員註冊、登入與身分驗證機制。
* **商品瀏覽**：展示冰品商品資訊與列表。
* **購物車**：提供購物車內商品管理功能。
* **訂單系統**：處理訂單建立與後續結帳流程。
* **多元付款**：串接 **LINE Pay** 進行線上付款。

## 系統架構與技術細節

採用 **N 層架構**：

* **Web (.NET Core MVC)**：負責 View 前端畫面呈現、Controller 接收使用者請求與路由控制。
* **BLL (商業邏輯層)**：處理商業邏輯，如新增購物車商品、付款處理等。
* **DAL (資料存取層)**：與資料庫進行互動。
* **Core**：存放DTO、介面定義與工具函式。

### 後端技術實作
* **資料庫**：使用 **SQL Server** 儲存系統資料。
* **依賴注入 (DI)**：各層級元件皆於主程式中透過內建 DI 容器進行註冊。
* **物件映射**：使用 **AutoMapper** 處理不同層級間的資料模型轉換。
* **資料庫互動**：
  * 使用 **Entity Framework Core (EF Core)** 作為 ORM 工具進行資料操作。
  * 針對特定資料處理需求，結合呼叫 SQL Server 的 **Stored Procedure (SP)**。
* **身分驗證與授權**：
  * 採用 **Cookie Authentication** 實作使用者登入狀態驗證。
  * 搭配 .NET Core 內建的 `[Authorize]` 屬性進行權限控管。

### 前端技術實作
* **非同步資料串接**：部分功能透過 **AJAX** 與 MVC View / Controller 進行資料交換，實現局部畫面更新與互動。
* **UI 介面設計**：使用 **Bootstrap** 調整版面與彈出視窗（Modal）等視覺呈現。
