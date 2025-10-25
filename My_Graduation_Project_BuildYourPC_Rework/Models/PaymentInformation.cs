namespace My_Graduation_Project_BuildYourPC_Rework.Models
{
    public class PaymentInformation
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string CardHolder { get; set; }
        public string LastFourDigits { get; set; }
        public string PaymentMethod { get; set; }
        public decimal AmountPaid { get; set; }
        public string TransactionId { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
