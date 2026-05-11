# 文档与项目约定 — 变更记录

> 说明：本文件记录 **文档与工程约定** 的演进，便于验收时追溯「需求 — 实现 — 规范」的一致性。代码层面的功能迭代建议在 Gitee 提交说明中补充。

## 2026-05-11

- **新增** `frontend/`：使用 Vite (`vue-ts` 模板) 初始化 Vue 3 工程。
- **新增** 依赖：`element-plus`、`vue-router`、`axios`、`@element-plus/icons-vue`。
- **新增** 工程规范：`eslint` + `typescript-eslint` + `eslint-plugin-vue` + `prettier` + `eslint-config-prettier`；脚本 `npm run check` 用于一致性检查。
- **新增** 路由与页面骨架：对齐 PRD 4.2.1 / 4.2.2 中的用户端主要页面及管理台控制台占位；登录/注册暂用本地占位 Token，待对接 `/api/auth/*`。
- **新增** `docs/DEVELOPMENT.md`：本地运行、环境变量、代理与 Gitee 推送说明。
- **约定** UI 主色与 PRD 4.1 一致：`#1890FF`（见 `frontend/src/styles/theme.css`）。
