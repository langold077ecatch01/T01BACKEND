# T01Api 專案

這是一個採用 Clean Architecture 設計模式的 .NET Web API 專案。

## 專案結構

```
T01Api/
│
├─ src/
│  ├─ T01Api.Api/          # API 層 (Controller / Web Layer)
│  ├─ T01Api.Application/  # Use Case 層 (Service_l01)
│  ├─ T01Api.Domain/       # Entity 層 / 業務邏輯 (Service_l02)
│  ├─ T01Api.Infrastructure/# Repository Implementation / DB 存取
│
├─ tests/
│  └─ T01Api.Tests/        # 單元測試
│
├─ docker-compose.yml       # 部署 MSSQL + API
├─ env.example              # DB connection 等環境變數範本
```

## 架構說明

### T01Api.Api
- 包含 Controllers、Middleware、Filters
- 處理 HTTP 請求和回應
- 負責 API 路由和版本控制

### T01Api.Application
- 包含 Use Cases 和 Application Services
- 協調 Domain 層和 Infrastructure 層
- 處理業務流程和交易

### T01Api.Domain
- 包含 Entities、Value Objects、Domain Services
- 實現核心業務邏輯
- 定義領域模型和規則

### T01Api.Infrastructure
- 包含 Repository 實作、Database Context
- 處理外部依賴（資料庫、外部 API、檔案系統等）
- 實現資料持久化

## 部署說明

1. 複製 `env.example` 為 `.env` 並設定適當的環境變數
2. 執行 `docker-compose up -d` 啟動服務
3. API 將在 `http://localhost:5000` 和 `https://localhost:5001` 上運行
4. MSSQL 將在 `localhost:1433` 上運行

## 環境變數

請參考 `env.example` 檔案來設定您的環境變數。
