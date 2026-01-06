# Comandos para Criar e Aplicar Migrations

## Pré-requisito
Certifique-se de que a ferramenta `dotnet-ef` está instalada:
```powershell
dotnet tool install --global dotnet-ef
```

## Criar Migration do Zero

### PropostaService

```powershell
cd PropostaService\src\PropostaService.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ..\PropostaService.API
```

### ContratacaoService

```powershell
cd ContratacaoService\src\ContratacaoService.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ..\ContratacaoService.API
```

## Aplicar Migrations

### PropostaService

```powershell
cd PropostaService\src\PropostaService.API
dotnet ef database update --project ..\PropostaService.Infrastructure
```

### ContratacaoService

```powershell
cd ContratacaoService\src\ContratacaoService.API
dotnet ef database update --project ..\ContratacaoService.Infrastructure
```

## Remover Migration (se necessário)

```powershell
dotnet ef migrations remove --startup-project ..\PropostaService.API
```

## Verificar Migrations Pendentes

```powershell
dotnet ef migrations list --startup-project ..\PropostaService.API
```

