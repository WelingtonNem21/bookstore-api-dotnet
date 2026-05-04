# 📚 Bookstore API (.NET)

API REST desenvolvida em .NET para gerenciamento de livros de uma livraria.

---

## 🚀 Tecnologias

- .NET
- ASP.NET Core
- Swagger
- C#

---

## 📌 Funcionalidades

- Criar livro
- Listar livros
- Buscar por ID
- Atualizar livro
- Deletar livro

---

## 📊 Modelo

- id: GUID
- title: string
- author: string
- genre: enum
- price: decimal
- stock: int

---

## ⚙️ Regras

- Não permite título + autor duplicado
- Preço >= 0
- Estoque >= 0
- Gênero válido

---

## 🔗 Endpoints

- POST /api/books
- GET /api/books
- GET /api/books/{id}
- PUT /api/books/{id}
- DELETE /api/books/{id}

---

## 📘 Swagger

Acesse:
