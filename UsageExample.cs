namespace QuanLyQuanCafe
{
    /// <summary>
    /// Example usage of the 3-layer architecture
    /// This file demonstrates how to use the BLL classes
    /// </summary>
    public class UsageExample
    {
        // Example 1: Working with Tables (Ban)
        public void ExampleBanManagement()
        {
            BusinessLogic.BanBLL banBLL = new BusinessLogic.BanBLL();
            {
                // Get all available tables
                var availableTables = banBLL.GetAvailableBan();

                // Add a new table
                var newTable = new Models.Ban(0, "Bàn 6", "Tr?ng");
                banBLL.AddBan(newTable);

                // Update table status
                var table = banBLL.GetBanById(1);
                if (table != null)
                {
                    table.TrangThai = "Có khách";
                    banBLL.UpdateBan(table);
                }
            }
        }

        // Example 2: Working with Drinks (DoUong)
        public void ExampleDoUongManagement()
        {
            BusinessLogic.DoUongBLL doUongBLL = new BusinessLogic.DoUongBLL();
            {
                // Get all drinks
                var allDrinks = doUongBLL.GetAllDoUong();

                // Get drinks by category (e.g., Coffee = 1)
                var coffeeDrinks = doUongBLL.GetDoUongByCategory(1);

                // Add a new drink
                var newDrink = new Models.DoUong(0, "Latte", 40000, 1);
                doUongBLL.AddDoUong(newDrink);
            }
        }

        // Example 3: Creating and managing orders
        public void ExampleHoaDonManagement()
        {
            BusinessLogic.HoaDonBLL hoaDonBLL = new BusinessLogic.HoaDonBLL();
            {
                // Create new invoice for table 2
                int maHD = hoaDonBLL.CreateHoaDon(2);

                // Add drinks to order
                hoaDonBLL.AddOrderItem(maHD, 1, 2);  // 2 black coffees
                hoaDonBLL.AddOrderItem(maHD, 5, 1);  // 1 green tea

                // Get invoice details
                var details = new BusinessLogic.ChiTietHoaDonBLL().GetChiTietByHoaDon(maHD);

                // Calculate total
                decimal total = hoaDonBLL.GetTotalAmount(maHD);

                // Process payment
                hoaDonBLL.PaymentHoaDon(maHD);
            }
        }

        // Example 4: Getting invoice information
        public void ExampleGetInvoiceInfo()
        {
            BusinessLogic.HoaDonBLL hoaDonBLL = new BusinessLogic.HoaDonBLL();
            {
                // Get all invoices
                var allInvoices = hoaDonBLL.GetAllHoaDon();

                // Get specific invoice
                var invoice = hoaDonBLL.GetHoaDonById(1);
                if (invoice != null)
                {
                    // Get invoice details
                    var chiTietBLL = new BusinessLogic.ChiTietHoaDonBLL();
                    var details = chiTietBLL.GetChiTietByHoaDon(invoice.MaHD);

                    // Calculate total amount
                    decimal total = hoaDonBLL.GetTotalAmount(invoice.MaHD);
                }
            }
        }
    }
}
