# Gerador de JWT com ASP.NET Core Minimal API

Um projeto prático desenvolvido para entender os fundamentos, a estrutura e a geração de tokens JWT (JSON Web Tokens) utilizando C# e ASP.NET Core.

## 💻 Tecnologias Utilizadas
* C# / .NET
* ASP.NET Core (Minimal APIs)
* Biblioteca `System.IdentityModel.Tokens.Jwt`

## 🎯 O que o projeto faz
Atualmente, a aplicação atua como um gerador didático para explorar o payload de um JWT. Ao rodar a aplicação e acessar a rota raiz (`/`), ela:
1. Instancia um usuário em memória.
2. Gera as *Claims* baseadas nas informações e *Roles* do usuário.
3. Define o tempo de expiração.
4. Emite e retorna o token JWT em formato de texto.

## 📂 Estrutura do Projeto
* `Program.cs`: Configuração da Minimal API, rotas e injeção de dependência.
* `Models/User.cs`: Representação do modelo de usuário (Id, Email, Password, Roles).
* `Services/TokenService.cs`: Core do projeto. Contém a lógica de fabricação do JWT e definição de Claims.
* `Configuration.cs`: Gerenciamento estático de configurações (como a chave privada).

## 🚧 Aprendizados e Arquitetura
Este é um projeto focado no entendimento do **funcionamento interno** do JWT. Durante o desenvolvimento, foram mapeados pontos cruciais de segurança para aplicações reais:
* **Assinatura do Token:** A versão inicial explora o conceito de um token sem assinatura (`"alg": "none"` no cabeçalho). O entendimento de como aplicar `SigningCredentials` com algoritmos como HMAC SHA256 é fundamental para evitar adulterações.
* **Segurança de Dados:** Compreensão de que JWTs são codificados em Base64 e não criptografados, logo, dados sensíveis (como senhas puras) nunca devem fazer parte do *Payload*.
* **Gerenciamento de Chaves:** A necessidade de evoluir chaves hardcoded para ambientes seguros (como `appsettings.json`, User Secrets ou cofres de nuvem).

## 🚀 Próximos Passos
- [ ] Aplicar a correção da assinatura do token no `TokenService` instanciando corretamente o `SymmetricSecurityKey`.
- [ ] Refatorar a criação da chave privada para fora do código fonte.
- [ ] Criar um endpoint real de `/login` para validar credenciais via método POST.
- [ ] Implementar suporte a hash de senhas (ex: BCrypt).
- [ ] Adicionar os middlewares `AddAuthentication` e `AddAuthorization`.
- [ ] Criar rotas protegidas utilizando a anotação `[Authorize]`.