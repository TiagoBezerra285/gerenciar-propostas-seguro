import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ContratacaoService, Contratacao } from '../../services/contratacao.service';
import { PropostaService, Proposta } from '../../services/proposta.service';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-contratacoes',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  template: `
    <div class="card">
      <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 24px;">
        <h2>Contratações</h2>
        <div style="display: flex; gap: 12px;">
          <a routerLink="/propostas" class="btn btn-secondary">Ver Propostas</a>
          <button class="btn btn-primary" (click)="abrirModalContratar()">Nova Contratação</button>
        </div>
      </div>

      <div *ngIf="mensagem" [class]="'alert ' + (mensagemTipo === 'success' ? 'alert-success' : 'alert-error')">
        {{ mensagem }}
      </div>

      <div *ngIf="contratacoes.length === 0" class="empty-state">
        <h3>Nenhuma contratação encontrada</h3>
        <p>Clique em "Nova Contratação" para contratar uma proposta aprovada.</p>
      </div>

      <table *ngIf="contratacoes.length > 0">
        <thead>
          <tr>
            <th>ID da Proposta</th>
            <th>Data de Contratação</th>
            <th>Ações</th>
          </tr>
        </thead>
        <tbody>
          <tr *ngFor="let contratacao of contratacoes">
            <td>{{ contratacao.propostaId }}</td>
            <td>{{ formatarData(contratacao.dataContratacao) }}</td>
            <td>
              <div class="actions">
                <button class="btn btn-danger" (click)="deletar(contratacao.id)">
                  Deletar
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Modal Contratar Proposta -->
    <div class="modal" [class.show]="mostrarModalContratar">
      <div class="modal-content">
        <div class="modal-header">
          <h2>Contratar Proposta</h2>
          <button class="close" (click)="fecharModalContratar()">&times;</button>
        </div>
        <form (ngSubmit)="contratar()">
          <div class="form-group">
            <label>Proposta Aprovada</label>
            <select [(ngModel)]="propostaId" name="propostaId" required>
              <option value="">Selecione uma proposta</option>
              <option *ngFor="let proposta of propostasAprovadas" [value]="proposta.id">
                {{ proposta.nomeSegurado }} - {{ proposta.documentoSegurado }} - R$ {{ proposta.valorPremio.toFixed(2) }}
              </option>
            </select>
            <small style="color: #6b7280; margin-top: 4px; display: block;">
              Apenas propostas com status "Aprovada" são exibidas.
            </small>
          </div>
          <div class="modal-footer">
            <button type="button" class="btn btn-secondary" (click)="fecharModalContratar()">Cancelar</button>
            <button type="submit" class="btn btn-primary">Contratar</button>
          </div>
        </form>
      </div>
    </div>
  `,
  styles: []
})
export class ContratacoesComponent implements OnInit {
  contratacoes: Contratacao[] = [];
  propostasAprovadas: Proposta[] = [];
  mostrarModalContratar = false;
  propostaId = '';
  mensagem = '';
  mensagemTipo: 'success' | 'error' = 'success';

  constructor(
    private contratacaoService: ContratacaoService,
    private propostaService: PropostaService
  ) {}

  ngOnInit(): void {
    this.carregarContratacoes();
    this.carregarPropostasAprovadas();
  }

  carregarContratacoes(): void {
    this.contratacaoService.listar().subscribe({
      next: (data) => {
        this.contratacoes = data;
      },
      error: (error) => {
        this.mostrarMensagem('Erro ao carregar contratações: ' + error.message, 'error');
      }
    });
  }

  carregarPropostasAprovadas(): void {
    this.propostaService.listar().subscribe({
      next: (propostas) => {
        // Filtrar apenas propostas com status Aprovada (status = 2)
        this.propostasAprovadas = propostas.filter(p => p.status === 2);
      },
      error: (error) => {
        console.error('Erro ao carregar propostas aprovadas:', error);
      }
    });
  }

  abrirModalContratar(): void {
    this.propostaId = '';
    this.carregarPropostasAprovadas(); // Recarregar para ter as mais atualizadas
    this.mostrarModalContratar = true;
  }

  fecharModalContratar(): void {
    this.mostrarModalContratar = false;
  }

  contratar(): void {
    if (!this.propostaId.trim()) {
      this.mostrarMensagem('Por favor, informe o ID da proposta', 'error');
      return;
    }

    this.contratacaoService.contratar(this.propostaId).subscribe({
      next: () => {
        this.mostrarMensagem('Proposta contratada com sucesso!', 'success');
        this.fecharModalContratar();
        this.carregarContratacoes();
      },
      error: (error) => {
        const mensagemErro = error.error?.detail || error.error?.message || error.message || 'Erro desconhecido';
        this.mostrarMensagem('Erro ao contratar proposta: ' + mensagemErro, 'error');
      }
    });
  }

  deletar(id: string): void {
    if (!confirm('Tem certeza que deseja deletar esta contratação?')) return;

    this.contratacaoService.deletar(id).subscribe({
      next: () => {
        this.mostrarMensagem('Contratação deletada com sucesso!', 'success');
        this.carregarContratacoes();
      },
      error: (error) => {
        this.mostrarMensagem('Erro ao deletar contratação: ' + error.message, 'error');
      }
    });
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

