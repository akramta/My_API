namespace My_api.Model
{
    public class ReportBoxDto
    {
        public int BoxId { get; set; }
        public decimal Consumption { get; set; }
        public decimal TotalConsumptionFromReadings { get; set; }
        public decimal Lose { get; set; }
        public decimal LosePercent { get; set; }
        public decimal TotalArrears { get; set; }
        public decimal TotalDue { get; set; }
        public decimal TotalPayments { get; set; }
        public decimal TotalRemaining { get; set; }
        public string ReadingValue { get; set; }
    }

}
