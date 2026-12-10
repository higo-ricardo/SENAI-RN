# ExoApi (.NET 8)

API REST para gerenciamento de projetos (CRUD) com autenticação JWT, autorização por perfil, tratamento global de exceções e documentação Swagger.

## Requisitos atendidos
- Ambiente .NET 8 configurado.
- Banco de dados real SQL Server via script `db.sql` (na pasta do projeto).
- CRUD de projetos com `GET`, `POST`, `PUT` e `DELETE`.
- Respostas padronizadas para sucesso e erros comuns (400, 401, 403, 404, 409, 500).
- Tratamento global de exceções com middleware.
- Autenticação JWT e autorização por perfil (`Administrador` para exclusão).
- Documentação Swagger com suporte a JWT.

## Configuração do banco (real)
1. Abra o SQL Server Management Studio (ou ferramenta equivalente).
2. Execute o script `db.sql` (dentro da pasta `BACKEND/ExoApi .NET`).
3. Confira a connection string em `appsettings.json` (`ConnectionStrings:DefaultConnection`).

Connection string padrão:
`Server=localhost;Database=ExoApiDb;Trusted_Connection=True;TrustServerCertificate=True;`

## Como executar
```bash
dotnet restore
dotnet run
```

## Swagger
Após executar a aplicação, acesse:
- `/swagger`

## Login (usuário seed do script)
- **Email:** `admin@exoapi.com`
- **Senha:** `admin123`
- **Perfil:** `Administrador`

Use o endpoint `POST /api/auth/login` para obter o token JWT e clique em **Authorize** no Swagger (Bearer {token}).
