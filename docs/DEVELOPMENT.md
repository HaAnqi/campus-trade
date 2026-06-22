# 校园二手交易管理系统 — 开发说明

本文档与根目录《校园二手交易管理系统PRD.md》保持一致：技术栈为 **Vue 3 + Vite + Element Plus**（前端）与 **ASP.NET Core Web API + EF Core + SQL Server**（后端）。PRD 原文为 .NET 9；当前仓库后端目标框架为 **net10.0**（与已安装的 SDK 对齐），见 `backend/README.md` 说明。

## 目录结构

| 路径 | 说明 |
|------|------|
| `frontend/` | Vue 3 前端（管理端路由前缀 `/admin`） |
| `backend/` | 分层后端解决方案 `CampusTrade.sln`（显式使用 `-f sln` 生成，避免仅生成 `.slnx`） |
| `docs/DEVELOPMENT.md` | 本开发说明 |
| `docs/DOC_HISTORY.md` | 文档与约定变更记录 |
| `docs/DEPLOY.md` | 公网部署（Nginx、CORS、生产环境变量） |
| `docs/YOUR_PART.md` | 部署分工：仓库内已提供内容 vs 需你本人完成的步骤 |
| `校园二手交易管理系统PRD.md` | 产品需求（权威业务说明） |

## 本地运行（前端）

```bash
cd frontend
npm install
npm run dev
```

默认开发服务器由 Vite 输出（一般为 `http://localhost:5173`）。

## 本地运行（后端）

详见 [`backend/README.md`](../backend/README.md)。摘要：

```bash
cd backend
dotnet ef database update --project src/CampusTrade.Infrastructure --startup-project src/CampusTrade.Api
cd src/CampusTrade.Api
dotnet run
```

- API：`http://localhost:5000`
- Swagger（Development）：`/swagger`
- 默认管理员：`admin` / `Admin123!`（首次种子写入）

## 前后端联调

1. 启动后端（端口 **5000**）。
2. 在 `frontend/.env.development` 将 **`VITE_AUTH_MOCK=false`**，以便请求真实 `/api`。
3. `frontend/vite.config.ts` 已将 `/api` 代理到 `http://localhost:5000`。

## 环境变量（前端）

- `VITE_API_BASE_URL`：默认 `/api`。
- `VITE_AUTH_MOCK`：`true` 时在浏览器内模拟登录/密码流程；联调后端时请改为 `false`。

## 认证相关接口（后端已实现）

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/api/auth/register` | 注册（可选 `email`，用于找回密码） |
| POST | `/api/auth/login` | `{ username, password }` 或 `{ studentId, password }`（二选一） |
| POST | `/api/auth/forgot-password` | `{ studentId, email }`（开发环境 token 见服务端日志） |
| POST | `/api/auth/reset-password` | `{ token, newPassword }` |
| POST | `/api/auth/change-password` | Bearer，`{ currentPassword, newPassword }` |

## 规范与一致性检查（前端）

在 `frontend` 目录执行：

```bash
npm run check
```

包含：**ESLint**、**Prettier**、**vue-tsc**。

## 与 PRD 的对应关系（当前进度）

- **后端**：分层 + JWT；商品分页与热度公式；下单预扣库存与取消回退；收藏/留言/公告/轮播；管理端商品审核、订单列表、用户资料 API。
- **前端**：用户端订单全流程、商品详情下单、个人中心（资料/收藏/发布商品/订单）；管理端控制台、商品审核、订单管理、分类/用户/公告/轮播、系统设置。
- **状态枚举**：库内为英文常量（如 `OnShelf`、`PendingConfirm`），与中文 PRD 的对应可在验收文档中列表说明。
- **待扩展**：私信完整联调、商品编辑页、评价展示、纠纷处理、数据统计图表等（见 PRD 扩展项）。

## Gitee 留痕

在 Gitee 新建仓库后，在本项目根目录关联远程并推送：

```bash
git remote add origin <你的 Gitee 仓库 HTTPS 或 SSH 地址>
git push -u origin main
```

具体分支名以你在 Gitee 上初始化仓库时的默认分支为准。
