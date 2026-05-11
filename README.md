# 校园二手交易管理系统

基于《校园二手交易管理系统PRD.md》实现：**Vue 3 前端** + **ASP.NET Core Web API（EF Core + SQL Server）** 后端。后端当前目标框架为 **net10.0**（见 `backend/README.md` 与 PRD 中 .NET 9 的对应说明）。

## 快速开始

详见 [docs/DEVELOPMENT.md](./docs/DEVELOPMENT.md)。

**前端：**

```bash
cd frontend
npm install
npm run dev
```

**后端：**

```bash
cd backend
dotnet ef database update --project src/CampusTrade.Infrastructure --startup-project src/CampusTrade.Api
cd src/CampusTrade.Api
dotnet run
```

## 文档

| 文档 | 内容 |
|------|------|
| [校园二手交易管理系统PRD.md](./校园二手交易管理系统PRD.md) | 产品需求 |
| [backend/README.md](./backend/README.md) | 后端结构、迁移与默认账号 |
| [docs/DEVELOPMENT.md](./docs/DEVELOPMENT.md) | 开发与环境说明 |
| [docs/DOC_HISTORY.md](./docs/DOC_HISTORY.md) | 文档/约定变更记录 |

## 公网部署

见 [docs/DEPLOY.md](./docs/DEPLOY.md)（Nginx 同域、CORS、环境变量与 `frontend/env.production.example`）。

**谁能做什么、你需要准备什么账号/域名**：见 [docs/YOUR_PART.md](./docs/YOUR_PART.md)。  
本机一键起 API + 数据库（需安装 Docker）：在仓库根目录执行 `docker compose up -d --build`，API 默认 `http://localhost:5000`。

## Gitee

在项目根目录已可使用 Git 提交；将 `origin` 指向你的 Gitee 仓库后执行 `git push` 即可留痕（步骤见开发文档）。
