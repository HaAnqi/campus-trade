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

## 无服务器 / PaaS

也可将 API 部署到支持 .NET 的容器服务，将 `dist` 放到对象存储 + CDN；核心是：**公网 URL + HTTPS + CORS/同域二选一**。具体面板以各云文档为准。

更多日常开发说明见 [DEVELOPMENT.md](./DEVELOPMENT.md)。
