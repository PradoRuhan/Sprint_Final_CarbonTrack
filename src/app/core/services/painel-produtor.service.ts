
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { forkJoin } from 'rxjs';

import { environment }
  from '../../../environments/environment';

// INDICADORES DO DASHBOARD

export interface DashboardProdutor {
  totalPropriedades: number;
  areaTotal: number;
  areaConservacao: number;
  totalProjetos: number;
  projetosEmAnalise: number;
  projetosAptos: number;
  projetosComPendencias: number;
  totalSimulacoes: number;
  potencialAnualEstimado: number;
}

// PROPRIEDADES

export interface PropriedadePainel {
  id: number;
  nome: string;
  municipio: string;
  estado: string;
  areaTotal: number;
  areaConservacao: number;
  tipoPropriedade: string | null;
  tipoVegetacao: string | null;
  ativo: boolean;
  criadoEm: string;
}

// PROJETOS AMBIENTAIS

export interface ProjetoPainel {
  id: number;
  propriedadeId: number;
  propriedade: string;
  nome: string;
  descricao: string | null;
  categoria: string;
  status: number;
  criadoEm: string;
  atualizadoEm: string | null;
}

// SIMULAÇÕES

export interface SimulacaoPainel {
  id: number;
  propriedadeId: number;
  propriedade: string;
  areaConsiderada: number;
  fatorCaptura: number;
  periodoAnos: number;
  carbonoEstimado: number;
  metodologia: string;
  criadoEm: string;
}

// HISTÓRICO DOS PROJETOS

export interface HistoricoPainel {
  id: number;
  statusAnterior: number;
  statusNovo: number;
  observacao: string | null;
  responsavel: string;
  criadoEm: string;
}

@Injectable({
  providedIn: 'root'
})
export class PainelProdutorService {

  private http = inject(HttpClient);

  private apiUrl = environment.apiUrl;

  getDashboard() {
    return this.http.get<DashboardProdutor>(
      `${this.apiUrl}/dashboard/produtor`
    );
  }

  getPropriedades() {
    return this.http.get<PropriedadePainel[]>(
      `${this.apiUrl}/propriedades`
    );
  }

  getProjetos() {
    return this.http.get<ProjetoPainel[]>(
      `${this.apiUrl}/projetos`
    );
  }

  getSimulacoes() {
    return this.http.get<SimulacaoPainel[]>(
      `${this.apiUrl}/simulacoes`
    );
  }

  getHistorico(projetoId: number) {
    return this.http.get<HistoricoPainel[]>(
      `${this.apiUrl}/projetos/${projetoId}/historico`
    );
  }

  enviarProjeto(projetoId: number) {
    return this.http.post(
      `${this.apiUrl}/projetos/${projetoId}/enviar`,
      {}
    );
  }

  // CARREGAR OS DADOS DO PAINEL

  carregarPainel() {

    return forkJoin({

      dashboard: this.getDashboard(),

      propriedades: this.getPropriedades(),

      projetos: this.getProjetos(),

      simulacoes: this.getSimulacoes()

    });
  }
}
