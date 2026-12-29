export type ScanStatus =
  | 'processing'
  | 'completed'
  | 'needs_confirmation'
  | 'failed'
  | 'rejected'
  | string;

export interface NutritionData {
  energyKcal: number | null;
  carbohydrateG: number | null;
  sugarG: number | null;
  proteinG: number | null;
  fatG: number | null;
  saturatedFatG: number | null;
  fiberG: number | null;
  sodiumMg: number | null;
  cholesterolMg: number | null;
}

export interface ScanProcessingStatus {
  status: ScanStatus;
  failureReason: string | null;
  aiProvider: string | null;
  aiModel: string | null;
  promptVersion: string | null;
  aiConfidence: number | null;
  confidenceStatus: string | null;
  missingFields: string[];
  assumptions: string[];
}

export const emptyProcessingStatus = (): ScanProcessingStatus => ({
  status: 'processing',
  failureReason: null,
  aiProvider: null,
  aiModel: null,
  promptVersion: null,
  aiConfidence: null,
  confidenceStatus: null,
  missingFields: [],
  assumptions: []
});

export interface DebtEngineResult {
  ruleVersion: string;
  sugarCubes: number;
  workoutMinutes: number;
  healthDamageScore: number;
  feedbackLevel: string;
}

export interface NutritionVisual {
  nutrient: string;
  originalValue: number | null;
  visualAmount: number | null;
  visualName: string;
}

export interface NutritionExercise {
  id: number;
  nutrient: string;
  originalValue: number | null;
  excercise: string;
  excerciseValue: number | null;
  unit: string;
  isDone: boolean;
}

export interface HealthInvoice {
  scanImageId: number;
  outputNutritionId: number | null;
  status: ScanStatus;
  processing: ScanProcessingStatus;
  nutrition: NutritionData | null;
  visuals: NutritionVisual[];
  exercises: NutritionExercise[];
  debt: DebtEngineResult | null;
}

export interface HealthInvoiceDetail extends HealthInvoice {
  createdAt: string;
  imageUrl: string | null;
  failureReason: string | null;
  aiProvider: string | null;
  aiModel: string | null;
  promptVersion: string | null;
  aiConfidence: number | null;
  confidenceStatus: string | null;
  assumptionsJson: string | null;
  missingFieldsJson: string | null;
}

export interface NutritionConfirmationRequest {
  decision: 'confirm' | 'reject';
  nutrition?: NutritionData | null;
}

export interface ScanHistoryItem {
  scanImageId: number;
  imageUrl: string | null;
  createdAt: string;
  status: ScanStatus;
  aiProvider: string | null;
  aiModel: string | null;
  promptVersion: string | null;
  aiConfidence: number | null;
  confidenceStatus: string | null;
  failureReason: string | null;
  outputNutritionId: number | null;
  nutrition: NutritionData | null;
  visuals: NutritionVisual[];
  exercises: NutritionExercise[];
}

export interface PagedScanHistory {
  items?: ScanHistoryItem[];
  page: number;
  pageSize: number;
  totalItems?: number;
  totalPages: number;
  listInvoke?: ScanHistoryItem[];
  total?: number;
}

export interface ScanHistoryFilter {
  page: number;
  pageSize: number;
  startDate?: string;
  endDate?: string;
}

export interface DailyLedgerItem {
  scanImageId: number;
  createdAt: string;
  debtRuleVersion: string;
  nutrition: NutritionData | null;
  sugarCubes: number;
  workoutMinutes: number;
  healthDamageScore: number;
}

export interface DailyLedger {
  date: string;
  debtRuleVersion: string;
  scanCount: number;
  totalCalories: number;
  totalSugarGrams: number;
  totalSugarCubes: number;
  totalWorkoutMinutes: number;
  totalHealthDamageScore: number;
  items: DailyLedgerItem[];
}
