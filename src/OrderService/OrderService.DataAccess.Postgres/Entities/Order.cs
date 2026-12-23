namespace OrderService.DataAccess.Postgres.Entities;

public class Order
{
    public Guid Id { get; set; }              //ID заказа
    public string ProductName { get; set; } = string.Empty; // Название товара
    public int Quantity { get; set; }         // Количество
    public decimal TotalPrice { get; set; }   // сумма заказа
    public Guid? PaymentId { get; set; }      // ID платежа
    public DateTime CreatedAt { get; set; }   // Дата создания заказа
}