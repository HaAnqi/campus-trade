# 校园二手交易管理系统 - Docker 配置
# 用于腾讯云云函数自定义镜像部署

# ============ 构建阶段 ============
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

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

# 发布应用
RUN dotnet publish src/CampusTrade.Api/CampusTrade.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ============ 运行阶段 ============
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# 创建非 root 用户（云函数安全要求）
RUN addgroup -S appgroup -g 1000 && \
    adduser -S appuser -G appgroup -u 1000

# 复制发布文件
COPY --from=build /app/publish .

# 设置端口环境变量（云函数要求）
ENV ASPNETCORE_URLS=http://:9000
ENV PORT=9000

# 暴露端口
EXPOSE 9000

# 切换到非 root 用户
USER appuser

# 启动命令
ENTRYPOINT ["dotnet", "CampusTrade.Api.dll"]
