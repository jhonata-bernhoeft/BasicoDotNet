# API de Avisos - Sistema de Gerenciamento

## 📋 Visão Geral

API REST para gerenciamento completo de avisos (CRUD), implementada seguindo os princípios de Clean Architecture e padrão CQRS com MediatR.

## 🏗️ Arquitetura

### Camadas
- **Presentation Layer** (API): Controllers REST
- **Application Layer**: Handlers, Requests, Responses e Validações
- **Domain Layer**: Entidades e Interfaces de Repositório
- **Infrastructure Layer**: Implementação de Repositórios (InMemory Database)

### Padrões Utilizados
- **CQRS**: Separação entre Commands (escrita) e Queries (leitura)
- **MediatR**: Mediador para desacoplar controllers dos handlers
- **Repository Pattern**: Abstração de acesso a dados
- **Soft Delete**: Exclusão lógica mantendo histórico
- **FluentValidation**: Validações em pipeline antes da execução dos handlers

## 🔧 Funcionalidades Implementadas

### Endpoints Disponíveis

#### 1. **GET /api/v1/avisos**
Retorna todos os avisos ativos cadastrados.

**Response 200:**

**Response 204:** Sem avisos cadastrados

---

#### 2. **GET /api/v1/avisos/{id}**
Retorna um aviso específico por ID (somente ativos).

**Response 200:**
**Response 404:** Aviso não encontrado
**Response 400:** ID inválido (≤ 0)

---

#### 3. **POST /api/v1/avisos**
Cria um novo aviso.

**Request Body:**

**Response 201:**

**Validações:**
- Título: obrigatório, máximo 200 caracteres
- Mensagem: obrigatória, máximo 1000 caracteres

---

## 🛡️ Regras de Negócio Implementadas

### 1. Auditoria Automática
- **DataCriacao**: Definida automaticamente na criação (UTC)
- **DataEdicao**: Atualizada automaticamente em toda modificação (UTC)

### 2. Soft Delete
- Avisos não são fisicamente removidos do banco
- Campo `Ativo` é definido como `false`
- Avisos inativos não aparecem nas listagens e buscas

### 3. Validações (FluentValidation)
Todas as validações ocorrem **antes** dos handlers serem executados:

- **GetAvisoRequest**: ID > 0
- **CreateAvisoRequest**:
    - Título não vazio e ≤ 200 caracteres
    - Mensagem não vazia e ≤ 1000 caracteres
- **UpdateAvisoRequest**:
    - ID > 0
    - Mensagem não vazia e ≤ 1000 caracteres
    - **Apenas a mensagem pode ser editada**
- **DeleteAvisoRequest**: ID > 0

### 4. Filtro de Avisos Ativos
- `ObterTodosAvisosAsync()` e `ObterAvisoPorIdAsync()` retornam apenas avisos com `Ativo = true`

---
## 🚀 Decisões de Design

### 1. Padrão CQRS
- **Queries** (leitura): Retornam dados sem modificações, usam `NoTracking` para performance
- **Commands** (escrita): Realizam modificações e persistem no banco

### 2. Validações na Camada de Aplicação
- FluentValidation garante que dados inválidos não cheguem aos handlers
- Retorno automático de `400 Bad Request` com mensagens descritivas

### 3. Soft Delete
- Preserva histórico de avisos para auditoria
- Filtros automáticos nas queries evitam retornar inativos

### 4. Imutabilidade do ID
- ID da entidade possui setter `private` para prevenir alterações indevidas

### 5. UTC para Datas
- Todas as datas são armazenadas em UTC para evitar problemas com fusos horários

### 6. Operadores de Conversão Implícita
- Facilita conversão de `AvisoEntity` para DTOs de Response
- Código mais limpo: `(GetAvisoResponse)entity`

---

## 🔮 Melhorias Futuras

### 🗄️ 1. Persistência com Entity Framework Core + PostgreSQL
**Situação Atual:** InMemory Database (dados perdidos ao reiniciar)

**Melhoria:**
- Implementar Code First com Migrations
- Utilizar PostgreSQL como banco de dados
- Criar camada de infraestrutura específica: `Bernhoeft.GRT.Teste.Infra.Persistence.Postgres`
- Configurar Connection String via `appsettings.json` ou variáveis de ambiente

**Benefícios:**
- Persistência real dos dados
- Melhor performance em produção
- Suporte a transações complexas
- Backup e recovery nativos

- ### 🛡️ 2. Middleware Global de Tratamento de Erros
**Situação Atual:** Erros tratados individualmente nos handlers

**Melhoria:**
- Criar middleware customizado para capturar exceções
- Implementar logging estruturado (Serilog)
- Separar erros de negócio, validação e infraestrutura

**Benefícios:**
- Respostas consistentes em toda API
- Melhor debugging com traceId
- Logs centralizados
- Facilita troubleshooting em produção

---

### 🔑 3. Substituir IDs `int` por `Guid`
**Situação Atual:** IDs numéricos sequenciais

**Melhoria:**
- Usar `Guid` como identificador único
- Prevenir enumeration attacks
- Facilitar distribuição de dados (microserviços)
- Melhorar segurança ao não expor quantidade de registros

**Benefícios:**
- Maior segurança
- IDs globalmente únicos
- Melhor para sistemas distribuídos
- Geração de ID no cliente quando necessário

---

### 📝 4. Padronização de Mensagens de Erro
**Situação Atual:** Mensagens hardcoded nos validators e handlers

**Melhoria:**
- Implementar classe estática `ErrorMessages`
- Códigos de erro únicos para rastreabilidade

**Benefícios:**
- Facilita manutenção
- Suporte multilíngue
- Documentação centralizada
- Códigos de erro rastreáveis em logs

### 🧹 5. Global Usings
**Situação Atual:** Usings repetidos em todos os arquivos

**Melhoria:**
- Criar `GlobalUsings.cs` na raiz de cada projeto
- Reduzir verbosidade do código
- Manter consistência entre arquivos

**Benefícios:**
- Menos linhas de código
- Melhor legibilidade
- Reduz merge conflicts
- Mais produtividade

---

### 🧪 6. Testes Unitários com FluentAssertions
**Situação Atual:** Sem cobertura de testes

**Melhoria:**
- Implementar testes unitários para handlers
- Utilizar xUnit como framework
- FluentAssertions para assertions legíveis
- Moq para mocks de dependências
- Cobertura mínima de 80%

**Benefícios:**
- Garantia de qualidade
- Refatoração segura
- Documentação viva
- CI/CD confiável

---

### 🐳 7. Dockerização Completa + Testes de Integração
**Situação Atual:** Dockerfile básico

**Melhoria:**
- Docker Compose com API + PostgreSQL + Redis (cache)
- Dockerfile multi-stage para otimização
- Container específico para testes de integração
- Scripts de seed de dados para desenvolvimento

**Benefícios:**
- Ambiente idêntico em dev/staging/prod
- Testes de integração isolados
- Facilita onboarding de novos devs
- Deploy simplificado

---

### 🛡️ 8. Guard Clauses para Validação de Entidades
**Situação Atual:** Validação apenas em requests

**Melhoria:**
- Implementar biblioteca Guard (ex: Ardalis.GuardClauses)
- Validações no construtor/setters das entidades
- Garantir estado válido sempre
- Fail-fast approach

**Benefícios:**
- Entidades sempre válidas
- Encapsulamento real
- Menos bugs em runtime
- Código mais expressivo

---

### 💎 9. Domain-Driven Design (DDD) com Domínios Ricos
**Situação Atual:** Entidades anêmicas (apenas getters/setters)

**Melhoria:**
- Implementar Value Objects (Titulo, Mensagem)
- Adicionar lógica de negócio nas entidades
- Eventos de domínio (AvisoCriado, AvisoAtualizado)
- Agregados bem definidos

**Benefícios:**
- Lógica de negócio centralizada
- Imutabilidade onde apropriado
- Código autodocumentado
- Menos bugs de estado inválido
- Melhor testabilidade

---

### 🔐 10. Implementar Autenticação e Autorização JWT
**Situação Atual:** `[AllowAnonymous]` em todos endpoints

**Melhoria:**
- Implementar JWT Bearer Authentication
- Roles e Claims para autorização
- Refresh Token para segurança
- Rate limiting por usuário

### 📊 11. Observabilidade (Logging, Metrics, Tracing)
**Melhoria:**
- Integrar Serilog para logging estruturado
- OpenTelemetry para distributed tracing
- Prometheus + Grafana para métricas
- Health checks (/health, /health/ready)

### 🚀 12. Cache Distribuído (Redis)
**Melhoria:**
- Cache de leituras frequentes
- Invalidação inteligente em updates
- Reduzir carga no banco
- Cache aside pattern

### 📄 13. Paginação e Filtros Avançados
**Melhoria:**
- Paginação para listagem de avisos
- Filtros por data, status, texto
- Ordenação configurável
- HATEOAS para navegação
### 🔄 14. Pipeline de CI/CD
**Melhoria:**
- GitHub Actions ou Azure DevOps
- Build automatizado
- Testes automatizados
- Deploy em Kubernetes/Azure App Service
- Análise de código estático (SonarQube)

---

## 📝 Notas Adicionais

- **Autenticação**: Controller configurado com `[AllowAnonymous]` para fins de teste
- **Banco de Dados**: InMemory (dados perdidos ao reiniciar)
- **Versionamento**: API v1.0 (suporta versionamento futuro)