
import {
  Component,
  inject,
  input,
  output,
  signal,
  DestroyRef
} from '@angular/core';

import { CommonModule } from '@angular/common';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { HttpErrorResponse } from '@angular/common/http';

import { Observable, finalize } from 'rxjs';

import { takeUntilDestroyed }
  from '@angular/core/rxjs-interop';

import { RouterLink } from '@angular/router';

import { PropriedadeService }
  from '../../core/services/propriedade.service';

import {
  PropriedadePainel
} from '../../core/services/painel-produtor.service';

import {
  OperacoesProdutorService,
  ResultadoSimulacao,
  SimulacaoPayload
} from '../../core/services/operacoes-produtor.service';

@Component({
  selector: 'app-gestao-produtor',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink
  ],
  templateUrl: './gestao-produtor.html'
})
export class GestaoProdutor {

  private fb = inject(FormBuilder);

  private operacoes = inject(OperacoesProdutorService);

  private propriedadeService =
    inject(PropriedadeService);

  private destroyRef = inject(DestroyRef);

  // DADOS RECEBIDOS DO DASHBOARD

  modo = input.required<
    'property' | 'projects' | 'simulations'
  >();

  propriedades = input.required<PropriedadePainel[]>();

  // EVENTO PARA ATUALIZAR O DASHBOARD

  atualizado = output<string>();

  loading = signal(false);

  errorMessage = signal<string | null>(null);

  resultado = signal<ResultadoSimulacao | null>(null);

  propriedadeEdicaoId = signal<number | null>(null);

  estados = [
    'AC', 'AL', 'AP', 'AM', 'BA', 'CE', 'DF',
    'ES', 'GO', 'MA', 'MT', 'MS', 'MG', 'PA',
    'PB', 'PR', 'PE', 'PI', 'RJ', 'RN', 'RS',
    'RO', 'RR', 'SC', 'SP', 'SE', 'TO'
  ];

  categorias = [
    'Conservação Ambiental',
    'Reflorestamento',
    'Restauração Florestal',
    'Sistemas Agroflorestais',
    'Outra'
  ];

  // =====================================
  // FORMULÁRIO DE PROPRIEDADE
  // =====================================

  propriedadeForm = this.fb.nonNullable.group({

    nome: [
      '',
      [
        Validators.required,
        Validators.minLength(3),
        Validators.maxLength(150)
      ]
    ],

    municipio: [
      '',
      [
        Validators.required,
        Validators.maxLength(100)
      ]
    ],

    estado: ['', Validators.required],

    areaTotal: [
      0,
      [
        Validators.required,
        Validators.min(0.01),
        Validators.max(9999999999.99)
      ]
    ],

    areaConservacao: [
      0,
      [
        Validators.required,
        Validators.min(0),
        Validators.max(9999999999.99)
      ]
    ],

    tipoPropriedade: [
      '',
      Validators.maxLength(100)
    ],

    tipoVegetacao: [
      '',
      Validators.maxLength(100)
    ]

  });

  // =====================================
  // FORMULÁRIO DE PROJETO
  // =====================================

  projetoForm = this.fb.nonNullable.group({

    propriedadeId: [
      0,
      [
        Validators.required,
        Validators.min(1)
      ]
    ],

    nome: [
      '',
      [
        Validators.required,
        Validators.minLength(3),
        Validators.maxLength(150)
      ]
    ],

    descricao: [
      '',
      Validators.maxLength(2000)
    ],

    categoria: [
      '',
      Validators.required
    ]

  });

  // =====================================
  // FORMULÁRIO DO SIMULADOR
  // =====================================

  simulacaoForm = this.fb.nonNullable.group({

    propriedadeId: [
      0,
      [
        Validators.required,
        Validators.min(1)
      ]
    ],

    areaConsiderada: [
      1,
      [
        Validators.required,
        Validators.min(0.01),
        Validators.max(10000000)
      ]
    ],

    fatorCaptura: [
      5,
      [
        Validators.required,
        Validators.min(0.0001),
        Validators.max(100)
      ]
    ],

    periodoAnos: [
      10,
      [
        Validators.required,
        Validators.min(1),
        Validators.max(100),
        Validators.pattern(/^[0-9]+$/)
      ]
    ]

  });

  constructor() {

    // Se algum parâmetro mudar,
    // invalida o resultado anterior.

    this.simulacaoForm.valueChanges
      .pipe(
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe(() => {
        this.resultado.set(null);
      });

  }

  // =====================================
  // SELECIONAR PROPRIEDADE PARA EDIÇÃO
  // =====================================

  selecionarEdicao(event: Event): void {

    const select =
      event.target as HTMLSelectElement;

    const id = Number(select.value);

    const p = this.propriedades().find(
      item => item.id === id
    );

    this.errorMessage.set(null);

    if (!p) {

      this.propriedadeEdicaoId.set(null);

      return;

    }

    this.propriedadeEdicaoId.set(p.id);

    this.propriedadeForm.patchValue({

      nome: p.nome,

      municipio: p.municipio,

      estado: p.estado,

      areaTotal: p.areaTotal,

      areaConservacao: p.areaConservacao,

      tipoPropriedade:
        p.tipoPropriedade ?? '',

      tipoVegetacao:
        p.tipoVegetacao ?? ''

    });

  }

  // =====================================
  // ATUALIZAR PROPRIEDADE
  // =====================================

  salvarPropriedade(): void {

    if (this.loading()) {
      return;
    }

    this.errorMessage.set(null);

    const id = this.propriedadeEdicaoId();

    if (id === null) {
      return;
    }

    if (this.propriedadeForm.invalid) {

      this.propriedadeForm.markAllAsTouched();

      this.errorMessage.set(
        'Verifique os dados da propriedade.'
      );

      return;

    }

    const dados =
      this.propriedadeForm.getRawValue();

    if (
      dados.nome.trim().length < 3 ||
      !dados.municipio.trim() ||
      !this.estados.includes(dados.estado)
    ) {

      this.errorMessage.set(
        'Informe nome, município e UF válidos.'
      );

      return;
    }

    if (dados.areaConservacao > dados.areaTotal) {

      this.errorMessage.set(
        'A área de conservação não pode superar a área total.'
      );

      return;
    }

    this.executarOperacao(

      this.propriedadeService.update(id, {

        nome: dados.nome.trim(),

        municipio: dados.municipio.trim(),

        estado: dados.estado,

        areaTotal: dados.areaTotal,

        areaConservacao: dados.areaConservacao,

        tipoPropriedade:
          dados.tipoPropriedade.trim() || null,

        tipoVegetacao:
          dados.tipoVegetacao.trim() || null

      }),

      'Propriedade atualizada com sucesso.'

    );

  }

  // =====================================
  // DESATIVAR PROPRIEDADE
  // =====================================

  desativarPropriedade(): void {

    if (this.loading()) {
      return;
    }

    const id = this.propriedadeEdicaoId();

    if (id === null) {
      return;
    }

    const confirmado = confirm(
      'Deseja desativar esta propriedade?'
    );

    if (!confirmado) {
      return;
    }

    this.executarOperacao(

      this.propriedadeService.delete(id),

      'Propriedade desativada com sucesso.'

    );

  }

  // =====================================
  // CRIAR PROJETO AMBIENTAL
  // =====================================

  criarProjeto(): void {

    if (this.loading()) {
      return;
    }

    this.errorMessage.set(null);

    if (this.projetoForm.invalid) {

      this.projetoForm.markAllAsTouched();

      this.errorMessage.set(
        'Preencha os campos obrigatórios do projeto.'
      );

      return;
    }

    const dados = this.projetoForm.getRawValue();

    const propriedadeExiste =
      this.propriedades().some(
        p => p.id === dados.propriedadeId
      );

    if (
      !propriedadeExiste ||
      dados.nome.trim().length < 3
    ) {

      this.errorMessage.set(
        'Selecione uma propriedade e informe um nome válido.'
      );

      return;
    }

    this.executarOperacao(

      this.operacoes.criarProjeto({

        propriedadeId: dados.propriedadeId,

        nome: dados.nome.trim(),

        descricao: dados.descricao.trim(),

        categoria: dados.categoria

      }),

      'Projeto cadastrado com sucesso. Você já pode enviá-lo para análise.'

    );

  }

  // =====================================
  // VALIDAR SIMULAÇÃO
  // =====================================

  private validarSimulacao():
    SimulacaoPayload | null {

    this.errorMessage.set(null);

    if (this.simulacaoForm.invalid) {

      this.simulacaoForm.markAllAsTouched();

      this.errorMessage.set(
        'Informe parâmetros válidos para a simulação.'
      );

      return null;

    }

    const dados =
      this.simulacaoForm.getRawValue();

    const propriedade =
      this.propriedades().find(
        p => p.id === dados.propriedadeId
      );

    if (!propriedade) {

      this.errorMessage.set(
        'Selecione uma propriedade.'
      );

      return null;

    }

    if (
      dados.areaConsiderada >
      propriedade.areaConservacao
    ) {

      this.errorMessage.set(
        'A área simulada não pode superar a área de conservação da propriedade.'
      );

      return null;

    }

    if (!Number.isInteger(dados.periodoAnos)) {

      this.errorMessage.set(
        'O período deve ser informado em anos inteiros.'
      );

      return null;

    }

    return dados;

  }

  // =====================================
  // CALCULAR SIMULAÇÃO
  // =====================================

  calcular(): void {

    if (this.loading()) {
      return;
    }

    this.resultado.set(null);

    const dados = this.validarSimulacao();

    if (!dados) {
      return;
    }

    this.loading.set(true);

    this.operacoes
      .calcularSimulacao({

        areaConsiderada: dados.areaConsiderada,

        fatorCaptura: dados.fatorCaptura,

        periodoAnos: dados.periodoAnos

      })
      .pipe(

        takeUntilDestroyed(this.destroyRef),

        finalize(() =>
          this.loading.set(false)
        )

      )
      .subscribe({

        next: resposta => {

          this.resultado.set(resposta);

        },

        error: erro => {

          this.tratarErro(erro);

        }

      });

  }

  // =====================================
  // SALVAR SIMULAÇÃO
  // =====================================

  salvarSimulacao(): void {

    if (this.loading() || !this.resultado()) {
      return;
    }

    const dados = this.validarSimulacao();

    if (!dados) {
      return;
    }

    this.executarOperacao(

      this.operacoes.salvarSimulacao(dados),

      'Simulação salva com sucesso.'

    );

  }

  // =====================================
  // EXECUTAR OPERAÇÕES DE GRAVAÇÃO
  // =====================================

  private executarOperacao(

    requisicao: Observable<unknown>,

    mensagem: string

  ): void {

    if (this.loading()) {
      return;
    }

    this.loading.set(true);

    this.errorMessage.set(null);

    requisicao
      .pipe(

        takeUntilDestroyed(this.destroyRef),

        finalize(() =>
          this.loading.set(false)
        )

      )
      .subscribe({

        next: () => {

          this.atualizado.emit(mensagem);

        },

        error: erro => {

          this.tratarErro(erro);

        }

      });

  }

  // =====================================
  // TRATAMENTO DE ERROS
  // =====================================

  private tratarErro(
    erro: HttpErrorResponse
  ): void {

    let mensagem =
      erro.error?.mensagem ||
      'Não foi possível concluir a operação.';

    if (erro.status === 0) {

      mensagem =
        'Não foi possível conectar à API CarbonTrack.';

    } else if (erro.status === 401) {

      mensagem =
        'Sessão inválida ou expirada.';

    } else if (erro.status === 403) {

      mensagem =
        'Você não possui permissão para esta operação.';

    } else if (
      erro.status === 400 &&
      erro.error?.errors
    ) {

      mensagem = Object.values(
        erro.error.errors
      ).flat().join(' ');

    } else if (erro.status === 500) {

      mensagem =
        'Erro interno da API. Verifique o Visual Studio.';

    }

    this.errorMessage.set(mensagem);

  }

}
