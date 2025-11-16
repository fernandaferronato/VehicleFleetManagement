import { Injectable } from '@angular/core';
import axios from 'axios';
import { ChassisId, Vehicle } from '../models/vehicle';
import { BehaviorSubject, Observable } from 'rxjs';
import { HttpClient, HttpParams } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class VehicleService {
  private apiUrl = 'http://localhost:5249/api/Vehicle';
  private vehiclesSubject = new BehaviorSubject<Vehicle[]>([]);
  public vehicles$ = this.vehiclesSubject.asObservable();
  
  constructor(private http: HttpClient) { }


  async getAll(): Promise<Vehicle[]> {
    const res = await axios.get<Vehicle[]>(this.apiUrl);
    return res.data;
  }

    async loadVehicles() {
    const vehicles = await this.getAll();
    this.vehiclesSubject.next(vehicles);
  }

  getByChassis(chassisId: ChassisId): Observable<Vehicle[]> {
  let params = new HttpParams();
  
  if(chassisId.chassisNumber!=null){
    params = params.set('chassisNumber', chassisId.chassisNumber);
    params = params.set('chassisSeries', chassisId.chassisSeries);
  }

  return this.http.get<Vehicle[]>(`${this.apiUrl}/by-chassis`, { params: params })
  }

  async create(vehicle: Vehicle): Promise<Vehicle> {
    const res = await axios.post<Vehicle>(this.apiUrl, vehicle);
    return res.data;
  }

  async update(vehicle: Vehicle): Promise<Vehicle> {
    const res = await axios.put<Vehicle>(`${this.apiUrl}/${vehicle.id}`, vehicle);
    return res.data;
}

}
