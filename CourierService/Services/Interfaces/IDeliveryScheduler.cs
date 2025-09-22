using System;
using CourierService.Models;

namespace CourierService.Services.Interfaces;

public interface IDeliveryScheduler
{
void ScheduleDeliveries(List<Package> packages, int vehicleCount, int maxSpeed, int maxWeight);
}

