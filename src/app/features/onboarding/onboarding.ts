
import {
  Component,
  inject,
  signal
} from '@angular/core';

import { CommonModule } from '@angular/common';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { HttpErrorResponse } from '@angular/common/http';

import { Router } from '@angular/router';

import { finalize } from 'rxjs';

import { AuthService }
  from '../../core/services/auth.service';

import { PropriedadeService }
  from '../../core/services/propriedade.service';

import { PropriedadePayload }
  from '../../core/models/propriedade.model';

@Component({
  selector: 'app-onboarding',
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './onboarding.html',
  styleUrl: './onboarding.css',
})
export class Onboarding {

  private fb = inject(FormBuilder);

  private router = inject(Router);

  private authService = inject(AuthService);

  private propriedadeService =
    inject(PropriedadeService);

  // USUÁRIO AUTENTICADO

  currentUser = this.authService.currentUser;

  // CONFIGURAÇÕES DA INTERFACE

  backgroundImageUrl =
    'image/paisagem_fazenda_agro.jpg';

  currentStep = signal(1);

  totalSteps = 3;

  loading = signal(false);

  errorMessage = signal<string | null>(null);

  // ESTADOS BRASILEIROS

  estados = [
    'AC', 'AL', 'AP', 'AM', 'BA',
    'CE', 'DF', 'ES', 'GO', 'MA',
    'MT', 'MS', 'MG', 'PA', 'PB',
    'PR', 'PE', 'PI', 'RJ', 'RN',
    'RS', 'RO', 'RR', 'SC', 'SP',
    'SE', 'TO'
  ];

  // TIPOS DE PROPRIEDADES

  tiposPropriedade = [
    'Fazenda',
    'Sítio',
    'Chácara',
    'Reserva Ambiental',
    'Propriedade Rural',
    'Outra'
  ];

  // TIPOS DE VEGETAÇÃO

  tiposVegetacao = [
    'Mata Atlântica',
    'Cerrado',
    'Amazônia',
    'Caatinga',
    'Pampa',
    'Pantanal',
    'Outra'
  ];

  // ==========================================
  // FORMULÁRIO DA PROPRIEDADE
  // ==========================================

  stepTwoForm = this.fb.group({

    propertyName: [
      '',
      [
        Validators.required,
        Validators.minLength(3),
        Validators.maxLength(150)
      ]
    ],

    city: [
      '',
      [
        Validators.required,
        Validators.maxLength(100)
      ]
    ],

    state: [
      '',
      [
        Validators.required,
        Validators.pattern(/^[A-Z]{2}$/)
      ]
    ],

    totalArea: [
      null as number | null,
      [
        Validators.required,
        Validators.min(0.01),
        Validators.max(9999999999.99)
      ]
    ],

    preservedArea: [
      null as number | null,
      [
        Validators.required,
        Validators.min(0),
        Validators.max(9999999999.99)
      ]
    ],

    propertyType: [''],

    vegetationType: ['']

  });

  get step2() {

    return this.stepTwoForm.controls;

  }

  // ==========================================
  // AVANÇAR ETAPA
  // ==========================================

  nextStep(): void {

    if (this.loading()) {
      return;
    }

    this.errorMessage.set(null);

    if (this.currentStep() === 2) {

      if (!this.validarPropriedade()) {
        return;
      }

    }

    this.currentStep.update(
      step => Math.min(step + 1, this.totalSteps)
    );

  }

  // ==========================================
  // VOLTAR ETAPA
  // ==========================================

  previousStep(): void {

    if (this.loading()) {
      return;
    }

    this.errorMessage.set(null);

    this.currentStep.update(
      step => Math.max(step - 1, 1)
    );

  }

  // ==========================================
  // VALIDAR INFORMAÇÕES
  // ==========================================

  private validarPropriedade(): boolean {

    if (this.stepTwoForm.invalid) {

      this.stepTwoForm.markAllAsTouched();

      this.errorMessage.set(
        'Preencha corretamente todos os campos obrigatórios.'
      );

      return false;

    }

    const dados = this.stepTwoForm.getRawValue();

    const nome = dados.propertyName?.trim() ?? '';

    const municipio = dados.city?.trim() ?? '';

    const areaTotal = Number(dados.totalArea);

    const areaConservacao = Number(dados.preservedArea);

    if (nome.length < 3 || !municipio) {

      this.errorMessage.set(
        'Informe um nome de propriedade e um município válidos.'
      );

      return false;

    }

    if (!this.estados.includes(dados.state ?? '')) {

      this.errorMessage.set(
        'Selecione um estado válido.'
      );

      return false;

    }

    if (
      !Number.isFinite(areaTotal) ||
      areaTotal <= 0
    ) {

      this.errorMessage.set(
        'A área total deve ser maior que zero.'
      );

      return false;

    }

    if (
      !Number.isFinite(areaConservacao) ||
      areaConservacao < 0
    ) {

      this.errorMessage.set(
        'A área preservada não pode ser negativa.'
      );

      return false;

    }

    if (areaConservacao > areaTotal) {

      this.errorMessage.set(
        'A área preservada não pode superar a área total.'
      );

      return false;

    }

    return true;

  }

  // ==========================================
  // CONCLUIR CADASTRO E GRAVAR NO MYSQL
  // ==========================================

  finish(): void {

    // Impede envios duplicados

    if (
      this.currentStep() !== 3 ||
      this.loading()
    ) {
      return;
    }

    this.errorMessage.set(null);

    // Verificar sessão autenticada

    if (!this.authService.isAuthenticated()) {

      this.router.navigate(['/login']);

      return;

    }

    // Validar informações antes de enviar

    if (!this.validarPropriedade()) {

      this.currentStep.set(2);

      return;

    }

    const dados = this.stepTwoForm.getRawValue();

    // Converter os nomes dos campos do Angular
    // para o contrato da API ASP.NET

    const propriedade: PropriedadePayload = {

      nome: dados.propertyName!.trim(),

      municipio: dados.city!.trim(),

      estado: dados.state!.toUpperCase(),

      areaTotal: Number(dados.totalArea),

      areaConservacao: Number(dados.preservedArea),

      tipoPropriedade:
        dados.propertyType || null,

      tipoVegetacao:
        dados.vegetationType || null

    };

    this.loading.set(true);

    // REQUISIÇÃO HTTP POST PARA O BACK-END

    this.propriedadeService
      .create(propriedade)
      .pipe(
        finalize(() => {
          this.loading.set(false);
        })
      )
      .subscribe({

        next: propriedadeCadastrada => {

          console.info(
            'Propriedade cadastrada. ID:',
            propriedadeCadastrada.id
          );

          // O redirecionamento ocorre somente
          // após a API confirmar o cadastro.

          this.router.navigate([
            '/dashboard/producer'
          ]);

        },

        error: (erro: HttpErrorResponse) => {

          this.tratarErro(erro);

        }

      });

  }

  // ==========================================
  // TRATAMENTO DOS ERROS
  // ==========================================

  private tratarErro(
    erro: HttpErrorResponse
  ): void {

    let mensagem =
      'Não foi possível cadastrar a propriedade.';

    switch (erro.status) {

      case 0:

        mensagem =
          'Não foi possível conectar à API. Verifique se o Back-end está executando.';

        break;

      case 400:

        if (erro.error?.mensagem) {

          mensagem = erro.error.mensagem;

        } else if (erro.error?.errors) {

          mensagem = Object.values(
            erro.error.errors
          ).flat().join(' ');

        } else {

          mensagem =
            'Os dados informados são inválidos.';

        }

        break;

      case 401:

        mensagem =
          'Sua sessão expirou. Faça login novamente.';

        break;

      case 403:

        mensagem =
          'Seu usuário não possui permissão para cadastrar propriedades.';

        break;

      case 409:

        mensagem =
          erro.error?.mensagem ||
          'Existe um conflito com os dados cadastrados.';

        break;

      case 500:

        mensagem =
          'Ocorreu um erro interno na API. Verifique o terminal do Visual Studio.';

        break;

      default:

        mensagem =
          erro.error?.mensagem ||
          mensagem;

        break;

    }

    this.errorMessage.set(mensagem);

    console.error(
      'Falha ao cadastrar propriedade. HTTP:',
      erro.status
    );

  }

  // ==========================================
  // CANCELAR CADASTRO
  // ==========================================

  cancelOnboarding(): void {

    if (this.loading()) {
      return;
    }

    const confirmado = confirm(
      'Deseja cancelar? As informações ainda não salvas serão perdidas.'
    );

    if (confirmado) {

      this.router.navigate([
        '/dashboard/producer'
      ]);

    }

  }

}
