namespace PaymentService.DataAccess.Postgres.Entities;

public enum PaymentStatus
{
    Pending = 0, //Ожидание оплаты
    Succeeded = 1, //Успешо
    Failed = 2,// Ошибка
    Cancelled = 3// Отменен
}