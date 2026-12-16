import { GestaoProdutor } from '../gestao-produtor/gestao-produtor';

import { Component, computed, inject, OnInit, signal } from '@angular/core';

import { CommonModule } from '@angular/common';

import { Router, RouterLink } from '@angular/router';

import { AuthService } from '../../core/services/auth.service';

import {
  PainelProdutorService,
  DashboardProdutor,
  PropriedadePainel,
  ProjetoPainel,
  SimulacaoPainel,
  HistoricoPainel
} from '../../core/services/painel-produtor.service';

@Component({
  selector: 'app-producer-dashboard',
  imports: [CommonModule, RouterLink, GestaoProdutor],
  templateUrl: './producer-dashboard.html',
  styleUrl: './producer-dashboard.css',
})
export class ProducerDashboard implements OnInit {

  private authService = inject(AuthService);

  private painelService =
    inject(PainelProdutorService);

  private router = inject(Router);

  currentUser = this.authService.currentUser;

  activeMenu = 'overview';

  sidebarOpen = signal(false);

  loading = signal(true);

  errorMessage = signal<string | null>(null);

  successMessage = signal<string | null>(null);

  dashboard = signal<DashboardProdutor | null>(null);

  propriedades = signal<PropriedadePainel[]>([]);

  projetos = signal<ProjetoPainel[]>([]);

  simulacoes = signal<SimulacaoPainel[]>([]);

  historico = signal<HistoricoPainel[]>([]);

  projetoSelecionado =
    signal<ProjetoPainel | null>(null);

  propriedadeId = signal<number | null>(null);

  historicoLoading = signal(false);

  historicoErro = signal<string | null>(null);

  enviandoProjeto = signal<number | null>(null);

  propertyImageUrl = 'image/Casa_fazenda.jpg';

  onOperacaoConcluida(mensagem: string): void {

  this.successMessage.set(mensagem);

  this.fecharHistorico();

  this.carregarDados();

  }
  propriedadeSelecionada = computed(() => {

    return this.propriedades().find(
      p => p.id === this.propriedadeId()
    ) ?? null;

  });

  ngOnInit(): void {

    this.carregarDados();

  }

  // CARREGAR DADOS REAIS

  carregarDados(): void {

    this.loading.set(true);

    this.errorMessage.set(null);

    this.painelService
      .carregarPainel()
      .subscribe({

        next: dados => {

          this.dashboard.set(dados.dashboard);

          this.propriedades.set(dados.propriedades);

          this.projetos.set(dados.projetos);

          this.simulacoes.set(dados.simulacoes);

          const selecionada = dados.propriedades.find(
            p => p.id === this.propriedadeId()
          );

          this.propriedadeId.set(
            selecionada?.id ??
            dados.propriedades[0]?.id ??
            null
          );

          this.loading.set(false);
        },

        error: err => {

          this.loading.set(false);

          this.errorMessage.set(
            err.error?.mensagem ||
            'Não foi possível carregar os dados do painel.'
          );

        }
      });
  }

  // SELECIONAR PROPRIEDADE

  selecionarPropriedade(event: Event): void {

    const select = event.target as HTMLSelectElement;

    this.propriedadeId.set(Number(select.value));

  }

  // CONSULTAR HISTÓRICO

  abrirHistorico(projeto: ProjetoPainel): void {

    this.projetoSelecionado.set(projeto);

    this.historico.set([]);

    this.historicoErro.set(null);

    this.historicoLoading.set(true);

    this.painelService
      .getHistorico(projeto.id)
      .subscribe({

        next: dados => {

          if (this.projetoSelecionado()?.id !== projeto.id) {
            return;
          }

          this.historico.set(dados);

          this.historicoLoading.set(false);

        },

        error: () => {

          if (this.projetoSelecionado()?.id !== projeto.id) {
            return;
          }

          this.historicoLoading.set(false);

          this.historicoErro.set(
            'Não foi possível consultar o histórico.'
          );

        }
      });
  }

  fecharHistorico(): void {

    this.projetoSelecionado.set(null);

    this.historico.set([]);

    this.historicoErro.set(null);

    this.historicoLoading.set(false);

  }

  // ENVIAR PROJETO PARA ANÁLISE

  enviarProjeto(projeto: ProjetoPainel): void {

    if (this.enviandoProjeto() !== null) {
      return;
    }

    if (!confirm('Enviar este projeto para análise?')) {
      return;
    }

    this.errorMessage.set(null);

    this.successMessage.set(null);

    this.enviandoProjeto.set(projeto.id);

    this.painelService
      .enviarProjeto(projeto.id)
      .subscribe({

        next: () => {

          this.enviandoProjeto.set(null);

          this.successMessage.set(
            'Projeto enviado para análise com sucesso.'
          );

          this.fecharHistorico();

          this.carregarDados();

        },

        error: err => {

          this.enviandoProjeto.set(null);

          this.errorMessage.set(
            err.error?.mensagem ||
            'Não foi possível enviar o projeto.'
          );

        }
      });
  }

  // STATUS DOS PROJETOS

  statusLabel(status: number): string {

    const labels: Record<number, string> = {
      1: 'Rascunho',
      2: 'Enviado',
      3: 'Em análise',
      4: 'Pendências',
      5: 'Apto',
      6: 'Não aprovado',
      7: 'Arquivado'
    };

    return labels[status] ?? 'Desconhecido';

  }

  statusBadgeClass(status: number): string {

    switch (status) {

      case 2:
      case 3:
        return 'badge-info';

      case 4:
        return 'badge-warning';

      case 5:
        return 'badge-success';

      case 6:
        return 'badge-danger';

      default:
        return 'badge-warning';

    }
  }

  // MENU LATERAL

  toggleSidebar(): void {

    this.sidebarOpen.update(v => !v);

  }

  setMenu(menu: string): void {

    this.activeMenu = menu;

    this.sidebarOpen.set(false);

  }

  // ENCERRAR SESSÃO

  logout(): void {

    this.authService.logout();

    this.router.navigate(['/login']);

  }
}
