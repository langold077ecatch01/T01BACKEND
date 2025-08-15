# 使用官方 .NET 8.0 SDK 作為建置映像
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 複製專案檔案
COPY ["src/T01Api.Api/T01Api.Api.csproj", "src/T01Api.Api/"]
COPY ["src/T01Api.Application/T01Api.Application.csproj", "src/T01Api.Application/"]
COPY ["src/T01Api.Domain/T01Api.Domain.csproj", "src/T01Api.Domain/"]
COPY ["src/T01Api.Infrastructure/T01Api.Infrastructure.csproj", "src/T01Api.Infrastructure/"]

# 還原 NuGet 套件
RUN dotnet restore "src/T01Api.Api/T01Api.Api.csproj"

# 複製所有原始碼
COPY . .

# 建置應用程式
WORKDIR "/src/src/T01Api.Api"
RUN dotnet build "T01Api.Api.csproj" -c Release -o /app/build

# 發佈應用程式
RUN dotnet publish "T01Api.Api.csproj" -c Release -o /app/publish

# 使用官方 .NET 8.0 Runtime 作為運行映像
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# 安裝 curl 用於健康檢查
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# 複製發佈的應用程式
COPY --from=build /app/publish .

# 暴露端口
EXPOSE 5000
EXPOSE 5001

# 設定環境變數
ENV ASPNETCORE_URLS=http://+:5000;https://+:5001
ENV ASPNETCORE_ENVIRONMENT=Production

# 健康檢查
HEALTHCHECK --interval=30s --timeout=3s --retries=3 \
    CMD curl -f http://localhost:5000/health || exit 1

# 啟動應用程式
ENTRYPOINT ["dotnet", "T01Api.Api.dll"]
