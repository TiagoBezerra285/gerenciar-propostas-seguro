# Exemplos de Uso da API

Este documento contém exemplos práticos de como usar as APIs do sistema.

## Pré-requisitos

Certifique-se de que ambos os serviços estão rodando:
- PropostaService: `http://localhost:7001` ou `https://localhost:7001`
- ContratacaoService: `http://localhost:7003` ou `https://localhost:7003`

## Exemplo Completo: Criar e Contratar uma Proposta

### 1. Criar uma Proposta

```bash
curl -X POST "http://localhost:7001/api/propostas" \
  -H "Content-Type: application/json" \
  -d '{
    "nomeSegurado": "João Silva",
    "documentoSegurado": "12345678900",
    "valorPremio": 1500.00
  }'
```

**Resposta:**
```json
{
  "id": "a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5",
  "nomeSegurado": "João Silva",
  "documentoSegurado": "12345678900",
  "valorPremio": 1500.00,
  "status": 1,
  "dataCriacao": "2024-01-15T10:30:00Z",
  "dataAtualizacao": null
}
```

**Status possíveis:**
- `1` = EmAnálise
- `2` = Aprovada
- `3` = Rejeitada

### 2. Listar Todas as Propostas

```bash
curl -X GET "http://localhost:7001/api/propostas"
```

### 3. Obter Proposta por ID

```bash
curl -X GET "http://localhost:7001/api/propostas/a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5"
```

### 4. Alterar Status da Proposta para "Aprovada"

```bash
curl -X PUT "http://localhost:7001/api/propostas/a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5/status" \
  -H "Content-Type: application/json" \
  -d '{
    "status": 2
  }'
```

### 5. Contratar a Proposta Aprovada

```bash
curl -X POST "http://localhost:7003/api/contratacoes" \
  -H "Content-Type: application/json" \
  -d '{
    "propostaId": "a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5"
  }'
```

**Resposta:**
```json
{
  "id": "b2c3d4e5-f6a7-4b8c-9d0e-1f2a3b4c5d6",
  "propostaId": "a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5",
  "dataContratacao": "2024-01-15T11:00:00Z"
}
```

### 6. Listar Todas as Contratações

```bash
curl -X GET "http://localhost:7003/api/contratacoes"
```

### 7. Obter Contratação por Proposta ID

```bash
curl -X GET "http://localhost:7003/api/contratacoes/proposta/a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5"
```

## Exemplos com PowerShell (Windows)

### Criar Proposta

```powershell
$body = @{
    nomeSegurado = "Maria Santos"
    documentoSegurado = "98765432100"
    valorPremio = 2000.00
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:7001/api/propostas" -Method Post -Body $body -ContentType "application/json"
```

### Alterar Status

```powershell
$body = @{
    status = 2
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:7001/api/propostas/{id}/status" -Method Put -Body $body -ContentType "application/json"
```

### Contratar Proposta

```powershell
$body = @{
    propostaId = "a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:7003/api/contratacoes" -Method Post -Body $body -ContentType "application/json"
```

## Casos de Erro

### Tentar Contratar Proposta Não Aprovada

Se você tentar contratar uma proposta que ainda está "EmAnálise" (status 1) ou "Rejeitada" (status 3), receberá:

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "Apenas propostas aprovadas podem ser contratadas."
}
```

### Tentar Contratar Proposta Já Contratada

Se você tentar contratar uma proposta que já foi contratada, receberá:

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "Esta proposta já foi contratada."
}
```

### Proposta Não Encontrada

Se você tentar contratar uma proposta que não existe, receberá:

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404
}
```

## Usando Swagger UI

A forma mais fácil de testar as APIs é através do Swagger UI:

1. Abra seu navegador e acesse:
   - PropostaService: `https://localhost:7001/swagger` ou `http://localhost:5001/swagger`
   - ContratacaoService: `https://localhost:7003/swagger` ou `http://localhost:5003/swagger`

2. Use a interface do Swagger para testar os endpoints diretamente no navegador.

