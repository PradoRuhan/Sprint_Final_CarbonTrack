import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { forkJoin } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface ProjetoPorStatus {
  status: string | number;
  total: number;
}

export interface PropriedadePorEstado {
  estado: string;
  total: number;
  areaConservacao: number;
}

export interface CadastroPorMes {
  ano: number;
  mes: number;
  total: number;
}

export interface DashboardAdmin {
  totalProdutores: number;
  totalPropriedades: number;
  areaTotal: number;
  areaConservacao: number;
  totalProjetos: number;
  projetosEmAnalise: number;
  projetosAptos: number;
  projetosComPendencias: number;
  totalSimulacoes: number;
  potencialAnualEstimado: number;
  projetosPorStatus: ProjetoPorStatus[];
  propriedadesPorEstado: PropriedadePorEstado[];
  cadastrosPorMes: CadastroPorMes[];
}

export interface UsuarioAdmin {
  id: number;
  nome: string;
  email: string;
  perfil: number | string;
  ativo: boolean;
  criadoEm: string;
  totalPropriedades: number;
}

export interface ProjetoAdmin {
  id: number;
  nome: string;
  descricao: string;
  categoria: string;
  status: number;
  criadoEm: string;
  atualizadoEm: string | null;
  propriedade: string;
  produtor: string;
  municipio: string;
  estado: string;
  areaConservacao: number;
}

export interface AlteracaoStatus {
  status: number;
  observacao: string;
}

export interface RespostaAlteracaoStatus {
  mensagem: string;
  id: number;
  status: string;
  atualizadoEm: string;
}

@Injectable({
  providedIn: 'root'
})
export class PainelAdminService {

  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  getDashboard() {
    return this.http.get<DashboardAdmin>(
      `${this.apiUrl}/dashboard/admin`
    );
  }

  getUsuarios() {
    return this.http.get<UsuarioAdmin[]>(
      `${this.apiUrl}/admin/usuarios`
    );
  }

  getProjetos() {
    return this.http.get<ProjetoAdmin[]>(
      `${this.apiUrl}/admin/projetos`
    );
  }

  alterarStatus(
    id: number,
    dados: AlteracaoStatus
  ) {
    return this.http.patch<RespostaAlteracaoStatus>(
      `${this.apiUrl}/admin/projetos/${id}/status`,
      dados
    );
  }

  carregarPainel() {
    return forkJoin({
      dashboard: this.getDashboard(),
      usuarios: this.getUsuarios(),
      projetos: this.getProjetos()
    });
  }
}
