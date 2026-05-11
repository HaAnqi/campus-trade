# 校园二手交易 — 后端（CampusTrade）

分层结构：**Api** → **Application**（用例/JWT/服务）→ **Domain**（实体与常量）← **Infrastructure**（EF Core、仓储、种子数据）。打开与构建请使用根目录 **`CampusTrade.sln`**（`dotnet new sln` 在 SDK 10 下默认可能生成 `.slnx`，本仓库已固定为 `.sln` 便于兼容）。

> 说明：当前机器 SDK 为 **.NET 10**，目标框架为 `net10.0`。若课程要求严格 **.NET 9**，安装 SDK 9 后将各 `.csproj` 中 `TargetFramework` 改为 `net9.0` 并还原包即可。

## 环境

- SQL Server / **LocalDB**（默认连接串见 `src/CampusTrade.Api/appsettings.json`）
- 首次建库与迁移：

```bash
cd backend
dotnet ef database update --project src/CampusTrade.Infrastructure --startup-project src/CampusTrade.Api
```

## 运行

```bash
cd backend/src/CampusTrade.Api
dotnet run
```

- HTTP：`http://localhost:5000`（与前端 Vite 代理一致）
- Swagger：`http://localhost:5000/swagger`（Development）
- 健康检查：`GET /health`

## 默认管理员

启动时若库中无管理员，会创建：

- 用户名：`admin`
- 密码：`Admin123!`
- 学号：`0000000001`

## 主要 API（前缀 `/api`）

| 区域 | 说明 |
|------|------|
| `auth/*` | 注册、登录（用户名或学号二选一）、改密、找回/重置密码 |
| `categories` | 分类列表 |
| `products` | 商品分页（热度/时间/价格排序）、详情、登录用户发布 |
| `orders` | 下单（预扣库存）、取消（回退）、卖家确认、买家完成 |
| `admin/dashboard` | 控制台统计（需 Admin） |
| `admin/products/{id}/review` | 审核商品（需 Admin） |

业务错误返回 JSON `{ "message": "..." }`；并发冲突返回 **409**。

## 公网与 CORS

- 生产环境默认见 `appsettings.Production.json`：`Cors:AllowAnyOrigin` 为 `true` 时任意网站均可跨域调用 API（适合作业演示）。正式对外建议改为 `false` 并配置 `Cors:AllowedOrigins`（前端完整 `https://域名`）。
- 更稳妥做法：用 Nginx 同域托管前端并把 `/api` 反代到本服务，见仓库根目录 `docs/DEPLOY.md`。
