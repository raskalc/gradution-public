export interface ApiResponse<T> {
  success: boolean;
  data: T;
  errors: string[];
  message: string | null;
}

// Enums

export enum NomenclatureType {
  Machine = 1,
  Assembly = 2,
  Part = 3,
  Consumable = 4,
}

export enum MaintenanceKindCode {
  ShiftDaily = 1,
  TO1 = 2,
  TO2 = 3,
  TO3 = 4,
  TR1 = 5,
  TR2 = 6,
  TR3 = 7,
  CapitalRepair = 8,
}

export enum MaintenanceStatus {
  Planned = 1,
  InProgress = 2,
  Completed = 3,
  Cancelled = 4,
}

export enum FailureCategory {
  Mechanical = 1,
  Electrical = 2,
  Hydraulic = 3,
  Pneumatic = 4,
  Software = 5,
  Other = 99,
}

export enum FailureSeverity {
  Minor = 1,
  Major = 2,
  Critical = 3,
}

export enum RepairStatus {
  Reported = 1,
  Diagnosed = 2,
  InProgress = 3,
  Completed = 4,
  Deferred = 5,
}

export enum SaleStatus {
  Draft = 'Draft',
  Confirmed = 'Confirmed',
  Delivered = 'Delivered',
  Completed = 'Completed',
}

// Auth

export interface UserInfo {
  email: string;
  roles: string[];
  clientId: number | null;
}

export interface UserListItem {
  id: string;
  email: string;
  clientId: number | null;
  roles: string[];
}

export interface LoginRequest {
  email: string;
  password: string;
}

// Entities

export interface Client {
  id: number;
  name: string;
  contactPerson: string | null;
  phone: string | null;
  email: string | null;
  notes: string | null;
}

export interface Site {
  id: number;
  name: string;
  region: string;
  city: string;
  address: string | null;
  clientId: number;
}

export interface Nomenclature {
  id: number;
  name: string;
  description: string | null;
  price: number | null;
  serialNumber: string | null;
  type: NomenclatureType;
  parentNomenclatureId: number | null;
  currentOperatingHours: number | null;
  serviceLifeHours: number | null;
  commissionedOn: string | null;
  clientId: number | null;
  siteId: number | null;
  children?: Nomenclature[];
  documents?: NomenclatureDocument[];
}

export interface NomenclatureDocument {
  id: number;
  nomenclatureId: number;
  fileName: string;
  filePath: string;
  description: string | null;
}

export interface MaintenanceKind {
  id: number;
  code: MaintenanceKindCode;
  name: string;
  intervalHours: number;
  estimatedLaborHours: number;
  requiredCrewSize: number;
}

export interface ScheduledMaintenance {
  id: number;
  nomenclatureId: number;
  maintenanceKindId: number;
  scheduledAtOperatingHours: number;
  scheduledDate: string;
  status: MaintenanceStatus;
  startedAt: string | null;
  completedAt: string | null;
  operatingHoursAtStart: number | null;
  notes: string | null;
}

export interface UnplannedRepair {
  id: number;
  nomenclatureId: number;
  affectedNomenclatureId: number | null;
  reportedAt: string;
  reportedByUserId: string | null;
  failureDescription: string;
  category: FailureCategory;
  severity: FailureSeverity;
  operatingHoursAtFailure: number;
  status: RepairStatus;
  diagnosedAt: string | null;
  repairStartedAt: string | null;
  repairCompletedAt: string | null;
  downtimeHours: number | null;
  resolutionNotes: string | null;
  isClientRequest: boolean;
  requestedByClientId: number | null;
}

export interface MaintenanceJournalEntry {
  id: number;
  nomenclatureId: number;
  entryNumber: number;
  entryDateTime: string;
  workDescription: string;
  operatingHoursAtEntry: number | null;
  clearedForOperation: boolean;
  clearanceNotes: string | null;
  performedByUserId: string | null;
  scheduledMaintenanceId: number | null;
  unplannedRepairId: number | null;
}

export interface PartReplacement {
  id: number;
  nomenclatureId: number;
  quantity: number;
  replacedAt: string;
  scheduledMaintenanceId: number | null;
  unplannedRepairId: number | null;
}

export interface Sale {
  id: number;
  clientId: number;
  siteId: number | null;
  saleDate: string;
  status: SaleStatus;
  notes: string | null;
  items: SaleItem[];
}

export interface SaleItem {
  id: number;
  saleId: number;
  nomenclatureId: number;
  serialNumber: string | null;
  quantity: number;
  unitPrice: number;
  isReplacement: boolean;
}

export interface Alert {
  nomenclatureId: number;
  name: string;
  serialNumber: string | null;
  maintenanceKindName: string;
  currentOperatingHours: number;
  nextDueAtHours: number;
  hoursRemaining: number;
}

// Response DTOs (match backend Dtos)

export interface ClientResponse {
  id: number;
  name: string;
  contactPerson: string | null;
  phone: string | null;
  email: string | null;
  notes: string | null;
}

export interface SiteResponse {
  id: number;
  name: string;
  region: string;
  city: string;
  address: string | null;
  clientId: number;
}

export interface NomenclatureResponse {
  id: number;
  name: string;
  description: string | null;
  price: number | null;
  serialNumber: string | null;
  type: NomenclatureType;
  parentNomenclatureId: number | null;
  currentOperatingHours: number | null;
  serviceLifeHours: number | null;
  commissionedOn: string | null;
  clientId: number | null;
  siteId: number | null;
  children: NomenclatureResponse[];
  documents: { id: number; nomenclatureId: number; fileName: string; filePath: string; description: string | null }[];
}

export interface UserListItemResponse {
  id: string;
  email: string;
  clientId: number | null;
  roles: string[];
}

export interface MaintenanceKindResponse {
  id: number;
  code: MaintenanceKindCode;
  name: string;
  intervalHours: number;
  estimatedLaborHours: number;
  requiredCrewSize: number;
}

export interface ScheduledMaintenanceResponse {
  id: number;
  nomenclatureId: number;
  maintenanceKindId: number;
  scheduledAtOperatingHours: number;
  scheduledDate: string;
  status: MaintenanceStatus;
  startedAt: string | null;
  completedAt: string | null;
  operatingHoursAtStart: number | null;
  notes: string | null;
}

export interface UnplannedRepairResponse {
  id: number;
  nomenclatureId: number;
  affectedNomenclatureId: number | null;
  reportedAt: string;
  reportedByUserId: string | null;
  failureDescription: string;
  category: FailureCategory;
  severity: FailureSeverity;
  operatingHoursAtFailure: number;
  status: RepairStatus;
  diagnosedAt: string | null;
  repairStartedAt: string | null;
  repairCompletedAt: string | null;
  downtimeHours: number | null;
  resolutionNotes: string | null;
  isClientRequest: boolean;
  requestedByClientId: number | null;
}

export interface MaintenanceJournalEntryResponse {
  id: number;
  nomenclatureId: number;
  entryNumber: number;
  entryDateTime: string;
  workDescription: string;
  operatingHoursAtEntry: number | null;
  clearedForOperation: boolean;
  clearanceNotes: string | null;
  performedByUserId: string | null;
  scheduledMaintenanceId: number | null;
  unplannedRepairId: number | null;
}

export interface PartReplacementResponse {
  id: number;
  nomenclatureId: number;
  quantity: number;
  replacedAt: string;
  scheduledMaintenanceId: number | null;
  unplannedRepairId: number | null;
}

export interface SaleItemResponse {
  id: number;
  saleId: number;
  nomenclatureId: number;
  serialNumber: string | null;
  quantity: number;
  unitPrice: number;
  isReplacement: boolean;
}

export interface SaleResponse {
  id: number;
  clientId: number;
  siteId: number | null;
  saleDate: string;
  status: SaleStatus;
  notes: string | null;
  items: SaleItemResponse[];
}

// Report DTOs

export interface ReportNomenclatureHistoryResponse {
  nomenclature: { id: number; name: string; type: NomenclatureType; serialNumber: string | null; price: number | null; currentOperatingHours?: number | null };
  scheduledMaintenances: ScheduledMaintenanceResponse[];
  unplannedRepairs: UnplannedRepairResponse[];
  journalEntries: MaintenanceJournalEntryResponse[];
}

export interface ReportUpcomingMaintenanceResponse {
  nomenclatureId: number;
  clientId: number | null;
  name: string;
  serialNumber: string | null;
  maintenanceKindName: string;
  currentOperatingHours: number;
  nextDueAtHours: number;
  hoursRemaining: number;
}

export interface ReportClientSummaryResponse {
  client: { id: number; name: string; contactPerson: string | null };
  equipment: {
    id: number;
    name: string;
    serialNumber: string | null;
    currentOperatingHours: number | null;
    type: string;
    lastWork: { entryDateTime: string; workDescription: string } | null;
  }[];
}

export interface ReportPartsConsumptionResponse {
  partName: string;
  totalQuantity: number;
  replacementCount: number;
}
