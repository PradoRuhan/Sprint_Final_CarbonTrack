import { Component, OnInit, DestroyRef, computed, inject, signal} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize } from 'rxjs';

import { AuthService } from '../../core/services/auth.service';

import { PainelAdminService, DashboardAdmin, UsuarioAdmin, ProjetoAdmin } from '../../core/services/painel-admin.service';

interface OpcaoStatus {
  valor: number;
  label: string;
}

type MenuAdmin = 'executive' | 'projects' | 'users';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard implements OnInit {

  private readonly authService = inject(AuthService);
  private readonly painelService = inject(PainelAdminService);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  readonly currentUser = this.authService.currentUser;

  readonly dashboard = signal<DashboardAdmin | null>(null);
  readonly usuarios = signal<UsuarioAdmin[]>([]);
  readonly projetos = signal<ProjetoAdmin[]>([]);

  readonly carregando = signal(false);
  readonly salvando = signal(false);

  readonly errorMessage = signal('');
  readonly successMessage = signal('');

  readonly buscaProjeto = signal('');
  readonly buscaUsuario = signal('');
  readonly filtroStatus = signal(0);

  readonly projetoSelecionado =
    signal<ProjetoAdmin | null>(null);

  readonly novoStatus = signal<number | null>(null);
  readonly observacao = signal('');

  activeMenu: MenuAdmin = 'executive';
  sidebarOpen = false;

  readonly statusLista: OpcaoStatus[] = [
    { valor: 1, label: 'Rascunho' },
    { valor: 2, label: 'Enviado' },
    { valor: 3, label: 'Em análise' },
    { valor: 4, label: 'Pendências' },
    { valor: 5, label: 'Apto' },
    { valor: 6, label: 'Não aprovado' },
    { valor: 7, label: 'Arquivado' }
  ];

  readonly projetosFiltrados = computed(() => {
    const busca = this.buscaProjeto()
      .trim()
      .toLowerCase();

    const status = this.filtroStatus();

    return this.projetos().filter(projeto => {

      const texto = [
        projeto.nome,
        projeto.produtor,
        projeto.propriedade,
        projeto.municipio,
        projeto.estado,
        projeto.categoria
      ].join(' ').toLowerCase();

      return texto.includes(busca) &&
        (status === 0 || projeto.status === status);
    });
  });

  readonly usuariosFiltrados = computed(() => {
    const busca = this.buscaUsuario()
      .trim()
      .toLowerCase();

    return this.usuarios().filter(usuario =>
      `${usuario.nome} ${usuario.email}`
        .toLowerCase()
        .includes(busca)
    );
  });

  readonly maiorTotalMensal = computed(() =>
    Math.max(
      1,
      ...(this.dashboard()?.cadastrosPorMes ?? [])
        .map(item => item.total)
    )
  );

  readonly projetosPendentesDeAnalise = computed(() =>
    this.projetos().filter(
      projeto => projeto.status === 2 ||
                 projeto.status === 3
    ).length
  );

  ngOnInit(): void {
    this.carregarDados();
  }

  carregarDados(): void {

    if (this.carregando()) {
      return;
    }

    this.carregando.set(true);
    this.errorMessage.set('');

    this.painelService.carregarPainel()
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.carregando.set(false))
      )
      .subscribe({

        next: resposta => {
          this.dashboard.set(resposta.dashboard);
          this.usuarios.set(resposta.usuarios);
          this.projetos.set(resposta.projetos);
        },

        error: erro => {
          this.successMessage.set('');
          this.errorMessage.set(
            this.obterMensagemErro(erro)
          );
        }
      });
  }

  setMenu(menu: MenuAdmin): void {
    this.activeMenu = menu;
    this.sidebarOpen = false;
    this.errorMessage.set('');
    this.successMessage.set('');
  }

  toggleSidebar(): void {
    this.sidebarOpen = !this.sidebarOpen;
  }

  statusNumero(status: string | number): number {

    if (typeof status === 'number') {
      return status;
    }

    const normalizado = String(status)
      .normalize('NFD')
      .replace(/[\u0300-\u036f]/g, '')
      .replace(/[\s_-]/g, '')
      .toLowerCase();

    const mapa: Record<string, number> = {
      rascunho: 1,
      enviado: 2,
      emanalise: 3,
      pendencias: 4,
      apto: 5,
      naoaprovado: 6,
      arquivado: 7
    };

    return mapa[normalizado] ??
      (Number(normalizado) || 0);
  }

  statusLabel(status: string | number): string {

    const numero = this.statusNumero(status);

    return this.statusLista.find(
      item => item.valor === numero
    )?.label ?? String(status);
  }

  statusClasse(status: string | number): string {

    switch (this.statusNumero(status)) {
      case 1: return 'status-neutral';
      case 2: return 'status-info';
      case 3: return 'status-info';
      case 4: return 'status-warning';
      case 5: return 'status-success';
      case 6: return 'status-danger';
      case 7: return 'status-neutral';
      default: return 'status-neutral';
    }
  }

  perfilLabel(perfil: number | string): string {

    const valor = String(perfil).toLowerCase();

    if (valor === '2' || valor === 'administrador') {
      return 'Administrador';
    }

    if (valor === '1' || valor === 'produtor') {
      return 'Produtor';
    }

    return String(perfil);
  }

  transicoesPermitidas(status: number): OpcaoStatus[] {

    const transicoes: Record<number, number[]> = {
      2: [3],
      3: [4, 5, 6],
      5: [7],
      6: [7]
    };

    const permitidos = transicoes[status] ?? [];

    return this.statusLista.filter(
      opcao => permitidos.includes(opcao.valor)
    );
  }

  abrirAnalise(projeto: ProjetoAdmin): void {

    this.errorMessage.set('');
    this.successMessage.set('');

    this.projetoSelecionado.set(projeto);
    this.novoStatus.set(null);
    this.observacao.set('');
  }

  fecharAnalise(): void {

    if (this.salvando()) {
      return;
    }

    this.projetoSelecionado.set(null);
    this.novoStatus.set(null);
    this.observacao.set('');
  }

  salvarStatus(): void {

    if (this.salvando()) {
      return;
    }

    const projeto = this.projetoSelecionado();
    const status = this.novoStatus();
    const observacao = this.observacao().trim();

    if (!projeto || status === null) {
      this.errorMessage.set(
        'Selecione o novo status do projeto.'
      );
      return;
    }

    const permitido = this
      .transicoesPermitidas(projeto.status)
      .some(opcao => opcao.valor === status);

    if (!permitido) {
      this.errorMessage.set(
        'Esta alteração de status não é permitida.'
      );
      return;
    }

    if ((status === 4 || status === 6) && !observacao) {
      this.errorMessage.set(
        'Informe uma justificativa para esta avaliação.'
      );
      return;
    }

    this.salvando.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    this.painelService.alterarStatus(
      projeto.id,
      { status, observacao }
    )
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.salvando.set(false))
      )
      .subscribe({

        next: resposta => {

          this.successMessage.set(
            resposta.mensagem ||
            'Status atualizado com sucesso.'
          );

          this.projetoSelecionado.set(null);
          this.novoStatus.set(null);
          this.observacao.set('');

          this.carregarDados();
        },

        error: erro => {
          this.errorMessage.set(
            this.obterMensagemErro(erro)
          );
        }
      });
  }

  nomeMes(mes: number): string {

    const meses = [
      'Jan', 'Fev', 'Mar', 'Abr',
      'Mai', 'Jun', 'Jul', 'Ago',
      'Set', 'Out', 'Nov', 'Dez'
    ];

    return meses[mes - 1] ?? String(mes);
  }

  percentualStatus(total: number): number {

    const quantidade = this.dashboard()?.totalProjetos ?? 0;

    if (quantidade === 0) {
      return 0;
    }

    return Math.min(100, total / quantidade * 100);
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  private obterMensagemErro(erro: any): string {

    if (erro.status === 0) {
      return 'Não foi possível conectar à API. Verifique se o ASP.NET está executando.';
    }

    if (erro.status === 401) {
      return 'Sua sessão expirou. Faça login novamente.';
    }

    if (erro.status === 403) {
      return 'Você não possui permissão administrativa.';
    }

    if (erro.error?.errors) {

      const mensagens = Object
        .values(erro.error.errors)
        .flat()
        .join(' ');

      if (mensagens) {
        return mensagens;
      }
    }

    return erro.error?.mensagem ||
      erro.error?.message ||
      erro.error?.title ||
      'Não foi possível concluir a operação.';
  }
}
