# Sistema de Gerenciamento de Propostas de Seguro

Sistema desenvolvido seguindo os princípios de Arquitetura Hexagonal (Ports & Adapters), dividido em microserviços, utilizando .NET 8, SQL Server, e boas práticas de Clean Code, DDD e SOLID.

## 📋 Visão Geral

O sistema é composto por dois microserviços principais e um frontend:

1. **PropostaService**: Gerencia propostas de seguro (criação, listagem, alteração de status)
2. **ContratacaoService**: Efetua a contratação de propostas aprovadas
3. **Frontend Angular**: Interface web para gerenciar propostas e contratações

### Arquitetura

```
┌─────────────────────────────────────────────────────────────┐
│                     PropostaService                         │
│  ┌──────────┐  ┌──────────────┐  ┌──────────────────────┐  │
│  │   API    │──│ Application  │──│     Domain           │  │
│  │          │  │   Service    │  │   (Entities, Repos)  │  │
│  └────┬─────┘  └──────┬───────┘  └──────────┬───────────┘  │
│       │                │                      │              │
│       └────────────────┼──────────────────────┘              │
│                        │                                     │
│                ┌───────▼────────┐                           │
│                │ Infrastructure │                           │
│                │  (EF Core, DB) │                           │
│                └────────────────┘                           │
└─────────────────────────────────────────────────────────────┘
                            │
                            │ HTTP REST
                            │
┌───────────────────────────▼─────────────────────────────────┐
│                  ContratacaoService                         │
│  ┌──────────┐  ┌──────────────┐  ┌──────────────────────┐  │
│  │   API    │──│ Application  │──│     Domain           │  │
│  │          │  │   Service    │  │   (Entities, Repos)  │  │
│  └────┬─────┘  └──────┬───────┘  └──────────┬───────────┘  │
│       │                │                      │              │
│       └────────────────┼──────────────────────┘              │
│                        │                                     │
│        ┌───────────────┼───────────────┐                    │
│        │               │               │                     │
│  ┌─────▼─────┐  ┌──────▼────────┐     │                    │
│  │    HTTP   │  │ Infrastructure │     │                    │
│  │   Client  │  │  (EF Core, DB) │     │                    │
│  └───────────┘  └────────────────┘     │                    │
└─────────────────────────────────────────────────────────────┘
```

## 🚀 Pré-requisitos

- .NET 8 SDK ou superior
- SQL Server 2022 (ou superior) ou SQL Server Express
- Node.js 20+ e npm (para desenvolvimento local do frontend)
- Docker e Docker Compose (opcional, para execução via containers)
- Git

## 📦 Estrutura do Projeto

```
gerenciar-propostas-seguro/
├── PropostaService/
│   ├── src/
│   │   ├── PropostaService.Domain/        # Entidades e interfaces do domínio
│   │   ├── PropostaService.Application/   # Lógica de aplicação (services)
│   │   ├── PropostaService.Infrastructure/# Implementações (EF Core, Repositories)
│   │   └── PropostaService.API/           # API REST (Controllers, Program.cs)
│   └── tests/
│       └── PropostaService.Tests/         # Testes unitários
├── ContratacaoService/
│   ├── src/
│   │   ├── ContratacaoService.Domain/
│   │   ├── ContratacaoService.Application/
│   │   ├── ContratacaoService.Infrastructure/
│   │   └── ContratacaoService.API/
│   └── tests/
│       └── ContratacaoService.Tests/
├── frontend/                    # Aplicação Angular
│   ├── src/
│   │   ├── app/
│   │   │   ├── components/
│   │   │   ├── services/
│   │   │   └── ...
│   │   └── ...
│   ├── Dockerfile
│   └── nginx.conf
├── docker-compose.yml
└── README.md
```

## 🛠️ Como Executar

### Opção 1: Execução Local (Sem Docker)

#### 1. Configurar SQL Server

Certifique-se de que o SQL Server está rodando e acessível. Ajuste a connection string nos arquivos `appsettings.json` de cada serviço se necessário.

#### 2. Executar PropostaService

```bash
cd PropostaService/src/PropostaService.API
dotnet restore
dotnet run
```

O serviço estará disponível em: `https://localhost:7001` ou `http://localhost:5001`

#### 3. Executar ContratacaoService

```bash
cd ContratacaoService/src/ContratacaoService.API
dotnet restore
dotnet run
```

O serviço estará disponível em: `https://localhost:7003` ou `http://localhost:5003`

**Importante**: Ajuste a URL do PropostaService no `appsettings.json` do ContratacaoService se as portas forem diferentes.

#### 4. Executar Frontend Angular (Local)

```bash
cd frontend
npm install
npm start
```

O frontend estará disponível em: `http://localhost:4200`

**Nota**: Certifique-se de que as URLs das APIs nos arquivos de ambiente (`frontend/src/environments/environment.ts`) correspondem às portas dos serviços em execução.

### Opção 2: Execução com Docker Compose (Recomendado)

```bash
docker-compose up -d
```

Isso irá:
- Criar um container do SQL Server
- Criar e executar o PropostaService na porta 7001 (HTTP) e 7002 (HTTPS)
- Criar e executar o ContratacaoService na porta 7003 (HTTP) e 7004 (HTTPS)
- Criar e executar o Frontend Angular na porta 4200

**Acesse o frontend em**: `http://localhost:4200`

Para ver os logs:
```bash
docker-compose logs -f
```

Para ver logs de um serviço específico:
```bash
docker-compose logs -f frontend
docker-compose logs -f proposta-service
docker-compose logs -f contratacao-service
```

Para parar os serviços:
```bash
docker-compose down
```

Para parar e remover volumes (apaga os dados do banco):
```bash
docker-compose down -v
```

## 🧪 Executar Testes

### PropostaService

```bash
cd PropostaService/tests/PropostaService.Tests
dotnet test
```

### ContratacaoService

```bash
cd ContratacaoService/tests/ContratacaoService.Tests
dotnet test
```

## 📡 Endpoints da API

### PropostaService

**Local**: `https://localhost:52424` ou `http://localhost:52425`  
**Docker**: `http://localhost:7001`

#### Criar Proposta
```http
POST /api/propostas
Content-Type: application/json

{
  "nomeSegurado": "João Silva",
  "documentoSegurado": "12345678900",
  "valorPremio": 1000.00
}
```

#### Listar Propostas
```http
GET /api/propostas
```

#### Obter Proposta por ID
```http
GET /api/propostas/{id}
```

#### Alterar Status da Proposta
```http
PUT /api/propostas/{id}/status
Content-Type: application/json

{
  "status": 2
}
```

**Status possíveis:**
- 1 = EmAnálise
- 2 = Aprovada
- 3 = Rejeitada

### ContratacaoService

**Local**: `https://localhost:52423` ou `http://localhost:52426`  
**Docker**: `http://localhost:7003`

#### Contratar Proposta
```http
POST /api/contratacoes
Content-Type: application/json

{
  "propostaId": "guid-da-proposta"
}
```

#### Listar Contratações
```http
GET /api/contratacoes
```

#### Obter Contratação por ID
```http
GET /api/contratacoes/{id}
```

#### Obter Contratação por Proposta ID
```http
GET /api/contratacoes/proposta/{propostaId}
```

## 📊 Swagger/OpenAPI

Ambos os serviços expõem documentação Swagger disponível em:

**Local:**
- PropostaService: `https://localhost:52424/swagger` ou `http://localhost:52425/swagger`
- ContratacaoService: `https://localhost:52423/swagger` ou `http://localhost:52426/swagger`

**Docker:**
- PropostaService: `http://localhost:7001/swagger`
- ContratacaoService: `http://localhost:7003/swagger`

## 🔧 Tecnologias Utilizadas

### Backend
- **.NET 8**: Framework principal
- **Entity Framework Core 8.0**: ORM para acesso a dados
- **SQL Server**: Banco de dados relacional
- **xUnit**: Framework de testes
- **Moq**: Biblioteca para mocking em testes
- **FluentAssertions**: Biblioteca para assertions mais legíveis
- **Docker**: Containerização
- **Swagger/OpenAPI**: Documentação da API

### Frontend
- **Angular 20**: Framework frontend
- **TypeScript 5.8**: Linguagem de programação
- **RxJS**: Biblioteca para programação reativa
- **Nginx**: Servidor web para produção (Docker)

## 🏗️ Padrões e Princípios Aplicados

### Arquitetura Hexagonal (Ports & Adapters)
- **Domain**: Entidades e interfaces de repositório (ports)
- **Application**: Lógica de negócio e serviços de aplicação
- **Infrastructure**: Implementações de repositórios e acesso a dados (adapters)
- **API**: Camada de apresentação (adapters)

### SOLID
- **Single Responsibility**: Cada classe tem uma única responsabilidade
- **Open/Closed**: Extensível através de interfaces
- **Liskov Substitution**: Implementações podem ser substituídas
- **Interface Segregation**: Interfaces específicas e coesas
- **Dependency Inversion**: Dependências invertidas através de interfaces

### DDD (Domain-Driven Design)
- Entidades de domínio ricas com comportamento
- Value Objects quando apropriado
- Repositories para abstração de persistência
- Services para lógica de aplicação

### Clean Code
- Nomes descritivos
- Funções pequenas e focadas
- Separação de responsabilidades
- Testabilidade

## 🗄️ Banco de Dados

O sistema utiliza Entity Framework Core com Code First e Migrations. As migrations são aplicadas automaticamente na primeira execução através do método `Migrate()`.

### Tabelas

#### PropostaServiceDb
- **Propostas**: Armazena as propostas de seguro

#### ContratacaoServiceDb
- **Contratacoes**: Armazena as contratações realizadas

### Migrations

As migrations estão localizadas em:
- `PropostaService/src/PropostaService.Infrastructure/Migrations/`
- `ContratacaoService/src/ContratacaoService.Infrastructure/Migrations/`

#### Criar uma nova migration

**PropostaService:**
```bash
cd PropostaService/src/PropostaService.Infrastructure
dotnet ef migrations add NomeDaMigration --startup-project ../PropostaService.API
```

**ContratacaoService:**
```bash
cd ContratacaoService/src/ContratacaoService.Infrastructure
dotnet ef migrations add NomeDaMigration --startup-project ../ContratacaoService.API
```

#### Instalar a ferramenta dotnet-ef (necessário apenas uma vez)

```bash
dotnet tool install --global dotnet-ef
```

#### Aplicar migrations manualmente

**PropostaService:**
```bash
cd PropostaService/src/PropostaService.API
dotnet ef database update --project ../PropostaService.Infrastructure
```

**ContratacaoService:**
```bash
cd ContratacaoService/src/ContratacaoService.API
dotnet ef database update --project ../ContratacaoService.Infrastructure
```

## 🔐 Segurança

⚠️ **Nota**: Este é um projeto de demonstração. Em produção, considere:
- Autenticação e autorização (JWT, OAuth)
- HTTPS obrigatório
- Validação de entrada mais robusta
- Rate limiting
- Logging e monitoramento
- Secrets management adequado

## 📝 Exemplo de Fluxo de Uso

1. **Criar uma proposta** no PropostaService
2. **Alterar status para "Aprovada"** (status = 2)
3. **Contratar a proposta** no ContratacaoService usando o ID da proposta

## 🤝 Contribuindo

Este é um projeto de demonstração. Sinta-se à vontade para explorar e aprender com a estrutura.

## 📄 Licença

Este projeto é fornecido como está, para fins educacionais e de demonstração.

