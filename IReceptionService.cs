using Malaz.BLL.DTOs;
using Malaz.DAL.Enums;

namespace Malaz.BLL.Services.Interfaces;

public interface IReceptionService
{
    Task<ReceptionDashboardDto?> GetDashboardAsync(string receptionistId);

    Task<OperationResult> ConfirmReservationAsync(int reservationId, string receptionistId);

    Task<OperationResult> CancelReservationAsync(int reservationId, string receptionistId);

    Task<OperationResult> SetBedStatusAsync(int bedId, BedStatus status, string receptionistId);
}
