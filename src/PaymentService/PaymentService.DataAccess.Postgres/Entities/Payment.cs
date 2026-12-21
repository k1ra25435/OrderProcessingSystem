using System.Security.Cryptography.X509Certificates;

namespace PaymentService.DataAccess.Postgres.Entities;

public class Payment
{
    public Guid Id { get; set; } //ID платежа
    public Guid OrderId { get; set; } //ID Заказа
    public decimal Amount { get; set; } //Сумма оплаты
    public PaymentStatus Status { get; set; } // Статус
    public DateTime CreatedAt { get; set; } // Дат и время
}