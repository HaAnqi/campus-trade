# 校园二手交易管理系统 - Docker 配置
# 用于腾讯云云函数自定义镜像部署

# ============ 构建阶段 ============
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 禁用 NuGet fallback 文件夹查找（解决 Docker 构建时的 Windows 路径问题）
ENV NUGET_FALLBACK_PACKAGES=
ENV NUGET_PACKAGES=/root/.nuget/packages

# 复制解决方案和项目文件
COPY CampusTrade.sln .
COPY src/CampusTrade.Domain/CampusTrade.Domain.csproj src/CampusTrade.Domain/
COPY src/CampusTrade.Application/CampusTrade.Application.csproj src/CampusTrade.Application/
COPY src/CampusTrade.Infrastructure/CampusTrade.Infrastructure.csproj src/CampusTrade.Infrastructure/
COPY src/CampusTrade.Api/CampusTrade.Api.csproj src/CampusTrade.Api/

# 还原依赖（利用缓存）
RUN dotnet restore src/CampusTrade.Api/CampusTrade.Api.csproj

# 复制源代码
COPY src/ src/

# 发布应用（不使用 --no-restore，让 publish 重新解析依赖）
RUN NUGET_FALLBACK_PACKAGES= NUGET_PACKAGES=/root/.nuget/packages dotnet publish src/CampusTrade.Api/CampusTrade.Api.csproj \
    -c Release \
    -o /app/publish

# ============ 运行阶段 ============
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# 复制发布文件
COPY --from=build /app/publish .

# 设置端口环境变量
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
ENV PORT=8080

# 暴露端口
EXPOSE 8080

# 启动命令
ENTRYPOINT ["dotnet", "CampusTrade.Api.dll"]
