# 校园二手交易管理系统 — 开发说明

本文档与根目录《校园二手交易管理系统PRD.md》保持一致：技术栈为 **Vue 3 + Vite + Element Plus + Vue Router + Axios**（前端），后端规划为 **.NET 9 Web API**（尚未在本仓库实现）。

## 目录结构

| 路径 | 说明 |
|------|------|
| `frontend/` | 用户端与管理台入口共用的 Vue 3 工程（管理端路由前缀 `/admin`） |
| `docs/DEVELOPMENT.md` | 本开发说明 |
| `docs/DOC_HISTORY.md` | 文档与约定变更记录 |
| `校园二手交易管理系统PRD.md` | 产品需求（权威业务说明） |

## 本地运行（前端）

```bash
cd frontend
npm install
npm run dev
```

默认开发服务器由 Vite 输出（一般为 `http://localhost:5173`）。

## 环境变量

- `frontend/.env.development` 中配置 `VITE_API_BASE_URL`（默认 `/api`）。
- `VITE_AUTH_MOCK`：为 `true` 时，登录与密码相关接口在浏览器内模拟成功（无后端也可演示）；对接真实 API 时请改为 `false`。
- `frontend/vite.config.ts` 将 `/api` 代理到 `http://localhost:5000`，与 .NET 本地调试端口对齐后可直接联调（可按实际端口修改）。

## 认证相关接口（约定，待后端实现）

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/api/auth/login` | 请求体为 `{ username, password }` 或 `{ studentId, password }` |
| POST | `/api/auth/forgot-password` | 请求体 `{ studentId, email }` |
| POST | `/api/auth/reset-password` | 请求体 `{ token, newPassword }` |
| POST | `/api/auth/change-password` | 需 Bearer，请求体 `{ currentPassword, newPassword }` |

## 规范与一致性检查

在 `frontend` 目录执行：

```bash
npm run check
```

包含：**ESLint**、**Prettier（检查）**、**vue-tsc 类型检查**。提交前建议通过，以保证代码风格与类型一致。

## 与 PRD 的对应关系（前端阶段）

- **主色**：`#1890FF`（见 `frontend/src/styles/theme.css` 与 Element Plus 主色变量）。
- **已搭好路由与占位页面**：首页、登录/注册、商品列表/详情、发布、个人中心、订单列表/详情、管理台控制台骨架。
- **登录方式**：支持**用户名**或**学号** + 密码；提供**找回密码**（学号 + 绑定邮箱）、**重置密码**（邮件 token）、**个人中心修改密码**页面与 `src/api/auth.ts` 封装。
- **待后端就绪后对接**：上述 Auth 接口实装、商品 CRUD、订单状态机、留言树、图片上传、热度排序等（见 PRD 第 3、4、6 章）。

## Gitee 留痕

在 Gitee 新建仓库后，在本项目根目录关联远程并推送：

```bash
git remote add origin <你的 Gitee 仓库 HTTPS 或 SSH 地址>
git push -u origin main
```

具体分支名以你在 Gitee 上初始化仓库时的默认分支为准。
