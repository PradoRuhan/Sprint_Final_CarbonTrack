
import { Injectable, inject, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map, switchMap, tap } from 'rxjs/operators';

import { LoginPayload, RegisterPayload, User } from '../models/user.model';
import { environment } from '../../../environments/environment';

const STORAGE_KEY = 'carbontrack_session';

interface ApiUsuario {
  id: number;
  nome: string;
  email: string;
  perfil: 'Produtor' | 'Administrador';
  ativo: boolean;
  criadoEm: string;
}

interface ApiAuthResponse {
  token: string;
  expiraEm: string;
  usuario: ApiUsuario;
}

interface Session {
  token: string;
  expiraEm: string;
  user: User;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);

  private apiUrl = `${environment.apiUrl}/auth`;

  private session = this.loadFromStorage();

  currentUser = signal<User | null>(
    this.session?.user ?? null
  );

  // ==========================================
  // LOGIN REAL
  // ==========================================

  login(payload: LoginPayload): Observable<User> {
    return this.http.post<ApiAuthResponse>(
      `${this.apiUrl}/login`,
      {
        email: payload.email,
        senha: payload.password
      }
    ).pipe(
      tap(response => this.setSession(response)),
      map(response => this.mapUser(response.usuario)),
      catchError(error => this.handleError(error))
    );
  }

  // ==========================================
  // CADASTRO REAL
  // ==========================================

  register(payload: RegisterPayload): Observable<User> {
    return this.http.post(
      `${this.apiUrl}/register`,
      {
        nome: payload.name,
        email: payload.email,
        senha: payload.password,
        confirmarSenha: payload.password,
        aceiteTermos: payload.acceptedTerms
      }
    ).pipe(
      switchMap(() => this.login({
        email: payload.email,
        password: payload.password
      })),
      catchError(error => this.handleError(error))
    );
  }

  // ==========================================
  // CONSULTAR PERFIL
  // ==========================================

  getProfile(): Observable<User> {
    return this.http.get<ApiUsuario>(
      `${this.apiUrl}/me`
    ).pipe(
      map(usuario => this.mapUser(usuario)),
      tap(user => {
        this.currentUser.set(user);

        if (this.session) {
          this.session.user = user;

          sessionStorage.setItem(
            STORAGE_KEY,
            JSON.stringify(this.session)
          );
        }
      })
    );
  }

  // ==========================================
  // TOKEN JWT
  // ==========================================

  getToken(): string | null {
    if (!this.session) {
      return null;
    }

    const expiration = Date.parse(this.session.expiraEm);

    if (!Number.isFinite(expiration) ||
        expiration <= Date.now()) {
      this.logout();
      return null;
    }

    return this.session.token || null;
  }

  isAuthenticated(): boolean {
    return this.getToken() !== null &&
      this.currentUser() !== null;
  }

  // ==========================================
  // LOGOUT
  // ==========================================

  logout(): void {
    this.session = null;

    sessionStorage.removeItem(STORAGE_KEY);

    localStorage.removeItem('carbontrack_user');

    this.currentUser.set(null);
  }

  // ==========================================
  // GERENCIAMENTO DA SESSÃO
  // ==========================================

  private setSession(response: ApiAuthResponse): void {
    this.session = {
      token: response.token,
      expiraEm: response.expiraEm,
      user: this.mapUser(response.usuario)
    };

    sessionStorage.setItem(
      STORAGE_KEY,
      JSON.stringify(this.session)
    );

    this.currentUser.set(this.session.user);
  }

  private loadFromStorage(): Session | null {
    try {
      const raw = sessionStorage.getItem(STORAGE_KEY);

      if (!raw) {
        return null;
      }

      const session = JSON.parse(raw) as Session;
      const expiration = Date.parse(session.expiraEm);

      if (!session.token ||
          !session.user ||
          !Number.isFinite(expiration) ||
          expiration <= Date.now()) {
        sessionStorage.removeItem(STORAGE_KEY);
        return null;
      }

      return session;
    } catch {
      sessionStorage.removeItem(STORAGE_KEY);
      return null;
    }
  }

  // ==========================================
  // CONVERTER USUÁRIO ASP.NET PARA ANGULAR
  // ==========================================

  private mapUser(usuario: ApiUsuario): User {
    return {
      id: String(usuario.id),
      name: usuario.nome,
      email: usuario.email,
      role: usuario.perfil === 'Administrador'
        ? 'admin'
        : 'producer',
      createdAt: usuario.criadoEm
    };
  }

  // ==========================================
  // TRATAMENTO DE ERROS
  // ==========================================

  private handleError(error: unknown): Observable<never> {
    if (error instanceof Error &&
        !(error instanceof HttpErrorResponse)) {
      return throwError(() => error);
    }

    const httpError = error as HttpErrorResponse;

    let mensagem =
      httpError.error?.mensagem ??
      'Não foi possível concluir a operação.';

    if (httpError.status === 0) {
      mensagem =
        'Não foi possível conectar à API CarbonTrack.';
    } else if (httpError.status === 401) {
      mensagem = 'E-mail ou senha inválidos.';
    } else if (httpError.status === 409) {
      mensagem = 'Este e-mail já está cadastrado.';
    } else if (httpError.status === 429) {
      mensagem = 'Muitas tentativas. Tente novamente em instantes.';
    } else if (httpError.status === 400) {
      const erros = httpError.error?.errors;

      if (erros) {
        mensagem = Object.values(erros).flat().join(' ');
      }
    }

    return throwError(() => new Error(mensagem));
  }
}
