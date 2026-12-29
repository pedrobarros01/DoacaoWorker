# 🚀 Solidarity Connection (SC) — Doação Worker

Esse worker foi construído para compor o projeto **Solidarity Connection (SC)**, uma plataforma de doações para ONGs onde usuários cadastrados podem doar para campanhas ativas. Ele é responsável por consumir a etapa de contabilização da doação: recebe o evento de doação via mensageria, valida a campanha, registra a doação processada e atualiza o total arrecadado no banco de dados.

---

## 📌 Contexto do projeto (SC)

No fluxo do SC, quando um usuário cadastrado realiza uma doação para uma campanha, a API publica o evento `DoacaoRecebidaEvent` (definido no submódulo `Ong.Shared` e compartilhado entre os serviços) no RabbitMQ. O `DoacaoWorker` consome esse evento e executa o processamento de forma assíncrona:

1. **`DonateReceivedConsumer`** (`IConsumer<DoacaoRecebidaEvent>`) recebe a mensagem da fila configurada em `RabbitMQ__KeyQueueDonateReceived` e delega o processamento ao `IAddDonateUseCase`.
2. **`AddDonateUseCase.Execute`** orquestra a contabilização:
   - `CampaignDomainService.GetCampaignActive` busca a `Campanha` pelo `ExternalId` (`CampanhaId` do evento) e garante que `Status == Ativa`, caso contrário lança `BusinessException`;
   - `DonateDomainService.CreateDonate` instancia `DoacaoProcessada`, validando que `ValorDoacao > 0` e `IdUsuario != Guid.Empty`;
   - `Campanha.AddDonate` associa a doação e `Campanha.UpdateValorTotalArrecadado` acumula o valor em `ValorTotalArrecadado`;
   - `CampaignDomainService.UpdateCampaign` + `IUnitOfWork.Commit()` persistem a campanha e a doação em uma única transação via `SharedDbContext`.
3. **Persistência e logs**: o worker utiliza dois `DbContext` sobre o mesmo PostgreSQL — `SharedDbContext` (`Campanha`, `DoacaoProcessada`, com migrações aplicadas conforme `ApplyCampaignMigration`) e `WorkerDbContext` (`Log`, migração sempre aplicada na inicialização). O `DatabaseLogger` envia logs de erro para um `Channel<Log>` e o `LoggerWorker` (`BackgroundService`) os grava na tabela de logs.

> O contrato de evento fica no submódulo `src/submodule/Ong.Shared` (`https://github.com/pedrobarros01/Ong.Shared.git`), por isso o clone deve incluir `--recurse-submodules`.

## Imagem no docker
A imagem do projeto está disponível no Docker Hub como `drungas/doacao-worker` (utilizada em `k8s/deployment.yml`). Além disso, a pipeline de CI/CD (`.github/workflows/actions.yml`) realiza o build, tag e push da imagem para o repositório `doacao` no **AWS ECR** (a partir de tags `v*`) e faz o deploy no **EKS** (namespace `solidarity`). As variáveis de ambiente são mostradas na seção de `Como rodar o projeto via docker compose`.

---

## ⚙️ Tecnologias

* .NET 10
* Worker Service
* Entity Framework Core 10 + Npgsql
* PostgreSQL
* MassTransit 8.3.6 + RabbitMQ
* System.Threading.Channels (logging assíncrono em banco)
* xUnit, Moq, Bogus e EF Core InMemory (testes)
* GitHub Actions, Docker e Kubernetes (EKS)

---

## 📦 Pré-requisitos

Antes de começar, você precisa ter instalado:

* .NET SDK 10
* Banco de dados (PostgreSQL)
* RabbitMQ (com um virtual host configurado)
* Docker e kubectl (opcionais, para execução via compose ou Kubernetes)

---

## ▶️ Como rodar o projeto localmente

### 1. Clonar o repositório

```bash
git clone --recurse-submodules https://github.com/pedrobarros01/DoacaoWorker.git
cd DoacaoWorker
```

### 2. Configurar variáveis de ambiente

Crie e modifique o arquivo `src/Doacao.Worker/appsettings.json` para o template abaixo:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.Hosting.Lifetime": "Information"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=portaDoBanco;Database=seubanco;Username=seuusuario;Password=suasenha"
  },
  "ApplyCampaignMigration": true,
  "RabbitMQ": {
    "Host": "host",
    "VirtualHost": "vhost",
    "Username": "usuario",
    "Password": "senha",
    "KeyQueueDonateReceived": "donate-received"
  }
}
```

> `ApplyCampaignMigration: true` habilita a migração do `SharedDbContext` (tabelas de campanha e doação) na inicialização; as migrações do `WorkerDbContext` (tabela de logs) são sempre aplicadas.

### 3. Executar o worker

```bash
cd src/Doacao.Worker
dotnet run
```

> É necessário subir um serviço de RabbitMQ e Postgres para poder rodar o projeto. A fila `donate-received` deve receber eventos `DoacaoRecebidaEvent` publicados pela API do SC.

---
## ▶️ Como rodar o projeto via docker compose

### 1. Clonar o repositório

```bash
git clone --recurse-submodules https://github.com/pedrobarros01/DoacaoWorker.git
cd DoacaoWorker
```

### 2. Configurar variáveis de ambiente

Acesse o arquivo `docker-compose.yml` e modifique as seguintes variáveis de ambiente abaixo:
```
Chave do postgres:
POSTGRES_PASSWORD: senha

Chave do pgadmin:
PGADMIN_DEFAULT_EMAIL: "email@email.com"
PGADMIN_DEFAULT_PASSWORD: senha

Chave da imagem Rabbit:
RABBITMQ_DEFAULT_USER: usuario_rabbit
RABBITMQ_DEFAULT_PASS: senha_rabbit
RABBITMQ_DEFAULT_VHOST: vhost_rabbit

Chaves do worker:
ConnectionStrings__DefaultConnection: "Host=doacaoworker-postgres-1;Port=5432;Database=postgres;Username=postgres;Password=senha"
ApplyCampaignMigration: true
RabbitMQ__Host: doacaoworker-rabbitmq-1
RabbitMQ__VirtualHost: vhost_rabbit
RabbitMQ__Username: usuario_rabbit
RabbitMQ__Password: senha_rabbit
RabbitMQ__KeyQueueDonateReceived: "donate-received"
```

### 3. Executar o compose
#### 3.1 Subir os containers
```bash
docker compose up
```

#### 3.2 Descer os containers
```bash
docker compose down
```
---
## ▶️ Como rodar o projeto via kubernetes

### 1. Clonar o repositório

```bash
git clone --recurse-submodules https://github.com/pedrobarros01/DoacaoWorker.git
cd DoacaoWorker
```

### 2. Configurar variáveis de ambiente

Acesse o arquivo `k8s/configmap.yml` e modifique as variáveis de ambiente abaixo:
```
RabbitMQ__KeyQueueDonateReceived: "donate-received"
ApplyCampaignMigration: "true"
```

O deployment (`k8s/deployment.yml`) referencia o secret `doacao-worker-secret`, que não versiona credenciais e é criado no cluster (pela pipeline de CI ou manualmente) com as seguintes chaves:
```
ConnectionStrings__DefaultConnection: "Host=host;Port=5432;Database=seubanco;Username=seuusuario;Password=suasenha"
RabbitMQ__Host: host_rabbit
RabbitMQ__VirtualHost: vhost_rabbit
RabbitMQ__Username: usuario_rabbit
RabbitMQ__Password: senha_rabbit
```

Exemplo de criação manual do secret no namespace `doacao`:
```bash
kubectl create secret generic doacao-worker-secret -n doacao \
  --from-literal=ConnectionStrings__DefaultConnection="Host=host;Port=5432;Database=seubanco;Username=seuusuario;Password=suasenha" \
  --from-literal=RabbitMQ__Host="host_rabbit" \
  --from-literal=RabbitMQ__VirtualHost="vhost_rabbit" \
  --from-literal=RabbitMQ__Username="usuario_rabbit" \
  --from-literal=RabbitMQ__Password="senha_rabbit"
```

> É necessário subir um serviço de RabbitMQ e Postgres para poder rodar o projeto. Em produção, a pipeline cria o secret no namespace `solidarity` e atualiza a imagem do deployment para a versão publicada no ECR.

### 3. Executar o projeto
#### 3.1 Aplicar o kubernetes
```bash
kubectl apply -f ./k8s/
```

#### 3.2 Deletar o ConfigMap, Secret e Deployment
```bash
kubectl delete -f ./k8s/
kubectl delete secret doacao-worker-secret -n doacao
```

---

## 🗂️ Estrutura do projeto

```
/src
  ├── Doacao.Worker          # Host do Worker Service, DI, migrações e appsettings
  ├── Doacao.Application     # Casos de uso (AddDonateUseCase)
  ├── Doacao.Domain          # Entidades, domain services, interfaces e regras de negócio
  ├── Doacao.Infra           # DbContexts, repositórios, migrations, settings e consumer RabbitMQ
  ├── Doacao.Logger          # DatabaseLogger e LoggerWorker (persistência de logs)
  |── submodule/Ong.Shared   # Contrato de eventos compartilhado (DoacaoRecebidaEvent)
/tests
  ├── CommonTestUtilities    # Builders de entidades e contexto InMemory
  └── Doacao.Tests           # Testes de domínio, repositório, domain services e casos de uso
```

---

## 🧪 Testes

```bash
dotnet test
```

---

## 🤝 Contribuição

1. Crie uma branch:

```bash
git checkout -b feature/minha-feature
```

2. Commit:

```bash
git commit -m "feat: minha nova feature"
```

3. Push:

```bash
git push origin minha-feature
```

---


## 📞 Contato

O time responsável desse sistema:
- Igor Anthony - igor.anthony.iop@gmail.com
- Nathalia Greice - nponce410@gmail.com
- Otávio de Andrade - otavio_andrade@live.com
- Pedro Henrique Barros - pedrobarros0101@outlook.com
- Sérgio Henrique - ssergioh3@gmail.com
