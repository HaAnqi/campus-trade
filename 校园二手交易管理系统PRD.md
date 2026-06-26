# 校园二手交易管理系统产品需求文档

> **文档版本**：2026-06-22（与当前代码实现同步，含求购、反馈申诉、FAQ 客服、在线状态、订单分析等）  
> **远程仓库**：  
> - Gitee：https://gitee.com/he-anqi97/campus-trade.git  
> - GitHub：https://github.com/HaAnqi/campus-trade.git

---

## 1. 项目概述

### 1.1 项目名称

基于 Vue 3 与 .NET Web API 的校园二手交易管理系统设计与实现

### 1.2 项目背景

高校学生群体中教材、电子产品及生活用品更替频繁，闲置物品大量产生。现有微信群、QQ 群等非结构化渠道存在信息分散、检索困难、交易流程不规范、信用难以追溯等问题。本系统采用前后端分离架构，提供规范的商品发布与审核、**求购撮合**、订单状态跟踪、私信沟通、交易提醒与**工单申诉**，提升校内二手交易效率与体验。

### 1.3 项目目标

构建基于 **Vue 3（前端）**、**.NET Web API（后端，当前 net10.0）** 和 **SQL Server（数据库）** 的完整系统，实现：

- 规范的商品发布、AI 辅助审核与管理员审核
- 商品浏览、搜索、筛选与热度推荐（支持校区筛选）
- **求购帖发布、卖家应标、买家接受并生成订单**
- **校内面交** 订单流程（不含真实线上支付）
- 买卖双方 **双向确认完成** 与交易评价、**百分制信用分** 联动
- 用户私信（含 **在线状态**）、交易铃铛提醒与用户主页
- **常见问题 FAQ 智能客服** 与 **反馈/申诉工单**
- 用户端 **订单交易分析可视化**；管理端 **多维度数据统计**
- 后台管理（审核、用户、订单、分类、公告、轮播图、工单、系统设置）

### 1.4 术语定义

| 术语 | 解释 |
|------|------|
| 普通用户 | 注册学生，可浏览、发布、求购、下单、私信、评价、提交工单 |
| 管理员 | 后台用户，审核商品、管理用户与订单、处理工单、维护公告与轮播图 |
| 商品热度 | 浏览量、收藏数、发布时间加权得分，用于排序推荐 |
| 库存锁定 | 下单预扣库存，取消订单回退，防止超卖 |
| 订单状态 | 待确认 → 交易中 → 已完成 / 已取消 |
| 双方确认完成 | 面交后买家、卖家须 **分别** 点击确认；均确认后订单才完成 |
| 校内面交 | 唯一支持的支付方式：线下当面交易，系统不代收代付 |
| 交易提醒 | 导航栏铃铛，基于订单 API 推送状态变更通知 |
| 信用分 | **百分制**，默认 **100**，范围 **0～100**，随完成交易、取消、评价星级增减 |
| 求购帖 | 买家发布需求，卖家应标报价；买家接受后自动生成订单 |
| 应标 | 卖家对求购帖提交报价、意向交易地点与留言 |
| 工单 | 用户提交的反馈/申诉，管理员处理并回复，结果通过私信通知 |
| 在线状态 | 基于 `LastActiveAt`，5 分钟内有活动视为在线 |

**校区枚举**：天津大学卫津路校区、天津大学北洋园校区。

---

## 2. 用户角色与功能模块

### 2.1 用户角色

| 角色 | 注册/分配 | 核心权限 |
|------|-----------|----------|
| 普通用户 | 自主注册（用户名、密码、学号） | 商品/求购、下单、私信、评价、工单、个人资料与头像 |
| 管理员 | 系统预置 | 控制台、商品审核、用户/订单/工单/分类/公告/轮播图管理、自动审核开关 |

**登录方式**：邮箱 + 密码，或学号 + 密码；管理员亦可用用户名 `admin` 登录。

### 2.2 用户端功能模块

| 模块 | 优先级 | 功能描述 |
|------|--------|----------|
| 登录注册 | 核心 | 注册、登录、忘记密码（邮箱验证码）、修改密码（邮箱验证码） |
| 首页 | 核心 | Hero 区、轮播图（浅色渐变/emoji 风格）、公告、分类入口、热门/最新商品、快捷入口 |
| 商品浏览 | 核心 | 分类、搜索、排序（时间/价格/热度）、校区、分页 |
| 商品详情 | 核心 | 图文、卖家信息、留言（含回复与表情）、收藏、下单弹窗 |
| 商品发布 | 核心 | 发布/编辑/下架、图片上传、AI 审核标签、AI 生成描述 |
| 求购 | 核心 | 发布求购（标题、描述、预算区间、校区、意向地点、配图）；浏览列表；卖家应标（报价+意向地点，无需绑定已有商品）；买家接受应标生成订单；关闭求购 |
| 收藏与留言 | 核心 | 收藏列表、商品留言互动 |
| 订单 | 核心 | 创建订单、**我买的/我出售的** 角色 Tab + 状态 Tab、取消、卖家确认、**双方确认完成**、软隐藏、详情时间线、**交易分析图表** |
| 私信 | 核心 | 会话列表、文字/图片/表情、未读角标、**对方在线状态**、跳转对方主页 |
| 交易提醒 | 核心 | 铃铛未读、提醒列表、跳转订单详情 |
| 常见问题 | 核心 | FAQ 侧边栏 + 智能匹配对话（本地问答库，导航栏「常见问题」） |
| 反馈申诉 | 核心 | 提交工单（功能建议/平台意见/交易问题/交易申诉）；关联订单号；最多 3 张截图；查看进度与管理员回复 |
| 用户主页 | 扩展 | `/users/:id` 查看对方在售商品 |
| 信用评价 | 扩展 | 订单完成后双向评价；百分制信用分随规则变化 |
| 个人信息 | 核心 | 资料编辑、头像上传、信用分环形图与等级、侧栏入口（订单/私信/收藏/发布/改密/反馈申诉） |

### 2.3 管理端功能模块

| 模块 | 优先级 | 功能描述 |
|------|--------|----------|
| 控制台 | 核心 | 用户/商品/待审核/订单统计；**订单/商品/工单/求购状态分布图**；近 7 日订单趋势；成交额与工单/求购概览 |
| 商品审核 | 核心 | 待审核列表、通过/拒绝、批量通过 |
| 订单管理 | 核心 | 订单列表与状态筛选 |
| 反馈申诉 | 核心 | 工单列表（状态/类型筛选）、待处理角标、处理/驳回/回复、私信通知用户 |
| 用户管理 | 核心 | 列表、禁用、删除 |
| 分类/公告/轮播图 | 核心 | CRUD |
| 系统设置 | 核心 | 商品自动审核开关（`AppSettings` 持久化） |

---

## 3. 核心业务流程

### 3.1 用户注册与登录

1. 用户填写用户名、密码、学号注册；邮箱/手机/姓名可后在个人中心补充。
2. 登录：邮箱或学号 + 密码，成功后返回 JWT，前端保存 `access_token` 与 `auth_user`；登录时更新 `LastActiveAt`。
3. **忘记密码**：输入学号 + 注册邮箱 → 官方邮箱发送 6 位验证码 → 输入验证码与新密码重置。
4. **修改密码**（已登录）：当前密码 + 邮箱验证码 + 新密码。

**官方发件邮箱**：`haq.060907@qq.com`（QQ SMTP，验证码 10 分钟有效）。

**在线心跳**：已登录用户在前台每 60 秒调用 `POST /api/users/active`；私信页轮询对方 `GET /api/users/{id}/presence`，5 分钟内有活动显示「在线」。

### 3.2 商品发布与审核

1. 卖家填写标题、描述、价格、数量、分类、成色、校区、意向交易地点、图片。
2. 可选：上传图片触发 **AI 审核**（通过/需人工）；**AI 生成描述**（基于标题、分类、成色、价格）。
3. 提交后状态为「待审核」；若开启 **自动审核** 或管理员通过 →「已上架」。
4. 卖家可在「我发布的商品」中 **主动下架**；管理员可拒绝违规商品。

### 3.3 商品购买与校内面交流程

```mermaid
sequenceDiagram
    participant B as 买家
    participant S as 卖家
    participant Sys as 系统

    B->>Sys: 下单（数量、地点、约定时间、联系方式）
    Sys->>Sys: 预扣库存，订单=待确认
    Sys->>S: 交易提醒：新订单
    S->>Sys: 确认接单
    Sys->>Sys: 订单=交易中
    Sys->>B: 交易提醒：卖家已确认
    Note over B,S: 按约定时间地点面交（线下自行付款）
    B->>Sys: 买家确认完成
    S->>Sys: 卖家确认完成
    Sys->>Sys: 双方均确认 → 订单=已完成，商品售罄则已售出
    Sys->>B: 交易提醒：交易成功
    Sys->>S: 交易提醒：交易成功
    B->>Sys: 评价卖家（可选）
    S->>Sys: 评价买家（可选）
```

**说明**：

- **不支持** 支付宝/微信扫码线上支付（已移除演示二维码）。
- 支付方式字段固定为 **校内面交（Offline）**；支付状态在双方确认完成后记为「已支付」。
- 买家可在「待确认」阶段 **取消订单**，库存回退，买家信用分 -2。
- 卖家确认接单使用自定义确认弹窗（非默认 MessageBox）。

### 3.4 求购与应标流程

```mermaid
sequenceDiagram
    participant Buyer as 求购者
    participant Seller as 应标卖家
    participant Sys as 系统

    Buyer->>Sys: 发布求购（预算、校区、意向地点等）
    Sys->>Sys: 求购状态=进行中(Open)
    Seller->>Sys: 提交应标（报价、意向交易地点、留言）
    Sys->>Buyer: 私信通知有新应标
    Buyer->>Seller: 可选：私信沟通
    Buyer->>Sys: 接受某条应标（确认交易地点/时间/联系方式）
    Sys->>Sys: 若无绑定商品则自动创建临时上架商品
    Sys->>Sys: 生成订单=待确认，求购=已成交，其余应标=已拒绝
    Sys->>Seller: 私信+交易提醒
    Note over Buyer,Seller: 后续走标准订单流程（3.3）
```

**规则要点**：

- 卖家应标 **无需** 从「我的商品」选择，系统自动在 accept 时创建 `[求购] 标题` 商品（或使用已有 ProductId）。
- 应标须填写 **意向交易地点**（文本输入）。
- 求购者可 **关闭** 进行中的求购，未处理应标一并拒绝。
- 详情页应标列表支持 **联系** 跳转私信。

### 3.5 信用分规则（百分制，已实现）

| 事件 | 信用分变化 |
|------|------------|
| 买卖双方均确认完成 | 各 **+1** |
| 买家取消订单 | 买家 **-2** |
| 收到 5 星评价 | **+4** |
| 收到 4 星评价 | **+2** |
| 收到 3 星评价 | 0 |
| 收到 2 星评价 | **-3** |
| 收到 1 星评价 | **-6** |

分数范围 **0～100**，新用户默认 **100**（历史 5 分制数据已由 DataSeeder 迁移 ×20）。个人中心展示环形进度、等级文案（极好/良好/一般/待提升）与规则说明。

### 3.6 私信流程

1. 用户从商品详情、求购详情、订单或「我的私信」进入会话。
2. 支持文字、图片（上传后 `[img]` 消息）、表情；展示双方 **头像** 与 **本地正确时间**。
3. 聊天顶栏展示对方 **在线/离线**（基于 presence API）。
4. 打开会话标记已读，顶部私信角标刷新；私信页采用加宽布局。
5. 聊天页「⋯」跳转对方 **用户主页**。

### 3.7 交易提醒流程

1. 订单创建、卖家确认、一方/双方确认完成、取消等节点产生提醒条目。
2. 导航栏铃铛显示未读数（相对上次打开时间）；点击列表项进入订单详情。
3. 与私信未读 **分开统计**。

### 3.8 常见问题（FAQ 客服）

1. 用户打开 `/support/chat`（导航「常见问题」）。
2. 左侧展示 FAQ 分类目录；右侧对话区支持自然语言提问。
3. 后端 `SupportChatService` 基于 **本地 FAQ 词库** 做关键词/相似度匹配，**不调用外部大模型 API**。
4. 未匹配时引导用户前往「反馈申诉」提交工单。

### 3.9 反馈申诉工单

1. 用户进入 `/support/feedback`（个人中心侧栏或顶栏下拉）。
2. 选择类型：功能建议、平台更新意见、**交易问题反馈**、**交易申诉**（后两类须填关联订单号，且须为本人订单）。
3. 填写标题、内容，可选上传最多 **3 张** 截图。
4. 提交后状态「待处理」；管理员在后台处理（处理中/已解决/已驳回 + 回复）。
5. 处理结果通过 **`[工单]` 前缀私信** 通知用户；管理端侧栏显示待处理角标。

---

## 4. 用户界面设计

### 4.1 设计风格

- **主色**：`#1890FF`（蓝），首页轮播与卡片采用 **浅色 pastel 渐变**（青/蓝/粉），避免过重紫色斜纹
- **布局**：卡片式、圆角、轻阴影；订单/私信页玻璃质感；私信全宽布局
- **组件库**：Element Plus（按需引入）+ 自定义 `AuthShell`、`EmojiPicker`
- **图标**：`@element-plus/icons-vue`，统一 `el-icon` 尺寸
- **数据可视化**：用户订单页与管理控制台使用 CSS 环形图/柱状图展示交易统计

### 4.2 用户端主要页面

| 页面 | 路由 | 要点 |
|------|------|------|
| 登录/注册/忘记密码 | `/login` `/register` `/forgot-password` | AuthShell 双栏布局、插画、浅色渐变 |
| 首页 | `/` | Hero、轮播 260px、公告、分类、热门/最新、信任卖点 |
| 商品列表/详情/发布 | `/products` `/products/:id` `/publish` | 筛选排序、下单弹窗、AI 审核 |
| 求购列表/发布/详情 | `/wanted` `/wanted/create` `/wanted/:id` | 校区筛选、应标弹窗、接受应标下单 |
| 个人中心 | `/profile/*` | 资料+头像+信用分、改密、私信、收藏、我的商品 |
| 我的订单 | `/orders` | 我买的/我出售的 + 状态 Tab、交易分析区、移除、详情 |
| 订单详情 | `/orders/:id` | 四步时间线、双方确认、评价、自定义确认接单 |
| 私信 | `/profile/messages` | 全宽会话+聊天、在线状态、图片/表情 |
| 常见问题 | `/support/chat` | FAQ 侧栏 + 对话 |
| 反馈申诉 | `/support/feedback` | 提交工单 + 我的工单列表 |
| 用户主页 | `/users/:id` | 对方在售商品 |

### 4.3 管理端主要页面

| 页面 | 路由 | 要点 |
|------|------|------|
| 控制台 | `/admin` | 统计卡片、多维度 donut/趋势图 |
| 商品审核 | `/admin/products` | 待审核、批量通过 |
| 订单管理 | `/admin/orders` | 状态筛选 |
| 反馈申诉 | `/admin/support` | 工单处理、待处理 badge |
| 分类/用户/公告/轮播图 | `/admin/categories` 等 | 表格 CRUD |
| 系统设置 | `/admin/settings` | 自动审核开关 |

**路由守卫**：`/admin/*` 需 JWT 且 `role === Admin`。

---

## 5. 技术架构

### 5.1 技术选型

| 分类 | 技术 | 说明 |
|------|------|------|
| 前端 | Vue 3 + Vite + TypeScript | Composition API、Vue Router 4 |
| UI | Element Plus | 表单、表格、步骤条、消息 |
| HTTP | Axios | JWT Bearer、`/api` 代理至后端 |
| 后端 | ASP.NET Core Web API | 当前目标框架 **net10.0** |
| ORM | Entity Framework Core | Code First + Migrations + DataSeeder 补列 |
| 数据库 | SQL Server | 本地/Docker 均可 |
| 认证 | JWT Bearer | 角色 Admin / User |
| 邮件 | MailKit + QQ SMTP | 验证码发送 |
| 文件 | 本地 `wwwroot/uploads` | 商品图、头像、轮播图、工单截图 |
| AI（商品） | 内置 AiReviewService | 图片/文本审核、描述生成（发布流程） |
| FAQ 客服 | SupportChatService | 本地 FAQ 匹配，无外部 API |

### 5.2 后端分层

`Controller → Application Service → Repository → EF Core`

主要控制器：`Auth`、`Products`、`Orders`、`Messages`、`Users`、`Upload`、`Public`、`Admin`、`Wanted`、`Support`、`Ai` 等。

### 5.3 热度推荐公式

```
热度得分 = 浏览量 × 0.3 + 收藏数 × 2.0 + 时间衰减因子
时间衰减因子 = 1 / (1 + ln(距发布天数 + 1))
```

列表支持按热度、价格、时间排序。

### 5.4 时间与媒体约定

- 后端时间统一 **UTC** 存储；前端 `parseApiDate()` / `formatApiTime()` 解析并转本地显示。
- 媒体 URL 经 `resolveMediaUrl()` 规范化，兼容历史绝对地址。

### 5.5 前端性能约定

- Element Plus **按需引入**，Vite 分包优化。
- 首页 API **分步/并行** 加载，单接口超时缩短，轮播等使用本地默认占位。

---

## 6. 数据库设计（核心表）

### 6.1 Users（用户）

| 字段 | 说明 |
|------|------|
| UserId, Username, PasswordHash, Role, StudentId | 基础账号 |
| Email, Phone, RealName, Avatar | 资料与头像 |
| CreditScore | 信用分 DECIMAL(5,2)，默认 100.00 |
| LastActiveAt | 最后活跃时间（在线状态） |
| PasswordResetToken/Expires | 忘记密码验证码 |
| PasswordChangeCode/Expires | 修改密码验证码 |
| IsActive, CreatedAt, UpdatedAt | 状态与时间 |

### 6.2 Products / ProductImages / Categories

商品状态：待审核、已上架、已售出、已下架；含浏览量、收藏数、校区、意向交易地点、RowVersion 并发控制。

### 6.3 Orders（订单）

| 字段 | 说明 |
|------|------|
| BuyerId, SellerId, ProductId, Quantity, Price, TotalAmount | 交易主体 |
| PaymentMethod | 固定 Offline（校内面交） |
| PaymentStatus | 未支付 / 已支付（完成时更新） |
| Status | PendingConfirm / InProgress / Completed / Cancelled |
| TradeLocation, TradeTime, Remark | 约定信息 |
| ContactQq, ContactWeChat, ContactPhone | 联系方式（可选） |
| BuyerCompleteConfirmed, SellerCompleteConfirmed | 双方完成确认 |
| BuyerHidden, SellerHidden | 列表软隐藏 |
| CreatedAt, UpdatedAt | UTC 时间 |

### 6.4 WantedPosts / WantedQuotes（求购）

**WantedPosts**：UserId, CategoryId, Title, Description, Campus, PreferredTradeLocation, Budget/BudgetMin/BudgetMax, ImageUrl, Status(Open/Closed/Fulfilled)。

**WantedQuotes**：WantedPostId, SellerId, ProductId（可空）, Price, PreferredTradeLocation, Message, Status(Pending/Accepted/Rejected), OrderId。

### 6.5 SupportTickets（工单）

TicketId, UserId, Category, OrderId（可空）, Title, Content, Status, AdminReply, ImageUrls（JSON 数组）, CreatedAt, UpdatedAt。

### 6.6 Messages（私信）

MessageId, SenderId, ReceiverId, Content, IsRead, CreatedAt。系统通知前缀：`[交易]`、`[求购]`、`[工单]` 等。

### 6.7 Reviews（评价）

OrderId 唯一；ReviewerId, RevieweeId, Rating(1-5), Content, CreatedAt。

### 6.8 AppSettings（系统设置）

SettingKey / SettingValue 键值对，如 `ProductAutoApprove`。

### 6.9 其他

Favorites、Comments（楼中楼）、Notices、Banners、Addresses（迁移中存在）等。

---

## 7. 主要 API 约定（节选）

### 7.1 认证

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/api/auth/register` | 注册 |
| POST | `/api/auth/login` | 登录 |
| POST | `/api/auth/forgot-password` | 发送找回密码验证码 |
| POST | `/api/auth/reset-password-with-code` | 验证码重置密码 |
| POST | `/api/auth/send-change-password-code` | 发送修改密码验证码（需登录） |
| POST | `/api/auth/change-password` | 修改密码 |

### 7.2 订单

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/api/orders` | 创建订单 |
| GET | `/api/orders/mine` | 我的订单（含 isBuyer） |
| POST | `/api/orders/{id}/seller-confirm` | 卖家确认接单 |
| POST | `/api/orders/{id}/complete` | 买家确认完成 |
| POST | `/api/orders/{id}/seller-complete` | 卖家确认完成 |
| POST | `/api/orders/{id}/cancel` | 买家取消 |
| POST | `/api/orders/{id}/hide` | 软隐藏 |
| GET | `/api/orders/notifications` | 交易提醒列表 |
| GET | `/api/orders/notifications/unread-count` | 未读数 |

### 7.3 求购

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/wanted` | 公开求购列表（可按校区） |
| GET | `/api/wanted/mine` | 我的求购 |
| GET | `/api/wanted/{id}` | 详情（含应标列表） |
| POST | `/api/wanted` | 发布求购 |
| POST | `/api/wanted/{id}/quotes` | 提交应标 |
| POST | `/api/wanted/quotes/{quoteId}/accept` | 接受应标并生成订单 |
| POST | `/api/wanted/{id}/close` | 关闭求购 |

### 7.4 支持与 FAQ

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/api/support/chat` | FAQ 智能匹配（可匿名） |
| GET | `/api/support/faq` | FAQ 目录 |
| POST | `/api/support/tickets` | 提交工单 |
| GET | `/api/support/tickets/mine` | 我的工单 |
| GET | `/api/support/tickets/{id}` | 工单详情 |
| GET | `/api/admin/support/tickets` | 管理端工单列表 |
| GET | `/api/admin/support/tickets/pending-count` | 待处理数量 |
| POST | `/api/admin/support/tickets/{id}/process` | 处理工单 |

### 7.5 私信

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/messages/conversations` | 会话列表（含 avatar、在线） |
| GET | `/api/messages/conversation/{userId}` | 消息记录 |
| POST | `/api/messages/send` | 发送 |
| POST | `/api/messages/read/{senderId}` | 标记已读 |
| GET | `/api/messages/unread-count` | 私信未读 |

### 7.6 用户与在线

| 方法 | 路径 | 说明 |
|------|------|------|
| GET/PUT | `/api/users/me` | 个人资料 |
| GET | `/api/users/{id}/shop` | 用户主页商品 |
| POST | `/api/users/active` | 心跳更新活跃时间 |
| GET | `/api/users/{id}/presence` | 在线状态 |
| POST | `/api/upload/avatar` | 头像上传 |
| POST | `/api/upload/images` | 商品/聊天/工单图片 |

### 7.7 管理端

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/admin/dashboard` | 控制台统计与分析 |
| GET/PUT | `/api/admin/settings/review` | 自动审核开关 |

---

## 8. 部署与运行

### 8.1 本地开发

| 服务 | 地址 | 启动方式 |
|------|------|----------|
| 前端 | http://localhost:5173 | `cd frontend && npm run dev` |
| 后端 | http://localhost:5000 | **双击** `backend/start-backend.bat` |

**注意**：Windows 桌面路径下 Smart App Control 可能阻止 `dotnet run`；bat 会发布到 `C:\dev\campus-trade-api` 并释放 5000 端口。健康检查：`/health` → `Healthy`。

### 8.2 配置

- 前端：`frontend/.env.development` 中 `VITE_API_BASE_URL` / 代理
- 后端：`appsettings.json` + `appsettings.Development.json`（SMTP 授权码 **勿提交 Git**）
- 数据库：首次 `dotnet ef database update` 或由启动时 **DataSeeder** 补列（含求购、工单、LastActiveAt、AppSettings 等）

### 8.3 默认管理员

- 用户名：`admin` / 邮箱：`admin@campus.local` / 学号：`0000000001`
- 密码：`Admin123!`

---

## 9. 验收标准

### 9.1 功能验收

- [ ] 注册登录、忘记密码（邮箱验证码）可用
- [ ] 商品发布→审核→列表可见；AI 审核/描述正常
- [ ] 求购发布→应标→接受→生成订单→标准面交流程闭环
- [ ] 下单→卖家确认→面交→**双方确认完成**→状态与商品状态同步
- [ ] 订单页「我买的/我出售的」筛选与交易分析图表展示
- [ ] 交易铃铛、私信（头像/时间/图片/表情/在线状态）正常
- [ ] 常见问题 FAQ 匹配与反馈申诉工单提交、管理端处理、私信通知
- [ ] 评价后百分制信用分按规则变化
- [ ] 管理端控制台统计、商品审核、用户/订单/工单管理正常

### 9.2 非功能

- JWT 与角色权限有效；密码 BCrypt 存储
- 库存并发下单不超卖；取消回退库存
- 前端 `npm run check` 通过；后端编译发布成功
- 管理端路由非 Admin 用户不可访问

---

## 10. 已知限制与后续扩展

| 项目 | 说明 |
|------|------|
| 线上支付 | 未接入真实支付宝/微信商户，故意不做扫码支付 |
| FAQ 客服 | 本地关键词匹配，非 ChatGPT 等大模型；复杂问题依赖工单 |
| 纠纷处理 | 原 Disputes 表设计保留；当前通过 **SupportTicket 申诉类型** 实现基础申诉 |
| 邮件 | 依赖 QQ SMTP 授权码；未配置时验证码接口可能失败 |
| 实时通信 | 私信/提醒/在线状态为轮询 + 心跳，非 WebSocket |
| .NET 版本 | PRD 初稿写 .NET 9；仓库当前为 **net10.0** |
| 信用分 | 已由 5 分制迁移为 **100 分制**，旧库由 DataSeeder 自动换算 |

---

## 11. 结论

本系统面向校园二手交易场景，在规范的商品审核与热度推荐基础上，实现了 **校内面交 + 双向确认完成** 的订单闭环、**求购应标撮合**、**私信沟通 + 在线状态 + 交易铃铛** 的消息体系、**FAQ 客服 + 工单申诉** 的用户服务，以及 **百分制信用分** 与 **用户/管理端交易数据分析** 可视化。前端采用现代化浅色 UI 与统一认证壳层，后端采用分层 REST API 与 JWT 鉴权，满足课程大作业核心功能验收，并保留实时推送、支付接入等扩展空间。

详细迭代过程见 **`docs/DOC_HISTORY.md`**。
