// Entry/Exit Models
export interface EntryExitLog {
  id: string;
  residentId: string;
  residentName: string;
  residentEmail?: string;
  unitNumber?: string;
  buildingName?: string;
  societyId: string;
  societyName?: string;
  logType: EntryExitType;
  logTypeDisplay: string;
  timestamp: Date;
  gateName?: string;
  verificationMethod: VerificationMethod;
  verificationMethodDisplay: string;
  purpose?: string;
  vehicleNumber?: string;
  accompanyingPersons: number;
  notes?: string;
  verifiedBy?: string;
  verifiedByName?: string;
  photoUrl?: string;
  createdAt: Date;
}

export enum EntryExitType {
  Entry = 1,
  Exit = 2
}

export enum VerificationMethod {
  Manual = 1,
  QRCode = 2,
  RFID = 3,
  Biometric = 4,
  FaceRecognition = 5
}

export interface CheckInRequest {
  residentId: string;
  societyId: string;
  gateName?: string;
  verificationMethod: VerificationMethod;
  purpose?: string;
  vehicleNumber?: string;
  accompanyingPersons?: number;
  notes?: string;
}

export interface CheckOutRequest {
  residentId: string;
  societyId: string;
  gateName?: string;
  verificationMethod: VerificationMethod;
  purpose?: string;
  vehicleNumber?: string;
  accompanyingPersons?: number;
  notes?: string;
}

export interface EntryExitFilter {
  societyId?: string;
  residentId?: string;
  logType?: EntryExitType;
  fromDate?: Date;
  toDate?: Date;
  gateName?: string;
  pageNumber: number;
  pageSize: number;
}

export interface EntryExitSummary {
  totalEntries: number;
  totalExits: number;
  currentInsideCount: number;
  lastEntryTime?: Date;
  lastExitTime?: Date;
  recentLogs: EntryExitLog[];
}

// Dashboard Models
export interface AdminDashboard {
  totalSocieties: number;
  totalResidents: number;
  totalActiveResidents: number;
  pendingApprovals: number;
  todayEntries: number;
  todayExits: number;
  currentInsideCount: number;
  recentActivities: RecentActivity[];
  societyStats: SocietyStats[];
}

export interface ResidentDashboard {
  residentName: string;
  unitNumber: string;
  buildingName: string;
  societyName: string;
  totalEntriesThisMonth: number;
  totalExitsThisMonth: number;
  lastEntry?: Date;
  lastExit?: Date;
  isCurrentlyInside: boolean;
  recentActivities: RecentActivity[];
}

export interface RecentActivity {
  id: string;
  activityType: string;
  description: string;
  timestamp: Date;
  performedBy?: string;
}

export interface SocietyStats {
  societyId: string;
  societyName: string;
  totalResidents: number;
  totalUnits: number;
  occupiedUnits: number;
  occupancyRate: number;
}
