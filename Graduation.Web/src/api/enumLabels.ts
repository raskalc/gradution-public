import {
  NomenclatureType,
  MaintenanceKindCode,
  MaintenanceStatus,
  FailureCategory,
  FailureSeverity,
  RepairStatus,
  SaleStatus,
} from './types';

export const nomenclatureTypeLabels: Record<NomenclatureType, string> = {
  [NomenclatureType.Machine]: 'Станок',
  [NomenclatureType.Assembly]: 'Агрегат',
  [NomenclatureType.Part]: 'Деталь',
  [NomenclatureType.Consumable]: 'Расходник',
};

export const maintenanceKindCodeLabels: Record<MaintenanceKindCode, string> = {
  [MaintenanceKindCode.ShiftDaily]: 'ЕО',
  [MaintenanceKindCode.TO1]: 'ТО-1',
  [MaintenanceKindCode.TO2]: 'ТО-2',
  [MaintenanceKindCode.TO3]: 'ТО-3',
  [MaintenanceKindCode.TR1]: 'ТР-1',
  [MaintenanceKindCode.TR2]: 'ТР-2',
  [MaintenanceKindCode.TR3]: 'ТР-3',
  [MaintenanceKindCode.CapitalRepair]: 'КР',
};

export const maintenanceStatusLabels: Record<MaintenanceStatus, string> = {
  [MaintenanceStatus.Planned]: 'Запланировано',
  [MaintenanceStatus.InProgress]: 'Выполняется',
  [MaintenanceStatus.Completed]: 'Завершено',
  [MaintenanceStatus.Cancelled]: 'Отменено',
};

export const failureCategoryLabels: Record<FailureCategory, string> = {
  [FailureCategory.Mechanical]: 'Механическая',
  [FailureCategory.Electrical]: 'Электрическая',
  [FailureCategory.Hydraulic]: 'Гидравлическая',
  [FailureCategory.Pneumatic]: 'Пневматическая',
  [FailureCategory.Software]: 'ПО',
  [FailureCategory.Other]: 'Прочее',
};

export const failureSeverityLabels: Record<FailureSeverity, string> = {
  [FailureSeverity.Minor]: 'Незначительная',
  [FailureSeverity.Major]: 'Существенная',
  [FailureSeverity.Critical]: 'Критическая',
};

export const repairStatusLabels: Record<RepairStatus, string> = {
  [RepairStatus.Reported]: 'Зафиксирована',
  [RepairStatus.Diagnosed]: 'Диагностика',
  [RepairStatus.InProgress]: 'Ремонт',
  [RepairStatus.Completed]: 'Завершено',
  [RepairStatus.Deferred]: 'Отложено',
};

export const saleStatusLabels: Record<SaleStatus, string> = {
  [SaleStatus.Draft]: 'Черновик',
  [SaleStatus.Confirmed]: 'Подтверждена',
  [SaleStatus.Delivered]: 'Доставлена',
  [SaleStatus.Completed]: 'Завершена',
};

export function enumOptions<T extends number>(
  labels: Record<T, string>,
): { value: T; label: string }[] {
  return Object.entries(labels).map(([k, v]) => ({
    value: Number(k) as T,
    label: v as string,
  }));
}
