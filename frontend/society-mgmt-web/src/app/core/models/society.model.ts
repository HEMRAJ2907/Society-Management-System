// Society Models
export interface Society {
  id: string;
  name: string;
  code: string;
  address: string;
  city: string;
  state: string;
  country: string;
  postalCode?: string;
  phoneNumber?: string;
  email?: string;
  website?: string;
  logoUrl?: string;
  totalUnits: number;
  numberOfBuildings: number;
  registrationNumber?: string;
  establishedDate?: Date;
  description?: string;
  isActive: boolean;
  createdAt: Date;
}

export interface CreateSociety {
  name: string;
  code: string;
  address: string;
  city: string;
  state: string;
  country: string;
  postalCode?: string;
  phoneNumber?: string;
  email?: string;
  totalUnits: number;
  numberOfBuildings: number;
  description?: string;
}

export interface UpdateSociety {
  name?: string;
  address?: string;
  city?: string;
  state?: string;
  country?: string;
  postalCode?: string;
  phoneNumber?: string;
  email?: string;
  description?: string;
  isActive?: boolean;
}

// Building Models
export interface Building {
  id: string;
  name: string;
  code?: string;
  numberOfFloors: number;
  unitsPerFloor: number;
  totalUnits: number;
  description?: string;
  societyId: string;
  societyName?: string;
  isActive: boolean;
}

// Unit Models
export interface Unit {
  id: string;
  unitNumber: string;
  floorNumber: number;
  unitType?: string;
  areaInSqFt?: number;
  isOccupied: boolean;
  buildingId: string;
  buildingName?: string;
  isActive: boolean;
}

// Resident Models
export interface Resident {
  id: string;
  userId: string;
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  phoneNumber?: string;
  profilePictureUrl?: string;
  societyId: string;
  societyName?: string;
  unitId: string;
  unitNumber?: string;
  buildingName?: string;
  residentType: ResidentType;
  residentTypeDisplay: string;
  moveInDate?: Date;
  moveOutDate?: Date;
  emergencyContactName?: string;
  emergencyContactPhone?: string;
  vehicleCount: number;
  familyMemberCount: number;
  isPrimaryResident: boolean;
  status: ResidentStatus;
  statusDisplay: string;
  approvedAt?: Date;
  notes?: string;
  isActive: boolean;
  createdAt: Date;
}

export enum ResidentType {
  Owner = 1,
  Tenant = 2,
  FamilyMember = 3
}

export enum ResidentStatus {
  Pending = 1,
  Approved = 2,
  Rejected = 3,
  Deactivated = 4
}

export interface CreateResident {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string;
  societyId: string;
  unitId: string;
  residentType: ResidentType;
  moveInDate?: Date;
  emergencyContactName?: string;
  emergencyContactPhone?: string;
  vehicleCount?: number;
  familyMemberCount?: number;
  isPrimaryResident?: boolean;
  notes?: string;
}

export interface UpdateResident {
  unitId?: string;
  residentType?: ResidentType;
  moveInDate?: Date;
  moveOutDate?: Date;
  emergencyContactName?: string;
  emergencyContactPhone?: string;
  vehicleCount?: number;
  familyMemberCount?: number;
  isPrimaryResident?: boolean;
  notes?: string;
  isActive?: boolean;
}
