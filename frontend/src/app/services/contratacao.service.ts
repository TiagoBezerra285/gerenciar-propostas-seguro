import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface Contratacao {
  id: string;
  propostaId: string;
  dataContratacao: string;
}

export interface ContratarPropostaRequest {
  propostaId: string;
}

@Injectable({
  providedIn: 'root'
})
export class ContratacaoService {
  private apiUrl = environment.contratacaoApiUrl;

  constructor(private http: HttpClient) {}

  listar(): Observable<Contratacao[]> {
    return this.http.get<Contratacao[]>(this.apiUrl);
  }

  obterPorId(id: string): Observable<Contratacao> {
    return this.http.get<Contratacao>(`${this.apiUrl}/${id}`);
  }

  obterPorPropostaId(propostaId: string): Observable<Contratacao> {
    return this.http.get<Contratacao>(`${this.apiUrl}/proposta/${propostaId}`);
  }

  contratar(propostaId: string): Observable<Contratacao> {
    return this.http.post<Contratacao>(this.apiUrl, { propostaId });
  }

  deletar(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}

