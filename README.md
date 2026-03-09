<h1 align="center">
    API de Autenticação com .NET 8 + JWT + MySQL
</h1>
---
<h2>
    Arquitetura:
</h2>
# Indice

- Repository Pattern
- DTO
- Entity Framework
- BCrypt password hashing
- JWT Authentication
- Swagger

## 🗂 Estrutura do meu projeto

```bash
    AuthApi
        │
        ├── Controllers
        │   └── AuthController
        │
        ├── DTOs
        │
        ├── Models
        │
        ├── Data
        │
        ├── Repositories
        │
        ├── Services
        │
        ├── Security
        │
        ├── Configurations
        │
        ├── Program.cs
        └── appsettings.json
```

## 🗂 Migration

Ter instaldo - .NET 8 SDK

- Criar banco:
```bash
    dotnet ef migrations add InitialCreate
    dotnet ef database update
```
## 🗂 Rotas da API
- Swagger irá mostrar:
```bash
    POST /api/auth/register
    POST /api/auth/login
    GET /api/auth/profile (protected)
```

## Como foi planejado a estrutura do projeto.
```bash
    ✅ Arquitetura em camadas
    ✅ Segurança JWT
    ✅ Hash de senha
    ✅ DTOs
    ✅ Repository Pattern
    ✅ Swagger
    ✅ Entity Framework
    ✅ MySQL
    ✅ Boas práticas REST
```
## 🗂 pacotes NuGet - Recomendado (estável para .NET 8)
```bash
    dotnet add package Microsoft.EntityFrameworkCore --version 8.0.0
    dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
    dotnet add package Pomelo.EntityFrameworkCore.MySql --version 8.0.2
    dotnet add package BCrypt.Net-Next --version 4.0.3
    dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.0.0
    dotnet add package Swashbuckle.AspNetCore --version 6.5.0

```

## 🗂 Projeto desenvolvido até o momento

```bash

    # Clonar o repositório
    $ git clone https://github.com/Ariel-LFerreira/estudos.git

```

---

Desenvolvido por Ariel Luiz - Agora foguete tem ré 🚀
