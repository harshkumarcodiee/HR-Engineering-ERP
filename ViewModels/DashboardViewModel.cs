namespace HREngineeringERP.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalOrders { get; set; }

        public int PendingOrders { get; set; }

        public int CompletedOrders { get; set; }

        public decimal TotalSales { get; set; }

        public decimal TotalExpenses { get; set; }

        public decimal PendingBills { get; set; }

        public int SelectedMonth { get; set; }
    }
}