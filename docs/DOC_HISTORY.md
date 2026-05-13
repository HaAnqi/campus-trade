# 文档与项目约定 — 变更记录

> 说明：本文件记录 **文档与工程约定** 的演进，便于验收时追溯「需求 — 实现 — 规范」的一致性。代码层面的功能迭代建议在 Gitee 提交说明中补充。

## 2026-05-13（UI优化与功能完善）

### 前端UI优化
- **主题配色**：将整体界面改为浅蓝浅粉渐变主题，包括导航栏、横幅、卡片等元素
- **横幅样式**：调整横幅图标大小和排版，使图标与文字在一行显示
- **响应式优化**：优化商品卡片布局，添加悬停动画效果

### 功能完善
- **收藏列表页面**：新增 `FavoritesView.vue`，支持查看和管理收藏商品
- **订单状态追踪**：完善 `OrderDetailView.vue`，添加订单状态时间线可视化
- **商品列表优化**：对接真实API，添加骨架屏加载效果
- **路由配置**：添加收藏列表路由 `/profile/favorites`

### 代码质量
- **类型安全**：完善TypeScript类型定义
- **组件复用**：优化组件结构，提高代码复用性

## 2026-05-12（代码一致性检查）

### 前端代码规范检查
- **ESLint**：修复所有 TypeScript 类型错误和 Vue 属性顺序警告
- **类型检查**：移除 `any` 类型，添加明确的接口定义
- **属性顺序**：统一 Vue 组件属性顺序（`v-model` 优先于其他属性，`v-if` 优先于其他指令）

## 2026-05-11（完成核心功能开发）

### 后端新增功能
- **收藏功能**：新增 `Favorite` 实体、`IFavoriteRepository`、`FavoriteService`、`FavoritesController`；支持收藏/取消收藏、检查收藏状态、获取收藏列表。
- **留言功能**：新增 `Comment` 实体（支持楼中楼回复）、`ICommentRepository`、`CommentService`、`CommentsController`；支持获取留言列表、发布留言、回复留言。
- **公告管理**：新增 `Notice` 实体、`INoticeRepository`、`NoticeRepository`；支持公告的 CRUD 操作。
- **轮播图管理**：新增 `Banner` 实体、`IBannerRepository`、`BannerRepository`；支持轮播图的 CRUD 操作。
- **分类管理完善**：扩展 `ICategoryRepository` 支持完整 CRUD；新增 `AdminManagementController` 统一管理分类、公告、轮播图、用户。
- **用户管理完善**：扩展 `IUserRepository` 支持用户列表查询、状态更新、删除操作。

### 前端新增功能
- **首页优化**：对接后端分类、热门商品、最新商品接口；添加商品卡片展示、骨架屏加载效果。
- **商品详情页**：对接商品详情接口；实现图片轮播、收藏功能、留言区（含回复）。
- **收藏列表**：个人中心支持查看收藏商品列表。
- **管理员页面**：
  - 控制台：统计数据展示、快捷操作入口
  - 分类管理：分类的增删改查
  - 用户管理：用户列表、状态切换、删除
  - 公告管理：公告的增删改查、状态控制
  - 轮播图管理：轮播图的增删改查、状态控制

## 2026-05-11（Docker Compose 中文目录）

- **docker-compose.yml** 增加顶层 `name: campus-trade`，避免在中文路径下出现 `project name must not be empty`。

## 2026-05-11（Docker 与分工说明）

- **backend/Dockerfile**：多阶段构建发布 `CampusTrade.Api`。  
- **docker-compose.yml**：API + SQL Server 2022 容器，便于本机或服务器快速演示（默认口令仅作开发）。  
- **docs/YOUR_PART.md**：说明 AI/仓库可交付范围与用户必须自行完成的账号、备案、密钥等步骤。  
- **backend/.dockerignore**：减小构建上下文。

## 2026-05-11（部署文档补充）

- **DEPLOY.md**：新增「静态站 + .NET API」分离部署步骤（前端 `dist` 托管选项、后端托管选项、CORS 配置对照表）。
- **前端**：`public/_redirects` 供 Netlify / Cloudflare Pages 等 SPA History 模式回退。

## 2026-05-11（公网访问）

- **CORS**：`appsettings` 增加 `Cors:AllowAnyOrigin` / `Cors:AllowedOrigins`；`appsettings.Production.json` 默认 `AllowAnyOrigin: true` 便于公网演示（正式环境建议改为白名单域名）。
- **反向代理**：`UseForwardedHeaders` 支持 Nginx/Caddy 转发 `X-Forwarded-*`。
- **监听**：开发配置 `http://0.0.0.0:5000`，便于局域网或云主机绑定。
- **文档**：新增 `docs/DEPLOY.md`；前端 `env.production.example` 说明生产环境 `VITE_API_BASE_URL`。

## 2026-05-11（后端）

- **新增** `backend/`：解决方案 `CampusTrade.sln`，项目 **Domain / Application / Infrastructure / Api**（当前 `net10.0`，与已安装 SDK 一致；PRD 所述 .NET 9 可通过改目标框架迁移）。
- **实现** EF Core + SQL Server：`Users`、`Categories`、`Products`、`ProductImages`、`Orders`；`Product.RowVersion` 并发；`UnitOfWork` 将 `DbUpdateConcurrencyException` 转为 HTTP **409**。
- **实现** JWT 认证、注册/登录（用户名或学号）、改密、找回/重置密码（开发环境 token 打日志）；角色 **Admin** 的管理接口（控制台统计、商品审核）。
- **实现** 商品列表分页与 PRD 热度排序公式；详情浏览量 `ExecuteUpdate`；订单状态机（预扣库存、买家取消回退、卖家确认、买家完成）。
- **迁移**：`InitialCreate` 位于 `Infrastructure/Data/Migrations`；首次部署需执行 `dotnet ef database update`（见 `backend/README.md`）。
- **文档**：`backend/README.md`；更新本仓库 `docs/DEVELOPMENT.md` 与根 `.gitignore`（`bin/`、`obj/`）。

## 2026-05-11（续）

- **登录**：支持用户名或学号两种登录方式；登录成功写入 `access_token` 与 `auth_user`（供个人中心展示）。
- **找回 / 重置密码**：新增路由 `/forgot-password`、`/reset-password` 与对应页面；约定接口 `POST /api/auth/forgot-password`、`POST /api/auth/reset-password`。
- **修改密码**：个人中心拆分为 `ProfileShell` + 子路由 `/profile`、`/profile/password`；约定 `POST /api/auth/change-password`。
- **环境变量**：新增 `VITE_AUTH_MOCK` 便于无后端时演示认证流程。
- **HTTP**：响应 `401` 时清除本地 Token 与用户信息。
- **开发文档**：`docs/DEVELOPMENT.md` 补充认证接口表与 `VITE_AUTH_MOCK` 说明。
- **商品列表**：`ProductListView` 增加可点击的示例商品卡片，便于联调前走通详情路由。

## 2026-05-11

- **新增** `frontend/`：使用 Vite (`vue-ts` 模板) 初始化 Vue 3 工程。
- **新增** 依赖：`element-plus`、`vue-router`、`axios`、`@element-plus/icons-vue`。
- **新增** 工程规范：`eslint` + `typescript-eslint` + `eslint-plugin-vue` + `prettier` + `eslint-config-prettier`；脚本 `npm run check` 用于一致性检查。
- **新增** 路由与页面骨架：对齐 PRD 4.2.1 / 4.2.2 中的用户端主要页面及管理台控制台占位；登录/注册暂用本地占位 Token，待对接 `/api/auth/*`。
- **新增** `docs/DEVELOPMENT.md`：本地运行、环境变量、代理与 Gitee 推送说明。
- **约定** UI 主色与 PRD 4.1 一致：`#1890FF`（见 `frontend/src/styles/theme.css`）。
