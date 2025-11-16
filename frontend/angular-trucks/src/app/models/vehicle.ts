export interface Vehicle {
  id?: number;
  chassisId: ChassisId;
  type: VehicleType | null;
  passengerCount: number | null;
  color: string;
}

export enum VehicleType {
  
  Bus,
  Car,
  Truck
}

export class ChassisId {
  
  chassisSeries: string = '';
  chassisNumber: number | null = null;
}