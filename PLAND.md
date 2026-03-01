# PLAN.MD — Development Roadmap

## 🎯 App Goal
[Describe your app and its users]

## ✅ Completed
- [x] Clean Architecture project setup
- [x] EF Core + SQL Server
- [x] JWT Auth (Register, Login, Refresh Token)
- [x] Role-based Authorization (Admin, User)
- [x] Global Exception Middleware
- [x] ApiResponse<T> wrapper
- [x] BaseEntity + Soft Delete

## 🔄 In Progress
- [ ] Product Management
  - [x] Domain Entity
  - [x] DTOs
  - [x] Repository
  - [ ] Service
  - [ ] Controller

## 📌 Up Next (in order)
1. Category Management
2. File Upload (product images)
3. Order Management
4. Email Notifications
5. Pagination + Search

## 🚫 Blockers
- None

## 🏗️ Decisions Made
- Repository pattern only (no MediatR for now)
- Roles as string claims in JWT
- All deletes are soft deletes