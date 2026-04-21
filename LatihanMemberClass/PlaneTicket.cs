using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    

    
        public class PlaneTicket
        {
            // Properties
            public string Origin { get; set; }
            public string Destination { get; set; }
            public double Cost { get; set; }
            public string Currency { get; set; }

            // Method untuk menampilkan ringkasan
            public void PrintSummary()
            {
                Console.WriteLine("Origin: {0}", Origin);
                Console.WriteLine("Destination: {0}", Destination);
                Console.WriteLine("Cost: {0} ({1})", Cost, Currency);

                // Logika konversi berdasarkan mata uang
                if (Currency == "USD")
                {
                    // Konversi USD ke IDR (Asumsi 1 Dollar = 15,000)
                    double convertToRupiah = Cost * 15000;
                    Console.WriteLine("Convert to Rupiah: {0}", convertToRupiah);
                }
                else if (Currency == "IDR")
                {
                    // Konversi IDR ke USD (Asumsi 1 Dollar = 15,000)
                    double convertToDollar = Cost / 15000;
                    Console.WriteLine("Convert to Dollar: {0}", convertToDollar);
                }

                Console.WriteLine(); // Baris kosong untuk pemisah
            }
        }
    
