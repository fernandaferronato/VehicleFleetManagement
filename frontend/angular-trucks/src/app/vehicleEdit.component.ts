import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Component, Inject } from '@angular/core';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatDialogModule, MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';

import {Vehicle, VehicleType } from './models/vehicle';
import { VehicleService } from './services/vehicle.service';

@Component({
  selector: 'app-vehicle-edit-dialog',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatInputModule,
    MatDialogModule,
    MatButtonModule,
    MatSelectModule,
    MatFormFieldModule
  ],
  templateUrl: './vehicleEdit.component.html',
  styles: [`
    .w-full { width: 100%; margin-top: 10px; }
  `]
})
export class VehicleEditComponent {

  vehicleTypes = Object.keys(VehicleType).filter(key => isNaN(Number(key)));
  
  constructor(
    private service: VehicleService,
    public dialogRef: MatDialogRef<VehicleEditComponent>,
    @Inject(MAT_DIALOG_DATA) public data: Vehicle
  ) {}

  onCancel(): void {
    this.dialogRef.close(null);
  }

  onSave(): void {
    this.dialogRef.close(this.data);
  }
}
