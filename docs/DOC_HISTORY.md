# 文档与项目约定 — 变更记录

> 说明：本文件记录 **文档与工程约定** 的演进，便于验收时追溯「需求 — 实现 — 规范」的一致性。代码层面的功能迭代建议在 Gitee 提交说明中补充。

## 2026-06-22（第五批 — 时间统一、评价状态、登录头像、支付方式对齐）

### 时间显示
- 全站 API 时间统一经 `utils/date.ts` 的 `parseApiDate()` / `formatApiDateTime()` / `formatApiDate()` 解析 UTC 后显示本地时间。
- 已替换：商品详情留言、首页商品日期、个人中心注册日期、管理后台用户/分类/公告/轮播/订单/商品审核表格等仍用 `new Date(...)` 的页面。

### 订单评价
- 订单详情 API 新增 **`HasReviewed`**：表示当前登录用户是否已对该订单提交评价。
- 前端 `OrderDetailView` 依据该字段隐藏「评价」按钮；已评价时展示「您已评价过此订单」标签；再次点击评价入口提示相同文案。
- 刷新页面后评价状态不再丢失（不再仅依赖内存中的 `reviewSubmitted`）。

### 登录与头像
- 登录响应 `AuthUserDto` 增加 **`Avatar`**；前端登录成功后写入 `auth_user`，导航栏首屏即可显示头像。
- `MainLayout` 仅在本地无头像时才请求 `getMyProfile()`，减少二次请求。

### 支付方式
- 后端 `OrderService.CreateAsync` 仅接受 **`Offline`（校内面交）**；传入 Alipay / WeChatPay 将返回「仅支持校内面交」，与前端 UI 一致。

### 已知遗留（影响较小，未改）
- 私信本人气泡旁头像：上传后若仅依赖缓存偶发不同步，进入个人中心或刷新后可恢复。
- 管理端部分 ESLint `any` 类型告警为历史问题，不影响运行。

---

## 2026-06-22（第四批 — 交易闭环、认证邮件、信用分与私信修复）

> 本批汇总用户在联调阶段提出的后续需求，与前述三批共同构成当前可验收版本。

### 交易流程（重要决策）
- **取消线上扫码支付**：删除 `PaymentQrPanel.vue` 及支付宝/微信二维码演示（无法真实回调，易误导）；统一为 **校内面交（Offline）**。
- **四步流程**：下单 → 卖家确认接单 → 校内面交 → **买卖双方分别确认完成**（`BuyerCompleteConfirmed` / `SellerCompleteConfirmed`）；双方均确认后订单才变为「已完成」。
- **卖家确认完成**：新增 `POST /api/orders/{id}/seller-complete`；订单详情展示双方确认状态标签。
- **订单状态同步**：详情页 3 秒轮询 + 页面重新可见时立即刷新；卖家确认/完成/取消后派发 `trade-updated`。
- **信用分规则（用户选定方案 B）**：`CreditScoreRules.cs` — 双方确认完成各 +0.05；买家取消 -0.10；评价 5★ +0.20 / 4★ +0.10 / 3★ 0 / 2★ -0.15 / 1★ -0.30；分数钳制在 1.0～5.0。

### 交易评价
- 订单完成后 **买家与卖家均可评价** 对方；评价卡片含快捷语、评分文案、评价对象展示。
- 评价提交后按星级更新被评价人信用分（见上表）。

### 交易提醒
- 导航栏私信旁 **铃铛**：`GET /api/orders/notifications`、`GET /api/orders/notifications/unread-count?since=`；每 15 秒刷新；点击跳转订单详情；已读时间存 `localStorage`。
- 私信未读数 **不包含** `[交易]` 前缀系统消息（与铃铛分开统计）。

### 私信
- 支持 **图片**（`[img]` 前缀）、**表情**；移除语音/视频按钮；右上角「⋯」跳转对方主页 `/users/:id`。
- **移除文件附件**（回形针 / `/upload/files` 调用）。
- **头像展示**：会话列表、聊天头部、消息气泡返回并展示 `Avatar` / `SenderAvatar`；本人头像同步 `auth_user` 与导航栏。
- **时间显示修复**：新增 `utils/date.ts` 的 `parseApiDate()`，将 API 返回的无时区 UTC 时间按 UTC 解析后显示本地时间。
- 已读角标：打开会话后 `markAsRead` 并刷新顶部未读数。

### 认证与邮箱
- **登录**：支持邮箱 / 学号（及管理员用户名）；登录页采用 `AuthShell` 统一视觉。
- **忘记密码**：`ForgotPasswordView` 重写 — 学号 + 注册邮箱 → 6 位验证码 → 新密码；`POST /api/auth/reset-password-with-code`。
- **修改密码**：需当前密码 + 邮箱验证码；`POST /api/auth/send-change-password-code`。
- **官方发件邮箱**：`haq.060907@qq.com`（QQ SMTP，端口 465 SSL）；授权码配置于 `appsettings.Development.json`（不入库）；`MailKit` / `SmtpEmailService`。
- **头像上传**：`POST /api/upload/avatar`；个人信息页与导航栏联动；`profile-updated` 事件刷新。

### 订单与商品管理
- 订单详情/列表返回买家卖家 **姓名、学号**；展示关联 **商品状态**。
- **我的订单**：Tab 分类（待确认 / 交易中 / 已完成 / 已取消）；已完成/已取消可 **软隐藏**（`BuyerHidden` / `SellerHidden`）。
- **我发布的商品**：导航栏「已发布商品」；在售/待审核可 **主动下架**；操作列「详情」改为紫色边框小按钮 + `View` 图标。
- **用户主页**：`/users/:id` 展示对方在售商品。

### AI 与审核
- 发布页恢复 **AI 图片审核** 与 **AI 生成描述**（根据标题/分类/成色/价格生成，非随机文案）。
- 开发环境默认 **自动审核上架**；DataSeeder 补列与历史待审核商品自动上架。

### UI / 体验修复（联调阶段）
- 修复登录/私信 **灰色超大图标**、私信角标写死为 2、个人中心栏目缺失、商品发布后他人不可见、管理员邮箱无法登录等问题。
- 首页 Hero 区（渐变、网格、插画 `AuthIllustration`）、信任卖点条、快捷入口；订单详情玻璃卡片与入场动画。
- 商品详情下单弹窗修复合计金额 ¥0.00；留言区支持表情。

### 部署与启动
- **`backend/start-backend.bat`**：发布到 `C:\dev\campus-trade-api`（绕过 Windows 智能应用控制）；启动前 **释放 5000 端口**；同步 `appsettings.Development.json`。
- **禁止**在桌面路径直接 `dotnet run`；改代码后必须重启 bat。
- Gitee 远程：`https://gitee.com/he-anqi97/campus-trade.git`

### 数据库补列（DataSeeder 自动执行）
- `Users`：`PasswordChangeCode`、`PasswordChangeCodeExpires`
- `Orders`：`BuyerHidden`、`SellerHidden`、`BuyerCompleteConfirmed`、`SellerCompleteConfirmed`
- 实体：`Messages` 私信表（见迁移 `AddMessagesAddressesReviews`）

---

## 2026-06-22（私信精简、交易提醒、个人信息 — 第三批）

### 私信
- **移除文件附件**：删除私信工具栏回形针按钮及 `/upload/files` 调用（功能不可用且非核心需求）；保留图片与表情。

### 交易提醒（可靠方案）
- **改由订单 API 驱动**：`GET /api/orders/notifications`、`GET /api/orders/notifications/unread-count?since=`，不再依赖私信 `[交易]` 消息接口是否 404。
- 前端 MainLayout 铃铛每 15 秒刷新未读；点击提醒可跳转订单详情；已读时间存 `localStorage`。

### 个人信息
- **头像上传**：Profile 页点击头像 → `/upload/images` → `PUT /api/users/me` 保存 `avatar`。
- **修改密码 + 邮箱验证码**：`POST /api/auth/send-change-password-code`、`change-password` 需 `verificationCode`；开发环境验证码输出在后端控制台。

### 首页
- 新增与登录页同风格的 **Hero 区**（渐变、网格、插画、快捷入口）。

### 订单状态同步
- 订单详情轮询改为 3 秒；页面重新可见时立即刷新；卖家确认后买家侧应看到「交易中」及铃铛提醒。

### 部署注意
- **必须重启后端** 才能加载新 API 与数据库补列（`PasswordChangeCode` 等）。

---

## 2026-06-22（联调修复、交易流程与 UI 升级 — 第二批）

> 本批变更聚焦：移除无法真实接入的「在线扫码支付」、完善校内面交流程、私信/订单/个人信息修复、交易提醒与文档同步。  
> **Gitee 远程**：`origin` → `https://gitee.com/he-anqi97/campus-trade.git`（本地曾超前若干 commit，推送前请 `git push origin main`）。

### 交易与支付（重要决策）
- **取消线上扫码支付演示**：删除 `PaymentQrPanel.vue` 及订单详情/下单弹窗中的支付宝、微信二维码区块（此前为第三方 API 生成的**模拟二维码**，无法回调更新订单状态，易误导用户）。
- **统一为校内面交**：前端 `paymentMethodOptions` 仅保留 `Offline`（校内面交）；下单与订单详情展示四步交易流程（下单 → 卖家确认 → 面交 → 买家确认完成）。
- **订单状态同步**：订单详情页每 5 秒轮询刷新；卖家确认/完成/取消后派发 `trade-updated` 事件；买家侧可收到状态变更提示。

### 后端新增 / 完善
- **订单**：`OrderService` 注入 `IUserRepository`、`IMessageRepository`；详情与列表返回买家/卖家姓名学号；支持 `[交易]` 前缀消息（下单、确认、完成、取消）；`POST /api/orders/{id}/hide` 软隐藏已完成/已取消订单；订单表 `BuyerHidden` / `SellerHidden` 字段（DataSeeder 自动补列）。
- **消息**：`GET /api/messages/trade-notifications`、未读数、批量已读；私信未读数排除 `[交易]` 消息。
- **上传**：`POST /api/upload/files` 支持 PDF/Office/压缩包等（私信发文件）。
- **公开接口**：`GET /api/users/{id}/shop`、`GET /api/users/{id}/brief`。
- **AI 描述**：`MockAiReviewService` 改为根据标题、分类、成色、价格生成描述，不再随机「学习用品」类文案。
- **AI 接口**：`generate/description`、`analyze/image` 支持传入商品上下文。

### 前端新增 / 完善
- **个人信息**：补全 `api/users.ts`（`getMyProfile`、`updateMyProfile`、`getUserBrief`），修复 Profile 页 `getMyProfile` 导出缺失导致的白屏。
- **私信**：已读角标刷新；搜索框可点击（修复装饰层遮挡）；文件走 `/upload/files`；表情按钮改为 😊；表情面板网格防溢出；三点菜单跳转对方主页 `/users/:id`。
- **导航**：顶部增加「已发布商品」「交易提醒铃铛」；MainLayout 交易通知 Popover。
- **我的订单**：Tab 分类（待确认/交易中/已完成等）+ 角色/对方列；已完成订单可「移除」。
- **订单详情**：买家卖家信息兜底拉取 `brief`；玻璃卡片 + 背景装饰 + 入场动画；**移除在线支付卡片**，改为交易流程指引。
- **发布商品**：AI 生成描述携带标题/分类；「主动下架」文案；图片 URL 规范化。
- **首页**：信任卖点条、数据统计条、装饰背景。
- **商品下单弹窗**：仅展示校内面交说明，移除支付方式选择与二维码。

### 已知限制
- 交易提醒、买卖家信息等依赖**新版后端**；若控制台出现 `trade-notifications` 404，请重启 `backend/start-backend.bat`。
- 线上支付未接入真实支付宝/微信商户，故不做扫码支付；资金流转由买卖双方线下自行完成。

---

## 2026-06-22（核心功能补全与联调）

### 后端新增 / 完善
- **管理端 API**：扩展 `AdminController`，支持待审核商品列表、按状态筛选、批量通过、订单列表查询；控制台统计字段与前端对齐（`pendingProducts` / `pendingOrders` / `productCount`）。
- **商品管理**：`ProductsController` 新增「我的商品」列表、更新、下架；`ProductService` 支持卖家编辑与软删除。
- **用户资料**：新增 `UsersController`（`GET/PUT /api/users/me`），支持查看与更新邮箱、手机、姓名。
- **公开内容**：新增 `PublicController`，匿名访问活跃轮播图与公告（`GET /api/banners`、`GET /api/notices`）。
- **审核设置**：新增 `ReviewSettingsService`，管理端可开关「商品自动审核」；开启后新发布商品直接上架。
- **订单服务**：`OrderService.ListAllAsync` 供管理端订单管理；注册 `ReviewService` 至 DI。

### 前端新增 / 完善
- **订单模块**：重写 `orders.ts`，对接取消/确认/完成/评价等真实接口；`OrdersView.vue` 接入订单列表与状态筛选。
- **商品详情**：修复 API 字段映射（标题、图片、卖家信息）；新增下单弹窗（数量、交易地点、约定时间）。
- **个人中心**：`ProfileInfoView` 对接 `/api/users/me`；新增 `MyProductsView.vue`（我发布的商品）；侧栏增加「我的订单」入口。
- **管理后台**：`AdminLayout` 增加侧边导航；注册商品审核、订单管理、系统设置路由；新增 `AdminOrderView.vue`。
- **首页**：轮播图与公告对接公开 API，无数据时保留默认渐变占位。
- **工具**：新增 `utils/jwt.ts`，供订单详情页识别当前用户身份。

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
