# 多阶段构建：在含 SDK 的镜像里发布，再用仅含运行时的 aspnet 镜像运行
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY CampusTrade.sln ./
COPY src/CampusTrade.Domain/CampusTrade.Domain.csproj src/CampusTrade.Domain/
COPY src/CampusTrade.Application/CampusTrade.Application.csproj src/CampusTrade.Application/
COPY src/CampusTrade.Infrastructure/CampusTrade.Infrastructure.csproj src/CampusTrade.Infrastructure/
COPY src/CampusTrade.Api/CampusTrade.Api.csproj src/CampusTrade.Api/

RUN dotnet restore src/CampusTrade.Api/CampusTrade.Api.csproj

COPY src/ src/
RUN dotnet publish src/CampusTrade.Api/CampusTrade.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "CampusTrade.Api.dll"]
