import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PropostaService, Proposta, CriarPropostaRequest } from '../../services/proposta.service';

@Component({
  selector: 'app-propostas',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="card">
      <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 24px;">
        <h2>Propostas de Seguro</h2>
        <button class="btn btn-primary" (click)="abrirModalCriar()">Nova Proposta</button>
      </div>

      <div *ngIf="mensagem" [class]="'alert ' + (mensagemTipo === 'success' ? 'alert-success' : 'alert-error')">
        {{ mensagem }}
      </div>

      <div *ngIf="propostas.length === 0" class="empty-state">
        <h3>Nenhuma proposta encontrada</h3>
        <p>Clique em "Nova Proposta" para criar uma proposta de seguro.</p>
      </div>

      <table *ngIf="propostas.length > 0">
        <thead>
          <tr>
            <th>Nome do Segurado</th>
            <th>Documento</th>
            <th>Valor do Prêmio</th>
            <th>Status</th>
            <th>Data de Criação</th>
            <th>Ações</th>
          </tr>
        </thead>
        <tbody>
          <tr *ngFor="let proposta of propostas">
            <td>{{ proposta.nomeSegurado }}</td>
            <td>{{ proposta.documentoSegurado }}</td>
            <td>R$ {{ proposta.valorPremio.toFixed(2) }}</td>
            <td>
              <span [class]="'badge badge-' + getStatusClass(proposta.status)">
                {{ getStatusNome(proposta.status) }}
              </span>
            </td>
            <td>{{ formatarData(proposta.dataCriacao) }}</td>
            <td>
              <div class="actions">
                <button class="btn btn-secondary" (click)="abrirModalAlterarStatus(proposta)">
                  Alterar Status
                </button>
                <button class="btn btn-danger" (click)="deletar(proposta.id)">
                  Deletar
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Modal Criar Proposta -->
    <div class="modal" [class.show]="mostrarModalCriar">
      <div class="modal-content">
        <div class="modal-header">
          <h2>Nova Proposta</h2>
          <button class="close" (click)="fecharModalCriar()">&times;</button>
        </div>
        <form (ngSubmit)="criar()">
          <div class="form-group">
            <label>Nome do Segurado</label>
            <input type="text" [(ngModel)]="novaProposta.nomeSegurado" name="nomeSegurado" required>
          </div>
          <div class="form-group">
            <label>Documento</label>
            <input type="text" [(ngModel)]="novaProposta.documentoSegurado" name="documentoSegurado" required>
          </div>
          <div class="form-group">
            <label>Valor do Prêmio</label>
            <input type="number" step="0.01" [(ngModel)]="novaProposta.valorPremio" name="valorPremio" required>
          </div>
          <div class="modal-footer">
            <button type="button" class="btn btn-secondary" (click)="fecharModalCriar()">Cancelar</button>
            <button type="submit" class="btn btn-primary">Criar</button>
          </div>
        </form>
      </div>
    </div>

    <!-- Modal Alterar Status -->
    <div class="modal" [class.show]="mostrarModalStatus">
      <div class="modal-content">
        <div class="modal-header">
          <h2>Alterar Status</h2>
          <button class="close" (click)="fecharModalStatus()">&times;</button>
        </div>
        <form (ngSubmit)="alterarStatus()">
          <div class="form-group">
            <label>Status</label>
            <select [(ngModel)]="novoStatus" name="status" required>
              <option value=1>Em Análise</option>
              <option value=2>Aprovada</option>
              <option value=3>Rejeitada</option>
            </select>
          </div>
          <div class="modal-footer">
            <button type="button" class="btn btn-secondary" (click)="fecharModalStatus()">Cancelar</button>
            <button type="submit" class="btn btn-primary">Alterar</button>
          </div>
        </form>
      </div>
    </div>
  `,
  styles: []
})
export class PropostasComponent implements OnInit {
  propostas: Proposta[] = [];
  mostrarModalCriar = false;
  mostrarModalStatus = false;
  propostaSelecionada: Proposta | null = null;
  novoStatus = 1;
  mensagem = '';
  mensagemTipo: 'success' | 'error' = 'success';

  novaProposta: CriarPropostaRequest = {
    nomeSegurado: '',
    documentoSegurado: '',
    valorPremio: 0
  };

  constructor(private propostaService: PropostaService) {}

  ngOnInit(): void {
    this.carregarPropostas();
  }

  carregarPropostas(): void {
    this.propostaService.listar().subscribe({
      next: (data) => {
        this.propostas = data;
      },
      error: (error) => {
        this.mostrarMensagem('Erro ao carregar propostas: ' + error.message, 'error');
      }
    });
  }

  abrirModalCriar(): void {
    this.novaProposta = { nomeSegurado: '', documentoSegurado: '', valorPremio: 0 };
    this.mostrarModalCriar = true;
  }

  fecharModalCriar(): void {
    this.mostrarModalCriar = false;
  }

  criar(): void {
    this.propostaService.criar(this.novaProposta).subscribe({
      next: () => {
        this.mostrarMensagem('Proposta criada com sucesso!', 'success');
        this.fecharModalCriar();
        this.carregarPropostas();
      },
      error: (error) => {
        this.mostrarMensagem('Erro ao criar proposta: ' + error.error?.detail || error.message, 'error');
      }
    });
  }

  abrirModalAlterarStatus(proposta: Proposta): void {
    this.propostaSelecionada = proposta;
    this.novoStatus = proposta.status;
    this.mostrarModalStatus = true;
  }

  fecharModalStatus(): void {
    this.mostrarModalStatus = false;
    this.propostaSelecionada = null;
  }

  alterarStatus(): void {
    if (!this.propostaSelecionada) return;

    const statusNumerico = Number(this.novoStatus);
    this.propostaService.alterarStatus(this.propostaSelecionada.id, statusNumerico).subscribe({
      next: () => {
        this.mostrarMensagem('Status alterado com sucesso!', 'success');
        this.fecharModalStatus();
        this.carregarPropostas();
      },
      error: (error) => {
        this.mostrarMensagem('Erro ao alterar status: ' + error.error?.detail || error.message, 'error');
      }
    });
  }

  deletar(id: string): void {
    if (!confirm('Tem certeza que deseja deletar esta proposta?')) return;

    this.propostaService.deletar(id).subscribe({
      next: () => {
        this.mostrarMensagem('Proposta deletada com sucesso!', 'success');
        this.carregarPropostas();
      },
      error: (error) => {
        this.mostrarMensagem('Erro ao deletar proposta: ' + error.message, 'error');
      }
    });
  }

  getStatusNome(status: number): string {
    const statusMap: { [key: number]: string } = {
      1: 'Em Análise',
      2: 'Aprovada',
      3: 'Rejeitada'
    };
    return statusMap[status] || 'Desconhecido';
  }

  getStatusClass(status: number): string {
    const classMap: { [key: number]: string } = {
      1: 'em-analise',
      2: 'aprovada',
      3: 'rejeitada'
    };
    return classMap[status] || '';
  }

  formatarData(data: string): string {
    return new Date(data).toLocaleString('pt-BR');
  }

  mostrarMensagem(mensagem: string, tipo: 'success' | 'error'): void {
    this.mensagem = mensagem;
    this.mensagemTipo = tipo;
    setTimeout(() => {
      this.mensagem = '';
    }, 5000);
  }
}

