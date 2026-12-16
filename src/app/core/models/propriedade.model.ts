export interface PropriedadePayload {
  nome: string;
  municipio: string;
  estado: string;
  areaTotal: number;
  areaConservacao: number;
  tipoPropriedade: string | null;
  tipoVegetacao: string | null;
}

export interface Propriedade extends PropriedadePayload {
  id: number;
  ativo: boolean;
  criadoEm: string;
}