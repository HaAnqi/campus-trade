# 部署到公网（谁都能打开）

本地 `localhost` 只有你自己能访问。要让**互联网上任何人**用浏览器打开站点，需要把**前端静态资源**和**后端 API** 放到公网可访问的环境，并配置 **HTTPS（强烈建议）**、**数据库**与**密钥**。

## 思路概览

| 方式 | 说明 |
|------|------|
| **推荐：一台云服务器 + Nginx（同域名）** | 例如 `https://你的域名/` 放 Vue 打包后的 `dist`，`https://你的域名/api` 反代到 Kestrel。浏览器视为**同源**，几乎不用折腾 CORS。 |
| **前后端不同域名** | 例如前端 `https://app.xxx.com`、API `https://api.xxx.com`。必须在后端配置 `Cors:AllowedOrigins`，列出前端完整源（含 `https://`），生产环境建议 **`Cors:AllowAnyOrigin` 设为 `false`**。 |
| **快速演示（任意站点可调 API）** | 发布时使用仓库中的 `appsettings.Production.json`（已设 `AllowAnyOrigin: true`）。**仅适合作业/内网演示**，正式对外请改回白名单域名。 |

## 后端配置要点

1. **环境**：发布到服务器后使用 `ASPNETCORE_ENVIRONMENT=Production`（或你自定义的环境），以便加载 `appsettings.Production.json`。
2. **CORS**（`appsettings.json` / 环境变量覆盖）  
   - `Cors:AllowAnyOrigin`：`true` 时允许任意网页调用 API（无 Cookie 场景下可用；正式环境请慎用）。  
   - `Cors:AllowedOrigins`：字符串数组，例如 `["https://shop.example.com"]`。  
   - 若既非开发、又未配置 `AllowAnyOrigin` 且 `AllowedOrigins` 为空，当前代码会**回退为允许任意源**，方便用服务器 IP 临时访问；上线前请改为显式白名单。
3. **反向代理**：已启用 `ForwardedHeaders`，Nginx/Caddy 需转发 `X-Forwarded-For`、`X-Forwarded-Proto`，以便日志与 HTTPS 识别正确。
4. **监听地址**：局域网/云主机上需监听 `0.0.0.0`，例如：  
   `dotnet CampusTrade.Api.dll --urls "http://0.0.0.0:5000"`  
   生产一般由 Nginx 终止 TLS，Kestrel 只监听本机端口即可。
5. **安全**：务必修改 `Jwt:Key`、数据库连接串；修改默认管理员密码；配置防火墙只开放 80/443。

## 前端配置要点

1. 打包：在 `frontend` 目录执行 `npm run build`，产物在 `frontend/dist`。
2. 若 API 与网页**同域**且 Nginx 把 `/api` 转到后端，可在生产环境使用：  
   `VITE_API_BASE_URL=/api`  
   （可将该行写入 `frontend/.env.production`，再执行 `npm run build`。）
3. 若 API 在**另一域名**，在 `frontend/.env.production` 写完整地址，例如：  
   `VITE_API_BASE_URL=https://api.example.com/api`  
4. 联调真实后端时：`VITE_AUTH_MOCK=false`。

## Nginx 同域示例（节选）

```nginx
server {
    listen 443 ssl;
    server_name 你的域名;

    root /var/www/campus-trade/dist;
    index index.html;
    location / {
        try_files $uri $uri/ /index.html;
    }
    location /api/ {
        proxy_pass http://127.0.0.1:5000/api/;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

## 数据库

- 公网环境一般使用云厂商提供的 **SQL Server / PostgreSQL**（若改用 PG 需改 EF 提供程序与连接串）。  
- 连接串通过环境变量或服务器上的 `appsettings.Production.json` 注入，**不要**把生产密码提交到 Git。

## 「静态站 + .NET API」分离部署怎么搞

核心就两件事：**前端**只是一堆 HTML/JS/CSS（`npm run build` 后的 `dist`），可以放到任意**静态托管**；**后端**是 ASP.NET 程序，必须放在能跑 **.NET 运行时**（或容器）的环境里。两者用 **两个公网 URL** 访问时，要在后端 **CORS** 里允许前端的 `https://` 源（或暂时 `AllowAnyOrigin: true`）。

### A. 你要准备什么

1. **API 的公网地址**：例如 `https://api.你的域名.com`（或云平台给的默认域名）。  
2. **前端的公网地址**：例如 `https://www.你的域名.com` 或 `https://xxx.pages.dev`。  
3. **数据库**：云数据库或自建，连接串配进 API 的环境变量 / `appsettings.Production.json`（勿提交密钥到 Git）。

### B. 前端（静态站）——通用步骤

1. 在仓库 `frontend` 目录新建 **`.env.production`**（可参考根目录下的 `env.production.example`）：  
   - API 与前端**不同域名**时必写完整地址，例如：  
     `VITE_API_BASE_URL=https://api.你的域名.com/api`  
   - 同时设置：`VITE_AUTH_MOCK=false`  
2. 执行：  
   `npm ci`（或 `npm install`）→ `npm run build`  
3. 把生成的 **`frontend/dist` 整个目录**上传到静态托管（或交给 CI 自动上传）。

**常见静态托管（任选其一）**

| 类型 | 说明 |
|------|------|
| **云对象存储 + CDN** | 阿里云 OSS、腾讯云 COS、华为 OBS 等：开静态网站托管、绑自定义域名、开 HTTPS。适合国内访问。 |
| **Netlify / Cloudflare Pages / Vercel** | 连接 Git 仓库自动构建，或只上传 `dist`。本仓库已在 `frontend/public/_redirects` 放了 SPA 回退规则（History 路由不会 404）。 |
| **GitHub Pages** | 免费；若站点不在域名根路径，需在 `vite.config.ts` 设 `base: '/仓库名/'`，且 `VITE_API_BASE_URL` 仍指向完整 API URL。 |

### C. 后端（.NET API）——常见做法

| 方式 | 适合谁 | 怎么做（摘要） |
|------|--------|----------------|
| **一台云服务器（ECS/轻量）** | 最通用 | 安装 .NET 运行时或 SDK；`dotnet publish` 后 `dotnet xxx.dll --urls http://0.0.0.0:5000`；前面用 Nginx/Caddy 做 HTTPS 反代；用 **systemd** 保活。 |
| **Docker 镜像** | 任意支持容器的云 | 自己写 `Dockerfile` 多阶段 publish，镜像推到仓库，在容器服务/ k8s 上跑；数据库用云 RDS。 |
| **Azure App Service / 部分国外 PaaS** | 不想管服务器 | 选择 .NET 运行时，上传发布包或连 Git 自动构建；连接串配在面板「应用程序设置」里。 |
| **Railway / Render 等** | 海外访问可接受 | 通常用 Docker 或自带 .NET buildpack；暴露端口、配环境变量即可。 |

数据库在公网不要用 LocalDB；需 **SQL Server 云实例** 或把库装在 API 同一内网的服务器上。

### D. 分离部署时 CORS 必做

假设前端是 `https://app.example.com`，API 是 `https://api.example.com`：

在 API 的 `appsettings.Production.json`（或环境变量）里设置：

```json
"Cors": {
  "AllowAnyOrigin": false,
  "AllowedOrigins": [ "https://app.example.com" ]
}
```

若暂时不想配白名单、只作演示，可继续用 **`AllowAnyOrigin: true`**（见上文「快速演示」）。

### E. 和「一台机 Nginx 同域」对比

| | 同域 Nginx | 静态站 + API 分离 |
|--|------------|-------------------|
| CORS | 基本不用管 | 必须配置 `AllowedOrigins` 或 `AllowAnyOrigin` |
| 证书 | 一个域名一套 | 两个子域各要证书（或通配符） |
| 成本/运维 | 单机集中 | 静态 CDN 往往更省流量、API 可单独扩容 |

## 本机 / 服务器用 Docker 一键起 API + 数据库

仓库根目录已提供 **`docker-compose.yml`**（API + SQL Server）。需已安装 [Docker](https://www.docker.com/products/docker-desktop/)：

```bash
docker compose up -d --build
```

若提示 **`project name must not be empty`**，多为项目放在**中文路径**下导致；仓库已在 `docker-compose.yml` 顶部设置 `name: campus-trade`。仍报错时可手动指定：  
`docker compose -p campus-trade up -d --build`

- API：<http://localhost:5000>（Swagger：`/swagger`）  
- 首次 SQL 容器初始化较慢，若 API 启动失败可执行：`docker compose restart api`  
- **默认 SA 密码与 Jwt 密钥仅作演示**，上公网前务必修改 `docker-compose.yml` 中的环境变量或使用密钥管理。  
- 前端仍需单独 `npm run build` 部署静态资源，开发联调可把 `VITE_API_BASE_URL` 指到 `http://localhost:5000/api`。

谁能做什么、哪些必须你本人完成，见 [YOUR_PART.md](./YOUR_PART.md)。

更多日常开发说明见 [DEVELOPMENT.md](./DEVELOPMENT.md)。
