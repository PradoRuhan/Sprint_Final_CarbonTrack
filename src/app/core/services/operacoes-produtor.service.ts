
import { Injectable, inject } from '@angular/core';

import { HttpClient } from '@angular/common/http';

import { environment }
  from '../../../environments/environment';

// DADOS PARA CRIAR PROJETO

export interface ProjetoPayload {
  propriedadeId: number;
  nome: string;
  descricao: string;
  categoria: string;
}

// DADOS PARA CALCULAR SIMULAÇÃO

export interface CalculoPayload {
  areaConsiderada: number;
  fatorCaptura: number;
  periodoAnos: number;
}

// DADOS PARA SALVAR SIMULAÇÃO

export interface SimulacaoPayload extends CalculoPayload {
  propriedadeId: number;
}

// RESULTADO DA SIMULAÇÃO

export interface ResultadoSimulacao {
  areaConsiderada: number;
  fatorCaptura: number;
  periodoAnos: number;
  carbonoAnual: number;
  carbonoEstimado: number;
  unidade: string;
  metodologia: string;
  aviso: string;
}

@Injectable({
  providedIn: 'root'
})
export class OperacoesProdutorService {

  private http = inject(HttpClient);

  private apiUrl = environment.apiUrl;

  // CADASTRAR PROJETO

  criarProjeto(projeto: ProjetoPayload) {

    return this.http.post(
      `${this.apiUrl}/projetos`,
      projeto
    );

  }

  // CALCULAR POTENCIAL DE CARBONO

  calcularSimulacao(dados: CalculoPayload) {

    return this.http.post<ResultadoSimulacao>(
      `${this.apiUrl}/simulacoes/calcular`,
      dados
    );

  }

  // SALVAR SIMULAÇÃO NO MYSQL

  salvarSimulacao(dados: SimulacaoPayload) {

    return this.http.post(
      `${this.apiUrl}/simulacoes`,
      dados
    );

  }
}
