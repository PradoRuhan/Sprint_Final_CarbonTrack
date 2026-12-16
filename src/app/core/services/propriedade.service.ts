
import { Injectable, inject } from '@angular/core';

import { HttpClient } from '@angular/common/http';

import { Observable } from 'rxjs';

import {
  Propriedade,
  PropriedadePayload
} from '../models/propriedade.model';

import { environment }
  from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PropriedadeService {

  private http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/propriedades`;

  // LISTAR PROPRIEDADES

  getAll(): Observable<Propriedade[]> {

    return this.http.get<Propriedade[]>(
      this.apiUrl
    );

  }

  // CONSULTAR PROPRIEDADE POR ID

  getById(id: number): Observable<Propriedade> {

    return this.http.get<Propriedade>(
      `${this.apiUrl}/${id}`
    );

  }

  // CADASTRAR PROPRIEDADE

  create(
    propriedade: PropriedadePayload
  ): Observable<Propriedade> {

    return this.http.post<Propriedade>(
      this.apiUrl,
      propriedade
    );

  }

  // ATUALIZAR PROPRIEDADE

  update(
    id: number,
    propriedade: PropriedadePayload
  ): Observable<Propriedade> {

    return this.http.put<Propriedade>(
      `${this.apiUrl}/${id}`,
      propriedade
    );

  }

  // DESATIVAR PROPRIEDADE

  delete(id: number): Observable<void> {

    return this.http.delete<void>(
      `${this.apiUrl}/${id}`
    );

  }
}
