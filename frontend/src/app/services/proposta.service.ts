import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface Proposta {
  id: string;
  nomeSegurado: string;
  documentoSegurado: string;
  valorPremio: number;
  status: number;
  dataCriacao: string;
  dataAtualizacao?: string;
}

export interface CriarPropostaRequest {
  nomeSegurado: string;
  documentoSegurado: string;
  valorPremio: number;
}

export interface AlterarStatusRequest {
  status: number;
}

@Injectable({
  providedIn: 'root'
})
export class PropostaService {
  private apiUrl = environment.propostaApiUrl;

  constructor(private http: HttpClient) {}

  listar(): Observable<Proposta[]> {
    return this.http.get<Proposta[]>(this.apiUrl);
  }

  obterPorId(id: string): Observable<Proposta> {
    return this.http.get<Proposta>(`${this.apiUrl}/${id}`);
  }

  criar(proposta: CriarPropostaRequest): Observable<Proposta> {
    return this.http.post<Proposta>(this.apiUrl, proposta);
  }

  alterarStatus(id: string, status: number): Observable<Proposta> {
    return this.http.put<Proposta>(`${this.apiUrl}/${id}/status`, { status });
  }

  deletar(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}

