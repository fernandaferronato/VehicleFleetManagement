import { Component, Input, Output, EventEmitter, ChangeDetectionStrategy } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { CommonModule } from '@angular/common';
import { MatDialog } from '@angular/material/dialog';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';

import { Vehicle } from './models/vehicle';
import { VehicleService } from './services/vehicle.service';
import {VehicleEditComponent } from './vehicleEdit.component';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-vehicle-list',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatButtonModule
  ],
  changeDetection: ChangeDetectionStrategy.Default,
  templateUrl: './vehicleList.component.html',
    styles: [`
    .vehicle-table { width: 100%; margin-top: 1rem; }
    .vehicle-table th, .vehicle-table td { text-align: center; padding: 8px; }
    `]
})
export class VehicleListComponent {
  @Input() vehicles: Vehicle[] = [];
  @Input() filteredVehicle: Vehicle[] | null = null;
  @Output() onChangeColor = new EventEmitter<Vehicle>();

  constructor(private service: VehicleService, private toastr: ToastrService, private dialog: MatDialog) {}

  displayedColumns: string[] = [
    'id',
    'chassisSeries',
    'chassisNumber',
    'type',
    'passengerCount',
    'color',
    'actions'
  ];
  
  editVehicle(vehicle: Vehicle) {
    const dialogRef = this.dialog.open(VehicleEditComponent, {
      width: '400px',
      data: { ...vehicle }
    });
  
    dialogRef.afterClosed().subscribe((result: Vehicle | null) => {

      if (result) {
        this.service.update(result)
        .then((updated) => {
          const index = this.vehicles.findIndex(t => t.id === updated.id);
          if (index > -1) this.vehicles[index] = updated;
          this.toastr.success('Vehicle successfully updated!', '');
          this.onChangeColor.emit(updated);
        })
        .catch(() => {
          this.toastr.error('Vehicle update failed', 'Error');
        });
      }
    });
  }
}

