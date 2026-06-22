# 校园二手交易管理系统产品需求文档

## 1. 项目概述

### 1.1 项目名称
基于 Vue 3 与 .NET 9 Web API 的校园二手交易管理系统设计与实现

### 1.2 项目背景
随着高校学生群体中教材、电子产品及生活用品的频繁更替，校园内产生了大量闲置物品。现有的交易方式主要依赖微信群、QQ群等非结构化渠道，存在信息分散、检索困难、交易流程不规范等问题。因此，有必要设计并实现一个基于前后端分离架构的校园二手交易管理系统，以提高信息组织效率，规范交易流程，并提升用户体验。

### 1.3 项目目标
构建一个基于 Vue 3（前端）、.NET 9 Web API（后端）和 SQL Server（数据库）的完整系统，实现以下目标：
- 提供规范的商品发布与管理机制
- 支持商品浏览、搜索与筛选
- 实现订单管理与交易状态跟踪
- 构建后台管理系统实现审核与维护
- 引入基于热度的商品推荐机制提升用户体验

### 1.4 术语定义
| 术语 | 解释 |
|------|------|
| 普通用户 | 系统注册的学生用户，可浏览、发布商品，进行交易 |
| 管理员 | 系统后台管理用户，负责审核商品、管理用户、处理订单等 |
| 商品热度 | 基于浏览量、收藏数和发布时间加权计算的商品受欢迎程度综合评分 |
| 库存锁定 | 下单时预扣减库存，订单取消时自动回退，防止超卖 |
| 订单状态 | 订单在交易流程中的不同阶段：待确认、交易中、已完成、已取消 |
| 商品状态 | 商品在系统中的生命周期状态：待审核、已上架、已售出、已下架 |
| 一级分类 | 本系统采用扁平分类结构，不设多级分类层级 |

## 2. 核心功能

### 2.1 用户角色
| 角色 | 注册方式 | 核心权限 |
|------|----------|----------|
| 普通用户 | 自主注册 | 浏览商品、发布商品、收藏商品、留言咨询、下单购买、管理个人订单与商品 |
| 管理员 | 系统分配 | 审核商品、管理用户、管理分类、处理订单、发布公告、查看统计数据 |

### 2.2 功能模块

#### 2.2.1 用户端模块

| 模块 | 优先级 | 功能描述 |
|------|--------|----------|
| 登录注册模块 | 核心 | 用户注册（用户名、密码、学号、邮箱）、用户登录（支持邮箱登录或学号登录）、修改密码、个人信息管理 |
| 首页模块 | 核心 | 轮播图展示、热门商品推荐、最新商品、分类入口、搜索框 |
| 商品浏览模块 | 核心 | 分类筛选、关键字搜索、排序（时间/价格/热度）、分页展示 |
| 商品详情模块 | 核心 | 商品信息展示、商品图片展示、发布者信息、留言区（支持回复）、收藏按钮、下单按钮 |
| 商品发布模块 | 核心 | 发布商品、上传图片（支持任意大小图片，后端自动压缩）、编辑商品、删除商品、查看审核状态 |
| 收藏与留言模块 | 核心 | 收藏商品、查看收藏列表、商品留言互动 |
| 订单模块 | 核心 | 创建订单、查看订单、取消订单、确认交易完成、订单状态显示 |
| 信用评价模块 | 扩展 | 订单完成后对交易对象进行评分和评价 |

#### 2.2.2 管理端模块

| 模块 | 优先级 | 功能描述 |
|------|--------|----------|
| 控制台 | 核心 | 系统概览（用户总数、待审核商品数、待处理订单数等核心指标） |
| 用户管理 | 核心 | 查看用户、禁用用户、删除用户 |
| 商品审核管理 | 核心 | 审核商品、上架/下架商品、删除违规商品 |
| 分类管理 | 核心 | 添加分类、修改分类、删除分类 |
| 订单管理 | 核心 | 查看订单、按状态筛选、查看订单详情 |
| 公告与轮播图管理 | 核心 | 发布公告、管理首页轮播 |
| 数据统计模块 | 扩展 | 用户统计、商品统计、订单统计、分类占比 |
| 交易保障管理 | 扩展 | 纠纷处理、交易记录审核 |

> **说明**：标注为"核心"的功能为本次大作业必须实现的功能；标注为"扩展"的功能在时间允许的情况下实现，若无法完成不影响项目验收。

## 3. 核心流程

### 3.1 用户注册与登录流程
1. 用户访问系统，点击注册按钮
2. 填写注册信息（用户名、密码、学号、邮箱），用户名允许重复
3. 系统验证学号唯一性（邮箱可为空），注册时实时检查学号是否已被使用
4. 用户可选择使用邮箱或学号登录系统（用户名不再用于登录）
5. 系统验证凭据并返回 JWT Token

**登录方式说明：**
- 支持两种登录方式：邮箱登录 或 学号登录
- 用户名用于展示，不用于身份验证
- 密码验证使用 BCrypt 哈希

### 3.2 商品发布流程
1. 登录用户点击"发布商品"按钮
2. 填写商品信息（标题、描述、价格、数量、分类、图片等）
3. 提交商品信息
4. 系统保存商品信息，状态为"待审核"
5. 管理员审核商品
6. 审核通过后，商品状态变为"已上架"；审核拒绝则状态变为"已下架"

### 3.3 商品购买流程
1. 用户浏览商品，找到心仪商品
2. 查看商品详情，确认商品信息
3. 点击"下单"按钮，输入购买数量、交易地点和约定时间，选择支付方式（默认线下支付）
4. 系统校验库存充足后，**预扣减库存**，生成订单，状态为"待确认"，支付方式为"线下支付"，支付状态为"未支付"
5. 商品发布者确认订单
6. 订单状态变为"交易中"
7. 双方按约定的地点和时间完成线下交易
8. 买家确认收货，系统更新支付状态为"已支付"，订单状态变为"已完成"
9. 库存为0时商品状态自动变为"已售出"
10. **若买家取消订单，系统自动回退库存**

### 3.4 商品审核流程
1. 管理员登录后台
2. 进入"商品审核"模块
3. 查看待审核商品列表
4. 审核商品（通过/拒绝）
5. 审核通过的商品状态变为"已上架"
6. 审核拒绝的商品状态变为"已下架"，卖家可在修改后重新提交

### 3.5 信用评价流程（扩展功能）
1. 订单完成后，系统提示买家对卖家进行评价
2. 买家对卖家的商品质量、交易态度等进行评分（1-5星）和文字评价
3. 系统记录评价信息，并自动重新计算卖家的平均信用评分（CreditScore = 所有评价的 Rating 算术平均值）
4. 评价内容对其他用户可见，作为交易参考

### 3.6 纠纷处理流程（扩展功能）
1. 交易过程中，若出现问题，用户可发起纠纷
2. 用户填写纠纷原因，上传相关证据
3. 管理员收到纠纷申请，进行审核
4. 管理员根据证据和规则做出处理决定
5. 系统记录处理结果，更新相关订单状态

## 4. 用户接口设计

### 4.1 设计风格
- 主色调：蓝色系（#1890FF）
- 辅助色：白色（#FFFFFF）、浅灰色（#F5F5F5）
- 字体：默认字体，标题16-20px，正文14px，辅助文字12px
- 按钮样式：圆角矩形，主按钮蓝色填充，次要按钮边框样式
- 布局风格：卡片式布局，清晰的信息层级
- 图标风格：线性图标，简洁现代

### 4.2 页面设计概览

#### 4.2.1 用户端页面
| 页面名称 | 模块名称 | 功能描述 | UI元素 |
|---------|---------|----------|--------|
| 登录/注册页 | 登录注册模块 | 用户登录、注册 | 登录表单、注册表单 |
| 首页 | 首页模块 | 轮播图、热门商品、最新商品、分类入口 | 轮播图组件、商品卡片列表、分类导航 |
| 商品列表页 | 商品浏览模块 | 分类筛选、搜索、排序、分页 | 筛选条件面板、搜索框、排序下拉框、商品卡片列表、分页控件 |
| 商品详情页 | 商品详情模块 | 商品信息、图片、留言（含回复）、收藏、下单 | 商品图片轮播、商品信息区域、留言列表、收藏按钮、下单按钮 |
| 发布商品页 | 商品发布模块 | 填写商品信息、上传图片 | 表单输入框、图片上传组件、提交按钮 |
| 个人中心页 | 个人信息管理 | 管理个人信息、查看发布商品、收藏商品、订单 | 导航菜单、信息展示区域、列表展示 |
| 订单详情页 | 订单模块 | 查看订单详情、确认交易 | 订单信息展示、状态显示、操作按钮 |

#### 4.2.2 管理端页面
| 页面名称 | 模块名称 | 功能描述 | UI元素 |
|---------|---------|----------|--------|
| 登录页 | 管理员登录 | 管理员登录 | 登录表单 |
| 控制台 | 控制台 | 系统概览、核心数据指标 | 统计卡片（用户总数、商品总数、待审核数、待处理订单数） |
| 用户管理页 | 用户管理 | 查看、禁用、删除用户 | 用户列表、操作按钮 |
| 商品审核页 | 商品审核管理 | 审核商品、上架/下架 | 商品列表、审核按钮、状态切换 |
| 分类管理页 | 分类管理 | 添加、修改、删除分类 | 分类列表、操作按钮、表单 |
| 订单管理页 | 订单管理 | 查看、筛选订单 | 订单列表、筛选条件、操作按钮 |
| 公告管理页 | 公告与轮播图管理 | 发布、管理公告 | 公告列表、发布表单 |
| 轮播图管理页 | 公告与轮播图管理 | 管理首页轮播图 | 轮播图列表、上传组件 |

## 5. 技术架构

### 5.1 技术选型

| 分类 | 技术 | 版本 | 选型理由 |
|------|------|------|----------|
| 前端框架 | Vue | 3.x | 课程要求"Vue 2.0及以上版本"，Vue 3为当前稳定版本，Composition API更灵活，生态成熟 |
| 前端组件库 | Element Plus | 最新稳定版 | Element UI 的 Vue 3 版本，组件丰富，与 Vue 3 完美兼容 |
| 前端HTTP客户端 | Axios | 1.x | 基于Promise的HTTP客户端，用于与后端API交互 |
| 前端路由 | Vue Router | 4.x | Vue 3 官方路由库，支持 Composition API |
| 前端构建工具 | Vite | 5.x | Vue 3 官方推荐构建工具，开发体验和构建速度优于 Webpack |
| 后端框架 | .NET Web API | 9.0 LTS | 微软官方Web API框架，长期支持版本，性能优异，与SQL Server生态兼容性好 |
| 后端认证 | JWT Bearer | - | 无状态认证，便于系统水平扩展 |
| 后端ORM | Entity Framework Core | 9.0 | 与 .NET 9 版本对齐，微软官方ORM框架，简化数据库操作 |
| 数据库 | SQL Server | 2019+ | 关系型数据库，适合存储结构化数据，与.NET生态兼容性好 |

### 5.2 架构设计
- **前端架构**：单页应用（SPA），使用 Vue 3 Composition API 进行组件化开发，通过 Vue Router 4 实现页面路由，Axios 与后端 API 交互，Vite 作为构建工具
- **后端架构**：RESTful API 设计，采用分层架构（Controller → Service → Repository），使用 .NET 9 Web API 构建业务逻辑，通过 Entity Framework Core 9 与 SQL Server 交互
- **数据库架构**：关系型数据库设计，使用 SQL Server 存储数据，通过 EF Core Code First 进行数据建模和迁移管理
- **文件存储**：图片文件（商品图片、用户头像、轮播图、纠纷证据等）存储在服务器本地目录（如 `/wwwroot/uploads/`），数据库中保存相对访问路径

### 5.3 推荐机制说明
本系统采用**基于商品热度的加权排序推荐**，计算公式如下：

```
热度得分 = 浏览量 × 0.3 + 收藏数 × 2.0 + 时间衰减因子
时间衰减因子 = 1 / (1 + ln(距发布天数 + 1))
```

其中 `ln` 为自然对数（以 e 为底）。该机制综合考虑了商品的受欢迎程度（浏览量、收藏数）和新旧程度（时间衰减），确保热门商品和新发布商品都能获得合理的曝光。实现简单高效，适合校园级交易系统的数据规模。

### 5.4 核心流程图

```mermaid
sequenceDiagram
    participant Client as 前端(Vue 3)
    participant Server as 后端API(.NET 9)
    participant DB as SQL Server

    Client->>Server: POST /api/auth/login (用户名, 密码)
    Server->>DB: 查询用户 WHERE Username = ? AND Role = ?
    alt 用户存在且密码正确
        DB-->>Server: 返回用户信息
        Server->>Server: 生成JWT Token
        Server-->>Client: 200 OK { "token": "...", "user": {...} }
    else 用户不存在或密码错误
        DB-->>Server: 返回空
        Server-->>Client: 401 Unauthorized { "message": "用户名或密码错误" }
    end

    Client->>Server: POST /api/products (商品信息, Authorization: Bearer Token)
    Server->>Server: 验证JWT Token + 角色权限
    Server->>DB: INSERT INTO Products (Status = '待审核')
    DB-->>Server: 插入成功
    Server-->>Client: 201 Created { "productId": 1, "status": "待审核" }

    Client->>Server: GET /api/products?category=1&sort=hot&page=1
    Server->>DB: 查询商品列表，按热度得分排序
    DB-->>Server: 返回商品列表(分页)
    Server-->>Client: 200 OK { "products": [...], "total": 50 }

    Client->>Server: POST /api/orders (商品ID, 数量, 交易地点, 约定时间)
    Server->>Server: 验证JWT Token + 校验库存
    Server->>DB: INSERT INTO Orders + UPDATE Products SET Quantity = Quantity - ?
    DB-->>Server: 插入成功
    Server-->>Client: 201 Created { "orderId": 1, "status": "待确认" }
```

## 6. 数据库设计

### 6.1 核心表结构

#### 6.1.1 Users（用户表）
> 统一存储所有用户（普通用户和管理员），通过 Role 字段区分角色。学号为校园用户的核心标识，设为必填且唯一。用户名字段不再唯一，允许重复。邮箱用于登录验证。

| 字段名 | 数据类型 | 约束 | 描述 |
|--------|----------|------|------|
| UserId | INT | PRIMARY KEY IDENTITY(1,1) | 用户ID |
| Username | NVARCHAR(50) | NOT NULL | 用户名（允许重复，仅用于展示） |
| PasswordHash | NVARCHAR(255) | NOT NULL | 密码哈希（BCrypt） |
| Role | NVARCHAR(20) | NOT NULL DEFAULT 'User' | 角色（User、Admin） |
| StudentId | NVARCHAR(20) | UNIQUE NOT NULL | 学号（校园用户核心标识，用于登录） |
| Email | NVARCHAR(100) | NULL | 邮箱（可用于登录验证） |
| Phone | NVARCHAR(20) | NULL | 手机号（可后续在个人中心补充） |
| RealName | NVARCHAR(50) | NULL | 真实姓名 |
| Avatar | NVARCHAR(255) | NULL | 头像URL |
| CreditScore | DECIMAL(3,2) | DEFAULT 5.00 | 平均信用评分（1.00-5.00），由系统根据评价自动计算 |
| IsActive | BIT | DEFAULT 1 | 是否激活 |
| CreatedAt | DATETIME | DEFAULT GETDATE() | 创建时间 |
| UpdatedAt | DATETIME | DEFAULT GETDATE() | 更新时间 |

#### 6.1.2 Categories（分类表）
> 本系统采用一级分类结构，不设多级分类层级。

| 字段名 | 数据类型 | 约束 | 描述 |
|--------|----------|------|------|
| CategoryId | INT | PRIMARY KEY IDENTITY(1,1) | 分类ID |
| Name | NVARCHAR(50) | UNIQUE NOT NULL | 分类名称 |
| Description | NVARCHAR(255) | NULL | 分类描述 |
| SortOrder | INT | DEFAULT 0 | 排序权重 |
| CreatedAt | DATETIME | DEFAULT GETDATE() | 创建时间 |
| UpdatedAt | DATETIME | DEFAULT GETDATE() | 更新时间 |

#### 6.1.3 Products（商品表）

| 字段名 | 数据类型 | 约束 | 描述 |
|--------|----------|------|------|
| ProductId | INT | PRIMARY KEY IDENTITY(1,1) | 商品ID |
| UserId | INT | FOREIGN KEY REFERENCES Users(UserId) | 发布者ID |
| CategoryId | INT | FOREIGN KEY REFERENCES Categories(CategoryId) | 分类ID |
| Title | NVARCHAR(100) | NOT NULL | 商品标题 |
| Description | NVARCHAR(MAX) | NOT NULL | 商品描述 |
| Price | DECIMAL(10,2) | NOT NULL | 商品单价 |
| Quantity | INT | NOT NULL DEFAULT 1 | 库存数量 |
| Views | INT | DEFAULT 0 | 浏览量 |
| FavoritesCount | INT | DEFAULT 0 | 收藏数（冗余字段，提升查询性能） |
| Status | NVARCHAR(20) | DEFAULT '待审核' | 商品状态（待审核、已上架、已售出、已下架） |
| CreatedAt | DATETIME | DEFAULT GETDATE() | 创建时间 |
| UpdatedAt | DATETIME | DEFAULT GETDATE() | 更新时间 |

#### 6.1.4 ProductImages（商品图片表）

| 字段名 | 数据类型 | 约束 | 描述 |
|--------|----------|------|------|
| ImageId | INT | PRIMARY KEY IDENTITY(1,1) | 图片ID |
| ProductId | INT | FOREIGN KEY REFERENCES Products(ProductId) | 商品ID |
| ImageUrl | NVARCHAR(255) | NOT NULL | 图片存储相对路径（如 /uploads/products/xxx.jpg） |
| IsMain | BIT | DEFAULT 0 | 是否主图 |
| SortOrder | INT | DEFAULT 0 | 图片排序 |
| CreatedAt | DATETIME | DEFAULT GETDATE() | 创建时间 |

#### 6.1.5 Favorites（收藏表）

| 字段名 | 数据类型 | 约束 | 描述 |
|--------|----------|------|------|
| FavoriteId | INT | PRIMARY KEY IDENTITY(1,1) | 收藏ID |
| UserId | INT | FOREIGN KEY REFERENCES Users(UserId) | 用户ID |
| ProductId | INT | FOREIGN KEY REFERENCES Products(ProductId) | 商品ID |
| CreatedAt | DATETIME | DEFAULT GETDATE() | 创建时间 |

> **约束**：UNIQUE(UserId, ProductId)，确保同一用户对同一商品只能收藏一次。

#### 6.1.6 Comments（留言表）
> 留言采用楼中楼回复模式，通过 ParentCommentId 实现父子关系。

| 字段名 | 数据类型 | 约束 | 描述 |
|--------|----------|------|------|
| CommentId | INT | PRIMARY KEY IDENTITY(1,1) | 留言ID |
| ProductId | INT | FOREIGN KEY REFERENCES Products(ProductId) | 商品ID |
| UserId | INT | FOREIGN KEY REFERENCES Users(UserId) | 用户ID |
| ParentCommentId | INT | FOREIGN KEY REFERENCES Comments(CommentId) NULL | 父留言ID（NULL表示顶层留言，非NULL表示回复） |
| Content | NVARCHAR(500) | NOT NULL | 留言内容 |
| CreatedAt | DATETIME | DEFAULT GETDATE() | 创建时间 |

#### 6.1.7 Orders（订单表）

| 字段名 | 数据类型 | 约束 | 描述 |
|--------|----------|------|------|
| OrderId | INT | PRIMARY KEY IDENTITY(1,1) | 订单ID |
| BuyerId | INT | FOREIGN KEY REFERENCES Users(UserId) | 买家ID |
| SellerId | INT | FOREIGN KEY REFERENCES Users(UserId) | 卖家ID |
| ProductId | INT | FOREIGN KEY REFERENCES Products(ProductId) | 商品ID |
| Quantity | INT | NOT NULL DEFAULT 1 | 购买数量 |
| Price | DECIMAL(10,2) | NOT NULL | 交易单价（下单时快照） |
| TotalAmount | DECIMAL(10,2) | NOT NULL | 订单总金额（Price × Quantity） |
| PaymentMethod | NVARCHAR(20) | DEFAULT '线下支付' | 支付方式（线下支付） |
| PaymentStatus | NVARCHAR(20) | DEFAULT '未支付' | 支付状态（未支付、已支付） |
| Status | NVARCHAR(20) | DEFAULT '待确认' | 订单状态（待确认、交易中、已完成、已取消） |
| TradeLocation | NVARCHAR(200) | NOT NULL | 约定交易地点 |
| TradeTime | DATETIME | NULL | 约定交易时间 |
| Remark | NVARCHAR(255) | NULL | 买家备注 |
| CreatedAt | DATETIME | DEFAULT GETDATE() | 创建时间 |
| UpdatedAt | DATETIME | DEFAULT GETDATE() | 更新时间 |

#### 6.1.8 Reviews（评价表，扩展功能）

| 字段名 | 数据类型 | 约束 | 描述 |
|--------|----------|------|------|
| ReviewId | INT | PRIMARY KEY IDENTITY(1,1) | 评价ID |
| OrderId | INT | FOREIGN KEY REFERENCES Orders(OrderId) | 订单ID |
| ReviewerId | INT | FOREIGN KEY REFERENCES Users(UserId) | 评价人（买家）ID |
| RevieweeId | INT | FOREIGN KEY REFERENCES Users(UserId) | 被评价人（卖家）ID |
| Rating | INT | NOT NULL CHECK(Rating BETWEEN 1 AND 5) | 评分（1-5星） |
| Content | NVARCHAR(500) | NULL | 评价内容 |
| CreatedAt | DATETIME | DEFAULT GETDATE() | 创建时间 |

> **约束**：UNIQUE(OrderId)，每个订单只能评价一次。评价提交后，系统自动重新计算被评价用户的 CreditScore（所有已收到的 Rating 算术平均值）。

#### 6.1.9 Disputes（纠纷表，扩展功能）

| 字段名 | 数据类型 | 约束 | 描述 |
|--------|----------|------|------|
| DisputeId | INT | PRIMARY KEY IDENTITY(1,1) | 纠纷ID |
| OrderId | INT | FOREIGN KEY REFERENCES Orders(OrderId) | 订单ID |
| InitiatorId | INT | FOREIGN KEY REFERENCES Users(UserId) | 发起者ID |
| Reason | NVARCHAR(500) | NOT NULL | 纠纷原因 |
| Evidence | NVARCHAR(MAX) | NULL | 证据（图片URL或描述） |
| Status | NVARCHAR(20) | DEFAULT '待处理' | 状态（待处理、处理中、已解决、已关闭） |
| HandlerId | INT | FOREIGN KEY REFERENCES Users(UserId) | 处理管理员ID |
| Resolution | NVARCHAR(MAX) | NULL | 处理结果 |
| CreatedAt | DATETIME | DEFAULT GETDATE() | 创建时间 |
| UpdatedAt | DATETIME | DEFAULT GETDATE() | 更新时间 |

#### 6.1.10 Notices（公告表）

| 字段名 | 数据类型 | 约束 | 描述 |
|--------|----------|------|------|
| NoticeId | INT | PRIMARY KEY IDENTITY(1,1) | 公告ID |
| Title | NVARCHAR(100) | NOT NULL | 公告标题 |
| Content | NVARCHAR(MAX) | NOT NULL | 公告内容 |
| PublishedBy | INT | FOREIGN KEY REFERENCES Users(UserId) | 发布者（管理员）ID |
| IsActive | BIT | DEFAULT 1 | 是否激活 |
| CreatedAt | DATETIME | DEFAULT GETDATE() | 创建时间 |
| UpdatedAt | DATETIME | DEFAULT GETDATE() | 更新时间 |

#### 6.1.11 Banners（轮播图表）

| 字段名 | 数据类型 | 约束 | 描述 |
|--------|----------|------|------|
| BannerId | INT | PRIMARY KEY IDENTITY(1,1) | 轮播图ID |
| ImageUrl | NVARCHAR(255) | NOT NULL | 图片存储相对路径 |
| LinkUrl | NVARCHAR(255) | NULL | 链接URL |
| SortOrder | INT | DEFAULT 0 | 排序权重 |
| IsActive | BIT | DEFAULT 1 | 是否激活 |
| CreatedAt | DATETIME | DEFAULT GETDATE() | 创建时间 |
| UpdatedAt | DATETIME | DEFAULT GETDATE() | 更新时间 |

### 6.2 数据库关系图

```mermaid
erDiagram
    Users ||--o{ Products : "发布(Publish)"
    Users ||--o{ Favorites : "收藏(Collect)"
    Users ||--o{ Comments : "留言(Comment)"
    Comments ||--o{ Comments : "回复(Reply)"
    Users ||--o{ Orders : "购买(Buy)"
    Users ||--o{ Orders : "销售(Sell)"
    Users ||--o{ Reviews : "评价(Review)"
    Users ||--o{ Reviews : "被评价(BeReviewed)"
    Users ||--o{ Disputes : "发起(Initiate)"
    Users ||--o{ Disputes : "处理(Handle)"
    Users ||--o{ Notices : "发布(Publish)"
    Categories ||--o{ Products : "分类(BelongTo)"
    Products ||--o{ ProductImages : "图片(HasImage)"
    Products ||--o{ Favorites : "被收藏(FavoritedBy)"
    Products ||--o{ Comments : "被留言(CommentedOn)"
    Products ||--o{ Orders : "被购买(Ordered)"
    Orders ||--o{ Reviews : "关联(HasReview)"
    Orders ||--o{ Disputes : "关联(HasDispute)"
```

## 7. 项目实施计划

### 7.1 开发阶段

| 阶段 | 任务 | 时间估计 |
|------|------|----------|
| 需求分析与设计 | 需求分析、系统设计、数据库设计 | 1周 |
| 前端开发 | 登录注册、首页、商品列表、商品详情、发布商品、个人中心、订单管理 | 3周 |
| 后端开发 | API接口开发、业务逻辑实现、数据库交互 | 3周 |
| 测试与调试 | 功能测试、性能测试、Bug修复 | 1周 |
| 部署与上线 | 系统部署、文档整理 | 1周 |

### 7.2 风险评估

| 风险 | 影响 | 应对措施 |
|------|------|----------|
| 技术难点 | 图片上传与处理、JWT认证实现、库存并发控制 | 提前研究相关技术，参考官方文档和成熟方案 |
| 时间紧张 | 开发周期短，任务量大 | 区分核心/扩展功能优先级，优先实现核心功能 |
| 需求变更 | 需求可能在开发过程中变更 | 建立需求变更管理机制，及时沟通 |
| 性能问题 | 数据量增长后查询变慢 | 建立合理索引，优化慢查询 |

## 8. 项目验收标准

### 8.1 功能验收
- 所有核心功能正常运行
- 用户注册、登录、发布商品、购买商品等流程畅通
- 管理员审核、管理功能正常
- 基于热度的推荐排序生效
- 库存扣减与回退逻辑正确

### 8.2 技术验收
- 前端代码结构清晰，组件化程度高
- 后端API符合RESTful规范
- 数据库设计合理，表关系正确
- JWT认证机制正常工作

### 8.3 文档验收
- 产品需求文档完整（本文档）
- 技术方案文档清晰
- 代码注释充分
- 部署文档详细

## 9. 安全考虑

### 9.1 系统安全性设计
- **数据加密**：用户密码采用 BCrypt 哈希算法存储，敏感信息传输使用 HTTPS 加密
- **权限控制**：基于 JWT 的身份认证，通过 Role 字段实现角色级别的接口访问控制
- **输入验证**：前端和后端双重验证，使用 EF Core 参数化查询防止 SQL 注入，对用户输入进行 HTML 编码防止 XSS 攻击
- **文件上传安全**：限制上传文件类型（仅允许图片格式），限制文件大小，对上传文件名进行重命名防止路径遍历攻击
- **安全审计**：记录关键操作（登录、发布、下单等）的操作日志，便于追溯和排查安全问题

### 9.2 隐私保护
- **用户数据保护**：严格遵守个人信息保护相关法律法规
- **数据访问控制**：用户只能访问自己的订单、收藏等个人数据，管理员按角色权限访问管理数据
- **隐私政策**：明确告知用户数据收集、使用和保护策略

## 10. 用户体验设计

### 10.1 设计原则
- **简洁直观**：界面设计简洁明了，操作流程直观易懂
- **交互反馈**：操作后及时给予用户反馈（成功/失败提示），提升操作体验
- **加载优化**：图片懒加载、数据分页加载，提高页面加载速度
- **错误处理**：友好的错误提示信息，引导用户正确操作

### 10.2 信息架构
- **清晰的导航结构**：用户端和管理端分离，导航层次明确
- **合理的信息组织**：商品信息分类清晰，搜索和筛选功能便捷
- **热度推荐**：首页展示热门商品和新发布商品，提升用户浏览效率

## 11. 系统性能要求

### 11.1 响应时间
- **页面加载时间**：首页加载时间不超过 3 秒
- **API响应时间**：核心API响应时间不超过 500ms
- **数据查询时间**：常规查询响应时间不超过 1 秒

### 11.2 并发处理
- **支持并发用户数**：同时在线用户数不低于 100 人
- **订单处理能力**：支持正常的并发下单操作

### 11.3 稳定性
- **系统可用性**：在正常网络环境下系统稳定运行
- **故障恢复**：异常情况下系统能正确返回错误信息，不出现数据损坏

## 12. 当前实现与 PRD 差异说明

> 本章节记录当前代码实现与原始 PRD 文档之间的差异，以及新增的功能特性。

### 12.1 登录方式变更
| 特性 | PRD 描述 | 当前实现 |
|------|----------|----------|
| 登录方式 | 用户名登录 | 支持邮箱登录 或 学号登录 |
| 用户名唯一性 | 用户名唯一 | 用户名允许重复（仅用于展示） |
| 登录验证字段 | Username | Email 或 StudentId |

### 12.2 用户注册流程
| 特性 | PRD 描述 | 当前实现 |
|------|----------|----------|
| 用户名验证 | 注册时验证用户名唯一 | 不再做用户名唯一性检查 |
| 学号验证 | 学号唯一性检查 | 注册时实时检查学号是否已被注册 |
| 邮箱 | 可后续在个人中心补充 | 必填，用于登录验证 |
| 密码显示 | 无 | 支持手动切换显示/隐藏密码 |

### 12.3 图片上传与处理
| 特性 | PRD 描述 | 当前实现 |
|------|----------|----------|
| 图片大小限制 | 前端 10MB 限制 | 移除前端限制，允许任意大小 |
| 图片压缩 | 无 | 后端自动压缩（最大 1920x1080，JPEG 85% 质量） |
| 压缩库 | - | SixLabors.ImageSharp |

### 12.4 AI 审核功能（占位实现）
| 特性 | PRD 描述 | 当前实现 |
|------|----------|----------|
| AI 审核 | 应有自动审核功能 | 存在 MockAiReviewService，但未实际接入 AI API |
| 审核流程 | 商品发布后自动审核 | 商品仍需管理员手动审核 |
| 审核状态 | 自动设置 | PendingReview → OnShelf/OffShelf（需管理员操作） |

### 12.5 JWT 认证
| 特性 | PRD 描述 | 当前实现 |
|------|----------|----------|
| Token 存储 | - | localStorage |
| 请求携带方式 | - | Authorization: Bearer Token |

### 12.6 技术栈更新
| 分类 | PRD 描述 | 当前实现 |
|------|----------|----------|
| .NET 版本 | .NET 9 | .NET 10 |
| 前端构建 | Vite 5.x | Vite 8.x |
| 图片处理库 | - | SixLabors.ImageSharp 3.1.7 |

## 13. 结论

本项目设计并实现了一个基于 Vue 3 与 .NET 10 Web API 的校园二手交易管理系统，通过前后端分离架构实现了商品发布、浏览、交易等核心功能，并引入了基于商品热度的加权排序推荐机制提升用户体验。系统采用统一的用户表配合角色字段实现权限管理，具有完整的商品审核流程和订单状态跟踪能力，能够满足校园二手交易的实际需求。

**当前实现的主要特性：**
- 支持邮箱和学号两种登录方式，用户名不再用于身份验证
- 后端自动对上传图片进行压缩处理（SixLabors.ImageSharp）
- JWT Token 认证，支持 localStorage 存储
- 基于 Element Plus 的现代化 UI 设计
- 具备 Mock AI 审核服务框架（待接入真实 AI API）

**待完善功能：**
- AI 审核功能目前为占位实现，需要接入真实的 AI 内容审核 API（如百度、阿里的内容审核服务）才能实现全自动审核

项目技术栈符合课程要求，架构设计合理，功能模块划分清晰，核心功能与扩展功能区分明确。通过本项目的实施，不仅可以解决校园二手交易的信息组织问题，还可以锻炼学生的前后端分离开发能力和系统设计能力。
