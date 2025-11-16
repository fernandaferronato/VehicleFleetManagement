import { map, Observable } from 'rxjs';
import { ToastrService } from 'ngx-toastr';
import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';

import { VehicleService } from './services/vehicle.service';
import { ChassisId, Vehicle, VehicleType } from './models/vehicle';
import { VehicleListComponent } from './vehicleList.component';


@Component({
  selector: 'app-root',
  standalone: true,
  imports: [FormsModule, CommonModule, VehicleListComponent,MatFormFieldModule,
  MatInputModule,
  MatSelectModule,
  MatTableModule,
  MatButtonModule],

  templateUrl: './app.component.html',
  styles: [`
    .container { max-width: 600px; margin: auto; padding: 20px; }
    .form input { margin: 5px; }
    ul { list-style: none; padding: 0; }
    li { margin: 5px 0; }
  `]
})
export class AppComponent implements OnInit {
  
  // List of vehicles, provided by VehicleService
  vehicles$: Observable<Vehicle[]>;

  newVehicle: Vehicle = { chassisId: { chassisSeries: '', chassisNumber: null }, type: null, passengerCount: null, color: '' };
  
  // Stores the chassis value used for searching
  searchchassisSeries: string = '';
  searchchassisNumber: number | null = null;
  // Filtered list of vehicles (search results)
  filteredVehicle$: Observable<Vehicle[]> | null;

  // Arrays of vehicle types converted from enums to strings
  vehicleTypes = Object.keys(VehicleType).filter(key => isNaN(Number(key)));

  constructor(private service: VehicleService, private toastr: ToastrService) {
    this.vehicles$ = this.service.vehicles$;
    this.filteredVehicle$ = null;
  }

  displayedColumns: string[] = ['id', 'chassisSeries', 'chassisNumber', 'type', 'passengerCount', 'color'];

  async ngOnInit() {
    await this.service.loadVehicles();
    this.filteredVehicle$ = null;
  }

  async addVehicle(form: NgForm) {
    if (form.invalid) {
      this.toastr.error('Please, fill in all the required fields', 'Validation Error');
      return;
    }

    // Checks if a vehicle with the same chassis already exists
    this.vehicles$.pipe(
      map(vehiclesList => vehiclesList.some(t => t.chassisId.chassisSeries == this.newVehicle.chassisId.chassisSeries && t.chassisId.chassisNumber == this.newVehicle.chassisId.chassisNumber))
    ).subscribe(exists => {
      if (exists) {
        this.toastr.error('Vehicle with this ChassisId already registered', 'Validation Error');
        return;
      }
    });

    await this.service.create(this.newVehicle);
    this.toastr.success('Vehicle successfully registered!', '');
    // Resets the form
    form.resetForm();
    
    this.newVehicle = { chassisId: { chassisSeries: '', chassisNumber: null }, type: null, passengerCount: null, color: '' };
    this.searchchassisSeries = '';
    this.searchchassisNumber = null;
    this.filteredVehicle$ = null;
    await this.service.loadVehicles();
  }

  onTypeChanged() {
    
    const typeEnum = VehicleType[this.newVehicle.type as unknown as keyof typeof VehicleType]
    
  switch (typeEnum) {
    case VehicleType.Bus:
      this.newVehicle.passengerCount = 42;
      break;

    case VehicleType.Car:
      this.newVehicle.passengerCount = 4;
      break;

    case VehicleType.Truck:
      this.newVehicle.passengerCount = 1;
      break;

    default:
      this.newVehicle.passengerCount = 0;
  }
}

  searchVehicleByChassis() {
    if (this.searchchassisSeries == '' || this.searchchassisNumber == null) {
      if (this.searchchassisSeries == ''){
        this.toastr.error('Please, provide the chassis series for search', 'Validation Error');
      }
      if(this.searchchassisNumber == null){
        this.toastr.error('Please, provide the chassis number for search', 'Validation Error');
      }
      return;
  }

  const chassisId: ChassisId = {chassisSeries: this.searchchassisSeries,chassisNumber: this.searchchassisNumber }

  this.filteredVehicle$ = this.service.getByChassis(chassisId);
  this.filteredVehicle$.subscribe(vehicles => {
    if (!vehicles || vehicles.length === 0) {
      this.toastr.warning('No matching vehicles found', '');
    }
  });
}

  // Clears the search input and removes the filter
  clearSearch() {
  this.searchchassisSeries = '';
  this.searchchassisNumber = null;
  this.filteredVehicle$ = null;
  this.service.loadVehicles();
  }

  updateVehicleList(updated: Vehicle) {
    
    this.filteredVehicle$ = this.service.getByChassis(updated.chassisId)
}

}

