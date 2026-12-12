# KalaaBook Production Deployment Guide

## 1. Required Environment Variables
Set these in your container/hosting environment (never commit secrets):

- `ASPNETCORE_ENVIRONMENT=Production`
- `ConnectionStrings__DefaultConnection=<SQL Server connection string>`
- `Jwt__Issuer=https://api.kalaabook.in`
- `Jwt__Audience=https://kalaabook.in`
- `Jwt__SigningKey=<at-least-32-chars-random-secret>`
- `Msg91__AuthKey=<your-msg91-auth-key>`
- `Msg91__TemplateId=<your-msg91-dlt-template-id>`
- `Razorpay__KeyId=<your-razorpay-key-id>`
- `Razorpay__KeySecret=<your-razorpay-key-secret>`
- `Razorpay__WebhookSecret=<your-razorpay-webhook-secret>`
- `Cors__AllowedOrigins__0=https://kalaabook.in`

## 2. Database Migrations
In Production, `Database__AutoMigrateAndSeed` is `false` by default. Run migrations explicitly during deployment:
```bash
dotnet ef database update --project src/KalaaBook.Infrastructure --startup-project src/KalaaBook.Api
```

## 3. Build & Run Container
```bash
docker build -t kalaabook-api:latest .
docker run -d -p 8080:8080 --env-file .env.production kalaabook-api:latest
```
Health check endpoint: `GET /health`
