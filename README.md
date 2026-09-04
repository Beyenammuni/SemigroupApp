# SemigroupApp API

SemigroupApp, matematiksel **semigroup hesaplamaları** yapmak, sonuçları kaydetmek ve kullanıcı bazlı hesaplama geçmişini yönetmek için geliştirilmiş bir REST API'dir.

Backend aşağıdaki teknolojiler kullanılarak geliştirilmiştir:

* .NET 10
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* JWT Authentication
* Refresh Token
* CQRS / MediatR
* FluentValidation
* Swagger / OpenAPI
* Docker

---

## 1. API'yi Kullanma

Frontend uygulaması API'ye HTTP istekleri göndererek çalışır.

Development ortamında:

```text
http://localhost:5050
```

Swagger:

```text
http://localhost:5050/swagger
```

Production ortamında API adresi deployment tamamlandıktan sonra buraya eklenecektir:

```text
https://YOUR-DOMAIN/api
```

> Frontend geliştiricisi production adresini aldıktan sonra sadece `Base URL` değerini değiştirmelidir.

---

# 2. Authentication

API'de kullanıcı authentication sistemi **JWT Bearer Token** kullanmaktadır.

Login işleminden sonra API bir `accessToken` ve `refreshToken` döndürür.

Korumalı endpoint'lerde access token şu HTTP header ile gönderilmelidir:

```http
Authorization: Bearer ACCESS_TOKEN
```

Örneğin:

```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
```

Flutter tarafında token, sonraki authenticated request'lerde otomatik olarak header'a eklenmelidir.

---

# 3. Authentication Endpoints

## Register

```http
POST /api/Auth/register
```

Yeni kullanıcı hesabı oluşturur.

---

## Login

```http
POST /api/Auth/login
```

Kullanıcı giriş yapar.

Başarılı login sonucunda:

* Access Token
* Refresh Token

alınır.

Access token authenticated endpoint'lerde kullanılmalıdır.

---

## Refresh Token

```http
POST /api/Auth/refresh
```

Access token süresi dolduğunda refresh token kullanılarak yeni token alınır.

Frontend tarafında access token geçersiz olduğunda refresh token mekanizması kullanılmalıdır.

---

## Current User

```http
GET /api/Auth/me
```

Mevcut authenticated kullanıcının bilgilerini getirir.

Bu endpoint için:

```http
Authorization: Bearer ACCESS_TOKEN
```

gereklidir.

---

## Forgot Password

```http
POST /api/Auth/forgot-password
```

Şifre sıfırlama işlemini başlatır.

Kullanıcının e-posta adresine password reset bağlantısı gönderilir.

---

## Reset Password

```http
POST /api/Auth/reset-password
```

Password reset token kullanılarak yeni şifre belirlenir.

---

## Delete Account

```http
DELETE /api/Auth/account
```

Authenticated kullanıcının hesabını siler.

Bu endpoint için JWT Access Token gereklidir.

---

# 4. Calculation Endpoints

## Create Calculation

```http
POST /api/Calculations
```

Yeni bir semigroup calculation oluşturur.

Authenticated kullanıcı tarafından gönderilen calculation otomatik olarak ilgili kullanıcıya bağlanır.

JWT gerekir:

```http
Authorization: Bearer ACCESS_TOKEN
```

---

## Get My Calculations

```http
GET /api/Calculations
```

Mevcut kullanıcının calculation kayıtlarını getirir.

Kullanıcı yalnızca kendi kayıtlarını görebilir.

JWT gerekir.

---

## Get Calculation By ID

```http
GET /api/Calculations/{id}
```

Belirli bir calculation kaydını getirir.

JWT gerekir.

Kullanıcı yalnızca kendisine ait calculation kaydına erişebilir.

---

## Delete Calculation

```http
DELETE /api/Calculations/{id}
```

Belirli bir calculation kaydını siler.

JWT gerekir.

---

# 5. Admin API

Admin endpoint'leri sadece `Admin` rolüne sahip kullanıcılar tarafından kullanılabilir.

Örneğin:

```http
Authorization: Bearer ADMIN_ACCESS_TOKEN
```

## Users

```http
GET /api/admin/users
GET /api/admin/users/{id}
```

Kullanıcı listesini ve belirli kullanıcı bilgilerini getirir.

---

## Change User Role

```http
PUT /api/admin/users/{id}/role
```

Kullanıcının rolünü değiştirir.

---

## Delete User

```http
DELETE /api/admin/users/{id}
```

Kullanıcı siler.

---

## Admin Calculations

```http
GET /api/AdminCalculations
```

Admin tarafından kullanıcıların calculation kayıtlarını görüntülemek için kullanılır.

---

## Statistics

```http
GET /api/admin/statistics
```

Admin dashboard için istatistik bilgilerini döndürür.

Örneğin:

```json
{
  "totalUsers": 10,
  "totalCalculations": 125,
  "calculationsToday": 7
}
```

---

# 6. HTTP Status Codes

Frontend uygulaması aşağıdaki HTTP status code'lara göre davranmalıdır:

| Status                      | Anlamı                                            |
| --------------------------- | ------------------------------------------------- |
| `200 OK`                    | İşlem başarılı                                    |
| `201 Created`               | Yeni kaynak oluşturuldu                           |
| `400 Bad Request`           | Gönderilen veri geçersiz                          |
| `401 Unauthorized`          | Kullanıcı authenticated değil veya token geçersiz |
| `403 Forbidden`             | Kullanıcının bu işlemi yapma yetkisi yok          |
| `404 Not Found`             | Kaynak bulunamadı                                 |
| `409 Conflict`              | Çakışma                                           |
| `500 Internal Server Error` | Sunucu tarafında beklenmeyen hata                 |

---

# 7. JWT Kullanımı

Frontend uygulamasında login sonrasında:

```text
accessToken
refreshToken
```

saklanmalıdır.

Authenticated request:

```http
GET /api/Auth/me
Authorization: Bearer ACCESS_TOKEN
```

Access token süresi dolarsa:

```http
POST /api/Auth/refresh
```

kullanılarak yeni token alınmalıdır.

Frontend uygulaması kullanıcıyı gereksiz yere tekrar login ekranına göndermemelidir.

---

# 8. Flutter Entegrasyonu

Flutter uygulamasında API için merkezi bir `Base URL` kullanılmalıdır.

Örneğin:

```text
BASE_URL = https://YOUR-DOMAIN
```

Request:

```text
BASE_URL + /api/Auth/login
```

veya:

```text
BASE_URL + /api/Calculations
```

Authentication gerektiren endpoint'lerde:

```http
Authorization: Bearer ACCESS_TOKEN
```

header'ı eklenmelidir.

---

# 9. Swagger

API endpoint'lerini test etmek için Swagger kullanılabilir.

Development:

```text
http://localhost:5050/swagger
```

Swagger üzerinden:

1. Endpoint seçilir.
2. Request body girilir.
3. JWT gereken endpoint'ler için authentication yapılır.
4. Request gönderilir.
5. Response kontrol edilir.

---

# 10. Önemli Not

Frontend geliştiricisinin database'e doğrudan bağlanmasına gerek yoktur.

Frontend → API → Database

şeklinde çalışır.

Flutter uygulaması yalnızca API endpoint'leri ile iletişim kurmalıdır.

Database connection string, SQL Server bilgileri, JWT secret key ve diğer secret bilgiler frontend'e verilmemelidir.

---

# 11. Production

Production ortamında sistem aşağıdaki yapıda çalışacaktır:

```text
Flutter App
     │
     ▼
HTTPS
     │
     ▼
Coolify
     │
     ▼
SemigroupApp API
     │
     ▼
SQL Server
```

SQL Server doğrudan internete açılmayacaktır.

Frontend geliştiricisine verilmesi gereken temel bilgi:

```text
API Base URL:
https://YOUR-DOMAIN
```

Swagger:

```text
https://YOUR-DOMAIN/swagger
```

Production deployment tamamlandıktan sonra gerçek domain bilgileri bu README içerisinde güncellenecektir.
