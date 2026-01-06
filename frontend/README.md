# Frontend - Gerenciar Propostas de Seguro

Aplicação Angular 20 para gerenciar propostas de seguro e contratações.

## 🚀 Pré-requisitos

- Node.js 18+ e npm
- Angular CLI 20
- APIs rodando (PropostaService e ContratacaoService)

## 📦 Instalação

```bash
cd frontend
npm install
```

## 🏃 Executar

```bash
npm start
```

A aplicação estará disponível em: `http://localhost:4200`

## 🔧 Configuração das APIs

As URLs das APIs estão configuradas em:
- `src/app/services/proposta.service.ts` - PropostaService (porta 52424)
- `src/app/services/contratacao.service.ts` - ContratacaoService (porta 52423)

Se suas APIs estiverem em portas diferentes, ajuste as URLs nos arquivos de serviço.

## 📱 Funcionalidades

### Propostas
- ✅ Listar todas as propostas
- ✅ Criar nova proposta
- ✅ Alterar status da proposta
- ✅ Deletar proposta
- ✅ Visualizar detalhes

### Contratações
- ✅ Listar todas as contratações
- ✅ Contratar uma proposta aprovada
- ✅ Deletar contratação
- ✅ Visualizar detalhes

## 🎨 Interface

A interface foi desenvolvida com:
- Design moderno e responsivo
- Cores e gradientes atraentes
- Modais para criação e edição
- Mensagens de feedback
- Tabelas organizadas
- Badges para status

## 🔐 Nota sobre HTTPS

Se você estiver usando HTTPS nas APIs e encontrar erros de CORS ou certificado, pode ser necessário:
1. Configurar proxy no Angular
2. Ou aceitar certificados auto-assinados no navegador

